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
    public partial class rptxPhieuNhapHangNoiBo : DevExpress.XtraReports.UI.XtraReport
    {
        public rptxPhieuNhapHangNoiBo()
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
            lblNgay.DataBindings.Add("Text", DataSource, "Date_Import", Config._FormatDate);
            lblTenNhaCC.DataBindings.Add("Text", DataSource, "Provider_Name");
            lblMaNCC.DataBindings.Add("Text", DataSource, "Provider_ID");
            lblDiaChiNCC.DataBindings.Add("Text", DataSource, "Provider_Address");
            lblDienThoaiNCC.DataBindings.Add("Text", DataSource, "NumberPhone");
            lblNgayMua.DataBindings.Add("Text", DataSource, "Date_Payment", Config._FormatDate);         
            colTenSanPham.DataBindings.Add("Text", DataSource, "Product_Name");
            colSoLuong.DataBindings.Add("Text", DataSource, "Quantity",Config._FormatNumber_2);
            colGhiChu.DataBindings.Add("Text", DataSource, "DetailNotes");
            colDVT.DataBindings.Add("Text", DataSource, "Unit_Name");
            colTrongLuong.DataBindings.Add("Text", DataSource, "Weight",Config._FormatNumber);
            lblGhiChu.DataBindings.Add("Text", DataSource, "Notes");           
            //ColKT.DataBindings.Add("Text", DataSource, "CategoryName_Li");          
 
        }

        int i = 0;
        float TongTrongLuong = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            float SoLuong = 0;
            float.TryParse(GetCurrentColumnValue("Quantity").ToString(), out SoLuong);
            float TrongLuong = 0;
            float TongCong = 0;
            float.TryParse(GetCurrentColumnValue("Weight").ToString(), out TrongLuong);
            TongCong += TrongLuong * SoLuong;
            TongTrongLuong += TongCong;
            colTongCong.Text = string.Format(Config._FormatNumber_2, TongCong);
            colTongTrongLuong.Text = string.Format(Config._FormatNumber, TongTrongLuong);

        }

        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            DateTime MyTime = DateTime.Now;
            lblNgayIn.Text = MyTime.Hour.ToString() + ":" + MyTime.Minute.ToString() + " Ngày " + MyTime.Day.ToString() + "/" + MyTime.Month.ToString() + "/" + MyTime.Year.ToString();
             

        }
      
    }
}
