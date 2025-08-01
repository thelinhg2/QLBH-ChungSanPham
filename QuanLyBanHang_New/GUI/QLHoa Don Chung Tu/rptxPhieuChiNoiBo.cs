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
    public partial class rptxPhieuChiNoiBo : DevExpress.XtraReports.UI.XtraReport
    {
        int _SpendingInternalID = 0;
        public rptxPhieuChiNoiBo()
        {
            InitializeComponent();
        }
        public rptxPhieuChiNoiBo(int SpendingInternalID)
        {
            InitializeComponent();
            _SpendingInternalID= SpendingInternalID;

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
            // load thong tin chi noi bo
            SpendingInternal_Dto MyItem = new  SpendingInternal_Dao().SpendingInternal_GetByID(_SpendingInternalID);
            if (MyItem != null)
            {
                lblPhieu.Text = MyItem.ID.ToString();
                lblNgay.Text = string.Format(Config._FormatDate, MyItem.DateSpending);
                lblGhiChu.Text = MyItem.Note;
                List_Dto TenKhoanChi = new List_Dao().List_GetByID(MyItem.SpendingID);
                if (TenKhoanChi != null)
                {
                    lblTenKhoanChi.Text = TenKhoanChi.ListName;
                }
                decimal TienChi = 0;
                TienChi = System.Math.Round(MyItem.MoneyInternal, 0, MidpointRounding.AwayFromZero);
                lblSoTien.Text = string.Format(Config._FormatNumber,TienChi);
                lblSoTienBangChu.Text = new Common().ChuyenSo(TienChi.ToString());    

            }
            User_Dto objUser = new User_Dao().User_GetByID(MyItem.UserID);
            if (objUser != null)
            {
                lblNguoiLapPhieu.Text = objUser.DisplayName;
                lblDienThoaiNguoiLapPhieu.Text = objUser.PhoneNumber;
            }

        }

      
    }
}
