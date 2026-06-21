using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class Region : DevExpress.XtraReports.UI.XtraReport
    {
        decimal Sum1, Sum2, Sum3, Sum4;
        int index;
        dynamic data;

        public Region(dynamic data)
        {
            this.data = data;
            InitializeComponent();
            DataSource = data.list;
            xrChart1.DataSource = data.chart;
            CreateDataBindings();
            Sum1 = 0;
            Sum2 = 0;
            Sum3 = 0;
            Sum4 = 0;
            index = 0;
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "Region");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Count");
            xrTableCell3.DataBindings.Add("Text", DataSource, "BudgetRequest");
            xrTableCell4.DataBindings.Add("Text", DataSource, "BudgetRDPB");
            xrTableCell5.DataBindings.Add("Text", DataSource, "BudgetBB");

            xrTableCell11.Text = "รวม";

            

            xrChart1.Series[0].ValueDataMembers[0] = "Value";
            xrChart1.Series[0].ArgumentDataMember = "Text";

            xrLabel1.Text = string.Format("จำนวน {0} โครงการ จำนวน {1} กิจกรรม/แผนงาน", data.sub, data.plan);

        }

        private void xrTableCell2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Text, out value))
            {
                obj.Text = value.ToString("#,0");
                Sum1 += value;
            }
            else
            {
                obj.Text = "-";
            }
        }

        private void xrTableCell3_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Text, out value))
            {
                obj.Text = value.ToString("#,0");
                Sum2 += value;
            }
            else
            {
                obj.Text = "-";
            }
        }

        private void xrTableCell4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Text, out value))
            {
                obj.Text = value.ToString("#,0");
                Sum3 += value;
            }
            else
            {
                obj.Text = "-";
            }
        }

        private void xrTableCell5_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Text, out value))
            {
                obj.Text = value.ToString("#,0");
                Sum4 += value;
            }
            else
            {
                obj.Text = "-";
            }
        }

        private void xrTableCell12_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = Sum1.ToString("#,0");
        }

        private void xrTableCell13_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = Sum2.ToString("#,0");
        }

        private void xrTableCell14_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = Sum3.ToString("#,0");
        }

        private void xrTableCell15_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = Sum4.ToString("#,0");
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var id = ((dynamic)(data.list as IList)[index]).ID;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.NavigateUrl = Utility.SiteUrl + "/Report/Plan?FRegion=" + id + data.qs;
            obj.Target = "_blank";
            index++;
        }




    }
}
