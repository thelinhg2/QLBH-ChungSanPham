using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class PaymentBill_Dto
    {
        private int _PaymentBill_ID;
        private string _Bill_Number;
        private DateTime _Date_PaymentBill;
        private decimal _Amount;
        private string _Notes;
        private int _Import_ID;
        private int _Provider_ID;
        private int _Staff_ID;
        private int _WarehouseID;
        public int WarehouseID
        {
            get { return _WarehouseID; }
            set { _WarehouseID = value; }
        }


        public int PaymentBill_ID
        {
            get { return _PaymentBill_ID; }
            set { _PaymentBill_ID = value; }
        }
        public string Bill_Number
        {
            get { return _Bill_Number; }
            set { _Bill_Number = value; }
        }
        public DateTime Date_PaymentBill
        {
            get { return _Date_PaymentBill; }
            set { _Date_PaymentBill = value; }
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
        public int Import_ID
        {
            get { return _Import_ID; }
            set { _Import_ID = value; }
        }
        public int Provider_ID
        {
            get { return _Provider_ID; }
            set { _Provider_ID = value; }
        }
        public int Staff_ID
        {
            get { return _Staff_ID; }
            set { _Staff_ID = value; }
        }
        public bool IsAccept { get; set; }
        public int ChiNhanhID { get; set; }
        public int Form_Payment { get; set; }
        public int BankID { get; set; }
        public string AccountNumber { get; set; }


    }
}
