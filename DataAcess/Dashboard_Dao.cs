using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using System.Data.SqlClient;
using System.Data;
using Microsoft.ApplicationBlocks.Data;

namespace DataAcess
{
   public class Dashboard_Dao
    {

     
        public string Dashboard(DateTime FromDate, DateTime ToDate)
        {
            return SqlHelper.ExecuteScalar(Connection.ConnecString, "sp_Dashboard", FromDate, ToDate).ToString();            
        }  
    }
}
