using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;
using Microsoft.Ajax.Utilities;

namespace eProject.Report
{
    public partial class Confer : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;
        

        public Confer(dynamic result)
        {
            this.result = result;
            InitializeComponent();
            DataSource = result.data;
            CreateDataBindings();
            index = 0;
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "Royal");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Name");
            xrTableCell3.DataBindings.Add("Text", DataSource, "PetitionNumber");
            xrTableCell10.DataBindings.Add("Text", DataSource, "ProjectDate");
            xrTableCell11.DataBindings.Add("Text", DataSource, "Province");
            //xrTableCell4.DataBindings.Add("Text", DataSource, "BudgetRDPB");
            //xrTableCell5.DataBindings.Add("Text", DataSource, "BudgetBB");

            //xrTableCell11.Text = "รวม";

            xrLabel1.Text = string.Format("จำนวน {0} พระราชกรณียกิจ", result.count);
            
        }

        
        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var id = (int)result.data[index].ID;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.NavigateUrl = Utility.SiteUrl + "/Confer/Save/" + id;
                obj.Target = "_blank";
            }
            catch
            {

            }
            

        }

        private void xrTableCell2_BeforePrint_1(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                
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
               
            }
            catch
            {

            }
            
        }

        private void xrTableCell10_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = result.data[index].ProjectDate.ToString("dd/MM/yyyy");
            }
            catch
            {

            }
           
        }

        private void xrTableCell11_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                index++;
            }
            catch
            {

            }
            
        }

       
    }
}
