using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class DetailReturnWarehouse_Dto
    {
        private int _Detail_ReturnWarehouse_ID;
        private int _ReturnWarehouse_ID;
        private int _Product_ID;
        private int _Warehouse_ID;
        private decimal _Quantity;
        private decimal _Price_ReturnWarehouse;
        private string _Notes;

        public int Detail_ReturnWarehouse_ID
        {
            get { return _Detail_ReturnWarehouse_ID; }
            set { _Detail_ReturnWarehouse_ID = value; }
        }
        public int ReturnWarehouse_ID
        {
            get { return _ReturnWarehouse_ID; }
            set { _ReturnWarehouse_ID = value; }
        }
        public int Product_ID
        {
            get { return _Product_ID; }
            set { _Product_ID = value; }
        }
        public int Warehouse_ID
        {
            get { return _Warehouse_ID; }
            set { _Warehouse_ID = value; }
        }
        public decimal Quantity
        {
            get { return _Quantity; }
            set { _Quantity = value; }
        }
        public decimal Price_ReturnWarehouse
        {
            get { return _Price_ReturnWarehouse; }
            set { _Price_ReturnWarehouse = value; }
        }
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }
     public int ChiNhanhID { get; set; }
    }
}
