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
using Dto;
namespace QuanLyBanHang_New
{
    public partial class frChiTietCongNo:Form
    {
        int _Customer_ID = 0;
        int _Provider_ID = 0;
        int _Status = 0;
        public frChiTietCongNo()
        {
            InitializeComponent();
        }
        public frChiTietCongNo(int Customer_ID)
        {
            InitializeComponent();
            _Customer_ID = Customer_ID;
         
        }
        public frChiTietCongNo(int Provider_ID, int Status=0)
        {
            InitializeComponent();
            _Status = Status;
            _Provider_ID = Provider_ID;
        }

        private void frChiTietCongNo_Load(object sender, EventArgs e)
        {
            dgrChiTietCongNo.AutoGenerateColumns = false;
            if (_Status == 0)
            {
                dgrChiTietCongNo.DataSource = new DetailDebts_Dao().DetailDebts_GetByCustomer(_Customer_ID);
               
            }
            else
            {
                dgrChiTietCongNo.DataSource = new DetailDebts_Dao().DetailDebts_GetByProvider(_Provider_ID);
            }

        }
       
    }
}
