using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Dto;
using Business;
using DataAcess;

namespace QuanLyBanHang_New
{
    
    public partial class frLogin :DevComponents.DotNetBar.Office2007Form
    {
        public frLogin()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)     
        {
            User_Dto MyUser = new User_Dto();
            MyUser.UserName = txtUserName.Text.Trim();
            MyUser.Password = txtPassword.Text.Trim();
            MyUser.Password = Common.MD5(MyUser.Password);     
            List<User_Dto>  lstUser = new  User_Dao().User_Login(MyUser.UserName, MyUser.Password,Config._Version);
            if (lstUser.Count==1)
            {
                Config._UserInfo = lstUser[0];
                Config_Dto objConfig = new Config_Dao().Config_GetByID(1);
                if (objConfig != null)
                {
                    Config.Edit = objConfig.Edit;
                    Config.DateEdit = objConfig.DateEdit;
                    Config.DateAdd = objConfig.DateAdd;
                    Config.DateNow = new Config_Dao().Config_GetDateNow();
                    Config.EditInventoriesBegin = objConfig.EditInventoriesBegin;  
                 
                }

                List_Dto objKhuVuc = new List_Dao().List_GetByName("Sử dụng danh mục CRM");
                if (objKhuVuc != null)
                {
                    Config.IsDanhMucCRM = true;
                }

                List_Dto objTrungSoDienThoai = new List_Dao().List_GetByName("Cho phép khách hàng trùng số điện thoại");
                if (objTrungSoDienThoai != null)
                {
                    Config.ChoPhepKhachHangTrungSoDienThoai = objTrungSoDienThoai.Status;
                }
                List_Dto objAmKho = new List_Dao().List_GetByName("Cho phép xuất âm kho");
                if (objAmKho != null)
                {
                    Config.AmKho = objAmKho.Status;
                }
                List_Dto objCapNhatGiaMoi = new List_Dao().List_GetByName("Tự động cập nhật giá mới");
                if (objCapNhatGiaMoi != null)
                {
                    Config.CapNhatGiaMoiNhat = (objCapNhatGiaMoi.Status);
                }

                List_Dto objChoPhepSoLuongAm = new List_Dao().List_GetByName("Cho phép số lượng âm");
                if(objChoPhepSoLuongAm!=null)
                {
                    Config.IsSoLuongAm = objChoPhepSoLuongAm.Status;

                }    

                List_Dto objTuDongQuyDoi = new List_Dao().List_GetByName("Tự động quy đổi");
                if (objTuDongQuyDoi != null)
                {
                    Config.TuDongQuyDoi = objTuDongQuyDoi.Status;
                }
                List_Dto objHienThiCanhBao = new List_Dao().List_GetByName("Hiển thị cảnh báo sửa ký số");
                if (objHienThiCanhBao != null)
                {
                    Config.HienThiCanhBao = objHienThiCanhBao.Status;
                }
                this.Hide();  
                frChuyenChiNhanh fr2 = new frChuyenChiNhanh();
                fr2.StartPosition = FormStartPosition.CenterScreen;
                fr2.ShowDialog();
                //fr2.Hide();

                frMain fr = new frMain();
                fr.StartPosition = FormStartPosition.CenterScreen;
                fr.WindowState = FormWindowState.Maximized;
                fr.ShowDialog();

            }
            else
            {
                lblRegistor.Text ="Tên đăng nhập hoặc mật khẩu không đúng";
            }

          
        }
    
      
        private void frLogin_Load(object sender, EventArgs e)
        {
                       
              
     
        }

        private void txtUserName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin.Focus();
                SendKeys.Send("{ENTER}");

            }
        }
    }
}
