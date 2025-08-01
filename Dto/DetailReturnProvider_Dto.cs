using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class DetailReturnProvider_Dto
    {
        public int Detail_ReturnProvider_ID { get; set; }
        public int ReturnProvider_ID { get; set; }
        public int Product_ID { get; set; }
        public int Warehouse_ID { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price_ReturnProvider { get; set; }
        public string Notes { get; set; }
        public bool IsDelete { get; set; }
     public int ChiNhanhID { get; set; }
    }
}
