using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Dto
{
    public class DetailDebts_Dto
    {
        public int ID { get; set; }
        string _BillNumber;
        DateTime _DateBill;
        private string _Descriptions;
        private decimal _Quantity;
        public decimal Quantity
        {
            get { return _Quantity; }
            set { _Quantity = value; }
        }
        private decimal _Price;
        public decimal Price
        {
            get { return _Price; }
            set { _Price = value; }
        }
        private decimal _Discount;
        public decimal Discount
        {
            get { return _Discount; }
            set { _Discount = value; }
        }
        private decimal _Monetized;
        public decimal Monetized
        {
            get { return _Monetized; }
            set { _Monetized = value; }
        }
        decimal _TotalAmount;
        decimal _TotalPayment;
        string _Notes;
        public string BillNumber
        {
            get { return _BillNumber; }
            set { _BillNumber = value; }
        }
        public string Descriptions
        {
            get { return _Descriptions; }
            set { _Descriptions = value; }
        }
        public DateTime DateBill
        {
            get { return _DateBill; }
            set { _DateBill = value; }
        }
        public decimal TotalAmount
        {
            get { return _TotalAmount; }
            set { _TotalAmount = value; }
        }
        public decimal TotalPayment
        {
            get { return _TotalPayment; }
            set { _TotalPayment = value; }
        }
        public string Notes
        {
            get { return _Notes; }
            set { _Notes = value; }
        }
        public int ChiNhanhID { get; set; }
        public decimal TotalTransportFee { get; set; }
        public decimal SubtractTotal { get; set; }
        public string Product_Name { get; set; }

    }
}
