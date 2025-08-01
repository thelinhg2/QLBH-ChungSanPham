using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using System.Data;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
    public class SynthesisReport_Dao
    {
        public DataTable InventoryByLot(int ProductID, int ChiNhanhID)
        {
            return SqlHelper.ExecuteDataset(Services.ConnString, "TIENTIEN_QLBH_LotNumber_GetByProductID", ProductID, ChiNhanhID).Tables[0];
        }
        public List<SynthesisReport_Dto> SynthesisReport(int GroupID, int ProductID, DateTime FromDate, DateTime ToDate, DateTime DateBegin
            , int WarehouseID, int CustomerID = 0, bool IsServices = false, int ChiNhanhID = 0, bool chkTonkhoThuc = false
            , string Barcode = "", bool IsPhatSinhTrongKy = false)
        {
            using (System.Data.SqlClient.SqlCommand myCommand = new System.Data.SqlClient.SqlCommand())
            {
                int status = 3;
                if (IsServices == true)
                {
                    status = 0;
                }
                List<SynthesisReport_Dto> mylst = new List<SynthesisReport_Dto>();
                myCommand.CommandText = "TIENTIEN_QLBH_SynthesisReport";
                myCommand.Connection = new System.Data.SqlClient.SqlConnection(Connection.ConnecString);
                myCommand.Connection.Open();
                myCommand.CommandType = CommandType.StoredProcedure;
                myCommand.CommandTimeout = 1000;
                System.Data.SqlClient.SqlParameter Pramers = new System.Data.SqlClient.SqlParameter();
                myCommand.Parameters.Add("@Group_ID", SqlDbType.Int).Value = GroupID;
                myCommand.Parameters.Add("@Product_ID", SqlDbType.Int).Value = ProductID;
                myCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = FromDate;
                myCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = ToDate;
                myCommand.Parameters.Add("@DateBegin", SqlDbType.DateTime).Value = DateBegin;
                myCommand.Parameters.Add("@warehouse_ID", SqlDbType.Int).Value = WarehouseID;
                myCommand.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                myCommand.Parameters.Add("@IsServices", SqlDbType.Int).Value = status;
                myCommand.Parameters.Add("@ChiNhanhID", SqlDbType.Int).Value = ChiNhanhID;
                myCommand.Parameters.Add("@IsTonKhoThuc", SqlDbType.Bit).Value = chkTonkhoThuc;
                myCommand.Parameters.Add("@Barcode", SqlDbType.NVarChar).Value = Barcode;
                myCommand.Parameters.Add("@IsPhatSinhTrongKy", SqlDbType.Bit).Value = IsPhatSinhTrongKy;
                mylst = CBO.FillCollection<SynthesisReport_Dto>((IDataReader)myCommand.ExecuteReader());
                myCommand.Connection.Close();
                myCommand.Dispose();
                return mylst;
            }

        }
        public DataTable GetInventory(int ProductID,int WarehouseID)
        {

            return SqlHelper.ExecuteDataset(Connection.GetConnectString(), "TIENTIEN_QLBH_InventoryByProductID", ProductID, WarehouseID).Tables[0];
        }
        public List<SynthesisReport_Dto> NhapXuatTon(int GroupID, int ProductID, DateTime FromDate, DateTime ToDate, DateTime DateBegin, int WarehouseID, int CustomerID = 0, bool IsServices = false, int ChiNhanhID = 0, bool chkTonkhoThuc = false, string Barcode = "")
        {
            using (System.Data.SqlClient.SqlCommand myCommand = new System.Data.SqlClient.SqlCommand())
            {
                int status = 3;
                if (IsServices == true)
                {
                    status = 0;
                }
                List<SynthesisReport_Dto> mylst = new List<SynthesisReport_Dto>();
                myCommand.CommandText = "TIENTIEN_QLBH_NhapXuatTon";
                myCommand.Connection = new System.Data.SqlClient.SqlConnection(Connection.ConnecString);
                myCommand.Connection.Open();
                myCommand.CommandType = CommandType.StoredProcedure;
                myCommand.CommandTimeout = 1000;
                System.Data.SqlClient.SqlParameter Pramers = new System.Data.SqlClient.SqlParameter();
                myCommand.Parameters.Add("@Group_ID", SqlDbType.Int).Value = GroupID;
                myCommand.Parameters.Add("@Product_ID", SqlDbType.Int).Value = ProductID;
                myCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = FromDate;
                myCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = ToDate;
                myCommand.Parameters.Add("@DateBegin", SqlDbType.DateTime).Value = DateBegin;
                myCommand.Parameters.Add("@warehouse_ID", SqlDbType.Int).Value = WarehouseID;
                myCommand.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                myCommand.Parameters.Add("@IsServices", SqlDbType.Int).Value = status;
                myCommand.Parameters.Add("@ChiNhanhID", SqlDbType.Int).Value = ChiNhanhID;
                myCommand.Parameters.Add("@IsTonKhoThuc", SqlDbType.Bit).Value = chkTonkhoThuc;
                myCommand.Parameters.Add("@Barcode", SqlDbType.NVarChar).Value = Barcode;
                mylst = CBO.FillCollection<SynthesisReport_Dto>((IDataReader)myCommand.ExecuteReader());
                myCommand.Connection.Close();
                myCommand.Dispose();
                return mylst;
            }

        }

        public SynthesisReport_Dto TotalProductExport(DateTime FromDate, DateTime ToDate, int Warehouse_ID = 0, int Product_ID = 0, int CustomerID = 0)
        {
            SynthesisReport_Dto SynthesisReportItem = new SynthesisReport_Dto();
            DataTable MyTb = new DetailExport_Dao().DetailExport_Report(FromDate, ToDate, Warehouse_ID, Product_ID, CustomerID);
            if (MyTb.Rows.Count > 0)
            {
                decimal TongXuat = 0;
                decimal TongTienXuat = 0;
                decimal TongTienCK = 0;
                for (int i = 0; i < MyTb.Rows.Count; i++)
                {
                    decimal SoLuong = 0;
                    decimal ThanhTien = 0;
                    decimal DonGia = 0;
                    decimal VAT = 0;
                    decimal CK = 0;
                    decimal TienChietKhau = 0;
                    decimal.TryParse(MyTb.Rows[i]["Quantity"].ToString(), out SoLuong);
                    decimal.TryParse(MyTb.Rows[i]["Price_Export"].ToString(), out DonGia);
                    decimal.TryParse(MyTb.Rows[i]["Discount"].ToString(), out CK);
                    TongXuat += SoLuong;
                    ThanhTien = SoLuong * DonGia;
                    TienChietKhau = ThanhTien * CK / 100;
                    ThanhTien = ThanhTien - TienChietKhau;
                    Export_Dto MyExport = new Export_Dao().Export_GetByID(int.Parse(MyTb.Rows[i]["Export_ID"].ToString()));
                    if (MyExport != null)
                    {
                        ThanhTien = ThanhTien + (ThanhTien * MyExport.VAT / 100);
                    }
                    TongTienXuat += ThanhTien;
                    SynthesisReportItem.TotalExport = TongXuat;
                    SynthesisReportItem.TotalMoneyExport = TongTienXuat;
                }
            }
            return SynthesisReportItem;

        }
        public SynthesisReport_Dto TotalProductImport(DateTime FromDate, DateTime ToDate, int Warehouse_ID = 0, int Product_ID = 0, int ProviderID = 0)
        {
            SynthesisReport_Dto SynthesisReportItem = new SynthesisReport_Dto();
            DataTable MyTb = new DetailImprot_Dao().DetailImport_Report(FromDate, ToDate, Warehouse_ID, Product_ID);
            if (MyTb.Rows.Count > 0)
            {
                decimal TongNhap = 0;
                decimal TongTienNhap = 0;
                for (int i = 0; i < MyTb.Rows.Count; i++)
                {
                    decimal SoLuong = 0;
                    decimal ThanhTien = 0;
                    decimal DonGia = 0;
                    decimal VAT = 0;
                    decimal.TryParse(MyTb.Rows[i]["Quantity"].ToString(), out SoLuong);
                    decimal.TryParse(MyTb.Rows[i]["Price_Import"].ToString(), out DonGia);
                    TongNhap += SoLuong;
                    ThanhTien = SoLuong * DonGia;
                    Import_Dto MyImport = new Import_Dao().Import_GetByID(int.Parse(MyTb.Rows[i]["Import_ID"].ToString()));
                    if (MyImport != null)
                    {
                        ThanhTien = ThanhTien + (ThanhTien * MyImport.VAT / 100);
                    }
                    TongTienNhap += ThanhTien;
                    SynthesisReportItem.TotalImport = TongNhap;
                    SynthesisReportItem.TotalMoneyImport = TongTienNhap;
                }
            }
            return SynthesisReportItem;

        }
        public DataTable DetailProdutImport(DateTime FromDate, DateTime ToDate, int Warehouse_ID, int Product_ID, bool IsTonKhoThuc = false)
        {
            return new DetailImprot_Dao().DetailImport_Report(FromDate, ToDate, Warehouse_ID, Product_ID, IsTonKhoThuc);
        }
        public DataTable DetailProdutExport(DateTime FromDate, DateTime ToDate, int Warehouse_ID, int Product_ID, int Customer_ID = 0, bool IsTonKhoThuc = false)
        {
            return new DetailExport_Dao().DetailExport_Report(FromDate, ToDate, Warehouse_ID, Product_ID, Customer_ID, IsTonKhoThuc);
        }
        public SynthesisReport_Dto TotalProductReturnWarehouse(DateTime FromDate, DateTime ToDate, int Warehouse_ID = 0, int Product_ID = 0, int Customer_ID = 0)
        {
            SynthesisReport_Dto SynthesisReportItem = new SynthesisReport_Dto();
            DataTable MyTb = new DetailReturnWarehouse_Dao().DetailReturnWarehouse_Report(FromDate, ToDate, Warehouse_ID, Product_ID, Customer_ID);
            if (MyTb.Rows.Count > 0)
            {
                decimal TongTra = 0;
                decimal TongTienTra = 0;
                for (int i = 0; i < MyTb.Rows.Count; i++)
                {
                    decimal SoLuong = 0;
                    decimal ThanhTien = 0;
                    decimal DonGia = 0;
                    decimal VAT = 0;
                    decimal.TryParse(MyTb.Rows[i]["Quantity"].ToString(), out SoLuong);
                    decimal.TryParse(MyTb.Rows[i]["Price_ReturnWarehouse"].ToString(), out DonGia);
                    TongTra += SoLuong;
                    ThanhTien = SoLuong * DonGia;
                    ReturnWarehouse_Dto MyReturnWarehouse = new ReturnWarehouse_Dao().ReturnWarehouse_GetByID(int.Parse(MyTb.Rows[i]["ReturnWarehouse_ID"].ToString()));
                    if (MyReturnWarehouse != null)
                    {
                        ThanhTien = ThanhTien + (ThanhTien * MyReturnWarehouse.VAT / 100);
                    }
                    TongTienTra += ThanhTien;
                    SynthesisReportItem.TotalReturnWarehouse = TongTra;
                    SynthesisReportItem.TotalMoneyReturnWarehouse = TongTienTra;
                }
            }
            return SynthesisReportItem;

        }
        public SynthesisReport_Dto TotalSynthesisReport(List<SynthesisReport_Dto> listSynthesisReport)
        {
            SynthesisReport_Dto MySynthesisReport = new SynthesisReport_Dto();
            for (int i = 0; i < listSynthesisReport.Count; i++)
            {
                MySynthesisReport.TotalMoneyExport += listSynthesisReport[i].TotalMoneyExport;
                MySynthesisReport.TotalMoneyImport += listSynthesisReport[i].TotalMoneyImport;
                MySynthesisReport.TotalMoneyReturnWarehouse += listSynthesisReport[i].TotalMoneyReturnWarehouse;
            }
            return MySynthesisReport;
        }
        public SynthesisReport_Dto TotalInventoriesBegin(DateTime FromDate, DateTime ToDate, DateTime DateBegin, int WarehouseID = 0, int ProductID = 0)
        {
            SynthesisReport_Dto InventoriesItem = new SynthesisReport_Dto();
            SynthesisReport_Dto MyInventoriesItemegin = new SynthesisReport_Dto();
            // tinh toan xuat
            SynthesisReport_Dto SynthesisReport_Export = TotalProductExport(FromDate, ToDate, WarehouseID, ProductID);
            InventoriesItem.TotalExport = SynthesisReport_Export.TotalExport;
            //InventoriesItemBegin.TotalMoneyExport = SynthesisReport_Export.TotalMoneyExport;
            // tong nhap
            SynthesisReport_Dto SynthesisReport_Import = TotalProductImport(FromDate, ToDate, WarehouseID, ProductID);
            InventoriesItem.TotalImport = SynthesisReport_Import.TotalImport;
            //InventoriesItemBegin.TotalMoneyImport = SynthesisReport_Import.TotalMoneyImport;
            //tong tien hang tra lai
            SynthesisReport_Dto SynthesisReport_ReturnWarehouse = TotalProductReturnWarehouse(FromDate, ToDate, WarehouseID, ProductID);
            InventoriesItem.TotalReturnWarehouse = SynthesisReport_ReturnWarehouse.TotalReturnWarehouse;

            //InventoriesItemBegin.TotalMoneyReturnWarehouse = SynthesisReport_ReturnWarehouse.TotalMoneyReturnWarehouse;
            List<InventoriesBegin_Dto> ListInventoriesBegin = new InventoriesBegin_Dao().InventoriesBegin_ReportByDatetime(FromDate, DateBegin, WarehouseID, ProductID);
            //So du dau ky
            for (int i = 0; i < ListInventoriesBegin.Count; i++)
            {
                InventoriesItem.TotalInventoriesBegin += ListInventoriesBegin[i].Quantity;
            }

            MyInventoriesItemegin.TotalInventoriesBegin = InventoriesItem.TotalInventoriesBegin + InventoriesItem.TotalImport + InventoriesItem.TotalReturnWarehouse - InventoriesItem.TotalExport;

            return MyInventoriesItemegin;
        }
        public decimal TongThu(DateTime ToDate, DateTime FromDate)
        {
            decimal TongTienThu = 0;
            DataTable Tongthu = new Receipt_Dao().Receipt_ReportByDate(ToDate, FromDate);
            for (int i = 0; i < Tongthu.Rows.Count; i++)
            {
                decimal TongXuat = 0;
                decimal.TryParse(Tongthu.Rows[i]["Amount"].ToString(), out TongXuat);
                TongTienThu += TongXuat;
            }
            return TongTienThu;

        }
        public decimal TongChi(DateTime ToDate, DateTime FromDate)
        {
            decimal TongTienMuaHang = 0;
            DataTable MuaHang = new PaymentBill_Dao().PaymentBill_ReportByDate(ToDate, FromDate);
            for (int i = 0; i < MuaHang.Rows.Count; i++)
            {
                decimal TienMuaHang = 0;
                decimal.TryParse(MuaHang.Rows[i]["Amount"].ToString(), out TienMuaHang);
                TongTienMuaHang += TienMuaHang;
            }
            decimal TongTienTraHang = 0;
            DataTable TraHang = new ReturnPayment_Dao().ReturnPayment_ReportByDate(ToDate, FromDate);
            for (int i = 0; i < TraHang.Rows.Count; i++)
            {
                decimal TienTraHang = 0;
                decimal.TryParse(TraHang.Rows[i]["Amount"].ToString(), out TienTraHang);
                TongTienTraHang += TienTraHang;
            }

            return TongTienMuaHang + TongTienTraHang;

        }

    }
}
