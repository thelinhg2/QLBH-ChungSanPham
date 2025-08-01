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
using DevExpress.XtraEditors.Controls;
using System.Globalization;
using Newtonsoft.Json.Linq;

namespace QuanLyBanHang_New
{
    public partial class frBanhang : DevComponents.DotNetBar.Office2007Form
    {
        int _Price_ID = 0;
        int _Export_ID = 0;
        int _Status = 1;
        bool IsPostBack = true;
        Product_Dto _MyProduct = null;
        List<DetailExport_Dto> _lstDetailExport = null;
        List_Dto _objCongThucGiaCong = null;
        int _Unit = 0;
        List<string> _lstProductName = new List<string>();
        double _tongTien = 0;
        public frBanhang()
        {
            InitializeComponent();

        }
        public frBanhang(int Export_ID, int Status)
        {
            InitializeComponent();
            _Status = Status;
            _Export_ID = Export_ID;
        }

        private void frBanhang_Load(object sender, EventArgs e)
        {
            Load_CauHinh();
            Load_DanhMuc();
            cboTenkho.Nodes.Clear();
            //cboTenkho.Enabled = false; 
            if (_Status == 2)
            {
                #region"Cau hinh trong truong hop sua"
                txtSoPhieu.ReadOnly = true;
                //cboTenKhachHang.Enabled = false;
                cboHinhThucBan.Enabled = true;
                cboHinhThucThanhToan.Enabled = true;
                dtNgayGiao.Enabled = true;
                if (Config._UserInfo.IsAdmin != true)
                {
                    dtNgayLapPhieu.Enabled = false;
                }
                else
                {
                    dtNgayLapPhieu.Enabled = true;
                }
                dtHanThanhToan.Enabled = true;
                txtDiaChi.ReadOnly = true;
                txtDienThoai.ReadOnly = true;
                cboTenMatHang.Enabled = true;
                cboDonViTinh.Enabled = true;
                txtGhiChuChiTiet.ReadOnly = false;
                txtSoLuong.ReadOnly = false;
                txtDonGia.ReadOnly = false;
                txtThanhTien.ReadOnly = false;
                btnThemSanPham.Visible = true;
                btnXoaSanPham.Visible = true;
                dgrMatHang.ReadOnly = false;
                txtThueVAT.ReadOnly = false;

                #endregion

                DataTable MyTable = new Export_Dao().Export_GetBillByID(_Export_ID);
                if (MyTable.Rows.Count > 0)
                {
                    _lstDetailExport = new List<DetailExport_Dto>();
                    cbChiNhanh.SelectedValue = (int)MyTable.Rows[0]["ChiNhanhID"];
                    cboTenKhachHang.SelectedValue = (int)(MyTable.Rows[0]["Customer_ID"]);
                    cboHinhThucThanhToan.SelectedValue = (int)(MyTable.Rows[0]["Form_Payment"]);
                    txtSoPhieu.Text = MyTable.Rows[0]["Bill_Number"].ToString();
                    txtThueVAT.Text = MyTable.Rows[0]["VAT"].ToString();
                    dtNgayGiao.Value = (DateTime)(MyTable.Rows[0]["Date_Delivery"]);
                    dtNgayLapPhieu.Value = (DateTime)(MyTable.Rows[0]["Date_Export"]);
                    dtHanThanhToan.Value = (DateTime)(MyTable.Rows[0]["Date_Payment"]);
                    txtGhiChu.Text = MyTable.Rows[0]["Notes"].ToString();
                    // load tung dong
                    for (int i = 0; i < MyTable.Rows.Count; i++)
                    {
                        DetailExport_Dto objDetailExport = new DetailExport_Dto();
                        objDetailExport.Product_ID = (int)MyTable.Rows[i]["Product_ID"];
                        objDetailExport.Warehouse_ID = (int)MyTable.Rows[i]["Warehouse_ID"];
                        objDetailExport.Quantity = (decimal)MyTable.Rows[i]["Quantity"];
                        objDetailExport.UnitExChange = float.Parse(MyTable.Rows[i]["UnitExChange"].ToString());
                        _lstDetailExport.Add(objDetailExport);
                        dgrMatHang.Rows.Add(i + 1
                        , MyTable.Rows[i]["Product_ID"].ToString()
                        , MyTable.Rows[i]["Product_Name"].ToString()
                        , MyTable.Rows[i]["Warehouse_ID"].ToString()
                        , MyTable.Rows[i]["Warehouse_Name"].ToString()
                        , MyTable.Rows[i]["DetailNotes"].ToString()
                        , MyTable.Rows[i]["Unit_ID"].ToString()
                        , MyTable.Rows[i]["Unit_Name"]
                        , string.Format(Config._FormatNumber_Dynamic
                        , (decimal)MyTable.Rows[i]["Quantity"])
                        , MyTable.Rows[i]["Price_Export"]
                        , MyTable.Rows[i]["Discount"].ToString(), 0
                        , MyTable.Rows[i]["CategoryName_Li"].ToString()
                        , MyTable.Rows[i]["UnitExChange"].ToString()
                        , MyTable.Rows[i]["Recipe"].ToString()
                        , MyTable.Rows[i]["Loss"].ToString()
                        );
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
                    List<Receipt_Dto> lstReceipt = new Receipt_Dao().GetByExportID(_Export_ID);
                    if (lstReceipt.Count > 0)
                    {
                        txtThanhToan.Text = lstReceipt[0].Amount.ToString();
                    }
                    decimal NoCu = 0;
                    decimal TongCong = 0;
                    decimal ThanhToan = 0;
                    decimal.TryParse(txtNoCu.Text, out NoCu);
                    decimal.TryParse(txtTongCong.Text, out TongCong);
                    decimal.TryParse(txtThanhToan.Text, out ThanhToan);
                    txtNoCu.Text = (NoCu + ThanhToan - TongCong).ToString();
                }
            }

        }
        private void Load_CauHinh()
        {
            txtDonGia.MaxLength = Config._MaxDecimal;
            txtSoLuong.MaxLength = Config._MaxInt;
            txtThueVAT.MaxLength = Config._MaxInt;
            txtChietKhau.MaxLength = Config._MaxInt;

        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_DanhMuc()
        {
            LoadChiNhanh();
            txtSoPhieu.Text = new Export_Dao().Export_AutoNumber(Config.ChiNhanhID);
            Load_HinhThucBanHang();
            Load_HinhThucThanhToan();
            Load_LoaiSanPham();
            dtNgayGiao.Value = Config.DateNow;
            dtNgayLapPhieu.Value = Config.DateNow;
            dtHanThanhToan.Value = Config.DateNow;
            txtTenNhanVien.Text = Config._UserInfo.UserName;
        }

        private void Load_NhomHang()
        {
            List<List_Dto> lstNhomHang = new List<List_Dto>();
            List_Dto obj = new List_Dto();
            obj.ID = 0;
            obj.ListName = "-----";
            lstNhomHang = new List_Dao().List_GetByTypeList_ID(93, true, "", (int)cbChiNhanh.SelectedValue);
            lstNhomHang.Insert(0, obj);
            cboNhomHang.DisplayMember = "ListName";
            cboNhomHang.ValueMember = "ID";
            cboNhomHang.DataSource = lstNhomHang;
        }
        private void Load_HinhThucBanHang()
        {
            cboHinhThucBan.DisplayMember = "ListName";
            cboHinhThucBan.ValueMember = "ID";
            cboHinhThucBan.DataSource = new List_Dao().List_GetByTypeList_ID(94, true);
        }
        private void Load_HinhThucThanhToan()
        {
            cboHinhThucThanhToan.DisplayMember = "ListName";
            cboHinhThucThanhToan.ValueMember = "ID";
            cboHinhThucThanhToan.DataSource = new List_Dao().List_GetByTypeList_ID(95, true, "", 0, true);
        }
        private void Load_DonViTinh()
        {
            cboDonViTinh.DisplayMember = "ListName";
            cboDonViTinh.ValueMember = "ID";
            cboDonViTinh.DataSource = new List_Dao().List_GetByTypeList_ID(92, true);
            cboDonViTinh.SelectedValue = 0;
            cboDonViTinh.Text = "[Chọn ĐVT]";
        }
        private void Load_LoaiSanPham()
        {
            List<List_Dto> listLoaiSanPham = new List_Dao().List_GetByTypeList_ID(105, true);
            for (int i = 0; i < listLoaiSanPham.Count; i++)
            {
                listLoaiSanPham[i].ListName = listLoaiSanPham[i].ListName + " - " + listLoaiSanPham[i].UnitExChange;
            }
            cboLoaiSanPham.DataSource = listLoaiSanPham;
            cboLoaiSanPham.DisplayMember = "ListName";
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.SelectedValue = 0;
            cboLoaiSanPham.Text = "[Chọn loại sản phẩm]";

        }

        private void Load_Kho()
        {
            cboTenkho.DisplayMembers = "Warehouse_Name";
            cboTenkho.ValueMember = "Warehouse_ID";
            cboTenkho.DataSource = new Warehouse_Dao().Warehouse_GetByIds(Config._UserInfo.WarehouseID);
        }
        private void Load_KhachHang()
        {
            List<Customer_Dto> listCustomer = new List<Customer_Dto>();
            DataTable mytb = new Customer_Dao().Customer_GetMaByChiNhanhID((int)cbChiNhanh.SelectedValue);
            cboTenKhachHang.DisplayMember = "Customer_Name";
            cboTenKhachHang.ValueMember = "Customer_ID";
            cboTenKhachHang.DataSource = mytb;
            cboTenKhachHang.SelectedValue = 0;
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtNoCu.Clear();
            txtTongPhaiThanhToan.Clear();
        }
        private void Load_MatHang()
        {
            int nhomhang = 0;
            if (cboNhomHang.SelectedValue != null)
            {
                nhomhang = (int)cboNhomHang.SelectedValue;
            }
            _lstProductName.Clear();
            if (cboNhomHang.SelectedValue != null && cboNhomHang.SelectedIndex > -1)
            {
                DataTable tbProductName = new Product_Dao().GetNames((int)cboNhomHang.SelectedValue, 0, (int)cbChiNhanh.SelectedValue);
                if (tbProductName != null && tbProductName.Rows.Count > 0)
                {
                    for (int i = 0; i < tbProductName.Rows.Count; i++)
                    {
                        _lstProductName.Add(tbProductName.Rows[i]["Product_Name"].ToString());
                    }
                }
                cboTenMatHang.DisplayMember = "Product_Name";
                cboTenMatHang.ValueMember = "Product_ID";
                cboTenMatHang.DataSource = tbProductName;
                cboTenMatHang.SelectedValue = 0;
                cboTenMatHang.Text = "[Chọn mặt hàng]";
                txtGhiChuChiTiet.Clear();
                txtDonGia.Clear();
            }
        }


        private void Clear_SanPham()
        {
            cboTenMatHang.SelectedValue = 0;
            cboDonViTinh.SelectedValue = 0;
            cboDonViTinh.Text = "[Chọn ĐVT]";
            cboLoaiSanPham.SelectedValue = 0;
            cboLoaiSanPham.Text = "";
            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtThanhTien.Clear();
            txtChietKhau.Clear();
            txtGhiChuChiTiet.Clear();
            _MyProduct = null;
            _objCongThucGiaCong = null;
            grdTinhTon.Rows.Clear();
            _Unit = 0;
            if (txtMaVach.Text.Trim() != "")
            {
                txtMaVach.Clear();
                txtMaVach.Focus();
            }
            else
            {
                txtMaVach.Clear();
                cboTenMatHang.Focus();
            }


        }
        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            #region "Kiem tra khach hàng co chưa nếu chưa thì thêm mới"
            Customer_Dto MyCustomerItem = new Customer_Dto();
            if (cboTenKhachHang.SelectedValue == null || cboTenKhachHang.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Khách hàng chưa tồn tại bạn phải thêm mới khách hàng");
                cboTenKhachHang.Focus();
                return;
            }

            if (cboHinhThucBan.SelectedValue == null || cboHinhThucBan.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn HT bán");
                cboHinhThucBan.Focus();
                return;
            }
            MyCustomerItem.Group_Customer = (int)cboHinhThucBan.SelectedValue;

            #endregion
            #region "Kiem tra san pham"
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

            if (cboHinhThucBan.SelectedValue == null || cboHinhThucBan.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn HT bán");
                cboHinhThucBan.Focus();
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

            if (txtSoLuong.Text.Trim() == "" || decimal.Parse(txtSoLuong.Text) < 0)
            {
                MessageBox.Show("Bạn chưa chọn số lượng");
                txtSoLuong.BackColor = Color.Yellow;
                txtSoLuong.Focus();
                return;
            }

            txtSoLuong.BackColor = Color.White;
            decimal soluong = decimal.Parse(txtSoLuong.Text);
            if (_MyProduct.Unit != (int)cboDonViTinh.SelectedValue)
            {
                soluong = soluong / (decimal)_MyProduct.UnitExchange;
            }
            string[] kiemtra = CheckTonKho((int)cboTenMatHang.SelectedValue, cboTenkho.SelectedValue.ToString(), soluong).Split('|');
            if (kiemtra[0] == "0")
            {
                MessageBox.Show("Kho không đủ số lương, số lượng hiện tại: " + kiemtra[1]);
                return;
            }
            #endregion
            ThemSanPham();
            TongTien();
          
            if (Config.CapNhatGiaMoiNhat == true)
            {
                if(_objCongThucGiaCong==null || _objCongThucGiaCong.Notes.Contains("K")==false)
                {
                    Update_Price((int)cboTenMatHang.SelectedValue, (int)cboHinhThucBan.SelectedValue);
                }    
                
            }

            Clear_SanPham();
        }

        private string CheckTonKho(int productid, string WarehouseID, decimal quantity = 0)
        {
            string result = "1|0";
            if (Config.AmKho == false)
            {
                result = "0|0";
                List<Inventories_Dto> MyInventories = new Inventories_Dao().Inventoris_GetByProduct_ID(productid, WarehouseID, (int)cbChiNhanh.SelectedValue);
                if (MyInventories == null || MyInventories.Count < 1)
                    return result;
                if (MyInventories[0].Quantity < TotalProduct(productid, int.Parse(WarehouseID)) + quantity)
                {
                    result = "0|" + MyInventories[0].Quantity;
                }
                else
                {
                    result = "1|" + MyInventories[0].Quantity;
                }
            }

            return result;
        }
        private void Update_Price(int Product_ID, int Price_Name)
        {
            Price_Dto MyPriceItem = new Price_Dao().Price_GetByProduct_ID(Product_ID, Price_Name);
            if (MyPriceItem != null)
            {
                MyPriceItem.Price = decimal.Parse(txtDonGia.Text);
                new Price_Dao().Price_Update(MyPriceItem);
            }
            else
            {
                Price_Dto MyPrice = new Price_Dto();
                MyPrice.Price = decimal.Parse(txtDonGia.Text);
                MyPrice.Price_Name = Price_Name;
                MyPrice.Product_ID = Product_ID;
                new Price_Dao().Price_Insert(MyPrice);
            }
        }
        private decimal TotalProduct(int Product_ID, int WarehouseID)
        {
            decimal TotalQuatity = 0;
            if (dgrMatHang.Rows.Count > 0)
            {
                for (int i = 0; i < dgrMatHang.Rows.Count; i++)
                {
                    if (dgrMatHang.Rows[i].Cells["colProduct_ID"].Value.ToString() == Product_ID.ToString() && int.Parse(dgrMatHang.Rows[i].Cells["colWarehouse_ID"].Value.ToString()) == WarehouseID)
                    {
                        decimal quantity = decimal.Parse(dgrMatHang.Rows[i].Cells["colQuantity"].Value.ToString());
                        decimal uniExChange = decimal.Parse(dgrMatHang.Rows[i].Cells["colUnitExChange"].Value.ToString());
                        decimal loss = decimal.Parse(dgrMatHang.Rows[i].Cells["colLoss"].Value.ToString());
                        TotalQuatity += quantity * loss / uniExChange;
                    }
                }
            }
            return TotalQuatity;
        }
        private void ThemSanPham()
        {
            string congthuctinh = "";
            // List_Dto listItem = new List_Dao().List_GetByID(_MyProduct.Category);
            string CategoryName = "";
            //if (listItem != null)
            //{
            //    CategoryName = listItem.ListName;
            //}
            //// Nếu là tôn thì dùng công thức quy đổi riêng, nếu ko thì quy đổi theo đơn vị thiết lập sẵn
            float UnitExChange = 1;
            float Loss = 1;
            if (cboLoaiSanPham.SelectedValue != null && cboLoaiSanPham.SelectedValue.ToString() != "0")
            {
                List_Dto objLoss = new List_Dao().List_GetByID((int)cboLoaiSanPham.SelectedValue);
                _objCongThucGiaCong = objLoss;
                UnitExChange = objLoss.UnitExChange;
                congthuctinh = objLoss.Notes;
                if (objLoss.Notes.Contains("CongThuc"))
                {
                    var objCongThuc = JObject.Parse(objLoss.Notes);
                    UnitExChange = (float)objCongThuc["TyLeQuyDoi"];
                    Loss = (float)objCongThuc["HeSoTruKho"];
                    CategoryName = objCongThuc["Ma"] + "";

                }
                else if ((objLoss.Notes + "").ToLower() == "trừ vào kho")
                {
                    // neu khong tru he so gia cong vao kho ma chi tinh tien thi giam so luong bang ty le hao hut
                    Loss = objLoss.UnitExChange;
                }
            }
            else
            {
                // kiem tra neu don vi xuat bang don vi ban thi set don vi quy doi la 1 neu khong thi su dung don vi quy doi
                if (_MyProduct.Unit == (int)cboDonViTinh.SelectedValue)
                {
                    UnitExChange = 1;
                    congthuctinh = "Cùng đơn vị";
                }
                else
                {
                    if (_MyProduct.UnitExchange > 0)
                    {
                        UnitExChange = _MyProduct.UnitExchange;
                        congthuctinh = "Khác đơn vị";
                    }
                }

            }
            if (dgrMatHang.Rows.Count == 0)
            {
                dgrMatHang.Rows.Add(dgrMatHang.Rows.Count + 1, cboTenMatHang.SelectedValue.ToString(), _MyProduct.Product_Name + CategoryName
                , (int)cboTenkho.SelectedValue, cboTenkho.Text.Trim(), txtGhiChuChiTiet.Text.Trim()
                , (int)cboDonViTinh.SelectedValue, cboDonViTinh.Text, txtSoLuong.Text.Trim()
                , txtDonGia.Text.Trim(), txtChietKhau.Text.Trim(), txtThanhTien.Text.Trim(), CategoryName, UnitExChange, congthuctinh, Loss);
            }
            else
            {
                int Product_ID = (int)cboTenMatHang.SelectedValue;
                int Warehouse_ID = (int)cboTenkho.SelectedValue;
                string Ghichuchitiet = txtGhiChuChiTiet.Text.Trim();
                dgrMatHang.Rows.Add(dgrMatHang.Rows.Count + 1, cboTenMatHang.SelectedValue.ToString(), _MyProduct.Product_Name + CategoryName
              , (int)cboTenkho.SelectedValue, cboTenkho.Text.Trim(), txtGhiChuChiTiet.Text.Trim()
              , (int)cboDonViTinh.SelectedValue, cboDonViTinh.Text, txtSoLuong.Text.Trim()
              , txtDonGia.Text.Trim(), txtChietKhau.Text.Trim(), txtThanhTien.Text.Trim(), CategoryName, UnitExChange, congthuctinh, Loss);
            }

        }
        private void TongTien()
        {
            decimal TongTien = 0;
            if (dgrMatHang.Rows.Count > 0)
            {
                foreach (DataGridViewRow rows in dgrMatHang.Rows)
                {
                    TongTien += decimal.Parse(rows.Cells["colAmount"].Value.ToString());
                }

                txtTongTien.Text = TongTien.ToString();
            }

        }

        private void cboTenSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboDonViTinh.DataSource = null;
            if (cboTenMatHang.SelectedValue != null && cboTenMatHang.SelectedIndex > -1)
            {
                Product_Dto MyProdcutItem = new Product_Dao().Product_GetByID((int)cboTenMatHang.SelectedValue);
                _MyProduct = MyProdcutItem;
                if (MyProdcutItem == null)
                    return;
                if (Config.GhiNhoChietKhau == true)
                {
                    txtChietKhau.Text = MyProdcutItem.Discount.ToString();
                }

                List<Inventories_Dto> MyInventories = new Inventories_Dao().Inventoris_GetByProduct_ID((int)cboTenMatHang.SelectedValue, Config._UserInfo.WarehouseID, (int)cbChiNhanh.SelectedValue);
                if (MyInventories.Count > 0)
                {
                    cboTenkho.DisplayMembers = "Warehouse_Name,Quantity";
                    cboTenkho.ValueMember = "Warehouse_ID";
                    cboTenkho.DataSource = MyInventories;
                }
                else
                {
                    DataTable Mytb = new Warehouse_Dao().Warehouse_GetByIds(Config._UserInfo.WarehouseID, (int)cbChiNhanh.SelectedValue);
                    cboTenkho.DisplayMembers = "Warehouse_Name";
                    cboTenkho.ValueMember = "Warehouse_ID";
                    cboTenkho.DataSource = Mytb;

                }
                // Set đơn vị tính nếu đơn vị xuất được thiết lập thì tiến hành thiết lập quy đổi
                string IdsDonViTinh = MyProdcutItem.Unit.ToString();
                if (MyProdcutItem != null && MyProdcutItem.UnitExport != 0)
                {
                    IdsDonViTinh = IdsDonViTinh + " " + MyProdcutItem.UnitExport;
                }
                List<List_Dto> lstDonViTinh = new List_Dao().List_GetByTypeList_ID(92, true, IdsDonViTinh);
                cboDonViTinh.DisplayMember = "ListName";
                cboDonViTinh.ValueMember = "ID";
                cboDonViTinh.DataSource = lstDonViTinh;
                if (lstDonViTinh != null && lstDonViTinh.Count > 0)
                {
                    if (MyProdcutItem.IsUnitImport == false && MyProdcutItem.UnitExport > 0)
                    {
                        cboDonViTinh.SelectedValue = MyProdcutItem.UnitExport;
                    }
                    else
                    {
                        cboDonViTinh.SelectedValue = MyProdcutItem.Unit;
                    }
                }

                if (cboHinhThucBan.SelectedValue == null || cboHinhThucBan.SelectedValue.ToString().Trim() == "")
                    return;
                Price_Dto MyPriceItem = new Price_Dao().Price_GetByProduct_ID((int)cboTenMatHang.SelectedValue, (int)cboHinhThucBan.SelectedValue);
                if (MyPriceItem != null)
                {
                    _Price_ID = MyPriceItem.price_ID;
                    txtDonGia.Text = string.Format(Config._FormatNumber_Dynamic, MyPriceItem.Price);
                }
                else
                {
                    txtDonGia.Clear();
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
                    if (decimal.TryParse(txtChietKhau.Text.Trim(), out CK) == false)
                    {
                        CK = 0;
                    }
                    decimal ThanhTien = 0;
                    ThanhTien = DonGia * SoLuong;
                    CK = ThanhTien * CK / 100;
                    txtThanhTien.Text = (ThanhTien - CK).ToString();

                }

            }
            catch (Exception)
            {
            }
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

        private void cboHinhThucBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTenMatHang.SelectedValue != null && cboTenMatHang.SelectedValue.ToString().Trim() != "" && cboHinhThucBan.SelectedValue != null && cboHinhThucBan.SelectedValue.ToString().Trim() != "")
                if (cboTenMatHang.SelectedValue != null && cboTenMatHang.SelectedValue.ToString().Trim() != "" && cboHinhThucBan.SelectedValue != null && cboHinhThucBan.SelectedValue.ToString().Trim() != "")
                {
                    Price_Dto MyPriceItem = new Price_Dao().Price_GetByProduct_ID((int)cboTenMatHang.SelectedValue, (int)cboHinhThucBan.SelectedValue);
                    if (MyPriceItem != null)
                    {

                        txtDonGia.Text = MyPriceItem.Price.ToString();
                    }
                    else
                    {
                        txtDonGia.Clear();
                    }
                }
                else
                {
                    txtDonGia.Clear();
                }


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
                cboTenkho.Nodes.Clear();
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
                    decimal TruVaoTong = 0;
                    decimal.TryParse(txtTruVaoTong.Text, out TruVaoTong);
                    decimal VAT = 0;
                    decimal TongTien = 0;
                    decimal.TryParse(txtThueVAT.Text.Trim(), out VAT);
                    decimal.TryParse(txtTongTien.Text.Trim(), out TongTien);
                    txtTongCong.Text = (TongTien + (TongTien * VAT) / 100 - TruVaoTong).ToString();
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
                decimal TongCong = 0, NoCu = 0;
                decimal.TryParse(txtNoCu.Text, out NoCu);
                decimal.TryParse(txtTongCong.Text, out TongCong);
                txtTongPhaiThanhToan.Text = (TongCong + NoCu).ToString();
                txtTongCong.Text = string.Format(Config._FormatNumber, decimal.Parse(txtTongCong.Text.Trim()));
                txtTongCong.SelectionStart = txtTongCong.Text.Length;


            }
            catch (Exception) { }
        }

        private void cboTenKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTenKhachHang.SelectedValue != null && cbChiNhanh.SelectedIndex > -1 && cboTenKhachHang.SelectedIndex > -1)
            {
                Customer_Dto MyCustomerItem = new Customer_Dao().Customer_GetByID((int)cboTenKhachHang.SelectedValue);
                if (MyCustomerItem == null)
                    return;
                txtDiaChi.Text = MyCustomerItem.Address;
                txtDienThoai.Text = MyCustomerItem.NumberPhone;
                DataTable DebtsTb = new Debts_Dao().Debts_GetAllCustomer((int)cboTenKhachHang.SelectedValue);
                if (DebtsTb != null && DebtsTb.Rows.Count > 0)
                {
                    txtNoCu.Text = DebtsTb.Rows[0]["TotalDebts"].ToString();
                }
            }

        }

        private void cboTenKhachHang_Leave(object sender, EventArgs e)
        {
            if (cboTenKhachHang.SelectedValue == null || cboTenKhachHang.SelectedValue.ToString().Trim() == "")
            {
                txtDienThoai.Clear();
                txtDiaChi.Clear();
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
                if (decimal.TryParse(txtChietKhau.Text.Trim(), out CK) == false)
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
                decimal.TryParse(txtThueVAT.Text.Trim(), out VAT);
                decimal.TryParse(txtTongTien.Text.Trim(), out TongTien);
                txtTongCong.Text = (TongTien + (TongTien * VAT) / 100).ToString();
            }
        }

        private void cboTenMatHang_Enter(object sender, EventArgs e)
        {
            txtSoLuong.Clear();
            txtThanhTien.Clear();
        }
        private void Clear_HoaDonBanHang()
        {


        }
        private void btnTaomoi_Click(object sender, EventArgs e)
        {
            #region"Cau hinh trong truong hop sua"
            txtSoPhieu.ReadOnly = false; ;
            cboTenKhachHang.Enabled = true;
            cboHinhThucBan.Enabled = true;
            cboHinhThucThanhToan.Enabled = true;

            dtNgayGiao.Enabled = true;
            dtNgayLapPhieu.Enabled = true;
            dtHanThanhToan.Enabled = true;
            txtDiaChi.ReadOnly = false;
            txtDienThoai.ReadOnly = false;
            cboTenMatHang.Enabled = true;
            cboTenkho.Enabled = true;
            // cboDonViTinh.Enabled = true;         
            txtGhiChuChiTiet.ReadOnly = false;
            txtSoLuong.ReadOnly = false;
            txtDonGia.ReadOnly = false;
            txtThanhTien.ReadOnly = false;
            txtThueVAT.ReadOnly = false;
            dgrMatHang.ReadOnly = false;
            txtGhiChu.ReadOnly = false;
            #endregion
            _Status = 1;
            _Export_ID = 0;
            cboTenKhachHang.SelectedValue = 0;
            cboTenKhachHang.Text = "";
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            cboTenMatHang.SelectedValue = 0;
            cboTenMatHang.Text = "[Chọn mặt hàng]";
            cboTenKhachHang.Text = "";
            cboDonViTinh.SelectedValue = 0;
            cboDonViTinh.Text = "[Chọn ĐVT]";
            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtThanhTien.Clear();
            txtGhiChuChiTiet.Clear();
            txtGhiChu.Clear();
            txtMaVach.Clear();
            txtChietKhau.Clear();
            btnThemSanPham.Visible = true;
            btnXoaSanPham.Visible = true;
            while (dgrMatHang.Rows.Count > 0)
            {
                dgrMatHang.Rows.RemoveAt(0);
            }
            txtTongTien.Clear();
            txtThueVAT.Clear();
            txtTongCong.Clear();
            txtTongPhaiThanhToan.Clear();
            txtThanhToan.Clear();
            txtSoPhieu.ReadOnly = true;
            txtSoPhieu.Text = new Export_Dao().Export_AutoNumber(Config.ChiNhanhID);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            Export_Dto MyExportItem = new Export_Dto();
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedValue.ToString() == null)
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

            if (txtTruVaoTong.Text.Trim() != "" && decimal.Parse(txtTruVaoTong.Text) > 0)
            {
                if (txtGhiChu.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa ghi chú lý do trừ vào hóa đơn");
                    txtGhiChu.BackColor = Color.Yellow;
                    txtGhiChu.Focus();
                    return;
                }
            }
            if (_Status == 2 && txtGhiChu.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập lý do sửa hóa đơn");
                txtGhiChu.BackColor = Color.Yellow;
                txtGhiChu.Focus();
                return;
            }

            txtSoPhieu.BackColor = Color.White;
            MyExportItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            MyExportItem.Bill_Number = txtSoPhieu.Text.Trim();
            if (cboTenKhachHang.SelectedValue == null || cboTenKhachHang.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên khách hàng");
                cboTenKhachHang.Focus();
                return;
            }
            MyExportItem.Customer_ID = (int)cboTenKhachHang.SelectedValue;

            MyExportItem.Date_Export = dtNgayLapPhieu.Value;
            if (cboHinhThucBan.SelectedValue == null || cboHinhThucBan.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Hình thức bán không hợp lệ");
                cboHinhThucBan.Focus();
                return;
            }
            MyExportItem.Form_Payment = (int)cboHinhThucBan.SelectedValue;
            if (cboHinhThucThanhToan.SelectedValue == null || cboHinhThucThanhToan.SelectedValue.ToString() == "")
            {
                MessageBox.Show("Hình thức thanh toán không hợp lệ");
                cboHinhThucThanhToan.Focus();
                return;
            }
            MyExportItem.Form_Payment = (int)cboHinhThucThanhToan.SelectedValue;
            if (Common.CheckErrordate(dtHanThanhToan.Value) == false)
            {
                MessageBox.Show("Ngày thanh toán không hợp lệ");
                dtHanThanhToan.Focus();
                return;
            }
            MyExportItem.Date_Payment = dtHanThanhToan.Value;
            if (Common.CheckErrordate(dtNgayGiao.Value) == false)
            {
                MessageBox.Show("Ngày giao hàng không hợp lệ");
                dtNgayGiao.Focus();
                return;
            }

            MyExportItem.Date_Delivery = dtNgayGiao.Value;
            decimal VAT = 0;
            decimal.TryParse(txtThueVAT.Text.Trim(), out VAT);
            MyExportItem.VAT = VAT;
            MyExportItem.Notes = txtGhiChu.Text.Trim();
            MyExportItem.Staff_ID = Config._UserInfo.UserNameID;
            MyExportItem.Total = TongTienHoaDon(VAT);

            if (Config.AmKho == false)
            {
                // kiem tra co mat hang nao vuot to kho khong              
                for (int i = 0; i < dgrMatHang.Rows.Count; i++)
                {
                    DetailExport_Dto MyDetailExportItem = new DetailExport_Dto();
                    MyDetailExportItem.Product_ID = int.Parse(dgrMatHang.Rows[i].Cells["colProduct_ID"].Value.ToString());
                    MyDetailExportItem.Warehouse_ID = int.Parse(dgrMatHang.Rows[i].Cells["colWarehouse_ID"].Value.ToString());
                    MyDetailExportItem.Quantity = decimal.Parse(dgrMatHang.Rows[i].Cells["colQuantity"].Value.ToString());
                    string TenMatHang = dgrMatHang.Rows[i].Cells["colProduct_Name"].Value.ToString();
                    string[] kiemtra = null;
                    if (_Status == 1)
                    {
                        kiemtra = CheckTonKho(MyDetailExportItem.Product_ID, MyDetailExportItem.Warehouse_ID.ToString()).Split('|');

                    }
                    else
                    {
                        // nếu trường hợp sửa thì cộng thêm số lượng cho kho
                        if (i < _lstDetailExport.Count && _lstDetailExport[i].Product_ID == MyDetailExportItem.Product_ID)
                        {
                            decimal quantity = _lstDetailExport[i].Quantity / (decimal)(_lstDetailExport[i].UnitExChange);
                            kiemtra = CheckTonKho(MyDetailExportItem.Product_ID, MyDetailExportItem.Warehouse_ID.ToString(), -quantity).Split('|');
                        }
                        else
                        {
                            kiemtra = CheckTonKho(MyDetailExportItem.Product_ID, MyDetailExportItem.Warehouse_ID.ToString()).Split('|');
                        }
                    }
                    if (kiemtra[0] == "0")
                    {
                        MessageBox.Show(TenMatHang + " hiện không có đủ số lượng, số lượng hiện tại: " + kiemtra[1]);
                        return;
                    }
                }
                //-----------------------------------------

            }

            // khoi tao phien giao dich
            SqlConnection Myconnection = new SqlConnection(Connection.GetConnectString());
            Myconnection.Open();
            SqlTransaction MyTransaction = Myconnection.BeginTransaction();
            if (_Status == 1)
            {
                if (new Export_Dao().Export_CheckNumber(txtSoPhieu.Text.Trim(), Config.ChiNhanhID) == 0)
                {
                    txtSoPhieu.Text = new Export_Dao().Export_AutoNumber(Config.ChiNhanhID);
                    MyExportItem.Bill_Number = txtSoPhieu.Text.Trim();
                }

                try
                {
                    int Export_ID = new Export_Dao().Export_Insert(MyExportItem, MyTransaction);
                    _Export_ID = Export_ID;
                    // them thanh cong phieu xuat hang bat dau them chi tiet mat hang
                    if (Export_ID != 0)
                    {

                        for (int i = 0; i < dgrMatHang.Rows.Count; i++)
                        {
                            DetailExport_Dto MyDetailExportItem = new DetailExport_Dto();
                            MyDetailExportItem.Product_ID = int.Parse(dgrMatHang.Rows[i].Cells["colProduct_ID"].Value.ToString());
                            MyDetailExportItem.Warehouse_ID = int.Parse(dgrMatHang.Rows[i].Cells["colWarehouse_ID"].Value.ToString());
                            MyDetailExportItem.Quantity = decimal.Parse(dgrMatHang.Rows[i].Cells["colQuantity"].Value.ToString());
                            MyDetailExportItem.Price_Export = decimal.Parse(dgrMatHang.Rows[i].Cells["colPrice"].Value.ToString());
                            MyDetailExportItem.Unit = int.Parse(dgrMatHang.Rows[i].Cells["colUnit_ID"].Value.ToString());
                            MyDetailExportItem.UnitExChange = float.Parse(dgrMatHang.Rows[i].Cells["colUnitExChange"].Value.ToString());
                            MyDetailExportItem.Loss = decimal.Parse(dgrMatHang.Rows[i].Cells["colLoss"].Value.ToString());
                            MyDetailExportItem.Recipe = dgrMatHang.Rows[i].Cells["colRecipe"].Value.ToString();
                            MyDetailExportItem.Category = dgrMatHang.Rows[i].Cells["colCategory"].Value.ToString();

                            decimal CK = 0;
                            decimal.TryParse(dgrMatHang.Rows[i].Cells["colDiscount"].Value.ToString(), out CK);
                            MyDetailExportItem.Discount = CK;
                            MyDetailExportItem.Notes = dgrMatHang.Rows[i].Cells["colNotes"].Value.ToString().Trim();
                            MyDetailExportItem.Export_ID = Export_ID;
                            int DetailExport_ID = new DetailExport_Dao().DetailExport_Insert(MyDetailExportItem, MyTransaction);

                        }
                    }

                    // Nếu lưu thành công thì kiểm tra nếu thanh toán thì lưu phiếu thanh toán 
                    if (txtThanhToan.Text.Trim() != "")
                    {
                        decimal ThanhToan = 0;
                        decimal.TryParse(txtThanhToan.Text, out ThanhToan);
                        if (ThanhToan >= 0)
                        {
                            // luu phieu thanh toan   
                            Receipt_Dto ReceiptItem = new Receipt_Dto();
                            ReceiptItem.Amount = ThanhToan;
                            ReceiptItem.Bill_Number = new Receipt_Dao().Receipt_AutoNumber(Config.ChiNhanhID);
                            ReceiptItem.Customer_ID = MyExportItem.Customer_ID;
                            ReceiptItem.Date_Receipt = MyExportItem.Date_Export;
                            ReceiptItem.Export_ID = _Export_ID;
                            ReceiptItem.Staff_ID = Config._UserInfo.UserNameID;
                            ReceiptItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
                            ReceiptItem.Form_Payment = (int)cboHinhThucThanhToan.SelectedValue;
                            new Receipt_Dao().Receipt_Insert(ReceiptItem, MyTransaction);
                        }

                    }
                    MessageBox.Show("Lưu thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _Status = 2;
                    _lstDetailExport = new DetailExport_Dao().DetailExport_GetByExportID(Export_ID, MyTransaction);
                    MyTransaction.Commit();
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xẩy ra lỗi trong quá trình xử lý, hệ thống sẽ tự động hủy phiên giao dịch" + ex.Message);
                    MyTransaction.Rollback();

                }

            }
            else if (_Status == 2)
            {
                try
                {
                    MyExportItem.Export_ID = _Export_ID;
                    // kiem tra xem nguoi nay co quyen quan ly kho nay khong
                    Export_Dto MyItem = new Export_Dao().Export_GetByID(_Export_ID);
                    if (Config._UserInfo.IsAdmin != true && MyItem.IsExport == true)
                    {
                        MessageBox.Show("Hóa đơn đã xuất kho, vui lòng liên hệ Admin");
                        return;
                    }
                    // khong duoc thay doi kho
                    MyExportItem.WarehouseID = MyItem.WarehouseID;
                    #region xoa tat ca mat hang trong hoa don
                    List<DetailExport_Dto> listDetailExport = new DetailExport_Dao().DetailExport_GetByExportID(MyExportItem.Export_ID, MyTransaction);
                    for (int i = 0; i < listDetailExport.Count; i++)
                    {
                        new DetailExport_Dao().DetailExport_Delete(listDetailExport[i].Detail_Export_ID, MyTransaction);
                    }
                    #endregion
                    new Export_Dao().Export_Update(MyExportItem, MyTransaction);
                    // Cap nhat xong phieu thi them tat ca mat hang moi cap nhat vao               
                    for (int i = 0; i < dgrMatHang.Rows.Count; i++)
                    {
                        DetailExport_Dto MyDetailExportItem = new DetailExport_Dto();
                        MyDetailExportItem.Product_ID = int.Parse(dgrMatHang.Rows[i].Cells["colProduct_ID"].Value.ToString());
                        MyDetailExportItem.Warehouse_ID = int.Parse(dgrMatHang.Rows[i].Cells["colWarehouse_ID"].Value.ToString());
                        MyDetailExportItem.Quantity = decimal.Parse(dgrMatHang.Rows[i].Cells["colQuantity"].Value.ToString());
                        MyDetailExportItem.Price_Export = decimal.Parse(dgrMatHang.Rows[i].Cells["colPrice"].Value.ToString());
                        MyDetailExportItem.Unit = int.Parse(dgrMatHang.Rows[i].Cells["colUnit_ID"].Value.ToString());
                        MyDetailExportItem.UnitExChange = float.Parse(dgrMatHang.Rows[i].Cells["colUnitExChange"].Value.ToString());
                        MyDetailExportItem.Loss = decimal.Parse(dgrMatHang.Rows[i].Cells["colLoss"].Value.ToString());
                        MyDetailExportItem.Recipe = dgrMatHang.Rows[i].Cells["colRecipe"].Value.ToString();
                        MyDetailExportItem.Category = dgrMatHang.Rows[i].Cells["colCategory"].Value.ToString();

                        decimal CK = 0;
                        decimal.TryParse(dgrMatHang.Rows[i].Cells["colDiscount"].Value.ToString(), out CK);
                        MyDetailExportItem.Discount = CK;
                        MyDetailExportItem.Notes = dgrMatHang.Rows[i].Cells["colNotes"].Value.ToString().Trim();
                        MyDetailExportItem.Export_ID = MyExportItem.Export_ID;
                        int DetailExport_ID = new DetailExport_Dao().DetailExport_Insert(MyDetailExportItem, MyTransaction);
                    }

                    // trường hợp sửa kiểm tra xem phiêu thanh toan co ko neu co thi sua neu ko thi thoi
                    List<Receipt_Dto> lstReceipt = new Receipt_Dao().GetByExportID(_Export_ID, MyTransaction);
                    if (lstReceipt.Count > 0)
                    {  // nếu từng có phiếu thì sửa   
                        decimal ThanhToan = 0;
                        decimal.TryParse(txtThanhToan.Text, out ThanhToan);
                        if (ThanhToan > 0)
                        {// nếu thanh toán lớn hơn ko thì cập nhật
                            lstReceipt[0].Amount = ThanhToan;
                            lstReceipt[0].Form_Payment = (int)cboHinhThucThanhToan.SelectedValue;
                            new Receipt_Dao().Receipt_Update(lstReceipt[0], MyTransaction);
                        }
                        else
                        {
                            // nếu thanh toán bằng không thi xóa hóa đơn
                            new Receipt_Dao().DeleteByExportID(_Export_ID, MyTransaction);
                        }
                    }
                    else
                    {
                        // nếu chưa từng có phiếu thì thêm
                        if (txtThanhToan.Text.Trim() != "")
                        {
                            decimal ThanhToan = 0;
                            decimal.TryParse(txtThanhToan.Text, out ThanhToan);
                            if (ThanhToan >= 0)
                            {
                                // luu phieu thanh toan   
                                Receipt_Dto ReceiptItem = new Receipt_Dto();
                                ReceiptItem.Amount = ThanhToan;
                                ReceiptItem.Bill_Number = new Receipt_Dao().Receipt_AutoNumber(Config.ChiNhanhID);
                                ReceiptItem.Customer_ID = MyExportItem.Customer_ID;
                                ReceiptItem.Date_Receipt = MyExportItem.Date_Export;
                                ReceiptItem.Export_ID = _Export_ID;
                                ReceiptItem.Staff_ID = Config._UserInfo.UserNameID;
                                ReceiptItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
                                new Receipt_Dao().Receipt_Insert(ReceiptItem, MyTransaction);
                            }

                        }


                    }
                    MessageBox.Show("Lưu thành công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MyTransaction.Commit();
                    _Status = 2;
                    _lstDetailExport = new DetailExport_Dao().DetailExport_GetByExportID(_Export_ID);
                    return;
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Đã xẩy ra lỗi trong quá trình xử lý, hệ thống sẽ tự động hủy phiên giao dịch" + ex.Message);
                    MyTransaction.Rollback();
                }
            }

        }
        private Decimal TongTienHoaDon(decimal VAT)
        {
            decimal tongTien = 0;
            if (dgrMatHang.Rows.Count > 0)
            {
                for (int i = 0; i < dgrMatHang.Rows.Count; i++)
                {
                    DetailExport_Dto MyDetailExportItem = new DetailExport_Dto();
                    MyDetailExportItem.Quantity = decimal.Parse(dgrMatHang.Rows[i].Cells["colQuantity"].Value.ToString());
                    MyDetailExportItem.Price_Export = decimal.Parse(dgrMatHang.Rows[i].Cells["colPrice"].Value.ToString());
                    decimal CK = 0;
                    decimal.TryParse(dgrMatHang.Rows[i].Cells["colDiscount"].Value.ToString(), out CK);
                    MyDetailExportItem.Discount = CK;
                    decimal thanhTien = 0;
                    thanhTien = MyDetailExportItem.Quantity * MyDetailExportItem.Price_Export;
                    thanhTien = thanhTien - thanhTien * MyDetailExportItem.Discount / 100;
                    tongTien += thanhTien;
                }
            }
            tongTien = tongTien + tongTien * VAT / 100;
            return tongTien;

        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (_Export_ID == 0)
            {
                MessageBox.Show("Bạn chưa lưu phiếu bán hàng");
                return;
            }
            else
            {
                DataTable MyTB = new Export_Dao().Export_GetBillByID(_Export_ID);
                if (MyTB.Rows.Count > 0)
                {
                    List_Dto objHoaDonCK = new List_Dao().List_GetByName("Sử dụng hóa đơn có chiếu khấu");
                    if (objHoaDonCK != null && objHoaDonCK.Status == true)
                    {
                        rptxPhieuBanHang rpt = new rptxPhieuBanHang();
                        frView fr = new frView(rpt, MyTB);
                        fr.Show();
                    }
                    else
                    {
                        rptxPhieuBanLe rpt = new rptxPhieuBanLe();
                        frView fr = new frView(rpt, MyTB);
                        fr.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Chưa có phiểu bán hàng nào");

                }

            }
        }

        private void dgrMatHang_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].Value != null && dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].Value.ToString().Trim() != "")
            {
                decimal SoLuong = decimal.Parse(dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].Value.ToString());
                if (Config.IsSoLuongAm == false)
                {
                    if (SoLuong < 0)
                    {
                        MessageBox.Show("Bạn không thể nhập số lượng âm, vui lòng liên hệ quản trị viên");
                        dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].Value = Math.Abs(SoLuong).ToString();
                        return;
                    }

                }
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
                txtGhiChu.Focus();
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
                cboHinhThucThanhToan.Focus();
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
                dtHanThanhToan.Focus();
            }
        }

        private void cboTenMatHang_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cboTenMatHang.Text.Trim() != "")
                {
                    cboTenkho.Focus();
                }
            }
        }

        private void cboTenkho_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cboDonViTinh.Focus();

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
            if (e.KeyCode == Keys.Enter)
            {
                txtSoLuong.Focus();

            }
        }

        private void txtSoLuong_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtMaVach.Text.Trim() != "")
                {
                    btnThemSanPham.Focus();
                    if (txtSoLuong.Text.Trim() != "")
                    {
                        SendKeys.Send("{ENTER}");
                    }
                }
                else
                {
                    txtChietKhau.Focus();
                }
            }
        }

        private void txtThueVAT_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dtNgayGiao.Focus();
            }

        }

        private void btnInPhieuXuatKho_Click(object sender, EventArgs e)
        {
            if (_Export_ID == 0)
            {
                MessageBox.Show("Bạn chưa lưu phiếu bán hàng");
                return;
            }
            else
            {
                DataTable MyTB = new Export_Dao().Export_GetBillByID(_Export_ID);
                if (MyTB.Rows.Count > 0)
                {
                    rptxPhieuXuatKhoNoiBo rpt = new rptxPhieuXuatKhoNoiBo();
                    frView fr = new frView(rpt, MyTB);
                    fr.Show();
                }
                else
                {
                    MessageBox.Show("Chưa có phiểu bán hàng nào");

                }
            }
        }

        private void cboTenkho_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboTenkho_TextChanged(object sender, EventArgs e)
        {
            // MessageBox.Show(cboTenkho.SelectedValue.ToString());
        }

        private void btnThemNhom_Click(object sender, EventArgs e)
        {
            frKhachHang fr = new frKhachHang(1);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            Load_KhachHang();
            if (cboTenKhachHang.Items.Count > 0)
            {
                try
                {
                    cboTenKhachHang.SelectedIndex = cboTenKhachHang.Items.Count - 1;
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

        private void txtChieuKhau_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnThemSanPham.Focus();
            }
        }

        private void txtChieuKhau_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
                e.Handled = true;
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
                if (decimal.TryParse(txtChietKhau.Text.Trim(), out CK) == false)
                {
                    CK = 0;
                }
                decimal ThanhTien = 0;
                ThanhTien = DonGia * SoLuong;
                CK = ThanhTien * CK / 100;
                txtThanhTien.Text = (ThanhTien - CK).ToString();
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

        private void btnThanhToan_Click(object sender, EventArgs e)
        {

            if (cboTenKhachHang.SelectedValue == null || cboTenKhachHang.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn tên khách hàng");
                return;
            }
            frPhieuthu fr = new frPhieuthu(1, int.Parse(cboTenKhachHang.SelectedValue.ToString()), false);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();
        }

        private void txtMaVach_Leave(object sender, EventArgs e)
        {
            if (txtMaVach.Text.Trim() != "")
            {
                Product_Dto MyProduct = new Product_Dao().Product_GetByBarcode(txtMaVach.Text.Trim(), Config.ChiNhanhID);
                if (MyProduct != null)
                {
                    cboTenMatHang.SelectedValue = MyProduct.Product_ID;
                }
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

        private void cboTenkho_KeyUp_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cboTenkho.SelectedValue != null && cboTenkho.SelectedValue.ToString().Trim() != "")
                {
                    txtGhiChuChiTiet.Focus();
                }

            }
        }

        public TextEditStyles TextEditStyle { get; set; }

        private void txtNoCu_TextChanged(object sender, EventArgs e)
        {
            if (txtNoCu.Text.Trim() == "")
            {
                return;
            }

            txtNoCu.Text = string.Format(Config._FormatNumber, decimal.Parse(txtNoCu.Text.Trim()));
            txtNoCu.SelectionStart = txtThanhTien.Text.Length;
            decimal TongCong = 0, NoCu = 0;
            decimal.TryParse(txtNoCu.Text, out NoCu);
            decimal.TryParse(txtTongCong.Text, out TongCong);
            txtTongPhaiThanhToan.Text = (TongCong + NoCu).ToString();

        }

        private void txtTongPhaiThanhToan_TextChanged(object sender, EventArgs e)
        {
            if (txtTongPhaiThanhToan.Text.Trim() == "")
            {
                return;
            }
            txtTongPhaiThanhToan.Text = string.Format(Config._FormatNumber, decimal.Parse(txtTongPhaiThanhToan.Text.Trim()));
            txtTongPhaiThanhToan.SelectionStart = txtTongPhaiThanhToan.Text.Length;
        }

        private void txtThanhToan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Delete)
                e.Handled = true;
        }

        private void txtThanhToan_TextChanged(object sender, EventArgs e)
        {
            if (txtThanhToan.Text.Trim() == "")
            {
                return;
            }
            txtThanhToan.Text = string.Format(Config._FormatNumber, decimal.Parse(txtThanhToan.Text.Trim()));
            txtThanhToan.SelectionStart = txtThanhToan.Text.Length;
        }

        private void txtTruVaoTong_TextChanged(object sender, EventArgs e)
        {
            if (txtTruVaoTong.Text.Trim() == "")
            {
                return;
            }
            // tinh tong cong 
            decimal VAT = 0;
            decimal TongTien = 0;
            decimal.TryParse(txtThueVAT.Text.Trim(), out VAT);
            decimal.TryParse(txtTongTien.Text.Trim(), out TongTien);
            decimal tongcong = (TongTien + (TongTien * VAT) / 100);
            decimal truvaotong = 0;
            decimal.TryParse(txtTruVaoTong.Text, out truvaotong);
            txtTongCong.Text = (tongcong - truvaotong).ToString();
            txtTruVaoTong.Text = string.Format(Config._FormatNumber, decimal.Parse(txtTruVaoTong.Text.Trim()));
            txtTruVaoTong.SelectionStart = txtTruVaoTong.Text.Length;
        }

        private void txtTruVaoTong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Delete)
                e.Handled = true;
        }

        private void btnTinhTon_Click(object sender, EventArgs e)
        {
            if (_MyProduct == null)
            {
                MessageBox.Show("Bạn chưa chọn mặt hàng");
                return;
            }
            if (cboLoaiSanPham.SelectedValue == null || cboLoaiSanPham.SelectedValue.ToString().Trim() == "" || cboLoaiSanPham.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("Bạn chưa chọn loại tôn");
                cboLoaiSanPham.Focus();
                return;
            }

            if (grdTinhTon.Visible == false)
            {
                grdTinhTon.Visible = true;
                grdTinhTon.Focus();
            }

            else
            {
                float tyLeQuyDoi = 1;
                string[] strTyle = cboLoaiSanPham.GetItemText(cboLoaiSanPham.SelectedItem).Split('-');
                tyLeQuyDoi = float.Parse(strTyle[1]);
                string strGhiChu = "";
                float _met2 = 0;
                var objCongThuc = new List_Dao().List_GetByID((int)cboLoaiSanPham.SelectedValue);

                for (int i = 0; i < grdTinhTon.Rows.Count - 1; i++)
                {
                    float somet = 0;
                    float soLuong = 0;

                    if (grdTinhTon.Rows[i].Cells["colSoMet"].Value != null && grdTinhTon.Rows[i].Cells["colSoLuong"].Value.ToString().Trim() != "")
                    {
                        float.TryParse(grdTinhTon.Rows[i].Cells["colSoMet"].Value.ToString(), out somet);
                    }
                    if (grdTinhTon.Rows[i].Cells["colSoLuong"].Value != null && grdTinhTon.Rows[i].Cells["colSoLuong"].Value.ToString().Trim() != "")
                    {
                        float.TryParse(grdTinhTon.Rows[i].Cells["colSoLuong"].Value.ToString(), out soLuong);
                    }
                    float met2 = 0;
                    met2 = somet * soLuong;
                    _met2 += met2;
                    string str = somet + "m x " + soLuong + " tấm;\r\n";
                    strGhiChu += str;


                };

                _met2 = _met2 * tyLeQuyDoi;
                strGhiChu = "(" + strGhiChu + ")x" + tyLeQuyDoi;
                txtGhiChuChiTiet.Text = strGhiChu;
                txtSoLuong.Text = _met2.ToString();
                if (objCongThuc.Notes.Contains("CongThuc"))
                {
                    var objTemp = JObject.Parse(objCongThuc.Notes);
                    if ((objTemp["Ma"] + "").Contains("K"))
                    {
                        double donGia = double.Parse("0" + txtDonGia.Text);
                        donGia = donGia / (double)objTemp["TyLeQuyDoi"] + (double)objTemp["ChiPhiGiaCong"];
                        txtDonGia.Text = donGia.ToString();
                    }

                }
                grdTinhTon.Visible = false;

            }
        }

        private void cboLoaiSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtDienThoai_Leave(object sender, EventArgs e)
        {
            if (txtDienThoai.Text.Trim() != "")
            {
                DataTable mytb = new Customer_Dao().Customer_GetByKeyword(txtDienThoai.Text.Trim(), Config.ChiNhanhID);
                if (mytb != null && mytb.Rows.Count > 0)
                {
                    cboTenKhachHang.SelectedValue = (int)mytb.Rows[0]["Customer_ID"];
                }
            }
        }

        private void cboDonViTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDonViTinh.SelectedValue != null && cboDonViTinh.SelectedIndex > -1)
            {
                if (Config.TuDongQuyDoi == true && cboTenMatHang.SelectedValue != null && cboTenMatHang.SelectedValue.ToString() != "")
                {
                    if (txtSoLuong.Text.Trim() != "")
                    {
                        double soluong = double.Parse(txtSoLuong.Text);
                        if (_MyProduct.Unit == (int)cboDonViTinh.SelectedValue)
                        {
                            if (_Unit != (int)cboDonViTinh.SelectedValue)
                            {
                                soluong = soluong / _MyProduct.UnitExchange;
                            }
                        }
                        else
                        {
                            if (_Unit != (int)cboDonViTinh.SelectedValue)
                            {
                                soluong = soluong * _MyProduct.UnitExchange;

                            }

                        }
                        _Unit = (int)cboDonViTinh.SelectedValue;
                        txtSoLuong.Text = soluong.ToString();
                    }
                }
            }
        }

        private void cboNhomHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            _lstProductName.Clear();
            if (cboNhomHang.SelectedValue != null && cboNhomHang.SelectedIndex > -1)
            {
                //List<Product_Dto> lstProduct = new Product_Dao().Product_GetByGroupID((int)cboNhomHang.SelectedValue, 0, (int)cbChiNhanh.SelectedValue);
                DataTable tbProductName = new Product_Dao().GetNames((int)cboNhomHang.SelectedValue, 0, (int)cbChiNhanh.SelectedValue);
                if (tbProductName != null && tbProductName.Rows.Count > 0)
                {
                    for (int i = 0; i < tbProductName.Rows.Count; i++)
                    {
                        _lstProductName.Add(tbProductName.Rows[i]["Product_Name"].ToString());
                    }
                }
                cboTenMatHang.DisplayMember = "Product_Name";
                cboTenMatHang.ValueMember = "Product_ID";
                cboTenMatHang.DataSource = tbProductName;
                cboTenMatHang.SelectedValue = 0;
                cboTenMatHang.Text = "[Chọn mặt hàng]";
            }

        }

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                Load_KhachHang();
                Load_NhomHang();
            }
        }
        private void lstbMatBang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbMatBang.SelectedIndex > -1)
            {
                var objProduct = new Product_Dao().GetByProductName(lstbMatBang.SelectedItem.ToString(), Config.ChiNhanhID);
                cboTenMatHang.SelectedValue = objProduct.Product_ID;
                txtSoLuong.Focus();
                lstbMatBang.Visible = false;
            }

        }

        private void cboTenMatHang_KeyPress(object sender, KeyPressEventArgs e)
        {
            string keyword = cboTenMatHang.Text.Trim().ToLower();
            lstbMatBang.Visible = false;
            if (string.IsNullOrWhiteSpace(keyword))
                return;
            var re = (from p in _lstProductName where p.ToLower().Contains(keyword) || Common.ConvertToUnSign(p.ToLower()).Contains(Common.ConvertToUnSign(keyword)) select p).ToArray();
            if (re.Length == 0)
                return;
            lstbMatBang.Items.Clear();
            lstbMatBang.Items.AddRange(re);
            lstbMatBang.Visible = true;
        }

        private void dgrMatHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgrMatHang.Columns["colQuantity"].Index && e.RowIndex > -1)
            {
                //decimal SoLuong = decimal.Parse(dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].Value.ToString());
                if (dgrMatHang.Rows[e.RowIndex].Cells["colRecipe"].Value.ToString().Contains("{"))
                {
                    dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].ReadOnly = true;
                    MessageBox.Show("Bạn không thể sửa số lượng được tính từ công thức, vui lòng xóa và thêm lại");
                    // dgrMatHang.Rows[e.RowIndex].Cells["colQuantity"].Value = Math.Abs(SoLuong).ToString();
                    return;

                }

            }
        }
    }
}
