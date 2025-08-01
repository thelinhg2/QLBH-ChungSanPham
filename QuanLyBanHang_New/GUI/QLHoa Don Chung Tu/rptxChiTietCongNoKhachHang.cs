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
    public partial class rptxChiTietCongNoKhachHang : DevExpress.XtraReports.UI.XtraReport
    {
        int _Customer_ID = 0;
        public rptxChiTietCongNoKhachHang()
        {
            InitializeComponent();
            DetailDebts_DataBinding();

        }
        public rptxChiTietCongNoKhachHang(int Customer_ID)
        {
            InitializeComponent();
            DetailDebts_DataBinding();
            _Customer_ID = Customer_ID;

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
            Customer_Dto MyCustomerItem = new Customer_Dao().Customer_GetByID(_Customer_ID);
            if (MyCustomerItem != null)
            {
                lblMaKh.Text = MyCustomerItem.Code;
                lblTenKhachHang.Text = MyCustomerItem.Customer_Name;
                lblDiaChiKH.Text = MyCustomerItem.Address;
                lblDienThoaiKH.Text = MyCustomerItem.NumberPhone;
                lblNgayLapSo.Text = string.Format(Config._FormatDate, Config.DateNow);
            }

        }
        public void DetailDebts_DataBinding()
        {
            colSoPhieu.DataBindings.Add("Text", DataSource, "BillNumber");
            colDienGiai.DataBindings.Add("Text", DataSource, "Descriptions");
            colGhiChu.DataBindings.Add("Text", DataSource, "Notes");

        }

        int i = 0;

        decimal TongNo = 0;
        decimal TongCo = 0;
        decimal TongNoPhatSinhTrongKy = 0;
        decimal TongCoPhatSinhTrongKy = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            decimal TongCongNo = 0;
            decimal No = 0, Co = 0;
            decimal.TryParse(GetCurrentColumnValue("TotalAmount").ToString(), out No);
            TongNo += No;
            decimal.TryParse(GetCurrentColumnValue("TotalPayment").ToString(), out Co);
            TongCo += Co;
            if (GetCurrentColumnValue("Descriptions").ToString() != "Đầu kỳ")
            {
                TongNoPhatSinhTrongKy += No;
                TongCoPhatSinhTrongKy += Co;
            }
            if (TongNoPhatSinhTrongKy != 0)
            {
                colTongNoPhatSinh.Text = string.Format(Config._FormatNumber, TongNoPhatSinhTrongKy);
            }
            else
            {
                colTongNoPhatSinh.Text = "";
            }
            if (TongCoPhatSinhTrongKy != 0)
            {
                colTongCoPhatSinh.Text = string.Format(Config._FormatNumber, TongCoPhatSinhTrongKy);
            }
            else
            {
                colTongCoPhatSinh.Text = "";
            }
            if (Co != 0)
            {
                colCo.Text = string.Format(Config._FormatNumber, Co);
            }
            else
            {
                colCo.Text = "";
            }
            if (No != 0)
            {
                colNo.Text = string.Format(Config._FormatNumber, No);
            }
            else
            {
                colNo.Text = "";
            }
            string DateBill = null;
            DateBill = string.Format(Config._FormatDate, Convert.ToDateTime(GetCurrentColumnValue("DateBill").ToString()));
            if (DateBill != "01/01/001")
            {
                colNgayLap.Text = DateBill;
            }
            else
            {
                colNgayLap.Text = "";
            }

            TongCongNo = TongNo - TongCo;
            TongCongNo = Math.Round(TongCongNo, 0, MidpointRounding.AwayFromZero);
            //hien thi tong cong no tuc thoi 
            if (DateBill != "01/01/001")
            {
                colDuNoTN.Text = string.Format(Config._FormatNumber, TongCongNo);               
          
            }
            else
            {
                colDuNoTN.Text = "";           
            }

            if (TongCongNo < 0)
            {
                TongCongNo = Math.Abs(TongCongNo);
                colDuNoCuoiKy_Co.Text = string.Format(Config._FormatNumber, TongCongNo);
                colDuNoCuoiKy_No.Text = "";
            }
            else
            {
                colDuNoCuoiKy_No.Text = string.Format(Config._FormatNumber, TongCongNo);
                colDuNoCuoiKy_Co.Text = "";
            }
            colDuNoBangChu.Text = new Common().ChuyenSo(TongCongNo.ToString());
            // loai bo so 0 trong cac dong rong
            colSoLuong.Text = string.Format(Config._FormatNumber_Dynamic, (decimal)GetCurrentColumnValue("Quantity"));
            colDonGia.Text = string.Format(Config._FormatNumber, decimal.Parse(GetCurrentColumnValue("Price").ToString()));
            //colChietKhau.Text = string.Format(Config._FormatNumber_2, GetCurrentColumnValue("Discount").ToString());
            colThanhTien.Text = string.Format(Config._FormatNumber, decimal.Parse(GetCurrentColumnValue("Monetized").ToString()));
            if (GetCurrentColumnValue("BillNumber") != null && GetCurrentColumnValue("BillNumber").ToString().Trim() != "")
            {
                colSoLuong.Text = "";
                // colChietKhau.Text = "";
                colDonGia.Text = "";
                colThanhTien.Text = "";
            }
            if (GetCurrentColumnValue("Descriptions").ToString().Trim() == "Đầu kỳ" || GetCurrentColumnValue("Descriptions").ToString().Trim() == "Cuối kỳ")
            {
                decimal DauKy = No - Co;
                if (DauKy > 0)
                {

                    DauKy = Math.Abs(DauKy);
                    colNo.Text = string.Format(Config._FormatNumber, DauKy);
                    colCo.Text = "";
                }
                else
                {
                    DauKy = Math.Abs(DauKy);
                    colCo.Text = string.Format(Config._FormatNumber, DauKy);
                    colNo.Text = "";
                }
                colSoLuong.Text = "";
                //colChietKhau.Text = "";
                colDonGia.Text = "";
                colThanhTien.Text = "";
            }

        }

    }
}
