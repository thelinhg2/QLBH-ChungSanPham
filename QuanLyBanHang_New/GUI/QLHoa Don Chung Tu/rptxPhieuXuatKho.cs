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
    public partial class rptxPhieuXuatKho : DevExpress.XtraReports.UI.XtraReport
    {
        public rptxPhieuXuatKho()
        {
            InitializeComponent();
            Export_DataBinding();

        }

        private void GroupHeader1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //int ID = 0;
            //System.IO.StreamReader rd = new System.IO.StreamReader(Application.StartupPath + @"\InfoReport.txt");
            //string output = "0";
            //while ((output = rd.ReadLine()) != null)
            //{
            //    ID = int.Parse(output);

            //}
            //rd.Close();
            List<CompanyInfo_Dto> Items = new CompanyInfo_Dao().GetByChiNhanhID(Config.ChiNhanhID);
            if (Items.Count > 0)
            {
                var Item = Items[0];
                lblTenCongTy.Text = Item.Company_Name;
                lblDiaChi.Text = Item.Company_Address;
                lblDienThoai.Text = Item.Company_PhoneNumber;
                lblLinhVucKD.Text = Item.Company_Business;
                if (Item.Company_Logo != null)
                {
                    ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                    ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
                    if (Item.QrCode != null)
                    {
                        ptrQr.Image = Image.FromStream(new Common().GetImage(Item.QrCode));
                        ptrQr.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            
            }
            

        }
        public void Export_DataBinding()
        {
            lblPhieu.DataBindings.Add("Text", DataSource, "Bill_Number");
            lblNgay.DataBindings.Add("Text", DataSource, "Date_Export", Config._FormatDate);
            lblTenKhachHang.DataBindings.Add("Text", DataSource, "Customer_Name");
            lblDiaChiKH.DataBindings.Add("Text", DataSource, "Address");
            lblDienThoaiKH.DataBindings.Add("Text", DataSource, "NumberPhone");
            lblNgayGiao.DataBindings.Add("Text", DataSource, "Date_Delivery", Config._FormatDate);         
            colTenSanPham.DataBindings.Add("Text", DataSource, "Product_Name");
            colSoLuong.DataBindings.Add("Text", DataSource, "Quantity",Config._FormatNumber_2);
            colDoDay.DataBindings.Add("Text", DataSource, "CategoryName_Li");
            colDVT.DataBindings.Add("Text", DataSource, "Unit_Name");       
            lblGhiChu.DataBindings.Add("Text", DataSource, "Notes");
            lblSoXe.DataBindings.Add("Text", DataSource, "XeVanChuyen");
 
        }       
      
        int i = 0;
        decimal TongTien = 0;      
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
        }

        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int Customer_ID = 0;
            int ExportID = 0;
            int StaffID = 0;
            int.TryParse(GetCurrentColumnValue("Customer_ID").ToString(), out Customer_ID);
            int.TryParse(GetCurrentColumnValue("Export_ID").ToString(), out ExportID);
            int.TryParse(GetCurrentColumnValue("Staff_ID").ToString(), out StaffID);
            lblNguoiLapPhieu.Text = "";
            lblDienThoaiNguoiLapPhieu.Text = "";
            User_Dto objUser = new User_Dao().User_GetByID(StaffID);
            if (objUser != null)
            {
                lblNguoiLapPhieu.Text = objUser.DisplayName;
                lblDienThoaiNguoiLapPhieu.Text = objUser.PhoneNumber;
            }
          
        }   
  
      
    }
}
