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
    public partial class frDanhSachKho:DevComponents.DotNetBar.Office2007Form 
    {
        public frDanhSachKho()
        {
            InitializeComponent();
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_DanhSachKho();
 
        }
        private void Load_DanhSachKho()
        {
            dgrDanhSachKho.AutoGenerateColumns = false;
            dgrDanhSachKho.DataSource = new Warehouse_Dao().Warehouse_GetAll((int)cbChiNhanh.SelectedValue); 
        }

        private void frDanhSachKho_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
           
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn chắc muốn xóa kho này không", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrDanhSachKho.Rows.Count > 0)
            {
                int Row = dgrDanhSachKho.CurrentRow.Index;
                int Warehouse_ID = (int)dgrDanhSachKho.Rows[Row].Cells["colWarehouse_ID"].Value;
                if (new Warehouse_Dao().Warehouse_Delete(Warehouse_ID) > 0)
                {
                    dgrDanhSachKho.Rows.RemoveAt(Row);
                }
                else
                {
                    MessageBox.Show("Thông tin về kho hàng này đang được sử dụng bạn không thể xóa");
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frKho fr = new frKho(1);
            fr.Warehouse_Sender = Load_DanhSachKho;
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();
           
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachKho.Rows.Count > 0)
            {
                int Row = dgrDanhSachKho.CurrentRow.Index;
                int Warehouse_ID = (int)dgrDanhSachKho.Rows[Row].Cells["colWarehouse_ID"].Value;
                frKho fr = new frKho(2,Warehouse_ID);
                fr.Warehouse_Sender = Load_DanhSachKho;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Show();
            }
        }

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                Load_DanhSachKho();
            }
        }
    }
}
