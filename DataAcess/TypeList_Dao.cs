using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using DataAcess;
using System.Data.SqlClient;
namespace DataAcess
{
  public  class TypeList_Dao
    {
        public List<TypeList_Dto> TypeList_GetAll()
        {
            return CBO.FillCollection<TypeList_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_TypeList_GetAll"));
        }
        public  DataTable GetDanhMucByChiNhanhID(int typeID, int ChiNhanhID)
        {
             string sql="Select ID,ListName From TIENTIEN_QLBH_List Where Type_ID=@Type_ID And ChiNhanhID=@ChiNhanhID";
             return SqlHelper.ExecuteDataset(Services.ConnString, CommandType.Text, sql, new SqlParameter("@Type_ID", typeID), new SqlParameter("@ChiNhanhID", typeID)).Tables[0];
        }
      
        public int TypeList_Insert(TypeList_Dto li)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_TypeList_Insert", li.Type, li.DataType);

        }
        public int TypeList_Delete(int ID)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_TypeList_Delete", ID);
        }
        public TypeList_Dto TypeList_GetByID(int ID)
        {
            return CBO.FillObject<TypeList_Dto>((IDataReader)(SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Typelist_GetByID", ID)));

        }
        public int TypeList_Update( TypeList_Dto li)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_TypeList_Update", li.Type_ID, li.Type, li.DataType);

        }
    }
}
