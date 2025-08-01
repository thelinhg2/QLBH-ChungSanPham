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
    public partial class frDanhSachKhachHang : DevComponents.DotNetBar.Office2007Form
    {
        DataTable _MyTb = null;
        public frDanhSachKhachHang()
        {
            InitializeComponent();
            dgrDanhSachKhachHang.AutoGenerateColumns = false;
        }
        private void frDanhSachMatHang_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
           // LoadKhachHang();
        }
        private void Load_DanhMuc()
        {            
            LoadChiNhanh();
            Load_KhuVuc();
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_KhuVuc()
        {
            DataTable tbKhuVuc = new List_Dao().GetTinh();
            DataRow row = tbKhuVuc.NewRow();
            row["text"] = "-----";
            row["id"] = 0;
            tbKhuVuc.Rows.InsertAt(row, 0);
            cbKhuVuc.DisplayMember = "text";
            cbKhuVuc.ValueMember = "id";
            cbKhuVuc.DataSource = tbKhuVuc;
        }
      
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachKhachHang.Rows.Count > 0)
            {
                DialogResult Dialog;
                Dialog = MessageBox.Show("Bạn có chắc muốn xóa khách hàng này không", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (Dialog == DialogResult.No)
                    return;
                int Row = dgrDanhSachKhachHang.CurrentRow.Index;
                int Customer_ID = (int)dgrDanhSachKhachHang.Rows[Row].Cells["colCustomer_ID"].Value;

                if (new Customer_Dao().Customer_Delete(Customer_ID) != -1)
                {
                    dgrDanhSachKhachHang.Rows.RemoveAt(Row);
                }
                else
                {
                    MessageBox.Show("Thông tin khách hàng đang được sử dụng bạn không thể xóa");
                }
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            frKhachHang fr = new frKhachHang(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Sender_Customer = Load_KhachHang;
            fr.ShowDialog();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachKhachHang.Rows.Count > 0)
            {
                int Row = dgrDanhSachKhachHang.CurrentRow.Index;
                int Customer_ID = int.Parse(dgrDanhSachKhachHang.Rows[Row].Cells["colCustomer_ID"].Value.ToString());
                frKhachHang fr = new frKhachHang(Customer_ID, 2);
                fr.Sender_Customer = Load_KhachHang;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (_MyTb != null)
            {
                rptxDanhSachKhachHang rpt = new rptxDanhSachKhachHang();
                frView fr = new frView(rpt, _MyTb);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Bạn chưa chọn danh sách khách hàng cần in");
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgrDanhSachKhachHang.DataSource = new Customer_Dao().Customer_GetByKeyword(txtTimKiem.Text.Trim(), (int)cbChiNhanh.SelectedValue);
        }
        public void Load_KhachHang(int KhuVucID=0)
        {
            if (cbChiNhanh.SelectedIndex > -1 && cbKhuVuc.SelectedIndex > -1)
            {
                
                dgrDanhSachKhachHang.DataSource = new Customer_Dao().Customer_GetByArea_ID((int)cbKhuVuc.SelectedValue, (int)cbChiNhanh.SelectedValue);
            }
       
        }
        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                Load_KhachHang();
            }
        }

        private void cbKhuVuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbKhuVuc.SelectedValue != null && cbKhuVuc.SelectedIndex > -1)
            {
                Load_KhachHang();
            }
        }

    }
}
