using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class InventoriesBegin_Dto
    {
        private int _InventoriesBegin_ID;
        private int _Warehouse_ID;
        private int _Product_ID;
        private decimal _Quantity;
        private DateTime _Datetime;
        private string _Notes;
        private int _Staff_ID;


        public int InventoriesBegin_ID
        {
            get { return _InventoriesBegin_ID; }
            set { _InventoriesBegin_ID = value; }
        }
        public int Warehouse_ID
        {
            get { return _Warehouse_ID; }
            set { _Warehouse_ID = value; }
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
        public DateTime Datetime
        {
            get { return _Datetime; }
            set { _Datetime = value; }
        }
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }
        public int Staff_ID
        {
            get { return _Staff_ID; }
            set { _Staff_ID = value; }
        }
        public decimal Price { get; set; }
     public int ChiNhanhID { get; set; }
    }
}
