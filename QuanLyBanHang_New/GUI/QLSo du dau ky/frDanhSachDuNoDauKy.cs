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
    public partial class frDanhSachDuNoDauKy:DevComponents.DotNetBar.Office2007Form 
    {
        public frDanhSachDuNoDauKy()
        {
            InitializeComponent();
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();           
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_DanhSachDuNoDauKy()
        {
            dgrDanhSachDuNoDauKy.AutoGenerateColumns = false;
            dgrDanhSachDuNoDauKy.DataSource = new DebtsBegin_Dao().GetByOptions((int)cbChiNhanh.SelectedValue,txtTuKhoa.Text.Trim());
        }

        private void frDanhSachKho_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
            Load_DanhSachDuNoDauKy(); 
           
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
                if (new DebtsBegin_Dao().DebtsBegin_Delete(Debts_ID) > 0)
                {
                    dgrDanhSachDuNoDauKy.Rows.RemoveAt(Row);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {           
            frDuNoDauKy fr = new frDuNoDauKy(1);
            fr.MySender_DebtsBegin = Load_DanhSachDuNoDauKy;
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();
           
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachDuNoDauKy.Rows.Count > 0)
            {
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Tồn đầu kỳ") != true)
                {
                    MessageBox.Show("Bạn không có quyền truy cập mục này");
                    return;
                }
                int Row = dgrDanhSachDuNoDauKy.CurrentRow.Index;
                int Debts_ID = (int)dgrDanhSachDuNoDauKy.Rows[Row].Cells["colDebts_ID"].Value;

                DebtsBegin_Dto objExport = new DebtsBegin_Dao().DebtsBegin_GetByID(Debts_ID);
                TimeSpan difference = Config.DateNow - objExport.Datetime_Bill;
                var result = DateTime.Compare(Config.DateNow.Date, objExport.Datetime_Bill); 
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                frDuNoDauKy fr = new frDuNoDauKy(Debts_ID, 2);
                fr.MySender_DebtsBegin = Load_DanhSachDuNoDauKy;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Show();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            Load_DanhSachDuNoDauKy(); 
        }
    }
}
