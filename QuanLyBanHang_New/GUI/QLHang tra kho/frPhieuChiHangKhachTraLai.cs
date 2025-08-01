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
    public partial class frPhieuChiHangKhachTraLai : DevComponents.DotNetBar.Office2007Form
    {
        int _ReturnPayment_ID = 0;
        int _Status = 0;
        int _ReturnWarehouse_ID = 0;
        int _Customer_ID = 0;
        decimal _TienChiKhachHang = 0;
        bool _TraTheoHoaDon = false;
        bool _Active = false;
        public delegate void MyDelegate();
        public MyDelegate MySender_ReturnPayment;
        public frPhieuChiHangKhachTraLai()
        {
            InitializeComponent();
        }
        public frPhieuChiHangKhachTraLai(int Status)
        {
            InitializeComponent();
            _Status = Status;
        }


        public frPhieuChiHangKhachTraLai(int Status, int ReturnPayment_ID)
        {
            InitializeComponent();
            _Status = Status;
            _ReturnPayment_ID = ReturnPayment_ID;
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
                ReturnPayment_Dto MyReturnPayment = new ReturnPayment_Dao().ReturnPayment_GetByID(_ReturnPayment_ID);
                if (MyReturnPayment != null)
                {
                    //ReturnWarehouse_Dto MyExportItem = new ReturnWarehouse_Dao().ReturnWarehouse_GetByID(MyReturnPayment.ReturnWarehouse_ID);
                    cbChiNhanh.SelectedValue = MyReturnPayment.ChiNhanhID;
                    txtSoPhieu.Text = MyReturnPayment.Bill_Number;
                    txtSoPhieu.ReadOnly = true;                  
                    dtNgayLapPhieu.Value = MyReturnPayment.Date_ReturnPayment;
                    _TienChiKhachHang = MyReturnPayment.Amount;
                    txtTienTra.Text = _TienChiKhachHang.ToString();
                    txtGhiChu.Text = MyReturnPayment.Notes;
                    cboKhachHang.SelectedValue = MyReturnPayment.Customer_ID;
                    cboHinhThucTT.SelectedValue = MyReturnPayment.FormPaymentID;
                    //cbNganHang.SelectedValue = MyReturnPayment.BankID;
                    cboSoTaiKhoan.SelectedValue = MyReturnPayment.AccountNumber;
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
            txtSoPhieu.Text = new ReturnPayment_Dao().ReturnPayment_AutoNumber();
            dtNgayLapPhieu.Value = Config.DateNow;
            cboNhanVien.Text = Config._UserInfo.UserName;
            LoadChiNhanh();
            Load_KhachHang();
            LoadNganHang();
            Load_HinhThucTT();
            LoadSoTaiKhoan();
        }
        private void Load_HinhThucTT()
        {
            cboHinhThucTT.DataSource = new List_Dao().List_GetByTypeList_ID(95, true, "", 0, true);
            cboHinhThucTT.ValueMember = "ID";
            cboHinhThucTT.DisplayMember = "ListName";
        }
        private void LoadNganHang()
        {
            //DataTable lstNganHang = new List_Dao().List_GetByTypeName("Tên ngân hàng");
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
            DataTable mytb = new Customer_Dao().Customer_GetByChiNhanh((int)cbChiNhanh.SelectedValue, "Customer_Name,Customer_ID,Code");
            for (int i = 0; i < mytb.Rows.Count; i++)
            {
                mytb.Rows[i]["Customer_Name"] = mytb.Rows[i]["Customer_Name"] + " - Mã KH:" + mytb.Rows[i]["Code"];
                //listCustomer[i].Customer_Name = listCustomer[i].Customer_Name + " - Mã KH:" + listCustomer[i].Customer_ID;
            }
            cboKhachHang.DisplayMember = "Customer_Name";
            cboKhachHang.ValueMember = "Customer_ID";
            cboKhachHang.DataSource = mytb;
            cboKhachHang.SelectedValue = _Customer_ID;
            txtTongCongNo.BackColor = Color.White;

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Clear()
        {
            txtSoPhieu.Text = new ReturnPayment_Dao().ReturnPayment_AutoNumber();
            txtTongCongNo.Clear();
            txtTienTra.Clear();
            txtConno.Clear();
            txtDiaChi.Clear();
            txtGhiChu.Clear();

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            ReturnPayment_Dto MyReturnPaymentItem = new ReturnPayment_Dto();
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn chi nhánh");
                return;
            }
            MyReturnPaymentItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            if (cboKhachHang.SelectedValue == null || cboKhachHang.SelectedValue.ToString().Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập khách hàng");
                cboKhachHang.Focus();
                return;
            }
            MyReturnPaymentItem.Customer_ID = int.Parse(cboKhachHang.SelectedValue.ToString());
            if (new ReturnPayment_Dao().ReturnPayment_CheckNumber(txtSoPhieu.Text.Trim()) == 0 && _Status != 2)
            {
                txtSoPhieu.Focus();
                txtSoPhieu.BackColor = Color.Yellow;
                MessageBox.Show("Số phiếu đã tồn tại");
                return;
            }
            //if (cbNganHang.SelectedValue != null && cbNganHang.SelectedValue.ToString().Trim() != "")
            //{
            //    MyReturnPaymentItem.BankID = (int)cbNganHang.SelectedValue;
            //}
            MyReturnPaymentItem.FormPaymentID = (int)cboHinhThucTT.SelectedValue;
            if (cboHinhThucTT.SelectedValue != null && (int)cboHinhThucTT.SelectedValue == 347)
            {
                if (cboSoTaiKhoan.SelectedValue == null || cboSoTaiKhoan.SelectedValue.ToString().Trim() == "")
                {
                    MessageBox.Show("Bạn chưa chọn số tài khoản");
                    return;
                }
                MyReturnPaymentItem.AccountNumber = cboSoTaiKhoan.SelectedValue.ToString();
            }
            // gioi han so ngay lap phieu                  
            var result = DateTime.Compare(Config.DateNow.Date.AddDays(-Config.DateAdd), dtNgayLapPhieu.Value.Date);
            if (result >= 0 && Config.Edit == false && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Phiếu được lập quá ngày cho phép, vui lòng liên hệ admin");
                return;
            }
            txtSoPhieu.BackColor = Color.White;
            MyReturnPaymentItem.Bill_Number = txtSoPhieu.Text.Trim();
            if (Common.CheckErrordate(dtNgayLapPhieu.Value) == false)
            {
                MessageBox.Show("Ngày lập phiếu không hợp lệ");
                dtNgayLapPhieu.Focus();
                return;
            }
            MyReturnPaymentItem.Date_ReturnPayment = dtNgayLapPhieu.Value;
            decimal Amount = 0;
            decimal.TryParse(txtTienTra.Text, out Amount);
            if (Amount <= 0)
            {
                MessageBox.Show("Tiền chi phải > 0");
                txtTienTra.Focus();
                txtTienTra.BackColor = Color.Yellow;
                return;
            }
            txtTienTra.BackColor = Color.White;
            MyReturnPaymentItem.Amount = Amount;
            MyReturnPaymentItem.Notes = txtGhiChu.Text;
            MyReturnPaymentItem.ReturnWarehouse_ID = _ReturnWarehouse_ID;
            MyReturnPaymentItem.Staff_ID = Config._UserInfo.UserNameID;
            if (_Status == 1)
            {
                int Status_ReturnPayment = new ReturnPayment_Dao().ReturnPayment_Insert(MyReturnPaymentItem);
                _ReturnPayment_ID = Status_ReturnPayment;
                if (Status_ReturnPayment != 0)
                {
                    MessageBox.Show("Lưu thành công");
                    if (_ReturnWarehouse_ID == 0)
                    {
                        MySender_ReturnPayment();
                    }
                }
                Clear();

            }

            if (_Status == 2)
            {
                MyReturnPaymentItem.ReturnPayment_ID = _ReturnPayment_ID;
                int Status_Returnpayment = new ReturnPayment_Dao().ReturnPayment_Update(MyReturnPaymentItem);
                _ReturnPayment_ID = Status_Returnpayment;
                if (Status_Returnpayment != 0)
                {
                    MessageBox.Show("Lưu Thành công");
                    MySender_ReturnPayment();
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
            if (cboKhachHang.SelectedValue != null && cboKhachHang.SelectedValue.ToString().Trim() != "" && cboKhachHang.SelectedIndex>-1)
            {
                if (_Status != 2)
                {
                    txtTienTra.Clear();
                    txtConno.Clear();
                    txtConno.BackColor = Color.White;
                }

                Customer_Dto MyCustomer = new Customer_Dao().Customer_GetByID(int.Parse(cboKhachHang.SelectedValue.ToString()));
                if (MyCustomer != null)
                {
                    txtDiaChi.Text = MyCustomer.Address;
                    decimal TongCongNo = 0;
                    decimal TongTienDaTra = 0;
                    if (_TraTheoHoaDon == false)
                    {
                        lblNoTheoHoaDon.Text = "Tổng công nợ:";
                        #region Tong cong no cua khach hang
                        DataTable DebtsTb = new Debts_Dao().Debts_GetAllCustomer(MyCustomer.Customer_ID);
                        if (DebtsTb != null && DebtsTb.Rows.Count > 0)
                        {
                            TongCongNo = (decimal)DebtsTb.Rows[0]["TotalDebts"];
                        }
                      
                        #endregion
                    }
                    else
                    {
                        lblNoTheoHoaDon.Text = "Nợ theo hóa đơn:";
                        TongCongNo = new ReturnWarehouse_Dao().ReturnWarehouse_GetSumByReturnWarehouse_ID(_ReturnWarehouse_ID);
                        TongTienDaTra = new ReturnPayment_Dao().ReturnPayment_GetSumByReturnWarehouse_ID(_ReturnWarehouse_ID);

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
            if (_ReturnPayment_ID != 0)
            {
                rptxPhieuChiTienChoKhachHang rpt = new rptxPhieuChiTienChoKhachHang(_ReturnPayment_ID);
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
            if (cbChiNhanh.SelectedValue == null || cbChiNhanh.SelectedIndex > -1)
            {
                Load_KhachHang();
            }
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
