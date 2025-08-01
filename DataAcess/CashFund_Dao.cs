using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Dto;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
    public class CashFund_Dao
    {
        public List<BaoCaoQuyTienMat> BaoCaoQuyTienMat(DateTime FromDate, DateTime ToDate,int FormPaymentID=0, string AccountNumber="")
        {
            BaoCaoQuyTienMat objDauKy = new Dto.BaoCaoQuyTienMat();
            objDauKy.DienGiai = "Đầu kỳ";
            #region Đầu kỳ
            //Thu tien ban hang
            DateTime BeginDate = FromDate.AddMinutes(-1);
            DataTable tbThuTienBanHang1 = new Receipt_Dao().Receipt_ReportByDate(new DateTime(1900, 1, 1), BeginDate,3,-1,Business.Config.ChiNhanhID,FormPaymentID,0,AccountNumber);
            if (tbThuTienBanHang1 != null && tbThuTienBanHang1.Rows.Count > 0)
            {
                foreach (DataRow row in tbThuTienBanHang1.Rows)
                {
                    objDauKy.Thu += (decimal)row["Amount"];
                }
            }
            //chi tien mua hang
            DataTable tbChiTienMuaHang1 = new PaymentBill_Dao().PaymentBill_ReportByDate(new DateTime(1900, 1, 1), BeginDate,3,Business.Config.ChiNhanhID,FormPaymentID,0,AccountNumber);
            if (tbChiTienMuaHang1 != null && tbChiTienMuaHang1.Rows.Count > 0)
            {
                foreach (DataRow row in tbChiTienMuaHang1.Rows)
                {
                    objDauKy.Chi += (decimal)row["Amount"];
                }
            }
            //Chi tiền khách trả hàng
            DataTable tbChiTienKhachTraHang1 = new ReturnPayment_Dao().ReturnPayment_ReportByDate(new DateTime(1900, 1, 1), BeginDate,-1,Business.Config.ChiNhanhID,0,AccountNumber,FormPaymentID);
            if (tbChiTienKhachTraHang1 != null && tbChiTienKhachTraHang1.Rows.Count > 0)
            {
                foreach (DataRow row in tbChiTienKhachTraHang1.Rows)
                {
                    objDauKy.Chi += (decimal)row["Amount"];
                }
            }
            //Thu tiền trả hàng nhà cung cấp
            DataTable tbThuTienTraHangNCC1 = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_ReportByDate(new DateTime(1900, 1, 1), BeginDate,Business.Config.ChiNhanhID,FormPaymentID,AccountNumber);
            if (tbThuTienTraHangNCC1 != null && tbThuTienTraHangNCC1.Rows.Count > 0)
            {
                foreach (DataRow row in tbThuTienTraHangNCC1.Rows)
                {
                    objDauKy.Thu += (decimal)row["Amount"];
                }
            }
            //Chi nội bo
            DataTable tbChiNoiBo1 = new SpendingInternal_Dao().ReportByDate(new DateTime(1900, 1, 1), BeginDate,0,0,Business.Config.ChiNhanhID,FormPaymentID,AccountNumber);
            if (tbChiNoiBo1 != null && tbChiNoiBo1.Rows.Count > 0)
            {
                foreach (DataRow row in tbChiNoiBo1.Rows)
                {
                    objDauKy.Chi += (decimal)row["MoneyInternal"];
                }
            }
            //Thu nội bộ
            DataTable tbThuNoiBo1 = new InternalReceivables_Dao().ReportByDate(new DateTime(1900, 1, 1), BeginDate,0,0,Business.Config.ChiNhanhID,FormPaymentID,AccountNumber);
            if (tbThuNoiBo1 != null && tbThuNoiBo1.Rows.Count > 0)
            {
                foreach (DataRow row in tbThuNoiBo1.Rows)
                {
                    objDauKy.Thu += (decimal)row["MoneyInternal"];
                }
            }

            #endregion
            #region trong ky
            List<BaoCaoQuyTienMat> lstTrongKy = new List<BaoCaoQuyTienMat>();
            //Thu tien ban hang
            DataTable tbThuTienBanHang = new Receipt_Dao().Receipt_ReportByDate(FromDate, ToDate,3,-1,Business.Config.ChiNhanhID,FormPaymentID,0,AccountNumber);
            //decimal Ton = 0;
            if (tbThuTienBanHang != null && tbThuTienBanHang.Rows.Count > 0)
            {
                foreach (DataRow row in tbThuTienBanHang.Rows)
                {
                    BaoCaoQuyTienMat obj = new BaoCaoQuyTienMat();
                    obj.SoChungTu = row["Bill_Number"] + "";
                    obj.NgayLapPhieu = (DateTime)row["Date_Receipt"];
                    obj.DienGiai = "Khách trả tiền mua hàng";
                    obj.HinhThuc = row["FormPaymentName"] + "";
                    obj.Thu = (decimal)row["Amount"];
                    obj.GhiChu = row["Notes"] + "";
                    lstTrongKy.Add(obj);
                }
            }
            //chi tien mua hang
            DataTable tbChiTienMuaHang = new PaymentBill_Dao().PaymentBill_ReportByDate(FromDate, ToDate,3,Business.Config.ChiNhanhID,FormPaymentID,0,AccountNumber);
            if (tbChiTienMuaHang != null && tbChiTienMuaHang.Rows.Count > 0)
            {
                foreach (DataRow row in tbChiTienMuaHang.Rows)
                {
                    BaoCaoQuyTienMat obj = new BaoCaoQuyTienMat();
                    obj.SoChungTu = row["Bill_Number"] + "";
                    obj.NgayLapPhieu = (DateTime)row["Date_PaymentBill"];
                    obj.DienGiai = "Chi tiền mua hàng";
                    obj.HinhThuc = row["FormPaymentName"] + "";
                    obj.Chi = (decimal)row["Amount"];
                    obj.GhiChu = row["Notes"] + "";
                    lstTrongKy.Add(obj);
                }
            }
            //Chi tiền khách trả hàng
            DataTable tbChiTienKhachTraHang = new ReturnPayment_Dao().ReturnPayment_ReportByDate(FromDate, ToDate,-1,Business.Config.ChiNhanhID,0,AccountNumber,FormPaymentID);
            if (tbChiTienKhachTraHang != null && tbChiTienKhachTraHang.Rows.Count > 0)
            {
                foreach (DataRow row in tbChiTienKhachTraHang.Rows)
                {
                    BaoCaoQuyTienMat obj = new BaoCaoQuyTienMat();
                    obj.SoChungTu = row["Bill_Number"] + "";
                    obj.NgayLapPhieu = (DateTime)row["Date_ReturnPayment"];
                    obj.DienGiai = "Chi tiền cho khách trả lại hàng";
                    // obj.HinhThuc = row["FormPaymentName"] + "";
                    obj.Chi = (decimal)row["Amount"];
                    obj.GhiChu = row["Notes"] + "";
                    lstTrongKy.Add(obj);
                }
            }
            //Thu tiền trả hàng nhà cung cấp
            DataTable tbThuTienTraHangNCC = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_ReportByDate(FromDate, ToDate,Business.Config.ChiNhanhID,FormPaymentID,AccountNumber);
            if (tbThuTienTraHangNCC != null && tbThuTienTraHangNCC.Rows.Count > 0)
            {
                foreach (DataRow row in tbThuTienTraHangNCC.Rows)
                {
                    BaoCaoQuyTienMat obj = new BaoCaoQuyTienMat();
                    obj.SoChungTu = row["Bill_Number"] + "";
                    obj.NgayLapPhieu = (DateTime)row["Date_ReturnPaymentProvider"];
                    obj.DienGiai = "Thu tiền trả lại hàng nhà cung cấp";
                    // obj.HinhThuc = row["FormPaymentName"] + "";
                    obj.Thu = (decimal)row["Amount"];
                    obj.GhiChu = row["Notes"] + "";
                    lstTrongKy.Add(obj);
                }
            }

            //Chi nội bo
            DataTable tbChiNoiBo = new SpendingInternal_Dao().ReportByDate(FromDate, ToDate,0,0,Business.Config.ChiNhanhID,FormPaymentID,AccountNumber);
            if (tbChiNoiBo != null && tbChiNoiBo.Rows.Count > 0)
            {
                foreach (DataRow row in tbChiNoiBo.Rows)
                {
                    BaoCaoQuyTienMat obj = new BaoCaoQuyTienMat();
                    obj.SoChungTu = "PCNB" + row["ID"];
                    obj.NgayLapPhieu = (DateTime)row["DateSpending"];
                    obj.DienGiai = row["SpendingInternalName"] + "";
                    // obj.HinhThuc = row["FormPaymentName"] + "";
                    obj.Chi = (decimal)row["MoneyInternal"];
                    obj.GhiChu = row["Note"] + "";
                    lstTrongKy.Add(obj);
                }
            }

            //Thu nội bộ
            DataTable tbThuNoiBo = new InternalReceivables_Dao().ReportByDate(FromDate, ToDate,0,0,Business.Config.ChiNhanhID,FormPaymentID,AccountNumber);
            if (tbThuNoiBo != null && tbThuNoiBo.Rows.Count > 0)
            {
                foreach (DataRow row in tbThuNoiBo.Rows)
                {
                    BaoCaoQuyTienMat obj = new BaoCaoQuyTienMat();
                    obj.SoChungTu = "PTNB" + row["ID"];
                    obj.NgayLapPhieu = (DateTime)row["DateInternalReceivables"];
                    obj.DienGiai = row["InternalReceivablesName"] + "";
                    // obj.HinhThuc = row["FormPaymentName"] + "";
                    obj.Thu = (decimal)row["MoneyInternal"];
                    obj.GhiChu = row["Note"] + "";
                    lstTrongKy.Add(obj);
                }
            }
            lstTrongKy = (from p in lstTrongKy orderby p.NgayLapPhieu ascending select p).ToList();
            objDauKy.Ton = objDauKy.Thu - objDauKy.Chi;
            decimal Ton = objDauKy.Ton;
            for (int i = 0; i < lstTrongKy.Count; i++)
            {
                Ton += lstTrongKy[i].Thu;
                Ton -= lstTrongKy[i].Chi;
                lstTrongKy[i].Ton = Ton;
            }
            objDauKy.Chi = 0;
            objDauKy.Thu = 0;
            lstTrongKy.Insert(0, objDauKy);
            return lstTrongKy;
            #endregion

        }

        public List<CashFund_Dto> CashFundByDate(DateTime FromDate, DateTime ToDate, int WarehouseID)
        {
            DataTable Exporttb = new Export_Dao().Export_CashReport(FromDate, ToDate, WarehouseID);
            DataTable Importtb = new Import_Dao().Import_CashReport(FromDate, ToDate, WarehouseID);
            DataTable SpendingInternal = new SpendingInternal_Dao().CashReport(FromDate, ToDate);
            int index = Max(Exporttb, Importtb, SpendingInternal);
            List<CashFund_Dto> lstCashFund = new List<CashFund_Dto>();
            for (int l = 0; l < index; l++)
            {
                CashFund_Dto Item = new CashFund_Dto();
                lstCashFund.Add(Item);
            }
            for (int i = 0; i < Exporttb.Rows.Count; i++)
            {
                lstCashFund[i].CustomerName = Exporttb.Rows[i]["Customer_Name"].ToString();
                decimal DebtsExport = 0;
                decimal.TryParse(Exporttb.Rows[i]["TotalDebts"].ToString(), out DebtsExport);
                lstCashFund[i].DebtsExport = DebtsExport;
                decimal PaymentExport = 0;
                decimal.TryParse(Exporttb.Rows[i]["TotalPayment"].ToString(), out PaymentExport);
                lstCashFund[i].PaymentExport = PaymentExport;
            }

            for (int j = 0; j < Importtb.Rows.Count; j++)
            {
                lstCashFund[j].ProviderName = Importtb.Rows[j]["Provider_Name"].ToString();
                decimal DebtsImport = 0;
                decimal.TryParse(Importtb.Rows[j]["TotalDebts"].ToString(), out DebtsImport);
                lstCashFund[j].DebtsImport = DebtsImport;
                decimal PaymentImport = 0;
                decimal.TryParse(Importtb.Rows[j]["TotalPayment"].ToString(), out PaymentImport);
                lstCashFund[j].PaymentImport = PaymentImport;
            }
            for (int k = 0; k < SpendingInternal.Rows.Count; k++)
            {
                lstCashFund[k].SpendingInternalName = SpendingInternal.Rows[k]["SpendingInternalName"].ToString();
                decimal TotalMoneyInternal = 0;
                decimal.TryParse(SpendingInternal.Rows[k]["MoneyInternal"].ToString(), out TotalMoneyInternal);
                lstCashFund[k].MoneySpedingInternal = TotalMoneyInternal;
            }
            List<CashFund_Dto> lstCashFund2 = new List<CashFund_Dto>();
            for (int i = 0; i < lstCashFund.Count; i++)
            {
                if (lstCashFund[i].DebtsExport != 0 || lstCashFund[i].PaymentExport != 0 || lstCashFund[i].DebtsImport != 0 || lstCashFund[i].MoneySpedingInternal != 0)
                {
                    lstCashFund2.Add(lstCashFund[i]);
                }

            }
            return lstCashFund2;
        }
        private int Max(DataTable Tb1, DataTable Tb2, DataTable Tb3)
        {
            return ((Tb1.Rows.Count > Tb2.Rows.Count ? Tb1.Rows.Count : Tb2.Rows.Count) > Tb3.Rows.Count) ? (Tb1.Rows.Count > Tb2.Rows.Count ? Tb1.Rows.Count : Tb2.Rows.Count) : Tb3.Rows.Count;
        }

    }
}
