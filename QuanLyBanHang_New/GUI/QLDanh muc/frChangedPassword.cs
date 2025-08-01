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
    public partial class frChangedPassword :DevComponents.DotNetBar.Office2007Form
    {
        public frChangedPassword()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAppLy_Click(object sender, EventArgs e)     
        {
            User_Dto MyUserItem = new User_Dto();
            MyUserItem.UserName = txtUserName.Text.Trim();
            MyUserItem.Password = txtPassword.Text.Trim();
            MyUserItem.Password = Common.MD5(MyUserItem.Password);
            List<User_Dto> lstUser = new  User_Dao().User_Login(MyUserItem.UserName, MyUserItem.Password);
            if (lstUser.Count==1)
            {               
                if (txtNewPassword.Text.Trim()!=txtConfirmNewPassword.Text.Trim())
                {
                    lblRegistor.Text = "Mật khẩu mới không giống nhau vui lòng kiểm tra lại";
                }
                else
                {
                    MyUserItem = lstUser[0];
                    MyUserItem.Password = Common.MD5(txtNewPassword.Text.Trim());
                    if (new User_Dao().User_Update(MyUserItem) == 0)
                    {
                        lblRegistor.Text = "Tài khoản này đã tồn tại";
                    }
                    else
                    {
                        lblRegistor.Text = "Đổi mật khẩu thành công";
                    }
                    
                }
         
                  
            }
            else
            {
                lblRegistor.Text = "Tên đăng nhập hoặc mật khẩu hiện tại không đúng";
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
                txtNewPassword.Focus();
            }
        }

        private void txtNewPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtConfirmNewPassword.Focus();
            }
        }

        private void txtConfirmNewPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnAppLy.Focus();
            }
        }
    }
}
