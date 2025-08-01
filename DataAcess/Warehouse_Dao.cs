using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using DataAcess;
using System.Data.SqlClient;
using Dto;

namespace DataAcess
{
   public class Warehouse_Dao
    {

       public DataTable Warehouse_GetAll(int ChiNhanhID=0)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Warehouse_GetAll", ChiNhanhID).Tables[0];

       }
       public DataTable Warehouse_GetByIds(string Ids,int ChiNhanhID=0)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Warehouse_ByIds",Ids,ChiNhanhID).Tables[0];

       }
       public Warehouse_Dto Warehouse_GetByID(int Warehouse_ID)
       {
           return CBO.FillObject<Warehouse_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Warehouse_GetByID", Warehouse_ID));

       }   
       public int  Warehouse_Delete(int Warehouse_ID)
       {
         return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(),"TIENTIEN_QLBH_Warehouse_Delete",Warehouse_ID);
       }
       public int Warehouse_Insert(Warehouse_Dto MyWarehouseItem)
       {
           return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Warehouse_Insert", MyWarehouseItem.Warehouse_Name, MyWarehouseItem.Warehouse_Address, MyWarehouseItem.Warehouse_Phone, MyWarehouseItem.Warehouse_Fax, MyWarehouseItem.Warehouse_Email, MyWarehouseItem.Warehouse_Notes, MyWarehouseItem.Staff_ID,MyWarehouseItem.Status,MyWarehouseItem.Sort,MyWarehouseItem.ChiNhanhID);
       }
       public int Warehouse_Update(Warehouse_Dto MyWarehouseItem)
       {
           return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Warehouse_Update", MyWarehouseItem.Warehouse_ID, MyWarehouseItem.Warehouse_Name, MyWarehouseItem.Warehouse_Address, MyWarehouseItem.Warehouse_Phone, MyWarehouseItem.Warehouse_Fax, MyWarehouseItem.Warehouse_Email, MyWarehouseItem.Warehouse_Notes, MyWarehouseItem.Staff_ID,MyWarehouseItem.Status,MyWarehouseItem.Sort,MyWarehouseItem.ChiNhanhID);

       }
      

    }
}
