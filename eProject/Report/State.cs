using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class State : DevExpress.XtraReports.UI.XtraReport
    {
        decimal sum;
        dynamic data;
        int index;

        public State(dynamic data)
        {
            this.data = data;
            InitializeComponent();
            DataSource = data.list;
            xrChart1.DataSource = data.list;
            CreateDataBindings();
            sum = 0;
            index = 1;
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "Text");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Count");
            xrTableCell4.DataBindings.Add("Text", DataSource, "Value");

            xrTableCell11.Text = "รวม";

            xrChart1.Series[0].ValueDataMembers[0] = "Count";
            xrChart1.Series[0].ArgumentDataMember = "Text";

            xrLabel1.Text = string.Format("จำนวน {0} โครงการ จำนวน {1} กิจกรรม/แผนงาน", data.sub, data.plan);
            xrTableCell12.Text = data.plan;
            xrTableCell5.Text = data.sum;

        }

       

        private void xrTableCell2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Text, out value))
            {
                obj.Text = value.ToString("#,0");
                sum += value;
            }
            else
            {
                obj.Text = "-";
            }

            obj.NavigateUrl = Utility.SiteUrl + "/Report/Plan?FState=" + index + data.QS;
            index++;
        }

        private void xrTableCell4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Text, out value))
            {
                obj.Text = value.ToString("#,0");
            }
            else
            {
                obj.Text = "-";
            }

            obj.NavigateUrl = Utility.SiteUrl + "/Report/Plan?FState=" + index + data.QS;
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.NavigateUrl = Utility.SiteUrl + "/Report/Plan?FState=" + index + data.QS;
        }
    }
}
