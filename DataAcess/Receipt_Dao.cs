using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Dto;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using Business;

namespace DataAcess
{
    public class Receipt_Dao
    {
        public DataTable Receipt_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_GetAll").Tables[0];

        }
        public List<Receipt_Dto> GetByExportID(int ExportID)
        {
            return CBO.FillCollection<Receipt_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_GetByExportID", ExportID));
        }
        public List<Receipt_Dto> GetByExportID(int ExportID, SqlTransaction Transaction)
        {
            return CBO.FillCollection<Receipt_Dto>((IDataReader)SqlHelper.ExecuteReader(Transaction, "TIENTIEN_QLBH_Receipt_GetByExportID", ExportID));
        }
        public int DeleteByExportID(int ExportID)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "[TIENTIEN_QLBH_Receipt_DeleteByExportID]", ExportID);
        }
        public int DeleteByExportID(int ExportID, SqlTransaction Transaction)
        {
            return SqlHelper.ExecuteNonQuery(Transaction, "[TIENTIEN_QLBH_Receipt_DeleteByExportID]", ExportID);
        }
        public Receipt_Dto Receipt_GetByID(int Receipt_ID)
        {
            return CBO.FillObject<Receipt_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_GetByID", Receipt_ID));
        }
        public List<Receipt_Dto> Receipt_GetByCustomer_ID(int Customer_ID, DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            if (!tuNgay.HasValue)
            {
                tuNgay = new DateTime(1900, 1, 1);
            }
            if (!denNgay.HasValue)
            {
                denNgay = new DateTime(9999, 1, 1);
            }
            return CBO.FillCollection<Receipt_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_GetByCustomer_ID", Customer_ID, tuNgay, denNgay,Config.ChiNhanhID));
        }
        public int Receipt_Insert(Receipt_Dto MyReceipt_Item)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_Insert", MyReceipt_Item.Bill_Number, MyReceipt_Item.Date_Receipt, MyReceipt_Item.Amount, MyReceipt_Item.Notes, MyReceipt_Item.Export_ID, MyReceipt_Item.Customer_ID, MyReceipt_Item.Staff_ID, MyReceipt_Item.Form_Payment, MyReceipt_Item.WarehouseID, MyReceipt_Item.ChiNhanhID, MyReceipt_Item.BankID, MyReceipt_Item.AccountNumber);
        }
        public int Receipt_Insert(Receipt_Dto MyReceipt_Item, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_Receipt_Insert", MyReceipt_Item.Bill_Number, MyReceipt_Item.Date_Receipt, MyReceipt_Item.Amount, MyReceipt_Item.Notes, MyReceipt_Item.Export_ID, MyReceipt_Item.Customer_ID, MyReceipt_Item.Staff_ID, MyReceipt_Item.Form_Payment, MyReceipt_Item.WarehouseID, MyReceipt_Item.ChiNhanhID, MyReceipt_Item.BankID, MyReceipt_Item.AccountNumber);
        }
        public int Receipt_Update(Receipt_Dto MyReceipt_Item, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_Receipt_Update", MyReceipt_Item.Receipt_ID, MyReceipt_Item.Bill_Number, MyReceipt_Item.Date_Receipt, MyReceipt_Item.Amount, MyReceipt_Item.Notes, MyReceipt_Item.Export_ID, MyReceipt_Item.Customer_ID, MyReceipt_Item.Staff_ID, MyReceipt_Item.Form_Payment, MyReceipt_Item.WarehouseID, MyReceipt_Item.IsAccept, MyReceipt_Item.ChiNhanhID, MyReceipt_Item.BankID, MyReceipt_Item.AccountNumber);

        }
        public int Receipt_Update(Receipt_Dto MyReceipt_Item)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_Update", MyReceipt_Item.Receipt_ID, MyReceipt_Item.Bill_Number, MyReceipt_Item.Date_Receipt, MyReceipt_Item.Amount, MyReceipt_Item.Notes, MyReceipt_Item.Export_ID, MyReceipt_Item.Customer_ID, MyReceipt_Item.Staff_ID, MyReceipt_Item.Form_Payment, MyReceipt_Item.WarehouseID, MyReceipt_Item.IsAccept, MyReceipt_Item.ChiNhanhID, MyReceipt_Item.BankID, MyReceipt_Item.AccountNumber);

        }
        public int Receipt_Delete(int Receipt_ID)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_Delete", Receipt_ID);
        }
        public string Receipt_AutoNumber(int ChiNhanhID)
        {
            return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_AutoNumber",ChiNhanhID).ToString();
        }
        public int Receipt_CheckNumber(string Bill_Number, int ChiNhanhID)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_CheckNumber", Bill_Number,ChiNhanhID);
        }
        public decimal Receipt_GetSumByExport_ID(int Export_ID)
        {
            return (decimal)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_GetSumByExport_ID", Export_ID);
        }
        public decimal Receipt_GetSumByCustomer_ID(int Customer_ID)
        {
            return (decimal)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_GetSumByCustomer_ID", Customer_ID);
        }
        public DataTable Receipt_ReportByCustomer(string Customer)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_ReportByCustomer", Customer).Tables[0];
        }
        public DataTable Receipt_ReportByDate(DateTime FromDate, DateTime ToDate, int IsAccept = 3, int UserID = -1, int ChiNhanhID = 0, int HinhThucThanhToanID = 0, int BankID = 0, string AccountNumber = "")
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Receipt_ReportByDate", FromDate, ToDate, IsAccept, UserID, ChiNhanhID, HinhThucThanhToanID, BankID, AccountNumber).Tables[0];
        }

    }
}
