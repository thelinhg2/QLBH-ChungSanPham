using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class DebtsBegin_Dto
    {
        private int _Debts_ID;
        private string _Bill_Number;
        private DateTime _Datetime_Bill;
        private decimal _Total_Amount;
        private decimal _Total_Payment;
        private string _Notes;
        private int _Customer_ID;

        public int Debts_ID
        {
            get { return _Debts_ID; }
            set { _Debts_ID = value; }
        }
        public string Bill_Number
        {
            get { return _Bill_Number; }
            set { _Bill_Number = value; }
        }
        public DateTime Datetime_Bill
        {
            get { return _Datetime_Bill; }
            set { _Datetime_Bill = value; }
        }
        public decimal Total_Amount
        {
            get { return _Total_Amount; }
            set { _Total_Amount = value; }
        }
        public decimal Total_Payment
        {
            get { return _Total_Payment; }
            set { _Total_Payment = value; }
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
        public int ChiNhanhID { get; set; }

    }
}
