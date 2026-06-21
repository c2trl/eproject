using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class PlanExcel : DevExpress.XtraReports.UI.XtraReport
    {

        dynamic data;
        int index;

        public PlanExcel(dynamic data)
        {
            this.data = data;
            index = 0;
            InitializeComponent();
            DataSource = data.list;
            CreateDataBindings();
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "Plan");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Office");
            xrTableCell3.DataBindings.Add("Text", DataSource, "Province");
            xrTableCell4.DataBindings.Add("Text", DataSource, "Year");
            xrTableCell5.DataBindings.Add("Text", DataSource, "Budget");
            xrTableCell12.DataBindings.Add("Text", DataSource, "RDPBBudget");
            xrTableCell13.DataBindings.Add("Text", DataSource, "BBBudget");
            xrTableCell14.DataBindings.Add("Text", DataSource, "BBApprove");
            xrTableCell15.DataBindings.Add("Text", DataSource, "Complete");
            xrTableCell20.DataBindings.Add("Text", DataSource, "State");
            xrTableCell23.DataBindings.Add("Text", DataSource, "File");
            xrTableCell24.DataBindings.Add("Text", DataSource, "Activity");

            xrLabel1.Text = string.Format("จำนวน {0} กิจกรรม/แผนงาน", data.plan);
        }

        private void xrTableCell5_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //decimal value;
            //var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            //if (decimal.TryParse(obj.Lines[0], out value))
            //{
            //    obj.Text = value.ToString("#,0");
            //}
        }

        private void xrTableCell2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
           
        }

		private void xrTableCell15_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
		{
            var list = (data.list as IList);
            if (list.Count != 0)
            {
                var id = ((dynamic)(data.list as IList)[index]).ID;
                var obj = sender as XRTableCell;
                obj.NavigateUrl = Utility.SiteUrl + "/Project/SubProjectSave/" + id;
                obj.Target = "_blank";
                //index++;
            }
        }

		private void xrTableCell16_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
		{
            var list = (data.list as IList);
            if (list.Count != 0)
            {
                var porgress = ((dynamic)(data.list as IList)[index]).Progres;

                var obj = sender as XRTableCell;
                obj.Text = porgress != null ? (porgress as Models.PlanQuarter).Detail :  "";

                index++;

            }
        }
	}
}
