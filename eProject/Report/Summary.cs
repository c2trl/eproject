using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class Summary : DevExpress.XtraReports.UI.XtraReport
    {

        dynamic data;
        int index;

        public Summary(dynamic data)
        {
            this.data = data;
            index = 0;
            InitializeComponent();
            DataSource = data.list;
            CreateDataBindings();
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "Year");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Plan");
            xrTableCell3.DataBindings.Add("Text", DataSource, "Office");
            xrTableCell4.DataBindings.Add("Text", DataSource, "BudgetRequest");
            xrTableCell5.DataBindings.Add("Text", DataSource, "BudgetRDPB");
            xrTableCell12.DataBindings.Add("Text", DataSource, "BudgetBB");

            //xrLabel1.Text = string.Format("จำนวน {0} กิจกรรม/แผนงาน", data.plan);
        }

        private void BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Lines[0], out value))
            {
                obj.Text = value.ToString("#,0");
            }
        }

    }
}
