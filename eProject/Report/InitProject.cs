using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;
using Microsoft.Ajax.Utilities;

namespace eProject.Report
{
    public partial class InitProject : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;
        

        public InitProject(dynamic result)
        {
            this.result = result;
            InitializeComponent();
            DataSource = result.data;
            CreateDataBindings();
            index = 0;
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "Name");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Year");
            xrTableCell3.DataBindings.Add("Text", DataSource, "Royal");
            xrTableCell10.DataBindings.Add("Text", DataSource, "Source");
            xrTableCell11.DataBindings.Add("Text", DataSource, "Type");
            xrTableCell12.DataBindings.Add("Text", DataSource, "Office");
            xrTableCell14.DataBindings.Add("Text", DataSource, "State");


            //xrTableCell11.Text = "รวม";

            xrLabel1.Text = string.Format("จำนวน {0} โครงการ", result.count);
            
        }

        
        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var id = (int)result.data[index].ID;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.NavigateUrl = Utility.SiteUrl + "/InitProject/Save/" + id;
                obj.Target = "_blank";
                index++;

            }
            catch
            {

            }
            

        }

        private void xrTableCell2_BeforePrint_1(object sender, System.Drawing.Printing.PrintEventArgs e)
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
                
            }
            catch
            {

            }
            
        }

        private void xrTableCell10_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                
            }
            catch
            {

            }
           
        }

        private void xrTableCell11_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                
            }
            catch
            {

            }
            
        }

        private void xrTableCell12_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                

                
            }
            catch
            {

            }
            
        }
    }
}
