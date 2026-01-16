using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMTWpfApp
{
    internal class SmartroResultCodes
    {
        public Dictionary<string, string> ResultCode = new Dictionary<string, string>();
        public Dictionary<int, string> ErrorCode = new Dictionary<int, string>();
        public SmartroResultCodes() {
            ResultCode.Add("FE", "카드 인식 실패 (IC인식/MS리딩 다 실패)");
            ResultCode.Add("FF", "거래실패 (Application 처리 실패)");
            ResultCode.Add("CB", "FallBack Fail (비 정상적 Fall back Case)");
            ResultCode.Add("F2", "카드 application 없음 (Card 대기 Time Out)");
            ResultCode.Add("F9", "Invalid Command (Command ID 없음)");
            ResultCode.Add("F8", "Invalid Data (입력 DATA 불량)");
            ResultCode.Add("EA", "Input Timeout(복수카드 선택, Offline PinInput 대기등)");
            ResultCode.Add("EB", "리더기 장비 이상 (무결성 검증 실패 상태)");
            ResultCode.Add("EC", "IC카드 제거 요망");
            ResultCode.Add("ED", "암호화 키 교환 요망");
            ResultCode.Add("EE", "암호화 Pin 처리 실패");
            ResultCode.Add("S1", "사인패드장치에러");
            ResultCode.Add("L1", "환경파일없음");
            ResultCode.Add("E0", "환경설정오류");
            ResultCode.Add("L2", "인증파일없음");
            ResultCode.Add("L3", "인증오류");
            ResultCode.Add("L0", "환경, 인증파일없음");
            ResultCode.Add("D0", "단말기 포트 미설정");
            ResultCode.Add("D1", "무결성오류");
            ResultCode.Add("W0", "워킹키 오류");
            ResultCode.Add("OE", "OCX 오류");
            ResultCode.Add("D9", "전문오류");
            ResultCode.Add("UC", "사용자취소");
            ResultCode.Add("NR", "초기상태가 아님");
            ResultCode.Add("AE", "이미 실행중");
            ResultCode.Add("VR", "VCAT 재실행 요망");
            ResultCode.Add("IC", "서버통신중 초기화 불가");


            ErrorCode.Add(100, "응답 없는 거래");
            ErrorCode.Add(1, "정상");
            ErrorCode.Add(0, "알수없음");
            ErrorCode.Add(-1, "일반 오류");
            ErrorCode.Add(-50, "거래 Type 없음");
            ErrorCode.Add(-51, "거래 종류 없음");
            ErrorCode.Add(-52, "서버 전문 생성 실패");
            ErrorCode.Add(-53, "서비스 유형 없음");
            ErrorCode.Add(-54, "OLD API 거래 지원 안함");
            ErrorCode.Add(-100, "NACK 수신");
            ErrorCode.Add(-101, "FF 수신(사용자 취소)");
            ErrorCode.Add(-102, "ETX 수신 실패");
            ErrorCode.Add(-103, "잘못된 DATA 수신");
            ErrorCode.Add(-104, "수신 Timeout");
            ErrorCode.Add(-105, "통신 TYpe 오류");
            ErrorCode.Add(-150, "BMP 경로 없음");
            ErrorCode.Add(-151, "BMP Open 실패");
            ErrorCode.Add(-152, "BMP Read 실패");
            ErrorCode.Add(-153, "Image Size 5000 Byte 넘음");
            ErrorCode.Add(-154, "Image 가로 500 보다 큼");
            ErrorCode.Add(-155, "Image 세로 120 보다 큼");
            ErrorCode.Add(-156, "Image 변경 Size 8000 Byte 보다 큼");
            ErrorCode.Add(-157, "Base 64 Decode 실패");
            ErrorCode.Add(-158, "Uncomplress 실패");
            ErrorCode.Add(-159, "Working Key 16 Byte 안되거나 없음");
            ErrorCode.Add(-160, "Master Key Index 0 ~ 9 가 아님");
            ErrorCode.Add(-200, "단말기 프린트 이미지 Open 실패");
            ErrorCode.Add(-201, "단말기 프린트 이미지 사이즈 오류");
            ErrorCode.Add(-202, "단말기 메모리오류");
            ErrorCode.Add(-203, "단말기 프린트 이미지 읽기 실패");
            ErrorCode.Add(-204, "단말기 BMP Color 1 BIT 색상 아님");
            ErrorCode.Add(-500, "Serial Open Fail");
            ErrorCode.Add(-501, "Serial Thread 생성 실패");
            ErrorCode.Add(-600, "TCP NOT OPEN");
            ErrorCode.Add(-601, "TCP Event 생성 실패");
            ErrorCode.Add(-602, "TCP Thread 생성 실패");
            ErrorCode.Add(-603, "TCP Connect 실패");
            ErrorCode.Add(-604, "TCP Select Timeout");
            ErrorCode.Add(-605, "TCP FDISSET 실패");
            ErrorCode.Add(-606, "TCP GETSOCKOPT 실패");
            ErrorCode.Add(-607, "TCP WSASTARTUP 실패");
            ErrorCode.Add(-608, "TCP Invalid Socket");
            ErrorCode.Add(-609, "TCP SETSOCKOPT 실패");
            ErrorCode.Add(-610, "TCP 전송 실패");
            ErrorCode.Add(-611, "TCP 수신 Timeout");
            ErrorCode.Add(-612, "TCP 수신 Select");
            ErrorCode.Add(-613, "TCP Header 수신 실패");
            ErrorCode.Add(-614, "TCP DATA 수신 실패");
            ErrorCode.Add(-615, "TCP 수신 길이 0");
            ErrorCode.Add(-616, "TCP 시도 오류");
            ErrorCode.Add(-617, "TCP IP 길이 오류");
            ErrorCode.Add(-618, "TCP THREAD 생성 안됨");
        }
    }
}
