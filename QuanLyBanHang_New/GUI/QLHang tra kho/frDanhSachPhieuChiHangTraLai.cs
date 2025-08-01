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
    public partial class frDanhSachChiHangKhachTraLai : Form
    {
        public frDanhSachChiHangKhachTraLai()
        {
            InitializeComponent();
        }
        DataTable Mytb = null;
        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                Mytb = new ReturnPayment_Dao().ReturnPayment_ReportByCustomer(Common.ChuanHoaTen(txtTenKhachHang.Text.Trim()));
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
        public void LoadDanhSachHoaDon()
        {
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ");
                return;
            }

            Mytb = new ReturnPayment_Dao().ReturnPayment_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), (int)cboNguoiBan.SelectedValue,(int)cbChiNhanh.SelectedValue,0,cboSoTaiKhoan.SelectedValue.ToString().Trim(),(int)cboHinhThucThanhToan.SelectedValue);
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
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi tiền cho khách trả hàng") != true)
            {
                btnThem.Visible = false;
            }
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Xác nhận chi tiền cho khách trả hàng") == true)
            {
                dgrPhieuChiTienHangKhachTra.Columns["colIsAccept"].ReadOnly = false;
            }
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            Load_DanhMuc();
            LoadDanhSachHoaDon();
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_NguoiDung();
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
        private void Load_PhieuThu()
        {
            //dgrPhieuChiTienHangKhachTra.AutoGenerateColumns = false;
           // dgrPhieuChiTienHangKhachTra.DataSource = new ReturnPayment_Dao().ReturnPayment_GetAll();
            LoadDanhSachHoaDon();

        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrPhieuChiTienHangKhachTra.Rows.Count > 0)
            {
                int Row = dgrPhieuChiTienHangKhachTra.CurrentRow.Index;
                int ReturnPayment_ID = (int)dgrPhieuChiTienHangKhachTra.Rows[Row].Cells["colReturnPayment_ID"].Value;
                if (ReturnPayment_ID > 0)
                {
                    rptxPhieuChiTienChoKhachHang rpt = new rptxPhieuChiTienChoKhachHang(ReturnPayment_ID);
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
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi tiền cho khách trả hàng") != true)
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
                int ReturnPayment_ID = (int)dgrPhieuChiTienHangKhachTra.Rows[Row].Cells["colReturnPayment_ID"].Value;
                ReturnPayment_Dto objReturnPaymentProvider = new ReturnPayment_Dao().ReturnPayment_GetByID(ReturnPayment_ID);
                DateTime DateExport = objReturnPaymentProvider.Date_ReturnPayment.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                int Status = new ReturnPayment_Dao().ReturnPayment_Delete(ReturnPayment_ID);
                if (Status > 0)
                {
                    dgrPhieuChiTienHangKhachTra.Rows.RemoveAt(Row);
                }

            }

        }

        private void btnPhieuXuatKho_Click(object sender, EventArgs e)
        {
            if (dgrPhieuChiTienHangKhachTra.Rows.Count > 0)
            {
                int Row = dgrPhieuChiTienHangKhachTra.CurrentRow.Index;
                int Export_ID = (int)dgrPhieuChiTienHangKhachTra.Rows[Row].Cells["colReturnWarehouse_ID"].Value;
                DataTable MyTb = new ReturnWarehouse_Dao().ReturnWarehouse_GetBillByID(Export_ID);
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
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi tiền cho khách trả hàng") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }

            frPhieuChiHangKhachTraLai fr = new frPhieuChiHangKhachTraLai(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.MySender_ReturnPayment = Load_PhieuThu;
            fr.ShowDialog();


        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgrPhieuChiTienHangKhachTra.Rows.Count > 0)
            {
                int Row = dgrPhieuChiTienHangKhachTra.CurrentRow.Index;
                int ReturnPayment_ID = (int)dgrPhieuChiTienHangKhachTra.Rows[Row].Cells["colReturnPayment_ID"].Value;

                ReturnPayment_Dto objExport = new ReturnPayment_Dao().ReturnPayment_GetByID(ReturnPayment_ID);
                DateTime DateExport = objExport.Date_ReturnPayment.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi tiền cho khách trả hàng") != true)
                {
                    MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                    return;
                }
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                frPhieuChiHangKhachTraLai fr = new frPhieuChiHangKhachTraLai(2, ReturnPayment_ID);
                fr.MySender_ReturnPayment = Load_PhieuThu;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }

        }

        private void btnInDanhSachPhieuChi_Click(object sender, EventArgs e)
        {
            if (dgrPhieuChiTienHangKhachTra.Rows.Count > 0)
            {
                rptxDanhSachPhieuChiKH rpt = new rptxDanhSachPhieuChiKH();
                frView fr = new frView(rpt,Mytb);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Chưa có phiếu bán hàng nào");
            }

        }

        private void cboNguoiBan_SelectedIndexChanged(object sender, EventArgs e)
        {
           // LoadDanhSachHoaDon();
        }

        private void dgrPhieuChiTienHangKhachTra_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgrPhieuChiTienHangKhachTra.Columns["colIsAccept"].Index && e.RowIndex > -1)
            {
                if (dgrPhieuChiTienHangKhachTra.Columns["colIsAccept"].ReadOnly == false)
                {
                    int ID = (int)dgrPhieuChiTienHangKhachTra.Rows[e.RowIndex].Cells["colReturnPayment_ID"].Value;
                    new ReturnPayment_Dao().DaXacNhan(ID, Config._UserInfo.UserNameID);
                  
                }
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

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtTuNgay_Click(object sender, EventArgs e)
        {

        }

        private void dtDenNgay_Click(object sender, EventArgs e)
        {

        }


    }
}
