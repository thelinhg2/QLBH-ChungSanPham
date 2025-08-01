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
    public partial class frDanhSachCongNoNCC:Form 
    {
        DataTable TBDebts = new DataTable();
        public frDanhSachCongNoNCC()
        {
            InitializeComponent();
        }
        private void cboTenKhachhang_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cboTenNhaCungCap.SelectedValue != null && cboTenNhaCungCap.SelectedValue.ToString().Trim() != "")
            {
                dgrDanhSachCongNo.AutoGenerateColumns = false;
                TBDebts = new Debts_Dao().Debts_GetAllProvider(int.Parse(cboTenNhaCungCap.SelectedValue.ToString()),Config.ChiNhanhID);
                dgrDanhSachCongNo.DataSource = TBDebts;
            }

        }  
      
        public void Load_Provider()
        {
            Provider_Dto ProviderItem = new  Provider_Dto();
            ProviderItem.Provider_Name = "-----";
            ProviderItem.Provider_ID = 0;
            cboTenNhaCungCap.DisplayMember = "Provider_Name";
            cboTenNhaCungCap.ValueMember = "Provider_ID";
            List<Provider_Dto> listCustomer = new Provider_Dao().Provider_GetAll(Config.ChiNhanhID);
            for (int i = 0; i < listCustomer.Count; i++)
            {
                listCustomer[i].Provider_Name = listCustomer[i].Provider_Name + " - Mã NCC:" + listCustomer[i].Provider_ID;
            }
            listCustomer.Insert(0, ProviderItem);
            cboTenNhaCungCap.DataSource = listCustomer;
      
        
        }

        private void frDanhSachCongNo_Load(object sender, EventArgs e)
        {
            Load_Provider();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
           
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachCongNo.Rows.Count > 0)
            {
                rptxDanhSachCongNoNCC rpt = new rptxDanhSachCongNoNCC();
                frView fr = new frView(rpt, TBDebts);
                fr.Show();

            }
        }

        private void dgrDanhSachCongNo_Click(object sender, EventArgs e)
        {
           

        }

        private void btnChiTietCongNo_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachCongNo.Rows.Count > 0)
            {
                int Row = dgrDanhSachCongNo.CurrentRow.Index;
                int Provider_ID = int.Parse(dgrDanhSachCongNo.Rows[Row].Cells["colProvider_ID"].Value.ToString());
                frThoiGian fr = new frThoiGian(Provider_ID,1);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Show();
            }
        }

        private void dgrDanhSachCongNo_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgrDanhSachCongNo.Rows.Count > 0)
            {
                int Row = dgrDanhSachCongNo.CurrentRow.Index;
                int Provider_ID = int.Parse(dgrDanhSachCongNo.Rows[Row].Cells["colProvider_ID"].Value.ToString());
                frChiTietCongNo fr = new frChiTietCongNo(Provider_ID,1);
                fr.ShowDialog();

            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {

        }


   
      
       
    }
}
