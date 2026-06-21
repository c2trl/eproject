using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class SubProject : DevExpress.XtraReports.UI.XtraReport
    {

        dynamic data;
        int index;

        public SubProject(dynamic data)
        {
            this.data = data;
            index = 0;
            InitializeComponent();
            DataSource = data.list;
            CreateDataBindings();
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "Name");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Project");
            xrTableCell3.DataBindings.Add("Text", DataSource, "Type");
            xrTableCell4.DataBindings.Add("Text", DataSource, "Province");
            xrTableCell5.DataBindings.Add("Text", DataSource, "Year");
            xrTableCell12.DataBindings.Add("Text", DataSource, "State");

            xrLabel1.Text = string.Format("จำนวน {0} โครงการ", data.count);
        }

        private void xrTableCell5_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
           
        }

        private void xrTableCell2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
        }


      

     

    }
}
