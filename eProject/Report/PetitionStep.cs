using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;
using System.Collections.Generic;
namespace eProject.Report
{
    public partial class PetitionStep : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;
        List<Models.ReportData> data;

        public PetitionStep(dynamic data)
        {
            this.result = data;
            InitializeComponent();
            DataSource = data.result;
            this.data = (List<Models.ReportData>)data.result; 
            CreateDataBindings();
            index = 0;
        }

        void CreateDataBindings()
        {
            //xrTableCell1.DataBindings.Add("Text", DataSource, "Name");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Text"); 
            //xrTableCell3.DataBindings.Add("Text", DataSource, "Province");
            //xrTableCell4.DataBindings.Add("Text", DataSource, "Type");
            //xrTableCell5.DataBindings.Add("Text", DataSource, "Royal");
            //xrTableCell13.DataBindings.Add("Text", DataSource, "Source");
            //xrTableCell14.DataBindings.Add("Text", DataSource, "Year");

            xrLabel1.Text = string.Format("จำนวน {0} ฎีกา", result.count);
            
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {

                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = (index + 1).ToString();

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
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = data[index].Data[0].ToString("#,0");
            }
            catch
            {

            }
        }

        private void xrTableCell4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = data[index].Data[1].ToString("#,0");
        }

        private void xrTableCell5_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = data[index].Data[2].ToString("#,0");

        }

        private void xrTableCell13_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = data[index].Data[3].ToString("#,0");

        }

        private void xrTableCell14_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = data[index].Data[4].ToString("#,0");
            index++;
        }
    }
}
