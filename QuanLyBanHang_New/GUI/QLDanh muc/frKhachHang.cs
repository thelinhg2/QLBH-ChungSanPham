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
    public partial class frKhachHang : DevComponents.DotNetBar.Office2007Form
    {
        int _Status = 0;
        int _Customer = 0;
        List_Dto _IsYeuCauNhapDayDuThongTin = null;
        public delegate void MyDelegate(int Area_ID);
        public MyDelegate Sender_Customer;
        public frKhachHang()
        {
            InitializeComponent();
        }
        public frKhachHang(int Status)
        {
            InitializeComponent();
            _Status = Status;

        }
        public frKhachHang(int Customer, int Status)
        {
            InitializeComponent();
            _Customer = Customer;
            _Status = Status;
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Clear()
        {
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtEmail.Clear();
            txtGhiChu.Clear();
            txtMaSoThue.Clear();
            txtTenKh.Clear();
            cboNhomKh.SelectedValue = 0;
            cboNhomKh.Text = "[Chọn nhóm hàng]";
            cboKhuVuc.SelectedValue = 0;
            cboKhuVuc.Text = "[Chọn khu vực]";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (_IsYeuCauNhapDayDuThongTin.Status == true)
            {
                if (txtDiaChi.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa nhập địa chỉ khách hàng");
                    txtDiaChi.BackColor = Color.Yellow;
                    txtDiaChi.Focus();
                    return;
                }
                if (txtDienThoai.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa nhập điện thoại");
                    return;
                }
                if (cbNguonKhachHang.SelectedValue == null || cbNguonKhachHang.SelectedValue.ToString().Trim() == "0")
                {
                    MessageBox.Show("Bạn chưa chọn nguồn khách hàng");
                    return;
                }
                if (cboNhomKh.SelectedValue == null || cboNhomKh.SelectedValue.ToString().Trim() == "0")
                {
                    MessageBox.Show("Bạn chưa chọn nhóm khách hàng");
                    return;
                }
                if (cboKhuVuc.SelectedValue == null || cboKhuVuc.SelectedValue.ToString() == "0")
                {
                    MessageBox.Show("Bạn chưa chọn khu vực");
                    return;
                }
                if (cbMoiQuanHe.SelectedValue == null || cbMoiQuanHe.SelectedValue.ToString() == "0")
                {
                    MessageBox.Show("Bạn chưa chọn mối quan hệ");
                    return;
                }
                if (cbNguoiPhuTrach.SelectedValue == null || cbNguoiPhuTrach.SelectedValue.ToString() == "0")
                {
                    MessageBox.Show("Bạn chưa chọn người phụ trách");
                    return;
                }
            }

            Customer_Dto MyCustomer = new Customer_Dto();
            MyCustomer.Code = txtCode.Text.Trim();
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }

            MyCustomer.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            if (txtTenKh.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên khách hàng");
                txtTenKh.BackColor = Color.Yellow;
                txtTenKh.Focus();
                return;
            }
            txtTenKh.BackColor = Color.White;
            MyCustomer.Customer_Name = Common.ChuanHoaTen(txtTenKh.Text.Trim());
            if (Common.CheckErrordate(dtNgayTao.Value) == false)
            {
                MessageBox.Show("Ngày lập phiếu không hợp lệ");
                dtNgayTao.Focus();
                return;
            }
            MyCustomer.CreateDate = dtNgayTao.Value;
            txtDiaChi.BackColor = Color.White;
            MyCustomer.Address = txtDiaChi.Text.Trim();
            MyCustomer.NumberPhone = txtDienThoai.Text.Trim();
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
                    MyCustomer.Email = txtEmail.Text.Trim();
                }
            }
            txtEmail.BackColor = Color.White;
            MyCustomer.TaxCode = txtMaSoThue.Text.Trim();
            MyCustomer.NguonKhachHangID = (int)cbNguonKhachHang.SelectedValue;
            MyCustomer.Group_Customer = int.Parse(cboNhomKh.SelectedValue.ToString());
            MyCustomer.MoiQuanHeID = (int)cbMoiQuanHe.SelectedValue;
            MyCustomer.NguoiPhuTrach = cbNguoiPhuTrach.SelectedValue.ToString();
            MyCustomer.Area_ID = int.Parse(cboKhuVuc.SelectedValue.ToString());
            MyCustomer.Notes = txtGhiChu.Text.Trim();
            // kiem tra xem khach hang nay da ton tai chua
            if (Config.ChoPhepKhachHangTrungSoDienThoai == false)
            {
                double sodienthoai = 0;
                MyCustomer.NumberPhone = MyCustomer.NumberPhone.Replace(" ", "").Replace(".", "").Replace("+", "").Replace("-", "");
                double.TryParse(MyCustomer.NumberPhone, out sodienthoai);
                if ( sodienthoai < 1)
                {
                    MessageBox.Show("Số điện thoại không hợp lệ!");
                    return;
                }
                DataTable mytb = new Customer_Dao().Customer_GetByNumberPhone(MyCustomer.NumberPhone, (int)cbChiNhanh.SelectedValue);
                if (mytb != null && mytb.Rows.Count > 0)
                {
                    MessageBox.Show("Số điện thoại này đã tồn tại vui lòng sử dụng số điện thoại khác!");
                    return;
                }

            }
            if (_Status == 1)
            {
                MyCustomer.Code = new Customer_Dao().AutoNumber().ToString();
                if (new Customer_Dao().Customer_Insert(MyCustomer) != 0)
                {
                    try
                    {
                        Sender_Customer(MyCustomer.Area_ID);
                    }
                    catch (Exception ex) { }
                    MessageBox.Show("Lưu thành công");
                    Clear();
                }
            }
            if (_Status == 2)
            {
                MyCustomer.Customer_ID = _Customer;
                if (new Customer_Dao().Customer_Update(MyCustomer) != 0)
                {
                    Sender_Customer(MyCustomer.Area_ID);
                    MessageBox.Show("Lưu thành công");
                }
            }

        }

        private void frKhachHang_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
            if (_Status == 2)
            {
                Customer_Dto MyCustomer = new Customer_Dao().Customer_GetByID(_Customer);
                if (MyCustomer != null)
                {
                    cbChiNhanh.SelectedValue = MyCustomer.ChiNhanhID;
                    cbNguonKhachHang.SelectedValue = MyCustomer.NguonKhachHangID;
                    txtTenKh.Text = MyCustomer.Customer_Name;
                    txtDiaChi.Text = MyCustomer.Address;
                    txtDienThoai.Text = MyCustomer.NumberPhone;
                    txtEmail.Text = MyCustomer.Email;
                    txtMaSoThue.Text = MyCustomer.TaxCode;
                    txtGhiChu.Text = MyCustomer.Notes;
                    dtNgayTao.Value = MyCustomer.CreateDate;
                    cboKhuVuc.SelectedValue = MyCustomer.Area_ID;
                    cboNhomKh.SelectedValue = MyCustomer.Group_Customer;
                    cbMoiQuanHe.SelectedValue = MyCustomer.MoiQuanHeID;
                    cbNguoiPhuTrach.SelectedValue = MyCustomer.NguoiPhuTrach;
                    txtCode.Text = MyCustomer.Code;
                }
            }
            else
            {
                txtCode.Text = new Customer_Dao().AutoNumber().ToString();
            }

        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_DanhMuc()
        {
            dtNgayTao.Value = Config.DateNow;
            LoadChiNhanh();
            Load_NhomKhachHang();
            Load_KhuVuc();
            LoadNguonKhachHang();
            Load_NguoiPhuTrach();
            Load_MoiQuanHe();
            _IsYeuCauNhapDayDuThongTin = new List_Dao().List_GetByName("Yêu cầu nhập đầy đủ thông tin khách hàng");
            if (_IsYeuCauNhapDayDuThongTin.Status == false)
            {
                lblDiaChi.Visible = false;
                lblDienThoai.Visible = false;
                lblKhuVuc.Visible = false;
                lblMoiQuanHe.Visible = false;
                lblNguoiPhuTrach.Visible = false;
                lblNguonKhachHang.Visible = false;
                lblNhomKhachHang.Visible = false;

            }
        }
        private void Load_MoiQuanHe()
        {
            DataTable tbMoiQuanHe = new List_Dao().GetMoiQuanHe();
            DataRow row = tbMoiQuanHe.NewRow();
            row["text"] = "Chọn mối quan hệ";
            row["id"] = 0;
            tbMoiQuanHe.Rows.InsertAt(row, 0);
            cbMoiQuanHe.DisplayMember = "text";
            cbMoiQuanHe.ValueMember = "id";
            cbMoiQuanHe.DataSource = tbMoiQuanHe;
        }
        private void Load_NguoiPhuTrach()
        {
            DataTable tbNguoiPhuTrach = new List_Dao().GetNguoiPhuTrach();
            DataRow row = tbNguoiPhuTrach.NewRow();
            row["DisplayName"] = "Chọn khu vực";
            row["Code"] = 0;
            tbNguoiPhuTrach.Rows.InsertAt(row, 0);
            cbNguoiPhuTrach.DisplayMember = "DisplayName";
            cbNguoiPhuTrach.ValueMember = "Code";
            cbNguoiPhuTrach.DataSource = tbNguoiPhuTrach;
        }
        private void Load_KhuVuc()
        {
            if (Config.IsDanhMucCRM == true)
            {
                DataTable tbKhuVuc = new List_Dao().GetTinh();
                DataRow row = tbKhuVuc.NewRow();
                row["text"] = "Chọn khu vực";
                row["id"] = 0;
                tbKhuVuc.Rows.InsertAt(row, 0);
                cboKhuVuc.DisplayMember = "text";
                cboKhuVuc.ValueMember = "id";
                cboKhuVuc.DataSource = tbKhuVuc;
            }
            else
            {
                List<List_Dto> lst = new List_Dao().List_GetByTypeList_ID(100, true);
                List_Dto obj = new List_Dto();
                obj.ListName = "Chọn nhóm khác hàng";
                obj.ID = 0;
                lst.Insert(0, obj);
                cboKhuVuc.DisplayMember = "ListName";
                cboKhuVuc.ValueMember = "ID";
                cboKhuVuc.DataSource = lst;
            }

        }
        private void Load_NhomKhachHang()
        {
            List<List_Dto> lst = new List_Dao().List_GetByTypeList_ID(101, true);
            List_Dto obj = new List_Dto();
            obj.ListName = "Chọn nhóm khác hàng";
            obj.ID = 0;
            lst.Insert(0, obj);
            cboNhomKh.DisplayMember = "ListName";
            cboNhomKh.ValueMember = "ID";
            cboNhomKh.DataSource = lst;
        }
        private void LoadNguonKhachHang()
        {
            DataTable tbNguonKhachHang = new List_Dao().GetNguonKhachHang();
            DataRow row = tbNguonKhachHang.NewRow();
            row["text"] = "Chọn nguồn khách hàng";
            row["id"] = 0;
            cbNguonKhachHang.DisplayMember = "text";
            cbNguonKhachHang.ValueMember = "id";
            cbNguonKhachHang.DataSource = tbNguonKhachHang;
        }
      
        private void txtDienThoai_KeyDown(object sender, KeyEventArgs e)
        {
            //e.SuppressKeyPress = !((e.KeyValue >= 48 && e.KeyValue <= 57) || (e.KeyValue >= 96 && e.KeyValue <= 105) || e.KeyValue == 8 || e.KeyValue==46);
        }

    }
}
