using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Dto;
using Microsoft.ApplicationBlocks.Data;
using Business;

namespace DataAcess
{
    public class ReturnPayment_Dao
    {
        public DataTable ReturnPayment_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_GetAll").Tables[0];

        }
        public void DaXacNhan(int ID, int StaffID)
        {
            string sql = "Select IsAccept From TIENTIEN_QLBH_ReturnPayment Where ReturnPayment_ID=" + ID;
            DataTable tb = SqlHelper.ExecuteDataset(Connection.GetConnectString(), CommandType.Text, sql).Tables[0];
            bool IsAccept = (bool)tb.Rows[0]["IsAccept"];
            int status = 0;
            if (!IsAccept == true)
            {
                status = 1;
            }
            string sql2 = string.Format("Update TIENTIEN_QLBH_ReturnPayment set IsAccept={0},StaffAccept={1},DateConfirm=getdate() Where ReturnPayment_ID={2}", status, StaffID, ID);
            SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), CommandType.Text, sql2);

        }
        public List<ReturnPayment_Dto> ReturnPayment_GetByCustomer_ID(int Customer_ID, DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            if (!tuNgay.HasValue)
            {
                tuNgay = new DateTime(1900, 1, 1);
            }
            if (!denNgay.HasValue)
            {
                denNgay = new DateTime(9999, 1, 1);
            }
            return CBO.FillCollection<ReturnPayment_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_GetByCustomer_ID", Customer_ID, tuNgay, denNgay,Config.ChiNhanhID));
        }
        public ReturnPayment_Dto ReturnPayment_GetByID(int ReturnPayment_ID)
        {
            return CBO.FillObject<ReturnPayment_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_GetByID", ReturnPayment_ID));

        }
        public int ReturnPayment_Insert(ReturnPayment_Dto MyReturnPayment_Item)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_Insert", MyReturnPayment_Item.Bill_Number, MyReturnPayment_Item.Date_ReturnPayment, MyReturnPayment_Item.Amount, MyReturnPayment_Item.Notes, MyReturnPayment_Item.ReturnWarehouse_ID, MyReturnPayment_Item.Customer_ID, MyReturnPayment_Item.Staff_ID, MyReturnPayment_Item.WarehouseID, MyReturnPayment_Item.ChiNhanhID, MyReturnPayment_Item.BankID, MyReturnPayment_Item.AccountNumber,MyReturnPayment_Item.FormPaymentID);
        }
        public int ReturnPayment_Insert(ReturnPayment_Dto MyReturnPayment_Item, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_ReturnPayment_Insert", MyReturnPayment_Item.Bill_Number, MyReturnPayment_Item.Date_ReturnPayment, MyReturnPayment_Item.Amount, MyReturnPayment_Item.Notes, MyReturnPayment_Item.ReturnWarehouse_ID, MyReturnPayment_Item.Customer_ID, MyReturnPayment_Item.Staff_ID, MyReturnPayment_Item.WarehouseID, MyReturnPayment_Item.ChiNhanhID, MyReturnPayment_Item.BankID, MyReturnPayment_Item.AccountNumber,MyReturnPayment_Item.FormPaymentID);
        }
        public int ReturnPayment_Update(ReturnPayment_Dto MyReturnPayment_Item, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_ReturnPayment_Update", MyReturnPayment_Item.ReturnPayment_ID, MyReturnPayment_Item.Bill_Number, MyReturnPayment_Item.Date_ReturnPayment, MyReturnPayment_Item.Amount, MyReturnPayment_Item.Notes, MyReturnPayment_Item.ReturnWarehouse_ID, MyReturnPayment_Item.Customer_ID, MyReturnPayment_Item.Staff_ID, MyReturnPayment_Item.WarehouseID, MyReturnPayment_Item.ChiNhanhID, MyReturnPayment_Item.BankID, MyReturnPayment_Item.AccountNumber,MyReturnPayment_Item.FormPaymentID);

        }
        public int ReturnPayment_Update(ReturnPayment_Dto MyReturnPayment_Item)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_Update", MyReturnPayment_Item.ReturnPayment_ID, MyReturnPayment_Item.Bill_Number, MyReturnPayment_Item.Date_ReturnPayment, MyReturnPayment_Item.Amount, MyReturnPayment_Item.Notes, MyReturnPayment_Item.ReturnWarehouse_ID, MyReturnPayment_Item.Customer_ID, MyReturnPayment_Item.Staff_ID, MyReturnPayment_Item.WarehouseID, MyReturnPayment_Item.ChiNhanhID, MyReturnPayment_Item.BankID, MyReturnPayment_Item.AccountNumber,MyReturnPayment_Item.FormPaymentID);

        }
        public int ReturnPayment_Delete(int ReturnPayment_ID)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_Delete", ReturnPayment_ID);
        }
        public string ReturnPayment_AutoNumber()
        {
            return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_AutoNumber").ToString();
        }
        public int ReturnPayment_CheckNumber(string Bill_Number)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_CheckNumber", Bill_Number);
        }
        public decimal ReturnPayment_GetSumByReturnWarehouse_ID(int Export_ID)
        {
            return (decimal)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_GetSumByExport_ID", Export_ID);

        }
        public decimal ReturnPayment_GetSumByCustomer_ID(int Customer_ID)
        {
            return (decimal)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_GetSumByCustomer_ID", Customer_ID);
        }

        public DataTable ReturnPayment_ReportByCustomer(string CustomerName)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_ReportByCustomer", CustomerName).Tables[0];
        }
        public DataTable ReturnPayment_ReportByDate(DateTime FromDate, DateTime ToDate, int UserID = -1, int ChiNhanhID = 0, int BankID = 0, string AccountNumber = "", int FormPaymentID = 0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_ReturnPayment_ReportByDate", FromDate, ToDate, UserID, ChiNhanhID, BankID, AccountNumber, FormPaymentID).Tables[0];
        }

    }
}
