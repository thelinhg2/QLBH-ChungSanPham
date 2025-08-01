using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class InternalReceivables_Dto
    {
        public int ID { get; set; }
        public int InternalReceivablesID { get; set; }
        public decimal MoneyInternal { get; set; }
        public DateTime DateInternalReceivables { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public int WarehouseID { get; set; }
        public int Status { get; set; }
        public string Note { get; set; }
        public int ProjectID { get; set; }
        public int NguoiThuID { get; set; }
        public int ChiNhanhID { get; set; }
        public int FormPaymentID { get; set; }
        public string AccountNumber { get; set; }
    }
}
