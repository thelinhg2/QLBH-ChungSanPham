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
    public partial class frNhanTienNCC : DevComponents.DotNetBar.Office2007Form
    {
        int _ReturnPaymentProvider_ID = 0;
        int _Status = 0;
        int _ReturnWarehouse_ID = 0;
        int _Provider_ID = 0;
        decimal _TienChiKhachHang = 0;
        bool _TraTheoHoaDon = false;
        bool _Active = false;
        public delegate void MyDelegate();
        public MyDelegate MySender_ReturnPaymentProvider;
        public frNhanTienNCC()
        {
            InitializeComponent();
        }
        public frNhanTienNCC(int Status)
        {
            InitializeComponent();
            _Status = Status;
        }


        public frNhanTienNCC(int Status, int ReturnPaymentProvider_ID)
        {
            InitializeComponent();
            _Status = Status;
            _ReturnPaymentProvider_ID = ReturnPaymentProvider_ID;
        }

        private void frPhieuthu_Load(object sender, EventArgs e)
        {
            Load_CauHinh();
            Load_DanhMuc();
            if (_Status == 2)
            {
                if (Config._UserInfo.IsAdmin == false)
                {
                    cboKhachHang.Enabled = false;
                }
                ReturnPaymentProvider_Dto MyReturnPaymentProvider = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_GetByID(_ReturnPaymentProvider_ID);
                if (MyReturnPaymentProvider != null)
                {
                    //ReturnWarehouse_Dto MyExportItem = new ReturnWarehouse_Dao().ReturnWarehouse_GetByID(MyReturnPaymentProvider.ReturnWarehouse_ID);
                    cbChiNhanh.SelectedValue = MyReturnPaymentProvider.ChiNhanhID;
                    txtSoPhieu.Text = MyReturnPaymentProvider.Bill_Number;
                    txtSoPhieu.ReadOnly = true;
                    dtNgayLapPhieu.Value = MyReturnPaymentProvider.Date_ReturnPaymentProvider;
                    _TienChiKhachHang = MyReturnPaymentProvider.Amount;
                    txtTienTra.Text = _TienChiKhachHang.ToString();
                    txtGhiChu.Text = MyReturnPaymentProvider.Notes;
                    cboKhachHang.SelectedValue = MyReturnPaymentProvider.Provider_ID;
                    cboHinhThucTT.SelectedValue = MyReturnPaymentProvider.FormPaymentID;
                    cboSoTaiKhoan.SelectedValue = MyReturnPaymentProvider.AccountNumber;
                    #region truong hop sửa
                    decimal tongcongno = 0;
                    decimal TienChi = 0;
                    decimal.TryParse(txtTongCongNo.Text, out tongcongno);
                    decimal.TryParse(txtTienTra.Text, out TienChi);
                    decimal conno = 0;

                    if (lblNoTheoHoaDon.Text == "Tổng công nợ:")
                    {
                        lblConNo.Text = "Còn nợ:";
                        conno = tongcongno + TienChi;
                        txtConno.Text = conno.ToString();
                        txtConno.BackColor = Color.White;

                    }
                    else
                    {
                        lblConNo.Text = "Tiền thừa lũy kế:";
                        conno = tongcongno - TienChi;

                        txtConno.BackColor = Color.Yellow;
                        if (conno < 0)
                        {
                            lblConNo.Text = "Còn nợ:";
                            txtConno.Text = Math.Abs(conno).ToString();
                            txtConno.BackColor = Color.Yellow;
                        }
                        else
                        {
                            lblConNo.Text = "Tiền thừa:";
                            txtConno.Text = conno.ToString();
                            txtConno.BackColor = Color.White;
                        }


                    }
                    _Active = true;
                    #endregion

                }
            }

        }
        private void Load_DanhMuc()
        {
            txtSoPhieu.Text = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_AutoNumber();
            dtNgayLapPhieu.Value = Config.DateNow;
            cboNhanVien.Text = Config._UserInfo.UserName;
            LoadChiNhanh();
            Load_KhachHang();
            Load_HinhThucTT();
            LoadSoTaiKhoan();
        }
        private void Load_HinhThucTT()
        {
            cboHinhThucTT.DataSource = new List_Dao().List_GetByTypeList_ID(95, true, "", 0, true);
            cboHinhThucTT.ValueMember = "ID";
            cboHinhThucTT.DisplayMember = "ListName";
        }
        private void LoadSoTaiKhoan()
        {
            DataTable tbSoTaiKhoan = new List_Dao().List_GetByTypeName("Số tài khoản", Config.ChiNhanhID);
            List<List_Dto> lst = new List<List_Dto>();
            List_Dto obj1 = new List_Dto();
            obj1.Notes = "Chọn tài khoản";
            obj1.ListName = "";
            lst.Add(obj1);
            foreach (DataRow row in tbSoTaiKhoan.Rows)
            {
                List_Dto obj = new List_Dto();
                obj.ListName = row["ListName"].ToString();
                obj.Notes = row["ListName"] + " | " + row["Notes"];
                lst.Add(obj);
            }
            cboSoTaiKhoan.DisplayMember = "Notes";
            cboSoTaiKhoan.ValueMember = "ListName";
            cboSoTaiKhoan.DataSource = lst;
        }

        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config.ChiNhanhID.ToString());
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void Load_CauHinh()
        {
            txtTienTra.MaxLength = Config._MaxDecimal;
            cboNhanVien.Enabled = false;
        }
        private void Load_KhachHang()
        {
            List<Provider_Dto> listProvider = new Provider_Dao().Provider_GetAll((int)cbChiNhanh.SelectedValue);
            for (int i = 0; i < listProvider.Count; i++)
            {
                listProvider[i].Provider_Name = listProvider[i].Provider_Name + " - Mã NCC:" + listProvider[i].Provider_ID;
            }
            cboKhachHang.DisplayMember = "Provider_Name";
            cboKhachHang.ValueMember = "Provider_ID";
            cboKhachHang.DataSource = listProvider;
            cboKhachHang.SelectedValue = _Provider_ID;
            txtTongCongNo.BackColor = Color.White;

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Clear()
        {
            txtSoPhieu.Text = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_AutoNumber();
            txtTongCongNo.Clear();
            txtTienTra.Clear();
            txtConno.Clear();
            txtDiaChi.Clear();
            txtGhiChu.Clear();

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            ReturnPaymentProvider_Dto MyReturnPaymentProviderItem = new ReturnPaymentProvider_Dto();
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }
            MyReturnPaymentProviderItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            if (cboKhachHang.SelectedValue == null || cboKhachHang.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập khách hàng");
                cboKhachHang.Focus();
                return;
            }
            // gioi han so ngay lap phieu                  
            var result = DateTime.Compare(Config.DateNow.Date.AddDays(-Config.DateAdd), dtNgayLapPhieu.Value.Date);
            if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Phiếu được lập quá ngày cho phép, vui lòng liên hệ admin");
                return;
            }

            MyReturnPaymentProviderItem.Provider_ID = int.Parse(cboKhachHang.SelectedValue.ToString());
            if (new ReturnPaymentProvider_Dao().ReturnPaymentProvider_CheckNumber(txtSoPhieu.Text.Trim()) == 0 && _Status != 2)
            {
                txtSoPhieu.Focus();
                txtSoPhieu.BackColor = Color.Yellow;
                MessageBox.Show("Số phiếu đã tồn tại");
                return;
            }
            txtSoPhieu.BackColor = Color.White;
            MyReturnPaymentProviderItem.Bill_Number = txtSoPhieu.Text.Trim();
            decimal Amount = 0;
            decimal.TryParse(txtTienTra.Text, out Amount);
            if (Amount <= 0)
            {
                MessageBox.Show("Tiền chi phải > 0");
                txtTienTra.Focus();
                txtTienTra.BackColor = Color.Yellow;
                return;
            }
            if (cboHinhThucTT.SelectedValue == null || cboHinhThucTT.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn hình thức thanh toán");
                cboHinhThucTT.Focus();
                return;
            }
            MyReturnPaymentProviderItem.FormPaymentID = int.Parse(cboHinhThucTT.SelectedValue.ToString());
            if (cboHinhThucTT.SelectedValue != null && (int)cboHinhThucTT.SelectedValue == 347)
            {
                if (cboSoTaiKhoan.SelectedValue == null || cboSoTaiKhoan.SelectedValue.ToString().Trim() == "")
                {
                    MessageBox.Show("Bạn chưa chọn số tài khoản");
                    return;
                }
                MyReturnPaymentProviderItem.AccountNumber = cboSoTaiKhoan.SelectedValue.ToString();
            }

            txtTienTra.BackColor = Color.White;
            MyReturnPaymentProviderItem.Amount = Amount;
            MyReturnPaymentProviderItem.Notes = txtGhiChu.Text;
            MyReturnPaymentProviderItem.ReturnWarehouse_ID = _ReturnWarehouse_ID;
            MyReturnPaymentProviderItem.Staff_ID = Config._UserInfo.UserNameID;
            if (_Status == 1)
            {
                int Status_ReturnPaymentProvider = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_Insert(MyReturnPaymentProviderItem);
                _ReturnPaymentProvider_ID = Status_ReturnPaymentProvider;
                if (Status_ReturnPaymentProvider != 0)
                {
                    MessageBox.Show("Lưu thành công");
                    if (_ReturnWarehouse_ID == 0)
                    {
                        MySender_ReturnPaymentProvider();
                    }
                }
                Clear();

            }

            if (_Status == 2)
            {
                MyReturnPaymentProviderItem.ReturnPaymentProvider_ID = _ReturnPaymentProvider_ID;
                int Status_ReturnPaymentProvider = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_Update(MyReturnPaymentProviderItem);
                _ReturnPaymentProvider_ID = Status_ReturnPaymentProvider;
                if (Status_ReturnPaymentProvider != 0)
                {
                    MessageBox.Show("Lưu Thành công");
                    MySender_ReturnPaymentProvider();
                }

            }

        }

        private void txtTienTra_TextChanged(object sender, EventArgs e)
        {

            try
            {
                decimal tongcongno = 0;
                decimal TienChi = 0;
                #region trong hơp nhap phieu
                if (_Status == 1)
                {
                    decimal.TryParse(txtTongCongNo.Text, out tongcongno);
                    decimal.TryParse(txtTienTra.Text, out TienChi);
                    if (_TraTheoHoaDon == true && TienChi > tongcongno)
                    {
                        txtTienTra.Text = txtTongCongNo.Text;
                        decimal.TryParse(txtTienTra.Text, out TienChi);
                    }

                    decimal conno = 0;
                    if (lblNoTheoHoaDon.Text == "Tiền thừa lũy kế:")
                    {
                        lblConNo.Text = "Tiền thừa:";
                        conno = tongcongno - TienChi;
                        txtConno.BackColor = Color.Yellow;
                        if (conno < 0)
                        {
                            lblConNo.Text = "Còn nợ:";
                            txtConno.Text = Math.Abs(conno).ToString();
                            txtConno.BackColor = Color.Yellow;
                        }
                        else
                        {
                            lblConNo.Text = "Tiền thừa:";
                            txtConno.Text = conno.ToString();
                            txtConno.BackColor = Color.White;
                        }
                    }
                    else
                    {
                        lblConNo.Text = "Còn nợ:";
                        conno = tongcongno + TienChi;
                        txtConno.Text = conno.ToString();
                        txtConno.BackColor = Color.White;


                    }

                }
                #endregion
                #region truong hơp sua  vơi dieu kien da chay form_load

                if (_Status == 2 && _Active == true)
                {
                    decimal.TryParse(txtTongCongNo.Text, out tongcongno);
                    decimal.TryParse(txtTienTra.Text, out TienChi);
                    if (_TraTheoHoaDon == true && TienChi > tongcongno)
                    {
                        txtTienTra.Text = txtTongCongNo.Text;
                        decimal.TryParse(txtTienTra.Text, out TienChi);
                    }
                    decimal conno = 0;
                    if (lblNoTheoHoaDon.Text == "Tiền thừa lũy kế:")
                    {
                        lblConNo.Text = "Tiền thừa:";
                        conno = tongcongno - TienChi;
                        txtConno.BackColor = Color.Yellow;
                        if (conno < 0)
                        {
                            lblConNo.Text = "Còn nợ:";
                            txtConno.Text = Math.Abs(conno).ToString();
                            txtConno.BackColor = Color.Yellow;
                        }
                        else
                        {
                            lblConNo.Text = "Tiền thừa:";
                            txtConno.Text = conno.ToString();
                            txtConno.BackColor = Color.White;
                        }
                    }
                    else
                    {
                        lblConNo.Text = "Còn nợ:";
                        conno = tongcongno + TienChi;
                        txtConno.Text = conno.ToString();
                        txtConno.BackColor = Color.White;



                    }
                }
                #endregion
                txtTienTra.Text = string.Format(Config._FormatNumber, decimal.Parse(txtTienTra.Text.Trim()));
                txtTienTra.SelectionStart = txtTienTra.Text.Length;



            }
            catch (Exception ex)
            { }
        }

        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue != null && cboKhachHang.SelectedValue.ToString().Trim() != "")
            {
                if (_Status != 2)
                {
                    txtTienTra.Clear();
                    txtConno.Clear();
                    txtConno.BackColor = Color.White;
                }

                Provider_Dto MyProvider = new Provider_Dao().Provider_GetByID(int.Parse(cboKhachHang.SelectedValue.ToString()));
                if (MyProvider != null)
                {
                    txtDiaChi.Text = MyProvider.Provider_Address;
                    decimal TongCongNo = 0;
                    decimal TongTienDaTra = 0;
                    if (_TraTheoHoaDon == false)
                    {
                        lblNoTheoHoaDon.Text = "Tổng công nợ:";
                        #region Tong cong no cua khach hang
                        DebtsProvider_Dto MyDebtsItem = new Debts_Dao().Debts_GetByProvider_ID(MyProvider.Provider_ID,Config.ChiNhanhID);
                        TongCongNo = MyDebtsItem.TotalDebts;
                        TongTienDaTra = MyDebtsItem.TotalPayment;
                        #endregion
                    }

                    if (_Status == 2)
                    {
                        TongCongNo -= _TienChiKhachHang;
                    }
                    TongCongNo = TongCongNo - TongTienDaTra;
                    if (TongCongNo < 0)
                    {
                        txtTongCongNo.BackColor = Color.Yellow;
                        lblNoTheoHoaDon.Text = "Tiền thừa lũy kế:";
                        TongCongNo = Math.Abs(TongCongNo);
                    }
                    else
                    {
                        txtTongCongNo.BackColor = Color.White;
                    }
                    txtTongCongNo.Text = TongCongNo.ToString();

                }

            }
            else
            {
                txtDiaChi.Clear();
                txtTongCongNo.Clear();
            }
        }
        private void txtTongCongNo_TextChanged(object sender, EventArgs e)
        {
            try
            {

                if (txtTongCongNo.Text.Trim() == "")
                {
                    return;
                }


                txtTongCongNo.Text = string.Format(Config._FormatNumber, decimal.Parse(txtTongCongNo.Text));
                txtTongCongNo.SelectionStart = txtTongCongNo.Text.Length;

            }
            catch (Exception ex)
            { }
        }

        private void txtTienTra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != (char)Keys.Delete)
            {
                e.Handled = true;
            }


        }

        private void txtConno_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtConno.Text.Trim() == "")
                {
                    return;
                }
                txtConno.Text = string.Format(Config._FormatNumber, decimal.Parse(txtConno.Text.Trim()));
                txtConno.SelectionStart = txtConno.Text.Length;

            }
            catch (Exception ex)
            { }
        }

        private void cboKhachHang_Leave(object sender, EventArgs e)
        {
            if (cboKhachHang.Text == "")
            {
                txtDiaChi.Clear();
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (_ReturnPaymentProvider_ID != 0)
            {
                rptxPhieuNhanTienNCC rpt = new rptxPhieuNhanTienNCC(_ReturnPaymentProvider_ID);
                frView fr = new frView(rpt);
                fr.Show();
            }
            else
            {
                MessageBox.Show("Bạn chưa lưu phiếu");
            }
        }

        private void cbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_KhachHang();
        }

        private void cboHinhThucTT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHinhThucTT.SelectedValue != null && cboHinhThucTT.SelectedIndex > -1 && cboHinhThucTT.SelectedValue.ToString() != "")
            {
                if (cboHinhThucTT.SelectedValue.ToString() != "347")
                {
                    cboSoTaiKhoan.Enabled = false;
                    cboSoTaiKhoan.SelectedValue = "";
                }
                else
                {
                    cboSoTaiKhoan.Enabled = true;
                    cboSoTaiKhoan.SelectedValue = "";
                }
            }
        }

        private void cboKhachHang_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cboKhachHang.Text.Trim() != "")
                {
                    DataTable mytb = new Customer_Dao().Customer_GetByCode(cboKhachHang.Text.Trim(), (int)cbChiNhanh.SelectedValue);
                    if (mytb != null && mytb.Rows.Count == 1)
                    {
                        cboKhachHang.SelectedValue = (int)mytb.Rows[0]["Customer_ID"];
                    }
                }
            }
        }
    }
}
