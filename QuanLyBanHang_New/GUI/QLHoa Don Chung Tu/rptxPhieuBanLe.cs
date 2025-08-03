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
    public partial class rptxPhieuBanLe : DevExpress.XtraReports.UI.XtraReport
    {
        int _KT = 1;// 0 khong in kt; 1 in kt
        public rptxPhieuBanLe()
        {
            InitializeComponent();
            Export_DataBinding();
        }
        public rptxPhieuBanLe(int KT)
        {
            _KT = KT;
            InitializeComponent();
            Export_DataBinding();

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
            lblNgayIn.Text = Config.DateNow.ToString("dd/MM/yyyy");
            if (Items.Count > 0)
            {
                lblNgayIn.Text = Config.DateNow.ToString("dd/MM/yyyy");
                var Item = Items[0];
                lblTenCongTy.Text = Item.Company_Name;
                lblDiaChi.Text = Item.Company_Address;
                lblDienThoai.Text = Item.Company_PhoneNumber;

                lblLinhVucKD.Text = Item.Company_Business;
                lblGhiChu2.Text = Item.Company_Note;
                if (Item.Company_Logo != null)
                {
                    ptrLogo.Image = Image.FromStream(new Common().GetImage(Item.Company_Logo));
                    ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
                }
                if (Item.QrCode != null)
                {
                    ptrQr.Image = Image.FromStream(new Common().GetImage(Item.QrCode));
                    ptrQr.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            int Customer_ID = 0;
            int.TryParse(GetCurrentColumnValue("Customer_ID").ToString(), out Customer_ID);
            //DataTable tbThongTinKhachHang = new Customer_Dao().Customer_ThongTinKhachHang(Customer_ID);
            //lblSoDon.Text = tbThongTinKhachHang.Rows[0]["TotalOrder"] + "";
            //lblNhomKhachHang.Text = tbThongTinKhachHang.Rows[0]["GroupCustomer"] + "";

        }
        public void Export_DataBinding()
        {
            lblPhieu.DataBindings.Add("Text", DataSource, "Bill_Number");
            lblNgay.DataBindings.Add("Text", DataSource, "Date_Export", Config._FormatDate);
            lblTenKhachHang.DataBindings.Add("Text", DataSource, "Customer_Name");
            lblMaKH.DataBindings.Add("Text", DataSource, "Code");
            lblDiaChiKH.DataBindings.Add("Text", DataSource, "Address");
            lblDienThoaiKH.DataBindings.Add("Text", DataSource, "NumberPhone");
            //lblNgayGiao.DataBindings.Add("Text", DataSource, "Date_Delivery", Config._FormatDate);         
            colTenSanPham.DataBindings.Add("Text", DataSource, "Product_Name");
            colSoLuong.DataBindings.Add("Text", DataSource, "Quantity", Config._FormatNumber_Dynamic);
            //colGhiChu.DataBindings.Add("Text", DataSource, "DetailNotes");
            colDVT.DataBindings.Add("Text", DataSource, "Unit_Name");
            colDonGia.DataBindings.Add("Text", DataSource, "Price_Export", Config._FormatNumber_Dynamic);
            lblGhiChu.DataBindings.Add("Text", DataSource, "Notes");
            lblSoXe.DataBindings.Add("Text", DataSource, "XeVanChuyen");
            //colMaSanPham.DataBindings.Add("Text", DataSource, "Barcode");
            colCK.DataBindings.Add("Text", DataSource,"Discount", Config._FormatNumber_Dynamic);
        }

        int i = 0;
        decimal TongTien = 0;
        decimal TongTienChietKhau = 0;
        decimal TongTienPhaiTra = 0;
        decimal TongTienVAT = 0;
        decimal TruVaoTong = 0;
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
            decimal.TryParse(GetCurrentColumnValue("Price_Export").ToString(), out DonGia);
            decimal SoLuong = 0;
            decimal.TryParse(GetCurrentColumnValue("Quantity").ToString(), out SoLuong);
            decimal TruVaoTong = 0;
            decimal.TryParse(GetCurrentColumnValue("SubtractTotal").ToString(), out TruVaoTong);
            ThanhTien = DonGia * SoLuong;
            TienChietKhau = ThanhTien * CK / 100;
            TongTienChietKhau += TienChietKhau;
            TongTien += ThanhTien;
            TienThueVAT = (ThanhTien - TienChietKhau) * VAT / 100;
            TongTienVAT += TienThueVAT;
            TongTienPhaiTra = TongTien - TongTienChietKhau + TienThueVAT - TruVaoTong;
            colThanhTien.Text = string.Format(Config._FormatNumber_Dynamic, ThanhTien);
            colTienPhaiTra.Text = string.Format(Config._FormatNumber, TongTienPhaiTra);          
            //colTienChu.Text = new Common().ChuyenSo(Math.Round(TongTienPhaiTra,MidpointRounding.AwayFromZero).ToString());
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
            int Customer_ID = 0;
            int ExportID = 0;
            int StaffID = 0;
            decimal ThanhToan = 0;
            int.TryParse(GetCurrentColumnValue("Customer_ID").ToString(), out Customer_ID);
            int.TryParse(GetCurrentColumnValue("Export_ID").ToString(), out ExportID);
            int.TryParse(GetCurrentColumnValue("Staff_ID").ToString(), out StaffID);
            lblNguoiLapPhieu.Text = "";
            lblDienThoaiNguoiLapPhieu.Text = "";
            User_Dto objUser = new User_Dao().User_GetByID(StaffID);
            if (objUser != null)
            {
                lblNguoiLapPhieu.Text = objUser.DisplayName;
                lblDienThoaiNguoiLapPhieu.Text = objUser.PhoneNumber;
            }
            List<Receipt_Dto> lstReceipt = new Receipt_Dao().GetByExportID(ExportID);
            if (lstReceipt.Count > 0)
            {
                ThanhToan = lstReceipt[0].Amount;
            }
            DebtsCustomer_Dto MyDebtsItem = new DebtsCustomer_Dto();
            DataTable DebtsTB = new Debts_Dao().Debts_GetAllCustomer(Customer_ID);
            MyDebtsItem.TotalDebts = decimal.Parse(DebtsTB.Rows[0]["Debts"].ToString());
            MyDebtsItem.TotalPayment = decimal.Parse(DebtsTB.Rows[0]["TotalPayment"].ToString()) + decimal.Parse(DebtsTB.Rows[0]["TotalPayment2"].ToString());
            MyDebtsItem.TotalReturnPayment = decimal.Parse(DebtsTB.Rows[0]["TotalReturnWarehouse"].ToString());
            MyDebtsItem.TotalReturnWarehouse = decimal.Parse(DebtsTB.Rows[0]["TotalReturnPayment"].ToString());
            //MyDebtsItem.Debts = decimal.Parse(DebtsTB.Rows[0]["AccumulatedDebt"].ToString());
            decimal TongCongNo = 0;
            TongCongNo = MyDebtsItem.TotalDebts - (MyDebtsItem.TotalPayment - ThanhToan);
            TongCongNo = Math.Round(TongCongNo, 0, MidpointRounding.AwayFromZero);
            decimal NoHienTai = 0;
            decimal NoCu = 0;
            decimal.TryParse(colTienPhaiTra.Text, out NoHienTai);
            if (TongCongNo < 0)
            {
                TongCongNo = TongCongNo - ThanhToan;
                TongCongNo = Math.Abs(TongCongNo);
                lblConNo1.Text = "Còn thừa tính đến ngày:" + Common.ConvertDatetimeToDate(Config.DateNow) + ":";
                lblConNo.Text = string.Format(Config._FormatNumber, TongCongNo);
                txtNoCu.Text = "CÒN THỪA";
                NoCu = TongCongNo + NoHienTai;
                colNoCu.Text = string.Format(Config._FormatNumber, NoCu);
                xrTableCell5.Text = "TỔNG CÒN THỪA";
                colTongNo.Text = string.Format(Config._FormatNumber, TongCongNo);

            }
            else
            {

                lblConNo1.Text = "Còn nợ tính đến ngày:" + Config.DateNow.ToString("dd/MM/yyyy") + ":";
                lblConNo.Text = string.Format(Config._FormatNumber, TongCongNo - ThanhToan);
                NoCu = TongCongNo - NoHienTai;
                txtNoCu.Text = "NỢ CŨ";
                colNoCu.Text = string.Format(Config._FormatNumber, NoCu);
                decimal tongno = 0;
                tongno = TongTienPhaiTra + NoCu - ThanhToan;
                colTongNo.Text = string.Format(Config._FormatNumber, tongno);
                if (tongno > 0)
                {
                    colTienChu.Text = new Common().ChuyenSo(Math.Round(tongno, MidpointRounding.AwayFromZero).ToString());
                }
                if (NoCu < 0)
                {
                    NoCu = Math.Abs(NoCu);
                    lblConNo2.Text = "Đã thanh toán:";
                    txtNoCu.Text = "CÒN THỪA";
                    colNoCu.Text = string.Format(Config._FormatNumber, NoCu);
                }
                lblNoCu.Text = string.Format(Config._FormatNumber, NoCu);

            }
            colTongTienCK.Text = string.Format(Config._FormatNumber, TongTienChietKhau);
            colThanhToan.Text = string.Format(Config._FormatNumber, ThanhToan);
            DateTime MyTime = DateTime.Now;
            lblNgayIn.Text = MyTime.Hour.ToString() + ":" + MyTime.Minute.ToString() + " Ngày " + MyTime.ToString("dd/MM/yyyy");

        }

    }
}
