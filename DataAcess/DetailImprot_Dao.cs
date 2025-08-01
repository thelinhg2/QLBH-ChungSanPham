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
   public class DetailImprot_Dao
    {
       public DataTable DetailImport_GetAll()
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailImport_GetAll").Tables[0];

       }
       public DetailImport_Dto DetailImport_GetByID(int DetailImprot_ID)
       {
           return CBO.FillObject<DetailImport_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(),"TIENTIEN_QLBH_DetailImport_GetByID",DetailImprot_ID )); 

       }
       public List<DetailImport_Dto> DetailExport_GetByProviderID(int ProviderID)
       {
           return CBO.FillCollection<DetailImport_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailImport_GetByProviderID", ProviderID));

       }
       public int DetailImport_Delete(int DetailImport_ID, SqlTransaction MyTransaction)
       {
           return  SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_DetailImport_Delete", DetailImport_ID);
        
       }
       public int DetailImport_Delete(int DetailImport_ID)
       {
           return SqlHelper.ExecuteNonQuery( Connection.GetConnectString(), "TIENTIEN_QLBH_DetailImport_Delete", DetailImport_ID);

       }
       public int DetailImport_Insert(DetailImport_Dto MyDetailImportItem)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailImport_Insert", MyDetailImportItem.Import_ID, MyDetailImportItem.Product_ID, MyDetailImportItem.Warehouse_ID, MyDetailImportItem.Quantity, MyDetailImportItem.Price_Import,MyDetailImportItem.Discount, MyDetailImportItem.Notes,MyDetailImportItem.TransportFee);
       }
       public int DetailImport_Insert( DetailImport_Dto MyDetailImportItem,SqlTransaction Transaction)
       {
           return SqlHelper.ExecuteNonQuery(Transaction, "TIENTIEN_QLBH_DetailImport_Insert", MyDetailImportItem.Import_ID, MyDetailImportItem.Product_ID, MyDetailImportItem.Warehouse_ID, MyDetailImportItem.Quantity, MyDetailImportItem.Price_Import,MyDetailImportItem.Discount, MyDetailImportItem.Notes,MyDetailImportItem.TransportFee);
       }
      
       public int DetailImport_Update(DetailImport_Dto MyDetailImportItem)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailImport_Update",MyDetailImportItem.Detail_Import_ID,MyDetailImportItem.Import_ID, MyDetailImportItem.Product_ID, MyDetailImportItem.Warehouse_ID, MyDetailImportItem.Quantity, MyDetailImportItem.Price_Import,MyDetailImportItem.Discount, MyDetailImportItem.Notes,MyDetailImportItem.TransportFee);
       }
       public List<DetailImport_Dto> DetailImport_GetByImportID(int Import_ID)
       {
           return CBO.FillCollection<DetailImport_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailImport_GetByImportID", Import_ID));

       }
       public List<DetailImport_Dto> DetailImport_GetByImportID(int Import_ID,SqlTransaction MyTransaction)
       {
           return CBO.FillCollection<DetailImport_Dto>((IDataReader)SqlHelper.ExecuteReader(MyTransaction, "TIENTIEN_QLBH_DetailImport_GetByImportID", Import_ID));

       }
       public List<DetailImport_Dto> DetailImport_GetByProductID(int ProductID)
       {
           return CBO.FillCollection<DetailImport_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), CommandType.Text, string.Format("Select * From TIENTIEN_QLBH_DetailImport Where Product_ID={0}", ProductID)));
           
       }
       public DataTable DetailImport_Report(DateTime ToDate, DateTime FromDate, int Warehouse_ID, int Product_ID,bool IsTonKhoThuc=false)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailImport_Report", ToDate, FromDate, Warehouse_ID, Product_ID,IsTonKhoThuc).Tables[0];
       }  

    }
}
