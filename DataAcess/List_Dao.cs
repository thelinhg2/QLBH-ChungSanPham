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
        public DataTable GetByOptions(string sql)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(),CommandType.Text,sql).Tables[0];
        }
        public int List_Insert(List_Dto li)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_List_Insert", li.Type_ID, li.ListName, li.Status, li.UnitExChange, li.Sort, li.ChiNhanhID, li.Notes);
        }

        public List<List_Dto> List_GetAll()
        {
            return CBO.FillCollection<List_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_List_GetAll"));
        }

        public List_Dto List_GetByID(int Id)
        {
            return CBO.FillObject<List_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_List_GetByID", Id));
        }
        public List_Dto List_GetByName(string Name)
        {
            return CBO.FillObject<List_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_List_GetByName", Name));
        }
        public DataTable List_GetByTypeName(string typeName, int ChiNhanhID = 0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_List_GetByTypeName", typeName, ChiNhanhID).Tables[0];
        }
        public DataTable GetChiNhanhByIds(string ids)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_List_GetChiNhanhByIDS", ids).Tables[0];
        }
        public List<List_Dto> List_GetByTypeList_ID(int TypeID, bool Status, string Ids = "", int chiNhanhID = 0, bool Sort = false)
        {
            return CBO.FillCollection<List_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_List_GetByTypeList_ID", TypeID, Status, Ids, chiNhanhID, Sort));
        }
        public DataTable GetNguonKhachHang()
        {
            return SqlHelper.ExecuteDataset(Services.ConnString, CommandType.Text, "Select id,text From tblDanhMuc Where parent='27bbbb54-7080-4772-81ca-e4dc994510c2'").Tables[0];
        }
        public DataTable GetPhongBan()
        {
            return SqlHelper.ExecuteDataset(Services.ConnString, CommandType.Text, "Select id,text From tblDanhMuc Where parent='a47d3faa-387b-409f-88ea-fe9bf7a90b4d'").Tables[0];
        }
        public DataTable GetTinh()
        {
            return SqlHelper.ExecuteDataset(Services.ConnString, CommandType.Text, "Select id,text From tblDanhMuc Where parent='afb37088-2531-4f20-ad9f-3b1f88a8e0be'").Tables[0];
        }
        public DataTable GetMoiQuanHe()
        {
            return SqlHelper.ExecuteDataset(Services.ConnString, CommandType.Text, "Select id,text From tblDanhMuc Where parent='7987fe5e-e691-4c5e-8297-94b3f06e5e9b'").Tables[0];
        }
        public DataTable GetNguoiPhuTrach()
        {
            return SqlHelper.ExecuteDataset(Services.ConnString, CommandType.Text, "Select Code,DisplayName From TIENTIEN_QLBH_User Where [Deny]=0").Tables[0];
        }
        public int List_Delete(int ID)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_List_Delete", ID);
        }
        public int List_Update(List_Dto li)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_List_Update", li.ID, li.Type_ID, li.ListName, li.Status, li.UnitExChange, li.Sort, li.ChiNhanhID, li.Notes);
        }
    }
}
