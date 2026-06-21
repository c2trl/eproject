using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;
using Microsoft.Ajax.Utilities;

namespace eProject.Report
{
    public partial class Duty : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;
        bool isColor = true;
        Color grayColor = Color.FromArgb(234, 234, 234);
        Color whiteColor = Color.FromArgb(255, 255, 255);
        int lastID = 0;
        

        public Duty(dynamic result)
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
            xrTableCell2.DataBindings.Add("Text", DataSource, "Date");
            xrTableCell3.DataBindings.Add("Text", DataSource, "Location");
            xrTableCell10.DataBindings.Add("Text", DataSource, "Province");
            xrTableCell11.DataBindings.Add("Text", DataSource, "IsSpeech");
            xrTableCell12.DataBindings.Add("Text", DataSource, "IsProject");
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
                obj.NavigateUrl = Utility.SiteUrl + "/Duty/Save/" + id;
                obj.Target = "_blank";

                if (lastID != id)
                {
                    lastID = id;
                    isColor = !isColor;
                }

                if (isColor)
                {
                    obj.BackColor = grayColor;
                }
                else
                {
                    obj.BackColor = whiteColor;
                }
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
                obj.Text = result.data[index].Date.ToString("dd/MM/yyyy");
                if (isColor)
                {
                    obj.BackColor = grayColor;
                }
                else
                {
                    obj.BackColor = whiteColor;
                }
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
                if (isColor)
                {
                    obj.BackColor = grayColor;
                }
                else
                {
                    obj.BackColor = whiteColor;
                }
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
                if (isColor)
                {
                    obj.BackColor = grayColor;
                }
                else
                {
                    obj.BackColor = whiteColor;
                }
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
                if (isColor)
                {
                    obj.BackColor = grayColor;
                }
                else
                {
                    obj.BackColor = whiteColor;
                }
            }
            catch
            {

            }
            
        }

        private void xrTableCell12_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                if (isColor)
                {
                    obj.BackColor = grayColor;
                }
                else
                {
                    obj.BackColor = whiteColor;
                }

                index++;
            }
            catch
            {

            }
            
        }
    }
}
