using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class Provider_Dto
    {
        private int _Provider_ID;
        private string _Provider_Name;
        private string _Provider_Address;
        private string _NumberPhone;
        private string _Email;
        private string _Fax;
        private string _TaxCode;
        private string _Account;
        private string _Bank;
        private int _Area_ID;
        private string _Notes;

        public int Provider_ID
        {
            get { return _Provider_ID; }
            set { _Provider_ID = value; }
        }
        public string Provider_Name
        {
            get { return _Provider_Name; }
            set { _Provider_Name = value; }
        }
        public string Provider_Address
        {
            get { return _Provider_Address; }
            set { _Provider_Address = value; }
        }
        public string NumberPhone
        {
            get { return _NumberPhone; }
            set { _NumberPhone = value; }
        }
        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }
        public string Fax
        {
            get { return _Fax; }
            set { _Fax = value; }
        }
        public string TaxCode
        {
            get { return _TaxCode; }
            set { _TaxCode = value; }
        }
        public string Account
        {
            get { return _Account; }
            set { _Account = value; }
        }
        public string Bank
        {
            get { return _Bank; }
            set { _Bank = value; }
        }
        public int Area_ID
        {
            get { return _Area_ID; }
            set { _Area_ID = value; }
        }
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }
     public int ChiNhanhID { get; set; }
    }
}
