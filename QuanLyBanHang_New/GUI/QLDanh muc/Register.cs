using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Business;

namespace QuanLyBanHang_New
{
    public partial class frRegister :DevComponents.DotNetBar.Office2007Form
    {
        int _active = 0;
        public frRegister()
        {
            InitializeComponent();
        }
        public frRegister(int acitve)
        {
            InitializeComponent();
            _active = acitve;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string UserName = txtUserName.Text.Trim();
            string Serial = mkSerial.Text.Trim();
            UserName = Common.MD5(UserName+"1418");
            Serial=Serial.Replace("-","");
            if (UserName == Serial)
            {
                System.IO.File.Create(Application.StartupPath + @"\Licenses.dll").Close();               
                System.IO.StreamWriter Write = new System.IO.StreamWriter(Application.StartupPath + @"\Licenses.dll",true);
                Write.WriteLine(Serial);
                Write.Close();
                frLogin fr = new frLogin();
                fr.Show();
                this.Hide();           
            }
            else
            {
                lblRegistor.Text = "Serial Invalid";
            }
          
        }
    
        public bool CheckLicenses(string UserName, string Serial)
        {          
            UserName = Common.MD5(UserName+"1418");
            Serial = Serial.Replace("-", "");
            if (UserName == Serial)
            {
                return true;
            }
            return false;            
        }
    
        private void frRegister_Load(object sender, EventArgs e)
        {
            DataTable MyExport = new DataAcess.Export_Dao().Export_GetAll();
            if (MyExport.Rows.Count < 300)
            {
                if (_active == 0)
                {
                    frLogin fr = new frLogin();
                    fr.ShowDialog();
                    this.Close();
                }
                else
                {
                    txtUserName.Text = new MachineInfo().GetVolumeSerial("C");
                }
              
              
            }
            else
            {
                txtUserName.Text = new MachineInfo().GetVolumeSerial("C");
                if (System.IO.File.Exists(Application.StartupPath + @"\Licenses.dll") == true)
                {
                    string UserName, Serial;
                    System.IO.StreamReader Read = new System.IO.StreamReader(Application.StartupPath + @"\Licenses.dll");
                    UserName = new MachineInfo().GetVolumeSerial("C");
                    Serial = Read.ReadLine();
                    Read.Close();
                    if (UserName != null && Serial != null)
                    {
                        if (CheckLicenses(UserName, Serial) == true)
                        {
                            frLogin fr = new frLogin();
                            fr.ShowDialog();
                            this.Close();


                        }
                    }


                }
            }
           
     
        }
    }
}
