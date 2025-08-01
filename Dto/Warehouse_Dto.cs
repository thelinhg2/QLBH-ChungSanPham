using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class Warehouse_Dto
    {
        private int _Warehouse_ID;
        private string _Warehouse_Name;
        private string _Warehouse_Address;
        private string _Warehouse_Phone;
        private string _Warehouse_Fax;
        private string _Warehouse_Email;
        private string _Warehouse_Notes;
        private int _Staff_ID;


        public int Warehouse_ID
        {
            get { return _Warehouse_ID; }
            set { _Warehouse_ID = value; }
        }
        public string Warehouse_Name
        {
            get { return _Warehouse_Name; }
            set { _Warehouse_Name = value; }
        }
        public string Warehouse_Address
        {
            get { return _Warehouse_Address; }
            set { _Warehouse_Address = value; }
        }
        public string Warehouse_Phone
        {
            get { return _Warehouse_Phone; }
            set { _Warehouse_Phone = value; }
        }
        public string Warehouse_Fax
        {
            get { return _Warehouse_Fax; }
            set { _Warehouse_Fax = value; }
        }
        public string Warehouse_Email
        {
            get { return _Warehouse_Email; }
            set { _Warehouse_Email = value; }
        }
        public string Warehouse_Notes
        {
            get { return _Warehouse_Notes; }
            set { _Warehouse_Notes = value; }
        }
        public int Staff_ID
        {
            get { return _Staff_ID; }
            set { _Staff_ID = value; }
        }
        public bool Status { get; set; }
        public int Sort { get; set; }
     public int ChiNhanhID { get; set; }
    }
}
