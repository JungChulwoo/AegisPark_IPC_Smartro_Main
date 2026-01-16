using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SMTWpfApp
{
    public class SMTTask
    {
        private readonly string _ip;
        private readonly int _port;
        private readonly int _timeout;

        public static SMTTask? _instance;

        private Task? CheckCardInTask = null;
        private Task? PaymentTask = null;
        
        public static CancellationTokenSource CheckCardInCts = new();
        public static CancellationTokenSource PaymentCts = new();

        public MainWindow MainInstanse { get; set; }
        

        public SMTTask(string ip = "127.0.0.1", int port = 13855, int timeout = 60, Action<string>? logger = null)
        {
            _ip = ip;
            _port = port;
            _timeout = timeout;

            _instance = this;

            CheckCardInTask = Task.Run(SMTCheckCardIn, CheckCardInCts.Token);
            PaymentTask = Task.Run(SMTPayment, PaymentCts.Token);

        }

        public async Task SMTCheckCardIn()       // SMTInitData Task
        {

            NamedPipeServerStream? pipeServer = null;
            NamedPipeClientStream? pipeClient = null; 
            while (true)
            {
                try
                {
                    using (pipeClient = new NamedPipeClientStream(".", "CHECK_CARDIN_REQ", PipeDirection.In))
                    {
                        SetCurMessage("Card In 명령 대기");

                        await pipeClient.ConnectAsync();

                        byte[] buff = new byte[1024];

                        int len = await pipeClient.ReadAsync(buff, 0, buff.Length);
                        string message = Encoding.UTF8.GetString(buff, 0, len);

                        if (message != null && message == "CheckCardIn")
                        {

                            using (pipeServer = new NamedPipeServerStream("CHECK_CARDIN_RET", PipeDirection.Out))
                            {
                                bool retValue = CheckCardIn();
                                SetCurMessage("Card In 명령 수행");

                                await pipeServer.WaitForConnectionAsync();

                                string retString = Convert.ToString(retValue);
                                byte[] returnData = Encoding.UTF8.GetBytes(retString);

                                await pipeServer.WriteAsync(returnData, 0, returnData.Length);
                                SetCurMessage("Card In 명령 결과 회신");
                            }
                        }

                    }

                    await Task.Delay(100);
                }
                catch (Exception ex)
                {
                    SetCurMessage("Card In 확인 실패 : " + ex.Message);

                    Console.WriteLine($"서버 오류 발생: {ex.Message}");
                    if (pipeServer != null) {
                        if (pipeServer.IsConnected)
                        {
                            pipeServer.Disconnect();
                        }
                        pipeServer.Dispose(); // 오류 발생 시 스트림 정리
                    }
                    if (pipeClient != null)
                    {
                        //if(pipeClient.IsConnected)
                        //{ 
                        //}
                        pipeClient.Dispose();
                    }

                    await Task.Delay(100);
                }
            }
        }

        public async Task SMTPayment()
        {
            NamedPipeServerStream? pipeServer = null;
            NamedPipeClientStream? pipeClient = null;
            while (true)
            {
                try
                {
                    using (pipeClient = new NamedPipeClientStream(".", "PAYMENT_REQ", PipeDirection.In))
                    {
                        SetCurMessage("결제 정보 수신 대기중");
                        await pipeClient.ConnectAsync();

                        byte[] buff = new byte[1024];

                        int len = await pipeClient.ReadAsync(buff, 0, buff.Length);
                        string message = Encoding.UTF8.GetString(buff, 0, len);

                        if (message != null && message.IndexOf("|") >= 0)
                        {
                            string[] split = message.Split('|');
                            if (split.Length == 2)
                            {
                                PaymentResult result = await RunPayment(split[1]);
                                SetCurMessage("결제 완료");

                                using (pipeServer = new NamedPipeServerStream("PAYMENT_RET", PipeDirection.Out))
                                {
                                    await pipeServer.WaitForConnectionAsync();

                                    string retString = Convert.ToString(result.Success);
                                    byte[] returnData = Encoding.UTF8.GetBytes(retString);

                                    await pipeServer.WriteAsync(returnData, 0, returnData.Length);
                                    SetCurMessage("결제 완료 전달");
                                }
                            }
                        }

                    }

                    await Task.Delay(100);
                }
                catch (Exception ex)
                {
                    SetCurMessage("결제 실패 : " + ex.Message );

                    Console.WriteLine($"서버 오류 발생: {ex.Message}");
                    if (pipeServer != null)
                    {
                        if (pipeServer.IsConnected)
                        {
                            pipeServer.Disconnect();
                        }
                        pipeServer.Dispose(); // 오류 발생 시 스트림 정리
                    }
                    if (pipeClient != null)
                    {
                        //if(pipeClient.IsConnected)
                        //{ 
                        //}
                        pipeClient.Dispose();
                    }

                    await Task.Delay(100);
                }
            }
            
        }

        public void SetCurMessage(string message)
        {
            if (MainInstanse != null)
            {
                MainInstanse.SetCurMessage(message);
            }
        }

        public bool CheckCardIn()
        {
            string res = FillerCall("07");
            if (!string.IsNullOrEmpty(res) && res.Length > 2)
            {
                string code = res.Substring(res.Length - 2);
                if (code == "CI") return true;
            }
            return false;
        }

        public async Task<PaymentResult> RunPayment(string amount)
        {
            var result = new PaymentResult();

            try
            {
                // Terminal interaction only; caller is responsible for sounds, logging, server calls and MQTT.

                int nRet;
                int nKeyType = 1; // KEY = NUMBER

                Common.InitData();
                DATASet((int)Common.MSG_ITME_ENUM.ITEM_SERVICE_TYPE, "0101");
                DATASet((int)Common.MSG_ITME_ENUM.ITEM_TRADE_SEPARATE_CODE, "01");
                DATASet((int)Common.MSG_ITME_ENUM.ITEM_APPROVAL_AMOUNT, amount);
                DATASet((int)Common.MSG_ITME_ENUM.ITEM_SIGN_SET, "3");

                Debug.WriteLine("Sending payment request to terminal...");
                // nRet = await Task.Run(() => Common.SMTTcpSendRcv(nKeyType, _ip, _port, _timeout));
                nRet = await Task.Run(() => Common.SMTTcpSendRcv(nKeyType, _ip, _port, _timeout));
                Debug.WriteLine($"nRet = {nRet}");
                // MainWindow.LogWrite($"nRet = {nRet}");

                if (nRet > 0)
                {
                    var api_result = TradeParser(Common.TRADE_APP);
                    result.TerminalResponse = api_result;
                    result.Success = true;
                    return result;
                }
                else
                {
                    // Map terminal error code if possible
                    SmartroResultCodes oResultCodes = new SmartroResultCodes();
                    string ErrorMsg;
                    if (oResultCodes.ErrorCode.ContainsKey(nRet))
                    {
                        ErrorMsg = oResultCodes.ErrorCode[nRet];
                    }
                    else
                    {
                        ErrorMsg = "알수 없는 오류";
                    }
                    result.Success = false;
                    result.ErrorCode = nRet;
                    result.ErrorMessage = ErrorMsg;
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                return result;
            }
        }

        private string FillerCall(string CD)
        {
            int nKeyType = 1; // KEY = NUMBER
            int rTemp = Common.InitData();

            string tag = "85002" + CD;
            DATASet((int)Common.MSG_ITME_ENUM.ITEM_SERVICE_TYPE, "5201");
            DATASet((int)Common.MSG_ITME_ENUM.ITEM_FILLER1, tag);

            int nRet = Common.SMTTcpSendRcv(nKeyType, _ip, _port, _timeout);
            string res = string.Empty;
            if (nRet > 0)
            {
                res = DATAGet((int)Common.MSG_ITME_ENUM.ITEM_FILLER2);
            }
            return res;
        }

        private TerminalResponse? TradeParser(int nType)
        {
            // Only parse PG-related fields from the terminal response.
            var resp = new TerminalResponse();

            string auth_date = "";
            string auth_time = "";
            for (int i = 0; i < stTeleData.Length; i++)
            {
                StringBuilder strRet = new StringBuilder(new string('\0', 4096));
                string strKey = stTeleData[i].strNumber;
                int nRet = Common.SMTGetData(1, strKey, strRet);
                if (nRet > 0)
                {
                    if (strKey == "0073") resp.PgResultCode = strRet.ToString();//73 응답코드
                    if (strKey == "0029") resp.PgTid = strRet.ToString(); //29 = TID
                    if (strKey == "0091") resp.PgCardNo = strRet.ToString();//91 카드번호
                    if (strKey == "0064") resp.PgAuthAmt = strRet.ToString();//64 승인금액
                    if (strKey == "0065") resp.PgAuthNo = strRet.ToString();//65 승인번호
                    if (strKey == "0035") auth_time = strRet.ToString();// strKey35 : 승인시간
                    if (strKey == "0036") auth_date = strRet.ToString();// strKey36 : 승인일자
                    if (strKey == "0101") resp.PgResultMsg = strRet.ToString();//0101 결과메시지

                    if (strKey == "0033")
                    {
                        string cardName = strRet.ToString();//33 = 카드사
                                                            // safely get first4 chars as code if available
                        string cardCode = cardName.Length >= 4 ? cardName[..4] : cardName;
                        // treat as card code when it's exactly4 digits
                        if (cardCode.Length == 4 && int.TryParse(cardCode, out _))
                        {
                            resp.PgCardCode = cardCode;
                            resp.PgCardName = cardName.Length > 4 ? cardName[4..] : cardName;
                        }
                        else
                        {
                            resp.PgCardName = cardName;
                        }
                    }
                    string strMSG = string.Format("[{0}] <{1}>", strKey, strRet);
                    //MainWindow.LogWrite(strMSG);
                    //_logger?.Invoke(strMSG);
                }
            }
            resp.PgAuthDate = $"{auth_date} {auth_time}";

            return resp;
        }


        // Wrapper for setting data
        private void DATASet(int nIdx, string strValue)
        {
            string strKEY = stTeleData[nIdx].strNumber;
            Common.SMTSetData(strKEY, strValue);
        }

        // Wrapper for getting data
        private string DATAGet(int nIdx)
        {
            string strKEY = stTeleData[nIdx].strNumber;
            StringBuilder strRet = new StringBuilder(new string('\0', 4096));
            int nRet = Common.SMTGetData(1, strKEY, strRet);
            if (nRet > 0)
            {
                string strMSG = $"[{strKEY}] <{strRet}>";
                //_logger?.Invoke(strMSG);
                //MainWindow.LogWrite(strMSG);
            }
            return strRet.ToString() ?? string.Empty;
        }

        private readonly (int idx, string strNumber)[] stTeleData =
        {
            ((int)Common.MSG_ITME_ENUM.ITEM_BCC, "0001" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_DDC_CODE, "0002" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TELEGRAM_ETX, "0003" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_FILLER1, "0004" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_FILLER2, "0005" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TELEGRAM_FS, "0006" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_MASTERKEY_IDX, "0007" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TELEGRAM_STX, "0008" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SAM_ID, "0009" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SW_VERSION, "0010" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_VERSION_INFO, "0011" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_WORKING_KEY, "0012" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_FRANCHISE_INFO, "0013" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_FRANCHISE_NAME, "0014" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_FRANCHISE_ID, "0015" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_FRANCHISE_TELEPHONE, "0016" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_FRANCHISE_ADDRESS, "0017" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_AVAILABLE_SCORES, "0018" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TRADE_UNIQUE_ID, "0019" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TRADE_UNIQUE_ID_13, "0020" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TRADE_SEPARATE_CODE, "0021" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_DEAL_DATE_TIME, "0022" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_AFTER_TRADE_BALANCE, "0023" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_PAYMENT_DIVISION, "0024" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_ADD_TAX_AMOUNT, "0025" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_MEACHINE_SERIAL_NUMBER, "0026" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_RANDOM_NUMBER, "0027" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_ACCRUE_SCORES, "0028" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TERMINAL_NUMBER, "0029" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TERMINAL_VERSION, "0030" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_PERSON_NAME, "0031" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_REPRESENTATIVE_PERSON, "0032" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_PURCHASE, "0033" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_PURCHASE_NAME, "0034" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SALES_TIME, "0035" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SALES_DATE, "0036" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_HEADER, "0037" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_MISS_PAGE_COUNT, "0038" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_ISSUE, "0039" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_ISSUE_NAME, "0040" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_OCCUR_SCORES, "0041" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BONUS_PURCHASE, "0042" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BONUS_ISSUE, "0043" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BONUS_USED_SEPARATE, "0044" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BONUS_APPROVAL_ID, "0045" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BONUS_RESPONSE_CODE, "0046" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BONUS_INFO, "0047" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BONUS_OUTPUT_MSG, "0048" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BONUS_SEPARATE, "0049" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BONUS_CARD_NUMBER, "0050" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SERVICE_CHARGE, "0051" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_ADD_INFO_SEPARATE, "0052" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_PASSWORD, "0053" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_NUMBER, "0054" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SIGN_IMAGE_DATA, "0055" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SIGNPAD_ID, "0056" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_GOOD_INFO, "0057" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SIGN_SET, "0058" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SIGN_IMAGE_INFO, "0059" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SERVER_TRADE_DATE, "0060" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SERVICE_SEPARATE, "0061" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SERVICE_TYPE, "0062" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TAX, "0063" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_APPROVAL_AMOUNT, "0064" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_APPROVAL_ID, "0065" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_DIVISION, "0066" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_RECEIPT_PRINT_TYPE, "0067" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SALE_DATA_POS_NO, "0068" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_REQUEST_NUMBER, "0069" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_REQUEST_CODE, "0070" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BASE_TRADE_DATE, "0071" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_EXPIRY_DATE, "0072" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_RESPONSE_CODE, "0073" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_IMAGE_DATA, "0074" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_PRINT_MSG, "0075" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SAVE_INDEX, "0076" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_IMAGE_NAME, "0077" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BALANCE, "0078" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TELEGRAM_SIZE, "0079" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_RECEIPT_TITLE, "0080" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_INFO_CHANGE_WORK, "0081" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_PAYMENT_LIST, "0082" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_PAYMENT_TIME, "0083" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_PAYMENT_DATE, "0084" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_NORMAL_CHECK_RESPONSE_TIME, "0085" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_TOTAL_BUY_AMOUNT_AND, "0086" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_WITHDRAWAL_AMOUNT, "0087" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_OUTPUT_DATA, "0088" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_OUTPUT_MSG, "0089" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CASH_CANCEL_REASON, "0090" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CARD_NUMBER, "0091" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_COUPON_NUMBER, "0092" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_ITEM_NAME, "0093" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_INSTALLMENT_PERIOD_USED_CHECK, "0094" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_INSTALLMENT_PERIOD, "0095" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_HASH_CODE, "0096" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CASH_APPROVAL_TYPE, "0097" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_DISPLAY_MSG_1, "0098" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_DISPLAY_MSG_2, "0099" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_DISPLAY_MSG_3, "0100" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_DISPLAY_MSG, "0101" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_STATE_CODE, "0102" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_OCCUR_SCORES_BEFORE, "0103" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CHECK_SEPARATE, "0104" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CHECK_INFO, "0105" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CHECK_DATE, "0106" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CHECK_CODE, "0107" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CHECK_AMOUNT, "0108" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CAT_PORT, "0109" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CAT_BPS, "0110" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SIGNPAD_TYPE, "0111" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SIGNPAD_PORT, "0112" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_SIGNPAD_BPS, "0113" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_OPERATION_METHOD, "0114" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_LINKED_TRADE_DISPLAY, "0115" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BARCODE_GOODS_NUMBER, "0116" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_CURRENCY_CODE, "0117" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_STORE_CODE, "0118" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_01, "0119" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_02, "0120" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_03, "0121" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_04, "0122" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_05, "0123" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_06, "0124" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_07, "0125" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_08, "0126" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_09, "0127" ),
            ((int)Common.MSG_ITME_ENUM.ITEM_BUSINESS_INFO_10, "0128" ),
            ((int)(-1), "END"),
        };
    }

    public class TerminalResponse
    {
        public string PgResultCode { get; set; } = string.Empty; //0073
        public string PgTid { get; set; } = string.Empty; //0029
        public string PgCardCode { get; set; } = string.Empty; // first 4 chars of 0033
        public string PgCardName { get; set; } = string.Empty; //0033
        public string PgCardNo { get; set; } = string.Empty; //0091
        public string PgAuthAmt { get; set; } = string.Empty; //0064
        public string PgAuthNo { get; set; } = string.Empty; //0065
        public string PgAuthDate { get; set; } = string.Empty; // combined0036 +0035
        public string PgResultMsg { get; set; } = string.Empty; //0101
    }

    public class PaymentResult
    {
        public bool Success { get; set; }
        public TerminalResponse? TerminalResponse { get; set; }
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string RawData { get; set; } = string.Empty;
    }
}
