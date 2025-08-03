using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using Business;

namespace DataAcess
{
  public  class ReturnWarehouse_Dao
    {
      public DataTable ReturnWarehouse_GiaTriHangBiTraLai(DateTime? tuNgay = null, DateTime? denNgay = null,int chiNhanhID=0)
      {
          if (!tuNgay.HasValue)
          {
              tuNgay = new DateTime(1900, 1, 1);
          }
          if (!denNgay.HasValue)
          {
              denNgay = new DateTime(9999, 1, 1);
          }
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_GiaTriHangBanBiTraLai", tuNgay, denNgay,chiNhanhID).Tables[0];

      }
      public void DaNhapKho(int ReturnWarehouseID, int StaffID)
      {
          string sql = "Select IsImport From TIENTIEN_QLBH_ReturnWarehouse Where ReturnWarehouse_ID=" + ReturnWarehouseID;
          DataTable tb = SqlHelper.ExecuteDataset(Connection.GetConnectString(), CommandType.Text, sql).Tables[0];
          bool IsDaXuat = (bool)tb.Rows[0]["IsImport"];
          int status = 0;
          if (!IsDaXuat == true)
          {
              status = 1;
          }
          string sql2 = string.Format("Update TIENTIEN_QLBH_ReturnWarehouse set IsImport={0},StaffImport={1},DateConfirm=getdate() Where ReturnWarehouse_ID={2}", status, StaffID, ReturnWarehouseID);
          SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), CommandType.Text, sql2);

      }


      public DataTable ReturnWarehouse_GetAll()
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_GetAll").Tables[0];

      }
      public ReturnWarehouse_Dto ReturnWarehouse_GetByID(int ReturnWarehouse_ID)
      {
          return CBO.FillObject<ReturnWarehouse_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_GetByID", ReturnWarehouse_ID));

      }
      public List<ReturnWarehouse_Dto> ReturnWarehouse_GetByCustomer_ID(int Customer_ID)
      {
          return CBO.FillCollection< ReturnWarehouse_Dto >((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_GetByCustomer_ID", Customer_ID));

      }
      public int ReturnWarehouse_Delete( int ReturnWarehouse_ID)
      {
          return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_Delete", ReturnWarehouse_ID);

      }
      public int ReturnWarehouse_Delete(int ReturnWarehouse_ID,SqlTransaction MyTransaction)
      {
          return (int)SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_ReturnWarehouse_Delete", ReturnWarehouse_ID);

      }
      public int ReturnWarehouse_Insert(ReturnWarehouse_Dto MyReturnWarehouseItem)
      {
          return (int) SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_Insert", MyReturnWarehouseItem.Bill_Number, MyReturnWarehouseItem.Date_ReturnWarehouse, MyReturnWarehouseItem.Form_Payment, MyReturnWarehouseItem.Date_Payment, MyReturnWarehouseItem.VAT,  MyReturnWarehouseItem.Notes, MyReturnWarehouseItem.Customer_ID, MyReturnWarehouseItem.Staff_ID,MyReturnWarehouseItem.WarehouseID,MyReturnWarehouseItem.ChiNhanhID );

      }
      public int ReturnWarehouse_Insert(ReturnWarehouse_Dto MyReturnWarehouseItem,SqlTransaction Transaction)
      {
          return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_ReturnWarehouse_Insert", MyReturnWarehouseItem.Bill_Number, MyReturnWarehouseItem.Date_ReturnWarehouse, MyReturnWarehouseItem.Form_Payment, MyReturnWarehouseItem.Date_Payment, MyReturnWarehouseItem.VAT,  MyReturnWarehouseItem.Notes, MyReturnWarehouseItem.Customer_ID, MyReturnWarehouseItem.Staff_ID,MyReturnWarehouseItem.WarehouseID,MyReturnWarehouseItem.ChiNhanhID);

      }
      public int ReturnWarehouse_Update(ReturnWarehouse_Dto MyReturnWarehouseItem)
      {
          return (int) SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_Update", MyReturnWarehouseItem.ReturnWarehouse_ID, MyReturnWarehouseItem.Bill_Number, MyReturnWarehouseItem.Date_ReturnWarehouse, MyReturnWarehouseItem.Form_Payment, MyReturnWarehouseItem.Date_Payment, MyReturnWarehouseItem.VAT, MyReturnWarehouseItem.Notes, MyReturnWarehouseItem.Customer_ID, MyReturnWarehouseItem.Staff_ID,MyReturnWarehouseItem.WarehouseID,MyReturnWarehouseItem.ChiNhanhID);

      }
      public string ReturnWarehouse_AutoNumber()
      {
          return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_AutoNumber").ToString();
      }
      public int ReturnWarehouse_CheckNumber(string Bill_Number)
      {
          return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_CheckNumber", Bill_Number);
      }
      public DataTable ReturnWarehouse_GetBillByID(int ReturnWarehouse_ID)
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_GetBillByID", ReturnWarehouse_ID).Tables[0];

      }
      public DataTable ReturnWarehouse_ReportByCustomer(string Customer)
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_ReportByCustomer", Customer).Tables[0];

      }
      public DataTable ReturnWarehouse_ReportByCustomerID(int CustomerID, DateTime? tuNgay = null, DateTime? denNgay = null)
      {
          if (!tuNgay.HasValue)
          {
              tuNgay = new DateTime(1900, 1, 1);
          }
          if (!denNgay.HasValue)
          {
              denNgay = new DateTime(9999, 1, 1);
          }
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_ReportByCustomerID", CustomerID,tuNgay,denNgay,Config.ChiNhanhID).Tables[0];

      }
      public DataTable ReturnWarehouse_ReportByDate(DateTime FromDate, DateTime ToDate, int Form_Payment, int UserID = -1, int ChiNhanhID = 0, string donViVanChuyenCode = "0", string laiXeCode = "0")
      {
          return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnWarehouse_ReportByDate", FromDate, ToDate, Form_Payment, UserID, ChiNhanhID,donViVanChuyenCode,laiXeCode).Tables[0];

      }
      public decimal ReturnWarehouse_GetSumByReturnWarehouse_ID(int ReturnWarehouse_ID)
      {
          decimal TongNoTheoHoaDon = 0;
          ReturnWarehouse_Dto ReturnWarehoseItem = new ReturnWarehouse_Dao().ReturnWarehouse_GetByID(ReturnWarehouse_ID);
          if (ReturnWarehoseItem != null)
          {
              List<DetailReturnWarehouse_Dto> ListDetailReturnWarehouse = new DetailReturnWarehouse_Dao().DetailReturnWarehouse_GetByReturnWarehouseID(ReturnWarehoseItem.ReturnWarehouse_ID);
              if (ListDetailReturnWarehouse.Count > 0)
              {
                
                  for (int j = 0; j < ListDetailReturnWarehouse.Count; j++)
                  {
                      TongNoTheoHoaDon += ListDetailReturnWarehouse[j].Price_ReturnWarehouse * ListDetailReturnWarehouse[j].Quantity;

                  }

                  TongNoTheoHoaDon += TongNoTheoHoaDon * (ReturnWarehoseItem.VAT / 100);
                                                              
              }
          }
          return TongNoTheoHoaDon;

      }
      public decimal ReturnWarehouse_GetSumByCustomer_ID(int Customer_ID)
      {
          decimal TongTienHangTraLai = 0;
          List<ReturnWarehouse_Dto> listReturnWarehouse = new ReturnWarehouse_Dao().ReturnWarehouse_GetByCustomer_ID(Customer_ID);
          if (listReturnWarehouse.Count > 0)
          {
              for (int i = 0; i < listReturnWarehouse.Count; i++)
              {
                  TongTienHangTraLai += new ReturnWarehouse_Dao().ReturnWarehouse_GetSumByReturnWarehouse_ID(listReturnWarehouse[i].ReturnWarehouse_ID);
              }

          }
          return TongTienHangTraLai;

      }

    }
}
