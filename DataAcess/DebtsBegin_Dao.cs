using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Dto;
using Microsoft.ApplicationBlocks.Data;
using Business;

namespace DataAcess
{
   public class DebtsBegin_Dao
    {
       public DataTable DebtsBegin_GetAll()
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBegin_GetAll").Tables[0];

       }
       public DataTable GetByOptions(int ChiNhanhID,string TuKhoa="")
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBegin_GetByOption",ChiNhanhID,TuKhoa).Tables[0];

       }
       public List<DebtsBegin_Dto> DebtsBegin_GetByCustomer_ID(int Customer_ID, DateTime? tuNgay = null, DateTime? denNgay = null)
       {
           if (!tuNgay.HasValue)
           {
               tuNgay = new DateTime(1900, 1, 1);
           }
           if (!denNgay.HasValue)
           {
               denNgay = new DateTime(9999, 1, 1);
           }
           return CBO.FillCollection<DebtsBegin_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBegin_GetByCustomer_ID", Customer_ID,tuNgay,denNgay,Config.ChiNhanhID));
           
       }
       public DebtsBegin_Dto DebtsBegin_GetByID(int DebtsBegin_ID)
       {
           return CBO.FillObject<DebtsBegin_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBegin_GetByID", DebtsBegin_ID));

       }
       public int DebtsBegin_Insert(DebtsBegin_Dto MyDebtsBegin)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBegin_Insert", MyDebtsBegin.Bill_Number, MyDebtsBegin.Datetime_Bill, MyDebtsBegin.Total_Amount, MyDebtsBegin.Total_Payment, MyDebtsBegin.Notes, MyDebtsBegin.Customer_ID,MyDebtsBegin.ChiNhanhID);
       }
       public int DebtsBegin_Delete(int Debts_ID)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBegin_Delete", Debts_ID);
       }
       public int DebtsBegin_Update(DebtsBegin_Dto MyDebtsBegin)
       {
           return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBegin_Update",MyDebtsBegin.Debts_ID, MyDebtsBegin.Bill_Number, MyDebtsBegin.Datetime_Bill, MyDebtsBegin.Total_Amount, MyDebtsBegin.Total_Payment, MyDebtsBegin.Notes, MyDebtsBegin.Customer_ID);
       }

       public string DebtsBegin_AutoNumber()
       {
           return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBegin_AutoNumber").ToString();
       }
       public int DebtsBegin_CheckNumber(string Bill_Number)
       {
           return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBegin_CheckNumber", Bill_Number);
       }

    }
}
