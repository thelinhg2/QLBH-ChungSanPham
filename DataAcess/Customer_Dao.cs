using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Dto;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

namespace DataAcess
{
    public class Customer_Dao
    {
        public List<Customer_Dto> Customer_GetAll(int ChiNhanhID = 0)
        {
            return CBO.FillCollection<Customer_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_GetAll", ChiNhanhID));
        }
        public int AutoNumber()
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_AutoNumber");
        }
        public DataTable Customer_GetByChiNhanh(int ChiNhanhID = 0, string Fields = "Customer_Name,Customer_ID", int Group_Customer = 0)
        {
            string sql = "Select " + Fields + " From TIENTIEN_QLBH_Customer Where ChiNhanhID=@ChiNhanhID And (Group_Customer=@Group_Customer Or @Group_Customer=0)";
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), CommandType.Text, sql, new SqlParameter("@ChiNhanhID", ChiNhanhID), new SqlParameter("@Group_Customer", Group_Customer)).Tables[0];
        }
        public DataTable Customer_GetByNumberPhone(string Phone, int ChiNhanhID)
        {
            string sql = "Select Customer_ID From TIENTIEN_QLBH_Customer Where NumberPhone=@NumberPhone And ChiNhanhID=@ChiNhanhID";
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), CommandType.Text, sql, new SqlParameter("@NumberPhone", Phone), new SqlParameter("ChiNhanhID", ChiNhanhID)).Tables[0];
        }
        public DataTable Customer_GetByCode(string code, int ChiNhanhID)
        {
            string sql = "Select * From TIENTIEN_QLBH_Customer Where Code=@Code And ChiNhanhID=@ChiNhanhID";
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), CommandType.Text, sql, new SqlParameter("@Code", code), new SqlParameter("ChiNhanhID", ChiNhanhID)).Tables[0];
        }
        public Customer_Dto Customer_GetByID(int Customer_ID)
        {
            return CBO.FillObject<Customer_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_GetByID", Customer_ID));
        }
        public Customer_Dto Customer_GetByOptions(string NumberPhone)
        {
            return CBO.FillObject<Customer_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_GetByOptions", NumberPhone));

        }
        public DataTable Customer_GetByKeyword(string keyword, int ChiNhanhID = 0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_GetByKeyword", keyword, ChiNhanhID).Tables[0];

        }
        public DataTable Customer_GetMaByChiNhanhID(int ChiNhanhID = 0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_GetMaByChiNhanhID", ChiNhanhID).Tables[0];

        }
        public DataTable Customer_ThongTinKhachHang(int CustomerID = 0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "spThongTinKhachHang", CustomerID).Tables[0];

        }
        public int Customer_Insert(Customer_Dto Customer)
        {           
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_Insert", Customer.Customer_Name, Customer.Address, Customer.NumberPhone, Customer.Email, Customer.TaxCode, Customer.Group_Customer, Customer.Area_ID, Customer.Notes, Customer.CreateDate, Customer.ChiNhanhID, Customer.NguonKhachHangID, Customer.MoiQuanHeID, Customer.NguoiPhuTrach,Customer.Code);
        }
        public int Customer_Update(Customer_Dto Customer)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_Update", Customer.Customer_ID, Customer.Customer_Name, Customer.Address, Customer.NumberPhone, Customer.Email, Customer.TaxCode, Customer.Group_Customer, Customer.Area_ID, Customer.Notes, Customer.CreateDate, Customer.ChiNhanhID, Customer.NguonKhachHangID, Customer.MoiQuanHeID, Customer.NguoiPhuTrach,Customer.Code);

        }
        public List<Customer_Dto> Customer_GetAddress(string Customer_Name)
        {
            return CBO.FillCollection<Customer_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_GetAddress", Customer_Name));

        }
        public DataTable Customer_GetByArea_ID(int Area_ID, int ChiNhanhID = 0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_GetByArea_ID", Area_ID, ChiNhanhID).Tables[0];

        }
        public int Customer_Delete(int Customer_ID)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Customer_Delete", Customer_ID);
        }

    }
}
