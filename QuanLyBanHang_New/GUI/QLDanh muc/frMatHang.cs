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

namespace QuanLyBanHang_New
{
    public partial class frMatHang :DevComponents.DotNetBar.Office2007Form
    {
        int _Status = 0;
        int _Product_ID=0;
        public delegate void MyDelegate(int Group_ID);
        public MyDelegate Sender_MatHang;

        public frMatHang()
        {
            InitializeComponent();
        }
        public frMatHang(int Status)
        {
            InitializeComponent();
            _Status = Status;
        }
        public frMatHang(int Product_ID, int Status)
        {
            InitializeComponent();
            _Status = Status;
            _Product_ID=Product_ID;

        }
        private void frMatHang_Load(object sender, EventArgs e)
        {           
            if (Config._UserInfo.Permission.Contains("Quản lý giá") == false && Config._UserInfo.IsAdmin !=true)
            {
                dgrGia.ReadOnly = true;
                dgrGia.Columns["colPrice"].Visible = false;
            }
            Load_DanhMuc();
            if (_Status == 2)
            {
                Product_Dto MyProduct = new Product_Dao().Product_GetByID(_Product_ID);
                if (MyProduct != null)
                {
                    cbChiNhanh.SelectedValue = MyProduct.ChiNhanhID;
                    txtMaVach.Text = MyProduct.Barcode;
                    txtTenMatHang.Text = MyProduct.Product_Name;
                    txtGhiChu.Text = MyProduct.Notes;
                    cboChungLoai.SelectedValue = MyProduct.Category;
                    cboDonViTinh.SelectedValue = MyProduct.Unit;
                    cboDVTKhiXuat.SelectedValue = MyProduct.UnitExport;
                    txtTyLeQuyDoi.Text = MyProduct.UnitExchange.ToString();
                    cboNhomHang.SelectedValue = MyProduct.Group_ID;
                    cboNguyenLieu.SelectedValue = MyProduct.InputProductID;
                    chkIsServices.Checked = MyProduct.IsServices;
                    List<Price_Dto> Mylist= new Price_Dao().Price_GetByProduct_ID(_Product_ID);
                    if (Mylist.Count > 0)
                    {
                        for (int i = 0; i < Mylist.Count; i++)
                        {
                            for (int j = 0; j < dgrGia.Rows.Count; j++)
                            {
                                int price_id = (int)dgrGia.Rows[j].Cells["colPriceName_ID"].Value;
                                if (Mylist[i].Price_Name == price_id)
                                {
                                    dgrGia.Rows[j].Cells["colPrice"].Value = Mylist[i].Price;
                                    dgrGia.Rows[j].Cells["colPrice_ID"].Value = Mylist[i].price_ID;
                                }
                               
                            }
                                

                        }
                    }
                }
            
            }
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            Load_LoaiGia();
            Load_DonViTinh();
            Load_NhomHang();
            Load_ChungLoai();
            Load_DonViTinhExport();
            Load_MatHang();        
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_MatHang()
        {
            cboNguyenLieu.DisplayMember = "Product_Name";
            cboNguyenLieu.ValueMember = "Product_ID";
            DataTable MyTB = new Product_Dao().Product_GetAll();
            DataRow row = MyTB.NewRow();
            row["Product_ID"] = 0;
            row["Product_Name"] = "-----";
            MyTB.Rows.InsertAt(row,0);
            cboNguyenLieu.DataSource = MyTB;
             
        
        }
        private void Load_DonViTinh()
        {
            cboDonViTinh.DisplayMember = "ListName";
            cboDonViTinh.ValueMember = "ID";
            cboDonViTinh.DataSource = new List_Dao().List_GetByTypeList_ID(92, true);
            cboDonViTinh.SelectedValue = 0;
            cboDonViTinh.Text = "[Chọn ĐVT]";
        }
        private void Load_DonViTinhExport()
        {
            cboDVTKhiXuat.DisplayMember = "ListName";
            cboDVTKhiXuat.ValueMember = "ID";
            cboDVTKhiXuat.DataSource = new List_Dao().List_GetByTypeList_ID(92, true);
            cboDVTKhiXuat.SelectedValue = 0;
            cboDVTKhiXuat.Text = "[Chọn ĐVT]";
        }
        private void Load_NhomHang()
        {
            cboNhomHang.DisplayMember = "ListName";
            cboNhomHang.ValueMember = "ID";
            cboNhomHang.DataSource = new List_Dao().List_GetByTypeList_ID(93, true,"",(int)cbChiNhanh.SelectedValue);
            cboNhomHang.SelectedValue = 0;
            cboNhomHang.Text = "[Chọn nhóm hàng]";
        }
        private void Load_ChungLoai()
        {
            cboChungLoai.DisplayMember = "ListName";
            cboChungLoai.ValueMember = "ID";
            cboChungLoai.DataSource = new List_Dao().List_GetByTypeList_ID(102, true);
            cboChungLoai.SelectedValue = 0;
            cboChungLoai.Text = "[Chọn độ dày]";
        }
        
        private void Load_LoaiGia()
        {

            List<List_Dto> MyList = new List_Dao().List_GetByTypeList_ID(94, true);
            if (MyList.Count > 0)
            {
                dgrGia.AutoGenerateColumns = false;
                dgrGia.DataSource = MyList;
            }
     
        }
        private void Clear()
        {
            txtMaVach.Clear();
            txtTenMatHang.Clear(); 
            txtGhiChu.Clear();
            cboNhomHang.SelectedValue = 0;
            cboNhomHang.Text = "[Chọn nhóm hàng]";
            cboDonViTinh.SelectedValue = 0;
            cboDonViTinh.Text = "[Chon ĐVT]";
            cboDVTKhiXuat.SelectedValue = 0;
            cboDVTKhiXuat.Text = "[Chon ĐVT]";
            cboChungLoai.SelectedValue = 0;
            cboChungLoai.Text = "[Chọn độ dày]";
            txtTyLeQuyDoi.Clear();

        }
        private void btnDong_Click(object sender, EventArgs e)
        {
           this.Close();
          
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            Product_Dto MyProductItem = new Product_Dto();
            MyProductItem.Barcode = txtMaVach.Text.Trim();
            if (cbChiNhanh.SelectedValue == null && cbChiNhanh.SelectedValue.ToString() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return; 
            }
            MyProductItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            if (txtTenMatHang.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên mặt hàng");
                txtTenMatHang.BackColor = Color.Yellow;
                txtTenMatHang.Focus();
                return;
            }
            txtTenMatHang.BackColor = Color.White;
            MyProductItem.Product_Name = txtTenMatHang.Text;
            if (cboNhomHang.SelectedValue == null || cboNhomHang.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chon nhóm hàng nào");
                cboNhomHang.Focus();
                return;
            }
            MyProductItem.Group_ID = (int)cboNhomHang.SelectedValue;
            if (cboDonViTinh.SelectedValue == null || cboDonViTinh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn đơn vị tính ");
                cboNhomHang.Focus();
                return;
            }
            MyProductItem.Unit = int.Parse(cboDonViTinh.SelectedValue.ToString().Trim());
            MyProductItem.IsServices = chkIsServices.Checked;
            if (cboChungLoai.SelectedValue != null && cboChungLoai.SelectedValue.ToString().Trim() != "")
            {
                MyProductItem.Category = int.Parse(cboChungLoai.SelectedValue.ToString());
            }
            if (cboNguyenLieu.SelectedValue != null && cboNguyenLieu.SelectedValue.ToString().Trim() != "")
            {
                MyProductItem.InputProductID = int.Parse(cboNguyenLieu.SelectedValue.ToString());
            }
            if (cboDVTKhiXuat.SelectedValue != null && cboDVTKhiXuat.SelectedValue.ToString().Trim() != "")
            {
                MyProductItem.UnitExport = int.Parse( cboDVTKhiXuat.SelectedValue.ToString());
                if (txtTyLeQuyDoi.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa nhập giá trị quy đổi");
                    return;
                }
                MyProductItem.UnitExchange = float.Parse(txtTyLeQuyDoi.Text);
            }
         
            MyProductItem.Notes = txtGhiChu.Text.Trim();
            #region "Trường hợp insert"
            if (_Status == 1)
            {
                _Product_ID = new Product_Dao().Product_Insert(MyProductItem);
                if (_Product_ID != 0)
                {
                    if (dgrGia.Rows.Count > 0 && (Config._UserInfo.Permission.Contains("Quản lý giá")==true || Config._UserInfo.IsAdmin==true))
                    {
                        for (int i = 0; i < dgrGia.Rows.Count; i++)
                        {
                            //nếu giá nhập vào là khác rỗng thì insert                            
                            if (dgrGia.Rows[i].Cells["colPrice"].Value != null && dgrGia.Rows[i].Cells["colPrice"].Value.ToString() != "")
                            {
                                Price_Dto PriceItem = new Price_Dto();
                                PriceItem.Price_Name = int.Parse(dgrGia.Rows[i].Cells["colPriceName_ID"].Value.ToString());
                                PriceItem.Price = decimal.Parse(dgrGia.Rows[i].Cells["colPrice"].Value.ToString());
                                PriceItem.Product_ID = _Product_ID;
                                new Price_Dao().Price_Insert(PriceItem);
                            }

                        }
                    }                  
                    Clear();
                    Load_LoaiGia();
                    try
                    {
                        MessageBox.Show("Lưu thành công");
                        Sender_MatHang(MyProductItem.Group_ID);

                    }
                    catch (Exception ex) { }

                }
                else
                {
                    MessageBox.Show("Mặt hàng đã tồn tại");
                }
            }
            #endregion
            #region "Trường hợp update"
            if (_Status == 2)
            {         
                MyProductItem.Product_ID = _Product_ID;
                new Product_Dao().Product_Update(MyProductItem);
                if (dgrGia.Rows.Count > 0 && (Config._UserInfo.Permission.Contains("Quản lý giá")==true|| Config._UserInfo.IsAdmin==true))
                {
                    for (int i = 0; i < dgrGia.Rows.Count; i++)
                    {
                        //nếu giá nhập vào là khác rỗng thì insert                            
                        if (dgrGia.Rows[i].Cells["colPrice"].Value != null && dgrGia.Rows[i].Cells["colPrice"].Value.ToString() != "")
                        {
                            Price_Dto PriceItem = new Price_Dto();
                            PriceItem.Price_Name = int.Parse(dgrGia.Rows[i].Cells["colPriceName_ID"].Value.ToString());
                            PriceItem.Price = decimal.Parse(dgrGia.Rows[i].Cells["colPrice"].Value.ToString());
                            PriceItem.Product_ID = _Product_ID;
                            if (dgrGia.Rows[i].Cells["colPrice_ID"].Value != null && dgrGia.Rows[i].Cells["colPrice_ID"].Value.ToString().Trim() != "")
                            {
                                PriceItem.price_ID = int.Parse(dgrGia.Rows[i].Cells["colPrice_ID"].Value.ToString());
                                new Price_Dao().Price_Update(PriceItem);

                            }
                            else
                            {
                                new Price_Dao().Price_Insert(PriceItem);
                            }
                        }
                    }
                  
                }
                MessageBox.Show("Cập nhật thành công");
                Sender_MatHang(MyProductItem.Group_ID);

            }


            #endregion


        }

        private void dgrGia_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            TextBox txtPrice = e.Control as TextBox;
            if (txtPrice != null)
            {
                txtPrice.KeyPress += new KeyPressEventHandler(txtPrice_KeyPress);
                txtPrice.TextChanged += new EventHandler(txtPrice_Changed);

            }
        }
        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&  e.KeyChar !=(char) Keys.Back)
                e.Handled = true; 
        }
        private void txtPrice_Changed(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text.Trim() == "")
                return;
            tb.Text  = string.Format(Config._FormatNumber, decimal.Parse(tb.Text.Trim()));
            tb.SelectionStart = tb.Text.Length;

        }

        private void btnThemNhom_Click(object sender, EventArgs e)
        {
            frDanhMuc fr = new frDanhMuc(93, 1, false);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_NhomHang();
            if (cboNhomHang.Items.Count > 0)
            {
                cboNhomHang.SelectedIndex = cboNhomHang.Items.Count - 1;
            }

        }

        private void btnThemDonViTinh_Click(object sender, EventArgs e)
        {
            frDanhMuc fr = new frDanhMuc(92, 1, false);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_DonViTinh();
            if (cboDonViTinh.Items.Count>0)
            {
              cboDonViTinh.SelectedIndex= cboDonViTinh.Items.Count - 1;
            }
        }

        private void btnThemChungLoai_Click(object sender, EventArgs e)
        {
            frDanhMuc fr = new frDanhMuc(102,1, false);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_ChungLoai();
            if (cboChungLoai.Items.Count > 0)
            {
                cboChungLoai.SelectedIndex = cboChungLoai.Items.Count - 1;
            }

        }

        private void txtTrongLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
                e.Handled = true;   
        }

        private void txtTrongLuong_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    float  TrongLuong = 0;
            //    txtTrongLuong.Text = string.Format(Config._FormatNumber, float.Parse(txtTrongLuong.Text.Trim()));
            //    txtTrongLuong.SelectionStart = txtTrongLuong.Text.Length;
            //}
            //catch (Exception ex)
            //{ }
        }

        private void txtTyLeQuyDoi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
                e.Handled = true; 
        }

        private void btnThemDVTExport_Click(object sender, EventArgs e)
        {
            frDanhMuc fr = new frDanhMuc(92, 1, false);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_DonViTinhExport();
            if (cboDonViTinh.Items.Count > 0)
            {
                cboDonViTinh.SelectedIndex = cboDonViTinh.Items.Count - 1;
            }
        }


          
              
    }
}
