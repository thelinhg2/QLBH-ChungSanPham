using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class User_Dto
    {
        private int _UserNameID;
        private string _UserName;
        private string _Password;
        private int _GroupID;
        private string _Email;
        private string _Description;
        private bool _Active;
        private string _WarehouseID;
        public string WarehouseID
        {
            get { return _WarehouseID; }
            set { _WarehouseID = value; }
        }
        private string _WarehouseName;
        public string WarehouseName
        {
            get { return _WarehouseName; }
            set { _WarehouseName = value; }
        }
        public int UserNameID
        {
            get { return _UserNameID; }
            set { _UserNameID = value; }
        }
        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        public string Password
        {
            get { return _Password; }
            set { _Password = value; }
        }
        public int GroupID
        {
            get { return _GroupID; }
            set { _GroupID = value; }
        }
        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }
        public bool Active
        {
            get { return _Active; }
            set { _Active = value; }
        }
        public bool ManagerPrice { get; set; }
        public bool IsAdmin { get; set; }
        public string Permission { get; set; }
        public string PhoneNumber { get; set; }
        public string DisplayName { get; set; }
        public string ChiNhanhID { get; set; }
        public int DepartmentID { get; set; }

    }
}
