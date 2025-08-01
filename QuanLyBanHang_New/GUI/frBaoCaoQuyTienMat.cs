using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Business;
using Dto;
using DataAcess;

namespace QuanLyBanHang_New
{
    public partial class frBaoCaoQuyTienMat : DevComponents.DotNetBar.Office2007Form
    {
        List<BaoCaoQuyTienMat> lstCash = new List<BaoCaoQuyTienMat>();
        public frBaoCaoQuyTienMat()
        {
            InitializeComponent();
        }

        private void frBaoCaoTongHop_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
        
        }
        public void CauHinh()
        {

        }
        private void Load_HinhThucTT()
        {
            List<List_Dto>  lst = new List_Dao().List_GetByTypeList_ID(95, true, "", 0, true);
            List_Dto obj = new List_Dto();
            obj.ID = 0;
            obj.ListName = "-----";
            lst.Insert(0, obj);
            cboHinhThucTT.ValueMember = "ID";
            cboHinhThucTT.DisplayMember = "ListName";
            cboHinhThucTT.DataSource = lst;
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
        public void Load_DanhMuc()
        {
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            Load_HinhThucTT();
            LoadSoTaiKhoan();
        }    

        private void btnXem_Click_1(object sender, EventArgs e)
        {
          
        }

        private void btnIn_Click_1(object sender, EventArgs e)
        {           
            if (Common.CheckErrordate(dtTuNgay.Value) == false)
            {
                MessageBox.Show("Ngày bắt đầu không hợp lệ");
                dtTuNgay.Focus();
                return;
            }
            if (Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Ngày kết thúc không hợp lệ");
                dtDenNgay.Focus();
                return;
            }

            DateTime FromDate = Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA");
            DateTime ToDate = Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH");
            string LoaiSo = "SỔ QUỸ";
            string HinhThucThanhToan = cboHinhThucTT.Text;
            if (HinhThucThanhToan.ToLower().Contains("tiền mặt"))
            {
                LoaiSo = "SỔ QUỸ TIỀN MẶT";
            }
            else if (HinhThucThanhToan.ToLower().Contains("ngân hàng"))
            {
                LoaiSo = "SỔ QUỸ NGÂN HÀNG";
            }
            string taikhoan = cboSoTaiKhoan.SelectedValue.ToString();
            if (!string.IsNullOrWhiteSpace(taikhoan))
            {
                taikhoan = cboSoTaiKhoan.Text;
            }
            lstCash = new CashFund_Dao().BaoCaoQuyTienMat(FromDate, ToDate,(int)cboHinhThucTT.SelectedValue,cboSoTaiKhoan.SelectedValue.ToString().Trim());
            if (lstCash.Count > 0)
            {
                rptxBaoCaoQuyTienMat rpt = new rptxBaoCaoQuyTienMat(dtTuNgay.Text, dtDenNgay.Text,"-----", "-----", "-----",LoaiSo,taikhoan);
                frView fr = new frView(rpt, lstCash);
                fr.Show();              
            }
            else
            {
                MessageBox.Show("Danh sách rỗng");
            }

        }

        private void dgrBaoCaoTongHop_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            

        }

        private void cboHinhThucTT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHinhThucTT.SelectedValue != null && cboHinhThucTT.SelectedIndex > -1 && cboHinhThucTT.SelectedValue.ToString() != "")
            {
                if (cboHinhThucTT.SelectedValue.ToString() != "347")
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
