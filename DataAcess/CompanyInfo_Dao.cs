using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using Dto;

namespace DataAcess
{
   public  class CompanyInfo_Dao
    {
       public List<CompanyInfo_Dto> CompanyInfo_GetAll()
       {
           return CBO.FillCollection<CompanyInfo_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_CompanyInfo_GetAll"));
       }
       public List<CompanyInfo_Dto> GetByChiNhanhID(int ChiNhanhID)
       {
           string sql = string.Format("Select * From TIENTIEN_QLBH_CompanyInfo Where ChiNhanhID={0}", ChiNhanhID);
           return CBO.FillCollection<CompanyInfo_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), CommandType.Text, sql));
       }
       public CompanyInfo_Dto CompanyInfo_GetBy_ID(int CompanyInfo)
       {
           return CBO.FillObject<CompanyInfo_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_CompanyInfo_GetByID", CompanyInfo));

       }
       public int CompanyInfo_Insert(CompanyInfo_Dto MyCompany)
       {
          return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_CompanyInfo_Insert", MyCompany.Company_Name, MyCompany.Company_Address, MyCompany.Company_PhoneNumber, MyCompany.Company_Fax, MyCompany.Company_Email, MyCompany.Company_Website, MyCompany.Company_Business, MyCompany.Tax_Code, MyCompany.License_Business, MyCompany.Company_Logo, MyCompany.Company_Note,MyCompany.QrCode,MyCompany.ChiNhanhID);
       }
       public int CompanyInfo_Update(CompanyInfo_Dto MyCompany)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_CompanyInfo_Update",MyCompany.Company_ID, MyCompany.Company_Name, MyCompany.Company_Address, MyCompany.Company_PhoneNumber, MyCompany.Company_Fax, MyCompany.Company_Email, MyCompany.Company_Website, MyCompany.Company_Business, MyCompany.Tax_Code, MyCompany.License_Business, MyCompany.Company_Logo, MyCompany.Company_Note,MyCompany.QrCode,MyCompany.ChiNhanhID);
       }
       public int CompanyInfo_Delete(int Company_ID)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_CompanyInfo_Delete", Company_ID);
       }

    }
}
