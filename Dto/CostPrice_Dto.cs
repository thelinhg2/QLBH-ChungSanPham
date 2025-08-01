using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class CostPrice_Dto
    {
        public int ID { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int ProductID { get; set; }
        public decimal CostPrice { get; set; }
        public int StaffID { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public int ChiNhanhID { get; set; }
        public decimal Inventory { get; set; }
        public string ProductName { get; set; }
        public string Barcode { get; set; }
        public string UnitName { get; set; }
    }
}
