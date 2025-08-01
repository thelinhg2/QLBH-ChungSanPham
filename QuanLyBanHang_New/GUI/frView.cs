using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Dto;


namespace QuanLyBanHang_New
{
    public partial class frView :DevComponents.DotNetBar.Office2007Form 
    {
     
        public frView()
        {
            InitializeComponent();
          
        }
        public frView(DevExpress.XtraReports.UI.XtraReport rpt, DataTable MyTb)
        {
            InitializeComponent();          
            rpt.DataSource = MyTb;
            printControl1.PrintingSystem = rpt.PrintingSystem;
            rpt.CreateDocument();
           
        }
        public frView(DevExpress.XtraReports.UI.XtraReport rpt, List<BaoCaoQuyTienMat> lstSpendingInternal)
        {
            InitializeComponent();
            rpt.DataSource = lstSpendingInternal;
            printControl1.PrintingSystem = rpt.PrintingSystem;
            rpt.CreateDocument();
        }       
        public frView(DevExpress.XtraReports.UI.XtraReport rpt, SpendingInternal_Dto lstSpendingInteranl)
        {
            InitializeComponent();
            rpt.DataSource = lstSpendingInteranl;
            printControl1.PrintingSystem = rpt.PrintingSystem;
            rpt.CreateDocument();
        }
        public frView(DevExpress.XtraReports.UI.XtraReport rpt, DataTable MyTb, bool Start)
        {
            InitializeComponent();
            rpt.DataSource = MyTb;
            printControl1.PrintingSystem = rpt.PrintingSystem;
            if (Start == true)
            {
                rpt.Print();
            }
            else
            {
                rpt.CreateDocument();
            }

        }
        public frView(DevExpress.XtraReports.UI.XtraReport rpt,  DataTable  ListDebts, int temp)
        {
            InitializeComponent();
            rpt.DataSource = ListDebts;
            printControl1.PrintingSystem = rpt.PrintingSystem;
            rpt.CreateDocument();

        }
        public frView(DevExpress.XtraReports.UI.XtraReport rpt, List<DebtsProvider_Dto> ListDebts)
        {
            InitializeComponent();
            rpt.DataSource = ListDebts;
            printControl1.PrintingSystem = rpt.PrintingSystem;
            rpt.CreateDocument();

        }
        public frView(DevExpress.XtraReports.UI.XtraReport rpt, List<CashFund_Dto> lstSpendingInternal)
        {
            InitializeComponent();
            rpt.DataSource = lstSpendingInternal;
            printControl1.PrintingSystem = rpt.PrintingSystem;
            rpt.CreateDocument();
        }       
        public frView(DevExpress.XtraReports.UI.XtraReport rpt, List<DetailDebts_Dto> ListDetailDebts)
        {
            InitializeComponent();
            rpt.DataSource = ListDetailDebts;
            printControl1.PrintingSystem = rpt.PrintingSystem;
            rpt.CreateDocument();
        }
        public frView(DevExpress.XtraReports.UI.XtraReport rpt, List<SynthesisReport_Dto> ListSynthesisReport)
        {
            InitializeComponent();
            rpt.DataSource = ListSynthesisReport;
            printControl1.PrintingSystem = rpt.PrintingSystem;
            rpt.CreateDocument();
        }
        public frView(DevExpress.XtraReports.UI.XtraReport rpt)
        {
            InitializeComponent();           
            printControl1.PrintingSystem = rpt.PrintingSystem;
            rpt.CreateDocument();

        }
       
    }
}
