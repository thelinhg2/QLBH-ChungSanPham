using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class SynthesisReport_Dto
    {
        public int STT { get; set; }
        int _GroupPrduct;
        int _Product_ID;   
        string _Product_Name;
        string _Category;
        string _Unit; 
        decimal _TotalExport;
        public decimal TotalExportExChange { get; set; }
        public string UnitExport { get; set; }
        decimal _TotalMoneyExport;  
        decimal _TotalImport;
        decimal _TotalMoneyImport;
        decimal _TotalReturnWarehouse;
        decimal _TotalMoneyReturnWarehouse;
        decimal _TotalInventoriesBegin;
        decimal _TotalInventories;
        decimal _TotalMoneyInventories;
        public decimal TotalMoneyInventories
        {
            get { return _TotalMoneyInventories; }
            set { _TotalMoneyInventories = value; }
        }

        public int GroupPrduct
        {
            get { return _GroupPrduct; }
            set { _GroupPrduct = value; }
        }       
        public int Product_ID
        {
            get { return _Product_ID; }
            set { _Product_ID = value; }
        }
        public string Product_Name
        {
            get { return _Product_Name; }
            set { _Product_Name = value; }
        }
        public string Category
        {
            get { return _Category; }
            set { _Category = value; }
        }
        public string Unit
        {
            get { return _Unit; }
            set { _Unit = value; }
        }
        public decimal TotalExport
        {
            get { return _TotalExport; }
            set { _TotalExport = value; }
        }
        public decimal TotalMoneyExport
        {
            get { return _TotalMoneyExport; }
            set { _TotalMoneyExport = value; }
        }
      
        public decimal TotalImport
        {
            get { return _TotalImport; }
            set { _TotalImport = value; }
        }
        public decimal TotalMoneyImport
        {
            get { return _TotalMoneyImport; }
            set { _TotalMoneyImport = value; }
        }
        public decimal TotalReturnWarehouse
        {
            get { return _TotalReturnWarehouse; }
            set { _TotalReturnWarehouse = value; }
        }
        public decimal TotalMoneyReturnWarehouse
        {
            get { return _TotalMoneyReturnWarehouse; }
            set { _TotalMoneyReturnWarehouse = value; }
        }
        public decimal TotalInventoriesBegin
        {
            get { return _TotalInventoriesBegin; }
            set { _TotalInventoriesBegin = value; }
        }
        public decimal TotalInventories
        {
            get { return _TotalInventories; }
            set { _TotalInventories = value; }
        }
        public decimal TotalReturnProvider { get; set; }
        public decimal TotalMoneyReturnProvider { get; set; }
        public int InputProductID { get; set; }
        public decimal TotalAverageprice { get; set; }
        public decimal TotalMoneyAverageInventories { get; set; }
        public string Barcode { get; set; }
        public decimal CostPrice { get; set; }
        public bool IsDelete { get; set; }
        //----------------nhap xuat ton 
        public decimal Import { get; set; }
        public decimal MoneyImport { get; set; }
        public decimal Export { get; set; }
        public decimal Inventories { get; set; }
        public decimal InventoriesBegin { get; set; }
        public decimal MoneyExport { get; set; }
        public decimal MoneyInventoriesBegin { get; set; }
        public decimal MoneyInventories { get; set; }
        public decimal TotalImport_CostPrice { get; set; }
        public decimal TotalMoneyImport_CostPrice { get; set; }
    
    }
}
