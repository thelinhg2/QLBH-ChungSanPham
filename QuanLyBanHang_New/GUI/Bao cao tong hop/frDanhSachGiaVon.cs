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
using System.Data.SqlClient;
using Business;

namespace QuanLyBanHang_New
{
    public partial class frDanhSachGiaVon : DevComponents.DotNetBar.Office2007Form
    {
        List<CostPrice_Dto> _lstGiaVon = new List<CostPrice_Dto>();
        public frDanhSachGiaVon()
        {
            InitializeComponent();
        }
        private void Load_DanhMuc()
        {
            LoadThang();
            LoadNam();
        }
        public void LoadThang()
        {
            List<object> lst = new List<object>();
            for (int i = 1; i < 13; i++)
            {
                lst.Add(new { Name = "Tháng " + i, ID = i });
            }
            cbThang.DisplayMember = "Name";
            cbThang.ValueMember = "ID";
            cbThang.DataSource = lst;
        }
        public void LoadNam()
        {
            DataTable mytb = new List_Dao().List_GetByTypeName("Năm công nợ");
            cbNam.DisplayMember = "ListName";
            cbNam.ValueMember = "ListName";
            cbNam.DataSource = mytb;
        }
        private void Load_GiaVon()
        {
            dgrGiaVon.AutoGenerateColumns = false;
            dgrGiaVon.DataSource = new CostPrice_Dao().GetCostPrice((int)cbThang.SelectedValue, int.Parse(cbNam.SelectedValue.ToString()), Config.ChiNhanhID);
        }
        private void frDanhSachKho_Load(object sender, EventArgs e)
        {
            Load_DanhMuc();
        }

        private void btnTinhGiaVon_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn có chắc chắn muốn tính giá vốn không, việc tính giá vốn sẽ cập nhật lại giá vốn tháng đang chọn,", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            DateTime dtTuNgay = new DateTime(int.Parse(cbNam.SelectedValue.ToString()), (int)cbThang.SelectedValue, 1);
            DateTime dtDenNgay = dtTuNgay.AddMonths(1).AddMinutes(-1);
            DateTime DateBegin = (dtTuNgay.Subtract(new TimeSpan(1, 0, 0, 0))).Add(new TimeSpan(23, 59, 59));
            List<SynthesisReport_Dto> lstPhatSinhTrongKy = new SynthesisReport_Dao().SynthesisReport(0, 0, dtTuNgay, dtDenNgay, DateBegin, 0, 0, false, Config.ChiNhanhID);
            DateTime dtDauKy = dtTuNgay.AddMonths(-1);
            List<CostPrice_Dto> lstDauKy = new CostPrice_Dao().GetCostPrice(dtDauKy.Month, dtDauKy.Year, Config.ChiNhanhID);
            Dictionary<int, CostPrice_Dto> dictCostPrice = lstDauKy.ToDictionary(p => p.ProductID, p => p);
            new CostPrice_Dao().DeleteCostPrice((int)cbThang.SelectedValue, int.Parse(cbNam.SelectedValue.ToString()), Config.ChiNhanhID);
            for (var i = 0; i < lstPhatSinhTrongKy.Count; i++)
            {
                decimal giaVonTrongKy = 0;
                decimal phatSinhTrongKy = lstPhatSinhTrongKy[i].TotalImport;
                if (phatSinhTrongKy < 1)
                {
                    phatSinhTrongKy = 1;
                }
                giaVonTrongKy = lstPhatSinhTrongKy[i].TotalMoneyImport / phatSinhTrongKy;
                CostPrice_Dto obj = new CostPrice_Dto();
                obj.Month = dtTuNgay.Month;
                obj.Year = dtTuNgay.Year;
                obj.ChiNhanhID = Config.ChiNhanhID;
                obj.Inventory = lstPhatSinhTrongKy[i].TotalInventories;
                obj.CostPrice = giaVonTrongKy;
                obj.ProductID = lstPhatSinhTrongKy[i].Product_ID;
                obj.Barcode = lstPhatSinhTrongKy[i].Barcode;
                obj.StaffID = Config._UserInfo.UserNameID;
                if (lstDauKy.Count > 0 && dictCostPrice.ContainsKey(obj.ProductID))
                {
                    decimal SoLuong = (lstPhatSinhTrongKy[i].TotalImport + dictCostPrice[obj.ProductID].Inventory);
                    if (SoLuong == 0)
                    {
                        SoLuong = 1;
                    }
                    obj.CostPrice = ((giaVonTrongKy * lstPhatSinhTrongKy[i].TotalImport) + (dictCostPrice[obj.ProductID].Inventory * dictCostPrice[obj.ProductID].CostPrice)) / SoLuong;
                }
                new CostPrice_Dao().Insert(obj);
            }
            Load_GiaVon();

        }
        private void btnXem_Click(object sender, EventArgs e)
        {
            Load_GiaVon();
        }

        private void dgrGiaVon_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == dgrGiaVon.Columns["colCostPrice"].Index && e.RowIndex > -1)
                {
                    int ID = (int)dgrGiaVon.Rows[e.RowIndex].Cells["colID"].Value;
                    CostPrice_Dto obj = new CostPrice_Dao().GetByID(ID);
                    obj.CostPrice = (decimal)dgrGiaVon.Rows[e.RowIndex].Cells["colCostPrice"].Value;
                    obj.StaffID = Config._UserInfo.UserNameID;
                    new CostPrice_Dao().Update(obj);
                    dgrGiaVon.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Green;
                }
                if (e.ColumnIndex == dgrGiaVon.Columns["colInventory"].Index && e.RowIndex > -1)
                {
                    int ID = (int)dgrGiaVon.Rows[e.RowIndex].Cells["colID"].Value;
                    CostPrice_Dto obj = new CostPrice_Dao().GetByID(ID);
                    obj.Inventory = (decimal)dgrGiaVon.Rows[e.RowIndex].Cells["colInventory"].Value;
                    obj.StaffID = Config._UserInfo.UserNameID;
                    new CostPrice_Dao().Update(obj);
                    dgrGiaVon.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Green;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dữ liệu nhập vào không hợp lệ");
            }

        }


    }
}
