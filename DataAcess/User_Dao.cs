using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using System.Data.SqlClient;
using System.Data;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
   public class User_Dao
    {
        public DataTable User_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_User_GetAll").Tables[0];
        }
        public DataTable User_GetByID2(int id)
        {
            string sql = "Select * from TIENTIEN_QLBH_User Where UserNameID=" + id;
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), CommandType.Text, sql).Tables[0];
        }
        public DataTable User_GetByDepartment(int DepartmentID=0)
        {
            string sql = "Select * from TIENTIEN_QLBH_User Where DepartmentID=" + DepartmentID + " Or 0=" + DepartmentID;
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(),CommandType.Text,sql).Tables[0];
        }
        public void User_Insert(User_Dto  MyUserItem)
        {
            SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_User_Insert", MyUserItem.UserName, MyUserItem.Password, MyUserItem.GroupID, MyUserItem.Email, MyUserItem.Description, MyUserItem.Active,MyUserItem.WarehouseID , MyUserItem.WarehouseName,MyUserItem.ManagerPrice,MyUserItem.IsAdmin,MyUserItem.Permission,MyUserItem.PhoneNumber,MyUserItem.DisplayName,MyUserItem.ChiNhanhID,MyUserItem.DepartmentID);

        }
        public int User_Update(User_Dto MyUserItem)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_User_Update", MyUserItem.UserNameID, MyUserItem.UserName, MyUserItem.Password, MyUserItem.GroupID, MyUserItem.Email, MyUserItem.Description, MyUserItem.Active,MyUserItem.WarehouseID,MyUserItem.WarehouseName,MyUserItem.ManagerPrice,MyUserItem.IsAdmin,MyUserItem.Permission,MyUserItem.PhoneNumber,MyUserItem.DisplayName,MyUserItem.ChiNhanhID,MyUserItem.DepartmentID);
        }
        public List<User_Dto> User_Login(string UserName, string Password,string Token="0")
        {
            return CBO.FillCollection <User_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_User_Login", UserName, Password,Token));

        }
        public int User_Delete(int UserID)
        {
            return SqlHelper.ExecuteNonQuery(Connection.ConnecString, "TIENTIEN_QLBH_User_Delete", UserID);

        }
        public User_Dto User_GetByID(int UserID)
        {
            return CBO.FillObject<User_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.ConnecString, CommandType.Text, string.Format("Select * From TIENTIEN_QLBH_User Where UserNameID={0}", UserID)));
            
        }
      
    }
}
