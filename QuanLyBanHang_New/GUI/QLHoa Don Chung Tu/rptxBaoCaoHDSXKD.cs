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
using System.Data;

namespace QuanLyBanHang_New
{
    public partial class rptxBaoCaoHDSXKD : DevExpress.XtraReports.UI.XtraReport
    {
        BaoCaoHDSXKD _obj = new BaoCaoHDSXKD();
        public rptxBaoCaoHDSXKD(BaoCaoHDSXKD obj)
        {
            InitializeComponent();
            _obj = obj;

        }
        private void GroupHeader1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int ID = 0;
            System.IO.StreamReader rd = new System.IO.StreamReader(Application.StartupPath + @"\InfoReport.txt");
            string output = "0";
            while ((output = rd.ReadLine()) != null)
            {
                ID = int.Parse(output);

            }
            rd.Close();
            List<CompanyInfo_Dto> Items = new CompanyInfo_Dao().GetByChiNhanhID(Config.ChiNhanhID);
            var Item = Items[0];
            if (Item == null)
            {
                MessageBox.Show("Vùi lòng vào quản trị danh mục/thông tin công ty và Active thông tin công ty");
                return;
            }
            lblTenCongTy.Text = Item.Company_Name;
            lblDiaChi.Text = Item.Company_Address;
            lblDienThoai.Text = Item.Company_PhoneNumber;
            lblLinhVucKD.Text = Item.Company_Business;

            if (Item.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }
            txtDoanhThuBanHang.Text = string.Format(Config._FormatNumber_Dynamic, _obj.DoanhThu);
            txtGiamTruDoanhThu.Text = string.Format(Config._FormatNumber_Dynamic, _obj.GiamTruDoanhThu);
            txtChietKhauHoaDon.Text = string.Format(Config._FormatNumber_Dynamic, _obj.ChietKhau);
            txtGiaTriHangHoaBanBiTraLai.Text = string.Format(Config._FormatNumber_Dynamic, _obj.GiaTriHangTraLai);
            txtDoanhThuThuan.Text = string.Format(Config._FormatNumber_Dynamic, _obj.DoanhThuThuan);
            txtGiaVonBanHang.Text = string.Format(Config._FormatNumber_Dynamic, _obj.GiaVon);
            txtLoiNhuanGop.Text = string.Format(Config._FormatNumber_Dynamic, _obj.LoiNhuanGop);
            txtChiPhi.Text = string.Format(Config._FormatNumber_Dynamic, _obj.ChiPhi);
            txtLoiNhuanHDSXKD.Text = string.Format(Config._FormatNumber_Dynamic, _obj.LoiNhuanTuHDSXKD);
            txtThuNhapKhac.Text = string.Format(Config._FormatNumber_Dynamic, _obj.ThuNhap);
            txtLoiNhuanThuan.Text = string.Format(Config._FormatNumber_Dynamic, _obj.LoiNhuanThuan);
            lblNgayIn.Text = "Ngày in: " + Config.DateNow.ToString("dd/MM/yyyy");
            lblNgayBaoCao.Text = _obj.KyBaoCao;
        }
        public void Export_DataBinding()
        {

        }
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }
        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

    }
}
