using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class List_Dto
    {
        private int _ID;
        private int _Type_ID;
        private string _ListName;
        private bool _Status;
        public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }
        public int Type_ID
        {
            get { return _Type_ID; }
            set { _Type_ID = value; }
        }
        public string ListName
        {
            get { return _ListName; }
            set { _ListName = value; }
        }
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        public float UnitExChange { get; set; }
        public int Sort { get; set; }
        public int ChiNhanhID { get; set; }
        public string Notes { get; set; }
        public string Code { get; set; }
    }
}
