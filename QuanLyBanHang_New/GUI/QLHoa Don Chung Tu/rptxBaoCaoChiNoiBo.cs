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
    public partial class rptxBaoCaoChiNoiBo : DevExpress.XtraReports.UI.XtraReport
    {
        private string _ToDate, _FromDate, _KhoHang, _NhomHang, _MatHang;
        public rptxBaoCaoChiNoiBo()
        {
            InitializeComponent();
            SynthesisReport_DataBinding();
        }
        public rptxBaoCaoChiNoiBo(string ToDate, string FromDate, string KhoHang, string NhomHang, string TenHang)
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
            if (Item.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        public void SynthesisReport_DataBinding()
        {
            colTenKhoanChi.DataBindings.Add("Text", DataSource, "SpendingInternalName");
            colTienChi.DataBindings.Add("Text", DataSource, "MoneyInternal", Config._FormatNumber);
            colNgayChi.DataBindings.Add("Text", DataSource, "DateSpending", Config._FormatDate);
            colGhiChu.DataBindings.Add("Text", DataSource, "Note", Config._FormatDate);
        }

        int i = 0;
        decimal TongTienChi = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            decimal TienChi = 0;
            decimal.TryParse(GetCurrentColumnValue("MoneyInternal").ToString(), out  TienChi);
            TongTienChi += TienChi;

            colTongCongTienChi.Text = string.Format(Config._FormatNumber, TongTienChi);
        }
        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }


    }
}
