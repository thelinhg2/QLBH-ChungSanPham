using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Dto;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
    public class DetailExport_Dao
    {
        public List<DetailExport_Dto> DetailExport_GetByOptions(int chiNhanhID, DateTime? tuNgay, DateTime? denNgay)
        {
            if (!tuNgay.HasValue)
            {
                tuNgay = new DateTime(1900, 1, 1);
            }
            if (!denNgay.HasValue)
            {
                denNgay = new DateTime(9999, 1, 1);
            }
            return CBO.FillCollection<DetailExport_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_GetByOptions", tuNgay, denNgay, chiNhanhID));

        }
        public DataTable DetailExport_GetAll()
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_GetAll").Tables[0];

        }
        public DetailExport_Dto DetailExport_GetByID(int DetailExport_ID)
        {
            return CBO.FillObject<DetailExport_Dto>((IDataReader)SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_GetByID"));

        }
        public List<DetailExport_Dto> DetailExport_GetByExportID(int Export_ID)
        {
            return CBO.FillCollection<DetailExport_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_GetByExportID", Export_ID));

        }
        public List<DetailExport_Dto> DetailExport_GetByCustomerID(int CustomerID, DateTime? tuNgay, DateTime? denNgay)
        {
            if (!tuNgay.HasValue)
            {
                tuNgay = new DateTime(1900, 1, 1);
            }
            if (!denNgay.HasValue)
            {
                denNgay = new DateTime(9999, 1, 1);
            }
            return CBO.FillCollection<DetailExport_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_GetByCustomerID", CustomerID, tuNgay, denNgay));

        }

        public List<DetailExport_Dto> DetailExport_GetByExportID(int Export_ID, SqlTransaction MyTransaction)
        {
            return CBO.FillCollection<DetailExport_Dto>((IDataReader)SqlHelper.ExecuteReader(MyTransaction, "TIENTIEN_QLBH_DetailExport_GetByExportID", Export_ID));

        }
        public DataTable DetailExport_Print(int DetailExport_ID)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_GetByID", DetailExport_ID).Tables[0];

        }
        public int DetailExport_Insert(DetailExport_Dto MyDetailExportItem)
        {
            if (MyDetailExportItem.UnitExChange == 0)
            {
                MyDetailExportItem.UnitExChange = 1;
            }
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_Insert", MyDetailExportItem.Product_ID, MyDetailExportItem.Export_ID, MyDetailExportItem.Warehouse_ID, MyDetailExportItem.Quantity, MyDetailExportItem.Price_Export, MyDetailExportItem.Discount, MyDetailExportItem.Notes, MyDetailExportItem.Unit, MyDetailExportItem.UnitExChange, MyDetailExportItem.Recipe,MyDetailExportItem.Loss,MyDetailExportItem.Category);

        }
        public int DetailExport_Insert(DetailExport_Dto MyDetailExportItem, SqlTransaction Transaction)
        {
            if (MyDetailExportItem.UnitExChange == 0)
            {
                MyDetailExportItem.UnitExChange = 1;
            }

            if (MyDetailExportItem.Loss == 0)
            {
                MyDetailExportItem.Loss = 1;
            }
            return (int)SqlHelper.ExecuteScalar(Transaction, "TIENTIEN_QLBH_DetailExport_Insert", MyDetailExportItem.Product_ID, MyDetailExportItem.Export_ID, MyDetailExportItem.Warehouse_ID, MyDetailExportItem.Quantity, MyDetailExportItem.Price_Export, MyDetailExportItem.Discount, MyDetailExportItem.Notes, MyDetailExportItem.Unit, MyDetailExportItem.UnitExChange, MyDetailExportItem.Recipe,MyDetailExportItem.Loss,MyDetailExportItem.Category);

        }        

        public int DetailExport_Update(DetailExport_Dto MyDetailExportItem)
        {
            if (MyDetailExportItem.UnitExChange == 0)
            {
                MyDetailExportItem.UnitExChange = 1;
            }
            return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_Update", MyDetailExportItem.Detail_Export_ID, MyDetailExportItem.Product_ID, MyDetailExportItem.Export_ID, MyDetailExportItem.Warehouse_ID, MyDetailExportItem.Quantity, MyDetailExportItem.Price_Export, MyDetailExportItem.Discount, MyDetailExportItem.Notes, MyDetailExportItem.Unit, MyDetailExportItem.UnitExChange, MyDetailExportItem.Recipe);
        }
        public DataTable DetailExport_Report(DateTime ToDate, DateTime FromDate, int Warehouse_ID, int Product_ID, int CustomerID = 0, bool IsTonKhoThuc = false)
        {
            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_Report", ToDate, FromDate, Warehouse_ID, Product_ID, CustomerID, IsTonKhoThuc).Tables[0];
        }
        public int DetailExport_Delete(int Export_ID)
        {
            return SqlHelper.ExecuteNonQuery(Connection.GetConnectString(), "TIENTIEN_QLBH_DetailExport_Delete", Export_ID);
        }
        public int DetailExport_Delete(int DetailExport_ID, SqlTransaction Transaction)
        {
            return SqlHelper.ExecuteNonQuery(Transaction, "TIENTIEN_QLBH_DetailExport_Delete", DetailExport_ID);
        }

    }
}
