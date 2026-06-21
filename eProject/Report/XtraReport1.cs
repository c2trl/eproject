using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class XtraReport1 : DevExpress.XtraReports.UI.XtraReport
    {


        public XtraReport1(dynamic data)
        {
            InitializeComponent();

            DataSource = data.list;
            CreateDataBindings();
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "ID");
            
            xrTableCell2.DataBindings.Add("Text", DataSource, "Name");
            xrTableCell2.NavigateUrl = "http://unigang.com/";

            //xrTableCell3.DataBindings.Add("Text", DataSource, "Address");
        }

        private void xrLabel1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

      

     

    }
}
