using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class message
    {
        public string phone { get; set; }
        public string template_id { get; set; }
        public string tracking_id { get; set; }
        public template_302587 template_data = new template_302587();
    }
    public class template
    {
        public string order_code { get; set; }
        public string note { get; set; }
        public string cost { get; set; }
        public string payment_status { get; set; }
        public string customer_name { get; set; }
    }
    public class template_302587
    {
        public string order_code { get; set; }
        public string note { get; set; }
        public string cost { get; set; }
        public string status { get; set; }
        public string name { get; set; }
    }

}
