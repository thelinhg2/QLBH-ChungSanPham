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
    public partial class frDanhMuc : DevComponents.DotNetBar.Office2007Form
    {
        int Status = 0;//{0=xem,1=them,2=Sua}
        int ListID = 0;
        List_Dto lstItem = new List_Dto();
        public delegate void Mydelegate();
        public Mydelegate Mysender;     
        public frDanhMuc()
        {
            InitializeComponent();

        }
        // Goi Dialog Form để thêm
        public frDanhMuc(int _ListID)
        {
            InitializeComponent();
            ListID = _ListID;
            //cboKieudanhmuc.Enabled = false;
        }
        // Goi Dialog Form để sửa thông tin
        public frDanhMuc(int _List_ID, int _Status)
        {
            InitializeComponent();
            ListID = _List_ID;
            Status = _Status;
        }
        public frDanhMuc(int _List_ID, int _Status, bool AllowSelectList)
        {
            InitializeComponent();
            ListID = _List_ID;
            Status = _Status;
            cboKieudanhmuc.Enabled = AllowSelectList;
        }
        // Gọi Dialog Để bổ sung thông tin 
        public frDanhMuc(int _List_ID, int _Status, List_Dto _ListItem)
        {
            InitializeComponent();
            ListID = _List_ID;
            Status = _Status;
            lstItem = _ListItem;
        }
        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public int SaveListItem()
        {
            int re = 0;
            List_Dao Mylist = new List_Dao();
            List_Dto MyItem = new List_Dto();
            MyItem.ListName = txtTendanhmuc.Text.Trim();
            MyItem.Type_ID = (int)cboKieudanhmuc.SelectedValue;
            MyItem.Status = chktrangthai.Checked;
            if (Status == 1 && txtTendanhmuc.Text != "")
            {
                Mylist.List_Insert(MyItem);
                try
                {
                    Mysender();
                }
                catch (Exception ex)
                { }
                txtTendanhmuc.Clear();
                txtTendanhmuc.Focus();
            }
            if (Status == 2)
            {
                MyItem.ID = lstItem.ID;
                Mylist.List_Update(MyItem);
                try
                {
                    Mysender();
                }
                catch (Exception ex)
                { }
            }
            return re;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            //Kiểm tra các thông tin
            if (txtTendanhmuc.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên danh mục");
                txtTendanhmuc.BackColor = Color.Yellow;
                txtTendanhmuc.Focus(); return;
            }
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedValue.ToString() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }
            List_Dao Mylist = new List_Dao();
            List_Dto MyItem = new List_Dto();
            MyItem.ListName = txtTendanhmuc.Text.Trim();
            MyItem.Type_ID = (int)cboKieudanhmuc.SelectedValue;
            MyItem.Status = chktrangthai.Checked;
            MyItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            MyItem.Notes = txtGhiChu.Text.Trim();
            if (txtTyLeQuyDoi.Text == "")
            {
                txtTyLeQuyDoi.Text = "1";
            }
            if (txtThuTu.Text.Trim() != "")
            {
                MyItem.Sort = int.Parse(txtThuTu.Text);
            }

            MyItem.UnitExChange = float.Parse(txtTyLeQuyDoi.Text);

            if (Status == 1)
            {
                if (Mylist.List_Insert(MyItem) == 0)
                {
                    MessageBox.Show("Danh mục này đã tồn tại");
                    txtTendanhmuc.BackColor = Color.Yellow;
                    txtTendanhmuc.Focus();
                    return;
                }
                try
                {
                    Mysender();
                }
                catch (Exception ex)
                { }
                txtTendanhmuc.Clear();
                txtTendanhmuc.Focus();
                //MessageBox.Show("Lưu Thành Công");
            }
            if (Status == 2)
            {
                MyItem.ID = lstItem.ID;
                Mylist.List_Update(MyItem);
                try
                {
                    Mysender();
                }
                catch (Exception ex)
                { }
                // MessageBox.Show("Lưu Thành Công");
            }
            txtTendanhmuc.BackColor = Color.White;
        }

        private void Load_TypeList()
        {
            cboKieudanhmuc.DisplayMember = "Type";
            cboKieudanhmuc.ValueMember = "Type_ID";
            cboKieudanhmuc.DataSource = new TypeList_Dao().TypeList_GetAll();
            cboKieudanhmuc.SelectedValue = ListID;
        }
        private void frDanhMuc_Load(object sender, EventArgs e)
        {
            chktrangthai.Checked = true;
            LoadChiNhanh();
            Load_TypeList();
            if (Status == 2)
            {
                List_Dto obj = new List_Dao().List_GetByID(lstItem.ID);
                cbChiNhanh.SelectedValue = obj.ChiNhanhID;
                txtTendanhmuc.Text = obj.ListName;
                chktrangthai.Checked = obj.Status;
                txtTyLeQuyDoi.Text = obj.UnitExChange.ToString();
                txtThuTu.Text = obj.Sort.ToString();
                txtGhiChu.Text = obj.Notes;
            }

        }
        private void LoadChiNhanh()
        {
            if (ListID == 93 || ListID==114 || ListID==115 || ListID==117 || ListID==118)
            {
                DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());            
                cbChiNhanh.DisplayMember = "ListName";
                cbChiNhanh.ValueMember = "ID";
                cbChiNhanh.DataSource = lstChiNhanh;
            }
            else
            {
                List_Dto obj = new List_Dto();
                obj.ID = 0;
                obj.ListName = "Tất cả chi nhánh";
                List<List_Dto> lst = new List<List_Dto>();
                lst.Add(obj);
                cbChiNhanh.DisplayMember = "ListName";
                cbChiNhanh.ValueMember = "ID";
                cbChiNhanh.DataSource = lst;
                cbChiNhanh.Enabled = false;
            }
        }
        private void txtTyLeQuyDoi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
                e.Handled = true;
        }

        private void cboKieudanhmuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKieudanhmuc.SelectedValue != null && cboKieudanhmuc.SelectedValue.ToString().Trim() == "105")
            {
                txtTyLeQuyDoi.Visible = true;
                lblTyLeQuyDoi.Visible = true;

            }
            else
            {
                txtTyLeQuyDoi.Visible = false;
                lblTyLeQuyDoi.Visible = false;
            }
        }


    }
}
