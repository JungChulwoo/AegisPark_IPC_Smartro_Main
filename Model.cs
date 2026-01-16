using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Media;

namespace SMTWpfApp
{
    public enum ZoneSchMode
    {
        Default,
        FromMain,
        PrePay
    }

    public class PrePayData
    {
        public string ZoneCode { get; set; }
        public string ZoneNumber { get; set; }
        public DateTime EntranceDate { get; set; }
        public string PhoneNumber { get; set; }
        public int Time { get; set; }
        public int Price { get; set; }
        public PrePayData()
        {
            ZoneCode = string.Empty;
            ZoneNumber = string.Empty;
            EntranceDate = DateTime.MinValue;
            PhoneNumber = string.Empty;
            Time = 0;
            Price = 0;
        }

        public void Clear()
        {
            ZoneCode = string.Empty;
            PhoneNumber = string.Empty;
            Time = 0;
            Price = 0;
        }
    }


    public class CallPreResultModel
    {
        public string site { get; set; }
        public string zone { get; set; }
        public string date { get; set; }
        public string phone { get; set; }
        public string pg_tid { get; set; }
        public string pg_auth_no { get; set; }
        public string pg_auth_amt { get; set; }
        public string pg_auth_cd { get; set; }
        public string pg_auth_date { get; set; }
        public string pg_card_code { get; set; }
        public string pg_card_name { get; set; }
        public string pg_card_no { get; set; }
        public string pg_result_code { get; set; }
        public string pg_result_msg { get; set; }
        public CallPreResultModel()
        {
            site = string.Empty;
            zone = string.Empty;
            date = string.Empty;
            phone = string.Empty;
            pg_tid = string.Empty;
            pg_auth_no = string.Empty;
            pg_auth_amt = string.Empty;
            pg_auth_cd = string.Empty;
            pg_auth_date = string.Empty;
            pg_card_code = string.Empty;
            pg_card_name = string.Empty;
            pg_card_no = string.Empty;
            pg_result_code = string.Empty;
            pg_result_msg = string.Empty;
        }
    }

    public class AegisConfig
    {
        public bool IsDisable { get; set; }
        public string KioskNo { get; set; }
        public string SiteCode { get; set; }
        public string KioskType { get; set; }
        public string FirstShow { get; set; }
        public string CloseCode { get; set; }
        public string TID { get; set; }
        // 메인/탑 이미지
        public ImageBrush? ImageMain { get; set; }
        public ImageBrush? ImageSub { get; set; }

        // 조회실패 페이지(차번,주차면)
        public ImageBrush? ImageZoneSchFail { get; set; }
        public ImageBrush? ImageCarnumSchFail { get; set; }

        public string ImageMainUrl { get; set; }
        public string ImageSubUrl { get; set; }

        public int PrePayTime { get; set; }
        public int PrePayPrice { get; set; }

        // PG사 타입 (0:없음, 1:T1, 2:T2, 3:T3)
        public int PGType { get; set; }

        public AegisConfig()
        {
            IsDisable = false;
            KioskNo = string.Empty;
            SiteCode = string.Empty;
            KioskType = string.Empty;
            FirstShow = string.Empty;
            CloseCode = string.Empty;
            TID = string.Empty;
            ImageMainUrl = string.Empty;
            ImageSubUrl = string.Empty;
            PrePayTime = 0;
            PrePayPrice = 0;

            PGType = 0;     // PG사 타입 (0:없음, 1:T1, 2:T2, 3:T3)
        }
    }

    public class ApiImageModel
    {
        public bool result { get; set; }
        public string msg { get; set; }
        public string main_image { get; set; }
        public string sub_image { get; set; }
        public long? main_image_size { get; set; }
        public long? sub_image_size { get; set; }

        public ApiImageModel()
        {
            result = false;
            msg = string.Empty;
            main_image = string.Empty;
            sub_image = string.Empty;
            main_image_size = null;
            sub_image_size = null;
        }
    }

    public class ApiZoneSearchList
    {
        public string site { get; set; }
        public string zone { get; set; }
        public string locker { get; set; }
        public string carnum { get; set; }
        public bool ismember { get; set; }
        public string dummy { get; set; }

        public ApiZoneSearchList()
        {
            site = string.Empty;
            zone = string.Empty;
            locker = string.Empty;
            carnum = string.Empty;
            ismember = false;
            dummy = string.Empty;
        }
    }

    public class ApiZoneModel
    {
        public bool result { get; set; }
        public string msg { get; set; }
        public List<ApiZoneSearchList> list { get; set; }

        public ApiZoneModel()
        {
            result = false;
            msg = string.Empty;
            list = new List<ApiZoneSearchList>();
        }
    }


    public class ApiCarNumSearchList
    {
        public string site { get; set; }
        public string zone { get; set; }
        public string locker { get; set; }
        public string carnum { get; set; }
        public bool ismember { get; set; }
        public string dummy { get; set; }
        public ApiCarNumSearchList()
        {
            site = string.Empty;
            zone = string.Empty;
            locker = string.Empty;
            carnum = string.Empty;
            ismember = false;
            dummy = string.Empty;
        }
    }


    public class ApiCarNumModel
    {
        public bool result { get; set; }
        public string msg { get; set; }
        public List<ApiCarNumSearchList> list { get; set; }
        public ApiCarNumModel()
        {
            result = false;
            msg = string.Empty;
            list = new List<ApiCarNumSearchList>();
        }
    }

    

    public class ApiPriceModel
    {
        public bool result { get; set; }
        public string msg { get; set; }
        public bool has_car { get; set; }
        public bool is_duplication { get; set; }
        public string enterance_date { get; set; }
        public string leave_date { get; set; }
        public string total_time { get; set; }
        public string sale_time { get; set; }
        public string real_time { get; set; }
        public int? basic_price { get; set; }
        public int? sale_price { get; set; }
        public int? total_price { get; set; }
        public int? sur_charge { get; set; }
        public string np_ids { get; set; }
        public string sale_string { get; set; }
        public bool is_prepay { get; set; }

        public string phone { get; set; }
        public string sale_min { get; set; }

        public ApiPriceModel()
        {
            result = false;
            msg = string.Empty;
            has_car = false;
            is_duplication = false;
            enterance_date = string.Empty;
            leave_date = string.Empty;
            total_time = string.Empty;
            sale_time = string.Empty;
            real_time = string.Empty;
            basic_price = null;
            sale_price = null;
            total_price = null;
            sur_charge = null;
            np_ids = string.Empty;
            sale_string = string.Empty;
            is_prepay = false;
            phone = string.Empty;
            sale_min = string.Empty;
        }
    }


    public class ApiSaleDataModel
    {
        public string sale_seq { get; set; }
        public string sale_weekdays { get; set; }
        public string sale_name { get; set; }
        public string sale_min { get; set; }
        public string sale_price { get; set; }
        public string sale_rate { get; set; }
        public string use_yn { get; set; }
        public ApiSaleDataModel()
        {
            sale_seq = string.Empty;
            sale_weekdays = string.Empty;
            sale_name = string.Empty;
            sale_min = string.Empty;
            sale_price = string.Empty;
            sale_rate = string.Empty;
            use_yn = string.Empty;
        }
    }


    public class ApiCouponDataModel
    {
        public string cp_seq { get; set; }
        public string cp_billno { get; set; }
        public string cp_min { get; set; }
        public string cp_price { get; set; }
        public string cp_store { get; set; }
        public string cp_name { get; set; }
        public string use_yn { get; set; }
        public ApiCouponDataModel()
        {
            cp_seq = string.Empty;
            cp_billno = string.Empty;
            cp_min = string.Empty;
            cp_price = string.Empty;
            cp_store = string.Empty;
            cp_name = string.Empty;
            use_yn = string.Empty;
        }
    }


    public class ApiSaleInfoModel
    {
        public bool sale_yn { get; set; }
        public string mb_id { get; set; }
        public ApiSaleDataModel sale_data { get; set; }
        public List<ApiCouponDataModel> coupon_list { get; set; }
        public ApiSaleInfoModel()
        {
            sale_yn = false;
            mb_id = string.Empty;
            sale_data = new ApiSaleDataModel();
            coupon_list = new List<ApiCouponDataModel>();
        }
    }

    public class ApiCommInfoModel
    {
        public bool comm_yn { get; set; }
        public string ec_id { get; set; }
        public string ec_sdate { get; set; }
        public string ec_edate { get; set; }
        public bool is_duplication { get; set; }
        public string use_yn { get; set; }
        public ApiCommInfoModel()
        {
            comm_yn = false;
            ec_id = string.Empty;
            ec_sdate = string.Empty;
            ec_edate = string.Empty;
            is_duplication = false;
            use_yn = string.Empty;
        }
    }


    public class ApiCouponModel
    {
        public bool result { get; set; }
        public bool is_auto { get; set; }
        public string msg { get; set; }
        public ApiCommInfoModel comm_info { get; set; }
        public ApiSaleInfoModel sale_info { get; set; }
        public ApiCouponModel()
        {
            result = false;
            is_auto = false;
            msg = string.Empty;
            comm_info = new ApiCommInfoModel();
            sale_info = new ApiSaleInfoModel();
        }
    }


    public class QRCodeDataModel
    {
        public string QRCode { get; set; }
        public string PhoneNum { get; set; }
        public string SaleTime { get; set; }
        public QRCodeDataModel()
        {
            QRCode = string.Empty;
            PhoneNum = string.Empty;
            SaleTime = string.Empty;
        }
    }


    public class CallPriceModel
    {
        public string sch_type { get; set; }
        public string site { get; set; }
        public string zone { get; set; }
        public string leave_date { get; set; }
        public string mb_id { get; set; }
        public string use_sale { get; set; }
        public string str_type { get; set; }
        public List<ApiCouponDataModel> coupon_list { get; set; }
        public CallPriceModel()
        {
            sch_type = "N";
            site = string.Empty;
            zone = string.Empty;
            leave_date = string.Empty;
            mb_id = string.Empty;
            use_sale = string.Empty;
            str_type = string.Empty;
            coupon_list = new List<ApiCouponDataModel>();
        }
    }


    public class CallResultModel
    {
        public string site { get; set; }
        public string zone { get; set; }
        public string leave_date { get; set; }
        public string mb_id { get; set; }
        public string use_sale { get; set; }
        public string pg_tid { get; set; }
        public string pg_auth_no { get; set; }
        public string pg_auth_amt { get; set; }
        public string pg_auth_cd { get; set; }
        public string pg_auth_date { get; set; }
        public string pg_card_code { get; set; }
        public string pg_card_name { get; set; }
        public string pg_card_no { get; set; }
        public string pg_result_code { get; set; }
        public string pg_result_msg { get; set; }
        public string sur_price { get; set; }
        public string np_ids { get; set; }
        public bool is_prepay { get; set; }
        public ApiCommInfoModel comm_data { get; set; }
        public List<ApiCouponDataModel> coupon_list { get; set; }
        public CallResultModel()
        {
            site = string.Empty;
            zone = string.Empty;
            leave_date = string.Empty;
            mb_id = string.Empty;
            use_sale = string.Empty;
            pg_tid = string.Empty;
            pg_auth_no = string.Empty;
            pg_auth_amt = string.Empty;
            pg_auth_cd = string.Empty;
            pg_auth_date = string.Empty;
            pg_card_code = string.Empty;
            pg_card_name = string.Empty;
            pg_card_no = string.Empty;
            pg_result_code = string.Empty;
            pg_result_msg = string.Empty;
            sur_price = string.Empty;
            np_ids = string.Empty;
            is_prepay = false;
            comm_data = new ApiCommInfoModel();
            coupon_list = new List<ApiCouponDataModel>();
        }

    }

    public class ParkingDataModel
    {
        public string ZoneCode { get; set; }
        public string ZoneNumber { get; set; }
        public string CarNumber { get; set; }
        public string EnteranceDate { get; set; }
        public string LeaveDate { get; set; }
        public int? BasicPrice { get; set; }
        public int? SalePrice { get; set; }
        public int? TotalPrice { get; set; }
        public int? SurCharge { get; set; }
        public string NpIDs { get; set; }
        public string ParkingTime { get; set; }
        public string MbID { get; set; }
        public string EcID { get; set; }
        public string CommData { get; set; }
        public string SaleData { get; set; }
        public string CouponList { get; set; }
        public string PGRes { get; set; }
        public bool IsPrepay { get; set; }
        public ParkingDataModel()
        {
            ZoneCode = string.Empty;
            ZoneNumber = string.Empty;
            CarNumber = string.Empty;
            EnteranceDate = string.Empty;
            LeaveDate = string.Empty;
            BasicPrice = null;
            SalePrice = null;
            TotalPrice = null;
            SurCharge = null;
            NpIDs = string.Empty;
            ParkingTime = string.Empty;
            MbID = string.Empty;
            EcID = string.Empty;
            CommData = string.Empty;
            SaleData = string.Empty;
            CouponList = string.Empty;
            PGRes = string.Empty;
        }

        public void Clear()
        {
            ZoneCode = string.Empty;
            ZoneNumber = string.Empty;
            CarNumber = string.Empty;
            EnteranceDate = string.Empty;
            LeaveDate = string.Empty;
            BasicPrice = null;
            SalePrice = null;
            TotalPrice = null;
            ParkingTime = string.Empty;
            MbID = string.Empty;
            EcID = string.Empty;
            CommData = string.Empty;
            SaleData = string.Empty;
            CouponList = string.Empty;
            PGRes = string.Empty;
        }
    }
}
