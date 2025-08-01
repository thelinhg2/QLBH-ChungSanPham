using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using Dto;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
   public  class  Log_Dao
    {
       public List<Log_Dto> Log_GetAll()
       {
           return CBO.FillCollection<Log_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "Log_GetAll"));
       }
     
       public DataTable Log_ReportByDate(DateTime FromDate, DateTime ToDate,int UserID=-1, string LoaiPhieu="-----")
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "Log_ReportByDate", FromDate, ToDate, UserID, LoaiPhieu).Tables[0];
       }
       public Log_Dto Log_GetByID(int ID)
       {
           return CBO.FillObject<Log_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "Log_GetByID",ID));
       }

       public int Log_Delelte(int Export_ID)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "Log_Delete", Export_ID);
       }
    
       public int Log_Insert(Log_Dto MyItem)
       {
           return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "Log_Insert", MyItem.Active, MyItem.Bill_Number, MyItem.Amount, MyItem.AmountFinal, MyItem.Notes, MyItem.UserID, MyItem.UserName, MyItem.LoaiPhieu);
       }
       public int Log_Insert(Log_Dto MyItem, SqlTransaction Transaction)
       {
           return (int)SqlHelper.ExecuteScalar(Transaction, Connection.GetConnectString(), "Log_Insert", MyItem.Active, MyItem.Bill_Number, MyItem.Amount, MyItem.AmountFinal, MyItem.Notes, MyItem.UserID, MyItem.UserName, MyItem.LoaiPhieu);
       }
       public int Export_Insert(Export_Dto MyExportItem,SqlTransaction Transaction)
       {
           return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_Export_Insert", MyExportItem.Bill_Number, MyExportItem.Date_Export, MyExportItem.Form_Payment, MyExportItem.Date_Payment, MyExportItem.Date_Delivery, MyExportItem.VAT, MyExportItem.Notes, MyExportItem.Customer_ID, MyExportItem.Staff_ID,MyExportItem.WarehouseID);

       }
    }
}
