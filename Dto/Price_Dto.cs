using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class Price_Dto
    {
        private int _price_ID;
        private int _Price_Name;
        private int _Area_ID;
        private decimal _Price;
        private string _Notes;
        private int _Product_ID;


        public int price_ID
        {
            get { return _price_ID; }
            set { _price_ID = value; }
        }
        public int Price_Name
        {
            get { return _Price_Name; }
            set { _Price_Name = value; }
        }
        public int Area_ID
        {
            get { return _Area_ID; }
            set { _Area_ID = value; }
        }
        public decimal Price
        {
            get { return _Price; }
            set { _Price = value; }
        }
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }
        public int Product_ID
        {
            get { return _Product_ID; }
            set { _Product_ID = value; }
        }
     public int ChiNhanhID { get; set; }
    }
}
