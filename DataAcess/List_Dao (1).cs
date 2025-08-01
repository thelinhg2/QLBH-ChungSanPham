using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using DataAcess;
namespace DataAcess
{
  public class List_Dao
    {
        public int List_Insert(List_Dto li)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_List_Insert", li.Type_ID, li.ListName, li.Status);
        }

        public List<List_Dto> List_GetAll()
        {
            return CBO.FillCollection<List_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_List_GetAll"));
        }
       
        public  List_Dto List_GetByID(int Id)
        {
            return CBO.FillObject<List_Dto >((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_List_GetByID", Id));
        }
        public List<List_Dto> List_GetByTypeList_ID(int TypeID,bool Status,string Ids="")
        {
            return CBO.FillCollection<List_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_List_GetByTypeList_ID", TypeID,Status));
        }

        public int List_Delete(int ID)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_List_Delete", ID);
        }
        public int List_Update(List_Dto li)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_List_Update", li.ID, li.Type_ID, li.ListName, li.Status);
        }
    }
}
