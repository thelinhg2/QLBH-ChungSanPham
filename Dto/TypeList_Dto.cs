using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
  public  class TypeList_Dto
    {
        private int _Type_ID;
        private string _Type;
        private string _DataType;
        public int Type_ID
        {
            get { return _Type_ID; }
            set { _Type_ID = value; }
        }
        public string Type
        {
            get { return _Type; }
            set { _Type = value; }
        }
        public string DataType
        {
            get { return _DataType; }
            set { _DataType = value; }
        }
    }
}
