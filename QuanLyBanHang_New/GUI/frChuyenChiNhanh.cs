using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DataAcess;
using Business;

namespace QuanLyBanHang_New
{
    public partial class frChuyenChiNhanh : Form
    {
        public frChuyenChiNhanh()
        {
            InitializeComponent();
        }

        private void frChuyenChiNhanh_Load(object sender, EventArgs e)
        {
            LoadChiNhanh();
        }
        public void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config._UserInfo.ChiNhanhID);
            for (int i = 0; i < lstChiNhanh.Rows.Count; i++)
            {
                ListViewItem MyItem = new ListViewItem();
                MyItem.Text = lstChiNhanh.Rows[i]["ListName"]+"";
                MyItem.Name = lstChiNhanh.Rows[i]["ID"] + "";
                MyItem.ImageIndex = 0;
                listView1.Items.Add(MyItem);   
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                DialogResult dialog = MessageBox.Show("Bạn có chắc chắn chọn chi nhánh "+ listView1.SelectedItems[0].Text, "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (dialog == DialogResult.No)
                    return;
                Config.ChiNhanhID = int.Parse(listView1.SelectedItems[0].Name);
                this.Close();
                       
            }
           
        }

    }
}
