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
    public partial class mnNhomHang : DevComponents.DotNetBar.Office2007RibbonForm
    {
        public mnNhomHang()
        {
            InitializeComponent();
        }

        private void frDanhSachMatHang_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
            if (Config._UserInfo.IsAdmin != true)
            {
                mnNhomSanPham.Visible = false;
            }
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            //Load_DanhSachMatHang();
            if (trvNhomHang.Nodes.Count > 0)
            {
                trvNhomHang.SelectedNode = trvNhomHang.Nodes[0];
            }
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_DanhSachMatHang()
        {
            trvNhomHang.Nodes.Clear();
            List<List_Dto> MyListItem = new List_Dao().List_GetByTypeList_ID(93, true,"",(int)cbChiNhanh.SelectedValue);
            if (MyListItem.Count > 0)
            {
                TreeNode Parent = new TreeNode();
                Parent.Name = "0";
                Parent.Text = "Danh sách mặt hàng";
                Parent.ImageIndex = 2;
                Parent.SelectedImageIndex = 0;

                for (int i = 0; i < MyListItem.Count; i++)
                {
                    TreeNode Node = new TreeNode();
                    Node.Text = MyListItem[i].ListName;
                    Node.Name = MyListItem[i].ID.ToString();
                    Node.ImageIndex = 1;
                    Node.SelectedImageIndex = 0;
                    Parent.Nodes.Add(Node);

                }
                trvNhomHang.Nodes.Add(Parent);
                trvNhomHang.ImageList = imageList1;
                trvNhomHang.ExpandAll();
            }
            else
            {
               // dgrDanhSachMatHang.DataSource = null;
            }

        }
        private void Load_NhomHang(int Group_ID)
        {
            DataTable MyTb = new Product_Dao().Product_GetByGroupID(Group_ID, 0, 0, (int)cbChiNhanh.SelectedValue);
            dgrDanhSachMatHang.AutoGenerateColumns = false;
            dgrDanhSachMatHang.DataSource = MyTb;

        }
        private void trvNhomHang_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (trvNhomHang.Nodes.Count > 0)
            {
                int GroupID = 0;
                int.TryParse(trvNhomHang.SelectedNode.Name.ToString(), out GroupID);
                Load_NhomHang(GroupID);
            }
           
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            if (dgrDanhSachMatHang.Rows.Count > 0)
            {
                DialogResult Dialog;
                Dialog = MessageBox.Show("Bạn có chắc muốn xóa mặt hàng này không", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (Dialog == DialogResult.No)
                    return;
                int Row = dgrDanhSachMatHang.CurrentRow.Index;
                int Product_ID = (int)dgrDanhSachMatHang.Rows[Row].Cells["colProduct_ID"].Value;
                if (new Product_Dao().Product_Delete(Product_ID) > 0)
                {
                    dgrDanhSachMatHang.Rows.RemoveAt(Row);
                }
                else
                {
                    MessageBox.Show("Mặt hàng này đang được sử dụng bạn không thể xóa");
                }
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            frMatHang fr = new frMatHang(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Sender_MatHang = Load_NhomHang;
            fr.ShowDialog();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachMatHang.Rows.Count > 0)
            {
                int Row = dgrDanhSachMatHang.CurrentRow.Index;
                int Product_ID = int.Parse(dgrDanhSachMatHang.Rows[Row].Cells["colProduct_ID"].Value.ToString());
                frMatHang fr = new frMatHang(Product_ID, 2);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Sender_MatHang = Load_NhomHang;
                fr.ShowDialog();
            }
        }

        private void mnThem_Click(object sender, EventArgs e)
        {
            frMatHang fr = new frMatHang(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Sender_MatHang = Load_NhomHang;
            fr.ShowDialog();
        }

        private void mnSua_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachMatHang.Rows.Count > 0)
            {
                int Row = dgrDanhSachMatHang.CurrentRow.Index;
                int Product_ID = int.Parse(dgrDanhSachMatHang.Rows[Row].Cells["colProduct_ID"].Value.ToString());
                frMatHang fr = new frMatHang(Product_ID, 2);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Sender_MatHang = Load_NhomHang;
                fr.ShowDialog();
            }
        }

        private void mnXoa_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachMatHang.Rows.Count > 0)
            {
                DialogResult Dialog;
                Dialog = MessageBox.Show("Bạn có chắc muốn xóa mặt hàng này không", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (Dialog == DialogResult.No)
                    return;
                int Row = dgrDanhSachMatHang.CurrentRow.Index;
                int Product_ID = (int)dgrDanhSachMatHang.Rows[Row].Cells["colProduct_ID"].Value;
                if (new Product_Dao().Product_Delete(Product_ID) != 0)
                {
                    dgrDanhSachMatHang.Rows.RemoveAt(Row);
                }
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DataTable MyTb = new Product_Dao().Product_GetByOptions(txtTimKiem.Text.Trim(), (int)cbChiNhanh.SelectedValue);
            dgrDanhSachMatHang.AutoGenerateColumns = false;
            dgrDanhSachMatHang.DataSource = MyTb;
        }

        private void dgrDanhSachMatHang_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                Load_DanhSachMatHang();
                //Load_NhomHang(0);
            }
        }

        private void dgrDanhSachMatHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgrDanhSachMatHang.Columns["colIsDelete"].Index && e.RowIndex > -1)
            {               
                int Product_ID = (int)dgrDanhSachMatHang.Rows[e.RowIndex].Cells["colProduct_ID"].Value;
                Product_Dto objProduct = new Product_Dao().Product_GetByID(Product_ID);
                objProduct.IsDelete = !objProduct.IsDelete;
                new Product_Dao().Product_Update(objProduct);
                dgrDanhSachMatHang.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.YellowGreen;
            }
            if (e.ColumnIndex == dgrDanhSachMatHang.Columns["colIsServices"].Index && e.RowIndex > -1)
            {               
                int Product_ID = (int)dgrDanhSachMatHang.Rows[e.RowIndex].Cells["colProduct_ID"].Value;
                Product_Dto objProduct = new Product_Dao().Product_GetByID(Product_ID);
                objProduct.IsServices = !objProduct.IsServices;
                new Product_Dao().Product_Update(objProduct);
                dgrDanhSachMatHang.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.YellowGreen;
            }
        }  
        private void mnCopy_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachMatHang.Rows.Count > 0)
            {
                int Row = dgrDanhSachMatHang.CurrentRow.Index;
                int Product_ID = int.Parse(dgrDanhSachMatHang.Rows[Row].Cells["colProduct_ID"].Value.ToString());
                frMatHang fr = new frMatHang(Product_ID, 2);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Sender_MatHang = Load_NhomHang;
                fr.ShowDialog();
            }
        }      

        private void mnCopy_Click_2(object sender, EventArgs e)
        {
            try
            {
                string id = trvNhomHang.SelectedNode.Name;
                frChiNhanh frChiNhanh = new frChiNhanh();
                frChiNhanh.ShowDialog();
                if (Config.Temp == 0)
                {                   
                    return;
                }
                List<Product_Dto> lstProduct = new Product_Dao().Product_GetByGroupID(int.Parse(id),0,Config.ChiNhanhID);               
                if (lstProduct.Count > 0)
                {
                    List_Dto group = new List_Dao().List_GetByID(int.Parse(id));
                    group.ChiNhanhID = Config.Temp;
                    int groupNewID =new List_Dao().List_Insert(group);
                    foreach (Product_Dto obj in lstProduct)
                    {
                        obj.ChiNhanhID = Config.Temp;
                        obj.Group_ID = groupNewID;
                        obj.Notes = Config._UserInfo.UserName;
                        new Product_Dao().Product_Insert(obj);
                    }
                    MessageBox.Show("Đã sao chép thành công " + lstProduct.Count + " mặt hàng");
                    Config.Temp = 0;
                }
              

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

    }
}
