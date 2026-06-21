using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class TrackProblem : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;
        int year;

        public TrackProblem(dynamic result)
        {
            this.result = result;
            InitializeComponent();
            DataSource = result.data;
            year = result.year;
            CreateDataBindings();
            index = -1;
        }

        void CreateDataBindings()
        {
            xrTableCell1.DataBindings.Add("Text", DataSource, "ID");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Project"); 
            xrTableCell3.DataBindings.Add("Text", DataSource, "Province");
            xrTableCell4.DataBindings.Add("Text", DataSource, "Region");
            xrTableCell5.DataBindings.Add("Text", DataSource, "Problem1");
            xrTableCell13.DataBindings.Add("Text", DataSource, "Problem2");
            xrTableCell14.DataBindings.Add("Text", DataSource, "Problem3");
           
            xrLabel1.Text = string.Format("จำนวน {0} โครงการ", result.count);

            xrTableCell10.Text = $"ปี {year} ปัญหาอุปสรรค";
            xrTableCell11.Text = $"ปี {year-1} ปัญหาอุปสรรค";
            xrTableCell12.Text = $"ปี {year-2} ปัญหาอุปสรรค";
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                index++;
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

       
    }
}
