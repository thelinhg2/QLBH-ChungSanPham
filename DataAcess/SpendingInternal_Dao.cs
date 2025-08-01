using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Dto;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
    public class SpendingInternal_Dao
    {
        public DataTable SpendingInternal_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_SpendingInternal_GetAll").Tables[0];
        }
        public SpendingInternal_Dto SpendingInternal_GetByID(int ID)
        {
            return CBO.FillObject<SpendingInternal_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_SpendingInternal_GetByID", ID));

        }
        public int SpendingInternal_Delete(int ID)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_SpendingInternal_Delete", ID);
        }
        public int SpendingInternal_Insert(SpendingInternal_Dto MyItem)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_SpendingInternal_Insert", MyItem.SpendingID, MyItem.MoneyInternal, MyItem.DateSpending, MyItem.UserID, MyItem.UserName, MyItem.WarehouseID, MyItem.Status, MyItem.Note, MyItem.ProjectID, MyItem.NguoiNhanID,MyItem.ChiNhanhID,MyItem.FormPaymentID,MyItem.AccountNumber);

        }
        public int SpendingInternal_Update(SpendingInternal_Dto MyItem)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_SpendingInternal_Update", MyItem.ID, MyItem.SpendingID, MyItem.MoneyInternal, MyItem.DateSpending, MyItem.UserID, MyItem.UserName, MyItem.WarehouseID, MyItem.Status, MyItem.Note, MyItem.ProjectID, MyItem.NguoiNhanID,MyItem.ChiNhanhID,MyItem.FormPaymentID,MyItem.AccountNumber);

        }
        public DataTable ChiPhi(DateTime FromDate, DateTime ToDate,int chiNhanhID)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_SpendingInternal_ChiPhi", FromDate, ToDate,chiNhanhID).Tables[0];
        }
        public DataTable ReportByDate(DateTime FromDate, DateTime ToDate, int SpendingID = 0, int NguoiNhanID = 0,int ChiNhanhID=0,int FormPaymentID=0, string AccountNumber="")
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_SpendingInternal_ReportByDate", FromDate, ToDate, SpendingID, NguoiNhanID,ChiNhanhID,FormPaymentID,AccountNumber).Tables[0];
        }
        public DataTable CashReport(DateTime FromDate, DateTime ToDate)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_SpendingInternal_CashReport", FromDate, ToDate).Tables[0];
        }


    }
}
