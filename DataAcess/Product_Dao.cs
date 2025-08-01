using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using Dto;
using System.Data.SqlClient;
namespace DataAcess
{
    public class Product_Dao
    {
        public DataTable Product_GetAll(int ChiNhanhID=0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_GetAll",ChiNhanhID).Tables[0];
        }
        public DataTable Product_GetByChiNhanh(int ChiNhanhID=0,string Fields="Product_ID,Product_Name")
        {
            string sql = "Select "+Fields+" from TIENTIEN_QLBH_Product Where ChiNhanhID=@ChiNhanhID";
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), CommandType.Text, sql, new SqlParameter("@ChiNhanhID", ChiNhanhID)).Tables[0];
        }
        public DataTable Product_GetByGroupID(int Group_ID, int DoDay, int Product_ID = 0,int ChiNhanhID=0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_GetByGroupID", Group_ID, Product_ID, ChiNhanhID).Tables[0];
        }
        public List<Product_Dto> Product_GetByGroupID(int Group_ID, int Product_ID = 0,int ChiNhanhID=0)
        {
            return CBO.FillCollection<Product_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_GetByGroupID", Group_ID, Product_ID, ChiNhanhID));
        }

        public DataTable GetNames(int Group_ID, int Product_ID = 0, int ChiNhanhID = 0,int IsDelete=0)
        {
            string sql = string.Format("Select Product_ID, Product_Name From TIENTIEN_QLBH_Product Where (Group_ID={0} Or 0={0}) And ChiNhanhID={1} And IsDelete={2}", Group_ID, ChiNhanhID,0);
            return SqlHelper.ExecuteDataset(Services.ConnString, CommandType.Text, sql).Tables[0];
        }
        public Product_Dto GetByProductName(string ProductName, int ChiNhanhID = 0, int IsDelete = 0)
        {
            string sql = string.Format("Select top 1 * From TIENTIEN_QLBH_Product Where Product_Name=N'{0}' And ChiNhanhID={1} And IsDelete={2}", ProductName, ChiNhanhID, 0);
            return CBO.FillObject<Product_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), CommandType.Text,sql));
        }
        public Product_Dto UpdateDiscount(float Discount,int ProductID)
        {
            string sql = string.Format("Update TIENTIEN_QLBH_Product set Discount={0} Where Product_ID={1}", Discount,ProductID);
            return CBO.FillObject<Product_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), CommandType.Text, sql));
        }
        public List<Product_Dto> Product_GetByCustomer(int CustomerID)
        {
            return CBO.FillCollection<Product_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_GetByCustomerID", CustomerID));
        }

        public List<Product_Dto> Product_GetByProvider(int ProviderID)
        {
            return CBO.FillCollection<Product_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_GetByProviderID", ProviderID));
        }
        public DataTable Product_GetByOptions(string str,int ChiNhanhID=0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_GetByOptions", str,ChiNhanhID).Tables[0];
        }
        public Product_Dto Product_GetByID(int Product_ID)
        {
            return CBO.FillObject<Product_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_GetByID", Product_ID));
        }
        public int Product_Insert(Product_Dto MyproductItem)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_Insert", MyproductItem.Barcode, MyproductItem.Product_Name, MyproductItem.Group_ID, MyproductItem.Category, MyproductItem.Description, MyproductItem.Unit, MyproductItem.Notes, MyproductItem.Weight, MyproductItem.UnitExport, MyproductItem.UnitExchange, MyproductItem.IsDelete, MyproductItem.InputProductID,MyproductItem.IsServices,MyproductItem.ChiNhanhID);
        }
        public int Product_Update(Product_Dto MyproductItem)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_Update", MyproductItem.Product_ID, MyproductItem.Barcode, MyproductItem.Product_Name, MyproductItem.Group_ID, MyproductItem.Category, MyproductItem.Description, MyproductItem.Unit, MyproductItem.Notes, MyproductItem.Weight, MyproductItem.UnitExport, MyproductItem.UnitExchange, MyproductItem.IsDelete, MyproductItem.InputProductID,MyproductItem.IsServices,MyproductItem.ChiNhanhID);
        }
        public int Product_Delete(int Product_ID)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_Delete", Product_ID);

        }
        public Product_Dto Product_GetByBarcode(string Barcode,int chiNhanhID=0)
        {
            return CBO.FillObject<Product_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Product_GetByBarcode", Barcode,chiNhanhID));
        }
    }
}
