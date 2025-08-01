using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using Dto;
using System.Data;
namespace DataAcess
{
    public class DebtsBeginProvider_Dao
    {
        public List< DebtsBeginProvider_Dto> DebtsBegin_GetByProvider_ID(int Provider_ID)
        {
            return CBO.FillCollection<DebtsBeginProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBeginProvider_GetByProvider_ID", Provider_ID));

        }
        public string DebtsBeginProvider_AutoNumber()
        {
            return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBeginProvider_AutoNumber").ToString();
        }
        public int DebtsBeginProvider_CheckNumber(string Bill_Number)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBeginProvider_CheckNumber", Bill_Number);
        }


        public DataTable DebtsBeginProvider_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBeginProvider_GetAll").Tables[0];

        }
        public DebtsBeginProvider_Dto DebtsBeginProvider_GetByID(int Debts_ID)
        {
            return CBO.FillObject<DebtsBeginProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBeginProvider_GetByID", Debts_ID));

        }
        public int DebtsBeginProvider_Delete(int Debts_ID)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBeginProvider_Delete", Debts_ID);

        }
        public int DebtsBeginProvider_Insert(DebtsBeginProvider_Dto MyDebtsBeginProvider)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBeginProvider_Insert", MyDebtsBeginProvider.Bill_Number, MyDebtsBeginProvider.Datetime_Bill, MyDebtsBeginProvider.Total_Amount, MyDebtsBeginProvider.Total_Payment, MyDebtsBeginProvider.Notes, MyDebtsBeginProvider.Provider_ID,MyDebtsBeginProvider.ChiNhanhID);

        }
        public int DebtsBeginProvider_Update(DebtsBeginProvider_Dto MyDebtsBeginProvider)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DebtsBeginProvider_Update", MyDebtsBeginProvider.Debts_ID, MyDebtsBeginProvider.Bill_Number, MyDebtsBeginProvider.Datetime_Bill, MyDebtsBeginProvider.Total_Amount, MyDebtsBeginProvider.Total_Payment, MyDebtsBeginProvider.Notes, MyDebtsBeginProvider.Provider_ID,MyDebtsBeginProvider.ChiNhanhID);

        }

    }
}