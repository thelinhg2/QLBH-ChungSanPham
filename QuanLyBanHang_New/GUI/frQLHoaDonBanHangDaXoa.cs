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
    public partial class frQLHoaDonBanHangDaXoa :DevComponents.DotNetBar.Office2007RibbonForm 
    {
        public frQLHoaDonBanHangDaXoa()
        {
            InitializeComponent();
        }

        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (txtTenKhachHang.Text.Trim() != "")
            {
                DataTable Mytb = new Export_Dao().Export_ReportByCustomer(Common.ChuanHoaTen(txtTenKhachHang.Text));
              
                if (Mytb.Rows.Count>0)
                {
                    dgrPhieuBanHang.AutoGenerateColumns = false;
                    dgrPhieuBanHang.DataSource = Mytb;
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
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ");
                return;

            }

            DataTable Mytb = new Export_Dao().Export_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()),0,-1,true,false);
            if (Mytb.Rows.Count > 0)
            {
                dgrPhieuBanHang.AutoGenerateColumns = false;
                dgrPhieuBanHang.DataSource = Mytb;
            }
            else
            {
                dgrPhieuBanHang.DataSource = null;
               
            }
         
        }

        private void frHoaDonBanHang_Load(object sender, EventArgs e)
        {

            dtTuNgay.Value = Config.DateNow;
            dtDenNgay.Value = Config.DateNow;
            Load_DanhMuc();
          
        }
        private void Load_DanhMuc()
        {
            Load_HinhThucThanhToan();
        }
        /*
        private void Load_Kho()
        {            
            cboHinhThucThanhToan.DisplayMember = "Warehouse_Name";
            cboHinhThucThanhToan.ValueMember = "Warehouse_ID";
            DataTable  Row = new Warehouse_Dao().Warehouse_GetAll();
            DataRow MyListItem = Row.NewRow();
            MyListItem["Warehouse_ID"]= 0;
            MyListItem["Warehouse_Name"] = "-----";
            Row.Rows.InsertAt(MyListItem, 0);
            cboHinhThucThanhToan.DataSource = Row; 
        }
          */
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
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                if (dgrPhieuBanHang.SelectedRows.Count > 1)
                {
                    // neu chon in nhieu phieu
                    for (int i = 0; i < dgrPhieuBanHang.Rows.Count; i++)
                        if (dgrPhieuBanHang.Rows[i].Selected == true)
                        {
                            int Export_ID = (int)dgrPhieuBanHang.Rows[i].Cells["colExport_ID"].Value;
                            DataTable MyTb = new Export_Dao().Export_GetBillByID(Export_ID,true);
                            if (MyTb.Rows.Count > 0)
                            {
                                rptxPhieuBanLe rpt = new rptxPhieuBanLe();
                                frView fr = new frView(rpt, MyTb, true);
                            }
                        }
                }
                else
                {
                    int Row = dgrPhieuBanHang.CurrentRow.Index;
                    int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;
                    DataTable MyTb = new Export_Dao().Export_GetBillByID(Export_ID,true);
                    if (MyTb.Rows.Count > 0)
                    {
                        rptxPhieuBanLe rpt = new rptxPhieuBanLe();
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

        private void btnXoaVinhVien_Click(object sender, EventArgs e)
        {          
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn chắc muốn xóa hóa đơn này không,", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrPhieuBanHang.Rows.Count > 0)
            {               
                    int Row = dgrPhieuBanHang.CurrentRow.Index;
                    int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;
                    // kiem tra xem nguoi nay co quyen quan ly kho nay khong
                    Export_Dto MyItem = new Export_Dao().Export_GetByID(Export_ID,true);
                    if (MyItem.Staff_ID != Config._UserInfo.UserNameID && Config._UserInfo.IsAdmin != true)
                    {
                        MessageBox.Show("Bạn không có quyền xóa hóa đơn này");
                        return;
                    }
                    MyItem.IsDeleteByAdmin = true;
                    MyItem.DateUpdate = DateTime.Now;
                    int Status = new Export_Dao().Export_Update(MyItem);             
                    if (Status >0)
                    {
                        dgrPhieuBanHang.Rows.RemoveAt(Row);
                    }             
               
            }
          
        }

        private void btnKhoiPhuc_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bạn chắc muốn khôi phục hóa đơn này,", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
                return;
            if (dgrPhieuBanHang.Rows.Count > 0)
            {
                int Row = dgrPhieuBanHang.CurrentRow.Index;
                int Export_ID = (int)dgrPhieuBanHang.Rows[Row].Cells["colExport_ID"].Value;
                int Status = new Export_Dao().Export_Restore(Export_ID);
                DataTable Mytb = new Export_Dao().Export_ReportByDate(Convert.ToDateTime(dtTuNgay.Text + " 00:00:00 SA"), Convert.ToDateTime(dtDenNgay.Text + " 11:59:59 CH"), int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()), 0,-1, true, false);
                if (Mytb.Rows.Count > 0)
                {
                    dgrPhieuBanHang.AutoGenerateColumns = false;
                    dgrPhieuBanHang.DataSource = Mytb;
                }
                else
                {
                    dgrPhieuBanHang.DataSource = null;
                }

            }

        }

        private void cboHinhThucThanhToan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Common.CheckErrordate(dtTuNgay.Value) == false || Common.CheckErrordate(dtDenNgay.Value) == false)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ");
                return;

            }
            DataTable Mytb = new Export_Dao().Export_ReportByDate(Convert.ToDateTime( dtTuNgay.Text +" 00:00:00 SA"), Convert.ToDateTime( dtDenNgay.Text +" 11:59:59 CH"), int.Parse(cboHinhThucThanhToan.SelectedValue.ToString()),0,-1,true,false);
            if (Mytb.Rows.Count > 0)
            {
                dgrPhieuBanHang.AutoGenerateColumns = false;
                dgrPhieuBanHang.DataSource = Mytb;
            }
            else
            {
                dgrPhieuBanHang.DataSource = null;            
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
 
      
       
    }
}
