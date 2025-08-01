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
    public partial class frNhaCungCap :DevComponents.DotNetBar.Office2007Form
    {
        int _Status = 0;
        int _Provider_ID = 0;
        public delegate void MyDelegate(int Area_ID);
        public MyDelegate Sender_Provider;
        public frNhaCungCap()
        {
            InitializeComponent();
        }
        public frNhaCungCap(int Status)
        {
            InitializeComponent();
            _Status = Status;

        }
        public frNhaCungCap(int Customer, int Status)
        {
            InitializeComponent();
            _Provider_ID = Customer;
            _Status = Status;
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Clear()
        {
            txtTenNhaCungCap.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtEmail.Clear();
            txtFax.Clear();
            txtGhiChu.Clear();
            txtMaSoThue.Clear();
            txtSoTaiKhoan.Clear();
            txtTenNganHang.Clear();
            cboKhuVuc.SelectedValue = 0;
            cboKhuVuc.Text = "[Chọn khu vưc]";

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            Provider_Dto MyProviderItem = new Provider_Dto();
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }
            MyProviderItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            if (txtTenNhaCungCap.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên nhà cung cấp");
                txtTenNhaCungCap.BackColor = Color.Yellow;
                txtTenNhaCungCap.Focus();
                return;
            }
            txtTenNhaCungCap.BackColor = Color.White;
            MyProviderItem.Provider_Name = Common.ChuanHoaTen(txtTenNhaCungCap.Text.Trim());
            if (txtDiaChi.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập địa chỉ nhà cung cấp");
                txtDiaChi.BackColor = Color.Yellow;
                txtDiaChi.Focus();
                return;
            }
            txtDiaChi.BackColor = Color.White;
            MyProviderItem.Provider_Address = txtDiaChi.Text.Trim();
            MyProviderItem.NumberPhone = txtDienThoai.Text.Trim();
            if (txtEmail.Text.Trim() != "")
            {
                if (Common.CheckEmail(txtEmail.Text.Trim()) == false)
                {
                    MessageBox.Show("Email không hợp lệ");
                    txtEmail.BackColor = Color.Yellow;
                    txtEmail.Focus();
                    return;
                }
                else
                {
                    MyProviderItem.Email = txtEmail.Text.Trim();
                }
            }
            txtEmail.BackColor = Color.White;
            MyProviderItem.Fax = txtFax.Text.Trim();
            if (cboKhuVuc.SelectedValue != null && cboKhuVuc.SelectedValue.ToString().Trim() != "")
            {               
                MyProviderItem.Area_ID = int.Parse(cboKhuVuc.SelectedValue.ToString());
            }
           
            MyProviderItem.TaxCode = txtMaSoThue.Text.Trim();
            MyProviderItem.Account = txtSoTaiKhoan.Text.Trim();
            MyProviderItem.Bank = txtTenNganHang.Text.Trim();
            MyProviderItem.Notes = txtGhiChu.Text.Trim();
            if (_Status == 1)
            {
                if (new Provider_Dao().Provider_Insert(MyProviderItem) != 0)
                {
                    try
                    {
                        Sender_Provider(MyProviderItem.Area_ID);
                    }
                    catch (Exception ex) { }
                    MessageBox.Show("Lưu thành công");
                    Clear();
                }
            }
            if (_Status == 2)
            {
                MyProviderItem.Provider_ID= _Provider_ID;
                if (new  Provider_Dao().Provider_Update(MyProviderItem) != 0)
                {
                     Sender_Provider (MyProviderItem.Area_ID);
                    MessageBox.Show("Lưu thành công");
                }
            }

        }

        private void frKhachHang_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
            if (_Status == 2)
            {
                Provider_Dto MyProviderItem = new Provider_Dao().Provider_GetByID(_Provider_ID);
                if (MyProviderItem != null)
                {
                    cbChiNhanh.SelectedValue = MyProviderItem.ChiNhanhID;
                    txtTenNhaCungCap.Text = MyProviderItem.Provider_Name;
                    txtDiaChi.Text = MyProviderItem.Provider_Address;
                    txtDienThoai.Text = MyProviderItem.NumberPhone;
                    txtEmail.Text = MyProviderItem.Email;
                    txtFax.Text = MyProviderItem.Fax;
                    txtMaSoThue.Text = MyProviderItem.TaxCode;
                    txtSoTaiKhoan.Text = MyProviderItem.Account;
                    txtTenNganHang.Text = MyProviderItem.Bank;
                    cboKhuVuc.SelectedValue = MyProviderItem.Area_ID;
                    txtGhiChu.Text = MyProviderItem.Notes;
                 
                   
                }
            }
            
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_KhuVuc();
 
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_KhuVuc()
        {
            cboKhuVuc.DisplayMember = "ListName";
            cboKhuVuc.ValueMember = "ID";
            cboKhuVuc.DataSource = new List_Dao().List_GetByTypeList_ID(100, true);
            cboKhuVuc.SelectedValue = 0;
            cboKhuVuc.Text = "[Chọn khu vực]";
        }
      
    }
}
