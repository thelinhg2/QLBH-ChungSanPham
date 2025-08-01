using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class Import_Dto
    {
        private int _Import_ID;
        private string _Bill_Number;
        private DateTime _Date_Import;
        private int _Form_Payment;
        private DateTime _Date_Payment;
        private decimal _VAT;
        private string _Notes;
        private int _Provider_ID;
        private int _Staff_ID;
        private int _WarehouseID;

        public int WarehouseID
        {
            get { return _WarehouseID; }
            set { _WarehouseID = value; }
        }

        public int Import_ID
        {
            get { return _Import_ID; }
            set { _Import_ID = value; }
        }
        public string Bill_Number
        {
            get { return _Bill_Number; }
            set { _Bill_Number = value; }
        }
        public DateTime Date_Import
        {
            get { return _Date_Import; }
            set { _Date_Import = value; }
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
        public int ChiNhanhID { get; set; }
        public bool IsImport { get; set; } 
        public string StaffImport { get; set; }
        public DateTime DateConfirm { get; set; }
        public string Number { get; set; }
    }
}
