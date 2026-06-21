using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class Speech : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;

        public Speech(dynamic result)
        {
            this.result = result;
            InitializeComponent();
            DataSource = result.data;
            CreateDataBindings();
            index = 0;
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "Date");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Royal"); 
            xrTableCell3.DataBindings.Add("Text", DataSource, "Province");
            xrTableCell4.DataBindings.Add("Text", DataSource, "Location");
            xrTableCell5.DataBindings.Add("Text", DataSource, "Detail");
            xrTableCell13.DataBindings.Add("Text", DataSource, "IsProject");
            xrTableCell14.DataBindings.Add("Text", DataSource, "Respond");


            xrLabel1.Text = string.Format("จำนวน {0} พระราชดำริตรง", result.count);
            
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = result.data[index].Date.ToString("dd/MM/yyyy");
                
            }
            catch
            {

            }

        }

        private void xrTableCell2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var id = result.data[index].DutyID;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.NavigateUrl = Utility.SiteUrl + "/Duty/Save/" + id;
                obj.Target = "_blank";
                index++;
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
