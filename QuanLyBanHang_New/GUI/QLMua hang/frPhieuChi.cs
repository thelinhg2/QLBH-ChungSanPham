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
    public partial class frPhieuChi : DevComponents.DotNetBar.Office2007Form
    {
        int _PaymentBill_ID = 0;
        int _Status = 0;
        int _Import_ID = 0;
        int _Provider_ID = 0;
        decimal _TienTraNo = 0;
        bool _TraTheoHoaDon = false;
        bool _Active = false;
        public delegate void MyDelegate();
        public MyDelegate MySender_PaymentBill;
        public frPhieuChi()
        {
            InitializeComponent();
        }
        public frPhieuChi(int Status)
        {
            InitializeComponent();
            _Status = Status;
            this.Text = "Chi theo khách hàng";

        }
        public frPhieuChi(int Status, bool Load_Conbobox)
        {
            InitializeComponent();
            _Status = Status;
            this.Text = "Chi theo khách hàng";

        }
        public frPhieuChi(int Status, PaymentBill_Dto MyPaymentBillItem)
        {
            InitializeComponent();
            _Status = Status;
            _Import_ID = MyPaymentBillItem.Import_ID;
            cboKhachHang.Enabled = false;
            _Provider_ID = MyPaymentBillItem.Provider_ID;
            lblNoTheoHoaDon.Text = "Nợ theo hóa đơn:";
            _TraTheoHoaDon = true;
            this.Text = "Chi theo hóa đơn";

        }
        public frPhieuChi(int Status, int Receipt_ID)
        {
            InitializeComponent();
            _Status = Status;
            _PaymentBill_ID = Receipt_ID;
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
                this.Text = "Chi mua hàng";
                PaymentBill_Dto MyPaymentBillItem = new PaymentBill_Dao().PaymentBill_GetByID(_PaymentBill_ID);
                if (MyPaymentBillItem != null)
                {
                    cbChiNhanh.SelectedValue = MyPaymentBillItem.ChiNhanhID;
                    txtSoPhieu.Text = MyPaymentBillItem.Bill_Number;
                    txtSoPhieu.ReadOnly = true;
                    dtNgayLapPhieu.Value = MyPaymentBillItem.Date_PaymentBill;
                    _TienTraNo = MyPaymentBillItem.Amount;
                    txtTienTra.Text = _TienTraNo.ToString();
                    cboKhachHang.SelectedValue = MyPaymentBillItem.Provider_ID;
                    
                    txtGhiChu.Text = MyPaymentBillItem.Notes;
                    cboHinhThucTT.SelectedValue = MyPaymentBillItem.Form_Payment;
                    //cbNganHang.SelectedValue = MyPaymentBillItem.BankID;
                    cboSoTaiKhoan.SelectedValue = MyPaymentBillItem.AccountNumber;
                    #region truong hop sửa
                    decimal tongcongno = 0;
                    decimal tientra = 0;
                    decimal.TryParse(txtTongCongNo.Text, out tongcongno);
                    decimal.TryParse(txtTienTra.Text, out tientra);
                    decimal conno = 0;

                    if (lblNoTheoHoaDon.Text == "Tiền thừa lũy kế:")
                    {
                        lblConNo.Text = "Tiền thừa:";
                        conno = tongcongno + tientra;
                        txtConno.Text = conno.ToString();
                        txtConno.BackColor = Color.Yellow;
                    }
                    else
                    {
                        lblConNo.Text = "Còn nợ:";
                        conno = tongcongno - tientra;
                        txtConno.BackColor = Color.White;
                        if (conno < 0)
                        {
                            lblConNo.Text = "Tiền thừa:";
                            txtConno.Text = Math.Abs(conno).ToString();
                            txtConno.BackColor = Color.Yellow;
                        }
                        else
                        {
                            lblConNo.Text = "Còn nợ:";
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
            txtSoPhieu.Text = new PaymentBill_Dao().PaymentBill_AutoNumber();
            dtNgayLapPhieu.Value = Config.DateNow;
            cboNhanVien.Text = Config._UserInfo.UserName;
            LoadChiNhanh();
            //Load_NhaCungCap();
            Load_HinhThucTT();
            LoadNganHang();
            LoadSoTaiKhoan();
        }
        private void LoadNganHang()
        {
            //DataTable lstNganHang = new List_Dao().List_GetByTypeName("Tên ngân hàng",Config.ChiNhanhID);
            //DataRow row = lstNganHang.NewRow();
            //row["ListName"] = "-----";
            //row["ID"] = 0;
            //lstNganHang.Rows.InsertAt(row, 0);
            //cbNganHang.DisplayMember = "ListName";
            //cbNganHang.ValueMember = "ID";
            //cbNganHang.DataSource = lstNganHang;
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
        private void Load_HinhThucTT()
        {
            cboHinhThucTT.DataSource = new List_Dao().List_GetByTypeList_ID(95, true,"",0,true);
            cboHinhThucTT.ValueMember = "ID";
            cboHinhThucTT.DisplayMember = "ListName";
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
        private void Load_NhaCungCap()
        {
            List<Provider_Dto> listProvider = new Provider_Dao().Provider_GetAll((int)cbChiNhanh.SelectedValue);
            for (int i = 0; i < listProvider.Count; i++)
            {
                listProvider[i].Provider_Name = listProvider[i].Provider_Name + " - Mã KH:" + listProvider[i].Provider_ID;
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
            txtDiaChi.Clear();
            txtGhiChu.Clear();
            txtSoPhieu.Text = new PaymentBill_Dao().PaymentBill_AutoNumber();
            txtTongCongNo.Clear();
            txtTienTra.Clear();
            txtConno.Clear();
            cboKhachHang.SelectedValue = 0;



        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            PaymentBill_Dto MyPaymentItem = new PaymentBill_Dto();
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }
            MyPaymentItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            if (cboKhachHang.SelectedValue == null || cboKhachHang.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập khách hàng");
                cboKhachHang.Focus();
                return;
            }
            if (cboHinhThucTT.SelectedValue == null || cboHinhThucTT.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn hình thức thanh toán");
                return;
            }
           
            if (cboSoTaiKhoan.SelectedValue != null && cboSoTaiKhoan.SelectedValue.ToString().Trim() != "")
            {
                MyPaymentItem.AccountNumber = cboSoTaiKhoan.SelectedValue.ToString();
            }
            
            // gioi han so ngay lap phieu                  
            var result = DateTime.Compare(Config.DateNow.Date.AddDays(-Config.DateAdd), dtNgayLapPhieu.Value.Date);
            if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Phiếu được lập quá ngày cho phép, vui lòng liên hệ admin");
                return;
            }
            MyPaymentItem.Provider_ID = int.Parse(cboKhachHang.SelectedValue.ToString());

            if (new Receipt_Dao().Receipt_CheckNumber(txtSoPhieu.Text.Trim(),Config.ChiNhanhID) == 0 && _Status != 2)
            {
                txtSoPhieu.Focus();
                txtSoPhieu.BackColor = Color.Yellow;
                MessageBox.Show("Số phiếu đã tồn tại");
                return;
            }
            txtSoPhieu.BackColor = Color.White;
            MyPaymentItem.Bill_Number = txtSoPhieu.Text.Trim();
           
            MyPaymentItem.Date_PaymentBill = dtNgayLapPhieu.Value;
            if (cboHinhThucTT.SelectedValue == null || cboHinhThucTT.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn hình thức thanh toán");
                return;
            }
            MyPaymentItem.Form_Payment = (int)cboHinhThucTT.SelectedValue;
            decimal Amount = 0;
            decimal.TryParse(txtTienTra.Text, out Amount);
            if (Amount <= 0)
            {
                MessageBox.Show("Tiền chi phải >0");
                txtTienTra.Focus();
                txtTienTra.BackColor = Color.Yellow;
                return;
            }
            txtTienTra.BackColor = Color.White;
            MyPaymentItem.Amount = Amount;
            MyPaymentItem.Notes = txtGhiChu.Text;
            MyPaymentItem.Import_ID = _Import_ID;
            MyPaymentItem.Staff_ID = Config._UserInfo.UserNameID;

            if (_Status == 1)
            {
                int Status_PaymentStatus = new PaymentBill_Dao().PaymentBill_Insert(MyPaymentItem);
                _PaymentBill_ID = Status_PaymentStatus;
                if (Status_PaymentStatus != 0)
                {
                    MessageBox.Show("Lưu thành công");
                    if (_Import_ID == 0)
                    {
                        MySender_PaymentBill();
                    }
                }
                Clear();

            }

            if (_Status == 2)
            {
                MyPaymentItem.PaymentBill_ID = _PaymentBill_ID;
                int Status_PaymentBill = new PaymentBill_Dao().PaymentBill_Update(MyPaymentItem);
                _PaymentBill_ID = Status_PaymentBill;
                if (Status_PaymentBill != 0)
                {
                    MessageBox.Show("Lưu Thành công");
                    MySender_PaymentBill();
                }



            }

        }

        private void txtTienTra_TextChanged(object sender, EventArgs e)
        {

            try
            {
                decimal tongcongno = 0;
                decimal tientra = 0;
                #region trong hơp nhap phieu
                if (_Status == 1)
                {
                    decimal.TryParse(txtTongCongNo.Text, out tongcongno);
                    decimal.TryParse(txtTienTra.Text, out tientra);
                    if (_TraTheoHoaDon == true && tientra > tongcongno)
                    {
                        txtTienTra.Text = txtTongCongNo.Text;
                        decimal.TryParse(txtTienTra.Text, out tientra);
                    }
                    decimal conno = 0;
                    if (lblNoTheoHoaDon.Text == "Tiền thừa lũy kế:")
                    {
                        lblConNo.Text = "Tiền thừa:";
                        conno = tongcongno + tientra;
                        txtConno.Text = conno.ToString();
                        txtConno.BackColor = Color.Yellow;
                    }
                    else
                    {
                        lblConNo.Text = "Còn nợ:";
                        conno = tongcongno - tientra;
                        txtConno.BackColor = Color.White;
                        if (conno < 0)
                        {
                            lblConNo.Text = "Tiền thừa:";
                            txtConno.Text = Math.Abs(conno).ToString();
                            txtConno.BackColor = Color.Yellow;
                        }
                        else
                        {
                            lblConNo.Text = "Còn nợ:";
                            txtConno.Text = conno.ToString();
                            txtConno.BackColor = Color.White;
                        }


                    }

                }
                #endregion
                #region truong hơp sua  vơi dieu kien da chay form_load

                if (_Status == 2 && _Active == true)
                {
                    decimal.TryParse(txtTongCongNo.Text, out tongcongno);
                    decimal.TryParse(txtTienTra.Text, out tientra);
                    if (_TraTheoHoaDon == true && tientra > tongcongno)
                    {
                        txtTienTra.Text = txtTongCongNo.Text;
                        decimal.TryParse(txtTienTra.Text, out tientra);
                    }
                    decimal conno = 0;
                    if (lblNoTheoHoaDon.Text == "Tiền thừa lũy kế:")
                    {
                        lblConNo.Text = "Tiền thừa:";
                        conno = tongcongno + tientra;
                        txtConno.Text = conno.ToString();
                        txtConno.BackColor = Color.Yellow;
                    }
                    else
                    {
                        lblConNo.Text = "Còn nợ:";
                        conno = tongcongno - tientra;
                        txtConno.BackColor = Color.White;

                        if (conno < 0)
                        {
                            lblConNo.Text = "Tiền thừa:";
                            txtConno.Text = Math.Abs(conno).ToString();
                            txtConno.BackColor = Color.Yellow;
                        }
                        else
                        {
                            lblConNo.Text = "Còn nợ:";
                            txtConno.Text = conno.ToString();
                            txtConno.BackColor = Color.White;
                        }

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
                        #region Tong cong no Nha cung Cap
                        DebtsProvider_Dto MyDebtsItem = new Debts_Dao().Debts_GetByProvider_ID(MyProvider.Provider_ID,Config.ChiNhanhID);
                        if (MyDebtsItem != null)
                        {
                            TongCongNo = MyDebtsItem.TotalDebts;
                            TongTienDaTra = MyDebtsItem.TotalPayment;
                        }

                        #endregion

                    }
                    if (_Status == 2)
                    {
                        TongTienDaTra -= _TienTraNo;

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
            if (_PaymentBill_ID != 0)
            {
                rptxPhieuChi rpt = new rptxPhieuChi(_PaymentBill_ID);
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
            if (cbChiNhanh.SelectedValue != null && cbChiNhanh.SelectedIndex > -1)
            {
                Load_NhaCungCap();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frDanhMuc fr = new frDanhMuc(114, 1, false);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
            LoadNganHang();
            //if (cbNganHang.Items.Count > 0)
            //{
            //    cbNganHang.SelectedIndex = cbNganHang.Items.Count - 1;
            //}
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
                    DataTable mytb = new Provider_Dao().Provider_GetByCode(cboKhachHang.Text.Trim(), (int)cbChiNhanh.SelectedValue);
                    if (mytb != null && mytb.Rows.Count == 1)
                    {
                        int value=(int)mytb.Rows[0]["Provider_ID"];
                        cboKhachHang.SelectedValue = value;
                    }
                }
            }
        }
    }
}
