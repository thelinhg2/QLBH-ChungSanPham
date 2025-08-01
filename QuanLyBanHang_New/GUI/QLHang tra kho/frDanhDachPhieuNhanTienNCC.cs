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
    public partial class frDanhDachPhieuNhanTienNCC : Form
    {
        public frDanhDachPhieuNhanTienNCC()
        {
            InitializeComponent();
        }
        DataTable Mytb = null;
       
        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                Mytb = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_ReportByProvider(Common.ChuanHoaTen(txtTenKhachHang.Text.Trim()));
                if (Mytb.Rows.Count > 0)
                {
                    dgrPhieuChiTienHangKhachTra.AutoGenerateColumns = false;
                    dgrPhieuChiTienHangKhachTra.DataSource = Mytb;
                }
                else
                {
                    dgrPhieuChiTienHangKhachTra.DataSource = null;
                    MessageBox.Show("Thông tin bạn cần tìm không có");
                }

            }

        }
        private void LoadDanhSachHoaDon()
        {
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                return;
            }
            Mytb = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), (int)cbChiNhanh.SelectedValue,(int)cboHinhThucThanhToan.SelectedValue,cboSoTaiKhoan.SelectedValue.ToString().Trim());
            if (Mytb.Rows.Count > 0)
            {
                dgrPhieuChiTienHangKhachTra.AutoGenerateColumns = false;
                dgrPhieuChiTienHangKhachTra.DataSource = Mytb;
            }
            else
            {
                dgrPhieuChiTienHangKhachTra.DataSource = null;

            }
        }
        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadDanhSachHoaDon();
        }

        private void frHoaDonBanHang_Load(object sender, EventArgs e)
        {
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            Load_DanhMuc();
            LoadDanhSachHoaDon();

        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_HinhThucThanhToan();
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
        private void Load_PhieuThu()
        {
            //dgrPhieuChiTienHangKhachTra.AutoGenerateColumns = false;
            //dgrPhieuChiTienHangKhachTra.DataSource = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_GetAll();
            LoadDanhSachHoaDon();

        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrPhieuChiTienHangKhachTra.Rows.Count > 0)
            {
                int Row = dgrPhieuChiTienHangKhachTra.CurrentRow.Index;
                int ReturnPaymentProvider_ID = (int)dgrPhieuChiTienHangKhachTra.Rows[Row].Cells["colReturnPaymentProvider_ID"].Value;
                if (ReturnPaymentProvider_ID > 0)
                {
                    rptxPhieuNhanTienNCC rpt = new rptxPhieuNhanTienNCC(ReturnPaymentProvider_ID);
                    frView fr = new frView(rpt);
                    fr.Show();
                }

            }
            else
            {
                MessageBox.Show("Chưa có phiếu thu nào");
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Thu tiền trả hàng nhà cung cấp") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn chắc muốn xóa phiếu thu này không,", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrPhieuChiTienHangKhachTra.Rows.Count > 0)
            {
                int Row = dgrPhieuChiTienHangKhachTra.CurrentRow.Index;
                int ReturnPaymentProvider_ID = (int)dgrPhieuChiTienHangKhachTra.Rows[Row].Cells["colReturnPaymentProvider_ID"].Value;
                // kiem tra hoa do da qua han xoa chua                 
                ReturnPaymentProvider_Dto objReturnPaymentProvider = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_GetByID(ReturnPaymentProvider_ID);
                DateTime DateExport = objReturnPaymentProvider.Date_ReturnPaymentProvider.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Phiếu đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                int Status = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_Delete(ReturnPaymentProvider_ID);
                if (Status > 0)
                {
                    dgrPhieuChiTienHangKhachTra.Rows.RemoveAt(Row);
                }

            }

        }


        private void btnThuTien_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Thu tiền trả hàng nhà cung cấp") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }

            frNhanTienNCC fr = new frNhanTienNCC(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.MySender_ReturnPaymentProvider = Load_PhieuThu;
            fr.ShowDialog();


        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgrPhieuChiTienHangKhachTra.Rows.Count > 0)
            {
                int Row = dgrPhieuChiTienHangKhachTra.CurrentRow.Index;
                int ReturnPaymentProvider_ID = (int)dgrPhieuChiTienHangKhachTra.Rows[Row].Cells["colReturnPaymentProvider_ID"].Value;

                ReturnPaymentProvider_Dto objExport = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_GetByID(ReturnPaymentProvider_ID);
                DateTime DateExport = objExport.Date_ReturnPaymentProvider.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Thu tiền trả hàng nhà cung cấp") != true)
                {
                    MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                    return;
                }
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                frNhanTienNCC fr = new frNhanTienNCC(2, ReturnPaymentProvider_ID);
                fr.MySender_ReturnPaymentProvider = Load_PhieuThu;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }

        }

        private void btnInDanhSachPhieuThu_Click(object sender, EventArgs e)
        {
            if (dgrPhieuChiTienHangKhachTra.Rows.Count > 0)
            {
                rptxDanhSachPhieuNhanTienNCC rpt = new rptxDanhSachPhieuNhanTienNCC();
                frView fr = new frView(rpt, Mytb);
                fr.Show();

            }
            else
            {
                MessageBox.Show("Chưa có phiếu thu nào");
            }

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

    }
}
