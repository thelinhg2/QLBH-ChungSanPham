using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Dto
{
    public class CashFund_Dto
    {
        public string CustomerName { get; set; }
        public decimal DebtsExport { get; set; }
        public decimal PaymentExport { get; set; }
        public string ProviderName { get; set; }
        public decimal DebtsImport { get; set; }
        public decimal PaymentImport { get; set; }
        public string SpendingInternalName { get; set; }
        public decimal MoneySpedingInternal { get; set; }
    }
    public class BaoCaoQuyTienMat
    {
        public string SoChungTu { get; set; }      
        public DateTime NgayLapPhieu { get; set; }
        public decimal Thu { get; set; }
        public decimal Chi { get; set; }
        public string DienGiai { get; set; }
        public string HinhThuc { get; set; }
        public decimal Ton { get; set; }
        public string GhiChu { get; set; }
    }
}
