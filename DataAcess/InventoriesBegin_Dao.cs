using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Dto;
using  Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;


namespace DataAcess
{
    public class InventoriesBegin_Dao
    {
      public DataTable InventoriesBegin_GetAll()
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_InventoriesBegin_GetAll").Tables[0];
                 
      }
      public DataTable InventoriesBegin_GetByOptions(int ChiNhanhID, string TuKhoa)
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_InventoriesBegin_GetByOptions",ChiNhanhID,TuKhoa).Tables[0];

      }
      public InventoriesBegin_Dto Inventories_GetByID(int InventoriesBegin_ID)
      {
          return CBO.FillObject<InventoriesBegin_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_InventoriesBegin_GetByID",InventoriesBegin_ID ));

      }
      public InventoriesBegin_Dto Inventories_GetByID(int InventoriesBegin_ID, SqlTransaction MyTransaction)
      {
          return CBO.FillObject<InventoriesBegin_Dto>((IDataReader)SqlHelper.ExecuteReader(MyTransaction, "TIENTIEN_QLBH_InventoriesBegin_GetByID", InventoriesBegin_ID));

      }
      public int InventoriesBegin_Delete(int InventoriesBegin_ID, SqlTransaction MyTransaction)
      {
          return SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_InventoriesBegin_Delete",InventoriesBegin_ID);
      }
      public int  InventoriesBegin_Delete(int InventoriesBegin_ID)
      {
          return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_InventoriesBegin_Delete",InventoriesBegin_ID);

      }
      public int InventoriesBegin_Insert(InventoriesBegin_Dto MyInventoriesBegin, SqlTransaction MyTransaction)
      {
          return SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_InventoriesBegin_Insert", MyInventoriesBegin.Warehouse_ID, MyInventoriesBegin.Product_ID, MyInventoriesBegin.Quantity, MyInventoriesBegin.Datetime,  MyInventoriesBegin.Notes, MyInventoriesBegin.Staff_ID,MyInventoriesBegin.Price,MyInventoriesBegin.ChiNhanhID);

      }
      public int InventoriesBegin_Insert(InventoriesBegin_Dto MyInventoriesBegin)
      {
          return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_InventoriesBegin_Insert", MyInventoriesBegin.Warehouse_ID, MyInventoriesBegin.Product_ID, MyInventoriesBegin.Quantity, MyInventoriesBegin.Datetime,MyInventoriesBegin.Notes, MyInventoriesBegin.Staff_ID,MyInventoriesBegin.Price,MyInventoriesBegin.ChiNhanhID);

      }
      public int InventoriesBegin_Update(InventoriesBegin_Dto MyInventoriesBegin,SqlTransaction Mytransaction)
      {
          return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_InventoriesBegin_Update", MyInventoriesBegin.InventoriesBegin_ID, MyInventoriesBegin.Warehouse_ID, MyInventoriesBegin.Product_ID, MyInventoriesBegin.Quantity, MyInventoriesBegin.Datetime,MyInventoriesBegin.Notes, MyInventoriesBegin.Staff_ID,MyInventoriesBegin.Price );

      }
      public int InventoriesBegin_Update(InventoriesBegin_Dto MyInventoriesBegin)
      {
          return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_InventoriesBegin_Update",MyInventoriesBegin.InventoriesBegin_ID ,MyInventoriesBegin.Warehouse_ID, MyInventoriesBegin.Product_ID, MyInventoriesBegin.Quantity, MyInventoriesBegin.Datetime,MyInventoriesBegin.Notes, MyInventoriesBegin.Staff_ID,MyInventoriesBegin.Price );
          
      }
      public List<InventoriesBegin_Dto> InventoriesBegin_ReportByDatetime(DateTime ToDate, DateTime FromDate, int Warehouse_ID, int Product_ID)
      {
          return CBO.FillCollection<InventoriesBegin_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_InventoriesBegin_ReportByDate", ToDate, FromDate, Warehouse_ID, Product_ID));
      }
  
    }
}
