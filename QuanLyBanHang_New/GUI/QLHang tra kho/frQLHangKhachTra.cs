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
    public partial class frQLHoaDonHangKhachTra : Form
    {
        DataTable _Mytb = null;
        public frQLHoaDonHangKhachTra()
        {
            InitializeComponent();
        }

        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                DataTable Mytb = new ReturnWarehouse_Dao().ReturnWarehouse_ReportByCustomer(Common.ChuanHoaTen(txtTenKhachHang.Text.Trim()));
                if (Mytb.Rows.Count > 0)
                {
                    dgrPhieuTraHang.AutoGenerateColumns = false;
                    dgrPhieuTraHang.DataSource = Mytb;
                }
                else
                {
                    dgrPhieuTraHang.DataSource = null;
                    MessageBox.Show("Thông tin bạn cần tìm không có");
                }

            }

        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            Load_DanhSachHoaDon();

        }
        public void Load_DanhSachHoaDon()
        {
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ");
                return;
            }
            _Mytb = new ReturnWarehouse_Dao().ReturnWarehouse_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), (int)cboHinhThucThanhToan.SelectedValue, (int)cboNguoiBan.SelectedValue,(int)cbChiNhanh.SelectedValue,cbDonViVanChuyen.SelectedValue.ToString(),cbLaiXe.SelectedValue.ToString());
            if (_Mytb.Rows.Count > 0)
            {
                dgrPhieuTraHang.AutoGenerateColumns = false;
                dgrPhieuTraHang.DataSource = _Mytb;
            }
            else
            {
                dgrPhieuTraHang.DataSource = null;

            }
        }

        private void frHoaDonBanHang_Load(object sender, EventArgs e)
        {          
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            if (Config._UserInfo.IsAdmin || Config._UserInfo.Permission.Contains("Xác nhận hàng khách trả"))
            {
                 dgrPhieuTraHang.Columns["colIsImport"].ReadOnly = false;
            }
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Quản lý xe") == true)
            {
                mnXoaXe.Visible = true;
                mnChonXe.Visible = true;
            }
            Load_DanhMuc();
            Load_DanhSachHoaDon();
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
            if (Config._UserInfo.IsAdmin == false && Config._UserInfo.Permission.Contains("Xem toàn bộ hóa đơn nhân viên") == false)
            {
                cboNguoiBan.SelectedValue = Config._UserInfo.UserNameID;
                cboNguoiBan.Enabled = false;
            }

        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_HinhThucThanhToan();
            Load_NguoiDung();
            Load_DonViVanChuyen();
            Load_LaiXe();
        }
        public void Load_DonViVanChuyen()
        {
            cbDonViVanChuyen.DisplayMember = "ListName";
            cbDonViVanChuyen.ValueMember = "Code";
            List<List_Dto> MyList = new List_Dao().List_GetByTypeList_ID(117, true, "", Config.ChiNhanhID, true);
            List_Dto MyListItem = new List_Dto();
            MyListItem.Code = "0";
            MyListItem.ListName = "-----";
            MyList.Insert(0, MyListItem);
            cbDonViVanChuyen.DataSource = MyList;
        }
        public void Load_LaiXe()
        {
            cbLaiXe.DisplayMember = "ListName";
            cbLaiXe.ValueMember = "Code";
            List<List_Dto> MyList = new List_Dao().List_GetByTypeList_ID(118, true, "", Config.ChiNhanhID, true);
            List_Dto MyListItem = new List_Dto();
            MyListItem.Code = "0";
            MyListItem.ListName = "-----";
            MyList.Insert(0, MyListItem);
            cbLaiXe.DataSource = MyList;
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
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

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrPhieuTraHang.Rows.Count > 0)
            {
                if (dgrPhieuTraHang.SelectedRows.Count > 1)
                {
                    for (int i = 0; i < dgrPhieuTraHang.Rows.Count; i++)
                    {
                        if (dgrPhieuTraHang.Rows[i].Selected == true)
                        {
                            int Import_ID = (int)dgrPhieuTraHang.Rows[i].Cells["colReturnWarehouse_ID"].Value;
                            DataTable MyTb = new ReturnWarehouse_Dao().ReturnWarehouse_GetBillByID(Import_ID);
                            if (MyTb.Rows.Count > 0)
                            {
                                rptxPhieuTraHang rpt = new rptxPhieuTraHang();
                                frView fr = new frView(rpt, MyTb, true);
                            }

                        }

                    }
                }
                else
                {
                    int Row = dgrPhieuTraHang.CurrentRow.Index;
                    int Import_ID = (int)dgrPhieuTraHang.Rows[Row].Cells["colReturnWarehouse_ID"].Value;
                    DataTable MyTb = new ReturnWarehouse_Dao().ReturnWarehouse_GetBillByID(Import_ID);
                    if (MyTb.Rows.Count > 0)
                    {
                        rptxPhieuTraHang rpt = new rptxPhieuTraHang();
                        frView fr = new frView(rpt, MyTb);
                        fr.Show();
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
            if (dgrPhieuTraHang.Rows.Count > 0)
            {

                int Row = dgrPhieuTraHang.CurrentRow.Index;
                int Import_ID = (int)dgrPhieuTraHang.Rows[Row].Cells["colReturnWarehouse_ID"].Value;
                // kiem tra xem nguoi nay co quyen quan ly kho nay khong
                ReturnWarehouse_Dto MyItem = new ReturnWarehouse_Dao().ReturnWarehouse_GetByID(Import_ID);
                // kiem tra hoa do da qua han xoa chua                               
                DateTime DateExport = MyItem.Date_ReturnWarehouse.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Hàng khách trả lại") != true)
                {
                    MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                    return;
                }

                if (MyItem.Staff_ID != Config._UserInfo.UserNameID && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Bạn không có quyền xóa hóa đơn này");
                    return;
                }
                // xoa chi tiet phieu va xoa phieu
                int Status = new ReturnWarehouse_Dao().ReturnWarehouse_Delete(Import_ID);
                if (Status > 0)
                {
                    dgrPhieuTraHang.Rows.RemoveAt(Row);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrPhieuTraHang.Rows.Count > 0)
            {
                int Row = dgrPhieuTraHang.CurrentRow.Index;
                int ReturnWarehouse_ID = (int)dgrPhieuTraHang.Rows[Row].Cells["colReturnWarehouse_ID"].Value;
                ReturnWarehouse_Dto objExport = new ReturnWarehouse_Dao().ReturnWarehouse_GetByID(ReturnWarehouse_ID);
                DateTime DateExport = objExport.Date_ReturnWarehouse.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Hàng khách trả lại") != true)
                {
                    MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                    return;
                }

                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }
                frHangKhachTra fr = new frHangKhachTra(ReturnWarehouse_ID, 2);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }

        }

        private void cboHinhThucThanhToan_SelectedIndexChanged(object sender, EventArgs e)
        {        
            
        }

        private void cboNguoiBan_SelectedIndexChanged(object sender, EventArgs e)
        {         
           
        }

        private void dgrPhieuTraHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgrPhieuTraHang.Columns["colIsImport"].Index && e.RowIndex > -1)
            {
                if (dgrPhieuTraHang.Columns["colIsImport"].ReadOnly == false)
                {
                    int ID = (int)dgrPhieuTraHang.Rows[e.RowIndex].Cells["colReturnWarehouse_ID"].Value;
                    new ReturnWarehouse_Dao().DaNhapKho(ID,Config._UserInfo.UserNameID);

                }

            }
        }

        private void btnInDanhSach_Click(object sender, EventArgs e)
        {
            if (_Mytb.Rows.Count > 0)
            {
                rptxDanhSachPhieuTraHang rpt = new rptxDanhSachPhieuTraHang();
                frView fr = new frView(rpt, _Mytb);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Không có hóa đơn nào trong danh sách");
                return;
            }
        }

        private void mnChonXe_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Quản lý xe") == true)
            {
                frXeVanChuyen fr = new frXeVanChuyen();
                fr.ShowDialog();
                List<string> lstMaVanChuyen = new List<string>();
                List<string> lstDonViVanChuyen = new List<string>();
                List<string> lstLaiXe = new List<string>();
                List<string> lstMaLaiXe = new List<string>();
                if (Config.lstDonViVanChuyen != null && Config.lstDonViVanChuyen.Count > 0)
                {
                    foreach (var obj in Config.lstDonViVanChuyen)
                    {
                        lstMaVanChuyen.Add(obj.Code);
                        lstDonViVanChuyen.Add(obj.ListName);
                    }
                    if (Config.lstLaiXe != null && Config.lstLaiXe.Count > 0)
                    {
                        foreach (var obj2 in Config.lstLaiXe)
                        {
                            lstLaiXe.Add(obj2.ListName);
                            lstMaLaiXe.Add(obj2.Code);
                        }
                    }
                    string tendonvivanchuyen = string.Join(",", lstDonViVanChuyen);
                    string madonvivanchuyen = string.Join(",", lstMaVanChuyen);
                    string laixe = string.Join(",", lstLaiXe);
                    string malaixe = string.Join(",", lstMaLaiXe);
                    int index = dgrPhieuTraHang.CurrentRow.Index;
                    int id = (int)dgrPhieuTraHang.Rows[index].Cells["colReturnWarehouse_ID"].Value;
                    dgrPhieuTraHang.Rows[index].Cells["colXeVanChuyen"].Value = tendonvivanchuyen;
                    dgrPhieuTraHang.Rows[index].Cells["colLaiXe"].Value = laixe;
                    string sql = string.Format("Update TIENTIEN_QLBH_ReturnWarehouse Set XeVanChuyen=N'{0}',MaDonViVanChuyen=N'{1}',LaiXe=N'{2}',MaLaiXe=N'{3}' Where ReturnWarehouse_ID={4}", tendonvivanchuyen, madonvivanchuyen, laixe, malaixe, id);
                    new Export_Dao().Execute(sql);
                    Config.lstDonViVanChuyen = null;
                }
            }
            else
            {
                MessageBox.Show("Bạn chưa được cấp quyền vào mục này vui lòng liên hệ admin!");

            }
        }

        private void mnXoaXe_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Quản lý xe") == true)
            {
                DialogResult dialog;
                dialog = MessageBox.Show("Bạn có chắc muốn xóa thông tin xe vận chuyển?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (dialog == DialogResult.No)
                    return;

                int index = dgrPhieuTraHang.CurrentRow.Index;
                int id = (int)dgrPhieuTraHang.Rows[index].Cells["colReturnWarehouse_ID"].Value;
                dgrPhieuTraHang.Rows[index].Cells["colXeVanChuyen"].Value = "";
                dgrPhieuTraHang.Rows[index].Cells["colLaiXe"].Value = "";
                string sql = string.Format("Update TIENTIEN_QLBH_ReturnWarehouse Set XeVanChuyen=N'{0}',MaDonViVanChuyen=N'{1}',LaiXe=N'{2}',MaLaiXe=N'{3}' Where ReturnWarehouse_ID={4}", "", "", "", "", id);
                new Export_Dao().Execute(sql);
            }
            else
            {
                MessageBox.Show("Bạn chưa được cấp quyền vào mục này vui lòng liên hệ admin!");
            }
        }


    }
}
