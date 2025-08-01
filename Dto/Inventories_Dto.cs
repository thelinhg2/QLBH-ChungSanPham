using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class Inventories_Dto
    {
        private int _Inventories_ID;
        private int _Warehouse_ID;
        private string _Warehouse_Name;
        private int _Product_ID;
        private decimal _Quantity;


        public int Inventories_ID
        {
            get { return _Inventories_ID; }
            set { _Inventories_ID = value; }
        }
        public int Warehouse_ID
        {
            get { return _Warehouse_ID; }
            set { _Warehouse_ID = value; }
        }
        public string Warehouse_Name
        {
            get { return _Warehouse_Name; }
            set { _Warehouse_Name = value; }
        }
        public int Product_ID
        {
            get { return _Product_ID; }
            set { _Product_ID = value; }
        }
        public decimal Quantity
        {
            get { return _Quantity; }
            set { _Quantity = value; }
        }
     public int ChiNhanhID { get; set; }
    }
}
