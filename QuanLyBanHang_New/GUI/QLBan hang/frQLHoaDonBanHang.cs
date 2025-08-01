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
using Microsoft.ApplicationBlocks.Data;
using Newtonsoft.Json.Linq;

namespace QuanLyBanHang_New
{
    public partial class frQLHoaDonBanHang : DevComponents.DotNetBar.Office2007RibbonForm
    {
        DataTable _Mytb = null;
        public frQLHoaDonBanHang()
        {
            InitializeComponent();
        }
        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                _Mytb = new Export_Dao().Export_ReportByCustomer(Common.ChuanHoaTen(txtTenKhachHang.Text), chkIsServices.Checked, (int)cbChiNhanh.SelectedValue);

                if (_Mytb.Rows.Count > 0)
                {
                    dgrPhieuBanHang.AutoGenerateColumns = false;
                    dgrPhieuBanHang.DataSource = _Mytb;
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
            LoadDanhSachHoaDon();
        }
        private void LoadDanhSachHoaDon()
        {
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ");
                return;
            }
            _Mytb = new Export_Dao().Export_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()), 0, (int)cboNguoiBan.SelectedValue, chkIsServices.Checked, false, false, (int)cbChiNhanh.SelectedValue, (int)cbTinhTrang.SelectedValue, cbDonViVanChuyen.SelectedValue.ToString(), cbLaiXe.SelectedValue.ToString());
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
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Xuất kho") == true)
            {
                btnChuyenDon.Visible = true;
                btnSua.Visible = true;
                btnXoa.Visible = true;
                //MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                //return;
            }

            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Xác nhận xuất kho") == true)
            {
                dgrPhieuBanHang.Columns["colIsExport"].ReadOnly = false;
            }

            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Nhắn tin zalo") == true)
            {
                dgrPhieuBanHang.Columns["colIsDaGuiTinNhan"].ReadOnly = false;
            }

            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Quản lý xe") == true)
            {
                mnXoaXe.Visible = true;
                mnChonXe.Visible = true;
            }

            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            Load_DanhMuc();
            LoadDanhSachHoaDon();


        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_HinhThucThanhToan();
            Load_NguoiDung();
            LoadTrangThai();
            Load_DonViVanChuyen();
            Load_LaiXe();
        }
        public void LoadTrangThai()
        {
            List<object> lst = new List<object>();
            lst.Add(new { ID = 3, Name = "-----" });
            lst.Add(new { ID = 1, Name = "Đã duyệt" });
            lst.Add(new { ID = 0, Name = "Chưa duyệt" });
            cbTinhTrang.DisplayMember = "Name";
            cbTinhTrang.ValueMember = "ID";
            cbTinhTrang.DataSource = lst;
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
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                if (dgrPhieuBanHang.SelectedRows.Count > 1)
                {
                    //neu chon in nhieu phieu
                    for (int i = 0; i < dgrPhieuBanHang.Rows.Count; i++)
                        if (dgrPhieuBanHang.Rows[i].Selected == true)
                        {
                            int Export_ID = (int)dgrPhieuBanHang.Rows[i].Cells["colExport_ID"].Value;
                            DataTable MyTb = new Export_Dao().Export_GetBillByID(Export_ID);
                            if (MyTb.Rows.Count > 0)
                            {
                                List_Dto objHoaDonCK = new List_Dao().List_GetByName("Sử dụng hóa đơn có chiếu khấu");
                                if (objHoaDonCK != null && objHoaDonCK.Status == true)
                                {
                                    rptxPhieuBanHang rpt = new rptxPhieuBanHang();
                                    frView fr = new frView(rpt, MyTb, true);
                                }
                                else
                                {
                                    rptxPhieuBanLe rpt = new rptxPhieuBanLe();
                                    frView fr = new frView(rpt, MyTb, true);
                                }

                            }
                        }
                }
                else
                {
                    int Row = dgrPhieuBanHang.CurrentRow.Index;
                    int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;
                    DataTable MyTb = new Export_Dao().Export_GetBillByID(Export_ID);
                    if (MyTb.Rows.Count > 0)
                    {
                        List_Dto objHoaDonCK = new List_Dao().List_GetByName("Sử dụng hóa đơn có chiếu khấu");
                        if (objHoaDonCK != null && objHoaDonCK.Status == true)
                        {
                            rptxPhieuBanHang rpt = new rptxPhieuBanHang();
                            frView fr = new frView(rpt, MyTb);
                            fr.Show();
                        }
                        else
                        {
                            rptxPhieuBanLe rpt = new rptxPhieuBanLe();
                            frView fr = new frView(rpt, MyTb);
                            fr.Show();
                        }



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
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                int Row = dgrPhieuBanHang.CurrentRow.Index;
                int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;
                // kiem tra hoa do da qua han xoa chua               
                Export_Dto objExport = new Export_Dao().Export_GetByID(Export_ID);
                DateTime DateExport = objExport.Date_Export.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                // kiem tra xem nguoi nay co quyen quan ly kho nay khong
                Export_Dto MyItem = new Export_Dao().Export_GetByID(Export_ID);
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Xuất kho") != true)
                {
                    MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                    return;
                }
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
                DateTime DateExport = objExport.Date_Export.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (Config._UserInfo.IsAdmin != true && objExport.IsExport == true)
                {
                    MessageBox.Show("Hóa đơn đã xuất kho, vui lòng liên hệ Admin");
                    return;
                }

                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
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
            if (cboHinhThucThanhToan.SelectedValue != null && cboHinhThucThanhToan.SelectedIndex > -1)
            {
                //LoadDanhSachHoaDon();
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
            if (cboNguoiBan.SelectedValue != null && cboNguoiBan.SelectedIndex > -1)
            {
                //LoadDanhSachHoaDon();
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

        private void dgrPhieuBanHang_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (Config._UserInfo.IsAdmin == true || Config.HienThiCanhBao == true)
            {
                dgrPhieuBanHang.Columns["colLog"].Visible = true;
                dgrPhieuBanHang.Columns["colStatus"].Visible = true;
                dgrPhieuBanHang.Columns["colDateUpdate"].Visible = true;
                dgrPhieuBanHang.Columns["colLogDatetime"].Visible = true;
                for (int i = 0; i < dgrPhieuBanHang.Rows.Count; i++)
                {
                    if (dgrPhieuBanHang.Rows[i].Cells["colStatus"].Value != null && dgrPhieuBanHang.Rows[i].Cells["colStatus"].Value.ToString().Trim() != "")
                    {
                        bool check = (bool)dgrPhieuBanHang.Rows[i].Cells["colStatus"].Value;
                        if (check == true)
                        {
                            dgrPhieuBanHang.Rows[i].DefaultCellStyle.BackColor = Color.Yellow;
                        }
                    }

                }
            }


        }

        private void chkIsServices_CheckedChanged(object sender, EventArgs e)
        {
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ");
                return;
            }

            _Mytb = new Export_Dao().Export_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()), 0, (int)cboNguoiBan.SelectedValue, chkIsServices.Checked);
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

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                //LoadDanhSachHoaDon();
            }
        }

        private void dgrPhieuBanHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgrPhieuBanHang.Columns["colIsExport"].Index && e.RowIndex > -1)
            {
                if (dgrPhieuBanHang.Columns["colIsExport"].ReadOnly == false)
                {
                    int Export_ID = (int)dgrPhieuBanHang.Rows[e.RowIndex].Cells["colExport_ID"].Value;
                    int re = new Export_Dao().Export_DaXuatKho(Export_ID, Config._UserInfo.UserNameID);
                }

            }
            else if (e.ColumnIndex == dgrPhieuBanHang.Columns["colIsDaGuiTinNhan"].Index && e.RowIndex > -1)
            {
                if (dgrPhieuBanHang.Columns["colIsDaGuiTinNhan"].ReadOnly == false)
                {
                    int Export_ID = (int)dgrPhieuBanHang.Rows[e.RowIndex].Cells["colExport_ID"].Value;
                    DataTable tb = SqlHelper.ExecuteDataset(Connection.GetConnectString(), "spTinNhanZalo", Export_ID).Tables[0];

                    if ((bool)tb.Rows[0]["IsDaGuiTinNhan"] == false)
                    {
                        message obj = new message();
                        obj.phone = Common.ConvertNumberPhone(tb.Rows[0]["NumberPhone"] + "");
                        obj.template_id = tb.Rows[0]["Template"] + "";
                        obj.tracking_id = "tracking_id";
                        obj.template_data.name = tb.Rows[0]["Customer_Name"] + "";
                        obj.template_data.order_code = tb.Rows[0]["Bill_Number"] + "";
                        obj.template_data.status = tb.Rows[0]["Status"] + "";
                        obj.template_data.note = tb.Rows[0]["Note"] + "";
                        obj.template_data.cost = string.Format(Config._FormatNumber_Dynamic, (decimal)tb.Rows[0]["TotalAmount"]);
                        var re = new Config_Dao().SendMessger(obj);
                        JObject objTemp = JObject.Parse(re);
                        if ((int)objTemp["error"] == 0)
                        {
                            string sql2 = string.Format("Update TIENTIEN_QLBH_Export set IsDaGuiTinNhan={0} Where Export_ID={1}", 1, Export_ID);
                            new Export_Dao().Execute(sql2);
                            MessageBox.Show("Gửi tin nhắn thành công");

                        }
                        else
                        {
                            MessageBox.Show("Gửi tin nhắn thất bại");
                        }
                    }
                }

            }
        }

        private void btnChuyenDon_Click(object sender, EventArgs e)
        {
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                int Row = dgrPhieuBanHang.CurrentRow.Index;
                int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;
                Export_Dto objExport = new Export_Dao().Export_GetByID(Export_ID);
                DateTime DateExport = objExport.Date_Export.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.UserNameID != (int)cboNguoiBan.SelectedValue)
                {
                    MessageBox.Show("Bạn không có quyền chuyển hóa đơn này");
                    return;
                }
                frChuyenDon fr = new frChuyenDon("Bán hàng", Export_ID);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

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
                    int index = dgrPhieuBanHang.CurrentRow.Index;
                    int id = (int)dgrPhieuBanHang.Rows[index].Cells["colExport_ID"].Value;
                    dgrPhieuBanHang.Rows[index].Cells["colXeVanChuyen"].Value = tendonvivanchuyen;
                    dgrPhieuBanHang.Rows[index].Cells["colLaiXe"].Value = laixe;
                    string sql = string.Format("Update TIENTIEN_QLBH_Export Set XeVanChuyen=N'{0}',MaDonViVanChuyen=N'{1}',LaiXe=N'{2}',MaLaiXe=N'{3}' Where Export_ID={4}", tendonvivanchuyen, madonvivanchuyen, laixe, malaixe, id);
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

                int index = dgrPhieuBanHang.CurrentRow.Index;
                int id = (int)dgrPhieuBanHang.Rows[index].Cells["colExport_ID"].Value;
                dgrPhieuBanHang.Rows[index].Cells["colXeVanChuyen"].Value = "";
                dgrPhieuBanHang.Rows[index].Cells["colLaiXe"].Value = "";
                string sql = string.Format("Update TIENTIEN_QLBH_Export Set XeVanChuyen=N'{0}',MaDonViVanChuyen=N'{1}',LaiXe=N'{2}',MaLaiXe=N'{3}' Where Export_ID={4}", "", "", "", "", id);
                new Export_Dao().Execute(sql);
            }
            else
            {
                MessageBox.Show("Bạn chưa được cấp quyền vào mục này vui lòng liên hệ admin!");
            }
        }

        private void btnGuiTinNhan_Click(object sender, EventArgs e)
        {
            int check = 0;
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Nhắn tin zalo") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                if (dgrPhieuBanHang.SelectedRows.Count > 0)
                {
                    //neu chon in nhieu phieu
                    for (int i = 0; i < dgrPhieuBanHang.Rows.Count; i++)
                    {
                        if (dgrPhieuBanHang.Rows[i].Selected == true)
                        {
                            int Export_ID = (int)dgrPhieuBanHang.Rows[i].Cells["colExport_ID"].Value;
                            DataTable tb = SqlHelper.ExecuteDataset(Connection.GetConnectString(), "spTinNhanZalo", Export_ID).Tables[0];

                            if ((bool)tb.Rows[0]["IsDaGuiTinNhan"] == false)
                            {
                                message obj = new message();
                                obj.phone = Common.ConvertNumberPhone(tb.Rows[0]["NumberPhone"] + "");
                                obj.template_id = tb.Rows[0]["Template"] + "";
                                obj.tracking_id = "tracking_id";
                                obj.template_data.name = tb.Rows[0]["Customer_Name"] + "";
                                obj.template_data.order_code = tb.Rows[0]["Bill_Number"] + "";
                                obj.template_data.status = tb.Rows[0]["Status"] + "";
                                obj.template_data.note = tb.Rows[0]["Note"] + "";
                                obj.template_data.cost = string.Format(Config._FormatNumber_Dynamic, (decimal)tb.Rows[0]["TotalAmount"]);
                                var re = new Config_Dao().SendMessger(obj);
                                JObject objTemp = JObject.Parse(re);
                                if ((int)objTemp["error"] == 0)
                                {
                                    dgrPhieuBanHang.Rows[i].Cells["colIsDaGuiTinNhan"].Value = true;
                                    check = 1;
                                    string sql2 = string.Format("Update TIENTIEN_QLBH_Export set IsDaGuiTinNhan={0} Where Export_ID={1}", 1, Export_ID);
                                    new Export_Dao().Execute(sql2);
                                }
                            }
                        }
                    }
                    if (check == 1)
                    {
                        MessageBox.Show("Gửi tin nhắn thành công");
                    }
                    else
                    {
                        MessageBox.Show("Gửi không thành công");

                    }

                }
            }
            else
            {
                MessageBox.Show("Bạn chưa chọn hóa đơn cần gửi");
            }
        }

        private void btnInChiTietDanhSachHoaDon_Click(object sender, EventArgs e)
        {
            if (_Mytb.Rows.Count > 0)
            {
                var lstDetailExport = new DetailExport_Dao().DetailExport_GetByOptions((int)cbChiNhanh.SelectedValue, dtTuNgay.Value.Date, dtDenNgay.Value.Date.AddDays(1).AddMinutes(-1));
                // săp xếp in theo thứ tự chi tiết
                List<DetailDebts_Dto> lstHoaDon = new List<DetailDebts_Dto>();
                for (int i = 0; i < _Mytb.Rows.Count; i++)
                {
                    DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                    DetailDebtsItem.BillNumber = _Mytb.Rows[i]["Bill_Number"].ToString();
                    DetailDebtsItem.Descriptions = _Mytb.Rows[i]["Customer_Name"].ToString();
                    DetailDebtsItem.DateBill = Convert.ToDateTime(_Mytb.Rows[i]["Date_Export"].ToString());
                    DetailDebtsItem.Notes = _Mytb.Rows[i]["Notes"].ToString();
                    DetailDebtsItem.TotalAmount = decimal.Parse(_Mytb.Rows[i]["TotalAmount"].ToString());
                    DetailDebtsItem.ID = (int)_Mytb.Rows[i]["Export_ID"];
                    lstHoaDon.Add(DetailDebtsItem);
                    // in chi tiet thanh phan hoa don 
                    var query = from item in lstDetailExport where item.Export_ID == (int)_Mytb.Rows[i]["Export_ID"] select item;
                    List<DetailExport_Dto> lstItem = query.ToList<DetailExport_Dto>();
                    for (int j = 0; j < lstItem.Count; j++)
                    {
                        DetailDebts_Dto DetailDebtsItem2 = new DetailDebts_Dto();
                        DetailDebtsItem2.Descriptions = lstItem[j].Product_Name;
                        DetailDebtsItem2.Quantity = lstItem[j].Quantity;
                        DetailDebtsItem2.Price = lstItem[j].Price_Export;
                        DetailDebtsItem2.Discount = lstItem[j].Discount;
                        DetailDebtsItem2.TotalAmount = DetailDebtsItem2.Quantity * DetailDebtsItem2.Price - (DetailDebtsItem2.Quantity * DetailDebtsItem2.Price) * DetailDebtsItem2.Discount / 100;
                        lstHoaDon.Add(DetailDebtsItem2);
                    }

                }
                rptxDanhSachChiTietHoaDon rpt = new rptxDanhSachChiTietHoaDon();
                frView fr = new frView(rpt, lstHoaDon);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Không có hóa đơn nào trong danh sách");
                return;
            }
        }
    }
}