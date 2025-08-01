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
    public partial class rptxPhieuTraHangNCC : DevExpress.XtraReports.UI.XtraReport
    {
        public rptxPhieuTraHangNCC()
        {
            InitializeComponent();
            Export_DataBinding();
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

        }
        public void Export_DataBinding()
        {
            lblPhieu.DataBindings.Add("Text", DataSource, "Bill_Number");
            lblNgay.DataBindings.Add("Text", DataSource, "Date_ReturnProvider", Config._FormatDate);
            lblTenKhachHang.DataBindings.Add("Text", DataSource, "Provider_Name");
            lblDiaChiKH.DataBindings.Add("Text", DataSource, "Provider_Address");
            lblDienThoaiKH.DataBindings.Add("Text", DataSource, "NumberPhone");         
            colTenSanPham.DataBindings.Add("Text", DataSource, "Product_Name");
            colDoDay.DataBindings.Add("Text", DataSource, "CategoryName_Li");
            colGhiChu.DataBindings.Add("Text", DataSource, "DetailNotes");
            colDVT.DataBindings.Add("Text", DataSource, "Unit_Name");
            colSoLuong.DataBindings.Add("Text", DataSource, "Quantity", Config._FormatNumber_2);
            colDonGia.DataBindings.Add("Text", DataSource, "Price_ReturnProvider", Config._FormatNumber);
            colThanhTien.DataBindings.Add("Text", DataSource, "Amount", Config._FormatNumber);
            colTongTienTruocThue.DataBindings.Add("Text", DataSource, "Amount", Config._FormatNumber);
            colTongTienTruocThue.Summary = new XRSummary(SummaryRunning.Group, SummaryFunc.Sum, Config._FormatNumber);
            colThueVAT.DataBindings.Add("Text", DataSource, "VAT",Config._FormatNumber_2);
            lblGhiChu.DataBindings.Add("Text", DataSource, "Notes");
  

        }       
      
        int i = 0;
        decimal TongTienThue = 0;
        decimal TongTienTruocThue = 0;
        decimal TongTienSauThue = 0;

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            decimal ThanhTien = 0;
            decimal.TryParse(GetCurrentColumnValue("Amount").ToString(), out TongTienTruocThue);
            TongTienTruocThue += ThanhTien;
            decimal VAT = 0;
            decimal TienThue = 0;
            decimal.TryParse(((DataRowView)GetCurrentRow()).Row["VAT"].ToString(), out VAT);
            TienThue = TongTienTruocThue * (VAT / 100);
            TongTienThue += TienThue;
            TongTienSauThue += (TongTienTruocThue + TienThue);
            TongTienSauThue = System.Math.Round(TongTienSauThue, 0, MidpointRounding.AwayFromZero);
            colTienThue.Text = string.Format(Config._FormatNumber, TongTienThue);
            colTongTienSauThue.Text = string.Format(Config._FormatNumber, TongTienSauThue);
            colTienChu.Text = new Common().ChuyenSo(Convert.ToDecimal(TongTienSauThue).ToString());

        }
        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
           
          
        }
      
    }
}
