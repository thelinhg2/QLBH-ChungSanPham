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
    public partial class rptxPhieuXuatKhoNoiBo : DevExpress.XtraReports.UI.XtraReport
    {
        int _KT = 1;// 0 khong in kt; 1 in kt
        public rptxPhieuXuatKhoNoiBo()
        {
            InitializeComponent();
            Export_DataBinding();
        }
        public rptxPhieuXuatKhoNoiBo(int KT)
        {
            _KT = KT;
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
            lblNgayIn.Text = Config.DateNow.ToString("dd/MM/yyyy");
            List<CompanyInfo_Dto> Items = new CompanyInfo_Dao().GetByChiNhanhID(Config.ChiNhanhID);
            if (Items.Count > 0)
            {
                var Item = Items[0];
                lblTenCongTy.Text = Item.Company_Name;
                lblDiaChi.Text = Item.Company_Address;
                lblDienThoai.Text = Item.Company_PhoneNumber;
                lblLinhVucKD.Text = Item.Company_Business;
                lblGhiChu2.Text = Item.Company_Note;
                if (Item.Company_Logo != null)
                {
                    ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                    ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
                }
                if (Item.QrCode != null)
                {
                    ptrQr.Image = Image.FromStream(new Common().GetImage(Item.QrCode));
                    ptrQr.SizeMode = PictureBoxSizeMode.Zoom;
                }

            }
        }
        public void Export_DataBinding()
        {
            lblPhieu.DataBindings.Add("Text", DataSource, "Bill_Number");
            lblNgay.DataBindings.Add("Text", DataSource, "Date_Export", Config._FormatDate);
            lblTenKhachHang.DataBindings.Add("Text", DataSource, "Customer_Name");
            lblMaKH.DataBindings.Add("Text", DataSource, "Code");
            lblDiaChiKH.DataBindings.Add("Text", DataSource, "Address");
            lblDienThoaiKH.DataBindings.Add("Text", DataSource, "NumberPhone");
            lblNgayGiao.DataBindings.Add("Text", DataSource, "Date_Delivery", Config._FormatDate);         
            colTenSanPham.DataBindings.Add("Text", DataSource, "Product_Name");
            colSoLuong.DataBindings.Add("Text", DataSource, "Quantity",Config._FormatNumber_2);
            //colGhiChu.DataBindings.Add("Text", DataSource, "DetailNotes");
            colDVT.DataBindings.Add("Text", DataSource, "Unit_Name");
            colTrongLuong.DataBindings.Add("Text", DataSource, "Weight", Config._FormatNumber_2);
            lblGhiChu.DataBindings.Add("Text", DataSource, "Notes");
            lblSoXe.DataBindings.Add("Text", DataSource, "XeVanChuyen");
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
            float TongCong=0;
            float.TryParse(GetCurrentColumnValue("Weight").ToString(), out TrongLuong);
            TongCong += TrongLuong * SoLuong;
            TongTrongLuong += TongCong;
            colTongCong.Text= string.Format(Config._FormatNumber_2, TongCong);
            colTongTrongLuong.Text = string.Format(Config._FormatNumber, TongTrongLuong);
            List<string> lstNode = new List<string>();
            string detailNode = GetCurrentColumnValue("DetailNotes") + "";
            if (!string.IsNullOrWhiteSpace(detailNode))
            {
                lstNode.Add(detailNode);
            }
            string LotNumber = GetCurrentColumnValue("LotNumber") + "";
            if (!string.IsNullOrWhiteSpace(LotNumber))
            {
                lstNode.Add(LotNumber);
            }
            colGhiChu.Text = string.Join("; ", lstNode.ToArray());
  
        }

        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lblNgayIn.Text = Config.DateNow.ToString("dd/MM/yyyy");
            int Customer_ID = 0;
            int ExportID = 0;
            int StaffID = 0;
            decimal ThanhToan = 0;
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
