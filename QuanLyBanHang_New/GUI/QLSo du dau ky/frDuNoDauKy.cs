using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Dto;
using DataAcess;
using Business;

namespace QuanLyBanHang_New
{
    public partial class frDuNoDauKy :DevComponents.DotNetBar.Office2007Form 
    {

        int _Status = 0;
        int _Debts_ID = 0;
        public delegate void MyDelegate();
        public MyDelegate MySender_DebtsBegin;

        public frDuNoDauKy()
        {
            InitializeComponent();
        }

        public frDuNoDauKy(int Status)
        {
            InitializeComponent();
            _Status = Status;
        }
        public frDuNoDauKy(int Debts_ID, int Status)
        {
            InitializeComponent();
            _Debts_ID = Debts_ID;
            _Status = Status;
        }

        private void frDuNoDauKy_Load(object sender, EventArgs e)
        {           
            Load_CauHinh();
            Load_DanhMuc();
            if (_Status == 2)
            {
                DebtsBegin_Dto MyDebtsBegin = new DebtsBegin_Dao().DebtsBegin_GetByID(_Debts_ID);
                if (MyDebtsBegin != null)
                {
                    cboKhachHang.SelectedValue = MyDebtsBegin.Customer_ID;
                    txtSoPhieu.Text = MyDebtsBegin.Bill_Number;
                    if (MyDebtsBegin.Total_Amount > 0)
                    {
                        rbNo.Checked = true;
                        txtSoTien.Text = MyDebtsBegin.Total_Amount.ToString();
                    }
                    else
                    {
                        rbCo.Checked = true;
                        txtSoTien.Text = MyDebtsBegin.Total_Payment.ToString();
                    }
                    txtGhiChu.Text = MyDebtsBegin.Notes;
                    dtNgayLapPhieu.Value = MyDebtsBegin.Datetime_Bill;

                }
            }
         
        }
        public void Load_DanhMuc()
        {
            txtSoPhieu.Text = new DebtsBegin_Dao().DebtsBegin_AutoNumber();
            dtNgayLapPhieu.Value = Config.DateNow;
            rbNo.Checked = true;
            Load_KhachHang();
        }
        public void  Load_CauHinh()
        {
            txtSoTien.MaxLength = Config._MaxCustom;
        }

        private void txtSoTien_TextChanged(object sender, EventArgs e)
        {
            try
            {

                if (txtSoTien.Text.Trim() == "")
                {
                    return;
                }


                txtSoTien.Text = string.Format(Config._FormatNumber, decimal.Parse(txtSoTien.Text));
                txtSoTien.SelectionStart = txtSoTien.Text.Length;

            }
            catch (Exception ex)
            { }
        }

        private void txtSoTien_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Delete)
            {
                e.Handled = true;
            }
        }
        public void Load_KhachHang()
        {
            List<Customer_Dto> listCustomer = new Customer_Dao().Customer_GetAll(Config.ChiNhanhID);
            for (int i = 0; i < listCustomer.Count; i++)
            {
                listCustomer[i].Customer_Name = listCustomer[i].Customer_Name + " - Mã KH:" + listCustomer[i].Customer_ID;
            }
            cboKhachHang.DisplayMember = "Customer_Name";
            cboKhachHang.ValueMember = "Customer_ID";
            cboKhachHang.DataSource = listCustomer;
            cboKhachHang.SelectedValue = 0;
            txtDiaChi.Clear();
            txtDienThoai.Clear();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Clear()
        {
            txtGhiChu.Clear();
            txtSoPhieu.Text = new DebtsBegin_Dao().DebtsBegin_AutoNumber();
            txtSoTien.Clear();
            rbNo.Checked = true;
            cboKhachHang.SelectedValue = 0;
           
             
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {

            DebtsBegin_Dto MyDebtsBegin = new DebtsBegin_Dto();
            if (cboKhachHang.SelectedValue == null || cboKhachHang.SelectedValue.ToString().Trim() == "")
            {
                cboKhachHang.Focus();
                MessageBox.Show("Bạn chưa nhập khách hàng");
                return;
            }
            MyDebtsBegin.Customer_ID= int.Parse(cboKhachHang.SelectedValue.ToString());
            MyDebtsBegin.ChiNhanhID = Config.ChiNhanhID;
            decimal SoTien = 0;
            decimal.TryParse(txtSoTien.Text, out SoTien);
            if (SoTien <= 0)
            {
                txtSoTien.Focus();
                txtSoTien.BackColor = Color.Yellow;
                MessageBox.Show("Dư nợ cuối kỳ phải > 0");
                return;
            }
            txtSoTien.BackColor = Color.White;
           
            if (rbNo.Checked== true)
            {
                MyDebtsBegin.Total_Amount = SoTien;
            }
            else
            {
                MyDebtsBegin.Total_Payment = SoTien;
            }     
            
            if (new DebtsBegin_Dao().DebtsBegin_CheckNumber(txtSoPhieu.Text.Trim())==0 && _Status != 2)
            {
                txtSoPhieu.Focus();
                txtSoPhieu.BackColor = Color.Yellow;
                MessageBox.Show("Số phiếu đã tồn tại");
                return;
            }
            txtSoPhieu.BackColor = Color.White;
            MyDebtsBegin.Bill_Number = txtSoPhieu.Text.Trim();

            if (Common.CheckErrordate(dtNgayLapPhieu.Value) == false)
            {
                dtNgayLapPhieu.Focus();
                MessageBox.Show("Ngày lập phiếu không hợp lệ");
                return;
            }
            MyDebtsBegin.Datetime_Bill=dtNgayLapPhieu.Value;
            MyDebtsBegin.Notes = txtGhiChu.Text.Trim();
            if (_Status == 1)
            {
                new DebtsBegin_Dao().DebtsBegin_Insert(MyDebtsBegin);
                MySender_DebtsBegin();
                MessageBox.Show("Lưu thành công");
                Clear();
            }
            if (_Status == 2)
            {
                MyDebtsBegin.Debts_ID = _Debts_ID;
                new DebtsBegin_Dao().DebtsBegin_Update(MyDebtsBegin);
                MySender_DebtsBegin();
                MessageBox.Show("Lưu thành công");
            }



       
        }

        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if( cboKhachHang.SelectedValue != null &&  cboKhachHang.SelectedValue.ToString().Trim() != "")
            {
                Customer_Dto MyCustomerItem = new Customer_Dao().Customer_GetByID((int) cboKhachHang.SelectedValue);
                if (MyCustomerItem == null)
                    return;
                txtDiaChi.Text = MyCustomerItem.Address;
                txtDienThoai.Text = MyCustomerItem.NumberPhone;

            }
        }

        private void cboKhachHang_Leave(object sender, EventArgs e)
        {
            if ( cboKhachHang.SelectedValue == null ||  cboKhachHang.SelectedValue.ToString().Trim() == "")
            {
                txtDiaChi.Clear();
                txtDienThoai.Clear();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frKhachHang fr = new frKhachHang(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_KhachHang();
            if ( cboKhachHang.Items.Count > 0)
            {
                try
                {
                    cboKhachHang.SelectedIndex = cboKhachHang.Items.Count - 1;
                }
                catch (Exception ex)
                { }

            }
        }
      
       
    }
}
