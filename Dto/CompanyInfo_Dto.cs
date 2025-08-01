using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class CompanyInfo_Dto
    {
        private int _Company_ID;
        private string _Company_Name;
        private string _Company_Address;
        private string _Company_PhoneNumber;
        private string _Company_Fax;
        private string _Company_Email;
        private string _Company_Website;
        private string _Company_Business;
        private string _Tax_Code;
        private string _License_Business;
        private byte[] _Company_Logo;
        private string _Company_Note;
        public int Company_ID
        {
            get { return _Company_ID; }
            set { _Company_ID = value; }
        }
        public string Company_Name
        {
            get { return _Company_Name; }
            set { _Company_Name = value; }
        }
        public string Company_Address
        {
            get { return _Company_Address; }
            set { _Company_Address = value; }
        }
        public string Company_PhoneNumber
        {
            get { return _Company_PhoneNumber; }
            set { _Company_PhoneNumber = value; }
        }
        public string Company_Fax
        {
            get { return _Company_Fax; }
            set { _Company_Fax = value; }
        }
        public string Company_Email
        {
            get { return _Company_Email; }
            set { _Company_Email = value; }
        }
        public string Company_Website
        {
            get { return _Company_Website; }
            set { _Company_Website = value; }
        }
        public string Company_Business
        {
            get { return _Company_Business; }
            set { _Company_Business = value; }
        }
        public string Tax_Code
        {
            get { return _Tax_Code; }
            set { _Tax_Code = value; }
        }
        public string License_Business
        {
            get { return _License_Business; }
            set { _License_Business = value; }
        }
        public byte[] Company_Logo
        {
            get { return _Company_Logo; }
            set { _Company_Logo = value; }
        }
        public string Company_Note
        {
            get { return _Company_Note; }
            set { _Company_Note = value; }
        }
        public byte[] QrCode { get; set; }
        public int ChiNhanhID { get; set; }
    }
}
