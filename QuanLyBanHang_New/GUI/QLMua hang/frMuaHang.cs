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
using System.Globalization;


namespace QuanLyBanHang_New
{
    public partial class frMuaHang : DevComponents.DotNetBar.Office2007Form
    {
        int _Price_ID = 0;
        int _Import_ID = 0;
        int _Status = 1;
        public frMuaHang()
        {
            InitializeComponent();
        }
        public frMuaHang(int Export_ID, int Status)
        {
            InitializeComponent();
            _Status = Status;
            _Import_ID = Export_ID;
        }


        private void Load_CauHinh()
        {
            txtDonGia.MaxLength = Config._MaxDecimal;
            txtSoLuong.MaxLength = Config._MaxInt;
            txtThueVAT.MaxLength = Config._MaxInt;
            //cboTenkho.Enabled = false;

        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            txtSoPhieu.Text = new Import_Dao().Import_AutoNumber();
            Load_HinhThucThanhToan();
            Load_MatHang();
            Load_DonViTinh();
            Load_NhaCungCap();
            Load_Kho();


            dtNgayLapPhieu.Value = Config.DateNow;
            dtNgayThanhToan.Value = Config.DateNow;
            txtTenNhanVien.Text = Config._UserInfo.UserName;
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_HinhThucThanhToan()
        {
            cboHinhThucThanhToan.DisplayMember = "ListName";
            cboHinhThucThanhToan.ValueMember = "ID";
            cboHinhThucThanhToan.DataSource = new List_Dao().List_GetByTypeList_ID(95, true);
        }
        private void Load_DonViTinh()
        {
            cboDonViTinh.DisplayMember = "ListName";
            cboDonViTinh.ValueMember = "ID";
            cboDonViTinh.DataSource = new List_Dao().List_GetByTypeList_ID(92, true);
            cboDonViTinh.SelectedValue = 0;
            cboDonViTinh.Text = "[Chọn ĐVT]";
        }
        private void Load_Kho()
        {
            cboTenkho.Text = "";
            cboTenkho.DisplayMember = "Warehouse_Name";
            cboTenkho.ValueMember = "Warehouse_ID";
            cboTenkho.DataSource = new Warehouse_Dao().Warehouse_GetByIds(Config._UserInfo.WarehouseID, (int)cbChiNhanh.SelectedValue);
        }
        private void Load_NhaCungCap()
        {
            List<Provider_Dto> ListProvider = new Provider_Dao().Provider_GetAll((int)cbChiNhanh.SelectedValue);
            for (int i = 0; i < ListProvider.Count; i++)
            {
                ListProvider[i].Provider_Name = ListProvider[i].Provider_Name + " - Mã NCC:" + ListProvider[i].Provider_ID;
            }

            cboTenNhaCungCap.DisplayMember = "Provider_Name";
            cboTenNhaCungCap.ValueMember = "Provider_ID";
            cboTenNhaCungCap.DataSource = ListProvider;
            cboTenNhaCungCap.SelectedValue = 0;
            txtDiaChi.Clear();
            txtDienThoai.Clear();

        }

        private void Load_MatHang()
        {
            cboTenMatHang.DisplayMember = "Product_Name";
            cboTenMatHang.ValueMember = "Product_ID";
            DataTable MyTB = new Product_Dao().Product_GetAll((int)cbChiNhanh.SelectedValue);
            for (int i = 0; i < MyTB.Rows.Count; i++)
            {
                if (MyTB.Rows[i]["CategoryName_Li"] != null && MyTB.Rows[i]["CategoryName_Li"].ToString().Trim() != "")
                {
                    MyTB.Rows[i]["Product_Name"] = MyTB.Rows[i]["Product_Name"].ToString().Trim() + " - " + MyTB.Rows[i]["CategoryName_Li"].ToString();
                }
            }
            cboTenMatHang.DataSource = MyTB;
            cboTenMatHang.SelectedValue = 0;
            cboTenMatHang.Text = "[Chọn mặt hàng]";
            txtGhiChuChiTiet.Clear();
            txtDonGia.Clear();


        }


        private void Clear_SanPham()
        {
            cboTenMatHang.SelectedValue = 0;
            cboDonViTinh.SelectedValue = 0;
            cboDonViTinh.Text = "[Chọn ĐVT]";
            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtThanhTien.Clear();
            txtGhiChuChiTiet.Clear();
            txtPhiVanChuyen.Clear();
        }
        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            if (cboTenNhaCungCap.SelectedValue == null || cboTenNhaCungCap.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập nhà cung cấp");
                cboTenNhaCungCap.Focus();
                return;
            }

            #region "Kiem san phảm"
            Product_Dto MyProductItem = new Product_Dto();
            if (cboTenMatHang.SelectedValue == null || cboTenMatHang.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Mặt hàng này không tồn tại");
                cboTenMatHang.Focus();
                return;
            }
            if (cboTenkho.SelectedValue == null || cboTenkho.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn kho xuất hàng");
                cboTenkho.Focus();
                return;

            }
            if (cboDonViTinh.SelectedValue == null || cboDonViTinh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn DVT");
                cboDonViTinh.Focus();
                return;
            }


            if (txtDonGia.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập giá cho sản phẩm");
                txtDonGia.Focus();
                txtDonGia.BackColor = Color.Yellow;
                return;
            }
            txtDonGia.BackColor = Color.White;

            if (txtSoLuong.Text.Trim() == "" || decimal.Parse(txtSoLuong.Text) <= 0)
            {
                MessageBox.Show("Bạn chưa chọn số lượng");
                txtSoLuong.BackColor = Color.Yellow;
                txtSoLuong.Focus();
                return;
            }
            txtSoLuong.BackColor = Color.White;
            // load lai mat hang            

            #endregion

            #region "Them Mat hang vao gio"

            ThemSanPham();
            TongTien();

            #endregion
            Clear_SanPham();

        }
        private void ThemSanPham()
        {
            Product_Dto ProductItem = new Product_Dao().Product_GetByID((int)cboTenMatHang.SelectedValue);
            List_Dto listItem = new List_Dao().List_GetByID(ProductItem.Category);
            string CategoryName = "";
            if (listItem != null)
            {
                CategoryName = listItem.ListName;
            }           
            if (dgrMatHang.Rows.Count == 0)
            {
                dgrMatHang.Rows.Add(dgrMatHang.Rows.Count + 1, cboTenMatHang.SelectedValue.ToString(), ProductItem.Product_Name
                , (int)cboTenkho.SelectedValue, cboTenkho.Text.Trim(), CategoryName
                , (int)cboDonViTinh.SelectedValue, cboDonViTinh.Text, txtSoLuong.Text.Trim()
                , txtDonGia.Text.Trim(), txtChieuKhau.Text.Trim(), txtThanhTien.Text.Trim(), txtPhiVanChuyen.Text.Trim(), txtGhiChuChiTiet.Text.Trim());

            }
            else
            {
                int Product_ID = (int)cboTenMatHang.SelectedValue;
                int Warehouse_ID = (int)cboTenkho.SelectedValue;
                string Ghichuchitiet = txtGhiChuChiTiet.Text.Trim();
                // kiem tra neu tren mot hoa don xuat tu nhieu kho thi bao loi 
                if (Warehouse_ID != int.Parse(dgrMatHang.Rows[0].Cells["colWarehouse_ID"].Value.ToString()))
                {
                    MessageBox.Show("Bạn không thể xuất nhiều kho trên một hóa đơn");
                    return;
                }

                //for (int i = 0; i < dgrMatHang.Rows.Count; i++)
                //{
                //    if (dgrMatHang.Rows[i].Cells["colProduct_ID"].Value.ToString().Trim() == Product_ID.ToString()
                //        && dgrMatHang.Rows[i].Cells["colWarehouse_ID"].Value.ToString().Trim() == Warehouse_ID.ToString()
                //        && dgrMatHang.Rows[i].Cells["colNotes"].Value.ToString().Trim() == Ghichuchitiet
                //        )
                //    {
                //        decimal CurrentQuantity = 0;
                //        decimal Quantity = 0;
                //        decimal Price = 0;
                //        decimal TransportFee = 0;
                //        decimal.TryParse(txtSoLuong.Text.Trim(), out Quantity);
                //        decimal.TryParse(dgrMatHang.Rows[i].Cells["colQuantity"].Value.ToString().Trim(), out CurrentQuantity);
                //        decimal.TryParse(dgrMatHang.Rows[i].Cells["colPrice"].Value.ToString().Trim(), out Price);
                //        dgrMatHang.Rows[i].Cells["colQuantity"].Value = (Quantity + CurrentQuantity).ToString();
                //        dgrMatHang.Rows[i].Cells["colAmount"].Value = string.Format(Config._FormatNumber, (Quantity + CurrentQuantity) * Price);
                //        return;
                //    }

                //}

                dgrMatHang.Rows.Add(dgrMatHang.Rows.Count + 1, cboTenMatHang.SelectedValue.ToString(), ProductItem.Product_Name
               , (int)cboTenkho.SelectedValue, cboTenkho.Text.Trim(), CategoryName
               , (int)cboDonViTinh.SelectedValue, cboDonViTinh.Text, txtSoLuong.Text.Trim()
               , txtDonGia.Text.Trim(), txtChieuKhau.Text.Trim(), txtThanhTien.Text.Trim(), txtPhiVanChuyen.Text.Trim(), txtGhiChuChiTiet.Text.Trim());
            }

        }
        private void TongTien()
        {
            decimal TongTien = 0;
            decimal TongPhiVanChuyen = 0;
            if (dgrMatHang.Rows.Count > 0)
            {
                foreach (DataGridViewRow rows in dgrMatHang.Rows)
                {
                    decimal PhiVanChuyen = 0;
                    TongTien += decimal.Parse(rows.Cells["colAmount"].Value.ToString());
                    decimal.TryParse(rows.Cells["colTransportFee"].Value.ToString(), out PhiVanChuyen);
                    TongPhiVanChuyen += PhiVanChuyen;
                }
                txtTongPhiVanChuyen.Text = TongPhiVanChuyen.ToString();
                txtTongTien.Text = TongTien.ToString();
            }

        }

        private void cboTenSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTenMatHang.SelectedValue != null && cboTenMatHang.SelectedIndex > -1)
            {
                Product_Dto MyProductItem = new Product_Dao().Product_GetByID(int.Parse(cboTenMatHang.SelectedValue.ToString()));
                if (MyProductItem != null)
                {
                    cboDonViTinh.SelectedValue = MyProductItem.Unit;
                }
            }
        }

        private void txtDonGia_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtDonGia.Text.Trim() == "")
                {
                    return;
                }

                if (!txtDonGia.Text.Contains(","))
                {
                    decimal dongia = Convert.ToDecimal(txtDonGia.Text, new CultureInfo(Config._CultureInfo));
                    txtDonGia.Text = string.Format(Config._FormatNumber_Dynamic, dongia);
                }
                txtDonGia.SelectionStart = txtDonGia.Text.Length;
                if (txtDonGia.Text.Trim() != "" && txtSoLuong.Text.Trim() != "")
                {
                    decimal DonGia = 0;
                    decimal SoLuong = 0;
                    decimal CK = 0;
                    if (decimal.TryParse(txtDonGia.Text.Trim(), out DonGia) == false)
                    {
                        MessageBox.Show("Đơn giá phải là kiểu tiền tệ");
                        return;
                    }
                    if (decimal.TryParse(txtSoLuong.Text.Trim(), out SoLuong) == false)
                    {
                        MessageBox.Show("Số lượng phải là kiểu Int");
                        return;
                    }
                    if (decimal.TryParse(txtChieuKhau.Text.Trim(), out CK) == false)
                    {
                        CK = 0;
                    }
                    decimal ThanhTien = 0;
                    ThanhTien = DonGia * SoLuong;
                    CK = ThanhTien * CK / 100;
                    txtThanhTien.Text = (ThanhTien - CK).ToString();

                }

            }
            catch (Exception) { }
        }

        private void txtDonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Delete && e.KeyChar != ',')
                e.Handled = true;
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
                e.Handled = true;
        }

        private void cboTenMatHang_Leave(object sender, EventArgs e)
        {
            if (cboTenMatHang.SelectedValue == null || cboTenMatHang.SelectedValue.ToString().Trim() == "")
            {
                txtGhiChuChiTiet.Clear();
                txtDonGia.Clear();
                txtSoLuong.Clear();
                cboDonViTinh.SelectedValue = 0;
                cboDonViTinh.Text = "[Chọn ĐVT]";
            }
        }

        private void txtThanhTien_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtThanhTien.Text.Trim() == "")
                {
                    return;
                }
                txtThanhTien.Text = string.Format(Config._FormatNumber, decimal.Parse(txtThanhTien.Text.Trim()));
                txtThanhTien.SelectionStart = txtThanhTien.Text.Length;

            }
            catch (Exception) { }

        }

        private void txtDonGia_Leave(object sender, EventArgs e)
        {
            if (txtDonGia.Text.Trim() != "" && txtSoLuong.Text.Trim() != "")
            {
                decimal DonGia = 0;
                decimal SoLuong = 0;
                decimal.TryParse(txtDonGia.Text.Trim(), out DonGia);
                decimal.TryParse(txtSoLuong.Text.Trim(), out SoLuong);
                txtThanhTien.Text = (DonGia * SoLuong).ToString();
            }

        }

        private void txtTongTien_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtTongTien.Text.Trim() == "")
                {
                    return;
                }
                txtTongTien.Text = string.Format(Config._FormatNumber, decimal.Parse(txtTongTien.Text.Trim()));
                txtTongTien.SelectionStart = txtThanhTien.Text.Length;

                if (txtTongTien.Text.Trim() != "")
                {
                    decimal VAT = 0;
                    decimal TongTien = 0;
                    decimal TongPhiVanChuyen = 0;
                    decimal.TryParse(txtThueVAT.Text.Trim(), out VAT);
                    decimal.TryParse(txtTongTien.Text.Trim(), out TongTien);
                    decimal.TryParse(txtTongPhiVanChuyen.Text.Trim(), out TongPhiVanChuyen);
                    txtTongCong.Text = (TongTien + (TongTien * VAT) / 100 + TongPhiVanChuyen).ToString();
                }

            }
            catch (Exception) { }
        }

        private void txtTienKhachTra_TextChanged(object sender, EventArgs e)
        {
            try
            {



            }
            catch (Exception) { }
        }

        private void txtThueVAT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
                e.Handled = true;
        }

        private void txtTienKhachTra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Delete)
                e.Handled = true;
        }

        private void txtTienThua_TextChanged(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception) { }
        }

        private void txtTongCong_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtTongCong.Text.Trim() == "")
                {
                    return;
                }
                txtTongCong.Text = string.Format(Config._FormatNumber, decimal.Parse(txtTongCong.Text.Trim()));
                txtTongCong.SelectionStart = txtTongCong.Text.Length;

            }
            catch (Exception) { }
        }

        private void cboTenNhaCungCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTenNhaCungCap.SelectedValue != null && cboTenNhaCungCap.SelectedIndex > -1)
            {
                Provider_Dto MyProvierItem = new Provider_Dao().Provider_GetByID((int)cboTenNhaCungCap.SelectedValue);
                if (MyProvierItem == null)
                    return;
                txtDiaChi.Text = MyProvierItem.Provider_Address;
                txtDienThoai.Text = MyProvierItem.NumberPhone;

            }

        }

        private void cboTenKhachHang_Leave(object sender, EventArgs e)
        {
            if (cboTenNhaCungCap.SelectedValue == null || cboTenNhaCungCap.SelectedValue.ToString().Trim() == "")
            {
                txtDiaChi.Clear();
                txtDienThoai.Clear();
            }
        }

        private void btnXoaSanPham_Click(object sender, EventArgs e)
        {
            if (dgrMatHang.Rows.Count == 0)
            {
                txtTongTien.Clear();
                txtTongCong.Clear();
                return;

            }
            int Row = dgrMatHang.CurrentRow.Index;
            dgrMatHang.Rows.RemoveAt(Row);
            for (int i = 0; i < dgrMatHang.Rows.Count; i++)
            {
                dgrMatHang.Rows[i].Cells["colSTT"].Value = i + 1;
            }
            TongTien();


        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            if (txtDonGia.Text.Trim() != "" && txtSoLuong.Text.Trim() != "")
            {
                decimal DonGia = 0;
                decimal SoLuong = 0;
                decimal CK = 0;
                if (decimal.TryParse(txtDonGia.Text.Trim(), out DonGia) == false)
                {
                    MessageBox.Show("Đơn gia phải là kiểu tiền tệ");
                    return;
                }
                if (decimal.TryParse(txtSoLuong.Text.Trim(), out SoLuong) == false)
                {
                    MessageBox.Show("Số lượng không hợp lệ");
                    return;
                }
                if (decimal.TryParse(txtChieuKhau.Text.Trim(), out CK) == false)
                {
                    CK = 0;
                }
                decimal ThanhTien = 0;
                ThanhTien = DonGia * SoLuong;
                CK = ThanhTien * CK / 100;
                txtThanhTien.Text = (ThanhTien - CK).ToString();
            }
        }

        private void txtThueVAT_TextChanged(object sender, EventArgs e)
        {
            if (txtTongTien.Text.Trim() != "")
            {
                decimal VAT = 0;
                decimal TongTien = 0;
                decimal TongChiPhiVanChuyen = 0;
                decimal.TryParse(txtThueVAT.Text.Trim(), out VAT);
                decimal.TryParse(txtTongTien.Text.Trim(), out TongTien);
                decimal.TryParse(txtTongPhiVanChuyen.Text.Trim(), out TongChiPhiVanChuyen);
                txtTongCong.Text = (TongTien + (TongTien * VAT) / 100 + TongChiPhiVanChuyen).ToString();
            }
        }

        private void cboTenMatHang_Enter(object sender, EventArgs e)
        {
            txtSoLuong.Clear();
            txtThanhTien.Clear();
        }

        private void btnTaomoi_Click(object sender, EventArgs e)
        {
            #region"Cau hinh trong truong hop sua"
            txtSoPhieu.ReadOnly = false;
            cboTenNhaCungCap.Enabled = true;
            dtNgayLapPhieu.Enabled = true;
            dtNgayThanhToan.Enabled = true;
            txtDiaChi.ReadOnly = false;
            txtDienThoai.ReadOnly = false;
            cboTenMatHang.Enabled = true;
            cboTenkho.Enabled = true;
            //cboDonViTinh.Enabled = true;
            cboHinhThucThanhToan.Enabled = true;
            txtGhiChuChiTiet.ReadOnly = false;
            txtSoLuong.ReadOnly = false;
            txtDonGia.ReadOnly = false;
            txtThanhTien.ReadOnly = false;
            txtThueVAT.ReadOnly = false;
            dgrMatHang.ReadOnly = false;
            #endregion
            _Status = 1;
            _Import_ID = 0;
            cboTenNhaCungCap.SelectedValue = 0;
            cboTenNhaCungCap.Text = "";
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            cboTenMatHang.SelectedValue = 0;
            cboTenMatHang.Text = "[Chọn mặt hàng]";
            cboTenNhaCungCap.Text = "";
            cboDonViTinh.SelectedValue = 0;
            cboDonViTinh.Text = "[Chọn ĐVT]";
            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtThanhTien.Clear();
            txtGhiChuChiTiet.Clear();
            txtGhiChu.Clear();
            btnThemSanPham.Visible = true;
            btnXoaSanPham.Visible = true;
            while (dgrMatHang.Rows.Count > 0)
            {
                dgrMatHang.Rows.RemoveAt(0);
            }
            txtTongTien.Clear();
            txtThueVAT.Clear();
            txtTongCong.Clear();
            txtSoPhieu.ReadOnly = false;
            txtSoPhieu.Text = new Import_Dao().Import_AutoNumber();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue == null && cbChiNhanh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }

            if (dgrMatHang.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm nào trong phiếu bán");
                return;
            }
            if (txtSoPhieu.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập số phiếu");
                txtSoPhieu.BackColor = Color.Yellow;
                txtSoPhieu.Focus();
                return;
            }
            // gioi han so ngay lap phieu                  
            var result = DateTime.Compare(Config.DateNow.Date.AddDays(-Config.DateAdd), dtNgayLapPhieu.Value.Date);
            if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Hóa đơn được lập quá ngày cho phép, vui lòng liên hệ admin");
                return;
            }

            txtSoPhieu.BackColor = Color.White;
            Import_Dto MyImportItem = new Import_Dto();
            MyImportItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            MyImportItem.Bill_Number = txtSoPhieu.Text.Trim();
            MyImportItem.Number = txtSoHoaDon.Text.Trim();
            if (cboTenNhaCungCap.SelectedValue == null || cboTenNhaCungCap.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên nhà cung cấp");
                cboTenNhaCungCap.Focus();
                return;
            }
            MyImportItem.Provider_ID = (int)cboTenNhaCungCap.SelectedValue;
            if (Common.CheckErrordate(dtNgayLapPhieu.Value) == false)
            {
                MessageBox.Show("Ngày lập phiếu không hợp lệ");
                dtNgayLapPhieu.Focus();
                return;
            }
            MyImportItem.Date_Import = dtNgayLapPhieu.Value;

            if (cboHinhThucThanhToan.SelectedValue == null || cboHinhThucThanhToan.SelectedValue.ToString() == "")
            {
                MessageBox.Show("Hình thức thanh toán không hợp lệ");
                return;
            }
            MyImportItem.Form_Payment = (int)cboHinhThucThanhToan.SelectedValue;
            if (Common.CheckErrordate(dtNgayThanhToan.Value) == false)
            {
                MessageBox.Show("Ngày thanh toán không hợp lệ");
                dtNgayThanhToan.Focus();
                return;
            }

            MyImportItem.Date_Payment = dtNgayThanhToan.Value;
            decimal VAT = 0;
            decimal.TryParse(txtThueVAT.Text.Trim(), out VAT);
            MyImportItem.VAT = VAT;
            MyImportItem.Notes = txtGhiChu.Text.Trim();
            MyImportItem.Staff_ID = Config._UserInfo.UserNameID;
            //if (Config.WarehouseID != int.Parse(dgrMatHang.Rows[0].Cells["colWarehouse_ID"].Value.ToString()))
            //{
            //    MessageBox.Show("Bạn không có quyền quản lý kho này");
            //    return;
            //}       

            if (_Status == 1)
            {
                if (new Import_Dao().Import_CheckNumber(txtSoPhieu.Text.Trim()) == 0)
                {
                    MessageBox.Show("Số phiều này đã tồn tại");
                    txtSoPhieu.BackColor = Color.Yellow;
                    txtSoPhieu.Focus();
                    return;
                }
                // khoi tao phien giao dich
                SqlConnection Myconnection = new SqlConnection(Connection.GetConnectString());
                Myconnection.Open();
                SqlTransaction MyTransaction = Myconnection.BeginTransaction();
                try
                {
                    int Import_ID = new Import_Dao().Import_Insert(MyImportItem, MyTransaction);
                    _Import_ID = Import_ID;
                    // Neu them thanh cong phieu xuat hang bat dau them chi tiet mat hang
                    if (Import_ID != 0)
                    {
                        for (int i = 0; i < dgrMatHang.Rows.Count; i++)
                        {
                            DetailImport_Dto MyDetailImportItem = new DetailImport_Dto();
                            MyDetailImportItem.Product_ID = int.Parse(dgrMatHang.Rows[i].Cells["colProduct_ID"].Value.ToString());
                            MyDetailImportItem.Warehouse_ID = int.Parse(dgrMatHang.Rows[i].Cells["colWarehouse_ID"].Value.ToString());
                            MyDetailImportItem.Quantity = decimal.Parse(dgrMatHang.Rows[i].Cells["colQuantity"].Value.ToString());
                            MyDetailImportItem.Price_Import = decimal.Parse(dgrMatHang.Rows[i].Cells["colPrice"].Value.ToString());
                            decimal PhiVanChuyen = 0;
                            decimal.TryParse(dgrMatHang.Rows[i].Cells["colTransportFee"].Value.ToString(), out PhiVanChuyen);
                            MyDetailImportItem.TransportFee = PhiVanChuyen;
                            decimal CK = 0;
                            decimal.TryParse(dgrMatHang.Rows[i].Cells["colDiscount"].Value.ToString(), out CK);
                            MyDetailImportItem.Discount = CK;
                            MyDetailImportItem.Notes = dgrMatHang.Rows[i].Cells["colNotes"].Value.ToString();
                            MyDetailImportItem.Import_ID = Import_ID;                         
                            int DetailImport_ID = new DetailImprot_Dao().DetailImport_Insert(MyDetailImportItem, MyTransaction);

                        }
                    }
                    MyTransaction.Commit();
                    MessageBox.Show("Lưu thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _Status = 2;
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xẩy ra lỗi trong quá trình xử lý, hệ thống sẽ tự động hủy phiên giao dịch");
                    MyTransaction.Rollback();
                }

            }
            if (_Status == 2)
            {
                MyImportItem.Import_ID = _Import_ID;
                // kiem tra xem nguoi nay co quyen quan ly kho nay khong
                Import_Dto MyItem = new Import_Dao().Import_GetByID(_Import_ID);
                MyImportItem.WarehouseID = MyItem.WarehouseID;
                // khoi tao phien giao dich
                SqlConnection Myconnection = new SqlConnection(Connection.GetConnectString());
                Myconnection.Open();
                SqlTransaction MyTransaction = Myconnection.BeginTransaction();
                //try
                //{
                //    #region xoa danh sach mat hang trong hoa don
                List<DetailImport_Dto> ListImport = new DetailImprot_Dao().DetailImport_GetByImportID(MyImportItem.Import_ID, MyTransaction);
                for (int i = 0; i < ListImport.Count; i++)
                {
                    new DetailImprot_Dao().DetailImport_Delete(ListImport[i].Detail_Import_ID, MyTransaction);
                }
                // #endregion
                int Import_ID = new Import_Dao().Import_Update(MyImportItem, MyTransaction);
                //Cap nhat thanh cong them moi san pham vao phieu
                for (int i = 0; i < dgrMatHang.Rows.Count; i++)
                {
                    DetailImport_Dto MyDetailImportItem = new DetailImport_Dto();
                    MyDetailImportItem.Product_ID = int.Parse(dgrMatHang.Rows[i].Cells["colProduct_ID"].Value.ToString());
                    MyDetailImportItem.Warehouse_ID = int.Parse(dgrMatHang.Rows[i].Cells["colWarehouse_ID"].Value.ToString());
                    MyDetailImportItem.Quantity = decimal.Parse(dgrMatHang.Rows[i].Cells["colQuantity"].Value.ToString());
                    MyDetailImportItem.Price_Import = decimal.Parse(dgrMatHang.Rows[i].Cells["colPrice"].Value.ToString());
                    decimal PhiVanChuyen = 0;
                    decimal.TryParse(dgrMatHang.Rows[i].Cells["colTransportFee"].Value.ToString(), out PhiVanChuyen);
                    MyDetailImportItem.TransportFee = PhiVanChuyen;
                    decimal CK = 0;
                    decimal.TryParse(dgrMatHang.Rows[i].Cells["colDiscount"].Value.ToString(), out CK);
                    MyDetailImportItem.Discount = CK;
                    MyDetailImportItem.Notes = dgrMatHang.Rows[i].Cells["colNotes"].Value.ToString();
                    MyDetailImportItem.Import_ID = Import_ID;                   
                    int DetailImport_ID = new DetailImprot_Dao().DetailImport_Insert(MyDetailImportItem, MyTransaction);
                }

                MyTransaction.Commit();
                MessageBox.Show("Lưu thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _Status = 2;
                // }
                //catch (Exception ex)
                //{
                //    MessageBox.Show("Đã xẩy ra lỗi trong quá trình xử lý, hệ thống sẽ tự động hủy phiên giao dịch");
                //    MyTransaction.Rollback();
                //}
            }

        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (_Import_ID == 0)
            {
                MessageBox.Show("Bạn chưa lưu phiếu bán hàng");
                return;
            }
            else
            {
                DataTable MyTB = new Import_Dao().Import_GetBillByID(_Import_ID);
                if (MyTB.Rows.Count > 0)
                {
                    rptxPhieuMuaHang rpt = new rptxPhieuMuaHang();
                    frView fr = new frView(rpt, MyTB);
                    fr.Show();
                }
                else
                {
                    MessageBox.Show("Chưa có phiểu mua hàng nào");

                }




            }
        }

        private void dgrMatHang_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            if (dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].Value != null && dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].Value.ToString().Trim() != "")
            {
                decimal SoLuong = decimal.Parse(dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].Value.ToString());
                decimal DonGia = decimal.Parse(dgrMatHang.Rows[e.RowIndex].Cells["colPrice"].Value.ToString());
                decimal CK = 0;
                decimal.TryParse(dgrMatHang.Rows[e.RowIndex].Cells["colDiscount"].Value.ToString(), out CK);

                dgrMatHang.Rows[e.RowIndex].Cells["colAmount"].Value = ((SoLuong * DonGia) - ((SoLuong * DonGia) * CK / 100)).ToString();
                if (dgrMatHang.Rows[e.RowIndex].Cells["colPrice"].Value != null && dgrMatHang.Rows[e.RowIndex].Cells["colPrice"].Value.ToString().Trim() != "")
                {
                    dgrMatHang.Rows[e.RowIndex].Cells["colPrice"].Value = string.Format(Config._FormatNumber, decimal.Parse(dgrMatHang.Rows[e.RowIndex].Cells["colPrice"].Value.ToString().Trim()));
                }
                if (dgrMatHang.Rows[e.RowIndex].Cells["colAmount"].Value != null && dgrMatHang.Rows[e.RowIndex].Cells["colAmount"].Value.ToString().Trim() != "")
                {
                    dgrMatHang.Rows[e.RowIndex].Cells["colAmount"].Value = string.Format(Config._FormatNumber, decimal.Parse(dgrMatHang.Rows[e.RowIndex].Cells["colAmount"].Value.ToString().Trim()));

                }

                TongTien();


            }
            else
            {
                dgrMatHang.Rows[e.RowIndex].Cells["colAmount"].Value = 0;
            }

        }

        private void cboTenKhachHang_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtDiaChi.Focus();
            }
        }

        private void txtDiaChi_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtDienThoai.Focus();
            }
        }

        private void txtDienThoai_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtGhiChu.Focus();
            }
        }

        private void txtGhiChu_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

            }
        }

        private void cboHinhThucBan_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboHinhThucThanhToan.Focus();
            }

        }

        private void cboHinhThucThanhToan_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dtNgayThanhToan.Focus();
            }
        }

        private void cboTenMatHang_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboTenkho.Focus();
            }
        }

        private void cboTenkho_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

            }
        }

        private void txtChungLoai_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboDonViTinh.Focus();
            }
        }

        private void cboDonViTinh_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtGhiChuChiTiet.Focus();
            }
        }

        private void txtMoTa_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtDonGia.Focus();
            }
        }

        private void txtDonGia_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void txtSoLuong_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnThemSanPham.Focus();
            }
        }

        private void txtThueVAT_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

            }

        }

        private void btnInPhieuXuatKho_Click(object sender, EventArgs e)
        {
            if (_Import_ID == 0)
            {
                MessageBox.Show("Bạn chưa lưu phiếu bán hàng");
                return;
            }
            else
            {
                DataTable MyTB = new Export_Dao().Export_GetBillByID(_Import_ID);
                if (MyTB.Rows.Count > 0)
                {
                    rptxPhieuBanHang rpt = new rptxPhieuBanHang();
                    frView fr = new frView(rpt, MyTB);
                    fr.Show();
                }
                else
                {
                    MessageBox.Show("Chưa có phiểu bán hàng nào");

                }
            }
        }

        private void frMuaHang_Load(object sender, EventArgs e)
        {
            if (Config._UserInfo.Permission.Contains("Quản lý giá") == false)
            {
                colPrice.Visible = false;
                colAmount.Visible = false;

            }
            Load_CauHinh();
            Load_DanhMuc();

            if (_Status == 2)
            {
                #region"Cau hinh trong truong hop sua"
                txtSoPhieu.ReadOnly = true;
                //cboTenNhaCungCap.Enabled = false;              
                txtDiaChi.ReadOnly = true;
                txtDienThoai.ReadOnly = true;
                #endregion

                DataTable MyTable = new Import_Dao().Import_GetBillByID(_Import_ID);
                if (MyTable.Rows.Count > 0)
                {
                    cbChiNhanh.SelectedValue = (int)MyTable.Rows[0]["ChiNhanhID"];
                    cboTenNhaCungCap.SelectedValue = (int)(MyTable.Rows[0]["Provider_ID"]);
                    cboHinhThucThanhToan.SelectedValue = (int)(MyTable.Rows[0]["Form_Payment"]);
                    txtSoPhieu.Text = MyTable.Rows[0]["Bill_Number"].ToString();
                    txtThueVAT.Text = MyTable.Rows[0]["VAT"].ToString();
                    dtNgayLapPhieu.Value = (DateTime)(MyTable.Rows[0]["Date_Import"]);
                    dtNgayThanhToan.Value = (DateTime)(MyTable.Rows[0]["Date_Payment"]);
                    txtGhiChu.Text = MyTable.Rows[0]["Notes"].ToString();
                    txtSoHoaDon.Text = MyTable.Rows[0]["Number"].ToString();

                    // load tung dong
                    for (int i = 0; i < MyTable.Rows.Count; i++)
                    {
                        dgrMatHang.Rows.Add(i + 1, MyTable.Rows[i]["Product_ID"].ToString(), MyTable.Rows[i]["Product_Name"].ToString()
                        , MyTable.Rows[i]["Warehouse_ID"].ToString(), MyTable.Rows[i]["Warehouse_Name"].ToString()
                        , MyTable.Rows[i]["CategoryName_Li"].ToString(), MyTable.Rows[i]["Unit_ID"].ToString(), MyTable.Rows[i]["Unit_Name"]
                        , MyTable.Rows[i]["Quantity"].ToString(), MyTable.Rows[i]["Price_Import"]
                        , MyTable.Rows[i]["Discount"].ToString(), 0
                        , MyTable.Rows[i]["TransportFee"].ToString()
                        , MyTable.Rows[i]["DetailNotes"].ToString()
                        , MyTable.Rows[i]["LotNumberID"].ToString());

                        decimal SoLuong = decimal.Parse(dgrMatHang.Rows[i].Cells["colQuantity"].Value.ToString());
                        decimal DonGia = decimal.Parse(dgrMatHang.Rows[i].Cells["colPrice"].Value.ToString());
                        decimal CK = 0; decimal.TryParse(dgrMatHang.Rows[i].Cells["colDiscount"].Value.ToString(), out CK);
                        decimal ThanhTien = SoLuong * DonGia;
                        CK = ThanhTien * CK / 100;
                        dgrMatHang.Rows[i].Cells["colAmount"].Value = ThanhTien - CK;

                        if (dgrMatHang.Rows[i].Cells["colPrice"].Value != null && dgrMatHang.Rows[i].Cells["colPrice"].Value.ToString().Trim() != "")
                        {
                            dgrMatHang.Rows[i].Cells["colPrice"].Value = string.Format(Config._FormatNumber, decimal.Parse(dgrMatHang.Rows[i].Cells["colPrice"].Value.ToString().Trim()));
                        }
                        if (dgrMatHang.Rows[i].Cells["colAmount"].Value != null && dgrMatHang.Rows[i].Cells["colAmount"].Value.ToString().Trim() != "")
                        {
                            dgrMatHang.Rows[i].Cells["colAmount"].Value = string.Format(Config._FormatNumber, decimal.Parse(dgrMatHang.Rows[i].Cells["colAmount"].Value.ToString().Trim()));

                        }
                        TongTien();

                    }


                }



            }
        }

        private void cboHinhThucThanhToan_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frNhaCungCap fr = new frNhaCungCap(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_NhaCungCap();
            if (cboTenNhaCungCap.Items.Count > 0)
            {
                try
                {
                    cboTenNhaCungCap.SelectedIndex = cboTenNhaCungCap.Items.Count - 1;
                }
                catch (Exception ex)
                { }

            }
        }

        private void btnThemMH_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Nhập mã sản phẩm") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            frMatHang fr = new frMatHang(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_DonViTinh();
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

        private void txtChieuKhau_TextChanged(object sender, EventArgs e)
        {
            if (txtDonGia.Text.Trim() != "" && txtSoLuong.Text.Trim() != "")
            {
                decimal DonGia = 0;
                decimal SoLuong = 0;
                decimal CK = 0;
                if (decimal.TryParse(txtDonGia.Text.Trim(), out DonGia) == false)
                {
                    MessageBox.Show("Đơn gia phải là kiểu tiền tệ");
                    return;
                }
                if (decimal.TryParse(txtSoLuong.Text.Trim(), out SoLuong) == false)
                {
                    MessageBox.Show("Số lượng không hợp lệ");
                    return;
                }
                if (decimal.TryParse(txtChieuKhau.Text.Trim(), out CK) == false)
                {
                    CK = 0;
                }
                decimal ThanhTien = 0;
                ThanhTien = DonGia * SoLuong;
                CK = ThanhTien * CK / 100;
                txtThanhTien.Text = (ThanhTien - CK).ToString();
            }
        }

        private void txtMaVach_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtMaVach.Text.Trim() != "")
                {
                    txtSoLuong.Focus();
                }
                //else
                //{
                //    cboTenMatHang.Focus();
                //}
            }
        }

        private void txtMaVach_Leave(object sender, EventArgs e)
        {
            if (txtMaVach.Text.Trim() != "")
            {
                Product_Dto MyProduct = new Product_Dao().Product_GetByBarcode(txtMaVach.Text.Trim());
                if (MyProduct != null)
                {
                    cboTenMatHang.SelectedValue = MyProduct.Product_ID;
                }
            }
        }

        private void btnCaculator_Click(object sender, EventArgs e)
        {
            if (cltorBanHang.Visible == false)
            {
                cltorBanHang.Visible = true;
                cltorBanHang.Focus();
            }
            else
            {
                txtSoLuong.Text = cltorBanHang.Value.ToString();
                cltorBanHang.Visible = false;

            }
        }

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                Load_NhaCungCap();
                Load_MatHang();
                Load_Kho();
            };
        }

        private void txtPhiVanChuyen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Delete && e.KeyChar != ',')
                e.Handled = true;
        }

        private void txtPhiVanChuyen_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtPhiVanChuyen.Text.Trim() == "")
                {
                    return;
                }
                txtPhiVanChuyen.Text = string.Format(Config._FormatNumber, decimal.Parse(txtPhiVanChuyen.Text.Trim()));
                txtPhiVanChuyen.SelectionStart = txtPhiVanChuyen.Text.Length;
            }
            catch (Exception) { }
        }
    }
}
