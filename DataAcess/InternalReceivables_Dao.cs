using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Dto;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
    public class InternalReceivables_Dao
    {
        public DataTable  InternalReceivables_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_InternalReceivables_GetAll").Tables[0];
        }
        public InternalReceivables_Dto InternalReceivables_GetByID(int ID)
        {
            return CBO.FillObject<InternalReceivables_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_InternalReceivables_GetByID",ID));

        }
        public  int InternalReceivables_Delete(int ID)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_InternalReceivables_Delete", ID);
        }
        public int InternalReceivables_Insert(InternalReceivables_Dto MyItem)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_InternalReceivables_Insert", MyItem.InternalReceivablesID, MyItem.MoneyInternal, MyItem.DateInternalReceivables, MyItem.UserID, MyItem.UserName, MyItem.WarehouseID, MyItem.Status,MyItem.Note,MyItem.ProjectID,MyItem.NguoiThuID,MyItem.ChiNhanhID,MyItem.FormPaymentID,MyItem.AccountNumber);

        }
        public int InternalReceivables_Update(InternalReceivables_Dto MyItem)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_InternalReceivables_Update", MyItem.ID, MyItem.InternalReceivablesID, MyItem.MoneyInternal, MyItem.DateInternalReceivables, MyItem.UserID, MyItem.UserName, MyItem.WarehouseID, MyItem.Status, MyItem.Note, MyItem.ProjectID,MyItem.NguoiThuID,MyItem.ChiNhanhID,MyItem.FormPaymentID,MyItem.AccountNumber);

        }
        public DataTable Thu(DateTime FromDate, DateTime ToDate,int chiNhanhID)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_InternalReceivables_Thu", FromDate, ToDate,chiNhanhID).Tables[0];
        }
        public DataTable ReportByDate(DateTime FromDate, DateTime ToDate, int InternalReceivablesID = 0, int NguoiThuID = 0,int ChiNhanhID=0,int FormPaymentID=0, string AccountNumber="")
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_InternalReceivables_ReportByDate", FromDate, ToDate, InternalReceivablesID, NguoiThuID, ChiNhanhID, FormPaymentID, AccountNumber).Tables[0];
        }
        public DataTable CashReport(DateTime FromDate, DateTime ToDate)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_InternalReceivables_CashReport", FromDate, ToDate).Tables[0];
        }
    }
}
