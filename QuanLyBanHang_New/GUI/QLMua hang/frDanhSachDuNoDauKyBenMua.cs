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
    public partial class frDanhSachDuNoDauKyBenMua:DevComponents.DotNetBar.Office2007Form 
    {
        public frDanhSachDuNoDauKyBenMua()
        {
            InitializeComponent();
        }
        private void Load_DanhMuc()
        {
            Load_DanhSachDuNoDauKy();
 
        }
        private void Load_DanhSachDuNoDauKy()
        {
            dgrDanhSachDuNoDauKy.AutoGenerateColumns = false;
            dgrDanhSachDuNoDauKy.DataSource = new DebtsBeginProvider_Dao().DebtsBeginProvider_GetAll();
        }

        private void frDanhSachKho_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
           
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Tồn đầu kỳ") != true)
            {
                MessageBox.Show("Bạn không có quyền truy cập mục này");
                return;
            }
           
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn chắc muốn xóa Phiếu này không", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrDanhSachDuNoDauKy.Rows.Count > 0)
            {
                int Row = dgrDanhSachDuNoDauKy.CurrentRow.Index;
                int Debts_ID = (int)dgrDanhSachDuNoDauKy.Rows[Row].Cells["colDebts_ID"].Value;
                if (new DebtsBeginProvider_Dao().DebtsBeginProvider_Delete(Debts_ID) > 0)
                {
                    dgrDanhSachDuNoDauKy.Rows.RemoveAt(Row);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {           
            frDuNoDauKyBenBan fr = new frDuNoDauKyBenBan(1);
            fr.MySender_DebtsBeginSale = Load_DanhSachDuNoDauKy;
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();
           
        }

        private void btnSua_Click(object sender, EventArgs e)
        {            
            if (dgrDanhSachDuNoDauKy.Rows.Count > 0)
            {
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Quản lý giá") != true)
                {
                    MessageBox.Show("Bạn không có quyền truy cập mục này");
                    return;
                }
                int Row = dgrDanhSachDuNoDauKy.CurrentRow.Index;
                int Debts_ID = (int)dgrDanhSachDuNoDauKy.Rows[Row].Cells["colDebts_ID"].Value;
                frDuNoDauKyBenBan fr = new frDuNoDauKyBenBan(Debts_ID, 2);
                fr.MySender_DebtsBeginSale = Load_DanhSachDuNoDauKy;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Show();
            }
        }
    }
}
