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
    public partial class rptxDanhSachCongNo : DevExpress.XtraReports.UI.XtraReport
    { 
        public rptxDanhSachCongNo()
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
            lblNgayLapPhieu.Text = string.Format(DateTime.Now.ToString(), Config._FormatDate);
            if (Item.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }

        }
        public void Export_DataBinding()
        {                  
            colMaKH.DataBindings.Add("Text", DataSource, "Code");
            colTenKh.DataBindings.Add("Text", DataSource, "Customer_Name");
            colDiaChi.DataBindings.Add("Text",DataSource,"Address");
            colDienThoai.DataBindings.Add("Text", DataSource, "NumberPhone");
            //colDauKy.DataBindings.Add("Text", DataSource, "TotalAmount2", Config._FormatNumber);
            colDauKy.DataBindings.Add("Text", DataSource, "TotalDebts2", Config._FormatNumber);
            colNoTK.DataBindings.Add("Text", DataSource, "TotalAmount", Config._FormatNumber);
            colCoTK.DataBindings.Add("Text", DataSource, "TotalPayment", Config._FormatNumber);
            colNoCK.DataBindings.Add("Text", DataSource, "TotalDebts", Config._FormatNumber);   
        }       
      
        int i = 0;
        decimal TongNo = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            TongNo += (decimal)GetCurrentColumnValue("TotalDebts"); 
            colTongCongConNo.Text = string.Format(Config._FormatNumber, TongNo);
        }
    
      
    }
}
