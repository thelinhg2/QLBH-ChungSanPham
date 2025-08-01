using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class Receipt_Dto
    {
        private int _Receipt_ID;
        private string _Bill_Number;
        private DateTime _Date_Receipt;
        private decimal _Amount;
        private string _Notes;
        private int _Export_ID;
        private int _Customer_ID;
        private int _Staff_ID;
        private int _Form_Payment;
        private int _WarehouseID;

        public int WarehouseID
        {
            get { return _WarehouseID; }
            set { _WarehouseID = value; }
        }
        public int Receipt_ID
        {
            get { return _Receipt_ID; }
            set { _Receipt_ID = value; }
        }
        public string Bill_Number
        {
            get { return _Bill_Number; }
            set { _Bill_Number = value; }
        }
        public DateTime Date_Receipt
        {
            get { return _Date_Receipt; }
            set { _Date_Receipt = value; }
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
        public int Export_ID
        {
            get { return _Export_ID; }
            set { _Export_ID = value; }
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
        public int Form_Payment
        {
            get { return _Form_Payment; }
            set { _Form_Payment = value; }
        }
        public bool IsAccept { get; set; }
        public int ChiNhanhID { get; set; }
        public int BankID { get; set; }
        public string AccountNumber { get; set; }      
    }
}
