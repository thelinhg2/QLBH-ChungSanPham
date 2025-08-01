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
using System.Data.SqlClient;
using Business;

namespace QuanLyBanHang_New
{
    public partial class frDanhSachTonKhoDauKy:DevComponents.DotNetBar.Office2007Form 
    {
        public frDanhSachTonKhoDauKy()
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
        private void Load_DanhSachTonKhoDauKy()
        {
            dgrDanhSachTonKhoDauKy.AutoGenerateColumns = false;
            dgrDanhSachTonKhoDauKy.DataSource = new InventoriesBegin_Dao().InventoriesBegin_GetByOptions((int)cbChiNhanh.SelectedValue,txtTuKhoa.Text.Trim());

        }

        private void frDanhSachKho_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
            Load_DanhSachTonKhoDauKy(); 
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
            if (dgrDanhSachTonKhoDauKy.Rows.Count > 0)
            {
                SqlConnection Myconnection = new SqlConnection(Connection.GetConnectString());
                Myconnection.Open();
                SqlTransaction MyTransaction = Myconnection.BeginTransaction();
                int Row = dgrDanhSachTonKhoDauKy.CurrentRow.Index;
                int InventoriesBegin_ID = (int)dgrDanhSachTonKhoDauKy.Rows[Row].Cells["colInventoriesBegin_ID"].Value;
                try
                {
                    InventoriesBegin_Dto MyInventories = new InventoriesBegin_Dao().Inventories_GetByID(InventoriesBegin_ID,MyTransaction);
                    new InventoriesBegin_Dao().InventoriesBegin_Delete(InventoriesBegin_ID, MyTransaction);
                    #region "Neu xoa phieu thi giam trong kho"
                    decimal CurrentQuantity = 0;
                    Inventories_Dto MyIntoriesItem = new Inventories_Dao().Inventories_GetQuantity( MyInventories.Warehouse_ID,MyInventories.Product_ID, MyTransaction);
                    CurrentQuantity = MyIntoriesItem.Quantity;
                    MyIntoriesItem.Quantity = CurrentQuantity - MyInventories.Quantity;
                    new Inventories_Dao().Inventories_Update(MyIntoriesItem, MyTransaction);                
                    #endregion
                    MyTransaction.Commit();
                    dgrDanhSachTonKhoDauKy.Rows.RemoveAt(Row);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xẩy ra lỗi trong quá trình xử lý, hệ thống sẽ tự động hủy phiên giao dịch" + ex.Message);
                    MyTransaction.Rollback();
 
                }
               
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {          
            frTonKhoDauKy  fr = new frTonKhoDauKy(1);
            fr.MySender_InventoriesBegin = Load_DanhSachTonKhoDauKy;
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();
           
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachTonKhoDauKy.Rows.Count > 0)
            {
                int Row = dgrDanhSachTonKhoDauKy.CurrentRow.Index;
                int InventoriesBegin_ID = (int)dgrDanhSachTonKhoDauKy.Rows[Row].Cells["colInventoriesBegin_ID"].Value;
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Tồn đầu kỳ") != true)
                {
                    MessageBox.Show("Bạn không có quyền truy cập mục này");
                    return;
                }

                frTonKhoDauKy  fr = new  frTonKhoDauKy(InventoriesBegin_ID, 2);
                fr.MySender_InventoriesBegin = Load_DanhSachTonKhoDauKy;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Show();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            Load_DanhSachTonKhoDauKy();
        }
    }
}
