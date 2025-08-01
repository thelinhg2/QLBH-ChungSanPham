using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

namespace DataAcess
{
  public  class ReturnProvider_Dao
    {
      public DataTable ReturnProvider_GetAll()
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_GetAll").Tables[0];

      }
      public ReturnProvider_Dto ReturnProvider_GetByID(int ReturnProvider_ID)
      {
          return CBO.FillObject<ReturnProvider_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_GetByID", ReturnProvider_ID));

      }
      public List<ReturnProvider_Dto> ReturnProvider_GetByProvider_ID(int Provider_ID)
      {
          return CBO.FillCollection< ReturnProvider_Dto >((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_GetByProvider_ID", Provider_ID));

      }
      public int ReturnProvider_Delete( int ReturnProvider_ID)
      {
          return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_Delete", ReturnProvider_ID);

      }
      public int ReturnProvider_Delete(int ReturnProvider_ID,SqlTransaction MyTransaction)
      {
          return (int)SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_ReturnProvider_Delete", ReturnProvider_ID);

      }
      public int ReturnProvider_Insert(ReturnProvider_Dto MyItem)
      {
          if (MyItem.DateUpdate == Null.NullDate)
          {
              MyItem.DateUpdate = DateTime.Now;
          }
          return (int) SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_Insert",MyItem.Bill_Number,MyItem.Date_ReturnProvider,MyItem.Form_Payment,MyItem.Date_Payment,MyItem.VAT,MyItem.Notes,MyItem.Provider_ID,MyItem.Staff_ID,MyItem.WarehouseID,MyItem.ChiNhanhID);

      }
      public int ReturnProvider_Insert(ReturnProvider_Dto MyItem, SqlTransaction Transaction)
      {
          if (MyItem.DateUpdate == Null.NullDate)
          {
              MyItem.DateUpdate = DateTime.Now;
          }
          return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_ReturnProvider_Insert", MyItem.Bill_Number, MyItem.Date_ReturnProvider, MyItem.Form_Payment, MyItem.Date_Payment, MyItem.VAT, MyItem.Notes, MyItem.Provider_ID, MyItem.Staff_ID, MyItem.WarehouseID,MyItem.ChiNhanhID);

      }
      public int ReturnProvider_Update(ReturnProvider_Dto MyReturnProviderItem)
      {
          if (MyReturnProviderItem.DateUpdate == Null.NullDate)
          {
              MyReturnProviderItem.DateUpdate = DateTime.Now;
          }
          return (int) SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_Update", MyReturnProviderItem.ReturnProvider_ID, MyReturnProviderItem.Bill_Number, MyReturnProviderItem.Date_ReturnProvider, MyReturnProviderItem.Form_Payment, MyReturnProviderItem.Date_Payment, MyReturnProviderItem.VAT, MyReturnProviderItem.Notes, MyReturnProviderItem.Provider_ID, MyReturnProviderItem.Staff_ID,MyReturnProviderItem.WarehouseID,MyReturnProviderItem.DateUpdate,MyReturnProviderItem.ChiNhanhID);

      }
      public string ReturnProvider_AutoNumber()
      {
          return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_AutoNumber").ToString();
      }
      public int ReturnProvider_CheckNumber(string Bill_Number)
      {
          return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_CheckNumber", Bill_Number);
      }
      public DataTable ReturnProvider_GetBillByID(int ReturnProvider_ID)
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_GetBillByID", ReturnProvider_ID).Tables[0];

      }
      public DataTable ReturnProvider_ReportByProvider(string Provider)
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_ReportByProvider", Provider).Tables[0];

      }
      public DataTable ReturnProvider_ReportByProviderID(int ProviderID)
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_ReportByProviderID", ProviderID).Tables[0];

      }
      public DataTable ReturnProvider_ReportByDate(DateTime FromDate, DateTime ToDate, int Form_Payment, int ChiNhanhID=0)
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnProvider_ReportByDate", FromDate, ToDate, Form_Payment,ChiNhanhID).Tables[0];

      }
      public decimal ReturnProvider_GetSumByReturnProvider_ID(int ReturnProvider_ID)
      {
          decimal TongNoTheoHoaDon = 0;
          ReturnProvider_Dto ReturnWarehoseItem = new ReturnProvider_Dao().ReturnProvider_GetByID(ReturnProvider_ID);
          if (ReturnWarehoseItem != null)
          {
              List<DetailReturnProvider_Dto> ListDetailReturnProvider = new DetailReturnProvider_Dao().DetailReturnProvider_GetByReturnProviderID(ReturnWarehoseItem.ReturnProvider_ID);
              if (ListDetailReturnProvider.Count > 0)
              {
                
                  for (int j = 0; j < ListDetailReturnProvider.Count; j++)
                  {
                      TongNoTheoHoaDon += ListDetailReturnProvider[j].Price_ReturnProvider * ListDetailReturnProvider[j].Quantity;

                  }

                  TongNoTheoHoaDon += TongNoTheoHoaDon * (ReturnWarehoseItem.VAT / 100);
                                                              
              }
          }
          return TongNoTheoHoaDon;

      }
      public decimal ReturnProvider_GetSumByProvider_ID(int Provider_ID)
      {
          decimal TongTienHangTraLai = 0;
          List<ReturnProvider_Dto> listReturnProvider = new ReturnProvider_Dao().ReturnProvider_GetByProvider_ID(Provider_ID);
          if (listReturnProvider.Count > 0)
          {
              for (int i = 0; i < listReturnProvider.Count; i++)
              {
                  TongTienHangTraLai += new ReturnProvider_Dao().ReturnProvider_GetSumByReturnProvider_ID(listReturnProvider[i].ReturnProvider_ID);
              }

          }
          return TongTienHangTraLai;

      }

    }
}
