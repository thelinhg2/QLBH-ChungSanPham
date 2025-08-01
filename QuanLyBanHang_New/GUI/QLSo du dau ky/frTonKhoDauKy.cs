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
using Business;
using System.Data.SqlClient;

namespace QuanLyBanHang_New
{
    public partial class frTonKhoDauKy :DevComponents.DotNetBar.Office2007Form 
    {
        int _Status = 0;
        int _InventoriesBegin_ID = 0;
        public delegate void MyDelegate();
        public MyDelegate MySender_InventoriesBegin;

        public frTonKhoDauKy()
        {
            InitializeComponent();
        }

        public frTonKhoDauKy(int Status)
        {
            InitializeComponent();
            _Status = Status;
        }
        public frTonKhoDauKy(int InventoriesBegin_ID, int Status)
        {
            InitializeComponent();
            _InventoriesBegin_ID = InventoriesBegin_ID;
            _Status = Status;
        }

        private void frDuNoDauKy_Load(object sender, EventArgs e)
        {
            Load_CauHinh();
            Load_DanhMuc();
            if (_Status == 2)
            {
                cboTenKho.Enabled = false;
                cboTenMatHang.Enabled = false;
                //txtSoLuong.ReadOnly = true;

                InventoriesBegin_Dto MyInventoriesBegin = new InventoriesBegin_Dao().Inventories_GetByID(_InventoriesBegin_ID);
                if (MyInventoriesBegin != null)
                {
                    cboTenMatHang.SelectedValue = MyInventoriesBegin.Product_ID;
                    cboTenKho.SelectedValue = MyInventoriesBegin.Warehouse_ID;
                    txtSoLuong.Text = MyInventoriesBegin.Quantity.ToString();
                    txtGhiChu.Text = MyInventoriesBegin.Notes;
                    dtNgayNhap.Value = MyInventoriesBegin.Datetime;
                    txtGiaGoc.Text = MyInventoriesBegin.Price.ToString();
                }
            }
         
        }
        private void Load_DanhMuc()
        {
          
            Load_MatHang();
            Load_DonViTinh();
            Load_KhoHang();


        }
        private void Load_CauHinh()
        {
            dtNgayNhap.Value = Config.DateNow;
            txtSoLuong.MaxLength = Config._MaxInt;
        }
        private void Load_DonViTinh()
        {
            cboDonViTinh.DisplayMember = "ListName";
            cboDonViTinh.ValueMember = "ID";
            cboDonViTinh.DataSource = new List_Dao().List_GetByTypeList_ID(92, true);
            cboDonViTinh.SelectedValue = 0;       
        }
        private void Load_KhoHang()
        {
            cboTenKho.DisplayMember = "Warehouse_Name";
            cboTenKho.ValueMember = "Warehouse_ID";
            cboTenKho.DataSource = new Warehouse_Dao().Warehouse_GetAll(Config.ChiNhanhID);
        }
        private void Load_MatHang()
        {
            cboTenMatHang.DisplayMember = "Product_Name";
            cboTenMatHang.ValueMember = "Product_ID";
            DataTable MyTB = new Product_Dao().Product_GetAll(Config.ChiNhanhID);
            for (int i = 0; i < MyTB.Rows.Count; i++)
            {
                if (MyTB.Rows[i]["CategoryName_Li"] != null && MyTB.Rows[i]["CategoryName_Li"].ToString().Trim() != "")
                {
                    MyTB.Rows[i]["Product_Name"] = MyTB.Rows[i]["Product_Name"].ToString().Trim() + " - " + MyTB.Rows[i]["CategoryName_Li"].ToString();
                }
            }
            cboTenMatHang.DataSource = MyTB;
            cboTenMatHang.SelectedValue = 0;
        }
        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',' && e.KeyChar != '-')
                e.Handled = true;   
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            InventoriesBegin_Dto MyInventoriesBegin = new InventoriesBegin_Dto();
            MyInventoriesBegin.ChiNhanhID = Config.ChiNhanhID;
            if (cboTenMatHang.SelectedValue == null || cboTenMatHang.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn mặt hàng");
                cboTenMatHang.Focus();
                return;
            }
            MyInventoriesBegin.Product_ID = int.Parse(cboTenMatHang.SelectedValue.ToString());
            if (cboDonViTinh.SelectedValue == null || cboDonViTinh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn đơn vị tính");
                cboDonViTinh.Focus();
                return;
            }
            if(cboTenKho.SelectedValue ==null || cboTenKho.SelectedValue.ToString().Trim()=="")
            {
                MessageBox.Show("Bạn chưa chọn kho hàng");
                cboTenKho.Focus();
                return;
            }
            MyInventoriesBegin.Warehouse_ID = int.Parse(cboTenKho.SelectedValue.ToString());
            decimal SoLuong=0;
            decimal.TryParse(txtSoLuong.Text, out SoLuong);
            //if(SoLuong<=0)
            //{
            //    MessageBox.Show("Số lương phải >0");
            //    txtSoLuong.Focus();
            //    txtSoLuong.BackColor=Color.Yellow;
            //    return;
            //}
            txtSoLuong.BackColor=Color.White ;
            MyInventoriesBegin.Quantity = SoLuong;
            decimal GiaGoc = 0;
            decimal.TryParse(txtGiaGoc.Text, out GiaGoc);
            MyInventoriesBegin.Price = GiaGoc;
            MyInventoriesBegin.Notes = txtGhiChu.Text.Trim();
            if (Common.CheckErrordate(dtNgayNhap.Value) == false)
            {
                MessageBox.Show("Ngày lập phiếu không hợp lệ");
                dtNgayNhap.Focus();
                return;
            }
            MyInventoriesBegin.Datetime = dtNgayNhap.Value;
            MyInventoriesBegin.Staff_ID = Config._UserInfo.UserNameID;
            SqlConnection Myconnection = new SqlConnection(Connection.GetConnectString());
            Myconnection.Open();
            SqlTransaction MyTransaction = Myconnection.BeginTransaction();
            if (_Status == 1)
            {
                try
                {
                    new InventoriesBegin_Dao().InventoriesBegin_Insert(MyInventoriesBegin, MyTransaction);
                    #region "Nhap kho"
                    Inventories_Dto MyInventories = new Inventories_Dto();
                    MyInventories.Warehouse_ID = MyInventoriesBegin.Warehouse_ID;
                    MyInventories.Product_ID = MyInventoriesBegin.Product_ID;
                    MyInventories.Quantity = MyInventoriesBegin.Quantity;
                    new Inventories_Dao().Inventories_Insert(MyInventories, MyTransaction);
                    MyTransaction.Commit();
                    MessageBox.Show("Lưu thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    #endregion            
                    MySender_InventoriesBegin();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xẩy ra lỗi trong quá trình xử lý, hệ thống sẽ tự động hủy phiên giao dịch");
                    MyTransaction.Rollback();
                }

            }
            if (_Status == 2)
            {
                MyInventoriesBegin.InventoriesBegin_ID = _InventoriesBegin_ID;
                new InventoriesBegin_Dao().InventoriesBegin_Update(MyInventoriesBegin);
                MessageBox.Show("Lưu thành công");
                MySender_InventoriesBegin();

            }

        }

        private void cboTenMatHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTenMatHang.SelectedValue != null && cboTenMatHang.SelectedValue.ToString().Trim() != "")
            {
                Product_Dto MyProdcutItem = new Product_Dao().Product_GetByID((int)cboTenMatHang.SelectedValue);
                if (MyProdcutItem != null)
                {
                    cboDonViTinh.SelectedValue = MyProdcutItem.Unit;
                }
            }
        }

        private void cboTenMatHang_Leave(object sender, EventArgs e)
        {
            if (cboTenMatHang.SelectedValue == null || cboTenMatHang.SelectedValue.ToString().Trim() == "")
            {               
                txtSoLuong.Clear();
                cboDonViTinh.SelectedValue = 0;           
            }
        }

        private void btnThemMH_Click(object sender, EventArgs e)
        {
            frMatHang fr = new frMatHang(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_MatHang();
            if (cboTenMatHang.Items.Count > 0)
            {
                try
                {
                    cboTenMatHang.SelectedIndex = cboTenMatHang.Items.Count - 1;
                }
                catch (Exception ex)
                { }

            }
        }

        private void txtGiaGoc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
                e.Handled = true;   
        } 
      
       
    }
}
