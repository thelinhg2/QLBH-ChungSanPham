using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class ReturnPayment_Dto
    {
        private int _ReturnPayment_ID;
        private string _Bill_Number;
        private DateTime _Date_ReturnPayment;
        private decimal _Amount;
        private string _Notes;
        private int _ReturnWarehouse_ID;
        private int _Customer_ID;
        private int _Staff_ID;
        private int _WarehouseID;

        public int WarehouseID
        {
            get { return _WarehouseID; }
            set { _WarehouseID = value; }
        }
        public int ReturnPayment_ID
        {
            get { return _ReturnPayment_ID; }
            set { _ReturnPayment_ID = value; }
        }
        public string Bill_Number
        {
            get { return _Bill_Number; }
            set { _Bill_Number = value; }
        }
        public DateTime Date_ReturnPayment
        {
            get { return _Date_ReturnPayment; }
            set { _Date_ReturnPayment = value; }
        }
        public decimal Amount
        {
            get { return _Amount; }
            set { _Amount = value; }
        }
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }
        public int ReturnWarehouse_ID
        {
            get { return _ReturnWarehouse_ID; }
            set { _ReturnWarehouse_ID = value; }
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
        public int BankID { get; set; }
        public string AccountNumber { get; set; }
        public int FormPaymentID { get; set; }

    }
}
