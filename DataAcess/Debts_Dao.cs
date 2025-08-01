using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Dto;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
   public class Debts_Dao
    {
       //public DataTable  Debts_GetAllCustomer(int Customer_ID,int NamCongNo=0)
       //{           
       //    return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_DebtsByCustomer", Customer_ID,NamCongNo).Tables[0];
                
       //}

       public DataTable Debts_GetAllCustomer(int Customer_ID,DateTime? tuNgay=null,DateTime? denNgay=null,int ChiNhanhID=0,decimal CongNoTu=-1000000000,decimal CongNoDen=100000000000,int noTrongKy=-1)
       {
           if (!tuNgay.HasValue)
           {
               tuNgay = new DateTime(1900, 1, 1);
           }
           if (!denNgay.HasValue)
           {
               denNgay = new DateTime(9999, 1, 1);
           }
           using (System.Data.SqlClient.SqlCommand myCommand = new System.Data.SqlClient.SqlCommand())
           {
               DataTable myTable = new DataTable();
               myCommand.CommandText = "TIENTIEN_QLBH_Export_DebtsByCustomer";
               myCommand.Connection = new System.Data.SqlClient.SqlConnection(Connection.ConnecString);
               myCommand.Connection.Open();
               myCommand.CommandType = CommandType.StoredProcedure;
               myCommand.CommandTimeout = 600;
               System.Data.SqlClient.SqlParameter Pramers = new System.Data.SqlClient.SqlParameter();
               myCommand.Parameters.Add("@str", SqlDbType.Int).Value = Customer_ID;
               myCommand.Parameters.Add("@tuNgay", SqlDbType.DateTime).Value = tuNgay;
               myCommand.Parameters.Add("@denNgay", SqlDbType.DateTime).Value = denNgay;
               myCommand.Parameters.Add("@ChiNhanhID", SqlDbType.Int).Value = ChiNhanhID;
               myCommand.Parameters.Add("@CongNoTu", SqlDbType.Decimal).Value = CongNoTu;
               myCommand.Parameters.Add("@CongNoDen", SqlDbType.Decimal).Value = CongNoDen;
               myCommand.Parameters.Add("@NoTrongKy", SqlDbType.Int).Value = noTrongKy;
                SqlDataAdapter myAdapter = new SqlDataAdapter(myCommand);
               myAdapter.Fill(myTable);             
               myCommand.Connection.Close();
               myCommand.Dispose();
               return myTable;

           }

       }       


       public DataTable  Debts_GetAllProvider(int Provider_ID,int ChiNhanhID)
       {
           return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_DebtsByProvider", Provider_ID,ChiNhanhID).Tables[0];
      
       }
       public DebtsCustomer_Dto Debts_GetByCustomer_ID(string Customer_ID,DateTime?tuNgay=null, DateTime?denNgay=null)
       {
           if (!tuNgay.HasValue)
           {
               tuNgay = new DateTime(1900, 1, 1);
           }
           if (!denNgay.HasValue)
           {
               denNgay = new DateTime(9999, 1, 1);
           }
           DebtsCustomer_Dto MyDebtsItem = new DebtsCustomer_Dto();
           if (Customer_ID.ToString().Trim() == "0")
               return MyDebtsItem;
           MyDebtsItem = CBO.FillObject<DebtsCustomer_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_DebtsByCustomer", int.Parse(Customer_ID), tuNgay, denNgay));
           if (MyDebtsItem != null)
           {
               DetailDebts_Dto DetailCustomer = new DetailDebts_Dto();
               List<DetailDebts_Dto> listDetail = new DetailDebts_Dao().DetailDebts_GetByCustomer(MyDebtsItem.Customer_ID);
               #region "Tong cong no cua mot khach hang"
               for (int j = 0; j < listDetail.Count; j++)
               {
                   DetailCustomer.TotalAmount += listDetail[j].TotalAmount;
                   DetailCustomer.TotalPayment += listDetail[j].TotalPayment;
               }
               #endregion
               MyDebtsItem.TotalDebts = DetailCustomer.TotalAmount;
               MyDebtsItem.TotalPayment = DetailCustomer.TotalPayment;
               MyDebtsItem.Debts = MyDebtsItem.TotalDebts - MyDebtsItem.TotalPayment;

           }

           return MyDebtsItem;
       }
       public DebtsProvider_Dto Debts_GetByProvider_ID(int Provider_ID,int ChiNhanhID)
       {
           DebtsProvider_Dto MyDebtsItem = new DebtsProvider_Dto();
           if (Provider_ID == 0)
               return MyDebtsItem;
           MyDebtsItem = CBO.FillObject<DebtsProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_DebtsByProvider", Provider_ID,ChiNhanhID));
           if (MyDebtsItem != null)
           {
               DetailDebts_Dto DetailProvider = new DetailDebts_Dto();
               List<DetailDebts_Dto> listDetail = new DetailDebts_Dao().DetailDebts_GetByProvider(MyDebtsItem.Provider_ID);
               #region "Tong cong no cua mot NCC"
               for (int j = 0; j < listDetail.Count; j++)
               {
                   DetailProvider.TotalAmount += listDetail[j].TotalAmount;
                   DetailProvider.TotalPayment += listDetail[j].TotalPayment;
               }
               #endregion
               MyDebtsItem.TotalDebts = DetailProvider.TotalAmount;
               MyDebtsItem.TotalPayment = DetailProvider.TotalPayment;
               MyDebtsItem.Debts = MyDebtsItem.TotalDebts - MyDebtsItem.TotalPayment;

           }
           return MyDebtsItem;
       }
     
    }
}
