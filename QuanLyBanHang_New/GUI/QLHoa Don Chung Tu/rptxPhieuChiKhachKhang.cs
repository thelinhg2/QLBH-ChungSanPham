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
    public partial class rptxPhieuChiTienChoKhachHang : DevExpress.XtraReports.UI.XtraReport
    {
        int _ReturnPayment_ID = 0;
        public rptxPhieuChiTienChoKhachHang ()
        {
            InitializeComponent();
        }
        public rptxPhieuChiTienChoKhachHang(int Receipt_ID)
        {
            InitializeComponent();
            _ReturnPayment_ID = Receipt_ID;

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

            // load thong tin  phieu thu
           ReturnPayment_Dto  MyReciptItem = new  ReturnPayment_Dao().ReturnPayment_GetByID(_ReturnPayment_ID);
            if (MyReciptItem != null)
            {
                User_Dto objUser = new User_Dao().User_GetByID(MyReciptItem.Staff_ID);
                if (objUser != null)
                {
                    lblNguoiLapPhieu.Text = objUser.DisplayName;
                    lblDienThoaiNguoiLapPhieu.Text = objUser.PhoneNumber;
                }

                lblPhieu.Text = MyReciptItem.Bill_Number;
                lblNgay.Text = string.Format(Config._FormatDate, MyReciptItem.Date_ReturnPayment);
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
                
                }

             

               


            }

        }

      
    }
}
