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
using System.Data;

namespace QuanLyBanHang_New
{
    public partial class rptxDanhSachPhieuBanHang : DevExpress.XtraReports.UI.XtraReport
    {

        public rptxDanhSachPhieuBanHang()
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
            lblLinhVucKD.Text = Item.Company_Business;
            if (Item.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        public void Export_DataBinding()
        {
            colMaHoaDon.DataBindings.Add("Text", DataSource, "Bill_Number");
            colMaKH.DataBindings.Add("Text", DataSource, "Code");          
            colTenKhachHang.DataBindings.Add("Text", DataSource, "Customer_Name");          
            colDienThoai.DataBindings.Add("Text", DataSource, "NumberPhone");
            colNgayBan.DataBindings.Add("Text", DataSource, "Date_Export",Config._FormatDate);
            colNguoiBan.DataBindings.Add("Text", DataSource, "UserName");
            colTongTien.DataBindings.Add("Text", DataSource, "TotalAmount", Config._FormatNumber_Dynamic);
            colThanhToan.DataBindings.Add("Text", DataSource, "Payment", Config._FormatNumber_Dynamic);
            colGhiChu.DataBindings.Add("Text", DataSource, "Notes");
          
        }       
      
        int i = 0;
        decimal TongTienHang = 0;
        decimal TongTienThanhToan = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
         
            decimal TienHang = 0;
            decimal ThanhToan = 0;
            decimal.TryParse(((DataRowView)GetCurrentRow()).Row["TotalAmount"].ToString(), out TienHang);
            decimal.TryParse(((DataRowView)GetCurrentRow()).Row["Payment"].ToString(), out ThanhToan);
            TongTienHang += TienHang;
            TongTienThanhToan += ThanhToan;
        }

        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            colTongTienHang.Text = string.Format(Config._FormatNumber, TongTienHang);
            colTongTienThanhToan.Text = string.Format(Config._FormatNumber, TongTienThanhToan);
            DateTime MyTime = DateTime.Now;
            lblNgayIn.Text = MyTime.Hour.ToString() + ":" + MyTime.Minute.ToString() + " Ngày " + MyTime.ToString("dd/MM/yyyy");
        }
      
    }
}
