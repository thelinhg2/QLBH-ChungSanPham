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
    public partial class rptxBaoCaoTongHopChiTiet : DevExpress.XtraReports.UI.XtraReport
    {
        private string _ToDate, _FromDate,_KhoHang,_NhomHang, _MatHang,_TieuDe;
        public rptxBaoCaoTongHopChiTiet()
        {
            InitializeComponent();
            SynthesisReport_DataBinding();
        }
        public rptxBaoCaoTongHopChiTiet(string FromDate, string ToDate, string KhoHang, string NhomHang, string TenHang,string TieuDe)
        {
            InitializeComponent();
            SynthesisReport_DataBinding();
            _ToDate = ToDate;
            _FromDate = FromDate;
            _KhoHang = KhoHang;
            _NhomHang = NhomHang;
            _MatHang = TenHang;
            _TieuDe = TieuDe;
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
            lblTuNgay.Text = _FromDate;
            lblDenNgay.Text = _ToDate;
            lblKhoHang.Text = _KhoHang;
            lblNhomHang.Text = _NhomHang;
            lblMatHang.Text = _MatHang;
            colTieuDe.Text = _TieuDe;
            if (Item.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }

        }
        public void SynthesisReport_DataBinding()
        {
            colTenSanPham.DataBindings.Add("Text", DataSource, "Product");
            colSoLuong.DataBindings.Add("Text", DataSource, "Quantity", Config._FormatNumber_Dynamic);
            colDonGia.DataBindings.Add("Text", DataSource, "Price", Config._FormatNumber_Dynamic);
            colThanhTien.DataBindings.Add("Text", DataSource, "Amount", Config._FormatNumber_Dynamic);
            colPhiVanChuyen.DataBindings.Add("Text", DataSource, "TransportFee", Config._FormatNumber_Dynamic);
            colDVT.DataBindings.Add("Text", DataSource, "Unit");
            colKhachHang.DataBindings.Add("Text", DataSource, "Customer");
            colDate.DataBindings.Add("Text", DataSource, "Date", Config._FormatDate);
            colSoHoaDon.DataBindings.Add("Text", DataSource, "Bill_Number");
        }       
      
        int i = 0;
        decimal TongTien;
        decimal TongSoLuong;
        decimal TongPhiVanChuyen = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            decimal ThanhTien = 0;
            decimal.TryParse(GetCurrentColumnValue("Amount").ToString(), out  ThanhTien);
            TongTien += ThanhTien;        
            colTongTien.Text = string.Format(Config._FormatNumber_Dynamic, TongTien);
            TongSoLuong += (decimal)GetCurrentColumnValue("Quantity");
            colTongSL.Text = string.Format(Config._FormatNumber_Dynamic, TongSoLuong);
            decimal PhiVanChuyen = 0;
            decimal.TryParse(GetCurrentColumnValue("TransportFee").ToString(), out  PhiVanChuyen);
            TongPhiVanChuyen += PhiVanChuyen;
            colTongPhiVanChuyen.Text = string.Format(Config._FormatNumber_Dynamic, TongPhiVanChuyen);
        }

        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        { 
        }
    
      
    }
}
