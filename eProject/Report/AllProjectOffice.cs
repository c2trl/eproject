using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class AllProjectOffice : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;

        public AllProjectOffice(dynamic result)
        {
            this.result = result;
            InitializeComponent();
            DataSource = result.data;
            CreateDataBindings();
            index = 0;
        }

        void CreateDataBindings()
        {
            xrTableCell1.DataBindings.Add("Text", DataSource, "Code4810");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Name"); 
            xrTableCell3.DataBindings.Add("Text", DataSource, "Province");
            xrTableCell4.DataBindings.Add("Text", DataSource, "Royal");
            xrTableCell5.DataBindings.Add("Text", DataSource, "Source");
            xrTableCell13.DataBindings.Add("Text", DataSource, "Type");
            xrTableCell14.DataBindings.Add("Text", DataSource, "Office");
            xrTableCell15.DataBindings.Add("Text", DataSource, "OfficeList");
            xrTableCell18.DataBindings.Add("Text", DataSource, "YearStart");
            xrTableCell20.DataBindings.Add("Text", DataSource, "YearEnd");
            xrLabel1.Text = string.Format("จำนวน {0} โครงการ", result.count);
            
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var id = result.data[index].DutyID;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.NavigateUrl = Utility.SiteUrl + "/AllProject/Save/" + id;
                obj.Target = "_blank";
                index++;

            }
            catch
            {

            }

        }

        private void xrTableCell2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
               
            }
            catch
            {

            }
        }

        private void xrTableCell3_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
        }

        private void xrTableCell4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
        }

        private void xrTableCell5_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
        }

    }
}
