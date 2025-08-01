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
using Dto;
using System.Data.SqlClient;

namespace QuanLyBanHang_New
{
    public partial class frChamSocKhachHang : DevComponents.DotNetBar.Office2007RibbonForm
    {
        DataTable _Mytb = null;
        public frChamSocKhachHang()
        {
            InitializeComponent();
        }

        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                DataTable Mytb = new Export_Dao().Export_ReportByCustomer(Common.ChuanHoaTen(txtTenKhachHang.Text));

                if (Mytb.Rows.Count > 0)
                {
                    dgrPhieuBanHang.AutoGenerateColumns = false;
                    dgrPhieuBanHang.DataSource = Mytb;
                }
                else
                {
                    dgrPhieuBanHang.DataSource = null;
                    MessageBox.Show("Thông tin bạn cần tìm không có");
                }

            }

        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            _Mytb = new Export_Dao().Export_CustomerCare(int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()), 0, (int)cboNguoiBan.SelectedValue);
            if (_Mytb.Rows.Count > 0)
            {
                dgrPhieuBanHang.AutoGenerateColumns = false;
                dgrPhieuBanHang.DataSource = _Mytb;
            }
            else
            {
                dgrPhieuBanHang.DataSource = null;

            }

        }

        private void frHoaDonBanHang_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
        }
        private void Load_DanhMuc()
        {
            Load_HinhThucThanhToan();
            Load_NguoiDung();
        }
        /*
        private void Load_Kho()
        {            
            cboHinhThucThanhToan.DisplayMember = "Warehouse_Name";
            cboHinhThucThanhToan.ValueMember = "Warehouse_ID";
            DataTable  Row = new Warehouse_Dao().Warehouse_GetAll();
            DataRow MyListItem = Row.NewRow();
            MyListItem["Warehouse_ID"]= 0;
            MyListItem["Warehouse_Name"] = "-----";
            Row.Rows.InsertAt(MyListItem, 0);
            cboHinhThucThanhToan.DataSource = Row; 
        }
          */
        private void Load_HinhThucThanhToan()
        {
            cboHinhThucThanhToan.DisplayMember = "ListName";
            cboHinhThucThanhToan.ValueMember = "ID";
            List<List_Dto> MyList = new List_Dao().List_GetByTypeList_ID(95, true);
            List_Dto MyListItem = new List_Dto();
            MyListItem.ID = 0;
            MyListItem.ListName = "-----";
            MyList.Insert(0, MyListItem);
            cboHinhThucThanhToan.DataSource = MyList;

        }
        private void Load_NguoiDung()
        {
            cboNguoiBan.DisplayMember = "UserName";
            cboNguoiBan.ValueMember = "UserNameID";
            DataTable mytb = new User_Dao().User_GetAll();
            DataRow row = mytb.NewRow();
            row["UserName"] = "-----";
            row["UserNameID"] = -1;
            mytb.Rows.InsertAt(row, 0);
            cboNguoiBan.DataSource = mytb;
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                if (dgrPhieuBanHang.SelectedRows.Count > 1)
                {
                    // neu chon in nhieu phieu
                    for (int i = 0; i < dgrPhieuBanHang.Rows.Count; i++)
                        if (dgrPhieuBanHang.Rows[i].Selected == true)
                        {
                            int Export_ID = (int)dgrPhieuBanHang.Rows[i].Cells["colExport_ID"].Value;

                        }
                }
                else
                {
                    int Row = dgrPhieuBanHang.CurrentRow.Index;
                    int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;

                }
            }
            else
            {
                MessageBox.Show("Chưa có phiếu bán hàng nào");
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            DialogResult dialog;
            dialog = MessageBox.Show("Bạn chắc muốn xóa hóa đơn này không,", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                int Row = dgrPhieuBanHang.CurrentRow.Index;
                int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;
                // kiem tra xem nguoi nay co quyen quan ly kho nay khong
                Export_Dto MyItem = new Export_Dao().Export_GetByID(Export_ID);
                if (MyItem.Staff_ID != Config._UserInfo.UserNameID && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Bạn không có quyền xóa hóa đơn này");
                    return;
                }
                int Status = new Export_Dao().Export_Delelte(Export_ID);
                if (Status > 0)
                {
                    dgrPhieuBanHang.Rows.RemoveAt(Row);
                }

            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                int Row = dgrPhieuBanHang.CurrentRow.Index;
                int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;
                Export_Dto objExport = new Export_Dao().Export_GetByID(Export_ID);
                TimeSpan difference = Config.DateNow - objExport.Date_Export;
                if ((difference.Days > Config.DateEdit) && Config.Edit == false)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }
                frBanhang fr = new frBanhang(Export_ID, 2);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }

        }

        private void cboHinhThucThanhToan_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cboNguoiBan.SelectedValue == null || cboNguoiBan.SelectedValue.ToString() == "")
            {
                return;
            }
            _Mytb = new Export_Dao().Export_CustomerCare(int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()), 0, int.Parse(cboNguoiBan.SelectedValue.ToString()));
            if (_Mytb.Rows.Count > 0)
            {
                dgrPhieuBanHang.AutoGenerateColumns = false;
                dgrPhieuBanHang.DataSource = _Mytb;
            }
            else
            {
                dgrPhieuBanHang.DataSource = null;
            }
        }

        private void btnPhieuXuatKho_Click(object sender, EventArgs e)
        {
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                int Row = dgrPhieuBanHang.CurrentRow.Index;
                int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;
                DataTable MyTb = new Export_Dao().Export_GetBillByID(Export_ID);
                if (MyTb.Rows.Count > 0)
                {
                    rptxPhieuXuatKhoNoiBo rpt = new rptxPhieuXuatKhoNoiBo();
                    frView fr = new frView(rpt, MyTb);
                    fr.Show();
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("Chưa có phiếu bán hàng nào");
            }
        }

        private void btnThuTien_Click(object sender, EventArgs e)
        {

        }

        private void cboNguoiBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHinhThucThanhToan.SelectedValue == null || cboHinhThucThanhToan.SelectedValue.ToString() == "")
            {
                return;
            }
            _Mytb = new Export_Dao().Export_CustomerCare(int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()), 0, int.Parse(cboNguoiBan.SelectedValue.ToString()));
            if (_Mytb.Rows.Count > 0)
            {
                dgrPhieuBanHang.AutoGenerateColumns = false;
                dgrPhieuBanHang.DataSource = _Mytb;
            }
            else
            {
                dgrPhieuBanHang.DataSource = null;
            }
        }

        private void btnInDanhSach_Click(object sender, EventArgs e)
        {
            if (_Mytb.Rows.Count > 0)
            {
                rptxDanhSachPhieuBanHang rpt = new rptxDanhSachPhieuBanHang();
                frView fr = new frView(rpt, _Mytb);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Không có hóa đơn nào trong danh sách");
                return;
            }
        }

        private void dgrPhieuBanHang_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            
            
        }

        private void dgrPhieuBanHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgrPhieuBanHang.Rows[e.RowIndex].Cells["colExport_ID"].Value != null || dgrPhieuBanHang.Rows[e.RowIndex].Cells["colExport_ID"].Value.ToString().Trim() != "")
            {
                //truong hop insert 
                bool isDaChamSoc = (bool)dgrPhieuBanHang.Rows[e.RowIndex].Cells["colCustomerCare"].Value;
                string ExportID = dgrPhieuBanHang.Rows[e.RowIndex].Cells["colExport_ID"].Value.ToString();
                int dachamsoc = 1;
                if (isDaChamSoc == true)
                {
                    dachamsoc = 0;
                }
                string sql = string.Format("Update TIENTIEN_QLBH_Export Set CustomerCare={0} Where Export_ID={1}", dachamsoc, int.Parse(ExportID));
                int Status = new Services().RunQuery(sql);
                if (Status > 0)
                {
                    _Mytb = new Export_Dao().Export_CustomerCare(int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()), 0, int.Parse(cboNguoiBan.SelectedValue.ToString()));
                    dgrPhieuBanHang.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
                    return;
                }


            }

        }


    }
}