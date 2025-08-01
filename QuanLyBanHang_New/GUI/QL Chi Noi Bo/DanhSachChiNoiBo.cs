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
    public partial class frDanhSachChiNoiBo : DevComponents.DotNetBar.Office2007Form
    {
        public DataTable _mytb = null;
        public frDanhSachChiNoiBo()
        {
            InitializeComponent();
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_KhoanChi();
            Load_NguoiNhan();
            Load_HinhThucThanhToan();
            LoadSoTaiKhoan();
            Load_DanhSachChiNoiBo();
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
        private void Load_NguoiNhan()
        {

            User_Dto obj = new User_Dto();
            var lstUser = new User_Dao().User_GetAll();
            cbNguoiNhan.DisplayMember = "UserName";
            cbNguoiNhan.ValueMember = "UserNameID";
            User_Dto MyListItem = new User_Dto();
            obj.UserNameID = 0;
            obj.UserName = "-----";
            DataRow row = lstUser.NewRow();
            row["UserName"] = "-----";
            row["UserNameID"] = 0;
            lstUser.Rows.InsertAt(row, 0);
            cbNguoiNhan.DataSource = lstUser;
        }
        private void Load_KhoanChi()
        {
            List<List_Dto> lstKhoanChi = new List_Dao().List_GetByTypeList_ID(103, true);
            List_Dto obj = new List_Dto();
            obj.ID = 0;
            obj.ListName = "-----";
            cboKhoanChi.ValueMember = "ID";
            cboKhoanChi.DisplayMember = "ListName";
            lstKhoanChi.Insert(0, obj);
            cboKhoanChi.DataSource = lstKhoanChi;
        }
        private void Load_DanhSachChiNoiBo()
        {
            DateTime FromDate = Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA");
            DateTime ToDate = Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH");
            dgrDanhSanhChiNoiBo.AutoGenerateColumns = false;
            _mytb = new SpendingInternal_Dao().ReportByDate(FromDate, ToDate, (int)cboKhoanChi.SelectedValue, (int)cbNguoiNhan.SelectedValue, (int)cbChiNhanh.SelectedValue, (int)cboHinhThucThanhToan.SelectedValue, cboSoTaiKhoan.SelectedValue.ToString().Trim());
            dgrDanhSanhChiNoiBo.DataSource = _mytb;

        }
        private void frDanhSachKho_Load(object sender, EventArgs e)
        {
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            Load_DanhMuc();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn có chắc chắn muốn xóa không", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrDanhSanhChiNoiBo.Rows.Count > 0)
            {
                int Row = dgrDanhSanhChiNoiBo.CurrentRow.Index;
                int ID = (int)dgrDanhSanhChiNoiBo.Rows[Row].Cells[0].Value;
                int Status = new SpendingInternal_Dao().SpendingInternal_Delete(ID);

                if (Status > 0)
                {
                    dgrDanhSanhChiNoiBo.Rows.RemoveAt(Row);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frChiNoiBo fr = new frChiNoiBo(1);
            fr.ChiNoiBo_Sender = Load_DanhSachChiNoiBo;
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgrDanhSanhChiNoiBo.Rows.Count > 0)
            {
                int Index = dgrDanhSanhChiNoiBo.CurrentRow.Index;
                string ID = dgrDanhSanhChiNoiBo.Rows[Index].Cells["colID"].Value.ToString();
                SpendingInternal_Dto obj = new SpendingInternal_Dao().SpendingInternal_GetByID(int.Parse(ID));
                DateTime DateExport = obj.DateSpending.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }
                frChiNoiBo fr = new frChiNoiBo(2, int.Parse(ID));
                fr.ChiNoiBo_Sender = Load_DanhSachChiNoiBo;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Show();
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrDanhSanhChiNoiBo.Rows.Count > 0)
            {
                int Index = dgrDanhSanhChiNoiBo.CurrentRow.Index;
                string ID = dgrDanhSanhChiNoiBo.Rows[Index].Cells["colID"].Value.ToString();
                rptxPhieuChiNoiBo rpt = new rptxPhieuChiNoiBo(int.Parse(ID));
                frView fr = new frView(rpt);
                fr.Show();
            }

        }
        private void btnInDanhSach_Click(object sender, EventArgs e)
        {
            DateTime FromDate = Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA");
            DateTime ToDate = Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH");
            rptxBaoCaoChiNoiBo rpt = new rptxBaoCaoChiNoiBo(dtTuNgay.Text, dtDenNgay.Text, "", "", "");
            if (_mytb == null)
            {
                MessageBox.Show("Không có dữ liệu");
                return;
            }
            frView fr = new frView(rpt, _mytb);
            fr.Show();
        }

        private void btnXem_Click_1(object sender, EventArgs e)
        {
            Load_DanhSachChiNoiBo();

        }

        private void cboKhoanChi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbNguoiNhan_SelectedIndexChanged(object sender, EventArgs e)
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
    }

}
