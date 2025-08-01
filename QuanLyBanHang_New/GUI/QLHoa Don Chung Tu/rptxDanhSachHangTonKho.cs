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
    public partial class rptxDanhSachHangTonKho : DevExpress.XtraReports.UI.XtraReport
    {
        public rptxDanhSachHangTonKho()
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
            colTenKho.DataBindings.Add("Text", DataSource, "Warehouse_Name");
            colMaSP.DataBindings.Add("Text", DataSource, "Product_ID");
            colTenSanPham.DataBindings.Add("Text",DataSource,"Product_Name");
            colKichThuoc.DataBindings.Add("Text", DataSource, "Category_Li");
            colDVT.DataBindings.Add("Text", DataSource, "UnitName_Li", Config._FormatNumber);
            colSoLuong.DataBindings.Add("Text", DataSource, "Quantity", Config._FormatNumber);
            colDiaChi.DataBindings.Add("Text", DataSource, "Warehouse_Address", Config._FormatNumber); 
  
        }       
      
        int i = 0;

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();           
        }
    
      
    }
}
