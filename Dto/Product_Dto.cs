using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class Product_Dto
    {
        private int _Product_ID;
        private string _Barcode;
        private string _Product_Name;
        private int _Group_ID;
        int _Category;
        private string _Description;
        private int _Unit;
        private string _Notes;
        private float _Weight;
        public int Product_ID
        {
            get { return _Product_ID; }
            set { _Product_ID = value; }
        }
        public string Barcode
        {
            get { return _Barcode; }
            set { _Barcode = value; }
        }
        public string Product_Name
        {
            get { return _Product_Name; }
            set { _Product_Name = value; }
        }
        public int Group_ID
        {
            get { return _Group_ID; }
            set { _Group_ID = value; }
        }
        public int Category
        {
            get { return _Category; }
            set { _Category = value; }
        }
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }
        public int Unit
        {
            get { return _Unit; }
            set { _Unit = value; }
        }
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }
        public float Weight
        {
            get { return _Weight; }
            set { _Weight = value; }
        }
        public int UnitExport { get; set; }
        public float UnitExchange { get; set; }
        public bool IsDelete { get; set; }
        public int InputProductID { get; set; }
        public bool IsServices { get; set; }
        public int ChiNhanhID { get; set; }
        public float Discount { get; set; }
        public bool IsUnitImport { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
    }
}
