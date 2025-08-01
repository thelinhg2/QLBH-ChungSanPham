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
   public class ReturnPaymentProvider_Dao
    {
        public DataTable ReturnPaymentProvider_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_GetAll").Tables[0];

        }
        public List<ReturnPaymentProvider_Dto> ReturnPaymentProvider_GetByProvider_ID(int Provider_ID)
        {
            return CBO.FillCollection<ReturnPaymentProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_GetByProvider_ID", Provider_ID));
        }
        public ReturnPaymentProvider_Dto ReturnPaymentProvider_GetByID(int ReturnPaymentProvider_ID)
        {
            return CBO.FillObject<ReturnPaymentProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_GetByID", ReturnPaymentProvider_ID));

        }
        public int ReturnPaymentProvider_Insert(ReturnPaymentProvider_Dto MyReturnPaymentProvider_Item)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_Insert", MyReturnPaymentProvider_Item.Bill_Number, MyReturnPaymentProvider_Item.Date_ReturnPaymentProvider, MyReturnPaymentProvider_Item.Amount, MyReturnPaymentProvider_Item.Notes, MyReturnPaymentProvider_Item.ReturnWarehouse_ID, MyReturnPaymentProvider_Item.Provider_ID, MyReturnPaymentProvider_Item.Staff_ID,MyReturnPaymentProvider_Item.WarehouseID,MyReturnPaymentProvider_Item.ChiNhanhID,MyReturnPaymentProvider_Item.FormPaymentID,MyReturnPaymentProvider_Item.AccountNumber);
        }
        public int ReturnPaymentProvider_Insert(ReturnPaymentProvider_Dto MyReturnPaymentProvider_Item, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_ReturnPaymentProvider_Insert", MyReturnPaymentProvider_Item.Bill_Number, MyReturnPaymentProvider_Item.Date_ReturnPaymentProvider, MyReturnPaymentProvider_Item.Amount, MyReturnPaymentProvider_Item.Notes, MyReturnPaymentProvider_Item.ReturnWarehouse_ID, MyReturnPaymentProvider_Item.Provider_ID, MyReturnPaymentProvider_Item.Staff_ID,MyReturnPaymentProvider_Item.WarehouseID,MyReturnPaymentProvider_Item.ChiNhanhID,MyReturnPaymentProvider_Item.FormPaymentID,MyReturnPaymentProvider_Item.AccountNumber);
        }
        public int ReturnPaymentProvider_Update(ReturnPaymentProvider_Dto MyReturnPaymentProvider_Item, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_ReturnPaymentProvider_Update", MyReturnPaymentProvider_Item.ReturnPaymentProvider_ID, MyReturnPaymentProvider_Item.Bill_Number, MyReturnPaymentProvider_Item.Date_ReturnPaymentProvider, MyReturnPaymentProvider_Item.Amount, MyReturnPaymentProvider_Item.Notes, MyReturnPaymentProvider_Item.ReturnWarehouse_ID, MyReturnPaymentProvider_Item.Provider_ID, MyReturnPaymentProvider_Item.Staff_ID,MyReturnPaymentProvider_Item.WarehouseID,MyReturnPaymentProvider_Item.ChiNhanhID,MyReturnPaymentProvider_Item.FormPaymentID,MyReturnPaymentProvider_Item.AccountNumber);

        }
        public int ReturnPaymentProvider_Update(ReturnPaymentProvider_Dto MyReturnPaymentProvider_Item)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_Update", MyReturnPaymentProvider_Item.ReturnPaymentProvider_ID, MyReturnPaymentProvider_Item.Bill_Number, MyReturnPaymentProvider_Item.Date_ReturnPaymentProvider, MyReturnPaymentProvider_Item.Amount, MyReturnPaymentProvider_Item.Notes, MyReturnPaymentProvider_Item.ReturnWarehouse_ID, MyReturnPaymentProvider_Item.Provider_ID, MyReturnPaymentProvider_Item.Staff_ID,MyReturnPaymentProvider_Item.WarehouseID,MyReturnPaymentProvider_Item.ChiNhanhID,MyReturnPaymentProvider_Item.FormPaymentID,MyReturnPaymentProvider_Item.AccountNumber);

        }
        public int ReturnPaymentProvider_Delete(int ReturnPaymentProvider_ID)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_Delete", ReturnPaymentProvider_ID);
        }
        public string ReturnPaymentProvider_AutoNumber()
        {
            return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_AutoNumber").ToString();
        }
        public int ReturnPaymentProvider_CheckNumber(string Bill_Number)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_CheckNumber", Bill_Number);
        }
        public decimal ReturnPaymentProvider_GetSumByReturnWarehouse_ID(int Export_ID)
        {
            return (decimal)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_GetSumByExport_ID", Export_ID);

        }
        public decimal ReturnPaymentProvider_GetSumByProvider_ID(int Provider_ID)
        {
            return (decimal)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_GetSumByProvider_ID", Provider_ID);
        }

        public DataTable ReturnPaymentProvider_ReportByProvider(string ProviderName)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_ReportByProvider", ProviderName).Tables[0];
        }
        public DataTable ReturnPaymentProvider_ReportByDate(DateTime FromDate, DateTime ToDate,int ChiNhanhID=0,int FormPaymentID=0,string AccountNumber="")
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPaymentProvider_ReportByDate", FromDate, ToDate, ChiNhanhID, FormPaymentID, AccountNumber).Tables[0];

        }


    }
}
