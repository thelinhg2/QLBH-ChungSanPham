using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using Dto;

namespace DataAcess
{
   public   class Price_Dao
    {
       public List<Price_Dto> Price_GetAll()
       {
           return CBO.FillCollection<Price_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Price_GetAll"));

       }
       public Price_Dto Price_GetByID(int Price_ID)
       {
           return CBO.FillObject<Price_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Price_GetByID", Price_ID));
       }
       public Price_Dto Price_GetByProduct_ID(int Product_ID,int Price_Name)
       {
           return CBO.FillObject<Price_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Price_GetByProduct_PriceName", Product_ID, Price_Name));
       }
       public List<Price_Dto> Price_GetByProduct_ID(int Product_ID)
       {
           return CBO.FillCollection<Price_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.GetConnectString(), "TIENTIEN_QLBH_Price_GetByProduct_ID",Product_ID ));
       }
       public int Price_Insert(Price_Dto MyPriceItem)
       {
           return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Price_Insert", MyPriceItem.Price_Name, MyPriceItem.Area_ID, MyPriceItem.Price, MyPriceItem.Notes, MyPriceItem.Product_ID);
       }
       public int Price_Update(Price_Dto MyPriceItem)
       {
           return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Price_Update",MyPriceItem.price_ID, MyPriceItem.Price_Name, MyPriceItem.Area_ID, MyPriceItem.Price, MyPriceItem.Notes, MyPriceItem.Product_ID);
       }
       public int Price_Delete(int MyPrice_ID)
       {
           return (int)SqlHelper.ExecuteScalar(Connection.GetConnectString(), "TIENTIEN_QLBH_Price_Delete", MyPrice_ID);
       }

    }
}
