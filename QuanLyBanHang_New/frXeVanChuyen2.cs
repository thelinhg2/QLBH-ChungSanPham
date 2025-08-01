using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DataAcess;
using Business;

namespace QuanLyBanHang_New
{
    public partial class frXeVanChuyen2 : Form
    {
        public frXeVanChuyen2()
        {
            InitializeComponent();
        }

        private void frXeVanChuyen2_Load(object sender, EventArgs e)
        {
            Load_DonViVanChuyen();
        }
        public void Load_DonViVanChuyen()
        {
            string sql = string.Format("Select * From TIENTIEN_QLBH_List Where ChiNhanhID={0} And Type_ID=117", Config.ChiNhanhID);
            DataTable mytb = new List_Dao().GetByOptions(sql);
            ppXeVanChuyen.DataSource = mytb;
            ppXeVanChuyen.ValueMember = "Code";
            ppXeVanChuyen.DisplayMember = "ListName";
        }
    }
}
