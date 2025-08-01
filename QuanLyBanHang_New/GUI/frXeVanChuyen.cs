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
using PresentationControls;

namespace QuanLyBanHang_New
{
    public partial class frXeVanChuyen : DevComponents.DotNetBar.Office2007Form
    {
        public frXeVanChuyen()
        {
            InitializeComponent();
        }

        private void frXeVanChuyen_Load(object sender, EventArgs e)
        {
            dgrDonViVanChuyen.AutoGenerateColumns = false;
            dgrLaiXe.AutoGenerateColumns = false;
            Load_DonViVanChuyen();
            Load_LaiXe();
        }
        public void Load_DonViVanChuyen()
        {
            string tukhoa = txtTuKhoa.Text.Trim();
            string sql = string.Format("Select * From TIENTIEN_QLBH_List Where ChiNhanhID={0} And Type_ID=117", Config.ChiNhanhID);
            if (tukhoa != "")
            {
                 sql = string.Format("Select * From TIENTIEN_QLBH_List Where ChiNhanhID={0} And Type_ID=117 And (ListName Like N'%{1}%' Or Notes Like N'%{1}%')",Config.ChiNhanhID, tukhoa);
            }
            DataTable mytb = new List_Dao().GetByOptions(sql);
            dgrDonViVanChuyen.DataSource = mytb;
        }
        public void Load_LaiXe()
        {
            string sql = string.Format("Select * From TIENTIEN_QLBH_List Where ChiNhanhID={0} And Type_ID=118", Config.ChiNhanhID);
            DataTable mytb = new List_Dao().GetByOptions(sql);
            dgrLaiXe.DataSource = mytb;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            List<List_Dto> lstDonViVanChuyen = new List<List_Dto>();
            List<List_Dto> lstLaiXe = new List<List_Dto>();
            if (dgrDonViVanChuyen.Rows.Count < 1)
            {
                MessageBox.Show("Bạn chưa chọn đơn vị vận chuyển");
                return;
            }
            if (dgrLaiXe.Rows.Count < 1)
            {
                MessageBox.Show("Bạn chưa chọn lái xe");
                return;
            }

            for (int i = 0; i < dgrDonViVanChuyen.Rows.Count; i++)
            {
                if (dgrDonViVanChuyen.Rows[i].Cells[0].Value != null && dgrDonViVanChuyen.Rows[i].Cells[0].Value + "" != "")
                {
                    var check = (bool)dgrDonViVanChuyen.Rows[i].Cells[0].Value;
                    if (check == true)
                    {
                        List_Dto obj = new List_Dto();
                        obj.ListName = dgrDonViVanChuyen.Rows[i].Cells[2].Value + "";
                        obj.Code = dgrDonViVanChuyen.Rows[i].Cells[1].Value + "";
                        lstDonViVanChuyen.Add(obj);
                    }
                   
                }
            }

            for (int i = 0; i < dgrLaiXe.Rows.Count; i++)
            {
                if (dgrLaiXe.Rows[i].Cells[0].Value != null && dgrLaiXe.Rows[i].Cells[0].Value + "" != "")
                {
                    var check = (bool)dgrLaiXe.Rows[i].Cells[0].Value;
                    if (check == true)
                    {
                        List_Dto obj = new List_Dto();
                        obj.ListName = dgrLaiXe.Rows[i].Cells[2].Value + "";
                        obj.Code = dgrLaiXe.Rows[i].Cells[1].Value + "";
                        lstLaiXe.Add(obj);
                    }

                }
            }

            if (lstDonViVanChuyen.Count > 0)
            {
                Config.lstDonViVanChuyen = lstDonViVanChuyen;
            }
            if (lstLaiXe.Count > 0)
            {
                Config.lstLaiXe = lstLaiXe;
            }
            
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            Load_DonViVanChuyen();
        }
    }
}
