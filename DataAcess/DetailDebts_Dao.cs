using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using Business;
using System.Data;

namespace DataAcess
{
    public class DetailDebts_Dao
    {
        public List<DetailDebts_Dto> DetailDebts_GetByCustomer(int Customer_ID, DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            #region "Chi tiet cong no "
            List<DetailDebts_Dto> listDetailDebts = new List<DetailDebts_Dto>();
            DataTable ExportTb = new Export_Dao().Export_ReportByCustomerID(Customer_ID, tuNgay, denNgay);
            for (int i = 0; i < ExportTb.Rows.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.BillNumber = ExportTb.Rows[i]["Bill_Number"].ToString();
                DetailDebtsItem.DateBill = Convert.ToDateTime(ExportTb.Rows[i]["Date_Export"].ToString());
                DetailDebtsItem.Notes = ExportTb.Rows[i]["Notes"].ToString();
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(ExportTb.Rows[i]["Bill_Number"].ToString());
                DetailDebtsItem.TotalAmount = decimal.Parse(ExportTb.Rows[i]["TotalAmount"].ToString());
                DetailDebtsItem.ID = (int)ExportTb.Rows[i]["Export_ID"];              
                listDetailDebts.Add(DetailDebtsItem);
            }
            DataTable ReturnWarehouseTb = new ReturnWarehouse_Dao().ReturnWarehouse_ReportByCustomerID(Customer_ID, tuNgay, denNgay);
            for (int i = 0; i < ReturnWarehouseTb.Rows.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.BillNumber = ReturnWarehouseTb.Rows[i]["Bill_Number"].ToString();
                DetailDebtsItem.DateBill = Convert.ToDateTime(ReturnWarehouseTb.Rows[i]["Date_ReturnWarehouse"].ToString());
                DetailDebtsItem.Notes = ReturnWarehouseTb.Rows[i]["Notes"].ToString();
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(ReturnWarehouseTb.Rows[i]["Bill_Number"].ToString());
                DetailDebtsItem.TotalPayment = decimal.Parse(ReturnWarehouseTb.Rows[i]["TotalAmount"].ToString());
                DetailDebtsItem.ID = (int)ReturnWarehouseTb.Rows[i]["ReturnWarehouse_ID"];
                listDetailDebts.Add(DetailDebtsItem);

            }
            List<Receipt_Dto> listReceipt = new Receipt_Dao().Receipt_GetByCustomer_ID(Customer_ID, tuNgay, denNgay);
            for (int i = 0; i < listReceipt.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.BillNumber = listReceipt[i].Bill_Number;
                DetailDebtsItem.DateBill = listReceipt[i].Date_Receipt;
                DetailDebtsItem.Notes = listReceipt[i].Notes;
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(listReceipt[i].Bill_Number);
                DetailDebtsItem.TotalPayment = listReceipt[i].Amount;
                listDetailDebts.Add(DetailDebtsItem);
            }

            List<ReturnPayment_Dto> listReturnPayment = new ReturnPayment_Dao().ReturnPayment_GetByCustomer_ID(Customer_ID, tuNgay, denNgay);
            for (int i = 0; i < listReturnPayment.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.BillNumber = listReturnPayment[i].Bill_Number;
                DetailDebtsItem.DateBill = listReturnPayment[i].Date_ReturnPayment;
                DetailDebtsItem.Notes = listReturnPayment[i].Notes;
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(listReturnPayment[i].Bill_Number);
                DetailDebtsItem.TotalAmount = listReturnPayment[i].Amount;
                listDetailDebts.Add(DetailDebtsItem);

            }
            List<DebtsBegin_Dto> listDebtsBegin = new DebtsBegin_Dao().DebtsBegin_GetByCustomer_ID(Customer_ID, tuNgay, denNgay);
            for (int i = 0; i < listDebtsBegin.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.BillNumber = listDebtsBegin[i].Bill_Number;
                DetailDebtsItem.DateBill = listDebtsBegin[i].Datetime_Bill;
                DetailDebtsItem.Notes = listDebtsBegin[i].Notes;
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(listDebtsBegin[i].Bill_Number);
                DetailDebtsItem.TotalAmount = listDebtsBegin[i].Total_Amount;
                DetailDebtsItem.TotalPayment = listDebtsBegin[i].Total_Payment;
                listDetailDebts.Add(DetailDebtsItem);

            }
            #endregion
            SapXep(listDetailDebts);
            return listDetailDebts;

        }
        public List<DetailDebts_Dto> DetailDebts_GetByProvider(int Provider_ID)
        {
            #region "Chi tiet cong no "
            List<DetailDebts_Dto> listDetailDebts = new List<DetailDebts_Dto>();
            List<Import_Dto> listImport = new Import_Dao().Import_GetByProvider_ID(Provider_ID);
            for (int i = 0; i < listImport.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.ID = listImport[i].Import_ID;
                DetailDebtsItem.BillNumber = listImport[i].Bill_Number;
                DetailDebtsItem.DateBill = listImport[i].Date_Import;
                DetailDebtsItem.Notes = listImport[i].Notes;
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(listImport[i].Bill_Number);
                DetailDebtsItem.TotalAmount = new Import_Dao().Import_GetSumImport_ID(listImport[i].Import_ID);             
                listDetailDebts.Add(DetailDebtsItem);

            }

            List<PaymentBill_Dto> listPaymentBill = new PaymentBill_Dao().PaymentBill_GetByProvider_ID(Provider_ID);
            for (int i = 0; i < listPaymentBill.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.BillNumber = listPaymentBill[i].Bill_Number;
                DetailDebtsItem.DateBill = listPaymentBill[i].Date_PaymentBill;
                DetailDebtsItem.Notes = listPaymentBill[i].Notes;
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(listPaymentBill[i].Bill_Number);
                DetailDebtsItem.TotalPayment = listPaymentBill[i].Amount;
                listDetailDebts.Add(DetailDebtsItem);

            }


            DataTable ReturnProviderTb = new ReturnProvider_Dao().ReturnProvider_ReportByProviderID(Provider_ID);
            for (int i = 0; i < ReturnProviderTb.Rows.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.BillNumber = ReturnProviderTb.Rows[i]["Bill_Number"].ToString();
                DetailDebtsItem.DateBill = Convert.ToDateTime(ReturnProviderTb.Rows[i]["Date_ReturnProvider"].ToString());
                DetailDebtsItem.Notes = ReturnProviderTb.Rows[i]["Notes"].ToString();
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(ReturnProviderTb.Rows[i]["Bill_Number"].ToString());
                DetailDebtsItem.TotalPayment = decimal.Parse(ReturnProviderTb.Rows[i]["TotalAmount"].ToString());
                DetailDebtsItem.ID = (int)ReturnProviderTb.Rows[i]["ReturnProvider_ID"];
                listDetailDebts.Add(DetailDebtsItem);
            }

            List<ReturnPaymentProvider_Dto> listReturnPayment = new ReturnPaymentProvider_Dao().ReturnPaymentProvider_GetByProvider_ID(Provider_ID);
            for (int i = 0; i < listReturnPayment.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.BillNumber = listReturnPayment[i].Bill_Number;
                DetailDebtsItem.DateBill = listReturnPayment[i].Date_ReturnPaymentProvider;
                DetailDebtsItem.Notes = listReturnPayment[i].Notes;
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(listReturnPayment[i].Bill_Number);
                DetailDebtsItem.TotalAmount = listReturnPayment[i].Amount;
                listDetailDebts.Add(DetailDebtsItem);
            }

            List<DebtsBeginProvider_Dto> listDebtsBegin = new DebtsBeginProvider_Dao().DebtsBegin_GetByProvider_ID(Provider_ID);
            for (int i = 0; i < listDebtsBegin.Count; i++)
            {
                DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                DetailDebtsItem.BillNumber = listDebtsBegin[i].Bill_Number;
                DetailDebtsItem.DateBill = listDebtsBegin[i].Datetime_Bill;
                DetailDebtsItem.Notes = listDebtsBegin[i].Notes;
                DetailDebtsItem.Descriptions = Common.DocSoHoaDon(listDebtsBegin[i].Bill_Number);
                DetailDebtsItem.TotalAmount = listDebtsBegin[i].Total_Amount;
                DetailDebtsItem.TotalPayment = listDebtsBegin[i].Total_Payment;
                listDetailDebts.Add(DetailDebtsItem);
            }

            #endregion
            SapXep(listDetailDebts);
            return listDetailDebts;
        }
        public List<DetailDebts_Dto> DetailDebts_GetByCustomer(int Customer_ID, DateTime ToDate, DateTime FromDate)
        {
            List<DetailDebts_Dto> lstDetailDebts = DetailDebts_GetByCustomer(Customer_ID, null, FromDate);
            List<DetailDebts_Dto> lstTempDetailDebts = new List<DetailDebts_Dto>();
            List<DetailExport_Dto> lstDetailExport = new DetailExport_Dao().DetailExport_GetByCustomerID(Customer_ID, null, FromDate);
            List<DetailReturnWarehouse_Dto> lstDetailReturnWarehouse = new DetailReturnWarehouse_Dao().DetailReturnWarehouse_GetByCustomerID(Customer_ID, null, FromDate);
            DetailDebts_Dto DetailDebtsBegin = new DetailDebts_Dto();
            DetailDebtsBegin.Descriptions = "Đầu kỳ";
            DetailDebts_Dto DetailDebCenter = new DetailDebts_Dto();
            DetailDebCenter.Descriptions = "Phát sinh trong kỳ";

            for (int i = 0; i < lstDetailDebts.Count; i++)
            {
                if (lstDetailDebts[i].DateBill < ToDate)
                {
                    DetailDebtsBegin.TotalAmount += lstDetailDebts[i].TotalAmount;
                    DetailDebtsBegin.TotalPayment += lstDetailDebts[i].TotalPayment;
                }
            }
            lstTempDetailDebts.Add(DetailDebtsBegin);

            for (int j = 0; j < lstDetailDebts.Count; j++)
            {
                if (ToDate <= lstDetailDebts[j].DateBill && lstDetailDebts[j].DateBill <= FromDate)
                {
                    lstTempDetailDebts.Add(lstDetailDebts[j]);
                    // kiem tra co phai hoa don ban hang khong      
                    if (!string.IsNullOrEmpty(lstDetailDebts[j].Descriptions))
                    {
                        switch (lstDetailDebts[j].Descriptions.ToLower())
                        {
                            case "phiếu bán hàng":
                                {
                                    // lay chi tiet hoa don
                                    var query = from item in lstDetailExport where item.Export_ID == lstDetailDebts[j].ID select item;
                                    List<DetailExport_Dto> lstItem = query.ToList<DetailExport_Dto>();
                                    for (int i = 0; i < lstItem.Count; i++)
                                    {
                                        DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                                        DetailDebtsItem.Descriptions = lstItem[i].Product_Name;
                                        DetailDebtsItem.Quantity = lstItem[i].Quantity;
                                        DetailDebtsItem.Price = lstItem[i].Price_Export;
                                        DetailDebtsItem.Discount = lstItem[i].Discount;
                                        DetailDebtsItem.Monetized = DetailDebtsItem.Quantity * DetailDebtsItem.Price - (DetailDebtsItem.Quantity * DetailDebtsItem.Price) * DetailDebtsItem.Discount / 100 ;
                                        lstTempDetailDebts.Add(DetailDebtsItem);
                                    }

                                }
                                break;
                            case "phiếu trả hàng":
                                {
                                    // lay chi tiet hoa don tra hang
                                    var query = from item in lstDetailReturnWarehouse where item.ReturnWarehouse_ID == lstDetailDebts[j].ID select item;
                                    List<DetailReturnWarehouse_Dto> lstItem = query.ToList<DetailReturnWarehouse_Dto>();
                                    for (int i = 0; i < lstItem.Count; i++)
                                    {
                                        DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                                        Product_Dto ProductItem = new Product_Dao().Product_GetByID(lstItem[i].Product_ID);
                                        DetailDebtsItem.Descriptions = ProductItem.Product_Name;
                                        DetailDebtsItem.Quantity = lstItem[i].Quantity;
                                        DetailDebtsItem.Price = lstItem[i].Price_ReturnWarehouse;
                                        DetailDebtsItem.Discount = 0;
                                        DetailDebtsItem.Monetized = DetailDebtsItem.Quantity * DetailDebtsItem.Price - (DetailDebtsItem.Quantity * DetailDebtsItem.Price) * DetailDebtsItem.Discount / 100;
                                        lstTempDetailDebts.Add(DetailDebtsItem);
                                    }

                                }
                                break;                          

                        }
                    }
                }
            }
            return lstTempDetailDebts;


        }
        public List<DetailDebts_Dto> DetailDebts_GetByProvider(int Provider_ID, DateTime ToDate, DateTime FromDate)
        {
            List<Product_Dto> lstProduct = new Product_Dao().Product_GetByProvider(Provider_ID);
            List<DetailImport_Dto> lstDetailImport = new DetailImprot_Dao().DetailExport_GetByProviderID(Provider_ID);
            List<DetailReturnProvider_Dto> lstDetailReturnWarehouse = new  DetailReturnProvider_Dao().DetailReturnProvider_GetByReturnProviderID(Provider_ID);
            List<DetailDebts_Dto> ListDetailDebts = DetailDebts_GetByProvider(Provider_ID);
            List<DetailDebts_Dto> MyListDetailDebts = new List<DetailDebts_Dto>();
            DetailDebts_Dto DetailDebtsBegin = new DetailDebts_Dto();
            DetailDebtsBegin.Descriptions = "Đầu kỳ";
            DetailDebts_Dto DetailDebCenter = new DetailDebts_Dto();
            DetailDebCenter.Descriptions = "Phát sinh trong kỳ";
            for (int i = 0; i < ListDetailDebts.Count; i++)
            {
                if (ListDetailDebts[i].DateBill < ToDate)
                {
                    DetailDebtsBegin.TotalAmount += ListDetailDebts[i].TotalAmount;
                    DetailDebtsBegin.TotalPayment += ListDetailDebts[i].TotalPayment;
                    DetailDebtsBegin.TotalTransportFee += ListDetailDebts[i].TotalTransportFee;
                }
            }
            MyListDetailDebts.Add(DetailDebtsBegin);

            for (int j = 0; j < ListDetailDebts.Count; j++)
            {
                if (ToDate <= ListDetailDebts[j].DateBill && ListDetailDebts[j].DateBill <= FromDate)
                {
                    MyListDetailDebts.Add(ListDetailDebts[j]);
                    // kiem tra co phai hoa don ban hang khong      
                    if (!string.IsNullOrEmpty(ListDetailDebts[j].Descriptions))
                    {
                        switch (ListDetailDebts[j].Descriptions.ToLower())
                        {
                            case "phiếu mua hàng":
                                {
                                    // lay chi tiet hoa don
                                    var query = from item in lstDetailImport where item.Import_ID == ListDetailDebts[j].ID select item;
                                    List<DetailImport_Dto> lstItem = query.ToList<DetailImport_Dto>();
                                    for (int i = 0; i < lstItem.Count; i++)
                                    {
                                        DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                                        DetailDebtsItem.Descriptions = lstItem[i].Product_Name;
                                        DetailDebtsItem.Quantity = lstItem[i].Quantity;
                                        DetailDebtsItem.Price = lstItem[i].Price_Import;
                                        DetailDebtsItem.Discount = lstItem[i].Discount;
                                        DetailDebtsItem.TotalTransportFee = lstItem[i].TransportFee;
                                        DetailDebtsItem.Monetized = DetailDebtsItem.Quantity * DetailDebtsItem.Price - (DetailDebtsItem.Quantity * DetailDebtsItem.Price) * DetailDebtsItem.Discount / 100;
                                        MyListDetailDebts.Add(DetailDebtsItem);
                                    }

                                }
                                break;
                            case "phiếu trả hàng":
                                {
                                     //lay chi tiet hoa don tra hang                                  
                                    var query = from item in lstDetailReturnWarehouse where item.ReturnProvider_ID == ListDetailDebts[j].ID select item;
                                    List<DetailReturnProvider_Dto> lstItem = query.ToList<DetailReturnProvider_Dto>();
                                    for (int i = 0; i < lstItem.Count; i++)
                                    {
                                        DetailDebts_Dto DetailDebtsItem = new DetailDebts_Dto();
                                        Product_Dto ProductItem = new Product_Dao().Product_GetByID(lstItem[i].Product_ID);
                                        DetailDebtsItem.Descriptions = ProductItem.Product_Name;
                                        DetailDebtsItem.Quantity = lstItem[i].Quantity;
                                        DetailDebtsItem.Price = lstItem[i].Price_ReturnProvider;
                                        DetailDebtsItem.Discount = 0;
                                        DetailDebtsItem.Monetized = DetailDebtsItem.Quantity * DetailDebtsItem.Price - (DetailDebtsItem.Quantity * DetailDebtsItem.Price) * DetailDebtsItem.Discount / 100;
                                        MyListDetailDebts.Add(DetailDebtsItem);
                                    }

                                }
                                break;

                        }
                    }
                }
            }

            return MyListDetailDebts;

        }

        public void SapXep(List<DetailDebts_Dto> listDetailDebts)
        {
            DetailDebts_Dto MyDetailDebts = new DetailDebts_Dto();
            for (int i = 0; i < listDetailDebts.Count - 1; i++)
            {
                for (int j = i + 1; j < listDetailDebts.Count; j++)
                {
                    if (listDetailDebts[i].DateBill > listDetailDebts[j].DateBill)
                    {
                        MyDetailDebts = listDetailDebts[i];
                        listDetailDebts[i] = listDetailDebts[j];
                        listDetailDebts[j] = MyDetailDebts;
                    }
                }

            }

        }


    }
}

