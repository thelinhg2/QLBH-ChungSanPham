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
    public class Import_Dao
    {
        public decimal Import_GiaVon(DateTime FromDate, DateTime ToDate)
        {
            return (decimal)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_GiaVon", FromDate, ToDate);

        }
        public DataTable GetByOptions(DateTime FromDate, DateTime ToDate, int ProductID, int ChiNhanhID)
        {
            return SqlHelper.ExecuteDataset(Services.ConnString, "TIENTIEN_QLBH_DetailImport_GetByOptions", FromDate, ToDate,ProductID, ChiNhanhID).Tables[0];
        }
        public DataTable CostImport(DateTime FromDate, DateTime ToDate, int ChiNhanhID)
        {
            return SqlHelper.ExecuteDataset(Services.ConnString, "TIENTIEN_QLBH_Import_CostImport", FromDate, ToDate, ChiNhanhID).Tables[0];
        }
        public void Import_DaNhapKho(int ImportID, int StaffID)
        {
            string sql = "Select IsImport From TIENTIEN_QLBH_Import Where Import_ID=" + ImportID;
            DataTable tb = SqlHelper.ExecuteDataset(Connection.GetConnectString(), CommandType.Text, sql).Tables[0];
            bool IsDaNhap = (bool)tb.Rows[0]["IsImport"];
            int status = 0;
            if (!IsDaNhap == true)
            {
                status = 1;
            }
            string sql2 = string.Format("Update TIENTIEN_QLBH_Import set IsImport={0},StaffImport={1},DateConfirm=getdate() Where Import_ID={2}", status, StaffID,ImportID);
            SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), CommandType.Text, sql2);

        }
        public DataTable Import_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_GetAll").Tables[0];
        }
        public Import_Dto Import_GetByID(int Import_ID)
        {
            return CBO.FillObject<Import_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_GetByID", Import_ID));

        }
        public List<Import_Dto> Import_GetByProvider_ID(int Customer_ID)
        {
            return CBO.FillCollection<Import_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_GetByProvider_ID", Customer_ID));

        }
        public int Import_Delete(int Import_ID)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_Delete", Import_ID);

        }
        public int Import_Delete(int Import_ID, SqlTransaction MyTransaction)
        {
            return (int)SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_Import_Delete", Import_ID);

        }

        public int Import_Insert(Import_Dto MyImportItem)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_Insert", MyImportItem.Bill_Number, MyImportItem.Date_Import, MyImportItem.Form_Payment, MyImportItem.Date_Payment, MyImportItem.VAT, MyImportItem.Notes, MyImportItem.Provider_ID, MyImportItem.Staff_ID, MyImportItem.WarehouseID,MyImportItem.ChiNhanhID,MyImportItem.Number);

        }
        public int Import_Insert(Import_Dto MyImportItem, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_Import_Insert", MyImportItem.Bill_Number, MyImportItem.Date_Import, MyImportItem.Form_Payment, MyImportItem.Date_Payment, MyImportItem.VAT, MyImportItem.Notes, MyImportItem.Provider_ID, MyImportItem.Staff_ID, MyImportItem.WarehouseID,MyImportItem.ChiNhanhID,MyImportItem.Number);

        }
        public int Import_Update(Import_Dto MyImportItem)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_Update", MyImportItem.Import_ID, MyImportItem.Bill_Number, MyImportItem.Date_Import, MyImportItem.Form_Payment, MyImportItem.Date_Payment, MyImportItem.VAT, MyImportItem.Notes, MyImportItem.Provider_ID, MyImportItem.Staff_ID, MyImportItem.WarehouseID,MyImportItem.ChiNhanhID,MyImportItem.Number);

        }
        public int Import_Update(Import_Dto MyImportItem, SqlTransaction TranSaction)
        {
            return (int)SqlHelper.ExecuteScalar(TranSaction, "TIENTIEN_QLBH_Import_Update", MyImportItem.Import_ID, MyImportItem.Bill_Number, MyImportItem.Date_Import, MyImportItem.Form_Payment, MyImportItem.Date_Payment, MyImportItem.VAT, MyImportItem.Notes, MyImportItem.Provider_ID, MyImportItem.Staff_ID, MyImportItem.WarehouseID,MyImportItem.ChiNhanhID,MyImportItem.Number);

        }
        public string Import_AutoNumber()
        {
            return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_AutoNumber").ToString();
        }
        public int Import_CheckNumber(string Bill_Number)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_CheckNumber", Bill_Number);
        }
        public DataTable Import_GetBillByID(int Import_ID)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_GetBillByID", Import_ID).Tables[0];

        }
        public DataTable Import_ReportByProvider(string Provider)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_ReportByProvider", Provider).Tables[0];

        }
        public DataTable Import_ReportByDate(DateTime FromDate, DateTime ToDate, int Form_Payment,int ChiNhanhID=0,int tinhTrang=2)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_ReportByDate", FromDate, ToDate, Form_Payment,ChiNhanhID,tinhTrang).Tables[0];

        }
        public decimal Import_GetSumImport_ID(int Import_ID)
        {
            decimal TongNoTheoHoaDon = 0;
            decimal TongPhiVanChuyen=0;
            Import_Dto ImportItem = new Import_Dao().Import_GetByID(Import_ID);

            if (ImportItem != null)
            {
                List<DetailImport_Dto> ListDetailExport = new DetailImprot_Dao().DetailImport_GetByImportID(ImportItem.Import_ID);
                if (ListDetailExport.Count > 0)
                {

                    for (int j = 0; j < ListDetailExport.Count; j++)
                    {
                        decimal ThanhTien = 0;
                        decimal CK = 0;
                        ThanhTien = ListDetailExport[j].Price_Import * ListDetailExport[j].Quantity;
                        CK = ThanhTien * ListDetailExport[j].Discount / 100;
                        ThanhTien = ThanhTien - CK;
                        TongPhiVanChuyen += ListDetailExport[j].TransportFee;
                        TongNoTheoHoaDon += ThanhTien;                      

                    }

                    TongNoTheoHoaDon += TongNoTheoHoaDon * (ImportItem.VAT / 100) + TongPhiVanChuyen;
                }
            }

            return TongNoTheoHoaDon;

        }

        public decimal Improt_GetSumByProvider(int Provider_ID)
        {
            decimal TongCongNo = 0;
            List<Import_Dto> listImport = new Import_Dao().Import_GetByProvider_ID(Provider_ID);
            if (listImport.Count > 0)
            {
                for (int i = 0; i < listImport.Count; i++)
                {
                    TongCongNo += new Import_Dao().Import_GetSumImport_ID(listImport[i].Import_ID);
                }
            }
            return TongCongNo;
        }
        public DataTable Import_CashReport(DateTime FormDate, DateTime ToDate, int WarehouseID)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Import_CashReport", FormDate, ToDate, WarehouseID).Tables[0];


        }


    }
}
