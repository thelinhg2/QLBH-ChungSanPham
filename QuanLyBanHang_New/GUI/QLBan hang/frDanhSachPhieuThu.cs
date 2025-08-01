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
namespace QuanLyBanHang_New
{
    public partial class frDanhSachPhieuThu : Form
    {
        public frDanhSachPhieuThu()
        {
            InitializeComponent();
        }
        DataTable mytb = null;
        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                mytb = new Receipt_Dao().Receipt_ReportByCustomer(Common.ChuanHoaTen(txtTenKhachHang.Text.Trim()));
                if (mytb.Rows.Count > 0)
                {
                    dgrPhieuThuTien.AutoGenerateColumns = false;
                    dgrPhieuThuTien.DataSource = mytb;
                }
                else
                {
                    dgrPhieuThuTien.DataSource = null;
                    MessageBox.Show("Thông tin bạn cần tìm không có");
                }
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            Load_DanhSachPhieuThu();
        }

        private void frHoaDonBanHang_Load(object sender, EventArgs e)
        {
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Xác nhận thu") == true)
            {
                dgrPhieuThuTien.Columns["colIsAccept"].ReadOnly = false;
            }
            LoadChiNhanh();
            cbTinhTrangPhieuThu.DisplayMember = "TinhTrang";
            cbTinhTrangPhieuThu.ValueMember = "ID";
            List<object> lst = new List<object>();
            lst.Add(new { TinhTrang = "-----", ID = 3 });
            lst.Add(new { TinhTrang = "Đã duyệt", ID = 1 });
            lst.Add(new { TinhTrang = "Chưa duyệt", ID = 0 });
            cbTinhTrangPhieuThu.DataSource = lst;
            Load_DanhMuc();
            Load_DanhSachPhieuThu();

        }
        private void Load_DanhMuc()
        {
            Load_NguoiDung();
            Load_HinhThucThanhToan();
            //Load_NganHang();
            LoadSoTaiKhoan();
        }
        private void LoadSoTaiKhoan()
        {
            DataTable tbSoTaiKhoan = new List_Dao().List_GetByTypeName("Số tài khoản", Config.ChiNhanhID);
            List<List_Dto> lst = new List<List_Dto>();
            List_Dto obj1 = new List_Dto();
            obj1.Notes = "Chọn tài khoản";
            obj1.ListName = "";
            lst.Add(obj1);
            foreach (DataRow row in tbSoTaiKhoan.Rows)
            {
                List_Dto obj = new List_Dto();
                obj.ListName = row["ListName"].ToString();
                obj.Notes = row["ListName"] + " | " + row["Notes"];
                lst.Add(obj);
            }
            cboSoTaiKhoan.DisplayMember = "Notes";
            cboSoTaiKhoan.ValueMember = "ListName";
            cboSoTaiKhoan.DataSource = lst;
        }
        private void Load_NganHang()
        {
            //cbNganHang.DisplayMember = "ListName";
            //cbNganHang.ValueMember = "ID";
            //DataTable tbNganHang = new List_Dao().List_GetByTypeName("Tên ngân hàng");
            //DataRow row = tbNganHang.NewRow();
            //row["ID"] = 0;
            //row["ListName"] = "-----";
            //tbNganHang.Rows.InsertAt(row, 0);
            //cbNganHang.DataSource = tbNganHang;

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
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_NguoiDung()
        {
            DataTable mytb = null;
            cboNguoiBan.Enabled = false;
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Xem toàn bộ hóa đơn nhân viên") == true)
            {
                cboNguoiBan.SelectedValue = Config._UserInfo.UserNameID;
                mytb = new User_Dao().User_GetAll();
                cboNguoiBan.Enabled = true;
                cboNguoiBan.DisplayMember = "UserName";
                cboNguoiBan.ValueMember = "UserNameID";
                DataRow row = mytb.NewRow();
                row["UserName"] = "-----";
                row["UserNameID"] = -1;
                mytb.Rows.InsertAt(row, 0);
            }
            else if (Config._UserInfo.Permission.Contains("Quản lý phòng ban"))
            {
                mytb = new User_Dao().User_GetByDepartment(Config._UserInfo.DepartmentID);
                cboNguoiBan.Enabled = true;
                cboNguoiBan.DisplayMember = "UserName";
                cboNguoiBan.ValueMember = "UserNameID";
                DataRow row = mytb.NewRow();
                row["UserName"] = "-----";
                row["UserNameID"] = -1;
                mytb.Rows.InsertAt(row, 0);
            }
            else
            {
                mytb = new User_Dao().User_GetByID2(Config._UserInfo.UserNameID);
                cboNguoiBan.DisplayMember = "UserName";
                cboNguoiBan.ValueMember = "UserNameID";
            }
            cboNguoiBan.DataSource = mytb;
        }
        private void Load_PhieuThu()
        {
            //dgrPhieuThuTien.AutoGenerateColumns = false;
            //dgrPhieuThuTien.DataSource = new Receipt_Dao().Receipt_GetAll();
            Load_DanhSachPhieuThu();

        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrPhieuThuTien.Rows.Count > 0)
            {
                int Row = dgrPhieuThuTien.CurrentRow.Index;
                int Receipt_ID = (int)dgrPhieuThuTien.Rows[Row].Cells["colReceipt_ID"].Value;
                if (Receipt_ID > 0)
                {
                    rptxPhieuThu rpt = new rptxPhieuThu(Receipt_ID);
                    frView fr = new frView(rpt);
                    fr.Show();
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("Chưa có phiếu thu nào");
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Thu tiền bán hàng") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn chắc muốn xóa phiếu thu này không,", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrPhieuThuTien.Rows.Count > 0)
            {
                int Row = dgrPhieuThuTien.CurrentRow.Index;
                int Receipt_ID = (int)dgrPhieuThuTien.Rows[Row].Cells["colReceipt_ID"].Value;

                Receipt_Dto objReturnPaymentProvider = new Receipt_Dao().Receipt_GetByID(Receipt_ID);
                DateTime DateExport = objReturnPaymentProvider.Date_Receipt.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Phiếu đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                int Status = new Receipt_Dao().Receipt_Delete(Receipt_ID);
                if (Status > 0)
                {
                    dgrPhieuThuTien.Rows.RemoveAt(Row);
                }

            }

        }

        private void btnPhieuXuatKho_Click(object sender, EventArgs e)
        {
            if (dgrPhieuThuTien.Rows.Count > 0)
            {
                int Row = dgrPhieuThuTien.CurrentRow.Index;
                int Export_ID = (int)dgrPhieuThuTien.Rows[Row].Cells["colExport_ID"].Value;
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

        private void btnThuTien_Click(object sender, EventArgs e)
        {
             if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Thu tiền bán hàng") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            frPhieuthu fr = new frPhieuthu(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.MySender_Receipt = Load_PhieuThu;
            fr.ShowDialog();
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgrPhieuThuTien.Rows.Count > 0)
            {
                int Row = dgrPhieuThuTien.CurrentRow.Index;
                int Receipt_ID = (int)dgrPhieuThuTien.Rows[Row].Cells["colReceipt_ID"].Value;
                Receipt_Dto objExport = new Receipt_Dao().Receipt_GetByID(Receipt_ID);
                DateTime DateExport = objExport.Date_Receipt.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Thu tiền bán hàng") != true)
                {
                    MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                    return;
                }
                if (Config._UserInfo.IsAdmin != true && objExport.IsAccept == true)
                {
                    MessageBox.Show("Hóa đơn đã xuất kho, vui lòng liên hệ Admin");
                    return;
                }
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                frPhieuthu fr = new frPhieuthu(2, Receipt_ID);
                fr.MySender_Receipt = Load_PhieuThu;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();
            }

        }

        private void btnInDanhSachPhieuThu_Click(object sender, EventArgs e)
        {
            if (dgrPhieuThuTien.Rows.Count > 0)
            {
                rptxDanhSachPhieuThu rpt = new rptxDanhSachPhieuThu();
                frView fr = new frView(rpt, mytb);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Chưa có phiếu thu nào");
            }
        }

        private void dgrPhieuThuTien_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
           
        }
        public void Load_DanhSachPhieuThu()
        {
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ");
                return;
            }
            if (cboNguoiBan.SelectedValue == null || cboNguoiBan.SelectedValue.ToString() == "")
            {
                return;
            }
            mytb = new Receipt_Dao().Receipt_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), (int)cbTinhTrangPhieuThu.SelectedValue, (int)cboNguoiBan.SelectedValue, (int)cbChiNhanh.SelectedValue, (int)cboHinhThucThanhToan.SelectedValue,0,cboSoTaiKhoan.SelectedValue.ToString().Trim());
            if (mytb.Rows.Count > 0)
            {
                dgrPhieuThuTien.AutoGenerateColumns = false;
                dgrPhieuThuTien.DataSource = mytb;

            }
            else
            {
                dgrPhieuThuTien.DataSource = null;

            }
        }
        private void cbTinhTrangPhieuThu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboNguoiBan_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboHinhThucThanhToan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHinhThucThanhToan.SelectedValue != null && cboHinhThucThanhToan.SelectedIndex > -1 && cboHinhThucThanhToan.SelectedValue.ToString() != "")
            {
                if (cboHinhThucThanhToan.SelectedValue.ToString() != "347")
                {
                    cboSoTaiKhoan.Enabled = false;
                    cboSoTaiKhoan.SelectedValue = "";
                }
                else
                {
                    cboSoTaiKhoan.Enabled = true;
                    cboSoTaiKhoan.SelectedValue = "";
                }
            }
        }

        private void dtTuNgay_Click(object sender, EventArgs e)
        {

        }

        private void dtDenNgay_Click(object sender, EventArgs e)
        {

        }

        private void dgrPhieuThuTien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgrPhieuThuTien.Columns["colIsAccept"].Index && e.RowIndex > -1)
            {
                if (dgrPhieuThuTien.Columns["colIsAccept"].ReadOnly == false)
                {
                    int Receipt_ID = (int)dgrPhieuThuTien.Rows[e.RowIndex].Cells["colReceipt_ID"].Value;
                    Receipt_Dto objReceipt = new Receipt_Dao().Receipt_GetByID(Receipt_ID);
                    objReceipt.IsAccept = !objReceipt.IsAccept;
                    new Receipt_Dao().Receipt_Update(objReceipt);
                }
            }
        }


    }
}
