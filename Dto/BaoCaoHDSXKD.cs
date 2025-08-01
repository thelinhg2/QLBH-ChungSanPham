using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Dto
{
    public class BaoCaoHDSXKD
    {
        public decimal DoanhThu { get; set; }
        public decimal GiamTruDoanhThu { get; set; }
        public decimal ChietKhau { get; set; }
        public decimal GiaTriHangTraLai { get; set; }
        public decimal DoanhThuThuan { get; set; }
        public decimal GiaVon { get; set; }
        public decimal LoiNhuanGop { get; set; }
        public decimal ChiPhi { get; set; }
        public decimal LoiNhuanTuHDSXKD { get; set; }
        public decimal ThuNhap { get; set; }
        public decimal LoiNhuanThuan { get; set; }
        public BaoCaoHDSXKD()
        {
            this.DoanhThu = 0;
            this.GiamTruDoanhThu = 0;
            this.ChietKhau = 0;
            this.GiaTriHangTraLai = 0;
            this.DoanhThuThuan = 0;
            this.GiaVon = 0;
            this.LoiNhuanGop = 0;
            this.ChiPhi = 0;
            this.ThuNhap = 0;
            this.LoiNhuanTuHDSXKD = 0;
            this.LoiNhuanThuan = 0;

        }
        public string KyBaoCao { get; set; }
    }

}
