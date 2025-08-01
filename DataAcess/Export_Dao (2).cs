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
   public  class Export_Dao
    {
       public DataTable Export_GetAll()
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_GetAll").Tables[0];

       }
       public DataTable Export_ReportByCustomer(string Customer)
       {
         return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_ReportByCustomer", Customer).Tables[0];
   
       }
       public DataTable Export_ReportByCustomerID(int  CustomerID)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_ReportByCustomerID", CustomerID).Tables[0];
       }

       public DataTable Export_ReportByDate(DateTime FromDate, DateTime ToDate, int Form_Payment = 0, int WarehouseID = 0, int Staff_ID = -1, bool IsDelete = false, bool IsDeleteByAdmin = false)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_ReportByDate", FromDate, ToDate, Form_Payment, WarehouseID, Staff_ID, IsDelete, IsDeleteByAdmin).Tables[0];

       } 
     
       public List<Export_Dto> Export_GetByCustomer_ID(int Customer_ID)
       {
           return CBO.FillCollection<Export_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_GetByCustomer_ID", Customer_ID));
       }
   
       public Export_Dto Export_GetByID(int Export_ID,bool IsDelete=false)
       {
           return CBO.FillObject<Export_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_GetByID",Export_ID,IsDelete));
       }
       public DataTable  Export_GetBillByID(int Export_ID,bool IsDelete=false)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_GetBillByID", Export_ID, IsDelete).Tables[0];
       }
       public Export_Dto Export_GetByBillID(string BillID)
       {
           return CBO.FillObject<Export_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.ConnecString,CommandType.Text,"Select * From TIENTIEN_QLBH_Export Where Bill_Number='" + BillID + "'"));

       }
       public int Export_Delelte(int Export_ID)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_Delete", Export_ID);
       }

       public int Export_Restore(int Export_ID)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_Restore", Export_ID);
       }

       public int Export_Delelte(int Export_ID, SqlTransaction MyTransaction)
       {
           return SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_Export_Delete", Export_ID);
       }
       public int Export_Insert(Export_Dto MyExportItem)
       {
           return (int) SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_Insert",MyExportItem.Bill_Number,MyExportItem.Date_Export, MyExportItem.Form_Payment, MyExportItem.Date_Payment, MyExportItem.Date_Delivery, MyExportItem.VAT, MyExportItem.Notes, MyExportItem.Customer_ID, MyExportItem.Staff_ID,MyExportItem.WarehouseID);

       }
       public int Export_Insert(Export_Dto MyExportItem,SqlTransaction Transaction)
       {
           return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_Export_Insert", MyExportItem.Bill_Number, MyExportItem.Date_Export, MyExportItem.Form_Payment, MyExportItem.Date_Payment, MyExportItem.Date_Delivery, MyExportItem.VAT, MyExportItem.Notes, MyExportItem.Customer_ID, MyExportItem.Staff_ID,MyExportItem.WarehouseID);

       }
       public int Export_Update(Export_Dto MyExportItem)
       {
           if (MyExportItem.DateUpdate == Null.NullDate)
           {
               MyExportItem.DateUpdate = DateTime.Now;
           }
           return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_Update",MyExportItem.Export_ID,MyExportItem.Bill_Number, MyExportItem.Date_Export, MyExportItem.Form_Payment, MyExportItem.Date_Payment, MyExportItem.Date_Delivery, MyExportItem.VAT, MyExportItem.Notes, MyExportItem.Customer_ID, MyExportItem.Staff_ID,MyExportItem.WarehouseID,MyExportItem.IsDeleteByAdmin,MyExportItem.DateUpdate);
       }
       public int Export_Update(Export_Dto MyExportItem,SqlTransaction Transaction)
       {
           if (MyExportItem.DateUpdate == Null.NullDate)
           {
               MyExportItem.DateUpdate = DateTime.Now;
           }
           return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_Export_Update", MyExportItem.Export_ID, MyExportItem.Bill_Number, MyExportItem.Date_Export, MyExportItem.Form_Payment, MyExportItem.Date_Payment, MyExportItem.Date_Delivery, MyExportItem.VAT, MyExportItem.Notes, MyExportItem.Customer_ID, MyExportItem.Staff_ID,MyExportItem.WarehouseID,MyExportItem.IsDeleteByAdmin,MyExportItem.DateUpdate);

       }
       public string  Export_AutoNumber()
       {
           return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_AutoNumber").ToString();
       }
       public int  Export_CheckNumber(string Bill_Number)
       {
           return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_CheckNumber",Bill_Number);
       }
    
      public DataTable Export_CashReport(DateTime FormDate, DateTime ToDate, int WarehouseID)
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_CashReport", FormDate, ToDate, WarehouseID).Tables[0];

      }

    }
}
