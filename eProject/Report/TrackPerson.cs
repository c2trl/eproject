using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class TrackPerson : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;

        public TrackPerson(dynamic result)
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
            xrTableCell2.DataBindings.Add("Text", DataSource, "Project"); 
            xrTableCell3.DataBindings.Add("Text", DataSource, "Province");
            xrTableCell4.DataBindings.Add("Text", DataSource, "Region");
            xrTableCell5.DataBindings.Add("Text", DataSource, "Report");
            xrTableCell13.DataBindings.Add("Text", DataSource, "Position");
            xrTableCell14.DataBindings.Add("Text", DataSource, "Office");
            xrTableCell15.DataBindings.Add("Text", DataSource, "Phone");

            xrLabel1.Text = string.Format("จำนวน {0} โครงการ", result.count);
            
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var id = result.data[index].ID;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.NavigateUrl = Utility.SiteUrl + "/AllProject/TrackSave/" + id;
                obj.Target = "_blank";
                

            }
            catch
            {

            }

        }

        private void xrTableCell2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var id = result.data[index].ID;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.NavigateUrl = Utility.SiteUrl + "/AllProject/TrackSave/" + id;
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
