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
    public partial class frBaoCaoNhapXuatTon : DevComponents.DotNetBar.Office2007Form
    {
        List<SynthesisReport_Dto> listSynthesisReport = new List<SynthesisReport_Dto>();
        public frBaoCaoNhapXuatTon()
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
        public void Load_DanhMuc()
        {
            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            LoadChiNhanh();
            // Load_NhomHang();         
            Load_KhoHang();
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }

        public void Load_KhoHang()
        {
            DataTable Mytb = new Warehouse_Dao().Warehouse_GetAll();
            DataRow Row = Mytb.NewRow();
            Row["Warehouse_Name"] = "-----";
            Row["Warehouse_ID"] = "0";
            Mytb.Rows.InsertAt(Row, 0);
            cboKhoHang.DisplayMember = "Warehouse_Name";
            cboKhoHang.ValueMember = "Warehouse_ID";
            cboKhoHang.DataSource = Mytb;
        }
        public void Load_NhomHang()
        {
            List<List_Dto> MyList = new List_Dao().List_GetByTypeList_ID(93, true, "", (int)cbChiNhanh.SelectedValue);
            List_Dto ListItem = new List_Dto();
            ListItem.ID = 0;
            ListItem.ListName = "-----";
            MyList.Insert(0, ListItem);
            cboNhomHang.DisplayMember = "ListName";
            cboNhomHang.ValueMember = "ID";
            cboNhomHang.DataSource = MyList;
        }


        private void btnXem_Click_1(object sender, EventArgs e)
        {
            txtTongTienNhap.Clear();
            txtTongTienTraHang.Clear();
            txtTongTienXuat.Clear();
            txtDoanhThu.Clear();
            dgrBaoCaoTongHop.AutoGenerateColumns = false;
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
            DateTime DateBegin = (FromDate.Subtract(new TimeSpan(1, 0, 0, 0))).Add(new TimeSpan(23, 59, 59));
            listSynthesisReport = new SynthesisReport_Dao().SynthesisReport(int.Parse(cboNhomHang.SelectedValue.ToString()), int.Parse(cboMatHang.SelectedValue.ToString()), FromDate, ToDate, DateBegin, int.Parse(cboKhoHang.SelectedValue.ToString()), 0, chkIsServices.Checked, (int)cbChiNhanh.SelectedValue, chkTonKhoThuc.Checked, txtMaHang.Text.Trim());
            if (listSynthesisReport != null && listSynthesisReport.Count > 0)
            {
                foreach (var obj in listSynthesisReport)
                {
                    obj.Import = obj.TotalImport + obj.TotalReturnWarehouse;
                    obj.Export = obj.TotalExport + obj.TotalReturnProvider;
                    obj.Inventories = obj.TotalInventories;
                    obj.InventoriesBegin = obj.TotalInventoriesBegin;
                    obj.MoneyExport = obj.CostPrice * obj.Export;
                    obj.MoneyImport = obj.CostPrice * obj.Import;
                    obj.MoneyInventories = obj.CostPrice * obj.TotalInventories;
                    obj.MoneyInventoriesBegin = obj.CostPrice * obj.TotalInventoriesBegin;
                }

            }

            dgrBaoCaoTongHop.DataSource = listSynthesisReport;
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
            txtTongTienNhap.Clear();
            txtTongTienTraHang.Clear();
            txtTongTienXuat.Clear();
            txtDoanhThu.Clear();
            dgrBaoCaoTongHop.AutoGenerateColumns = false;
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

            if (listSynthesisReport.Count > 0)
            {
                rptxNhapXuatTon rpt = new rptxNhapXuatTon(dtTuNgay.Text, dtDenNgay.Text, cboKhoHang.Text, cboNhomHang.Text, cboMatHang.Text);
                frView fr = new frView(rpt, listSynthesisReport);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Danh sách rỗng");
            }

        }
        public void Load_MatHang()
        {
            int nhomhang = 0;
            if (cboNhomHang.SelectedValue != null && cboNhomHang.SelectedValue.ToString().Trim() != "")
            {
                nhomhang = (int)cboNhomHang.SelectedValue;
            }
            DataTable Mytb = new Product_Dao().Product_GetByGroupID(nhomhang, 0, 0, (int)cbChiNhanh.SelectedValue);
            DataRow row = Mytb.NewRow();
            row["Product_ID"] = "0";
            row["Product_Name"] = "-----";
            Mytb.Rows.InsertAt(row, 0);
            cboMatHang.DisplayMember = "Product_Name";
            cboMatHang.ValueMember = "Product_ID";
            cboMatHang.DataSource = Mytb;
        }
        private void cboNhomHang_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboNhomHang.SelectedValue != null && cboNhomHang.SelectedValue.ToString().Trim() != "")
            {
                Load_MatHang();
            }
        }
        private void ctmenuChiTietNhap(object sender, EventArgs e)
        {

            if (dgrBaoCaoTongHop.Rows.Count > 0)
            {
                int Row = dgrBaoCaoTongHop.CurrentRow.Index;
                int ProductID = int.Parse(dgrBaoCaoTongHop.Rows[Row].Cells["colProductID"].Value.ToString());
                string ProductName = dgrBaoCaoTongHop.Rows[Row].Cells["colProduct_Name"].Value.ToString();
                DataTable MyTb = new SynthesisReport_Dao().DetailProdutImport(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboKhoHang.SelectedValue.ToString()), ProductID, chkTonKhoThuc.Checked);
                if (MyTb.Rows.Count > 0)
                {
                    rptxBaoCaoTongHopChiTiet rpt = new rptxBaoCaoTongHopChiTiet(dtTuNgay.Text, dtDenNgay.Text, cboKhoHang.Text, "----", ProductName, "BÁO CÁO NHẬP HÀNG");
                    frView fr = new frView(rpt, MyTb);
                    fr.Show();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy chi tiết mặt hàng");
                }


            }

        }

        private void ctmenuChiTietXuatHang_Click(object sender, EventArgs e)
        {
            if (dgrBaoCaoTongHop.Rows.Count > 0)
            {
                int Row = dgrBaoCaoTongHop.CurrentRow.Index;
                int ProductID = int.Parse(dgrBaoCaoTongHop.Rows[Row].Cells["colProductID"].Value.ToString());
                string ProductName = dgrBaoCaoTongHop.Rows[Row].Cells["colProduct_Name"].Value.ToString();
                DataTable MyTb = new SynthesisReport_Dao().DetailProdutExport(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboKhoHang.SelectedValue.ToString()), ProductID, 0, chkTonKhoThuc.Checked);
                if (MyTb.Rows.Count > 0)
                {
                    rptxBaoCaoTongHopChiTiet rpt = new rptxBaoCaoTongHopChiTiet(dtTuNgay.Text, dtDenNgay.Text, cboKhoHang.Text, "----", ProductName, "BÁO CÁO XUẤT HÀNG");
                    frView fr = new frView(rpt, MyTb);
                    fr.Show();

                }
                else
                {
                    MessageBox.Show("Không tìm thấy chi tiết mặt hàng");
                }
            }

        }

        private void ctmenuChiTietTraHang_Click(object sender, EventArgs e)
        {
            if (dgrBaoCaoTongHop.Rows.Count > 0)
            {
                int Row = dgrBaoCaoTongHop.CurrentRow.Index;
                int ProductID = int.Parse(dgrBaoCaoTongHop.Rows[Row].Cells["colProductID"].Value.ToString());
                string ProductName = dgrBaoCaoTongHop.Rows[Row].Cells["colProduct_Name"].Value.ToString();
                DataTable MyTb = new DetailReturnWarehouse_Dao().DetailReturnWarehouse_Report(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboKhoHang.SelectedValue.ToString()), ProductID, 0);
                if (MyTb.Rows.Count > 0)
                {
                    rptxBaoCaoTongHopChiTiet rpt = new rptxBaoCaoTongHopChiTiet(dtTuNgay.Text, dtDenNgay.Text, cboKhoHang.Text, "----", ProductName, "BÁO CÁO TRẢ HÀNG");
                    frView fr = new frView(rpt, MyTb);
                    fr.Show();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy chi tiết mặt hàng");
                }
            }

        }

        private void ctmenuChiTietTraNhaCungCap_Click(object sender, EventArgs e)
        {
            if (dgrBaoCaoTongHop.Rows.Count > 0)
            {
                int Row = dgrBaoCaoTongHop.CurrentRow.Index;
                int ProductID = int.Parse(dgrBaoCaoTongHop.Rows[Row].Cells["colProductID"].Value.ToString());
                string ProductName = dgrBaoCaoTongHop.Rows[Row].Cells["colProduct_Name"].Value.ToString();
                DataTable MyTb = new DetailReturnProvider_Dao().DetailReturnProvider_Report(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboKhoHang.SelectedValue.ToString()), ProductID, 0);
                if (MyTb.Rows.Count > 0)
                {
                    rptxBaoCaoTongHopChiTiet rpt = new rptxBaoCaoTongHopChiTiet(dtTuNgay.Text, dtDenNgay.Text, cboKhoHang.Text, "----", ProductName, "BÁO CÁO TRẢ HÀNG NHÀ CUNG CẤP");
                    frView fr = new frView(rpt, MyTb);
                    fr.Show();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy chi tiết mặt hàng");
                }
            }

        }

        private void dgrBaoCaoTongHop_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                //Load_KhachHang();
                Load_NhomHang();
            }
        }
    }
}
