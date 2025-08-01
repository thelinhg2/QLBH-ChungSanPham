using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
   public class Log_Dto
    {
       public int ID { get; set; }
       public string Active { get; set; }
       public string Bill_Number { get; set; }
       public decimal Amount { get; set; }
       public decimal AmountFinal { get; set; }
       public DateTime LogDateTime { get; set; }
       public string Notes { get; set; }
       public int UserID { get; set; }
       public int UserName { get; set; }
       public string LoaiPhieu { get; set; }
    public int ChiNhanhID { get; set; }
    }
}
