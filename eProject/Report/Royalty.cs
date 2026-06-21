using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Linq;

namespace eProject.Report
{
    public partial class Royalty : DevExpress.XtraReports.UI.XtraReport
    {

        int index;
        dynamic data;
        decimal Sum1, Sum2;

        public Royalty(dynamic data)
        {
            this.data = data;
            InitializeComponent();
            DataSource = data.list;
            CreateDataBindings();
        }

        void CreateDataBindings()
        {
            Sum1 = 0;
            Sum2 = 0;
            xrTableCell1.DataBindings.Add("Text", DataSource, "Royalty");
            //xrTableCell2.DataBindings.Add("Text", DataSource, "Idea");
            xrTableCell3.DataBindings.Add("Text", DataSource, "SubProject");
            xrTableCell10.DataBindings.Add("Text", DataSource, "Plan");

            xrLabel1.Text = string.Format("จำนวน {0} โครงการ จำนวน {1} กิจกรรม/แผนงาน", data.sub, data.plan);

        }

        private void xrTableCell3_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Lines[0], out value))
            {
                obj.Text = value.ToString("#,0");
                Sum1 += value;
            }
        }

        private void xrTableCell10_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            decimal value;
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            if (decimal.TryParse(obj.Lines[0], out value))
            {
                obj.Text = value.ToString("#,0");
                Sum2 += value;
            }
        }

        private void xrTableCell11_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = Sum1.ToString("#,0");
        }


        private void xrTableCell9_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
            obj.Text = Sum2.ToString("#,0");
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

            var list = (data.list as IList);
            if (list.Count != 0)
            {
                var id = ((dynamic)list[index]).ID;
                //var idea = ((dynamic)list[index]).IdeaID;
                //var obj = sender as DevExpress.XtraReports.UI.XRTableCell;
                //obj.NavigateUrl = Utility.SiteUrl + "/Report/Plan?FRoyalty=" + id + "&FIdea=" + idea + data.qs;
                //obj.Target = "_blank";
                index++;
            }
            
        }


      


      

     

    }
}
