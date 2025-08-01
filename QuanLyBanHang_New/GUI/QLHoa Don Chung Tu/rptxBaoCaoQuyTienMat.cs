﻿using System;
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
    public partial class rptxBaoCaoQuyTienMat : DevExpress.XtraReports.UI.XtraReport
    {
        private string _ToDate, _FromDate, _KhoHang, _NhomHang, _MatHang, _SoQuy, _TaiKhoan;
        public rptxBaoCaoQuyTienMat()
        {
            InitializeComponent();
            SynthesisReport_DataBinding();
        }
        public rptxBaoCaoQuyTienMat(string ToDate, string FromDate, string KhoHang, string NhomHang, string TenHang, string SoQuy = "", string TaiKhoan = "")
        {
            InitializeComponent();
            SynthesisReport_DataBinding();
            _ToDate = ToDate;
            _FromDate = FromDate;
            _KhoHang = KhoHang;
            _NhomHang = NhomHang;
            _MatHang = TenHang;
            _SoQuy = SoQuy;
            _TaiKhoan = TaiKhoan;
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
            if (!string.IsNullOrWhiteSpace(_SoQuy))
            {
                lblSoQuy.Text = _SoQuy;
            }
            lblTaiKhoan.Text = _TaiKhoan;
            if (Item.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        public void SynthesisReport_DataBinding()
        {
            //colNgayLap.DataBindings.Add("Text", DataSource, "NgayLapPhieu", Config._FormatDate);
            //colSoChungTu.DataBindings.Add("Text", DataSource, "SoChungTu");         
            colGhiChu.DataBindings.Add("Text", DataSource, "GhiChu");
            // colHinhThucThanhToan.DataBindings.Add("Text", DataSource, "HinhThuc");
            colThu.DataBindings.Add("Text", DataSource, "Thu", Config._FormatNumber_Dynamic);
            colChi.DataBindings.Add("Text", DataSource, "Chi", Config._FormatNumber_Dynamic);
            //colTon.DataBindings.Add("Text", DataSource, "Ton", Config._FormatNumber_Dynamic);
            colDienGiai.DataBindings.Add("Text", DataSource, "DienGiai");
        }

        int i = 0;
        decimal TongThu = 0, TongChi = 0, TongTon = 0;
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
         
          
            if (GetCurrentColumnValue("DienGiai").ToString() == "Đầu kỳ")
            {
                colNgayLap.Text = "";
                colDienGiai.Text = "";
                decimal.TryParse(GetCurrentColumnValue("Ton").ToString(), out  TongTon);
                colTon.Text = string.Format(Config._FormatNumber_Dynamic, Math.Round(TongTon, Config._LamTronTongCong));
            }
            else
            {
                i = i + 1;
                colSTT.Text = i.ToString();
                decimal Thu = 0, Chi = 0;
                decimal.TryParse(GetCurrentColumnValue("Thu").ToString(), out  Thu);
                TongThu += Thu;
                decimal.TryParse(GetCurrentColumnValue("Chi").ToString(), out  Chi);
                decimal.TryParse(GetCurrentColumnValue("Ton").ToString(), out  TongTon);
                TongChi += Chi;
                //colThu.Text = string.Format(Config._FormatNumber_Dynamic,Thu);
                //colChi.Text = string.Format(Config._FormatNumber_Dynamic,Chi );
                colTon.Text = string.Format(Config._FormatNumber_Dynamic,TongTon);
                colNgayLap.Text = ((DateTime)GetCurrentColumnValue("NgayLapPhieu")).ToString("dd/MM/yyyy");
                colSoChungTu.Text = GetCurrentColumnValue("SoChungTu").ToString();
                colThuTrongKy.Text = string.Format(Config._FormatNumber_Dynamic, Math.Round(TongThu, Config._LamTronTongCong));
                colChiTrongKy.Text = string.Format(Config._FormatNumber_Dynamic, Math.Round(TongChi, Config._LamTronTongCong));
                colTongTon.Text = string.Format(Config._FormatNumber_Dynamic, Math.Round(TongTon, Config._LamTronTongCong));
            }


        }
        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lblNguoiLapPhieu.Text = Config._UserInfo.DisplayName;
            lblDienThoaiNguoiLapPhieu.Text = Config._UserInfo.PhoneNumber;
        }

        private void colThu_AfterPrint(object sender, EventArgs e)
        {

        }

        private void colThu_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }


    }
}