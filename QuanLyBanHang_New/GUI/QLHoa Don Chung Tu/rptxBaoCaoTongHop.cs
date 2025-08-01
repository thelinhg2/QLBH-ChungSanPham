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
    public partial class rptxBaoCaoTongHop : DevExpress.XtraReports.UI.XtraReport
    {
        private string _ToDate, _FromDate, _KhoHang, _NhomHang, _MatHang;
        public rptxBaoCaoTongHop()
        {
            InitializeComponent();
            SynthesisReport_DataBinding();
        }
        public rptxBaoCaoTongHop(string ToDate, string FromDate, string KhoHang, string NhomHang, string TenHang)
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
            //int ID = 0;
            //System.IO.StreamReader rd = new System.IO.StreamReader(Application.StartupPath + @"\InfoReport.txt");
            //string output = "0";
            //while ((output = rd.ReadLine()) != null)
            //{
            //    ID = int.Parse(output);

            //}
            //rd.Close();
            //CompanyInfo_Dto Item = new CompanyInfo_Dao().CompanyInfo_GetBy_ID(ID);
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
            colTenSanPham.DataBindings.Add("Text", DataSource, "Product_Name");
            //colKichThuoc.DataBindings.Add("Text", DataSource, "Category");
            colDVT.DataBindings.Add("Text", DataSource, "Unit");
            colTongNhap.DataBindings.Add("Text", DataSource, "TotalImport", Config._FormatNumber_Dynamic);
            colTienNhap.DataBindings.Add("Text", DataSource, "TotalMoneyImport", Config._FormatNumber_Dynamic);
            colTongXuat.DataBindings.Add("Text", DataSource, "TotalExport", Config._FormatNumber_Dynamic);
            colTienXuat.DataBindings.Add("Text", DataSource, "TotalMoneyExport", Config._FormatNumber_Dynamic);
            colTongHangTraLai.DataBindings.Add("Text", DataSource, "TotalReturnWarehouse", Config._FormatNumber_Dynamic);
            colTienHangTraLai.DataBindings.Add("Text", DataSource, "TotalMoneyReturnWarehouse", Config._FormatNumber_Dynamic);
            colHangTraNCC.DataBindings.Add("Text", DataSource, "TotalReturnProvider", Config._FormatNumber_Dynamic);
            colTienNhanNCC.DataBindings.Add("Text", DataSource, "TotalMoneyReturnProvider", Config._FormatNumber_Dynamic);
            colTonDauKy.DataBindings.Add("Text", DataSource, "TotalInventoriesBegin", Config._FormatNumber_Dynamic);
            colInventories.DataBindings.Add("Text", DataSource, "TotalInventories", Config._FormatNumber_Dynamic);
            colTienHangTon.DataBindings.Add("Text", DataSource, "TotalMoneyInventories", Config._FormatNumber_Dynamic);
            colGiaVon.DataBindings.Add("Text", DataSource, "CostPrice", Config._FormatNumber_Dynamic);
        }

        int i = 0;
        decimal TongTienNhap = 0, TongTienXuat = 0, TongTienTraLai = 0, TongTienTonKho = 0, TongTienNhanNCC = 0, TongGiaTB = 0, TongTienTongKhoTB = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            decimal TienNhap = 0, TienXuat = 0, TienTraLai = 0, TienTonKho = 0, TienNhanNCC = 0, GiaTB = 0, TienTonKhoTB = 0;
            decimal.TryParse(GetCurrentColumnValue("TotalMoneyImport").ToString(), out  TienNhap);
            TongTienNhap += TienNhap;
            decimal.TryParse(GetCurrentColumnValue("TotalMoneyExport").ToString(), out  TienXuat);
            TongTienXuat += TienXuat;
            decimal.TryParse(GetCurrentColumnValue("TotalMoneyReturnWarehouse").ToString(), out  TienTraLai);
            TongTienTraLai += TienTraLai;
            decimal.TryParse(GetCurrentColumnValue("TotalMoneyInventories").ToString(), out  TienTonKho);
            TongTienTonKho += TienTonKho;
            decimal.TryParse(GetCurrentColumnValue("TotalMoneyReturnProvider").ToString(), out  TienNhanNCC);
            TongTienNhanNCC += TienNhanNCC;
            decimal.TryParse(GetCurrentColumnValue("TotalAverageprice").ToString(), out  GiaTB);
            TongGiaTB += GiaTB;
            decimal.TryParse(GetCurrentColumnValue("TotalMoneyAverageInventories").ToString(), out  TienTonKhoTB);
            TongTienTongKhoTB += TienTonKhoTB;

            colTongTienNhap.Text = string.Format(Config._FormatNumber, TongTienNhap);
            colTongTienXuat.Text = string.Format(Config._FormatNumber, TongTienXuat);
            colTongTienTraLai.Text = string.Format(Config._FormatNumber, TongTienTraLai);
            colTongTienHangTon.Text = string.Format(Config._FormatNumber, TongTienTonKho);
            colTongTienNhanNCC.Text = string.Format(Config._FormatNumber, TongTienNhanNCC);
           // colDoanhThu.Text = string.Format(Config._FormatNumber, (TongTienXuat - TongTienTraLai));
        }

        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //colTongThu.Text = string.Format(Config._FormatNumber, new SynthesisReport_Dao().TongThu(Convert.ToDateTime(lblTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(lblDenNgay.Text + " 11:59:59 CH")));
            //colTongChi.Text = string.Format(Config._FormatNumber, new SynthesisReport_Dao().TongChi(Convert.ToDateTime(lblTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(lblDenNgay.Text + " 11:59:59 CH")));


        }


    }
}
