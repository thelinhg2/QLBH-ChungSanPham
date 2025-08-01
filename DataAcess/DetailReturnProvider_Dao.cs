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
   public class DetailReturnProvider_Dao
    {
       public DataTable DetailReturnProvider_GetAll()
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnProvider_GetAll").Tables[0];

       }
       public DetailReturnProvider_Dto DetailReturnProvider_GetByID(int DetailReturnProvider_ID)
       {
           return CBO.FillObject<DetailReturnProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(),"TIENTIEN_QLBH_DetailReturnProvider_GetByID",DetailReturnProvider_ID )); 

       }
       public int DetailReturnProvider_Delete(int DetailReturnProvider_ID, SqlTransaction MyTransaction)
       {
           return  SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_DetailReturnProvider_Delete", DetailReturnProvider_ID);
        
       }
       public int DetailReturnProvider_Delete(int DetailReturnProvider_ID)
       {
           return SqlHelper.ExecuteNonQuery( Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnProvider_Delete", DetailReturnProvider_ID);

       }
       public int DetailReturnProvider_Insert(DetailReturnProvider_Dto MyDetailReturnProviderItem)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnProvider_Insert", MyDetailReturnProviderItem.ReturnProvider_ID, MyDetailReturnProviderItem.Product_ID, MyDetailReturnProviderItem.Warehouse_ID, MyDetailReturnProviderItem.Quantity, MyDetailReturnProviderItem.Price_ReturnProvider,MyDetailReturnProviderItem.Notes);
       }
       public int DetailReturnProvider_Insert( DetailReturnProvider_Dto MyDetailReturnProviderItem,SqlTransaction Transaction)
       {
           return SqlHelper.ExecuteNonQuery(Transaction, "TIENTIEN_QLBH_DetailReturnProvider_Insert", MyDetailReturnProviderItem.ReturnProvider_ID, MyDetailReturnProviderItem.Product_ID, MyDetailReturnProviderItem.Warehouse_ID, MyDetailReturnProviderItem.Quantity, MyDetailReturnProviderItem.Price_ReturnProvider,MyDetailReturnProviderItem.Notes);
       }
       public int DetailReturnProvider_Update(DetailReturnProvider_Dto MyDetailReturnProviderItem)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnProvider_Update",MyDetailReturnProviderItem.Detail_ReturnProvider_ID,MyDetailReturnProviderItem.ReturnProvider_ID, MyDetailReturnProviderItem.Product_ID, MyDetailReturnProviderItem.Warehouse_ID, MyDetailReturnProviderItem.Quantity, MyDetailReturnProviderItem.Price_ReturnProvider,MyDetailReturnProviderItem.Notes);
       }
       public List<DetailReturnProvider_Dto> DetailReturnProvider_GetByReturnProviderID(int ReturnProvider_ID)
       {
           return CBO.FillCollection<DetailReturnProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnProvider_GetByReturnProviderID", ReturnProvider_ID));

       }
       public List<DetailReturnProvider_Dto> DetailReturnProvider_GetByCustomerID(int CustomerID)
       {
           return CBO.FillCollection<DetailReturnProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnProvider_GetByCustomer", CustomerID));

       }
       public List<DetailReturnProvider_Dto> DetailReturnProvider_GetByReturnProviderID(int ReturnProvider_ID,SqlTransaction MyTransaction)
       {
           return CBO.FillCollection<DetailReturnProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(MyTransaction, "TIENTIEN_QLBH_DetailReturnProvider_GetByReturnProviderID", ReturnProvider_ID));

       }
       public DataTable DetailReturnProvider_Report(DateTime ToDate, DateTime FromDate, int Warehouse_ID, int Product_ID,int Customer_ID=0)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailReturnProvider_Report", ToDate, FromDate, Warehouse_ID, Product_ID,Customer_ID).Tables[0];
       }


  

    }
}
