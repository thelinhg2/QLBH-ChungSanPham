using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DataAcess;
using Dto;
using Business;

namespace QuanLyBanHang_New
{
    public partial class frKho : DevComponents.DotNetBar.Office2007Form
    {
        int _Status = 0;
        int _Warehouse_ID = 0;
        public delegate void Mydelegare();
        public Mydelegare Warehouse_Sender;
        public frKho()
        {
            InitializeComponent();
        }
        public frKho(int Status)
        {
            InitializeComponent();
            _Status = Status;
        }
        public frKho(int Status, int Warehouse_ID)
        {
            InitializeComponent();
            _Status = Status;
            _Warehouse_ID = Warehouse_ID;
        }

        private void Kho_Load(object sender, EventArgs e)
        {
            LoadChiNhanh();
            if (_Status == 2)
            {
                Warehouse_Dto MyWarehouseItem = new Warehouse_Dao().Warehouse_GetByID(_Warehouse_ID);
                if (MyWarehouseItem != null)
                {
                    cbChiNhanh.SelectedValue = MyWarehouseItem.ChiNhanhID;
                    txtTenKho.Text = MyWarehouseItem.Warehouse_Name;
                    txtDiaChi.Text = MyWarehouseItem.Warehouse_Address;
                    txtDienThoai.Text = MyWarehouseItem.Warehouse_Phone;
                    txtSoFax.Text = MyWarehouseItem.Warehouse_Fax;
                    txtEmail.Text = MyWarehouseItem.Warehouse_Email;
                    txtGhiChu.Text = MyWarehouseItem.Warehouse_Notes;
                    cboNhanVien.SelectedValue = MyWarehouseItem.Staff_ID;
                    txtThuTu.Text = MyWarehouseItem.Sort.ToString();
                    chkTrangThai.Checked = MyWarehouseItem.Status;
                }
            }
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Clear()
        {
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtEmail.Clear();
            txtGhiChu.Clear();
            txtSoFax.Clear();
            txtTenKho.Clear();
            cboNhanVien.SelectedValue = 0;
            cboNhanVien.Text = "[Chọn nhân viên]";

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            Warehouse_Dto MyWarehouseItem = new Warehouse_Dto();
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }
            MyWarehouseItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            if (txtTenKho.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên kho");
                txtTenKho.BackColor = Color.Yellow;
                txtTenKho.Focus();
                return;
            }
            txtTenKho.BackColor = Color.White;
            MyWarehouseItem.Warehouse_Name = txtTenKho.Text.Trim();
            if (txtDiaChi.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập địa chỉ kho");
                txtDiaChi.BackColor = Color.Yellow;
                txtDiaChi.Focus();
                return;
            }
            txtDiaChi.BackColor = Color.White;
            MyWarehouseItem.Warehouse_Address = txtDiaChi.Text.Trim();
            MyWarehouseItem.Warehouse_Phone = txtDienThoai.Text.Trim();
            if (cboNhanVien.SelectedValue != null && cboNhanVien.SelectedValue.ToString().Trim() != "")
            {
                MyWarehouseItem.Staff_ID = (int)cboNhanVien.SelectedValue;
            }
            MyWarehouseItem.Warehouse_Fax = txtSoFax.Text.Trim();
            if (txtThuTu.Text.Trim() != "")
            {
                MyWarehouseItem.Sort = int.Parse(txtThuTu.Text);
            }
            MyWarehouseItem.Status = chkTrangThai.Checked;
            if (txtEmail.Text.Trim() != "")
            {
                if (Business.Common.CheckEmail(txtEmail.Text.Trim()) == false)
                {
                    MessageBox.Show("Email không hợp lệ");
                    txtEmail.BackColor = Color.Yellow;
                    txtEmail.Focus();
                    return;
                }
                else
                {
                    MyWarehouseItem.Warehouse_Email = txtEmail.Text.Trim();
                }
            }
            txtEmail.BackColor = Color.White;
            MyWarehouseItem.Warehouse_Notes = txtGhiChu.Text.Trim();
            if (_Status == 1)
            {
                int Warehouse_ID = new Warehouse_Dao().Warehouse_Insert(MyWarehouseItem);
                if (Warehouse_ID > 0)
                {
                    Warehouse_Sender();
                    MessageBox.Show("Lưu thành công");
                    Clear();
                }
                else
                {
                    MessageBox.Show("Tên kho này đã tồn tại");
                }


            }
            if (_Status == 2)
            {
                MyWarehouseItem.Warehouse_ID = _Warehouse_ID;
                int Warehouse_ID = new Warehouse_Dao().Warehouse_Update(MyWarehouseItem);
                if (Warehouse_ID != 0)
                {
                    Warehouse_Sender();

                }
                else
                {
                    MessageBox.Show("Tên kho này đã tồn tại");
                }
            }




        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
