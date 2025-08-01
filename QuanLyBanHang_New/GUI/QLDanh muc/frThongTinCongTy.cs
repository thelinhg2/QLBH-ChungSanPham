using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Business;
using Dto;
using DataAcess;
using System.IO;

namespace QuanLyBanHang_New
{
    public partial class frThongTinCongTy : DevComponents.DotNetBar.Office2007Form
    {
        int _Status = 0;
        int _CompanyInfo_ID = 0;
        public frThongTinCongTy()
        {
            InitializeComponent();
        }
        string FileName = "";
        string FileNameQR = "";
        private void btnChon_Click(object sender, EventArgs e)
        {
            OpenFileDialog OpenDialog = new OpenFileDialog();
            OpenDialog.Filter = Config._FormatImages;
            if (OpenDialog.ShowDialog() == DialogResult.OK)
            {

                System.IO.FileInfo FileInfo = new System.IO.FileInfo(OpenDialog.FileName);
                float size = FileInfo.Length / 1024;
                if (size < 10000)
                {
                    ptrLogo.ImageLocation = OpenDialog.FileName;
                    ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
                    FileName = OpenDialog.FileName;
                }
                else
                {
                    MessageBox.Show("File anh không được lớn hơn 10MB");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            FileName = null;
            ptrLogo.ImageLocation = FileName;
            ptrLogo.Image = null;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            CompanyInfo_Dto MyCompanyItem = new CompanyInfo_Dto();

            if (txtTenCongTy.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên đơn vị");
                txtTenCongTy.BackColor = Color.Yellow;
                txtTenCongTy.Focus();
                return;
            }
            MyCompanyItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            txtTenCongTy.BackColor = Color.White;
            MyCompanyItem.Company_Name = txtTenCongTy.Text.Trim();
            if (txtDiaChi.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập địa chỉ");
                txtDiaChi.BackColor = Color.Yellow;
                txtDiaChi.Focus();
                return;

            }
            txtDiaChi.BackColor = Color.White;
            MyCompanyItem.Company_Address = txtDiaChi.Text.Trim();
            MyCompanyItem.Company_PhoneNumber = txtDienThoai.Text.Trim();
            MyCompanyItem.Company_Fax = txtFax.Text.Trim();
            if (txtEmail.Text.Trim() != "")
            {
                if (Common.CheckEmail(txtEmail.Text.Trim()) == false)
                {
                    MessageBox.Show("Email không hợp lệ");
                    txtEmail.BackColor = Color.Yellow;
                    txtEmail.Focus();
                    return;
                }
                else
                {
                    MyCompanyItem.Company_Email = txtEmail.Text.Trim();
                }

            }
            MyCompanyItem.Company_Website = txtWebsite.Text.Trim();
            MyCompanyItem.Company_Business = txtLvKinhDoanh.Text.Trim();
            MyCompanyItem.Tax_Code = txtMaSoThue.Text.Trim();
            MyCompanyItem.License_Business = txtGiayPhepKD.Text.Trim();
            MyCompanyItem.Company_Note = txtGhiChu.Text.Trim();
            if (FileName != "" && ptrLogo.Image != null)
            {
                MyCompanyItem.Company_Logo = new Common().ImageInsert(ptrLogo);

            }
            if (FileNameQR != "" && ptrQr.Image != null)
            {
                MyCompanyItem.QrCode = new Common().ImageInsert(ptrQr);

            }

            //if (_Status == 1)
            //{
            new CompanyInfo_Dao().CompanyInfo_Insert(MyCompanyItem);
            MessageBox.Show("Lưu thành công");
            Load_ThongTinCongTy();
            //}
            //if (_Status == 2)
            //{
            //    MyCompanyItem.Company_ID = _CompanyInfo_ID;
            //    new CompanyInfo_Dao().CompanyInfo_Update(MyCompanyItem);
            //    MessageBox.Show("Lưu thành công");
            //}



        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Load_ThongTinCongTy()
        {
            dgrDanhSach.AutoGenerateColumns = false;
            dgrDanhSach.DataSource = new CompanyInfo_Dao().CompanyInfo_GetAll();

        }
        private void frThongTinCongTy_Load(object sender, EventArgs e)
        {
            LoadChiNhanh();
            Load_ThongTinCongTy();
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().List_GetByTypeName("Chi nhánh");
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }
        private void dgrDanhSach_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            //int index = dgrDanhSach.CurrentRow.Index;
            ptrLogo.Image = null;
            ptrQr.Image = null;
            int ID = int.Parse(dgrDanhSach.Rows[e.RowIndex].Cells[0].Value.ToString());
            CompanyInfo_Dto MyLstItem = new CompanyInfo_Dao().CompanyInfo_GetBy_ID(ID);
            _CompanyInfo_ID = MyLstItem.Company_ID;
            txtTenCongTy.Text = MyLstItem.Company_Name;
            txtDiaChi.Text = MyLstItem.Company_Address;
            txtDienThoai.Text = MyLstItem.Company_PhoneNumber;
            txtEmail.Text = MyLstItem.Company_Email;
            txtFax.Text = MyLstItem.Company_Fax;
            txtGhiChu.Text = MyLstItem.Company_Note;
            txtGiayPhepKD.Text = MyLstItem.License_Business;
            txtLvKinhDoanh.Text = MyLstItem.Company_Business;
            txtMaSoThue.Text = MyLstItem.Tax_Code;
            txtWebsite.Text = MyLstItem.Company_Website;
            cbChiNhanh.SelectedValue = MyLstItem.ChiNhanhID;
            if (MyLstItem.Company_Logo != null)
            {
                ptrLogo.Image = Image.FromStream(new Common().GetImage(MyLstItem.Company_Logo));
                ptrLogo.SizeMode = PictureBoxSizeMode.Zoom;
                FileName = "FileName";
            }
            if (MyLstItem.QrCode != null)
            {
                ptrQr.Image = Image.FromStream(new Common().GetImage(MyLstItem.QrCode));
                ptrQr.SizeMode = PictureBoxSizeMode.Zoom;
                FileNameQR = "FileNameQR";
            }
        }

        private void btnXoaCty_Click(object sender, EventArgs e)
        {
            int index = dgrDanhSach.CurrentRow.Index;
            int ID = int.Parse(dgrDanhSach.Rows[index].Cells[0].Value.ToString());
            new CompanyInfo_Dao().CompanyInfo_Delete(ID);
            Load_ThongTinCongTy();

        }

        private void btnActive_Click(object sender, EventArgs e)
        {
            int index = dgrDanhSach.CurrentRow.Index;
            int ID = int.Parse(dgrDanhSach.Rows[index].Cells[0].Value.ToString());
            if (!File.Exists(Application.StartupPath + @"\InfoReport.txt"))
            {
                File.Create(Application.StartupPath + @"\InfoReport.txt").Close();

            }
            StreamWriter wr = new StreamWriter(Application.StartupPath + @"\InfoReport.txt", true);
            wr.WriteLine(ID);
            wr.Close();

        }

        private void btnChonQR_Click(object sender, EventArgs e)
        {
            OpenFileDialog OpenDialog = new OpenFileDialog();
            OpenDialog.Filter = Config._FormatImages;
            if (OpenDialog.ShowDialog() == DialogResult.OK)
            {

                System.IO.FileInfo FileInfo = new System.IO.FileInfo(OpenDialog.FileName);
                float size = FileInfo.Length / 1024;
                if (size < 10000)
                {
                    ptrQr.ImageLocation = OpenDialog.FileName;
                    ptrQr.SizeMode = PictureBoxSizeMode.Zoom;
                    FileNameQR = OpenDialog.FileName;
                }
                else
                {
                    MessageBox.Show("File anh không được lớn hơn 10MB");
                }
            }
        }

        private void btnXoaQr_Click(object sender, EventArgs e)
        {
            FileNameQR = null;
            ptrQr.ImageLocation = FileNameQR;
            ptrQr.Image = null;
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            CompanyInfo_Dto MyCompanyItem = new CompanyInfo_Dto();
            MyCompanyItem.ChiNhanhID = (int)cbChiNhanh.SelectedValue;
            if (txtTenCongTy.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên đơn vị");
                txtTenCongTy.BackColor = Color.Yellow;
                txtTenCongTy.Focus();
                return;
            }
            txtTenCongTy.BackColor = Color.White;
            MyCompanyItem.Company_Name = txtTenCongTy.Text.Trim();
            if (txtDiaChi.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập địa chỉ");
                txtDiaChi.BackColor = Color.Yellow;
                txtDiaChi.Focus();
                return;
            }
            txtDiaChi.BackColor = Color.White;
            MyCompanyItem.Company_Address = txtDiaChi.Text.Trim();
            MyCompanyItem.Company_PhoneNumber = txtDienThoai.Text.Trim();
            MyCompanyItem.Company_Fax = txtFax.Text.Trim();
            if (txtEmail.Text.Trim() != "")
            {
                if (Common.CheckEmail(txtEmail.Text.Trim()) == false)
                {
                    MessageBox.Show("Email không hợp lệ");
                    txtEmail.BackColor = Color.Yellow;
                    txtEmail.Focus();
                    return;
                }
                else
                {
                    MyCompanyItem.Company_Email = txtEmail.Text.Trim();
                }

            }
            MyCompanyItem.Company_Website = txtWebsite.Text.Trim();
            MyCompanyItem.Company_Business = txtLvKinhDoanh.Text.Trim();
            MyCompanyItem.Tax_Code = txtMaSoThue.Text.Trim();
            MyCompanyItem.License_Business = txtGiayPhepKD.Text.Trim();
            MyCompanyItem.Company_Note = txtGhiChu.Text.Trim();
            if (FileName != "" && ptrLogo.Image != null)
            {
                MyCompanyItem.Company_Logo = new Common().ImageInsert(ptrLogo);

            }
            if (FileNameQR != "" && ptrQr.Image != null)
            {
                MyCompanyItem.QrCode = new Common().ImageInsert(ptrQr);
            }
            MyCompanyItem.Company_ID = _CompanyInfo_ID;
            new CompanyInfo_Dao().CompanyInfo_Update(MyCompanyItem);
            MessageBox.Show("Lưu thành công");
            Load_ThongTinCongTy();

        }
    }
}
