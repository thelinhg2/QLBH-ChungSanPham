using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class DetailImport_Dto
    {
        private int _Detail_Import_ID;
        private int _Import_ID;
        private int _Product_ID;
        private int _Warehouse_ID;
        private decimal _Quantity;
        private decimal _Price_Import;
        private decimal _Discount;

        private string _Notes;

        public int Detail_Import_ID
        {
            get { return _Detail_Import_ID; }
            set { _Detail_Import_ID = value; }
        }
        public int Import_ID
        {
            get { return _Import_ID; }
            set { _Import_ID = value; }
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
        public decimal Price_Import
        {
            get { return _Price_Import; }
            set { _Price_Import = value; }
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
        public int ChiNhanhID { get; set; }
        public decimal TransportFee { get; set; }
        public string Product_Name { get; set; }
    }
}
