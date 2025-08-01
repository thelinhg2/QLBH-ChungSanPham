using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class Customer_Dto
    {
        private int _Customer_ID;
        private string _Customer_Name;
        private string _Address;
        private string _NumberPhone;
        private string _Email;
        private string _TaxCode;
        private int _Group_Customer;
        private int _Area_ID;
        private string _Notes;


        public int Customer_ID
        {
            get { return _Customer_ID; }
            set { _Customer_ID = value; }
        }
        public string Customer_Name
        {
            get { return _Customer_Name; }
            set { _Customer_Name = value; }
        }
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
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
        public string TaxCode
        {
            get { return _TaxCode; }
            set { _TaxCode = value; }
        }
        public int Group_Customer
        {
            get { return _Group_Customer; }
            set { _Group_Customer = value; }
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
        public DateTime CreateDate { get; set; }
        public int ChiNhanhID { get; set; }
        public int NguonKhachHangID { get; set; }
        public int MoiQuanHeID { get; set; }
        public string NguoiPhuTrach { get; set; }
        public string Code { get; set; }   
    }
}
