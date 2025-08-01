using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Business;
using DataAcess;
using System.Globalization;
namespace QuanLyBanHang_New.GUI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (Connection.CheckConnection())
            {
                Application.CurrentCulture = new CultureInfo(Business.Config._CultureInfo);
                //Application.Run(new frRegister());
                Application.Run(new frLogin());
                //Application.Run(new frMain());

            }
            else
            {
                MessageBox.Show("Kết nối tới CSDL không thành công vui lòng kiểm tra lại MS SQL Server ");
                Application.Run(new frCauHinh());
            }

        }
    }
}
