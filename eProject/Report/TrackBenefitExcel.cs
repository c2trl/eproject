using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class TrackBenefitExcel : DevExpress.XtraReports.UI.XtraReport
    {
        int index;
        dynamic result;

        public TrackBenefitExcel(dynamic result)
        {
            this.result = result;
            InitializeComponent();
            DataSource = result.data;
            CreateDataBindings();
            index = -1;
        }

        void CreateDataBindings()
        {
            xrTableCell1.DataBindings.Add("Text", DataSource, "Code4810");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Project"); 
            xrTableCell3.DataBindings.Add("Text", DataSource, "Province");
            xrTableCell4.DataBindings.Add("Text", DataSource, "Region");
            //xrTableCell5.DataBindings.Add("Text", DataSource, "BenefitAreaRainy");
            //xrTableCell13.DataBindings.Add("Text", DataSource, "BenefitAreaSummer");
            //xrTableCell14.DataBindings.Add("Text", DataSource, "BenefitVillage");
            //xrTableCell15.DataBindings.Add("Text", DataSource, "BenefitHouseHold");
            //xrTableCell20.DataBindings.Add("Text", DataSource, "BenefitCitizen");
            //xrTableCell21.DataBindings.Add("Text", DataSource, "Capacity");
            //xrTableCell22.DataBindings.Add("Text", DataSource, "BenefitAreaRainy2");
            //xrTableCell23.DataBindings.Add("Text", DataSource, "BenefitAreaSummer2");
            //xrTableCell24.DataBindings.Add("Text", DataSource, "BenefitVillage2");
            //xrTableCell25.DataBindings.Add("Text", DataSource, "BenefitHouseHold2");
            //xrTableCell26.DataBindings.Add("Text", DataSource, "BenefitCitizen2");
            //xrTableCell27.DataBindings.Add("Text", DataSource, "Capacity2");
            xrTableCell28.DataBindings.Add("Text", DataSource, "Problem");
            xrLabel1.Text = string.Format("จำนวน {0} โครงการ", result.count);
            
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

        private void xrTableCell5_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitAreaRainy as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell13_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitAreaSummer as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell14_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitVillage as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell15_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitHouseHold as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell20_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitCitizen as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell21_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].Capacity as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell22_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitAreaRainy2 as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell23_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitAreaSummer2 as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell24_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitVillage2 as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell25_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitHouseHold2 as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell26_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].BenefitCitizen2 as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

        private void xrTableCell27_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var value = result.data[index].Capacity2 as int?;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.Text = $"{(value.HasValue ? value.Value.ToString("#,0") : "-")}";
            }
            catch
            {

            }
            
        }

    }
}
