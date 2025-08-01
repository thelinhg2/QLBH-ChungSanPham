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
    public partial class rptxPhieuThu : DevExpress.XtraReports.UI.XtraReport
    {
        int _Receipt_ID = 0;
        public rptxPhieuThu()
        {
            InitializeComponent();
        }
        public rptxPhieuThu(int Receipt_ID)
        {
            InitializeComponent();
            _Receipt_ID = Receipt_ID;

        }

        private void GroupHeader1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            List<CompanyInfo_Dto> Items = new CompanyInfo_Dao().GetByChiNhanhID(Config.ChiNhanhID);
            lblNguoiLapPhieu.Text = "";
            lblDienThoaiNguoiLapPhieu.Text = "";         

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
            // load thong tin  phieu thu
            Receipt_Dto MyReciptItem = new Receipt_Dao().Receipt_GetByID(_Receipt_ID);
            if (MyReciptItem != null)
            {
                User_Dto objUser = new User_Dao().User_GetByID(MyReciptItem.Staff_ID);
                if (objUser != null)
                {
                    lblNguoiLapPhieu.Text = objUser.DisplayName;
                    lblDienThoaiNguoiLapPhieu.Text = objUser.PhoneNumber;
                }

                lblPhieu.Text = MyReciptItem.Bill_Number;
                lblNgay.Text = string.Format(Config._FormatDate, MyReciptItem.Date_Receipt);
                lblLyDo.Text = MyReciptItem.Notes;
                decimal TongTien = 0;
                TongTien= System.Math.Round(MyReciptItem.Amount, 0, MidpointRounding.AwayFromZero);
                lblSoTien.Text = string.Format(Config._FormatNumber, MyReciptItem.Amount);
                lblSoTienBangChu.Text = new Common().ChuyenSo(TongTien.ToString());

                Customer_Dto MyCustomerItem = new Customer_Dao().Customer_GetByID(MyReciptItem.Customer_ID);
                if (MyCustomerItem != null)
                {
                    lblMaKH.Text = MyCustomerItem.Code.ToString();
                    lblTenKhachHang.Text = MyCustomerItem.Customer_Name;
                    lblDiaChiKH.Text = MyCustomerItem.Address;
                    lblDienThoaiKH.Text = MyCustomerItem.NumberPhone;                  
                    Export_Dto MyExportItem = new Export_Dao().Export_GetByID(MyReciptItem.Export_ID);
                    if (MyExportItem != null)
                    {
                        lblChungTuGoc.Text = MyExportItem.Bill_Number;
                    }

                }

            }

        }

      
    }
}
