using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
   public class Config_Dto
    {
       public  int ID { get; set; }
       public  bool Edit { get; set; }
       public  int DateEdit { get; set; }
       public  int DateAdd{ get; set; }
       public bool EditInventoriesBegin { get; set; }
       public string Notes { get; set; }
    }
}
