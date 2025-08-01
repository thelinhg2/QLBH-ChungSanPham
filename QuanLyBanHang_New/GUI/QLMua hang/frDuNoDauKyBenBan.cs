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
    public partial class frDuNoDauKyBenBan :DevComponents.DotNetBar.Office2007Form 
    {
        int _Status = 0;
        int _Debts_ID = 0;
        public delegate void MyDelegate();
        public MyDelegate MySender_DebtsBeginSale;

        public frDuNoDauKyBenBan()
        {
            InitializeComponent();
        }

        public frDuNoDauKyBenBan(int Status)
        {
            InitializeComponent();
            _Status = Status;
        }
        public frDuNoDauKyBenBan(int Debts_ID, int Status)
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
                DebtsBeginProvider_Dto MyDebtsBeginProvider = new  DebtsBeginProvider_Dao().DebtsBeginProvider_GetByID(_Debts_ID);
                if (MyDebtsBeginProvider != null)
                {
                    cboNhaCungCap.SelectedValue = MyDebtsBeginProvider.Provider_ID;
                    txtSoPhieu.Text = MyDebtsBeginProvider.Bill_Number;
                    if (MyDebtsBeginProvider.Total_Amount > 0)
                    {
                        rbNo.Checked = true;
                        txtSoTien.Text = MyDebtsBeginProvider.Total_Amount.ToString();
                    }
                    else
                    {
                        rbCo.Checked = true;
                        txtSoTien.Text = MyDebtsBeginProvider.Total_Payment.ToString();
                    }
                    txtGhiChu.Text = MyDebtsBeginProvider.Notes;
                    dtNgayLapPhieu.Value = MyDebtsBeginProvider.Datetime_Bill;

                }
            }
         
        }
        public void Load_DanhMuc()
        {
            txtSoPhieu.Text = new DebtsBeginProvider_Dao().DebtsBeginProvider_AutoNumber();
            dtNgayLapPhieu.Value = Config.DateNow;
            rbNo.Checked = true;
            Load_NhaCungCap();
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
        public void Load_NhaCungCap()
        {
            List<Provider_Dto> listProvider = new  Provider_Dao().Provider_GetAll(Config.ChiNhanhID);
            for (int i = 0; i < listProvider.Count; i++)
            {
                listProvider[i].Provider_Name = listProvider[i].Provider_Name + " - Mã NCC:" + listProvider[i].Provider_ID;
            }
            cboNhaCungCap.DisplayMember = "Provider_Name";
            cboNhaCungCap.ValueMember = "Provider_ID";
            cboNhaCungCap.DataSource = listProvider;
            cboNhaCungCap.SelectedValue = 0;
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
            txtSoPhieu.Text = new DebtsBeginProvider_Dao().DebtsBeginProvider_AutoNumber();
            txtSoTien.Clear();
            rbNo.Checked = true;
            cboNhaCungCap.SelectedValue = 0;
           
             
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {

            DebtsBeginProvider_Dto MyDebtsBeginProvider = new DebtsBeginProvider_Dto();
            if (cboNhaCungCap.SelectedValue == null || cboNhaCungCap.SelectedValue.ToString().Trim() == "")
            {
                cboNhaCungCap.Focus();
                MessageBox.Show("Bạn chưa nhập khách hàng");
                return;
            }
            MyDebtsBeginProvider.Provider_ID= int.Parse(cboNhaCungCap.SelectedValue.ToString());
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
                MyDebtsBeginProvider.Total_Amount = SoTien;
            }
            else
            {
                MyDebtsBeginProvider.Total_Payment = SoTien;
            }          
            if (new DebtsBeginProvider_Dao().DebtsBeginProvider_CheckNumber(txtSoPhieu.Text.Trim())==0 && _Status != 2)
            {
                txtSoPhieu.Focus();
                txtSoPhieu.BackColor = Color.Yellow;
                MessageBox.Show("Số phiếu đã tồn tại");
                return;
            }
            txtSoPhieu.BackColor = Color.White;
            MyDebtsBeginProvider.Bill_Number = txtSoPhieu.Text.Trim();

            if (Common.CheckErrordate(dtNgayLapPhieu.Value) == false)
            {
                dtNgayLapPhieu.Focus();
                MessageBox.Show("Ngày lập phiếu không hợp lệ");
                return;
            }
            MyDebtsBeginProvider.Datetime_Bill=dtNgayLapPhieu.Value;
            MyDebtsBeginProvider.Notes = txtGhiChu.Text.Trim();
            if (_Status == 1)
            {
                new DebtsBeginProvider_Dao().DebtsBeginProvider_Insert(MyDebtsBeginProvider);
                MySender_DebtsBeginSale();
                MessageBox.Show("Lưu thành công");
                Clear();
            }
            if (_Status == 2)
            {
                MyDebtsBeginProvider.Debts_ID = _Debts_ID;
                new DebtsBeginProvider_Dao().DebtsBeginProvider_Update(MyDebtsBeginProvider);
                MySender_DebtsBeginSale();
                MessageBox.Show("Lưu thành công");
            }

        }

        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if( cboNhaCungCap.SelectedValue != null &&  cboNhaCungCap.SelectedValue.ToString().Trim() != "")
            {
                Provider_Dto MyProviderItem = new Provider_Dao().Provider_GetByID((int) cboNhaCungCap.SelectedValue);
                if (MyProviderItem == null)
                    return;
                txtDiaChi.Text = MyProviderItem.Provider_Address;
                txtDienThoai.Text = MyProviderItem.NumberPhone;

            }
        }

        private void cboNhaCungCap_Leave(object sender, EventArgs e)
        {
            if ( cboNhaCungCap.SelectedValue == null ||  cboNhaCungCap.SelectedValue.ToString().Trim() == "")
            {
                txtDiaChi.Clear();
                txtDienThoai.Clear();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frNhaCungCap fr = new frNhaCungCap(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_NhaCungCap();
            if ( cboNhaCungCap.Items.Count > 0)
            {
                try
                {
                    cboNhaCungCap.SelectedIndex = cboNhaCungCap.Items.Count - 1;
                }
                catch (Exception ex)
                { }

            }
        }
      
       
    }
}
