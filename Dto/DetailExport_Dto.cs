using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class DetailExport_Dto
    {
        private int _Detail_Export_ID;
        private int _Product_ID;
        private int _Export_ID;
        private int _Warehouse_ID;
        private decimal _Quantity;
        private decimal _Price_Export;
        private decimal _Discount;
        private string _Notes;

        public int Detail_Export_ID
        {
            get { return _Detail_Export_ID; }
            set { _Detail_Export_ID = value; }
        }
        public int Product_ID
        {
            get { return _Product_ID; }
            set { _Product_ID = value; }
        }
        public int Export_ID
        {
            get { return _Export_ID; }
            set { _Export_ID = value; }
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
        public decimal Price_Export
        {
            get { return _Price_Export; }
            set { _Price_Export = value; }
        }
        public decimal Discount
        {
            get { return _Discount; }
            set { _Discount = value; }
        }
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }
        public int Unit { get; set; }
        public float UnitExChange { get; set; }
        public string Recipe { get; set; }
        public int ChiNhanhID { get; set; }    
        public string Product_Name { get; set; }
        public decimal Loss { get; set; }
        public string Category { get; set; }
    }
}
