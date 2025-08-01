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
    public partial class rptxNhapXuatTon : DevExpress.XtraReports.UI.XtraReport
    {
        private string _ToDate, _FromDate, _KhoHang, _NhomHang, _MatHang;
        public rptxNhapXuatTon()
        {
            InitializeComponent();
            SynthesisReport_DataBinding();
        }
        public rptxNhapXuatTon(string ToDate, string FromDate, string KhoHang, string NhomHang, string TenHang)
        {
            InitializeComponent();
            SynthesisReport_DataBinding();
            _ToDate = ToDate;
            _FromDate = FromDate;
            _KhoHang = KhoHang;
            _NhomHang = NhomHang;
            _MatHang = TenHang;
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
            lblTuNgay.Text = string.Format(Config._FormatDate, _ToDate);
            lblDenNgay.Text = string.Format(Config._FormatDate, _FromDate);
            lblKhoHang.Text = _KhoHang;
            lblNhomHang.Text = _NhomHang;
            lblMatHang.Text = _MatHang;
            if (Item.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        public void SynthesisReport_DataBinding()
        {
            colMa.DataBindings.Add("Text", DataSource, "Barcode");
            colTen.DataBindings.Add("Text", DataSource, "Product_Name");
            //colKichThuoc.DataBindings.Add("Text", DataSource, "Category");
            colDVT.DataBindings.Add("Text", DataSource, "Unit");
            colSoLuongDK.DataBindings.Add("Text", DataSource, "InventoriesBegin", Config._FormatNumber_Dynamic);
            colThanhTienDK.DataBindings.Add("Text", DataSource, "MoneyInventoriesBegin", Config._FormatNumber_Dynamic);
            colSoLuongNTK.DataBindings.Add("Text", DataSource, "Import", Config._FormatNumber_Dynamic);
            colThanhTienNTK.DataBindings.Add("Text", DataSource, "MoneyImport", Config._FormatNumber_Dynamic);
            colSoLuongXTK.DataBindings.Add("Text", DataSource, "Export", Config._FormatNumber_Dynamic);
            colThanhTienXTK.DataBindings.Add("Text", DataSource, "MoneyExport", Config._FormatNumber_Dynamic);
            colDonGia.DataBindings.Add("Text", DataSource, "CostPrice", Config._FormatNumber_Dynamic);
            colSoLuongTCK.DataBindings.Add("Text", DataSource, "Inventories", Config._FormatNumber_Dynamic);
            colThanhTienTCK.DataBindings.Add("Text", DataSource, "MoneyInventories", Config._FormatNumber_Dynamic);

        }

        int i = 0;
        decimal TongNhap=0, TongTienNhap=0, TongXuat=0, TongTienXuat=0, TongTonDauKy=0, TongTienTonDauKy=0, TongTonCuoiKy=0, TongTienTonCuoiKy=0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colTT.Text = i.ToString();
            decimal Nhap = 0, TienNhap = 0, Xuat = 0, TienXuat = 0, TonDauKy = 0, TienTonDauKy = 0, TonCuoiKy = 0, TienTonCuoiKy = 0;
            decimal.TryParse(GetCurrentColumnValue("Import").ToString(), out  Nhap);
            TongNhap += Nhap;
            decimal.TryParse(GetCurrentColumnValue("MoneyImport").ToString(), out  TienNhap);
            TongTienNhap += TienNhap;
            decimal.TryParse(GetCurrentColumnValue("Export").ToString(), out  Xuat);
            TongXuat += Xuat;
            decimal.TryParse(GetCurrentColumnValue("MoneyExport").ToString(), out  TienXuat);
            TongTienXuat += TienXuat;
            decimal.TryParse(GetCurrentColumnValue("InventoriesBegin").ToString(), out  TonDauKy);
            TongTonDauKy += TonDauKy;
            decimal.TryParse(GetCurrentColumnValue("MoneyInventoriesBegin").ToString(), out  TienTonDauKy);
            TongTienTonDauKy += TienTonDauKy;
            decimal.TryParse(GetCurrentColumnValue("Inventories").ToString(), out TonCuoiKy);
            TongTonCuoiKy += TonCuoiKy;
            decimal.TryParse(GetCurrentColumnValue("MoneyInventories").ToString(), out TienTonCuoiKy);
            TongTienTonCuoiKy += TienTonCuoiKy;
 
        }

        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            txtSoLuongTDK.Text = string.Format(Config._FormatNumber_Dynamic, TongTonDauKy);
            txtThanhTienTDK.Text = string.Format(Config._FormatNumber_Dynamic, TongTienTonDauKy);
            txtSoLuongNTK.Text = string.Format(Config._FormatNumber_Dynamic, TongNhap);
            txtThanhTienNTK.Text = string.Format(Config._FormatNumber_Dynamic, TongTienNhap);
            txtSoLuongXTK.Text = string.Format(Config._FormatNumber_Dynamic, TongXuat);
            txtThanhTienXTK.Text = string.Format(Config._FormatNumber_Dynamic, TongTienXuat);
            txtSoLuongTCK.Text = string.Format(Config._FormatNumber_Dynamic, TongTonCuoiKy);
            txtThanhTienTCK.Text = string.Format(Config._FormatNumber_Dynamic, TongTienTonCuoiKy);
        }


    }
}
