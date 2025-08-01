using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class ReturnPaymentProvider_Dto
    {
        public int ReturnPaymentProvider_ID { get; set; }
        public string Bill_Number { get; set; }
        public DateTime Date_ReturnPaymentProvider { get; set; }
        public decimal Amount { get; set; }
        public string Notes { get; set; }
        public int ReturnWarehouse_ID { get; set; }
        public int Provider_ID { get; set; }
        public int Staff_ID { get; set; }
        public int WarehouseID { get; set; }
        public int ChiNhanhID { get; set; }
        public int FormPaymentID { get; set; }
        public string AccountNumber { get; set; }
    }
}
