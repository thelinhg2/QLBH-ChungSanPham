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
    public partial class rptxDanhSachCongNoNCC : DevExpress.XtraReports.UI.XtraReport
    {
        public rptxDanhSachCongNoNCC()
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
            colMaKH.DataBindings.Add("Text", DataSource, "Provider_ID");
            colTenKh.DataBindings.Add("Text", DataSource, "Provider_Name");
            colDiaChi.DataBindings.Add("Text",DataSource,"Provider_Address");
            colDienThoai.DataBindings.Add("Text", DataSource, "NumberPhone");
            colTongNo.DataBindings.Add("Text", DataSource, "TotalDebts", Config._FormatNumber);
            colDaThanhToan.DataBindings.Add("Text", DataSource, "TotalPayment", Config._FormatNumber);
            colConNo.DataBindings.Add("Text", DataSource, "Debts", Config._FormatNumber); 
  
        }       
      
        int i = 0;
        decimal TongNo = 0, TongCo = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            decimal TongCongNo = 0;
            decimal No = 0, Co = 0;
            decimal.TryParse(GetCurrentColumnValue("TotalDebts").ToString(), out No);
            TongNo += No;
            decimal.TryParse(GetCurrentColumnValue("TotalPayment").ToString(), out Co);
            TongCo += Co;
            colTongCongNo.Text  = string.Format(Config._FormatNumber, TongNo);
            colTongCongThanhToan.Text = string.Format(Config._FormatNumber, TongCo);
            TongCongNo = TongNo - TongCo;
            TongCongNo = Math.Round(TongCongNo, 0, MidpointRounding.AwayFromZero);          
            colTongCongConNo.Text = string.Format(Config._FormatNumber, TongCongNo);      
     
        }
    
      
    }
}
