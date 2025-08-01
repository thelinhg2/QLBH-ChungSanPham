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
    public partial class frDanhSachNhaCungCap :DevComponents.DotNetBar.Office2007Form 
    {
        public frDanhSachNhaCungCap()
        {
            InitializeComponent();
        }

        private void frDanhSachMatHang_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
        }
        private void Load_DanhMuc()
        {
       
            Load_KhuVuc();
            if (trvKhuVuc.Nodes.Count > 0)
            {
                trvKhuVuc.SelectedNode = trvKhuVuc.Nodes[0];
            }
 
        }
        private void Load_KhuVuc()
        {
          List<List_Dto> MyListItem = new List_Dao().List_GetByTypeList_ID(100, true);
          if (MyListItem.Count > 0)
          {
              TreeNode Parent = new TreeNode();
              Parent.Name = "0";
              Parent.Text = "Danh sách khu vực";
              Parent.ImageIndex = 2;
              Parent.SelectedImageIndex = 0;

              for (int i = 0; i < MyListItem.Count; i++)
              {
                  TreeNode  Node= new TreeNode();
                  Node.Text = MyListItem[i].ListName;
                  Node.Name = MyListItem[i].ID.ToString();
                  Node.ImageIndex = 1;
                  Node.SelectedImageIndex = 0;
                  Parent.Nodes.Add(Node);
              }
              trvKhuVuc.Nodes.Add(Parent);
              trvKhuVuc.ImageList = imageList1;
              trvKhuVuc.ExpandAll();
              
          }
         
        }
        private void Load_NhaCungCap(int Area_ID)
        {

            DataTable MyTb = new Provider_Dao().Provider_GetByArea_ID(Area_ID,Config.ChiNhanhID);
            dgrDanhSachNhaCungCap.AutoGenerateColumns = false;
            dgrDanhSachNhaCungCap.DataSource = MyTb;

        }
        private void trvNhomHang_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (trvKhuVuc.Nodes.Count > 0)
            {
                int Area_ID = 0;
                int.TryParse(trvKhuVuc.SelectedNode.Name.ToString(), out Area_ID);
                Load_NhaCungCap(Area_ID);
            }
          
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachNhaCungCap.Rows.Count > 0)
            {
                DialogResult Dialog;
                Dialog = MessageBox.Show("Bạn có chắc muốn xóa khách hàng này không", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if(Dialog==DialogResult.No)
                    return;
                int Row = dgrDanhSachNhaCungCap.CurrentRow.Index;
                int Provider_ID = (int)dgrDanhSachNhaCungCap.Rows[Row].Cells["colProvider_ID"].Value;
                if (new Provider_Dao().Provider_Delete(Provider_ID) != -1)
                {
                    dgrDanhSachNhaCungCap.Rows.RemoveAt(Row);
                }
                else
                {
                    MessageBox.Show("Thông tin nhà cung cấp đang được sử dụng bạn không thể xóa");
                }
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            frNhaCungCap fr = new frNhaCungCap(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Sender_Provider = Load_NhaCungCap;
            fr.ShowDialog();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachNhaCungCap.Rows.Count > 0)
            {
                int Row = dgrDanhSachNhaCungCap.CurrentRow.Index;
                int Provider_ID = int.Parse(dgrDanhSachNhaCungCap.Rows[Row].Cells["colProvider_ID"].Value.ToString());
                frNhaCungCap fr = new frNhaCungCap(Provider_ID, 2);
                fr.Sender_Provider = Load_NhaCungCap;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }
        }
       
    }
}
