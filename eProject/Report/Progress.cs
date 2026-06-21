using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class Progress : DevExpress.XtraReports.UI.XtraReport
    {

        dynamic data;
        int index;

        public Progress(dynamic data)
        {
            this.data = data;
            index = 0;
            InitializeComponent();
            DataSource = data.list;
            CreateDataBindings();
        }

        void CreateDataBindings()
        {

            xrTableCell1.DataBindings.Add("Text", DataSource, "Project");
            xrTableCell2.DataBindings.Add("Text", DataSource, "Plan");
            xrTableCell3.DataBindings.Add("Text", DataSource, "Province");
            xrTableCell4.DataBindings.Add("Text", DataSource, "Year");
            xrTableCell5.DataBindings.Add("Text", DataSource, "Complete");
            xrTableCell12.DataBindings.Add("Text", DataSource, "State");

            xrLabel1.Text = string.Format("จำนวน {0} โครงการ จำนวน {1} กิจกรรม/แผนงาน", data.sub, data.plan);

        }

        private void xrTableCell5_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Lines[0], out value))
            {
                obj.Text = value.ToString("#,0");
            }
        }

        private void xrTableCell2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                var id = ((dynamic)(data.list as IList)[index]).ID;
                var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                obj.NavigateUrl = Utility.SiteUrl + "/Project/SubProjectSave/" + id;
                obj.Target = "_blank";
                index++;
            }
            catch
            {

            }
           
        }


      

     

    }
}
