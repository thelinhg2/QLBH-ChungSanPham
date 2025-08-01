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
    public partial class frChiNhanh :DevComponents.DotNetBar.Office2007Form
    {
        public frChiNhanh()
        {
            InitializeComponent();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frChiNhanh_Load(object sender, EventArgs e)
        {
            LoadChiNhanh();
        }
        private void LoadChiNhanh()
        {
            DataTable lstChiNhanh = new List_Dao().GetChiNhanhByIds(Config._UserInfo.ChiNhanhID);
            cbChiNhanh.DisplayMember = "ListName";
            cbChiNhanh.ValueMember = "ID";
            cbChiNhanh.DataSource = lstChiNhanh;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            Config.Temp = (int)cbChiNhanh.SelectedValue;
            this.Close();
        }
       
    }
}
