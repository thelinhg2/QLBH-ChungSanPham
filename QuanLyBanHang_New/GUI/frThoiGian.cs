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
    public partial class frThoiGian : DevComponents.DotNetBar.Office2007Form
    {
        int _Customer_ID = 0;
        int _Provider_ID = 0;
        int _Status_ID = 0;
        DateTime? _dtTuNgay = null;
        DateTime? _dtDenNgay = null;
        public frThoiGian()
        {
            InitializeComponent();
        }
        public frThoiGian(int Customer_ID)
        {
            InitializeComponent();
            _Customer_ID = Customer_ID;
        }
        public frThoiGian(int Customer_ID, DateTime dtTuNgay, DateTime dtDenNgay)
        {
            InitializeComponent();
            _Customer_ID = Customer_ID;
            _dtTuNgay = dtTuNgay;
            _dtDenNgay = dtDenNgay;
        }
        public frThoiGian(int Provider_ID, int Status)
        {
            InitializeComponent();
            _Provider_ID = Provider_ID;
            _Status_ID = Status;
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (Common.CheckErrordate(dtToDate.Value) == false)
            {
                MessageBox.Show("Ngày bắt đầu không hợp lệ");
                return;
            }
            if (Common.CheckErrordate(dtFromDate.Value) == false)
            {
                MessageBox.Show("Ngày kết thúc không hợp lệ");
                return;
            }
            if (_Status_ID == 3)
            {
                //bao cao hoat dong san xuat kinh doanh
                BaoCaoHDSXKD obj = new BaoCaoHDSXKD();
                DateTime tuNgay = dtToDate.Value.Date;
                DateTime denNgay = dtFromDate.Value.Date.AddDays(1).AddMinutes(-1);
                int thang = denNgay.Month - tuNgay.Month;
                DateTime tempTuNgay = new DateTime();
                DateTime tempDenNgay = new DateTime();

                if (thang > 0)
                {
                    for (int i = tuNgay.Month; i <= denNgay.Month; i++)
                    {
                        // nêu la thang dau tien
                        if (i == tuNgay.Month)
                        {
                            tempTuNgay = tuNgay;
                            tempDenNgay = new DateTime(tuNgay.Year, tuNgay.Month, DateTime.DaysInMonth(tuNgay.Year, tuNgay.Month));
                        }
                        else if (i == tuNgay.Month)
                        {
                            tempTuNgay = new DateTime(denNgay.Year, denNgay.Month, 1);
                            tempDenNgay = denNgay;
                        }
                        else
                        {

                        }
                    }
                }


                DataTable tbDoanhThu = new Export_Dao().Export_DoanhThu(tuNgay, denNgay, Config.ChiNhanhID);
                if (tbDoanhThu != null && tbDoanhThu.Rows.Count > 0 && tbDoanhThu.Rows[0]["DoanhThu"] + "" != "" && tbDoanhThu.Rows[0]["ChietKhau"] + "" != "")
                {
                    obj.DoanhThu = Math.Round((decimal)tbDoanhThu.Rows[0]["DoanhThu"], Config._LamTronTongCong);
                    obj.ChietKhau = Math.Round((decimal)tbDoanhThu.Rows[0]["ChietKhau"], Config._LamTronTongCong);
                }

                DataTable tbGiaTriHangBiTraLai = new ReturnWarehouse_Dao().ReturnWarehouse_GiaTriHangBiTraLai(tuNgay, denNgay, Config.ChiNhanhID);
                if (tbGiaTriHangBiTraLai != null && tbGiaTriHangBiTraLai.Rows.Count > 0 && tbGiaTriHangBiTraLai.Rows[0]["GiaTriHangBiTraLai"] + "" != "")
                {
                    obj.GiaTriHangTraLai = (decimal)tbGiaTriHangBiTraLai.Rows[0]["GiaTriHangBiTraLai"];
                }
                obj.GiamTruDoanhThu = obj.ChietKhau + obj.GiaTriHangTraLai;
                obj.DoanhThuThuan = obj.DoanhThu - obj.GiamTruDoanhThu;
                obj.GiaVon = Math.Round((decimal)tbDoanhThu.Rows[0]["GiaVon"], Config._LamTronTongCong);
                obj.LoiNhuanGop = obj.DoanhThuThuan - obj.GiaVon;

                var tbChiPhi = new SpendingInternal_Dao().ChiPhi(tuNgay, denNgay, Config.ChiNhanhID);
                if (tbChiPhi != null && tbChiPhi.Rows.Count > 0 && tbChiPhi.Rows[0]["ChiPhi"] + "" != "")
                {
                    obj.ChiPhi = (decimal)tbChiPhi.Rows[0]["ChiPhi"];
                }
                var tbThu = new InternalReceivables_Dao().Thu(tuNgay, denNgay, Config.ChiNhanhID);
                if (tbThu != null && tbThu.Rows.Count > 0 && tbThu.Rows[0]["Thu"] + "" != "")
                {
                    obj.ThuNhap = (decimal)tbThu.Rows[0]["Thu"];
                }
                obj.LoiNhuanTuHDSXKD = obj.LoiNhuanGop - obj.ChiPhi;
                obj.LoiNhuanThuan = obj.LoiNhuanTuHDSXKD + obj.ThuNhap;

                obj.KyBaoCao = "(Từ ngày " + tuNgay.ToString("dd/MM/yyyy") + " Đến ngày " + denNgay.ToString("dd/MM/yyyy") + ")";
                rptxBaoCaoHDSXKD rpt = new rptxBaoCaoHDSXKD(obj);
                frView fr = new frView(rpt);
                fr.Show();
                return;
            }


            if (_Status_ID == 0)
            {
                List<DetailDebts_Dto> MylistDetailDebts = new DetailDebts_Dao().DetailDebts_GetByCustomer(_Customer_ID, Convert.ToDateTime(dtToDate.Text + " 00:00:00 SA"), Convert.ToDateTime(dtFromDate.Text + " 11:59:59 CH"));
                if (MylistDetailDebts.Count > 0)
                {
                    rptxChiTietCongNoKhachHang rpt = new rptxChiTietCongNoKhachHang(_Customer_ID);
                    frView fr = new frView(rpt, MylistDetailDebts);
                    fr.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Danh sach rỗng");
                }
            }
            else
            {
                List<DetailDebts_Dto> MylistDetailDebts = new DetailDebts_Dao().DetailDebts_GetByProvider(_Provider_ID, Convert.ToDateTime(dtToDate.Text + " 00:00:00 SA"), Convert.ToDateTime(dtFromDate.Text + " 11:59:59 CH"));
                if (MylistDetailDebts.Count > 0)
                {
                    rptxChiTietCongNoNCC rpt = new rptxChiTietCongNoNCC(_Provider_ID);
                    frView fr = new frView(rpt, MylistDetailDebts);
                    fr.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Danh sach rỗng");
                }
            }
        }

        private void frThoiGian_Load(object sender, EventArgs e)
        {
            if (_dtTuNgay.HasValue && _dtDenNgay.HasValue)
            {
                dtToDate.Value = _dtTuNgay.Value;
                dtFromDate.Value = _dtDenNgay.Value;
            }
            else
            {
                dtToDate.Value = Config.DateNow;
                dtFromDate.Value = Config.DateNow;
            }
   
        }


    }
}
