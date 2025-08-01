using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using System.Data.SqlClient;

namespace DataAcess
{
   public class Provider_Dao
    {
       public List<Provider_Dto> Provider_GetAll(int ChiNhanhID=0)
       {
           return CBO.FillCollection<Provider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Provider_GetAll",ChiNhanhID));
       }

       public DataTable Provider_GetByArea_ID(int Area_ID,int ChiNhanhID=0)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Provider_GetByArea_ID", Area_ID,ChiNhanhID).Tables[0];

       }
       public DataTable Provider_GetByCode(string code, int ChiNhanhID)
       {
           DataTable mytb = null;
           try
           {
               string sql = "Select * From TIENTIEN_QLBH_Provider Where Provider_ID=@Code And ChiNhanhID=@ChiNhanhID";
               mytb= SqlHelper.ExecuteDataset(Connection.GetConnectString(), CommandType.Text, sql, new SqlParameter("@Code", code), new SqlParameter("ChiNhanhID", ChiNhanhID)).Tables[0];
           }
           catch (Exception ex) { }
           return mytb;

       }
       public Provider_Dto Provider_GetByID(int Provider_ID)
       {
           return CBO.FillObject<Provider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Provider_GetByID", Provider_ID));

       }
       public int Provider_Delete(int Provider_ID)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Provider_Delete", Provider_ID); 
       }
       public int Provider_Insert(Provider_Dto MyProviderItem)
       {
          return  (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Provider_Insert", MyProviderItem.Provider_Name, MyProviderItem.Provider_Address, MyProviderItem.NumberPhone, MyProviderItem.Email, MyProviderItem.Fax, MyProviderItem.TaxCode, MyProviderItem.Account, MyProviderItem.Bank, MyProviderItem.Area_ID, MyProviderItem.Notes,MyProviderItem.ChiNhanhID);

       }
       public int Provider_Update(Provider_Dto MyProviderItem)
       {
           return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Provider_Update",MyProviderItem.Provider_ID, MyProviderItem.Provider_Name, MyProviderItem.Provider_Address, MyProviderItem.NumberPhone, MyProviderItem.Email, MyProviderItem.Fax, MyProviderItem.TaxCode, MyProviderItem.Account, MyProviderItem.Bank, MyProviderItem.Area_ID, MyProviderItem.Notes,MyProviderItem.ChiNhanhID);
       }
     

    }
}
