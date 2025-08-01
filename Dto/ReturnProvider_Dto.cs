using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class ReturnProvider_Dto
    {
        public int ReturnProvider_ID { get; set; }
        public string Bill_Number { get; set; }
        public DateTime Date_ReturnProvider { get; set; }
        public int Form_Payment { get; set; }
        public DateTime Date_Payment { get; set; }
        public decimal VAT { get; set; }
        public string Notes { get; set; }
        public int Provider_ID { get; set; }
        public int Staff_ID { get; set; }
        public int WarehouseID { get; set; }
        public bool IsDelete { get; set; }
        public DateTime DateUpdate { get; set; }
     public int ChiNhanhID { get; set; }
   
    }
}
