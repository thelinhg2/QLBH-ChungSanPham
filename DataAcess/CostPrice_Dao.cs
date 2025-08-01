using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using Dto;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
    public class CostPrice_Dao
    {
        public DataTable GetAll(int ChiNhanhID)
        {
            return SqlHelper.ExecuteDataset(Services.ConnString, "tblCostPrice_GetAll", ChiNhanhID).Tables[0];
        }
        public int DeleteCostPrice(int Month, int Year, int ChiNhanhID)
        {
            return SqlHelper.ExecuteNonQuery(Services.ConnString, "tblCostPrice_DeleteCostPrice", Month, Year, ChiNhanhID);              
        }
        public List<CostPrice_Dto> GetCostPrice(int Month, int Year,int ChiNhanhID)
        {
            return CBO.FillCollection<CostPrice_Dto>((IDataReader)SqlHelper.ExecuteReader(Services.ConnString, "tblCostPrice_GetCostPrice", Month, Year, ChiNhanhID));   
        }
        public CostPrice_Dto GetByID(int ID)
        {
            return CBO.FillObject<CostPrice_Dto>((IDataReader)SqlHelper.ExecuteReader(Services.ConnString, "tblCostPrice_GetByID", ID));
        }
        public int Insert(CostPrice_Dto obj)
        {
            return SqlHelper.ExecuteNonQuery(Services.ConnString, "tblCostPrice_Insert", obj.Month, obj.Year, obj.ProductID, obj.CostPrice, obj.StaffID, obj.ChiNhanhID,obj.Inventory);
        }
        public int Update(CostPrice_Dto obj)
        {
            return SqlHelper.ExecuteNonQuery(Services.ConnString, "tblCostPrice_Update", obj.ID, obj.Month, obj.Year, obj.ProductID, obj.CostPrice, obj.StaffID, obj.ChiNhanhID,obj.Inventory);
        }

    }
}
