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
    public partial class rptxPhieuMuaHang : DevExpress.XtraReports.UI.XtraReport
    {
        public rptxPhieuMuaHang()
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
            lblSoChungTu.DataBindings.Add("Text", DataSource, "Number");
            lblNgay.DataBindings.Add("Text", DataSource, "Date_Import", Config._FormatDate);
            lblTenNhaCC.DataBindings.Add("Text", DataSource, "Provider_Name");
            lblMaNCC.DataBindings.Add("Text", DataSource, "Provider_ID");
            lblDiaChiNCC.DataBindings.Add("Text", DataSource, "Provider_Address");
            lblDienThoaiNCC.DataBindings.Add("Text", DataSource, "NumberPhone");
            lblNgayMua.DataBindings.Add("Text", DataSource, "Date_Payment", Config._FormatDate);
            colTenSanPham.DataBindings.Add("Text", DataSource, "Product_Name");
            colSoLuong.DataBindings.Add("Text", DataSource, "Quantity", Config._FormatNumber_Dynamic);
           // colGhiChu.DataBindings.Add("Text", DataSource, "DetailNotes");
            colDVT.DataBindings.Add("Text", DataSource, "Unit_Name");
            if (Config._UserInfo.Permission.Contains("Quản lý giá") != false)
            {
                colDonGia.DataBindings.Add("Text", DataSource, "Price_Import", Config._FormatNumber_Dynamic);
            }
            colPhiVanChuyen.DataBindings.Add("Text", DataSource, "TransportFee", Config._FormatNumber_Dynamic);
            lblGhiChu.DataBindings.Add("Text", DataSource, "Notes");
            //ColKT.DataBindings.Add("Text", DataSource, "CategoryName_Li");
            colVAT.DataBindings.Add("Text", DataSource, "VAT", Config._FormatNumber);
            colDiscount.DataBindings.Add("Text", DataSource, "Discount", Config._FormatNumber);

        }

        int i = 0;
        decimal TongTien = 0;
        decimal TongTienChietKhau = 0;
        decimal TongTienPhaiTra = 0;
        decimal TongTienVAT = 0;
        decimal TongPhiVanChuyen = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            decimal ThanhTien = 0;
            decimal TienChietKhau = 0;
            decimal TienThueVAT = 0;
            decimal VAT = 0;
            decimal CK = 0;
            decimal.TryParse(((DataRowView)GetCurrentRow()).Row["Discount"].ToString(), out CK);
            decimal.TryParse(((DataRowView)GetCurrentRow()).Row["VAT"].ToString(), out VAT);
            decimal DonGia = 0;
            decimal.TryParse(GetCurrentColumnValue("Price_Import").ToString(), out DonGia);
            decimal SoLuong = 0;
            decimal.TryParse(GetCurrentColumnValue("Quantity").ToString(), out SoLuong);
            decimal PhiVanChuyen = 0;
            decimal.TryParse(GetCurrentColumnValue("TransportFee").ToString(), out PhiVanChuyen);
            TongPhiVanChuyen += PhiVanChuyen;
            ThanhTien = DonGia * SoLuong;
            TienChietKhau = ThanhTien * CK / 100;
            TongTienChietKhau += TienChietKhau;
            TongTien += ThanhTien;
            TienThueVAT = (ThanhTien - TienChietKhau) * VAT / 100;
            TongTienVAT += TienThueVAT;
            TongTienPhaiTra = TongTien - TongTienChietKhau + TongTienVAT;
            colThanhTien.Text = string.Format(Config._FormatNumber_Dynamic, ThanhTien);
            colTongPhiVanChuyen.Text = string.Format(Config._FormatNumber_Dynamic, TongPhiVanChuyen);
            colTongTien.Text = string.Format(Config._FormatNumber, TongTien);
            colTienChietKhau.Text = string.Format(Config._FormatNumber, TongTienChietKhau);
            colTienThueVAT.Text = string.Format(Config._FormatNumber, TongTienVAT);
            colTienPhaiTra.Text = string.Format(Config._FormatNumber, TongTienPhaiTra + TongPhiVanChuyen);
            colTienChu.Text = new Common().ChuyenSo(Math.Round(TongTienPhaiTra, MidpointRounding.AwayFromZero).ToString());
            if (Config._UserInfo.Permission.Contains("Quản lý giá") == false)
            {
                colThanhTien.Text = "";
                colTienPhaiTra.Text = "";
                colTongTien.Text = "";
            }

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
            int Provider_ID = 0;
            int.TryParse(GetCurrentColumnValue("Provider_ID").ToString(), out Provider_ID);
            DebtsProvider_Dto MyDebtsItem = new Debts_Dao().Debts_GetByProvider_ID(Provider_ID,Config.ChiNhanhID);
            decimal TongCongNo = 0;
            TongCongNo = MyDebtsItem.TotalDebts - MyDebtsItem.TotalPayment;
            TongCongNo = Math.Round(TongCongNo, 0, MidpointRounding.AwayFromZero);
            decimal NoHienTai = 0;
            decimal NoCu = 0;
            decimal.TryParse(colTienPhaiTra.Text, out NoHienTai);
            if (TongCongNo < 0)
            {
                TongCongNo = Math.Abs(TongCongNo);
                lblConNo1.Text = "Còn thừa tính đến ngày:" + Common.ConvertDatetimeToDate(Config.DateNow) + ":";
                lblConNo.Text = string.Format(Config._FormatNumber, TongCongNo);

            }
            else
            {
                lblConNo1.Text = "Còn nợ tính đến ngày:" + Common.ConvertDatetimeToDate(Config.DateNow) + ":";
                lblConNo.Text = string.Format(Config._FormatNumber, TongCongNo);
                NoCu = TongCongNo - NoHienTai;
                if (NoCu < 0)
                {
                    NoCu = Math.Abs(NoCu);
                    lblConNo2.Text = "Đã thanh toán:";
                }
                lblNoCu.Text = string.Format(Config._FormatNumber, NoCu);
            }

        }

    }
}
