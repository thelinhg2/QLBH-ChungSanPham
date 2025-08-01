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
    public partial class rptxDanhSachChiTietHoaDon : DevExpress.XtraReports.UI.XtraReport
    {
        int _Customer_ID = 0;
        public rptxDanhSachChiTietHoaDon ()
        {
            InitializeComponent();
            DetailDebts_DataBinding();

        }
        public rptxDanhSachChiTietHoaDon(int Customer_ID)
        {
            InitializeComponent();
            DetailDebts_DataBinding();
            _Customer_ID = Customer_ID;

        }

        private void GroupHeader1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            List<CompanyInfo_Dto> Items = new CompanyInfo_Dao().GetByChiNhanhID(Config.ChiNhanhID);
            var Item = Items[0];
            lblTenCongTy.Text = Item.Company_Name;
            lblDiaChi.Text = Item.Company_Address;
            lblDienThoai.Text = Item.Company_PhoneNumber;
            lblLinhVucKD.Text = Item.Company_Business;
            if (Item.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }

        }
        public void DetailDebts_DataBinding()
        {
            colSoPhieu.DataBindings.Add("Text", DataSource, "BillNumber");                    
            colTenKhachHang.DataBindings.Add("Text", DataSource, "Descriptions");         
            colGhiChu.DataBindings.Add("Text", DataSource, "Notes"); 
         
        }       
      
        int i = 0;

        decimal TongCong = 0;
       
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {          
            i = i + 1;
            colSTT.Text = i.ToString();
            decimal No = 0;     
            decimal.TryParse(GetCurrentColumnValue("TotalAmount").ToString(), out No );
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
            colSoLuong.Text = string.Format(Config._FormatNumber_2, GetCurrentColumnValue("Quantity").ToString());
            colDonGia.Text = string.Format(Config._FormatNumber, decimal.Parse(GetCurrentColumnValue("Price").ToString())); 
            colCK.Text = string.Format(Config._FormatNumber_2, GetCurrentColumnValue("Discount").ToString());
            colThanhTien.Text = string.Format(Config._FormatNumber, decimal.Parse(GetCurrentColumnValue("TotalAmount").ToString()));
            if (GetCurrentColumnValue("BillNumber") != null && GetCurrentColumnValue("BillNumber").ToString().Trim() != "")
            {
                colSoLuong.Text = "";
                colCK.Text = "";
                colDonGia.Text = "";
               // colThanhTien.Text = ""; 
                TongCong += No;
                txtTongCong.Text = string.Format(Config._FormatNumber_Dynamic, TongCong);
            }
           

        }   
  
    }
}
