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
using System.Threading;
namespace QuanLyBanHang_New
{
    public partial class frDanhSachCongNo : Form
    {
        DataTable ListDebts = new DataTable();
        int dem = 0;
        public frDanhSachCongNo()
        {
            InitializeComponent();
        }
        private void cboTenKhachhang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public void Load_CongNo()
        {
            dgrDanhSachCongNo.AutoGenerateColumns = false;
            dgrDanhSachCongNo.DataSource = new Debts_Dao().Debts_GetAllCustomer(0);

        }
        public void Load_Customer()
        {
            DataTable mytb = new Customer_Dao().Customer_GetByChiNhanh((int)cbChiNhanh.SelectedValue, "Customer_Name,Customer_ID,Code");
            for (int i = 0; i < mytb.Rows.Count; i++)
            {
                mytb.Rows[i]["Customer_Name"] = mytb.Rows[i]["Customer_Name"] + " - Mã KH:" + mytb.Rows[i]["Code"];
                //listCustomer[i].Customer_Name = listCustomer[i].Customer_Name + " - Mã KH:" + listCustomer[i].Customer_ID;
            }
            DataRow row = mytb.NewRow();
            row["Customer_Name"] = "Tất cả";
            row["Customer_ID"] = 0;
            mytb.Rows.InsertAt(row, 0);
            cboTenKhachhang.DisplayMember = "Customer_Name";
            cboTenKhachhang.ValueMember = "Customer_ID";
            cboTenKhachhang.DataSource = mytb;
        }

        private void frDanhSachCongNo_Load(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true)
            {
                mnCongNo.Visible = false;
            }
            LoadChiNhanh();
            LoadNhomKhachHang();
            //Load_Customer();
            dtTuNgay.Value = DateTime.Now.AddMonths(-1);
            dtDenNgay.Value = DateTime.Now;
            dtTuNgay2.Value = DateTime.Now.AddMonths(-1);
            dtDenNgay2.Value = DateTime.Now;

        }
        private void LoadNhomKhachHang()
        {
            List<List_Dto> lstNhoKhachHang = new List_Dao().List_GetByTypeList_ID(101, true, "", 0);
            List_Dto obj = new List_Dto();
            obj.ID = 0;
            obj.ListName = "Tất cả";
            lstNhoKhachHang.Insert(0, obj);
            cboNhomKhachHang.DisplayMember = "ListName";
            cboNhomKhachHang.ValueMember = "ID";
            cboNhomKhachHang.DataSource = lstNhoKhachHang;
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachCongNo.Rows.Count > 0)
            {
                int Row = dgrDanhSachCongNo.CurrentRow.Index;
                int Customer_ID = (int)dgrDanhSachCongNo.Rows[Row].Cells["colCustomer_ID"].Value;
                frPhieuthu fr = new frPhieuthu(1, Customer_ID, false);
                fr.MySender_Receipt = Load_CongNo;
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.ShowDialog();
            }
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgrDanhSachCongNo.Rows.Count > 0)
            {
                rptxDanhSachCongNo rpt = new rptxDanhSachCongNo();
                frView fr = new frView(rpt, ListDebts, 1);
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
                int Customer_ID = int.Parse(dgrDanhSachCongNo.Rows[Row].Cells["colCustomer_ID"].Value.ToString());
                frThoiGian fr = new frThoiGian(Customer_ID, dtTuNgay2.Value, dtDenNgay2.Value);
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.Show();
            }
        }

        private void dgrDanhSachCongNo_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgrDanhSachCongNo.Rows.Count > 0)
            {
                int Row = dgrDanhSachCongNo.CurrentRow.Index;
                int Customer_ID = int.Parse(dgrDanhSachCongNo.Rows[Row].Cells["colCustomer_ID"].Value.ToString());
                frChiTietCongNo fr = new frChiTietCongNo(Customer_ID);
                fr.ShowDialog();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            if (dtTuNgay2.Text.Trim() == "" || dtDenNgay2.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn ngày");
                return;
            }
            DateTime tuNgay = dtTuNgay2.Value.Date;
            DateTime denNgay = dtDenNgay2.Value.Date.AddDays(1).AddMinutes(-1);
            decimal congNoTu = decimal.Parse(txtCongNoTu.Text);
            decimal congNoDen = decimal.Parse(txtCongNoDen.Text);
            dgrDanhSachCongNo.AutoGenerateColumns = false;
            dgrDanhSachCongNo.DataSource = null;
            ListDebts = null;
            int noTrongKy = -1;
            if(chkPhatSinhTrongKy.Checked==true)
            {
                noTrongKy = 0;
            }    
            DataTable tbDebt = new Debts_Dao().Debts_GetAllCustomer((int)cboTenKhachhang.SelectedValue, tuNgay, denNgay, Config.ChiNhanhID, congNoTu, congNoDen, noTrongKy);
            ListDebts = tbDebt;
            dgrDanhSachCongNo.DataSource = ListDebts;

        }

        private void cboNamCongNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                Load_Customer();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Value = dem;
            if (progressBar1.Value >= 100)
            {
                dgrDanhSachCongNo.DataSource = ListDebts;
                timer1.Stop();
                MessageBox.Show("Dữ liệu đã được xử lý xong");
                btnTimKiem.Enabled = true;
            }
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {

                frChiNhanh frChiNhanh = new frChiNhanh();
                frChiNhanh.ShowDialog();
                if (Config.Temp == 0)
                {
                    return;
                }
                if (ListDebts.Rows.Count > 0)
                {
                    foreach (DataRow row in ListDebts.Rows)
                    {
                        var obj = new Customer_Dto();
                        obj.Code = row["Code"] + "";
                        obj.Customer_Name = row["Customer_Name"] + "";
                        obj.ChiNhanhID = Config.Temp;
                        obj.Email = row["Email"] + "";
                        obj.Address = row["Address"] + "";
                        obj.Area_ID = (int)row["Area_ID"];
                        obj.CreateDate = Config._DatetimeNow;
                        obj.Group_Customer = (int)row["Group_Customer"];
                        obj.MoiQuanHeID = (int)row["MoiQuanHeID"];
                        obj.Notes = row["Notes"] + "";
                        obj.NumberPhone = row["NumberPhone"] + "";
                        obj.NguoiPhuTrach = row["NguoiPhuTrach"] + "";
                        obj.NguonKhachHangID = (int)row["NguonKhachHangID"];
                        obj.TaxCode = row["TaxCode"] + "";
                        obj.Code = row["Code"] + "";
                        decimal TotalDebts = (decimal)row["TotalDebts"];
                        var CustomerNewID = new Customer_Dao().Customer_Insert(obj);
                        var objDebit = new DebtsBegin_Dto();
                        objDebit.Customer_ID = CustomerNewID;
                        objDebit.Datetime_Bill = Config._DatetimeNow;
                        objDebit.Notes = "Chuyển công nợ sang chi nhánh mới";
                        objDebit.ChiNhanhID = Config.Temp;
                        if (TotalDebts >= 0)
                        {
                            objDebit.Total_Amount = TotalDebts;
                        }
                        else
                        {
                            objDebit.Total_Payment = Math.Abs(TotalDebts);
                        }
                        new DebtsBegin_Dao().DebtsBegin_Insert(objDebit);
                    }
                    MessageBox.Show("Đã sao chép thành công " + ListDebts.Rows.Count + " mặt hàng");
                    Config.Temp = 0;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnChuyenCongNo_Click(object sender, EventArgs e)
        {
            if(dgrDanhSachCongNo.Rows.Count>0)
            {
              for(int i=0;i<dgrDanhSachCongNo.Rows.Count;i++)
                {
                    int Row = i;
                    int Customer_ID = (int)dgrDanhSachCongNo.Rows[Row].Cells["colCustomer_ID"].Value;
                    decimal TotalDebts = (decimal)dgrDanhSachCongNo.Rows[Row].Cells["colDebt"].Value;
                    string sophieu = new DebtsBegin_Dao().DebtsBegin_AutoNumber();

                    var objDebit = new DebtsBegin_Dto();
                    objDebit.Customer_ID = Customer_ID;
                    objDebit.Datetime_Bill = Config._DatetimeNow;
                    objDebit.Notes = "Chuyển công nợ sang chi nhánh mới";
                    objDebit.ChiNhanhID = 413;
                    objDebit.Bill_Number = sophieu;

                    if (TotalDebts>-1)
                    {
                        objDebit.Total_Amount = TotalDebts;
                    }
                    else
                    {
                        objDebit.Total_Payment = Math.Abs(TotalDebts);
                    }
                    new DebtsBegin_Dao().DebtsBegin_Insert(objDebit);
                }
                MessageBox.Show("Đã chuyển công nợ thành công");
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để chuyển công nợ");
                return; 
            }    
        }
    }
}
