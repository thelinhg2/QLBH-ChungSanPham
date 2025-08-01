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
    public partial class frDanhSachTonKho:Form 
    {
        DataTable MyTb = new DataTable();
        List<DebtsCustomer_Dto> ListDebts = new List<DebtsCustomer_Dto>();
        public frDanhSachTonKho()
        {
            InitializeComponent();
        }
        private void cboTenKhachhang_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cboTenKho.SelectedValue != null && cboTenKho.SelectedValue.ToString().Trim() != "")
            {
                 dgrAnh.AutoGenerateColumns = false;           
                 MyTb= new Inventories_Dao().Inventories_GetByWarehouse_ID(int.Parse(cboTenKho.SelectedValue.ToString()));
                 dgrAnh.DataSource = MyTb;
            }

        }  
        public void Load_CongNo()
        {
             dgrAnh.AutoGenerateColumns = false;
             dgrAnh.DataSource = new Debts_Dao().Debts_GetAllCustomer(0);

        }
        public void Load_Customer()
        {           
           
            cboTenKho.DisplayMember = "Warehouse_Name";
            cboTenKho.ValueMember = "Warehouse_ID";
            DataTable Mytb = new Warehouse_Dao().Warehouse_GetAll();
            DataRow row=Mytb.NewRow();
            row["Warehouse_Name"] = "-----";
            row["Warehouse_ID"] = 0;
            Mytb.Rows.InsertAt(row,0);
            cboTenKho.DataSource = Mytb;
      
        }

        private void frDanhSachCongNo_Load(object sender, EventArgs e)
        {
            Load_Customer();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if ( dgrAnh.Rows.Count > 0)
            {
                int Row = dgrAnh.CurrentRow.Index;
                int Customer_ID = (int)dgrAnh.Rows[Row].Cells["colCustomer_ID"].Value;
                frPhieuthu fr = new frPhieuthu(1, Customer_ID, false);
                fr.MySender_Receipt = Load_CongNo;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();

            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrAnh.Rows.Count > 0)
            {               
                if (MyTb.Rows.Count > 0)
                {
                    rptxDanhSachHangTonKho rpt = new rptxDanhSachHangTonKho();
                    frView fr = new frView(rpt,MyTb);
                    fr.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Trong kho không có hàng");
                }

            }
        }


   
      
       
    }
}
