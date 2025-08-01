using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using DataAcess;
using Dto;
using System.Data;
using System.Collections.Generic;
using Business;
using System.Windows.Forms;


namespace QuanLyBanHang_New
{
    public partial class rptxChiTietCongNoNCC : DevExpress.XtraReports.UI.XtraReport
    {
        int _Provider_ID = 0;
        public rptxChiTietCongNoNCC ()
        {
            InitializeComponent();
            DetailDebts_DataBinding();

        }
        public rptxChiTietCongNoNCC(int Provider_ID)
        {
            InitializeComponent();
            DetailDebts_DataBinding();
            _Provider_ID = Provider_ID;

        }

        private void GroupHeader1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            List<CompanyInfo_Dto> Items = new CompanyInfo_Dao().GetByChiNhanhID(Config.ChiNhanhID);
            var Item = Items[0];
            lblTenCongTy.Text = Item.Company_Name;
            lblDiaChi.Text = Item.Company_Address;
            lblDienThoai.Text = Item.Company_PhoneNumber;
            lblFax.Text = Item.Company_Fax;
            lblLinhVucKD.Text = Item.Company_Business;
            if (Item.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }
            Provider_Dto ProviderInfo = new Provider_Dao().Provider_GetByID(_Provider_ID);
            if (ProviderInfo != null)
            {
                lblMaKh.Text = ProviderInfo.Provider_ID.ToString();
                lblTenKhachHang.Text = ProviderInfo.Provider_Name;
                lblDiaChiKH.Text = ProviderInfo.Provider_Address;
                lblDienThoaiKH.Text = ProviderInfo.NumberPhone;
                lblNgayLapSo.Text = string.Format(Config._FormatDate, Config.DateNow);
            }

        }
        public void DetailDebts_DataBinding()
        {
            colSoPhieu.DataBindings.Add("Text", DataSource, "BillNumber");
            //colNgayLap.DataBindings.Add("Text", DataSource, "DateBill", Config._FormatDate);
            //colNo.DataBindings.Add("Text", DataSource, "TotalAmount", Config._FormatNumber);            
            //colCo.DataBindings.Add("Text", DataSource, "TotalPayment", Config._FormatNumber);  
           
            colDienGiai.DataBindings.Add("Text", DataSource, "Descriptions");         
            colGhiChu.DataBindings.Add("Text", DataSource, "Notes"); 
         
        }       
      
        int i = 0;
   
        decimal TongNo = 0;
        decimal TongCo = 0;
        decimal TongNoPhatSinhTrongKy = 0;
        decimal TongCoPhatSinhTrongKy = 0;
        decimal TongPhiVanChuyen = 0;
        decimal TongPhiVanChuyenTrongKy = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {          
            i = i + 1;
            colSTT.Text = i.ToString();          
            decimal TongCongNo = 0;
            decimal No = 0, Co = 0;            
            decimal.TryParse(GetCurrentColumnValue("TotalAmount").ToString(), out No );
            TongNo += No;         
            decimal.TryParse(GetCurrentColumnValue("TotalPayment").ToString(), out Co);
            TongCo += Co;
            decimal PhiVanChuyen = 0;
            decimal.TryParse(GetCurrentColumnValue("TotalTransportFee").ToString(), out PhiVanChuyen);
            TongPhiVanChuyen += PhiVanChuyen;

            if (GetCurrentColumnValue("Descriptions").ToString() != "Đầu kỳ" && GetCurrentColumnValue("Descriptions").ToString() != "Cuối kỳ")
            {
                TongNoPhatSinhTrongKy += No;
                TongCoPhatSinhTrongKy += Co;
                TongPhiVanChuyenTrongKy += PhiVanChuyen;
            }           

            if (TongNoPhatSinhTrongKy != 0)
            {
                colTongNoPhatSinh.Text = string.Format(Config._FormatNumber, TongNoPhatSinhTrongKy);
            }
            else
            {
                colTongNoPhatSinh.Text = "";
            }
            if (TongCoPhatSinhTrongKy != 0)
            {
                colTongCoPhatSinh.Text = string.Format(Config._FormatNumber, TongCoPhatSinhTrongKy);
            }
            else
            {
                colTongCoPhatSinh.Text = "";
            }
            if (Co != 0)
            {
                colCo.Text = string.Format(Config._FormatNumber, Co);
            }               
            else            
            {
                colCo.Text = "";
            }
            if (PhiVanChuyen != 0)
            {
                 colPhiVanChuyen.Text = string.Format(Config._FormatNumber, PhiVanChuyen);
            }
            else
            {
                colPhiVanChuyen.Text = "";
            }
            if (No != 0)
            {
                colNo.Text = string.Format(Config._FormatNumber, No);
            }
            else
            {
                colNo.Text = "";
            }
            string DateBill = null;
            DateBill = string.Format(Config._FormatDate, Convert.ToDateTime( GetCurrentColumnValue("DateBill").ToString()));
            if (DateBill != "01/01/001")
            {
                colNgayLap.Text = DateBill;
            }
            else
            {
                colNgayLap.Text = "";
            }         
          
            TongCongNo = TongNo - TongCo; 
            TongCongNo = Math.Round(TongCongNo, 0, MidpointRounding.AwayFromZero);
            //hien thi tong cong no tuc thoi 
            if (DateBill != "01/01/001")
            {
                colDuNoTN.Text = string.Format(Config._FormatNumber, TongCongNo);
            }
            else
            {
                colDuNoTN.Text = "";
            }

            if (TongCongNo < 0)
            {
                TongCongNo = Math.Abs(TongCongNo);
                colDuNoCuoiKy_Co.Text = string.Format(Config._FormatNumber, TongCongNo);
                colDuNoCuoiKy_No.Text = "";
            }
            else
            {
                colDuNoCuoiKy_No.Text = string.Format(Config._FormatNumber, TongCongNo);
                colDuNoCuoiKy_Co.Text = "";
            }
            colDuNoBangChu.Text = new Common().ChuyenSo(TongCongNo.ToString());
            // loai bo so 0 trong cac dong rong
            colSoLuong.Text = string.Format(Config._FormatNumber_2, GetCurrentColumnValue("Quantity").ToString());
            colDonGia.Text = string.Format(Config._FormatNumber, decimal.Parse(GetCurrentColumnValue("Price").ToString()));
            colPhiVanChuyen.Text = string.Format(Config._FormatNumber, decimal.Parse(GetCurrentColumnValue("TotalTransportFee").ToString()));
            //colChietKhau.Text = string.Format(Config._FormatNumber_2, GetCurrentColumnValue("Discount").ToString());
            colThanhTien.Text = string.Format(Config._FormatNumber, decimal.Parse( GetCurrentColumnValue("Monetized").ToString()));
            if (GetCurrentColumnValue("BillNumber") != null && GetCurrentColumnValue("BillNumber").ToString().Trim() != "")
            {
                colSoLuong.Text = "";
               // colChietKhau.Text = "";
                colDonGia.Text = "";
                colThanhTien.Text = "";
                colPhiVanChuyen.Text = "";
            }
            if (GetCurrentColumnValue("Descriptions").ToString().Trim() == "Đầu kỳ" || GetCurrentColumnValue("Descriptions").ToString().Trim() == "Cuối kỳ")
            {
                colPhiVanChuyen.Text = "";
                colSoLuong.Text = "";
                //colChietKhau.Text = "";
                colDonGia.Text = "";
                colThanhTien.Text = ""; 
            }

        }   
  
    }
}
