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
    public partial class rptxPhieuChi : DevExpress.XtraReports.UI.XtraReport
    {
        int _Payment_ID = 0;
        public rptxPhieuChi()
        {
            InitializeComponent();
        }
        public rptxPhieuChi(int Payment_ID)
        {
            InitializeComponent();
            _Payment_ID = Payment_ID;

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
            PaymentBill_Dto MyPaymentItem = new PaymentBill_Dao().PaymentBill_GetByID(_Payment_ID);
            if (MyPaymentItem != null)
            {
                User_Dto objUser = new User_Dao().User_GetByID(MyPaymentItem.Staff_ID);
                if (objUser != null)
                {
                    lblNguoiLapPhieu.Text = objUser.DisplayName;
                    lblDienThoaiNguoiLapPhieu.Text = objUser.PhoneNumber;
                }

                lblPhieu.Text = MyPaymentItem.Bill_Number;
                lblNgay.Text = string.Format(Config._FormatDate, MyPaymentItem.Date_PaymentBill);
                lblLyDo.Text = MyPaymentItem.Notes;
                decimal TongTien = 0;
                TongTien= System.Math.Round(MyPaymentItem.Amount, 0, MidpointRounding.AwayFromZero);
                lblSoTien.Text = string.Format(Config._FormatNumber, MyPaymentItem.Amount);
                lblSoTienBangChu.Text = new Common().ChuyenSo(TongTien.ToString());

                 Provider_Dto MyProviderItem = new  Provider_Dao().Provider_GetByID(MyPaymentItem.Provider_ID);
                if (MyProviderItem != null)
                {
                    lblTenKhachHang.Text = MyProviderItem.Provider_Name;
                    lblDiaChiKH.Text = MyProviderItem.Provider_Address;
                    lblDienThoaiKH.Text = MyProviderItem.NumberPhone;                  
                   Import_Dto  MyImprottItem = new Import_Dao().Import_GetByID(MyPaymentItem.Import_ID);
                    if (MyImprottItem != null)
                    {
                        lblChungTuGoc.Text = MyImprottItem.Bill_Number;
                    }


                }

             

               


            }

        }

      
    }
}
