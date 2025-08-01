using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Dto;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
   public class PaymentBill_Dao
    {
        public DataTable PaymentBill_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_GetAll").Tables[0];

        }
        public PaymentBill_Dto PaymentBill_GetByID(int PaymentBill_ID)
        {
            return CBO.FillObject<PaymentBill_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_GetByID", PaymentBill_ID));

        }
        public List<PaymentBill_Dto> PaymentBill_GetByProvider_ID(int Provider_ID)
        {
            return CBO.FillCollection<PaymentBill_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_GetByProvider_ID", Provider_ID));
        }
        public int PaymentBill_Insert(PaymentBill_Dto MyPaymentBill_Item)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_Insert", MyPaymentBill_Item.Bill_Number, MyPaymentBill_Item.Date_PaymentBill, MyPaymentBill_Item.Amount, MyPaymentBill_Item.Notes, MyPaymentBill_Item.Import_ID, MyPaymentBill_Item.Provider_ID, MyPaymentBill_Item.Staff_ID,MyPaymentBill_Item.WarehouseID,MyPaymentBill_Item.ChiNhanhID,MyPaymentBill_Item.Form_Payment,MyPaymentBill_Item.BankID,MyPaymentBill_Item.AccountNumber);
        }
        public int PaymentBill_Insert(PaymentBill_Dto MyPaymentBill_Item, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_PaymentBill_Insert", MyPaymentBill_Item.Bill_Number, MyPaymentBill_Item.Date_PaymentBill, MyPaymentBill_Item.Amount, MyPaymentBill_Item.Notes, MyPaymentBill_Item.Import_ID, MyPaymentBill_Item.Provider_ID, MyPaymentBill_Item.Staff_ID,MyPaymentBill_Item.WarehouseID,MyPaymentBill_Item.ChiNhanhID,MyPaymentBill_Item.Form_Payment,MyPaymentBill_Item.BankID,MyPaymentBill_Item.AccountNumber);
        }
        public int PaymentBill_Update(PaymentBill_Dto MyPaymentBill_Item, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_PaymentBill_Update", MyPaymentBill_Item.PaymentBill_ID, MyPaymentBill_Item.Bill_Number, MyPaymentBill_Item.Date_PaymentBill, MyPaymentBill_Item.Amount, MyPaymentBill_Item.Notes, MyPaymentBill_Item.Import_ID, MyPaymentBill_Item.Provider_ID, MyPaymentBill_Item.Staff_ID,MyPaymentBill_Item.WarehouseID,MyPaymentBill_Item.ChiNhanhID,MyPaymentBill_Item.Form_Payment,MyPaymentBill_Item.BankID,MyPaymentBill_Item.AccountNumber);

        }
        public int PaymentBill_Update(PaymentBill_Dto MyPaymentBill_Item)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_Update", MyPaymentBill_Item.PaymentBill_ID, MyPaymentBill_Item.Bill_Number, MyPaymentBill_Item.Date_PaymentBill, MyPaymentBill_Item.Amount, MyPaymentBill_Item.Notes, MyPaymentBill_Item.Import_ID, MyPaymentBill_Item.Provider_ID, MyPaymentBill_Item.Staff_ID,MyPaymentBill_Item.WarehouseID,MyPaymentBill_Item.IsAccept,MyPaymentBill_Item.ChiNhanhID,MyPaymentBill_Item.Form_Payment,MyPaymentBill_Item.BankID,MyPaymentBill_Item.AccountNumber);

        }
        public int PaymentBill_Delete(int PaymentBill_ID)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_Delete", PaymentBill_ID);
        }
        public string PaymentBill_AutoNumber()
        {
            return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_AutoNumber").ToString();
        }
        public int PaymentBill_CheckNumber(string Bill_Number)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_CheckNumber", Bill_Number);
        }
        public decimal PaymentBill_GetSumByImport_ID(int Export_ID)
        {
            return (decimal)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_GetSumByImport_ID", Export_ID);

        }
        public decimal PaymentBill_GetSumByProvider_ID(int Provider_ID)
        {
            return (decimal)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_GetSumByProvider_ID", Provider_ID);
        }
        public DataTable PaymentBill_ReportByProvider(string ProviderName)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_ReportByProvider", ProviderName).Tables[0];
        }
        public DataTable PaymentBill_ReportByDate(DateTime FromDate, DateTime ToDate,int IsAccept=3,int ChiNhanhID=0,int HinhThucThanhToanID=0,int BankID=0, string AccountNumber="")
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_PaymentBill_ReportByDate", FromDate, ToDate, IsAccept,ChiNhanhID,HinhThucThanhToanID,BankID,AccountNumber).Tables[0];
        }
    }
}