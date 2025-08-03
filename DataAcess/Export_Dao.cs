using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using Dto;
using Microsoft.ApplicationBlocks.Data;
using Business;
using Newtonsoft.Json.Linq;

namespace DataAcess
{
    public class Export_Dao
    {
        public DataTable Export_DoanhThu(DateTime? tuNgay = null, DateTime? denNgay = null, int ChiNhanhID = 0)
        {
            if (!tuNgay.HasValue)
            {
                tuNgay = new DateTime(1900, 1, 1);
            }
            if (!denNgay.HasValue)
            {
                denNgay = new DateTime(9999, 1, 1);
            }
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_DoanhThu", tuNgay, denNgay, ChiNhanhID).Tables[0];
        }
        public int Execute(string sql)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), CommandType.Text, sql);
        }
      
        public int Export_DaXuatKho(int ExportID, int StaffID)
        {

            DataTable tb = SqlHelper.ExecuteDataset(Connection.GetConnectString(), "spTinNhanZalo", ExportID).Tables[0];
            bool IsDaXuat = (bool)tb.Rows[0]["IsExport"];
            bool IsDaGuiTinNhan = (bool)tb.Rows[0]["IsDaGuiTinNhan"];
            int status = 0;
            if (!IsDaXuat == true)
            {
                status = 1;
                List_Dto objCheck = new List_Dao().List_GetByName("Tự động nhắn tin");
                if (objCheck.Status == true && IsDaGuiTinNhan == false)
                {
                    message obj = new message();
                    obj.phone = Common.ConvertNumberPhone(tb.Rows[0]["NumberPhone"] + "");
                    obj.template_id = tb.Rows[0]["Template"] + "";
                    obj.tracking_id = "tracking_id";
                    obj.template_data.name = tb.Rows[0]["Customer_Name"] + "";
                    obj.template_data.order_code = tb.Rows[0]["Bill_Number"] + "";
                    obj.template_data.status = tb.Rows[0]["Status"] + "";
                    obj.template_data.note = tb.Rows[0]["Note"] + "";
                    obj.template_data.cost = string.Format(Config._FormatNumber_Dynamic, (decimal)tb.Rows[0]["TotalAmount"]);
                    string re= new Config_Dao().SendMessger(obj);
                    JObject objTemp = JObject.Parse(re);
                    if ((int)objTemp["error"] == 0)
                    {
                        IsDaGuiTinNhan = true;
                    }
                  
                }
            }
            string sql2 = string.Format("Update TIENTIEN_QLBH_Export set IsExport={0},StaffExport={1},DateConfirm=getdate(),IsDaGuiTinNhan={2} Where Export_ID={3}", status, StaffID, ((IsDaGuiTinNhan == true) ? 1 : 0), ExportID);
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), CommandType.Text, sql2);

        }
        public int Export_ChuyenDon(int ExportID, int StaffMoveID, int StaffID)
        {
            string sql2 = string.Format("Update TIENTIEN_QLBH_Export set StaffMoveID={0},Staff_ID={1},DateConfirm=getdate() Where Export_ID={2}", StaffMoveID, StaffID, ExportID);
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), CommandType.Text, sql2);

        }
        public DataTable Export_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_GetAll").Tables[0];
        }
        public DataTable Export_ReportByCustomer(string Customer, bool IsLocDichVu = false, int ChiNhanhID = 0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_ReportByCustomer", Customer, ChiNhanhID).Tables[0];

        }
        public int UpdateFiled(string sql, params SqlParameter[] arr)
        {
            return SqlHelper.ExecuteNonQuery(Connection.ConnecString, CommandType.Text, sql, arr);
        }
        public DataTable Export_ReportByCustomerID(int CustomerID, DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            if (!tuNgay.HasValue)
            {
                tuNgay = new DateTime(1900, 1, 1);
            }
            if (!denNgay.HasValue)
            {
                denNgay = new DateTime(9999, 1, 1);
            }
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_ReportByCustomerID", CustomerID, tuNgay, denNgay,Config.ChiNhanhID).Tables[0];
        }

        public DataTable Export_ReportByDate(DateTime FromDate, DateTime ToDate, int Form_Payment = 0, int WarehouseID = 0, bool IsDelete = false, bool IsDeleteByAdmin = false, int ChiNhanhID = 0)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_ReportByDate", FromDate, ToDate, Form_Payment, WarehouseID, IsDelete, IsDeleteByAdmin, ChiNhanhID).Tables[0];
        }
        public DataTable Export_ReportByDate(DateTime FromDate, DateTime ToDate, int Form_Payment = 0, int WarehouseID = 0, int StaffID = -1, bool KhongTinhDoanhSo = false, bool IsDelete = false, bool IsDeleteByAdmin = false, int ChiNhanhID = 0, int IsExport = 3, string donViVanChuyenCode = "0", string laiXeCode = "0")
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_ReportByDate", FromDate, ToDate, Form_Payment, WarehouseID, StaffID, IsDelete, IsDeleteByAdmin, KhongTinhDoanhSo, ChiNhanhID, IsExport, donViVanChuyenCode, laiXeCode).Tables[0];
        }
        public DataTable Export_CustomerCare(int Form_Payment = 0, int WarehouseID = 0, int StaffID = -1, bool IsDelete = false, bool IsDeleteByAdmin = false)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_CustomerCare", Form_Payment, WarehouseID, StaffID, IsDelete, IsDeleteByAdmin).Tables[0];
        }
        public List<Export_Dto> Export_GetByCustomer_ID(int Customer_ID)
        {
            return CBO.FillCollection<Export_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_GetByCustomer_ID", Customer_ID));
        }

        public Export_Dto Export_GetByID(int Export_ID, bool IsDelete = false)
        {
            return CBO.FillObject<Export_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_GetByID", Export_ID, IsDelete));
        }
      
        public DataTable Export_GetBillByID(int Export_ID, bool IsDelete = false)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_GetBillByID", Export_ID, IsDelete).Tables[0];
        }
        public Export_Dto Export_GetByBillID(string BillID)
        {
            return CBO.FillObject<Export_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.ConnecString, CommandType.Text, "Select * From TIENTIEN_QLBH_Export Where Bill_Number='" + BillID + "'"));

        }
        public int Export_Delelte(int Export_ID)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_Delete", Export_ID);
        }

        public int Export_Restore(int Export_ID)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_Restore", Export_ID);
        }

        public int Export_Delelte(int Export_ID, SqlTransaction MyTransaction)
        {
            return SqlHelper.ExecuteNonQuery(MyTransaction, "TIENTIEN_QLBH_Export_Delete", Export_ID);
        }
        public int Export_Insert(Export_Dto MyExportItem)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_Insert", MyExportItem.Bill_Number, MyExportItem.Date_Export, MyExportItem.Form_Payment, MyExportItem.Date_Payment, MyExportItem.Date_Delivery, MyExportItem.VAT, MyExportItem.Notes, MyExportItem.Customer_ID, MyExportItem.Staff_ID, MyExportItem.WarehouseID, MyExportItem.Total, MyExportItem.ChiNhanhID);

        }
        public int Export_Insert(Export_Dto MyExportItem, SqlTransaction Transaction)
        {
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_Export_Insert", MyExportItem.Bill_Number, MyExportItem.Date_Export, MyExportItem.Form_Payment, MyExportItem.Date_Payment, MyExportItem.Date_Delivery, MyExportItem.VAT, MyExportItem.Notes, MyExportItem.Customer_ID, MyExportItem.Staff_ID, MyExportItem.WarehouseID, MyExportItem.Total, MyExportItem.ChiNhanhID);

        }
        public int Export_Update(Export_Dto MyExportItem)
        {
            if (MyExportItem.DateUpdate == Null.NullDate)
            {
                MyExportItem.DateUpdate = DateTime.Now;
            }
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_Update", MyExportItem.Export_ID, MyExportItem.Bill_Number, MyExportItem.Date_Export, MyExportItem.Form_Payment, MyExportItem.Date_Payment, MyExportItem.Date_Delivery, MyExportItem.VAT, MyExportItem.Notes, MyExportItem.Customer_ID, MyExportItem.Staff_ID, MyExportItem.WarehouseID, MyExportItem.IsDeleteByAdmin, MyExportItem.DateUpdate, MyExportItem.Total, MyExportItem.ChiNhanhID);
        }
        public int Export_Update(Export_Dto MyExportItem, SqlTransaction Transaction)
        {
            if (MyExportItem.DateUpdate == Null.NullDate)
            {
                MyExportItem.DateUpdate = DateTime.Now;
            }
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_Export_Update", MyExportItem.Export_ID, MyExportItem.Bill_Number, MyExportItem.Date_Export, MyExportItem.Form_Payment, MyExportItem.Date_Payment, MyExportItem.Date_Delivery, MyExportItem.VAT, MyExportItem.Notes, MyExportItem.Customer_ID, MyExportItem.Staff_ID, MyExportItem.WarehouseID, MyExportItem.IsDeleteByAdmin, MyExportItem.DateUpdate, MyExportItem.Total, MyExportItem.ChiNhanhID);

        }
        public string Export_AutoNumber(int ChiNhanhID)
        {
            return SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_AutoNumber", ChiNhanhID).ToString();
        }
        public int Export_CheckNumber(string Bill_Number, int ChiNhanhID)
        {
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_CheckNumber", Bill_Number, ChiNhanhID);
        }

        public DataTable Export_CashReport(DateTime FormDate, DateTime ToDate, int WarehouseID)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_Export_CashReport", FormDate, ToDate, WarehouseID).Tables[0];

        }

    }
}
