using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using Dto;
using System.Data;
using System.Data.SqlClient;
namespace DataAcess
{
   public class DetailReturnWarehouse_Dao
    {
       public DataTable DetailReturnWarehouse_GetAll()
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnWarehouse_GetAll").Tables[0];

       }
       public DetailReturnWarehouse_Dto DetailReturnWarehouse_GetByID(int DetailReturnWarehouse_ID)
       {
           return CBO.FillObject<DetailReturnWarehouse_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(),"TIENTIEN_QLBH_DetailReturnWarehouse_GetByID",DetailReturnWarehouse_ID )); 

       }
       public int DetailReturnWarehouse_Delete(int DetailReturnWarehouse_ID, SqlTransaction MyTransaction)
       {
           return  SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_DetailReturnWarehouse_Delete", DetailReturnWarehouse_ID);
        
       }
       public int DetailReturnWarehouse_Delete(int DetailReturnWarehouse_ID)
       {
           return SqlHelper.ExecuteNonQuery( Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnWarehouse_Delete", DetailReturnWarehouse_ID);

       }
       public int DetailReturnWarehouse_Insert(DetailReturnWarehouse_Dto MyDetailReturnWarehouseItem)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnWarehouse_Insert", MyDetailReturnWarehouseItem.ReturnWarehouse_ID, MyDetailReturnWarehouseItem.Product_ID, MyDetailReturnWarehouseItem.Warehouse_ID, MyDetailReturnWarehouseItem.Quantity, MyDetailReturnWarehouseItem.Price_ReturnWarehouse,MyDetailReturnWarehouseItem.Notes);
       }
       public int DetailReturnWarehouse_Insert( DetailReturnWarehouse_Dto MyDetailReturnWarehouseItem,SqlTransaction Transaction)
       {
           return SqlHelper.ExecuteNonQuery(Transaction, "TIENTIEN_QLBH_DetailReturnWarehouse_Insert", MyDetailReturnWarehouseItem.ReturnWarehouse_ID, MyDetailReturnWarehouseItem.Product_ID, MyDetailReturnWarehouseItem.Warehouse_ID, MyDetailReturnWarehouseItem.Quantity, MyDetailReturnWarehouseItem.Price_ReturnWarehouse,MyDetailReturnWarehouseItem.Notes);
       }
       public int DetailReturnWarehouse_Update(DetailReturnWarehouse_Dto MyDetailReturnWarehouseItem)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnWarehouse_Update",MyDetailReturnWarehouseItem.Detail_ReturnWarehouse_ID,MyDetailReturnWarehouseItem.ReturnWarehouse_ID, MyDetailReturnWarehouseItem.Product_ID, MyDetailReturnWarehouseItem.Warehouse_ID, MyDetailReturnWarehouseItem.Quantity, MyDetailReturnWarehouseItem.Price_ReturnWarehouse,MyDetailReturnWarehouseItem.Notes);
       }
       public List<DetailReturnWarehouse_Dto> DetailReturnWarehouse_GetByReturnWarehouseID(int ReturnWarehouse_ID)
       {
           return CBO.FillCollection<DetailReturnWarehouse_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnWarehouse_GetByReturnWarehouseID", ReturnWarehouse_ID));

       }
       public List<DetailReturnWarehouse_Dto> DetailReturnWarehouse_GetByCustomerID(int CustomerID, DateTime? tuNgay, DateTime? denNgay)
       {
           if (!tuNgay.HasValue)
           {
               tuNgay = new DateTime(1900, 1, 1);
           }
           if (!denNgay.HasValue)
           {
               denNgay = new DateTime(9999, 1, 1);
           }
           return CBO.FillCollection<DetailReturnWarehouse_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnWarehouse_GetByCustomer", CustomerID,tuNgay,denNgay));

       }
       public List<DetailReturnWarehouse_Dto> DetailReturnWarehouse_GetByReturnWarehouseID(int ReturnWarehouse_ID,SqlTransaction MyTransaction)
       {
           return CBO.FillCollection<DetailReturnWarehouse_Dto>((IDataReader)SqlHelper.ExecuteReader(MyTransaction, "TIENTIEN_QLBH_DetailReturnWarehouse_GetByReturnWarehouseID", ReturnWarehouse_ID));

       }
       public DataTable DetailReturnWarehouse_Report(DateTime ToDate, DateTime FromDate, int Warehouse_ID, int Product_ID,int Customer_ID=0)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnWarehouse_Report", ToDate, FromDate, Warehouse_ID, Product_ID,Customer_ID).Tables[0];
       }


  

    }
}
