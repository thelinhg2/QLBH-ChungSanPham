using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
namespace DataAcess
{
   public  class Connection
    {
        # region"Connection"
        public static string ConnecString = "";
        // Get Connecstring
        public static string GetConnectString()
        {
            if (ConnecString != "")
                return ConnecString;
            string FilePath = System.Windows.Forms.Application.StartupPath + @"\ConnecString.txt";
            if (System.IO.File.Exists(FilePath) == true)
            {
                ConnecString = System.IO.File.ReadAllText(FilePath);
                ConnecString = Dotnetnuke.Data.Provider.ConvertStringToObject(ConnecString, "1418");
                ConnecString = ConnecString.Replace("\0", @"\");
                ConnecString += ";Connection Timeout=1000";
            }
            else
            {
                frCauHinh fr = new frCauHinh();
                fr.ShowDialog();
            }
            return ConnecString;
        }
        private static bool CheckConnection(string Connecstr)
        {
            try
            {
                SqlConnection myconnection = new SqlConnection(Connecstr);
                myconnection.Open();                      
                if (myconnection.State == System.Data.ConnectionState.Open) return true;
            }
            catch (Exception ex)
            {                   
                return false;
            }
            return false;
        }
        public static bool CheckConnection()
        {           
            return CheckConnection(GetConnectString());
        }
        #endregion
    }
}
