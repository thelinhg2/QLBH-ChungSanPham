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
    public class Inventories_Dao
    {
        public int Inventories_Insert(Inventories_Dto MyInventories)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Inventories_Insert", MyInventories.Warehouse_ID, MyInventories.Product_ID, MyInventories.Quantity);
        }
        public int Inventories_Insert(Inventories_Dto MyInventories, SqlTransaction MyTransaction)
        {
            return (int)SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_Inventories_Insert", MyInventories.Warehouse_ID, MyInventories.Product_ID, MyInventories.Quantity);
        }
        public DataTable Inventories_GetByProduct_ID(int Product_ID)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Warehouse_GetByProdcut_ID", Product_ID).Tables[0];

        }
        public Inventories_Dto Inventories_GetQuantity(int Warehouse_ID, int Product_ID)
        {
            return CBO.FillObject<Inventories_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Inventories_GetQuantity", Warehouse_ID, Product_ID));

        }
        public Inventories_Dto Inventories_GetQuantity(int Warehouse_ID, int Product_ID, SqlTransaction MyTransaction)
        {
            return CBO.FillObject<Inventories_Dto>((IDataReader)SqlHelper.ExecuteReader(MyTransaction, "TIENTIEN_QLBH_Inventories_GetQuantity", Warehouse_ID, Product_ID));

        }
        public int Inventories_Update(Inventories_Dto MyInventoriesItem, SqlTransaction MyTransaction)
        {
            return (int)SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_Inventories_Update", MyInventoriesItem.Inventories_ID, MyInventoriesItem.Warehouse_ID, MyInventoriesItem.Product_ID, MyInventoriesItem.Quantity);

        }
        public DataTable Inventories_GetByWarehouse_ID(int Warehouse_ID)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Inventories_GetByWarehouse_ID", Warehouse_ID).Tables[0];

        }
        public List<Inventories_Dto> Inventoris_GetByProduct_ID(int Product_ID, string Warehouse_Ids, int ChiNhanhID = 0)
        {
            DataTable MyWarehouse = new Warehouse_Dao().Warehouse_GetByIds(Warehouse_Ids, ChiNhanhID);
            SynthesisReport_Dao objInventory = new SynthesisReport_Dao();
            List<Inventories_Dto> ListIventories = new List<Inventories_Dto>();
            for (int i = 0; i < MyWarehouse.Rows.Count; i++)
            {
                Inventories_Dto InventoriesItem = new Inventories_Dto();
                DataTable ListSynthesisReportItem = objInventory.GetInventory(Product_ID, (int)MyWarehouse.Rows[i]["Warehouse_ID"]);
                InventoriesItem.Warehouse_ID = int.Parse(MyWarehouse.Rows[i]["Warehouse_ID"].ToString());
                InventoriesItem.Warehouse_Name = MyWarehouse.Rows[i]["Warehouse_Name"].ToString();
                InventoriesItem.Quantity = (decimal)ListSynthesisReportItem.Rows[0]["TotalInventories"];
                ListIventories.Add(InventoriesItem);
            }
            return ListIventories;

        }

    }
}
