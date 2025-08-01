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
    public partial class rptxPhieuBanHang : DevExpress.XtraReports.UI.XtraReport
    {
        public rptxPhieuBanHang()
        {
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
            lblNgayIn.Text = Config.DateNow.ToString("dd/MM/yyyy");
            List<CompanyInfo_Dto> Items = new CompanyInfo_Dao().GetByChiNhanhID(Config.ChiNhanhID);
            if (Items.Count>0)
            {
                var Item = Items[0];
                lblTenCongTy.Text = Item.Company_Name;
                lblDiaChi.Text = Item.Company_Address;
                lblDienThoai.Text = Item.Company_PhoneNumber;
                lblLinhVucKD.Text = Item.Company_Business;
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
           

        }
        public void Export_DataBinding()
        {
            lblPhieu.DataBindings.Add("Text", DataSource, "Bill_Number");
            lblMaKH.DataBindings.Add("Text", DataSource, "Code");
            lblNgay.DataBindings.Add("Text", DataSource, "Date_Export", Config._FormatDate);
            lblTenKhachHang.DataBindings.Add("Text", DataSource, "Customer_Name");
            lblDiaChiKH.DataBindings.Add("Text", DataSource, "Address");
            lblDienThoaiKH.DataBindings.Add("Text", DataSource, "NumberPhone");
            colTenSanPham.DataBindings.Add("Text", DataSource, "Product_Name");
            colGhiChu.DataBindings.Add("Text", DataSource, "CategoryName_Li");
            colSoLuong.DataBindings.Add("Text", DataSource, "Quantity", Config._FormatNumber_Dynamic);
            colDonGia.DataBindings.Add("Text", DataSource, "Price_Export", Config._FormatNumber_Dynamic);
            //colThanhTien.DataBindings.Add("Text", DataSource, "Amount", Config._FormatNumber_Dynamic);              
           // colVAT.DataBindings.Add("Text", DataSource, "VAT", Config._FormatNumber_Dynamic);
            colGhiChu.DataBindings.Add("Text", DataSource, "DetailNotes");
            colDVT.DataBindings.Add("Text", DataSource, "Unit_Name");
            lblGhiChu.DataBindings.Add("Text", DataSource, "Notes");
            lblSoXe.DataBindings.Add("Text", DataSource, "XeVanChuyen");
            //colChietKhau.DataBindings.Add("Text", DataSource, "Discount", Config._FormatNumber_Dynamic);

        }

        int i = 0;
        decimal TongTien = 0;     
        decimal TongTienChietKhau = 0;      
        decimal VAT = 0;
       
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            i = i + 1;
            colSTT.Text = i.ToString();
            decimal ThanhTien = (decimal)GetCurrentColumnValue("Quantity") * (decimal)GetCurrentColumnValue("Price_Export");
            colThanhTien.Text = string.Format(Config._FormatNumber_Dynamic, ThanhTien);
            VAT = (decimal)((DataRowView)GetCurrentRow()).Row["VAT"];          
            decimal ChietKhau = (decimal)((DataRowView)GetCurrentRow()).Row["Discount"];
            if (ChietKhau == 0)
            {
                colChietKhau.Text = "";
            }
            else
            {
                colChietKhau.Text = string.Format(Config._FormatNumber_Dynamic, ChietKhau)+"%";
            }
           
            decimal TienChietKhau = ThanhTien * ChietKhau / 100;
            TongTien += ThanhTien;
            TongTienChietKhau += TienChietKhau;
        }
        private void GroupFooter1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            colTongTienChietKhau.Text = string.Format(Config._FormatNumber, TongTienChietKhau);
            decimal TongTienSauCK = TongTien - TongTienChietKhau;
            colTongCong.Text = string.Format(Config._FormatNumber, TongTienSauCK);
            decimal TongTienThue = TongTienSauCK * VAT / 100;
            colTongTienThueVAT.Text = string.Format(Config._FormatNumber, TongTienThue);
            decimal TongTienThanhToan = TongTienSauCK + TongTienThue;
            colTongTienThanhToan.Text = string.Format(Config._FormatNumber, TongTienThanhToan);           
            colVAT.Text = VAT + "%";
            colTienChu.Text = new Common().ChuyenSo(Math.Round(TongTienThanhToan, MidpointRounding.AwayFromZero).ToString());
            int Customer_ID = 0;
            int ExportID = 0;
            decimal ThanhToan = 0;
            Customer_ID = (int)GetCurrentColumnValue("Customer_ID");           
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
            if (TongCongNo > 0)
            {
                lblTongCongNo.Text = "Tổng số nợ của quý khách đến cuối ngày là: " + string.Format(Config._FormatNumber, TongCongNo);
            }
            else
            {
                lblTongCongNo.Text = "";
            }
        }

    }
}
