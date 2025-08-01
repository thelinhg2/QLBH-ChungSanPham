using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dto
{
    public class DebtsProvider_Dto : Provider_Dto
    {
        decimal _TotalDebts;// tong con no theo hoa don
        decimal _TotalPayment; // tong tien khach hang da thanh toan     
        decimal _Debts;

        public decimal TotalDebts
        {
            get { return _TotalDebts; }
            set { _TotalDebts = value; }
        }
        public decimal TotalPayment
        {
            get { return _TotalPayment; }
            set { _TotalPayment = value; }
        }      
        public decimal Debts
        {
            get { return _Debts; }
            set { _Debts = value; }
        }

    }
}
