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
    public partial class frDanhSachPhieuChi : Form 
    {
        public frDanhSachPhieuChi()
        {
            InitializeComponent();
        }
        DataTable Mytb = null;
        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                Mytb = new PaymentBill_Dao().PaymentBill_ReportByProvider(Common.ChuanHoaTen(txtTenKhachHang.Text.Trim()));
                if (Mytb.Rows.Count>0)
                {
                    dgrPhieuChi.AutoGenerateColumns = false;
                    dgrPhieuChi.DataSource = Mytb;
                }
                else 
                {
                    dgrPhieuChi.DataSource = null;
                    MessageBox.Show("Thông tin bạn cần tìm không có");
                }

            }

        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            Load_DanhSachPhieuChi();         
        }

        private void frHoaDonBanHang_Load(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin == true || Config._UserInfo.Permission.Contains("Xác nhận chi") == true)
            {
                 dgrPhieuChi.Columns["colIsAccept"].ReadOnly = false;
            }
            cbTinhTrangPhieuThu.DisplayMember = "TinhTrang";
            cbTinhTrangPhieuThu.ValueMember = "ID";
            List<object> lst = new List<object>();
            lst.Add(new { TinhTrang = "-----", ID = 3 });
            lst.Add(new { TinhTrang = "Đã duyệt", ID = 1 });
            lst.Add(new { TinhTrang = "Chưa duyệt", ID = 0 });
            cbTinhTrangPhieuThu.DataSource = lst;
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            Load_DanhMuc();
            Load_DanhSachPhieuChi();    
        }
        public void Load_DanhSachPhieuChi()
        {
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {               
                return;
            }
            Mytb = new PaymentBill_Dao().PaymentBill_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"),(int)cbTinhTrangPhieuThu.SelectedValue,(int)cbChiNhanh.SelectedValue,(int)cboHinhThucThanhToan.SelectedValue,(int)cbNganHang.SelectedValue,cboSoTaiKhoan.SelectedValue.ToString().Trim());
            if (Mytb.Rows.Count > 0)
            {
                dgrPhieuChi.AutoGenerateColumns = false;
                dgrPhieuChi.DataSource = Mytb;
            }
            else
            {
                dgrPhieuChi.DataSource = null;

            }
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_HinhThucThanhToan();
            Load_NganHang();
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
            cbNganHang.DisplayMember = "ListName";
            cbNganHang.ValueMember = "ID";
            DataTable tbNganHang = new List_Dao().List_GetByTypeName("Tên ngân hàng");
            DataRow row = tbNganHang.NewRow();
            row["ID"] = 0;
            row["ListName"] = "-----";
            tbNganHang.Rows.InsertAt(row, 0);
            cbNganHang.DataSource = tbNganHang;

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
        private void Load_TinhTrang()
        {
            cbTinhTrangPhieuThu.DisplayMember = "TinhTrang";
            cbTinhTrangPhieuThu.ValueMember = "ID";
            List<object> lst = new List<object>();
            lst.Add(new { TinhTrang = "-----", ID = 3 });
            lst.Add(new { TinhTrang = "Đã duyệt", ID = 1 });
            lst.Add(new { TinhTrang = "Chưa duyệt", ID = 0 });
            cbTinhTrangPhieuThu.DataSource = lst;          
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrPhieuChi.Rows.Count > 0)
            {
                int Row = dgrPhieuChi.CurrentRow.Index;
                int Payment_ID = (int)dgrPhieuChi.Rows[Row].Cells["colPaymentBill_ID"].Value;               
                if (Payment_ID >0)
                {
                    rptxPhieuChi rpt = new rptxPhieuChi(Payment_ID);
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
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi tiền nhập hàng") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn chắc muốn xóa phiếu thu này không,", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrPhieuChi.Rows.Count > 0)
            {
                int Row = dgrPhieuChi.CurrentRow.Index;
                int PaymentBill_ID = (int)dgrPhieuChi.Rows[Row].Cells["colPaymentBill_ID"].Value;
                int Status = new PaymentBill_Dao().PaymentBill_Delete(PaymentBill_ID);
                if (Status >0)
                {
                    dgrPhieuChi.Rows.RemoveAt(Row);
                }
               
            }
          
        }

        private void btnPhieuXuatKho_Click(object sender, EventArgs e)
        {
            if (dgrPhieuChi.Rows.Count > 0)
            {
                int Row = dgrPhieuChi.CurrentRow.Index;
                int PaymentBill_ID = (int)dgrPhieuChi.Rows[Row].Cells["colImport_ID"].Value;
                DataTable MyTb = new Export_Dao().Export_GetBillByID(PaymentBill_ID);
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
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi tiền nhập hàng") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            frPhieuChi fr = new  frPhieuChi(1);           
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.MySender_PaymentBill = Load_DanhSachPhieuChi;
            fr.ShowDialog();
         

        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgrPhieuChi.Rows.Count > 0)
            {
                int Row = dgrPhieuChi.CurrentRow.Index;
                int Receipt_ID = (int)dgrPhieuChi.Rows[Row].Cells["colPaymentBill_ID"].Value;
                PaymentBill_Dto objExport = new  PaymentBill_Dao().PaymentBill_GetByID(Receipt_ID);
                DateTime DateExport = objExport.Date_PaymentBill.Date.AddDays(Config.DateEdit);
                var result = DateTime.Compare(Config.DateNow.Date, DateExport);
                if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi tiền nhập hàng") != true)
                {
                    MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                    return;
                }
                if (Config._UserInfo.IsAdmin != true && objExport.IsAccept == true)
                {
                    MessageBox.Show("Hóa đơn đã xác nhận, vui lòng liên hệ Admin");
                    return;
                }
                if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
                {
                    MessageBox.Show("Hóa đơn đã quá hạn sửa vui lòng liên hệ người quản lý");
                    return;
                }

                frPhieuChi  fr = new frPhieuChi(2, Receipt_ID);
                fr.MySender_PaymentBill = Load_TinhTrang;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }

        }

        private void btnInDanhSachPhieuChi_Click(object sender, EventArgs e)
        {
            if (dgrPhieuChi.Rows.Count > 0)
            {
                rptxDanhSachPhieuChiNCC rpt = new rptxDanhSachPhieuChiNCC();
                frView fr = new frView(rpt,Mytb);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Chưa có phiếu bán hàng nào");
            }

        }

        private void dgrPhieuChi_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgrPhieuChi.Columns["colIsAccept"].Index && e.RowIndex > -1)
            {
                if (dgrPhieuChi.Columns["colIsAccept"].ReadOnly == false)
                {
                    int Payment_ID = (int)dgrPhieuChi.Rows[e.RowIndex].Cells["colPaymentBill_ID"].Value;
                    PaymentBill_Dto objPayment = new PaymentBill_Dao().PaymentBill_GetByID(Payment_ID);
                    objPayment.IsAccept = !objPayment.IsAccept;
                    new PaymentBill_Dao().PaymentBill_Update(objPayment);
                }
            }          

        }

        private void cbTinhTrangPhieuThu_SelectedIndexChanged(object sender, EventArgs e)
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
