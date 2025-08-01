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
    public partial class frThuNoiBo : DevComponents.DotNetBar.Office2007Form
    {
        int _Status = 0;// 1 them 2 sua
        int _ID = 0;
        public delegate void Mydelegare();
        public Mydelegare ThuNoiBo_Sender;
        public frThuNoiBo()
        {
            InitializeComponent();
        }
        public frThuNoiBo(int Status)
        {
            InitializeComponent();
            _Status = Status;
        }
        public frThuNoiBo(int Status, int ID)
        {
            InitializeComponent();
            _Status = Status;
            _ID = ID;
        }     
        private void Load_DuAn()
        {
            List<List_Dto> lstCongTrinh = new List<List_Dto>();
            List_Dto obj = new List_Dto();
            lstCongTrinh = new List_Dao().List_GetByTypeList_ID(111, true);
            cboDuAn.DisplayMember = "ListName";
            cboDuAn.ValueMember = "ID";
            List_Dto MyListItem = new List_Dto();
            obj.ID = 0;
            obj.ListName = "-----";
            lstCongTrinh.Insert(0, obj);
            cboDuAn.DataSource = lstCongTrinh;
        }

        private void Load_Kho()
        {
            DataTable MyTb = new Warehouse_Dao().Warehouse_GetByIds(Config._UserInfo.WarehouseID, (int)cbChiNhanh.SelectedValue);
            DataRow row = MyTb.NewRow();
            row["Warehouse_Name"] = "-----";
            row["Warehouse_ID"] = 0;
            cboThuocKho.ValueMember = "Warehouse_ID";
            cboThuocKho.DisplayMember = "Warehouse_Name";
            cboThuocKho.DataSource = MyTb;
        }
        private void Load_KhoanChi()
        {
            List<List_Dto> lstKhoanChi = new List_Dao().List_GetByTypeList_ID(112, true);
            cboKhoanChi.ValueMember = "ID";
            cboKhoanChi.DisplayMember = "ListName";
            cboKhoanChi.DataSource = lstKhoanChi;
        }

        private void Clear()
        {
            txtSoTien.Clear();
            txtGhiChu.Clear();
            cboThuocKho.SelectedValue = 0;
            cboThuocKho.Text = "[Chọn nhân viên]";

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            InternalReceivables_Dto obj = new InternalReceivables_Dto();
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }
            obj.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            if (cboKhoanChi.SelectedValue == null || cboKhoanChi.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn khoản chi");
                cboKhoanChi.Focus();
                return;
            }
            if (cboDuAn.SelectedValue != null && cboDuAn.SelectedValue.ToString().Trim() != "")
            {
                obj.ProjectID = (int)cboDuAn.SelectedValue;
            }
            obj.InternalReceivablesID = int.Parse(cboKhoanChi.SelectedValue.ToString());
            if (txtSoTien.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập số tiền");
                txtSoTien.Focus();
                return;
            }
            obj.MoneyInternal = decimal.Parse(txtSoTien.Text);
            if (Common.CheckErrordate(dtNgayLapPhieu.Value) == false)
            {
                MessageBox.Show("Ngày lập phiếu không hợp lệ");
                dtNgayLapPhieu.Focus();
                return;

            }
            obj.DateInternalReceivables = dtNgayLapPhieu.Value;
            if (cboThuocKho.SelectedValue == null || cboThuocKho.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn kho hàng");
                cboThuocKho.Focus();
                return;
            }
            obj.FormPaymentID = (int)cboHinhThucTT.SelectedValue;
            if (cboHinhThucTT.SelectedValue != null && (int)cboHinhThucTT.SelectedValue == 347)
            {
                if (cboSoTaiKhoan.SelectedValue == null || cboSoTaiKhoan.SelectedValue.ToString().Trim() == "")
                {
                    MessageBox.Show("Bạn chưa chọn số tài khoản");
                    return;
                }
                obj.AccountNumber = cboSoTaiKhoan.SelectedValue.ToString();
            }
            if (cbNguoiThu.SelectedValue != null && cbNguoiThu.SelectedValue.ToString().Trim() != "")
            {
                obj.NguoiThuID = (int)cbNguoiThu.SelectedValue;
            }
            obj.WarehouseID = int.Parse(cboThuocKho.SelectedValue.ToString());
            obj.Note = txtGhiChu.Text.Trim();
            obj.UserID = Config._UserInfo.UserNameID;
            obj.UserName = Config._UserInfo.UserName;
            if (_Status == 1)
            {
                new InternalReceivables_Dao().InternalReceivables_Insert(obj);
                ThuNoiBo_Sender();
            }
            if (_Status == 2)
            {
                obj.ID = _ID;
                int index = new InternalReceivables_Dao().InternalReceivables_Update(obj);
                if (index != 0)
                {
                    ThuNoiBo_Sender();
                }
                else
                {
                    MessageBox.Show("Đã có lỗi xẩy ra trong quá trình cập nhật");
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSoTien_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Delete)
            {
                e.Handled = true;
            }
        }

        private void txtSoTien_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtSoTien.Text = string.Format(Config._FormatNumber, decimal.Parse(txtSoTien.Text.Trim()));
                txtSoTien.SelectionStart = txtSoTien.Text.Length;
            }
            catch (Exception ex)
            { }
        }
        private void Load_NguoiNhan()
        {

            User_Dto obj = new User_Dto();
            var lstUser = new User_Dao().User_GetAll();
            cbNguoiThu.DisplayMember = "UserName";
            cbNguoiThu.ValueMember = "UserNameID";
            User_Dto MyListItem = new User_Dto();
            obj.UserNameID = 0;
            obj.UserName = "-----";
            DataRow row = lstUser.NewRow();
            row["UserName"] = "-----";
            row["UserNameID"] = 0;
            lstUser.Rows.InsertAt(row, 0);
            cbNguoiThu.DataSource = lstUser;
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void frThuNoiBo_Load(object sender, EventArgs e)
        {
            LoadChiNhanh();
            Load_Kho();
            Load_KhoanChi();
            Load_DuAn();
            dtNgayLapPhieu.Value = DateTime.Now;
            Load_HinhThucTT();
            LoadSoTaiKhoan();
            Load_NguoiNhan();
            if (_Status == 2)
            {
                InternalReceivables_Dto obj = new InternalReceivables_Dao().InternalReceivables_GetByID(_ID);
                if (obj != null)
                {
                    cbChiNhanh.SelectedValue = obj.ChiNhanhID;
                    cboKhoanChi.SelectedValue = obj.InternalReceivablesID;
                    txtSoTien.Text = obj.MoneyInternal.ToString();
                    dtNgayLapPhieu.Value = obj.DateInternalReceivables;
                    cboThuocKho.SelectedValue = obj.WarehouseID;
                    txtGhiChu.Text = obj.Note;
                    cbNguoiThu.SelectedValue = obj.NguoiThuID;
                    cboHinhThucTT.SelectedValue = obj.FormPaymentID;
                    cboSoTaiKhoan.SelectedValue=obj.AccountNumber;
                }
            }

        }
        private void Load_HinhThucTT()
        {
            cboHinhThucTT.DataSource = new List_Dao().List_GetByTypeList_ID(95, true, "", 0, true);
            cboHinhThucTT.ValueMember = "ID";
            cboHinhThucTT.DisplayMember = "ListName";
        }
        private void LoadSoTaiKhoan()
        {
            DataTable tbSoTaiKhoan = new List_Dao().List_GetByTypeName("Số tài khoản", Config.ChiNhanhID);
            List<List_Dto> lst = new List<List_Dto>();
            List_Dto obj1 = new List_Dto();
            obj1.Notes = "Chọn tài khoản";
            obj1.ListName = "";
            lst.Add(obj1);
            foreach (DataRow row in tbSoTaiKhoan.Rows)
            {
                List_Dto obj = new List_Dto();
                obj.ListName = row["ListName"].ToString();
                obj.Notes = row["ListName"] + " | " + row["Notes"];
                lst.Add(obj);
            }
            cboSoTaiKhoan.DisplayMember = "Notes";
            cboSoTaiKhoan.ValueMember = "ListName";
            cboSoTaiKhoan.DataSource = lst;
        }
        private void cboHinhThucTT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHinhThucTT.SelectedValue != null && cboHinhThucTT.SelectedIndex > -1 && cboHinhThucTT.SelectedValue.ToString() != "")
            {
                if (cboHinhThucTT.SelectedValue.ToString() != "347")
                {
                    cboSoTaiKhoan.Enabled = false;
                    cboSoTaiKhoan.SelectedValue = "";
                }
                else
                {
                    cboSoTaiKhoan.Enabled = true;
                    cboSoTaiKhoan.SelectedValue = "";
                }
            }
        }
    }
}
