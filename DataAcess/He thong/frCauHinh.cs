using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SqlServer.Management.Smo;
using System.Collections.Specialized;
using Microsoft.SqlServer.Management.Common;


namespace DataAcess
{
    public partial class frCauHinh : DevComponents.DotNetBar.Office2007Form
    {
        public frCauHinh()
        {
            InitializeComponent();

        }
        public string ConnecString(string server, string userid, string password, string database)
        {
            return @"Server=" + server + "; User Id=" + userid + "; password=" + password + "; Initial catalog=" + database;
        }
        public string ConnecString(string server,string database)
        {
            return @"Server=" + server + "; Integrated Security=True ; Initial catalog=" + database;
        }
        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnluu_Click(object sender, EventArgs e)
        {

            if (!File.Exists(Application.StartupPath + @"\ConnecString.txt"))
            {
                File.Create(Application.StartupPath + @"\ConnecString.txt").Close();         

            }
            try
            {
                if (cboDatabase.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa chọn CSDL");
                    return;
                }
                string str="";
                if (chkUseWindowsAccount.Checked == true)
                {
                    str = ConnecString(cboServerName.Text.Trim(), cboDatabase.Text.Trim());

                }
                else
                {
                    str = ConnecString(cboServerName.Text.Trim(), txtUserID.Text.Trim(), txtPassWord.Text.Trim(), cboDatabase.Text.Trim());
 
                }
               
                SqlConnection myconnection = new SqlConnection(str);
                myconnection.Open();          
                StreamWriter wr = new StreamWriter(Application.StartupPath + @"\ConnecString.txt");
                str = Dotnetnuke.Data.Provider.ConvertObjectToString(str, "1418");
                wr.Write(str);
                wr.Close();
                Connection.ConnecString = Dotnetnuke.Data.Provider.ConvertStringToObject(str, "1418");
                Connection.ConnecString = Connection.ConnecString.Replace("\0", @"\");
                MessageBox.Show("Cấu hình hệ thống thành công");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cấu hình hệ thống không thành công");
            }

        }

        private void btntestconnect_Click(object sender, EventArgs e)
        {
           
            try
            {
                string str = "";
                if (chkUseWindowsAccount.Checked == true)
                {
                   
                    str = ConnecString(cboServerName.Text.Trim(), cboDatabase.Text.Trim());

                }
                else
                {
                    str = ConnecString(cboServerName.Text.Trim(), txtUserID.Text.Trim(), txtPassWord.Text.Trim(), cboDatabase.Text.Trim());

                }
                //--------------------------------
                SqlConnection myconnection = new SqlConnection(str);
                myconnection.Open();
                MessageBox.Show("Kết nối thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối không thành công");
            }

        }

        private void frCauHinh_Load(object sender, EventArgs e)
        {
            DataTable dt = Microsoft.SqlServer.Management.Smo.SmoApplication.EnumAvailableSqlServers();
            cboServerName.DisplayMember = "Server";
            cboServerName.DataSource = dt;    

        }

        private void chkUseWindowsAccount_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUseWindowsAccount.Checked == false)
            {
                txtPassWord.Enabled = true;
                txtUserID.Enabled = true;
            }
            else
            {
                txtPassWord.Enabled = false;
                txtUserID.Enabled = false;
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                string ServerConnecStr = "";
                if (chkUseWindowsAccount.Checked == true)
                {
                    ServerConnecStr = @"Server=" + cboServerName.Text.Trim() + "; Integrated Security=True";
                }
                else
                {
                    ServerConnecStr = @"Server=" + cboServerName.Text.Trim() + "; UID=" + txtUserID.Text.Trim() + "; PassWord=" + txtPassWord.Text.Trim();
                }
                System.Data.SqlClient.SqlConnection SqlCon = new System.Data.SqlClient.SqlConnection(ServerConnecStr);
                SqlCon.Open();
                System.Data.SqlClient.SqlCommand SqlCom = new System.Data.SqlClient.SqlCommand();
                SqlCom.Connection = SqlCon;
                SqlCom.CommandType = CommandType.StoredProcedure;
                SqlCom.CommandText = "sp_databases";
                System.Data.SqlClient.SqlDataReader SqlDR;
                SqlDR = SqlCom.ExecuteReader();
                cboDatabase.Items.Clear();
                while (SqlDR.Read())
                {
                    cboDatabase.Items.Add(SqlDR.GetString(0));
                }
                cboDatabase.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

        }

        private void btnTaocsdl_Click(object sender, EventArgs e)
        {
            try
            {
                //check database exists
                String DatabaseName = "TIENTIEN-QLBH";
                Server SqlServer = new Server(cboServerName.Text.Trim());
                ServerConnection SqlServerConnection = SqlServer.ConnectionContext;
                SqlServerConnection.LoginSecure = true;
                SqlServerConnection.DatabaseName = "master";
                if (SqlServer.Databases[DatabaseName] == null)
                {
                    Database NewDatabase = new Database(SqlServer, DatabaseName);
                    FileGroup DatabaseFileGroup = new FileGroup(NewDatabase, "PRIMARY");
                    NewDatabase.FileGroups.Add(DatabaseFileGroup);
                    DataFile DatabaseDataFile = new DataFile(DatabaseFileGroup, DatabaseName);
                    DatabaseFileGroup.Files.Add(DatabaseDataFile);
                    DatabaseDataFile.FileName = Application.StartupPath + @"\" + DatabaseName + ".mdf";
                    LogFile DatabaseLogFile = new LogFile(NewDatabase, DatabaseName + "_log");
                    NewDatabase.LogFiles.Add(DatabaseLogFile);
                    DatabaseLogFile.FileName = Application.StartupPath + @"\" + DatabaseName + "_log.ldf";
                    StringCollection DatabaseFilesCollection = new StringCollection();
                    DatabaseFilesCollection.Add(DatabaseDataFile.FileName);
                    DatabaseFilesCollection.Add(DatabaseLogFile.FileName);
                    SqlServer.AttachDatabase(DatabaseName, DatabaseFilesCollection);
                    MessageBox.Show("Tạo cơ sở dữ liệu thành công");
                }
            }
            catch
            {
                MessageBox.Show("Tạo cơ sở dữ liệu thất bại");
            }
        }
       
    }
}
