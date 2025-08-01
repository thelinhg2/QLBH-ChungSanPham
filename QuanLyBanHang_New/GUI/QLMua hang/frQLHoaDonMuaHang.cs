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
    public partial class frQLHoaDonMuaHang :Form 
    {
        DataTable _myTable = null;
        public frQLHoaDonMuaHang()
        {
            InitializeComponent();
        }

        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                _myTable = new Import_Dao().Import_ReportByProvider(Common.ChuanHoaTen(txtTenKhachHang.Text));
                if (_myTable.Rows.Count > 0)
                {
                    dgrPhieuMuaHang.AutoGenerateColumns = false;
                    dgrPhieuMuaHang.DataSource = _myTable;
                }
                else 
                {
                    dgrPhieuMuaHang.DataSource = null;
                    MessageBox.Show("Thông tin bạn cần tìm không có");
                }

            }

        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ");
                return;
            }
            int trangThai = 2;
            if (cbTinhTrang.SelectedItem != null && cbTinhTrang.SelectedItem.ToString() == "Đã nhập")
            {
                trangThai = 1;
            }
            else if (cbTinhTrang.SelectedItem != null && cbTinhTrang.SelectedItem.ToString() == "Chưa nhập")
            {
                trangThai = 0;
            }
            _myTable = new Import_Dao().Import_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()), (int)cbChiNhanh.SelectedValue, trangThai);
            if (_myTable.Rows.Count > 0)
            {
                dgrPhieuMuaHang.AutoGenerateColumns = false;
                dgrPhieuMuaHang.DataSource = _myTable;
            }
            else
            {
                dgrPhieuMuaHang.DataSource = null;
               
            }
         
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void frHoaDonBanHang_Load(object sender, EventArgs e)
        {
            if (Config._UserInfo.Permission.Contains("Quản lý giá") == false)
            {
                colTotalAmount.Visible = false;

            }
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Xác nhận nhập kho") == true)
            {
                dgrPhieuMuaHang.Columns["colIsImport"].ReadOnly = false;
            }
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            Load_DanhMuc();
          
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_HinhThucThanhToan();
        }
        private void Load_HinhThucThanhToan()
        {            
            cboHinhThucThanhToan.DisplayMember = "ListName";
            cboHinhThucThanhToan.ValueMember = "ID";
            List<List_Dto> MyList = new List_Dao().List_GetByTypeList_ID(95, true);
            List_Dto MyListItem = new List_Dto();
            MyListItem.ID = 0;
            MyListItem.ListName = "-----";
            MyList.Insert(0,MyListItem);
            cboHinhThucThanhToan.DataSource = MyList;            
           
        }
    
        private void btnIn_Click(object sender, EventArgs e)
        {           
            
            if (dgrPhieuMuaHang.Rows.Count > 0)
            {
                if (dgrPhieuMuaHang.SelectedRows.Count > 1)
                {
                    // Neu chon nhieu dong
                    for (int i = 0; i < dgrPhieuMuaHang.Rows.Count; i++)
                    {
                        if (dgrPhieuMuaHang.Rows[i].Selected == true)
                        {
                            int Import_ID = (int)dgrPhieuMuaHang.Rows[i].Cells["colImport_ID"].Value;
                            DataTable MyTb = new Import_Dao().Import_GetBillByID(Import_ID);
                            if (MyTb.Rows.Count > 0)
                            {
                                rptxPhieuMuaHang rpt = new rptxPhieuMuaHang();
                                frView fr = new frView(rpt, MyTb,true);
                             
                            }
                        }
                    }

                }
                else
                {
                    int Row = dgrPhieuMuaHang.CurrentRow.Index;
                    int Import_ID = (int)dgrPhieuMuaHang.Rows[Row].Cells["colImport_ID"].Value;
                    DataTable MyTb = new Import_Dao().Import_GetBillByID(Import_ID);
                    if (MyTb.Rows.Count > 0)
                    {
                        rptxPhieuMuaHang rpt = new rptxPhieuMuaHang();
                        frView fr = new frView(rpt, MyTb);
                        fr.Show();
                    }
                    else
                    {

                    }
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

                if (dgrPhieuMuaHang.Rows.Count > 0)
                {
                   
                    int Row = dgrPhieuMuaHang.CurrentRow.Index;
                    int Import_ID = (int)dgrPhieuMuaHang.Rows[Row].Cells["colImport_ID"].Value; 
                    Import_Dto  MyItem = new  Import_Dao().Import_GetByID(Import_ID);
                    // kiem tra hoa do da qua han xoa chua                               
                    DateTime DateExport = MyItem.Date_Import.Date.AddDays(Config.DateEdit);
                    var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                    if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                    {
                        MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                        return;
                    }
                    // kiem tra xem nguoi nay co quyen quan ly kho nay khong
                    if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Nhập kho") != true)
                    {
                        MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                        return;
                    }

                    if (MyItem.Staff_ID != Config._UserInfo.UserNameID && Config._UserInfo.IsAdmin != true)
                    {
                        MessageBox.Show("Bạn không có quyền xóa hóa đơn này");
                        return;
                    } 
                    int Status = new Import_Dao().Import_Delete(Import_ID);

                    if (Status > 0)
                    {
                        dgrPhieuMuaHang.Rows.RemoveAt(Row);
                    }
                }           
         

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrPhieuMuaHang.Rows.Count > 0)
            {                
                int Row = dgrPhieuMuaHang.CurrentRow.Index;
                int Import_ID = (int)dgrPhieuMuaHang.Rows[Row].Cells["colImport_ID"].Value;
                Import_Dto objExport = new  Import_Dao().Import_GetByID(Import_ID);
                DateTime DateExport = objExport.Date_Import.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);

                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Nhập kho") != true)
                {
                    MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                    return;
                }
                if (Config._UserInfo.IsAdmin != true && objExport.IsImport == true)
                {
                    MessageBox.Show("Hóa đơn đã xuất kho, vui lòng liên hệ Admin");
                    return;
                }
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }
                frMuaHang fr = new frMuaHang(Import_ID, 2);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }

        }

        private void cboHinhThucThanhToan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHinhThucThanhToan.SelectedValue != null && cboHinhThucThanhToan.SelectedIndex > -1)
            {
                if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
                {
                    MessageBox.Show("Khoảng thời gian không hợp lệ");
                    return;

                }
                _myTable = new Import_Dao().Import_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()),(int)cbChiNhanh.SelectedValue);
                if (_myTable.Rows.Count > 0)
                {
                    dgrPhieuMuaHang.AutoGenerateColumns = false;
                    dgrPhieuMuaHang.DataSource = _myTable;
                }
                else
                {
                    dgrPhieuMuaHang.DataSource = null;
                }
            }
        }

        private void btnPhieuXuatKho_Click(object sender, EventArgs e)
        {
            if (dgrPhieuMuaHang.Rows.Count > 0)
            {
                int Row = dgrPhieuMuaHang.CurrentRow.Index;
                int Export_ID = (int)dgrPhieuMuaHang.Rows[Row].Cells["colExport_ID"].Value;
                DataTable MyTb = new Export_Dao().Export_GetBillByID(Export_ID);
                if (MyTb.Rows.Count > 0)
                {
                    rptxPhieuBanHang rpt = new rptxPhieuBanHang();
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

        private void btnInPhieuNhapKho_Click(object sender, EventArgs e)
        {
            if ( dgrPhieuMuaHang.Rows.Count > 0)
            {
                int Row = dgrPhieuMuaHang.CurrentRow.Index;
                int Import_ID = (int)dgrPhieuMuaHang.Rows[Row].Cells["colImport_ID"].Value;
                DataTable MyTb = new Import_Dao().Import_GetBillByID(Import_ID);
                if (MyTb.Rows.Count > 0)
                {
                    rptxPhieuNhapHangNoiBo rpt = new rptxPhieuNhapHangNoiBo();
                    frView fr = new frView(rpt, MyTb);
                    fr.Show();
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("Chưa có phiếu nhập hàng nào");
            }
        }

        private void btnInDanhSach_Click(object sender, EventArgs e)
        {
            if (_myTable.Rows.Count > 0)
            {
                rptxDanhSachPhieuMuaHang rpt = new rptxDanhSachPhieuMuaHang();
                frView fr = new frView(rpt, _myTable);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Không có hóa đơn nào trong danh sách");
                return;
            }
        }

        private void dtTuNgay_Click(object sender, EventArgs e)
        {

        }

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                if (cboHinhThucThanhToan.SelectedValue != null && cboHinhThucThanhToan.SelectedIndex > -1)
                {
                    if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
                    {
                        MessageBox.Show("Khoảng thời gian không hợp lệ");
                        return;

                    }
                    _myTable = new Import_Dao().Import_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()), (int)cbChiNhanh.SelectedValue);
                    if (_myTable.Rows.Count > 0)
                    {
                        dgrPhieuMuaHang.AutoGenerateColumns = false;
                        dgrPhieuMuaHang.DataSource = _myTable;
                    }
                    else
                    {
                        dgrPhieuMuaHang.DataSource = null;
                    }
                }
            }
        }

        private void dgrPhieuMuaHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgrPhieuMuaHang.Columns["colIsImport"].Index && e.RowIndex > -1)
            {
                if (dgrPhieuMuaHang.Columns["colIsImport"].ReadOnly == false)
                {
                    int Import_ID = (int)dgrPhieuMuaHang.Rows[e.RowIndex].Cells["colImport_ID"].Value;
                    new Import_Dao().Import_DaNhapKho(Import_ID, Config._UserInfo.UserNameID);
                }
           
            }
        }

        private void dgrPhieuMuaHang_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
