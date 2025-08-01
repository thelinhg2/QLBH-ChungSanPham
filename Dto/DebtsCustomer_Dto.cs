using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Dto
{
    public class DebtsCustomer_Dto:Customer_Dto
    {
        decimal _TotalDebts;// tong con no theo hoa don
        decimal _TotalPayment; // tong tien khach hang da thanh toan
        decimal _TotalReturnWarehouse;// tong tien hang khach hang tra lai
        decimal _TotalReturnPayment;// tong tien da chi cho khach hang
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
        public decimal TotalReturnWarehouse
        {
            get { return _TotalReturnWarehouse; }
            set { _TotalReturnWarehouse = value; }
        }
        public decimal TotalReturnPayment
        {
            get { return _TotalReturnPayment; }
            set { _TotalReturnPayment = value; }
        }
        public decimal Debts
        {
            get { return _Debts; }
            set { _Debts = value; }
        }
       

    }
}
