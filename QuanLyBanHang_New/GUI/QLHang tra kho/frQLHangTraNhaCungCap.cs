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
    public partial class frQLHangTraNhaCungCap :Form 
    {
        public frQLHangTraNhaCungCap()
        {
            InitializeComponent();
        }

        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                DataTable Mytb = new ReturnProvider_Dao().ReturnProvider_ReportByProvider(Common.ChuanHoaTen( txtTenKhachHang.Text.Trim()));
                if (Mytb.Rows.Count>0)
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

        private void frHoaDonBanHang_Load(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Quản lý xe") == true)
            {
               // mnXoaXe.Visible = true;
                //mnChonXe.Visible = true;
            }
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            Load_DanhMuc();
            Load_DanhSachHoaDon();
          
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_HinhThucThanhToan();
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
            MyList.Insert(0,MyListItem);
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
                            int Import_ID = (int)dgrPhieuTraHang.Rows[i].Cells["colReturnProvider_ID"].Value;
                            DataTable MyTb = new ReturnProvider_Dao().ReturnProvider_GetBillByID(Import_ID);
                            if (MyTb.Rows.Count > 0)
                            {
                                rptxPhieuTraHangNCC rpt = new rptxPhieuTraHangNCC();
                                frView fr = new frView(rpt, MyTb,true);                            
                            }
 
                        }
 
                    }
                }
                else
                {
                    int Row = dgrPhieuTraHang.CurrentRow.Index;
                    int Import_ID = (int)dgrPhieuTraHang.Rows[Row].Cells["colReturnProvider_ID"].Value;
                    DataTable MyTb = new ReturnProvider_Dao().ReturnProvider_GetBillByID(Import_ID);
                    if (MyTb.Rows.Count > 0)
                    {
                        rptxPhieuTraHangNCC rpt = new rptxPhieuTraHangNCC();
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
                    int Import_ID = (int)dgrPhieuTraHang.Rows[Row].Cells["colReturnProvider_ID"].Value;
                    // kiem tra xem nguoi nay co quyen quan ly kho nay khong
                     ReturnProvider_Dto   MyItem = new ReturnProvider_Dao().ReturnProvider_GetByID(Import_ID);
                     // kiem tra hoa do da qua han xoa chua                               
                     DateTime DateExport = MyItem.Date_ReturnProvider.Date.AddDays(Config.DateEdit);
                     var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                     if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                     {
                         MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                         return;
                     }

                     if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Hàng trả nhà cung cấp") != true)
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
                    int Status = new ReturnProvider_Dao().ReturnProvider_Delete(Import_ID);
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
                int ReturnProvider_ID = (int)dgrPhieuTraHang.Rows[Row].Cells["colReturnProvider_ID"].Value;
                ReturnProvider_Dto objExport = new  ReturnProvider_Dao().ReturnProvider_GetByID(ReturnProvider_ID);
                DateTime DateExport = objExport.Date_ReturnProvider.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Hàng trả nhà cung cấp") != true)
                {
                    MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                    return;
                }
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }
                frHangTraNhaCungCap fr = new frHangTraNhaCungCap(ReturnProvider_ID, 2);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }

        }
        public void Load_DanhSachHoaDon()
        {
             if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ");
                return;

            }      
            DataTable Mytb = new ReturnProvider_Dao().ReturnProvider_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()),(int)cbChiNhanh.SelectedValue);
            if (Mytb.Rows.Count > 0)
            {
                dgrPhieuTraHang.AutoGenerateColumns = false;
                dgrPhieuTraHang.DataSource = Mytb;
            }
            else
            {
                dgrPhieuTraHang.DataSource = null;            
            }
        }

        private void mnChonXe_Click(object sender, EventArgs e)
        {
            //if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Quản lý xe") == true)
            //{
            //    frXeVanChuyen fr = new frXeVanChuyen();
            //    fr.ShowDialog();
            //    List<string> lstMaVanChuyen = new List<string>();
            //    List<string> lstDonViVanChuyen = new List<string>();
            //    List<string> lstLaiXe = new List<string>();
            //    List<string> lstMaLaiXe = new List<string>();
            //    if (Config.lstDonViVanChuyen != null && Config.lstDonViVanChuyen.Count > 0)
            //    {
            //        foreach (var obj in Config.lstDonViVanChuyen)
            //        {
            //            lstMaVanChuyen.Add(obj.Code);
            //            lstDonViVanChuyen.Add(obj.ListName);
            //        }
            //        foreach (var obj2 in Config.lstLaiXe)
            //        {
            //            lstLaiXe.Add(obj2.ListName);
            //            lstMaLaiXe.Add(obj2.Code);
            //        }
            //        string tendonvivanchuyen = string.Join(",", lstDonViVanChuyen);
            //        string madonvivanchuyen = string.Join(",", lstMaVanChuyen);
            //        string laixe = string.Join(",", lstLaiXe);
            //        string malaixe = string.Join(",", lstMaLaiXe);
            //        int index =  dgrPhieuTraHang.CurrentRow.Index;
            //        int id = (int)dgrPhieuTraHang.Rows[index].Cells["colExport_ID"].Value;
            //        dgrPhieuTraHang.Rows[index].Cells["colXeVanChuyen"].Value = tendonvivanchuyen;
            //        dgrPhieuTraHang.Rows[index].Cells["colLaiXe"].Value = laixe;
            //        string sql = string.Format("Update TIENTIEN_QLBH_ReturnWarehouse Set XeVanChuyen=N'{0}',MaDonViVanChuyen=N'{1}',LaiXe=N'{2}',MaLaiXe=N'{3}' Where ReturnWarehouse_ID={4}", tendonvivanchuyen, madonvivanchuyen, laixe, malaixe, id);
            //        new Export_Dao().Execute(sql);
            //        Config.lstDonViVanChuyen = null;
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Bạn chưa được cấp quyền vào mục này vui lòng liên hệ admin!");

            //}
        }

        private void mnXoaXe_Click(object sender, EventArgs e)
        {
            //if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Quản lý xe") == true)
            //{
            //    DialogResult dialog;
            //    dialog = MessageBox.Show("Bạn có chắc muốn xóa thông tin xe vận chuyển?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            //    if (dialog == DialogResult.No)
            //        return;

            //    int index = dgrPhieuTraHang.CurrentRow.Index;
            //    int id = (int)dgrPhieuTraHang.Rows[index].Cells["colExport_ID"].Value;
            //    dgrPhieuTraHang.Rows[index].Cells["colXeVanChuyen"].Value = "";
            //    dgrPhieuTraHang.Rows[index].Cells["colLaiXe"].Value = "";
            //    string sql = string.Format("Update TIENTIEN_QLBH_ReturnWarehouse Set XeVanChuyen=N'{0}',MaDonViVanChuyen=N'{1}',LaiXe=N'{2}',MaLaiXe=N'{3}' Where ReturnWarehouse_ID={4}", "", "", "", "", id);
            //    new Export_Dao().Execute(sql);
            //}
            //else
            //{
            //    MessageBox.Show("Bạn chưa được cấp quyền vào mục này vui lòng liên hệ admin!");
            //}
        }
       

    
    }
}
