using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Dto;
using DataAcess;
using Business;
namespace QuanLyBanHang_New
{
    public partial class frDanhSachDanhMuc : DevComponents.DotNetBar.Office2007RibbonForm
    {
        public frDanhSachDanhMuc()
        {

            InitializeComponent();
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            frDanhMuc fr = new frDanhMuc((int)lstDanhMuc.SelectedValue, 1);
            fr.Mysender = LoadDanhMuc;
            fr.ShowDialog();
        }

        private void Load_TypeList()
        {
            lstDanhMuc.DisplayMember = "Type";
            lstDanhMuc.ValueMember = "Type_ID";
            lstDanhMuc.DataSource = new TypeList_Dao().TypeList_GetAll();
        }
        private void Load_ListByType_ID(int Type_ID, int chiNhanhID = 0)
        {
            dgrdDanhmuc.DataSource = new List_Dao().List_GetByTypeList_ID(Type_ID, true, "", chiNhanhID);
        }
        private void frDanhSachDanhMuc_Load(object sender, EventArgs e)
        {
            dgrdDanhmuc.AutoGenerateColumns = false;
            LoadChiNhanh();
            cbChiNhanh.SelectedValue = Config.ChiNhanhID;
            Load_TypeList();

        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            //DataRow row = lstChiNhanh.NewRow();
            //row["ListName"] = "Tất cả chi nhanh";
            //row["ID"] = "0";
            //lstChiNhanh.Rows.InsertAt(row, 0);
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void lst_DanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDanhMuc.SelectedValue != null && lstDanhMuc.SelectedIndex > -1)
            {
                LoadDanhMuc();
            }
        }
        public void LoadDanhMuc()
        {
            int chiNhanhID = 0;
            if (lstDanhMuc.SelectedValue != null && (int)lstDanhMuc.SelectedValue == 105)
            {
                dgrdDanhmuc.Columns["colUnitExChange"].Visible = true;
            }
            else
            {
                dgrdDanhmuc.Columns["colUnitExChange"].Visible = false;
            }
            if (lstDanhMuc.SelectedValue != null && (int)lstDanhMuc.SelectedValue == 106 && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Bạn không phải admin bạn không có quyền vào mục này");
                return;
            }
            if (lstDanhMuc.SelectedValue != null && (int)lstDanhMuc.SelectedValue == 113 && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Bạn không phải admin bạn không có quyền vào mục này");
                return;
            }
            if ((int)lstDanhMuc.SelectedValue == 93 ||(int)lstDanhMuc.SelectedValue == 114 || (int)lstDanhMuc.SelectedValue == 115)
            {                
                chiNhanhID = (int)cbChiNhanh.SelectedValue;
                cbChiNhanh.Visible = true;
            }
            else
            {
                cbChiNhanh.Visible = false;
            }
            Load_ListByType_ID((int)lstDanhMuc.SelectedValue, chiNhanhID);
        }
        private void grdDanhMuc_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            dgrdDanhmuc.Rows[e.RowIndex].Selected = true;
        }

        private void tblxoa_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dialog = MessageBox.Show("Bạn có chắc muốn xóa không", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (dialog == DialogResult.No)
                    return;
                int row = dgrdDanhmuc.CurrentRow.Index;
                string ID = dgrdDanhmuc.Rows[row].Cells[0].Value.ToString();
                List_Dao mylist = new List_Dao();
                mylist.List_Delete(int.Parse(ID));
                LoadDanhMuc();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ban chưa chọn danh muc cần xóa");
            }

        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            try
            {
                int row = dgrdDanhmuc.CurrentRow.Index;
                List_Dto ListItem = new List_Dto();
                ListItem.ID = int.Parse(dgrdDanhmuc.Rows[row].Cells["colID"].Value.ToString());
                ListItem.Type_ID = int.Parse(dgrdDanhmuc.Rows[row].Cells["colType_ID"].Value.ToString());
                ListItem.ListName = dgrdDanhmuc.Rows[row].Cells["colListName"].Value.ToString();
                if (dgrdDanhmuc.Rows[row].Cells["colStatus"].Value.ToString() == "True")
                { ListItem.Status = true; }
                else
                { ListItem.Status = false; }
                frDanhMuc fr = new frDanhMuc((int)lstDanhMuc.SelectedValue, 2, ListItem);
                fr.Mysender = LoadDanhMuc;
                fr.ShowDialog();
            }
            catch (Exception ex)
            { MessageBox.Show("Ban chưa chọn danh mục cần sửa"); }

        }

        private void mnthem_Click(object sender, EventArgs e)
        {
            frLoaiDanhMuc fr = new frLoaiDanhMuc(1);
            fr.Mysender = Load_TypeList;
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();
        }

        private void mnxoa_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dialog = MessageBox.Show("Bạn có chắc muốn xóa không", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (dialog == DialogResult.No)
                    return;
                if (new TypeList_Dao().TypeList_Delete((int)lstDanhMuc.SelectedValue) == 0)
                {
                    MessageBox.Show("Bạn phải xóa hết các danh mục con thuộc danh mục: " + lstDanhMuc.Text);
                }
                else
                {
                    Load_TypeList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bạn chưa chọn loại danh mục cần xóa");
            }

        }

        private void mnsua_Click(object sender, EventArgs e)
        {
            frLoaiDanhMuc fr = new frLoaiDanhMuc(2, (int)lstDanhMuc.SelectedValue);
            fr.Mysender = Load_TypeList;
            fr.ShowDialog();

        }

        private void grdDanhMuc_DataSourceChanged(object sender, EventArgs e)
        {
            // MessageBox.Show("áđas");
            DataGridViewRow row = new DataGridViewRow();
            dgrdDanhmuc.Rows.Insert(0, row);
        }

        private void grdDanhmuc_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgrdDanhmuc.Rows[e.RowIndex].Cells["colID"].Value == null || dgrdDanhmuc.Rows[e.RowIndex].Cells["colID"].Value.ToString().Trim() == "")
            {
                //truong hop insert 
                if (dgrdDanhmuc.Rows[e.RowIndex].Cells["colListname"].Value != null && dgrdDanhmuc.Rows[e.RowIndex].Cells["colListName"].Value.ToString().Trim() != "")
                {
                    List_Dto MyListItem = new List_Dto();
                    if (lstDanhMuc.SelectedValue == null || lstDanhMuc.SelectedValue.ToString().Trim() == "")
                    {
                        MessageBox.Show("Bạn chưa chọn loại danh mục");
                        return;
                    }
                    MyListItem.Type_ID = int.Parse(lstDanhMuc.SelectedValue.ToString());
                    MyListItem.ListName = dgrdDanhmuc.Rows[e.RowIndex].Cells["colListName"].Value.ToString().Trim();
                    dgrdDanhmuc.Rows[e.RowIndex].Cells["colStatus"].Value = true;
                    MyListItem.Status = (bool)dgrdDanhmuc.Rows[e.RowIndex].Cells["colStatus"].Value;
                    MyListItem.ChiNhanhID = Config.ChiNhanhID;
                    int ID = new List_Dao().List_Insert(MyListItem);
                    if (ID == 0)
                    {
                        MessageBox.Show("Danh mục này đã tồn tại");
                        dgrdDanhmuc.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
                        return;
                    }
                    else
                    {
                        dgrdDanhmuc.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.YellowGreen;
                        dgrdDanhmuc.Rows[e.RowIndex].Cells["colID"].Value = ID.ToString();
                    }

                }

            }
            else
            {
                // Truowng hop update 

                List_Dto MyListItem = new List_Dto();
                if (lstDanhMuc.SelectedValue == null || lstDanhMuc.SelectedValue.ToString().Trim() == "")
                {
                    MessageBox.Show("Bạn chưa chọn loại danh mục");
                    return;
                }
                MyListItem.ID = int.Parse(dgrdDanhmuc.Rows[e.RowIndex].Cells["colID"].Value.ToString());
                MyListItem = new List_Dao().List_GetByID(MyListItem.ID);
                MyListItem.Type_ID = int.Parse(lstDanhMuc.SelectedValue.ToString());              
                MyListItem.ListName = dgrdDanhmuc.Rows[e.RowIndex].Cells["colListName"].Value.ToString().Trim();
                MyListItem.Status = (bool)dgrdDanhmuc.Rows[e.RowIndex].Cells["colStatus"].Value;

                if (new List_Dao().List_Update(MyListItem) == 0)
                {
                    MessageBox.Show("Danh mục này đã tồn tại");
                    dgrdDanhmuc.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
                    return;
                }
                else
                {
                    dgrdDanhmuc.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.YellowGreen;
                }

            }
        }

        private void mn_Xoadanhmuc_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Dialog = MessageBox.Show("Bạn có chắc muốn xóa danh mục nay không", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (Dialog == DialogResult.No)
                {
                    return;
                }
                if (dgrdDanhmuc.Rows[dgrdDanhmuc.CurrentRow.Index].Cells["colID"].Value == null || dgrdDanhmuc.Rows[dgrdDanhmuc.CurrentRow.Index].Cells["colID"].Value.ToString().Trim() == "")
                {
                    dgrdDanhmuc.Rows.RemoveAt(dgrdDanhmuc.CurrentRow.Index);
                }
                else
                {
                    new List_Dao().List_Delete(int.Parse(dgrdDanhmuc.Rows[dgrdDanhmuc.CurrentRow.Index].Cells["colID"].Value.ToString()));
                    dgrdDanhmuc.Rows.RemoveAt(dgrdDanhmuc.CurrentRow.Index);
                }

            }
            catch (Exception ex)
            {

            }
        }

        private void cbChiNhanh_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1 && lstDanhMuc.SelectedValue != null && lstDanhMuc.SelectedIndex > -1)
            {               
                LoadDanhMuc();
            }

        }



    }
}
