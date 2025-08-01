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
    public partial class frUser : DevComponents.DotNetBar.Office2007Form
    {
        int _Status = 0;// 1 them 2 sua
        int _UserNameID = 0;
        User_Dto UserItem = new User_Dto();
        public delegate void Mydelegare();
        public Mydelegare User_Sender;
        public frUser()
        {
            InitializeComponent();
        }
        public frUser(int Status)
        {
            InitializeComponent();
            _Status = Status;
        }
        public frUser(int Status, int Warehouse_ID)
        {
            InitializeComponent();
            _Status = Status;
            _UserNameID = Warehouse_ID;
        }

        private void Kho_Load(object sender, EventArgs e)
        {
            LoadChiNhanh();
            Load_Kho();
            LoadPhongBan();
            if (_Status == 2)
            {
                UserItem = new User_Dao().User_GetByID(_UserNameID);
                if (UserItem != null)
                {
                    txtUserName.Text = UserItem.UserName;
                    //txtPassword.Text = UserItem.Password;
                    txtPassword.Enabled = false;
                    txtConfirmPassowrd.Enabled = false;
                    txtEmail.Text = UserItem.Email;
                    txtGhiChu.Text = UserItem.Description;
                    txtDisplayName.Text = UserItem.DisplayName;
                    txtPhoneNumber.Text = UserItem.PhoneNumber;
                    cbPhongBan.SelectedValue = UserItem.DepartmentID;
                    if (UserItem.WarehouseID == null) return;
                    string[] str = UserItem.WarehouseID.Trim().Split(' ');
                    string[] arrChiNhanh = UserItem.ChiNhanhID.Trim().Split(' ');
                    for (int i = 0; i < str.Count(); i++)
                    {
                        for (int j = 0; j < lstKhoHang.Items.Count; j++)
                        {
                            DataRowView XDRV = (DataRowView)lstKhoHang.Items[j];
                            DataRow XDR = XDRV.Row;
                            //String XDisplayMember = XDR[lstKhoHang.DisplayMember].ToString();
                            String XValueMember = XDR[lstKhoHang.ValueMember].ToString();
                            if (XValueMember.Trim() == str[i])
                            {
                                lstKhoHang.SetItemChecked(j, true);
                            }
                        }
                    }
                    for (int i = 0; i < arrChiNhanh.Count(); i++)
                    {
                        for (int j = 0; j < lstChiNhanh.Items.Count; j++)
                        {
                            DataRowView XDRV = (DataRowView)lstChiNhanh.Items[j];
                            DataRow XDR = XDRV.Row;
                            //String XDisplayMember = XDR[lstKhoHang.DisplayMember].ToString();
                            String XValueMember = XDR[lstChiNhanh.ValueMember].ToString();
                            if (XValueMember.Trim() == arrChiNhanh[i])
                            {
                                lstChiNhanh.SetItemChecked(j, true);
                            }
                        }
                    }

                    string[] strPermiss = UserItem.Permission.Split('|');
                    for (int i = 0; i < strPermiss.Count() - 1; i++)
                    {
                        for (int j = 0; j < lstPermission.Items.Count; j++)
                        {
                            string test = lstPermission.Items[j].ToString();

                            if (lstPermission.Items[j].ToString() == strPermiss[i])
                            {
                                lstPermission.SetItemChecked(j, true);
                            }
                        }
                        //lstPermission.Items.che
                    }
                }
            }
        }

        public void LoadPhongBan()
        {
            DataTable tbPhongBan = new List_Dao().GetPhongBan();
            cbPhongBan.DataSource = tbPhongBan;
            cbPhongBan.ValueMember = "id";
            cbPhongBan.DisplayMember = "text";
        }
        private void Load_Kho()
        {
            DataTable MyTb = new Warehouse_Dao().Warehouse_GetAll(0);
            ((ListBox)lstKhoHang).DataSource = MyTb;
            ((ListBox)lstKhoHang).DisplayMember = "Warehouse_Name";
            ((ListBox)lstKhoHang).ValueMember = "Warehouse_ID";
        }
        private void LoadChiNhanh()
        {
            DataTable chiNhanh = new List_Dao().List_GetByTypeName("Chi nhánh");
            ((ListBox)lstChiNhanh).DataSource = chiNhanh;
            ((ListBox)lstChiNhanh).DisplayMember = "ListName";
            ((ListBox)lstChiNhanh).ValueMember = "ID";
        }
        private void Clear()
        {
            txtPassword.Clear();
            txtEmail.Clear();
            txtGhiChu.Clear();
            txtUserName.Clear();
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string str = "";
            for (int i = 0; i < lstKhoHang.CheckedItems.Count; i++)
            {
                DataRowView XDRV = (DataRowView)lstKhoHang.CheckedItems[i];
                DataRow XDR = XDRV.Row;
                //String XDisplayMember = XDR[lstKhoHang.DisplayMember].ToString();
                String XValueMember = XDR[lstKhoHang.ValueMember].ToString();
                str += XValueMember + " ";
                //MessageBox.Show("DisplayMember : " + XDisplayMember + "   - ValueMember : " + XValueMember);
            }

            string chiNhanhs = "";
            for (int i = 0; i < lstChiNhanh.CheckedItems.Count; i++)
            {
                DataRowView XDRV = (DataRowView)lstChiNhanh.CheckedItems[i];
                DataRow XDR = XDRV.Row;
                //String XDisplayMember = XDR[lstKhoHang.DisplayMember].ToString();
                String XValueMember = XDR[lstChiNhanh.ValueMember].ToString();
                chiNhanhs += XValueMember + " ";
                //MessageBox.Show("DisplayMember : " + XDisplayMember + "   - ValueMember : " + XValueMember);
            }
            if (cbPhongBan.SelectedValue == null || cbPhongBan.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn phòng ban");
                return;
            }
            UserItem.DepartmentID = (int)cbPhongBan.SelectedValue;
            if (chiNhanhs == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }
            UserItem.ChiNhanhID = chiNhanhs;
            string strPermiss = "";
            for (int i = 0; i < lstPermission.Items.Count; i++)
            {
                if (lstPermission.GetItemChecked(i) == true)
                {
                    strPermiss += lstPermission.Items[i] + "|";
                }
            }
            if (txtUserName.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập UserName");
                txtUserName.BackColor = Color.Yellow;
                txtUserName.Focus();
                return;
            }
            UserItem.Permission = strPermiss;
            txtUserName.BackColor = Color.White;
            UserItem.UserName = txtUserName.Text.Trim();
            if (_Status == 1)
            {
                if (txtPassword.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa nhập Password");
                    txtPassword.BackColor = Color.Yellow;
                    txtPassword.Focus();
                    return;
                }
                txtPassword.BackColor = Color.White;
                UserItem.Password = Business.Common.MD5(txtPassword.Text.Trim());
                if (txtConfirmPassowrd.Text.Trim() != txtPassword.Text.Trim())
                {
                    MessageBox.Show("Mật khẩu bạn nhập không khớp nhau");
                    return;
                }
            }

            UserItem.DisplayName = txtDisplayName.Text.Trim();
            UserItem.PhoneNumber = txtPhoneNumber.Text.Trim();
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
                    UserItem.Email = txtEmail.Text.Trim();
                }
            }
            txtEmail.BackColor = Color.White;
            UserItem.Description = txtGhiChu.Text.Trim();
            UserItem.WarehouseID = str;
            if (_Status == 1)
            {
                new User_Dao().User_Insert(UserItem);
                User_Sender();
            }
            if (_Status == 2)
            {
                UserItem.UserNameID = _UserNameID;
                int index = new User_Dao().User_Update(UserItem);
                if (index != 0)
                {
                    User_Sender();
                }
                else
                {
                    MessageBox.Show("Đã có lỗi xẩy ra trong quá trình cập nhật");
                }
            }
            MessageBox.Show("Cập nhật thành công");
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
