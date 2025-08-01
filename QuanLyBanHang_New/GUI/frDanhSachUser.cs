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

namespace QuanLyBanHang_New
{
    public partial class frDanhSachUser : DevComponents.DotNetBar.Office2007Form
    {
        public frDanhSachUser()
        {
            InitializeComponent();
        }
        private void Load_DanhMuc()
        {
            LoadPhongBan(); 
        }
        private void Load_DanhSachUser()
        {
            dgrDanhSanhUser.AutoGenerateColumns = false;
            string test = cbPhongBan.SelectedValue.ToString() + "";
            dgrDanhSanhUser.DataSource = new User_Dao().User_GetByDepartment((int)cbPhongBan.SelectedValue);
        }

        private void frDanhSachKho_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();

        }
        public void LoadPhongBan()
        {
            DataTable tbPhongBan = new List_Dao().GetPhongBan();
            DataRow row = tbPhongBan.NewRow();
            row["id"] = 0;
            row["text"] = "-----";
            tbPhongBan.Rows.InsertAt(row, 0);           
            cbPhongBan.ValueMember = "id";
            cbPhongBan.DisplayMember = "text";
            cbPhongBan.DataSource = tbPhongBan;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn có chắc chắn muốn xóa không", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrDanhSanhUser.Rows.Count > 0)
            {
                int Row = dgrDanhSanhUser.CurrentRow.Index;
                int UserID = (int)dgrDanhSanhUser.Rows[Row].Cells[0].Value;
                string UserName = dgrDanhSanhUser.Rows[Row].Cells[1].Value.ToString();
                if (UserName == "admin")
                {
                    MessageBox.Show("Bạn không thể xóa tài khoản quản trị");
                    return;
                }
                if (new User_Dao().User_Delete(UserID) > 0)
                {
                    dgrDanhSanhUser.Rows.RemoveAt(Row);
                }
                else
                {
                    MessageBox.Show("Thông tin về kho hàng này đang được sử dụng bạn không thể xóa");
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frUser fr = new frUser(1);
            fr.User_Sender = Load_DanhSachUser;
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrDanhSanhUser.Rows.Count > 0)
            {
                int Row = dgrDanhSanhUser.CurrentRow.Index;
                int UserID = (int)dgrDanhSanhUser.Rows[Row].Cells["colUserNameID"].Value;
                string UserName = dgrDanhSanhUser.Rows[Row].Cells[1].Value.ToString();
                frUser fr = new frUser(2, UserID);
                fr.User_Sender = Load_DanhSachUser;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Show();
            }
        }

        private void dgrDanhSanhUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgrDanhSanhUser.Columns["ResetPassword"].Index && e.RowIndex > -1)
            {
                int UserID = (int)dgrDanhSanhUser.Rows[e.RowIndex].Cells["colUserNameID"].Value;
                int PasswordNew = new List_Dao().List_GetByName("Mã PIN").Sort;
                User_Dto user = new User_Dao().User_GetByID(UserID);
                user.Password = Business.Common.MD5(PasswordNew.ToString());
                int status = new User_Dao().User_Update(user);
                if (status > 0)
                {
                    MessageBox.Show("Mật khẩu mới: " + PasswordNew);
                }


            }

        }

        private void cbPhongBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPhongBan.SelectedValue != null && cbPhongBan.SelectedIndex > -1)
            {
                Load_DanhSachUser();
            }
        }
    }
}
