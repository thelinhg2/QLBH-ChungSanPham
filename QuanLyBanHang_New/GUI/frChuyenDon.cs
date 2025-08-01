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
    public partial class frChuyenDon : DevComponents.DotNetBar.Office2007Form
    {
        string _LoaiDon;
        int _ID;       
        public frChuyenDon()
        {
            InitializeComponent();
        }
        public frChuyenDon(string LoaiDon,int ID)
        {
            InitializeComponent();
            _LoaiDon = LoaiDon;
            _ID = ID;
        } 
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (_LoaiDon == "Bán hàng")
            {
                int result = new Export_Dao().Export_ChuyenDon(_ID, Config._UserInfo.UserNameID, (int)cboNguoiBan.SelectedValue);
                if (result > 0)
                {
                    MessageBox.Show("Chuyển đơn thành công");
                    this.Close();
                }
            }
        }
        private void Load_NguoiDung()
        {
            cboNguoiBan.DisplayMember = "UserName";
            cboNguoiBan.ValueMember = "UserNameID";
            DataTable mytb = new User_Dao().User_GetAll();
            DataRow row = mytb.NewRow();
            row["UserName"] = "-----";
            row["UserNameID"] = -1;
            mytb.Rows.InsertAt(row, 0);
            cboNguoiBan.DataSource = mytb;
        }
        private void frThoiGian_Load(object sender, EventArgs e)
        {
            Load_NguoiDung();
        }


    }
}
