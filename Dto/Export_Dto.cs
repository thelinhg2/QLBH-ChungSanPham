using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class Export_Dto
    {

        private int _Export_ID;
        private string _Bill_Number;
        private DateTime _Date_Export;
        private int _Form_Payment;
        private DateTime _Date_Payment;
        private DateTime _Date_Delivery;
        private decimal _VAT;
        private string _Notes;
        private int _Customer_ID;
        private int _Staff_ID;
        private int _WarehouseID;
        public bool IsDelete { get; set; }
        public bool IsDeleteByAdmin { get; set; }
        public DateTime DateUpdate { get; set; }
        public bool IsEdit { get; set; }
        public decimal Total { get; set; }
        public string Log { get; set; }

        public int WarehouseID
        {
            get { return _WarehouseID; }
            set { _WarehouseID = value; }
        }


        public int Export_ID
        {
            get { return _Export_ID; }
            set { _Export_ID = value; }
        }
        public string Bill_Number
        {
            get { return _Bill_Number; }
            set { _Bill_Number = value; }
        }
        public DateTime Date_Export
        {
            get { return _Date_Export; }
            set { _Date_Export = value; }
        }
        public int Form_Payment
        {
            get { return _Form_Payment; }
            set { _Form_Payment = value; }
        }
        public DateTime Date_Payment
        {
            get { return _Date_Payment; }
            set { _Date_Payment = value; }
        }
        public DateTime Date_Delivery
        {
            get { return _Date_Delivery; }
            set { _Date_Delivery = value; }
        }
        public decimal VAT
        {
            get { return _VAT; }
            set { _VAT = value; }
        }
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }

        public int Customer_ID
        {
            get { return _Customer_ID; }
            set { _Customer_ID = value; }
        }
        public int Staff_ID
        {
            get { return _Staff_ID; }
            set { _Staff_ID = value; }
        }
        public int ChiNhanhID { get; set; }
        public bool IsExport { get; set; }
        public string StaffImport { get; set; }
        public DateTime DateConfirm { get; set; }
       // public decimal SubtractTotal { get; set; }

    }
}
