using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class ReturnWarehouse_Dto
    {
        private int _ReturnWarehouse_ID;
        private string _Bill_Number;
        private DateTime _Date_ReturnWarehouse;
        private int _Form_Payment;
        private DateTime _Date_Payment;
        private decimal _VAT;
        private string _Notes;
        private int _Customer_ID;
        private int _Staff_ID;
        private int _WarehouseID;

        public int WarehouseID
        {
            get { return _WarehouseID; }
            set { _WarehouseID = value; }
        }


        public int ReturnWarehouse_ID
        {
            get { return _ReturnWarehouse_ID; }
            set { _ReturnWarehouse_ID = value; }
        }
        public string Bill_Number
        {
            get { return _Bill_Number; }
            set { _Bill_Number = value; }
        }
        public DateTime Date_ReturnWarehouse
        {
            get { return _Date_ReturnWarehouse; }
            set { _Date_ReturnWarehouse = value; }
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
    }
}
