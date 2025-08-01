using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
namespace Business
{
    public class Config
    {
        public static int _MaxDecimal = 12;
        public static int _MaxInt = 7;
        public static int _MaxCustom = 18;
        public static string _FormatNumber = "{0:0,0}";
        public static string _FormatNumber_2 = "{0:0.00}";
        public static string _FormatNumber_Dynamic = "{0:0,0.####}";
        public static string _CultureInfo = "vi-VN";
        public static string _FormatDate = "{0:dd/MM/yyy}";
        public static string _FormatImages = "Image Files(*.bmp;*.jpg;*.gif;*.png;*.ico)| (*.bmp;*.jpg;*.gif;*.png;*.ico)";
        public static string _Version="05-10-2024";      
        public static DateTime _GetDatetimeError = new DateTime(1900, 1, 1);
        public static int _AgeCitizens = 18;
        public static int _DateOfIssueIdentificationNumber = 14;
        public static DateTime _DatetimeNow = DateTime.Now;
        public static bool Edit = false;
        public static int DateEdit = 3;
        public static int DateAdd = 7;
        public static bool IsSoLuongAm = false;
        public static bool EditInventoriesBegin = true;
        public static DateTime DateNow = DateTime.Now;
        public static bool GhiNhoChietKhau = false;
        public static bool AmKho = false;
        public static bool TuDongQuyDoi = false;
        public static bool QuanLyGiaTungNguoi = false;
        public static bool CapNhatGiaMoiNhat = false;
        public static bool HienThiCanhBao = false;
        public static bool ChoPhepKhachHangTrungSoDienThoai = true;
        public static bool IsDanhMucCRM = false;
        public static User_Dto _UserInfo = null;
        public static int _LamTronSoLuong = 2;
        public static int _LamTronThanhTien = 2;
        public static int _LamTronTongCong = 0;
        public static int ChiNhanhID = 0;
        public static int Temp = 0;
        public static List<List_Dto> lstDonViVanChuyen = null;
        public static List<List_Dto> lstLaiXe = null;
      
    }
}
