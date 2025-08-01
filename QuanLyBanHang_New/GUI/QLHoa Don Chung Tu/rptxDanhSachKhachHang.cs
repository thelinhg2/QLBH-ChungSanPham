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
    public partial class rptxDanhSachKhachHang : DevExpress.XtraReports.UI.XtraReport
    {
        
        public rptxDanhSachKhachHang()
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
            colMaKhachHang.DataBindings.Add("Text", DataSource, "Code");     
            colTenKhachHang.DataBindings.Add("Text", DataSource, "Customer_Name");
            colEmail.DataBindings.Add("Text", DataSource, "Email",Config._FormatNumber_2);
            colDienThoai.DataBindings.Add("Text", DataSource, "NumberPhone");
            colDiaChi.DataBindings.Add("Text", DataSource, "Address");        
          
        }       
      
        int i = 0;       
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString(); 
        }

        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
          
        }
      
    }
}
