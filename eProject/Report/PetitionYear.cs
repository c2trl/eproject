using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class PetitionYear : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;
        List<Models.ReportData> data;

        public PetitionYear(dynamic result)
        {
            this.result = result;
            InitializeComponent();
            DataSource = result.result;
            data = result.result;
            CreateDataBindings();
            index = 0;
        }

        void CreateDataBindings()
        {
            xrTableCell1.DataBindings.Add("Text", DataSource, "Text");
            //xrTableCell2.DataBindings.Add("Text", DataSource, "Office"); 
            //xrTableCell3.DataBindings.Add("Text", DataSource, "Province");
            //xrTableCell4.DataBindings.Add("Text", DataSource, "Type");
            //xrTableCell5.DataBindings.Add("Text", DataSource, "Royal");
            //xrTableCell13.DataBindings.Add("Text", DataSource, "Source");
            //xrTableCell14.DataBindings.Add("Text", DataSource, "Year");
            //xrTableCell15.DataBindings.Add("Text", DataSource, "State");

            xrLabel1.Text = string.Format("จำนวน {0} ฎีกา", result.count);
            
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
           

        }

        private void xrTableCell2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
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

        private void xrTableCell3_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = data[index].Data[1].ToString("#,0");
            }
            catch
            {

            }
        }

        private void xrTableCell4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = data[index].Data[2].ToString("#,0");
            }
            catch
            {

            }
        }

        private void xrTableCell5_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = data[index].Data[3].ToString("#,0");
            }
            catch
            {

            }
        }

        private void xrTableCell13_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = data[index].Data[4].ToString("#,0");
            }
            catch
            {

            }
        }

        private void xrTableCell14_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = data[index].Data[5].ToString("#,0");
            }
            catch
            {

            }
        }

        private void xrTableCell15_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = data[index].Data[6].ToString("#,0");
                index++;
            }
            catch
            {

            }
           
        }
    }
}
