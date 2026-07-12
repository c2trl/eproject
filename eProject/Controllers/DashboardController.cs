using DevExpress.Skins;
using eProject.Models;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace eProject.Controllers
{
    public class DashboardController : Controller
    {
        static List<Royalty> royals = DB.Table.Royalties.Where(w => w.Code != null).ToList();
        static List<Region> regions = DB.Table.Regions.OrderBy(o => o.Priority).ToList();
        DateTime R9Date = new DateTime(2016, 10, 13);
        // GET: Dashboard

        public ActionResult Index()
        {
            Session["login"] = "index";

            var year = 0;
            if (DateTime.Now.Month > 9)
            {
                year = DateTime.Now.Year + 544;
            }
            else
            {
                year = DateTime.Now.Year + 543;
            }

            year.FiscalDate(out var start, out var end);

            var yearList = new List<SelectListItem>();
            for (int i = 0; i < 20; i++)
            {
                var yearText = (year - i).ToString();
                yearList.Add(new SelectListItem
                {
                    Text = yearText,
                    Value = yearText
                });
            }
            ViewBag.YearList = yearList;

           

            //regions = DB.Table.Regions.OrderBy(o=>o.Priority).ToList();
            //royals = DB.Table.Royalties.Where(w => w.Code != null).ToList();

            DutyData(start, end);
            SpeechData(start, end);
            InitProjectData(year, year);
            PettitionData(DateTime.Now, DateTime.Now);
            ProjectData(year, year);
            PlanData(year, year);
            OffBudgetData(year, year);
            ConferData(start, end);

            return View();
        }

        public ActionResult Duty(int startYear, int endYear)
        {
            var start = new DateTime(startYear - 544, 10, 1);
            var end = new DateTime(endYear - 543, 9, 30);

            //regions = DB.Table.Regions.ToList();
            //royals = DB.Table.Royalties.Where(w => w.Code != null).ToList();
            DutyData(start, end);
            return PartialView();
        }

        private void DutyData(DateTime start, DateTime end)
        {
            var dutyQuery = DB.Table.Duties.Where(w => !w.IsDelete && w.StartDate >= start && w.StartDate <= end);
            ViewBag.Duty = dutyQuery.Count();
            ViewBag.DutySpeech = DB.Table.Speeches.Where(w => w.Duty.StartDate >= start && w.Duty.StartDate <= end).Count();
            var dutyAddressQuery = DB.Table.DutyAddresses.Where(w => w.Duty.IsDelete == false && w.Date >= start && w.Date <= end);
            ViewBag.DutyAddress = dutyAddressQuery.Count();
            var builder = new System.Text.StringBuilder();

            foreach (var item in regions)
            {
                var count = dutyAddressQuery.Where(w => w.Province.RegionID == item.ID).Count();
                builder.Append($"{{ name: '{item.Name}', y: {count} }},");
            }
            ViewBag.DutyRegion = builder.Remove(builder.Length - 1, 1).ToString();
            builder.Clear();

            foreach (var item in royals)
            {
                //var count = DB.Table.DutyAddresses.Where(w => w.Speeches.Any(a => a.RoyalID == item.ID) && w.Date >= start && w.Date <= end).Select(S => S.Duty).Count();

                var count = dutyQuery.Where(w => w.DutyRoyals.Any(a => a.RoyalID == item.ID)).Count();
                builder.Append($"{{ name: '{item.Code}', y: {count}, royal: {item.ID} }},");
            }
            ViewBag.DutyRoyal = builder.Remove(builder.Length - 1, 1).ToString();

            ViewBag.DutyProvince = dutyAddressQuery.Select(s => s.ProvinceID).Distinct().Count();

        }

        public ActionResult Speech(int startYear, int endYear)
        {
            var start = new DateTime(startYear - 544, 10, 1);
            var end = new DateTime(endYear - 543, 9, 30);

            //regions = DB.Table.Regions.ToList();
            //royals = DB.Table.Royalties.Where(w => w.Code != null).ToList();
            SpeechData(start, end);
            return PartialView();
        }

        private void SpeechData(DateTime start, DateTime end)
        {
            var builder = new System.Text.StringBuilder();
            ViewBag.DutySpeech = DB.Table.Speeches.Where(w => w.DutyAddress.Date >= start && w.DutyAddress.Date <= end).Select(s => s.DutyID).Distinct().Count();
            var speechQuery = DB.Table.Speeches.Where(w => w.DutyAddress.Date >= start && w.DutyAddress.Date <= end);
            var speech = speechQuery.Count();
            ViewBag.SpeechTotal = speech;
           
            var speechProject = speechQuery.Where(w=>w.IsProject).Count();

            ViewBag.SpeechProject = speechProject;
            ViewBag.SpeechInfo = speech - speechProject;
            var respond = DB.Table.InitProjectSpeeches.Where(w => w.Speech.Duty.StartDate >= start && w.Speech.Duty.StartDate <= end).Where(w => w.InitProject != null && w.InitProject.State == 3).Count();
            ViewBag.SpeechRespond = respond;
            ViewBag.SpeechRemain = speechProject - respond;


            foreach (var item in regions)
            {
                var count = speechQuery.Where(w => w.DutyAddressID.HasValue && w.DutyAddress.Province.RegionID == item.ID).Count();
                builder.Append($"{{ name: '{item.Name}', y: {count} }},");
            }
            ViewBag.SpeechRegion = builder.Remove(builder.Length - 1, 1).ToString();
            builder.Clear();


            foreach (var item in royals)
            {
                var count = DB.Table.Speeches.Where(w => w.RoyalID == item.ID && w.DutyAddress.Date >= start && w.DutyAddress.Date <= end).Count();
                builder.Append($"{{ name: '{item.Code}', y: {count}, royal: {item.ID} }},");
            }
            ViewBag.SpeechRoyal = builder.Remove(builder.Length - 1, 1).ToString();
        }

        public ActionResult InitProject(int startYear, int endYear)
        {
            //regions = DB.Table.Regions.ToList();
            //royals = DB.Table.Royalties.Where(w => w.Code != null).ToList();
            InitProjectData(startYear, endYear);
            return PartialView();
        }

        private void InitProjectData(int startYear, int endYear)
        {
            var builder = new System.Text.StringBuilder();

            var initQuery = DB.Table.InitProjects.Where(w => w.Year >= startYear && w.Year <= endYear);
            ViewBag.InitTotal = initQuery.Count();
            ViewBag.InitState0 = initQuery.Where(w => w.State == 0).Count();
            ViewBag.InitState1 = initQuery.Where(w => w.State == 1).Count();
            ViewBag.InitState2 = initQuery.Where(w => w.State == 2).Count();
            ViewBag.InitState3 = initQuery.Where(w => w.State == 3).Count();

            foreach (var item in regions)
            {
                var count = initQuery.Where(w => w.ProvinceID.HasValue && w.Province.RegionID == item.ID).Count();
                builder.Append($"{{ name: '{item.Name}', y: {count} }},");
            }
            ViewBag.InitRegion = builder.Remove(builder.Length - 1, 1).ToString();
            builder.Clear();

            foreach (var item in royals)
            {
                var count = DB.Table.InitProjects.Where(w => w.Year >= startYear && w.Year <= endYear && w.RoyalID == item.ID).Count();
                builder.Append($"{{ name: '{item.Code}', y: {count} }},");
            }
            ViewBag.InitRoyal = builder.Remove(builder.Length - 1, 1).ToString();
        }

        public ActionResult Project(int startYear, int endYear)
        {
            //regions = DB.Table.Regions.ToList();
            //royals = DB.Table.Royalties.Where(w => w.Code != null).ToList();
            ProjectData(startYear, endYear);
            return PartialView();
        }

        private void ProjectData(int startYear, int endYear)
        {
            var builder = new System.Text.StringBuilder();
            var projectQuery = DB.Table.AllProjects.Where(w=>!w.IsDelete);
            ViewBag.ProjectTotal = projectQuery.Count();
            foreach (var item in regions)
            {
                var count = projectQuery.Where(w => w.ProvinceID.HasValue && w.Province.RegionID == item.ID).Count();
                builder.Append($"{{ name: '{item.Name}', y: {count} }},");
            }
            ViewBag.ProjectRegion = builder.Remove(builder.Length - 1, 1).ToString();
            builder.Clear();

            var reportQuery = DB.Table.Tracks.Where(w => w.Year >= startYear && w.Year <= endYear);
            foreach (var item in regions)
            {
                var count = reportQuery.Where(w => w.AllProject.ProvinceID.HasValue && w.AllProject.Province.RegionID == item.ID).Count();
                builder.Append($"{{ name: '{item.Name}', y: {count} }},");
            }
            ViewBag.ProjectReport = builder.Remove(builder.Length - 1, 1).ToString();
        }

        public ActionResult Petition(int startYear, int endYear)
        {
            var start = new DateTime(startYear - 544, 10, 1);
            var end = new DateTime(endYear - 543, 9, 30);

            //regions = DB.Table.Regions.ToList();
            //royals = DB.Table.Royalties.Where(w => w.Code != null).ToList();
            //PettitionData(startYear, endYear);
            PettitionData(start, end);

            return PartialView();
        }

        private void PettitionData(DateTime startYear, DateTime endYear)
        {
            var builder = new System.Text.StringBuilder();
            var pIn = DB.Table.Petitions.Where(w => w.RoyalBookDate >= startYear && w.RoyalBookDate <= endYear).Select(s => new { s.Province.RegionID, s.RoyalBookDate }).ToList();
            var pOut = DB.Table.Petitions.Where(w => w.RoyalBookDate >= startYear && w.RoyalBookDate <= endYear && w.LastStep >= 13).Select(s => new { s.Province.RegionID, s.RoyalBookDate }).ToList();
            var pInCount = pIn.Count();
            var pOutCount = pOut.Count();
            ViewBag.PetitionTotal = pInCount;
            builder.Append($"{{ name: 'ฎีกาอยู่ระหว่างดำเนินการ', y: {pInCount - pOutCount} }},");
            builder.Append($"{{ name: 'ฎีกาออก', y: {pOutCount} }}");
            ViewBag.PetitionSummary = builder.ToString();
            builder.Clear();

            var r9Count = pIn.Where(w => w.RoyalBookDate < R9Date).Count();
            builder.Append($"{{ name: 'รัชกาลที่ 10', y: {pInCount - r9Count} }},");
            builder.Append($"{{ name: 'รัชกาลที่ 9', y: {r9Count} }}");
            ViewBag.PetitionRoyal = builder.ToString();
            builder.Clear();

            var sbIn = new System.Text.StringBuilder();
            var sbOut = new System.Text.StringBuilder();

            sbIn.Append("{name: 'ฎีกาเข้า',data: [");
            sbOut.Append("{name: 'ฎีกาออก',data: [");
            builder.Append("{name: 'ฎีกาที่อยู่ระหว่างดำเนินการ',data: [");
            foreach (var item in regions)
            {
                pInCount = pIn.Where(w => w.RegionID == item.ID).Count();
                pOutCount = pOut.Where(w => w.RegionID == item.ID).Count();
                sbIn.Append($"{pInCount},");
                sbOut.Append($"{pOutCount},");
                builder.Append($"{pInCount - pOutCount},");
            }
            ViewBag.Region = string.Join(",", regions.Select(s => $"'{s.Name}'"));
            ViewBag.PetitionRegion = $"{sbIn.Remove(sbIn.Length - 1, 1).ToString()}]}},{sbOut.Remove(sbOut.Length - 1, 1).ToString()}]}},{builder.Remove(builder.Length - 1, 1).ToString()}]}}";
            builder.Clear();
        }

        public ActionResult Plan(int startYear, int endYear)
        {
            
            //regions = DB.Table.Regions.ToList();
            //royals = DB.Table.Royalties.Where(w => w.Code != null).ToList();
            PlanData(startYear, endYear);

            return PartialView();
        }

        private void PlanData(int startYear, int endYear)
        {
            var builder = new System.Text.StringBuilder();

            ViewBag.PlanSubTotal = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.SubProjectID.HasValue == true).Select(s => s.SubProjectID).Distinct().Count();

            var result = new List<TextValue>();

            var summaryQuery = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false).Select(s => s.MinBudget.HasValue ? s.MinBudget : s.DepBudget);
            var sum = summaryQuery.Sum(s => s);
            result.Add(new TextValue
            {
                Text = "อยู่ระหว่างการพิจารณา",
                Value = sum.HasValue ? sum.Value : 0,
                Count = summaryQuery.Count()
            });


            summaryQuery = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.SubProjectID.HasValue == true).Select(s => s.RDPBBudget);
            sum = summaryQuery.Sum(s => s);
            result.Add(new TextValue
            {
                Text = "อนุมัติ",
                Value = sum.HasValue ? sum.Value : 0,
                Count = summaryQuery.Count()
            });

            summaryQuery = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.StateRefuse.HasValue == true).Select(s => s.MinBudget.HasValue ? s.MinBudget : s.DepBudget);
            sum = summaryQuery.Sum(s => s);
            result.Add(new TextValue
            {
                Text = "ปฏิเสธ",
                Value = sum.HasValue ? sum.Value : 0,
                Count = summaryQuery.Count()
            });

            ViewBag.PlanSummary = result;

            //var query = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false).Select(s => s.MinBudget.HasValue ? s.MinBudget : s.DepBudget);
            //var pcount = query.Count();
            //var psum = pcount;
            //builder.Append($"{{ name: 'อยู่ระหว่างพิจารณา', y: {pcount} }},");

            //query = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.SubProjectID.HasValue == true).Select(s => s.RDPBBudget);
            //pcount = query.Count();
            //psum += pcount;
            //builder.Append($"{{ name: 'อนุมัติ', y: {pcount} }},");
            //ViewBag.PlanApproveTotal = pcount;
            //ViewBag.PlanSubApproveTotal = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.SubProjectID.HasValue == true).Select(s => s.SubProjectID).Distinct().Count();
            //query = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.StateRefuse.HasValue == true).Select(s => s.MinBudget.HasValue ? s.MinBudget : s.DepBudget);
            //pcount = query.Count();
            //psum += pcount;
            //builder.Append($"{{ name: 'ชะลอ/ปฏิเสธ', y: {pcount} }}");

            //ViewBag.PlanTotal = psum;
            //ViewBag.PlanApprove = builder.ToString();
            //builder.Clear();
            var pcount = 0;
            var approveQuery = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.SubProjectID.HasValue == true);
            pcount = approveQuery.Where(w => !w.BBBudget.HasValue).Count();
            builder.Append($"{{ name: 'อยู่ระหว่าง สงป.พิจารณาอนุมัติ', y: {pcount} }},");

            pcount = approveQuery.Where(w => w.BBBudget.HasValue).Count();
            builder.Append($"{{ name: 'อยู่ระหว่างดำเนินการ', y: {pcount} }},");

            pcount = approveQuery.Where(w => w.Complete == 100).Count();
            builder.Append($"{{ name: 'โครงการแล้วเสร็จ', y: {pcount} }}");

            ViewBag.PlanState = builder.ToString();
            builder.Clear();

            var subQuery = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.SubProjectID.HasValue == true).Select(s => s.SubProject);
            foreach (var item in regions)
            {
                var count = subQuery.Where(w => w.ProvinceID.HasValue && w.Province.RegionID == item.ID).Count();
                builder.Append($"{{ name: '{item.Name}', y: {count} }},");
            }
            ViewBag.PlanSubRegion = builder.Remove(builder.Length - 1, 1).ToString();
            builder.Clear();

            var progressQuery = DB.Table.Plans.Where(p => p.Year >= startYear && p.Year <= endYear && p.SubProjectID.HasValue == true && p.BBBudget.HasValue);
            pcount = progressQuery.Where(w => w.State == -1).Count();
            builder.Append($"{{ name: 'ต่ำกว่าแผน', y: {pcount} }},");

            pcount = progressQuery.Where(w => w.State == 0).Count();
            builder.Append($"{{ name: 'ตามแผน', y: {pcount} }},");

            pcount = approveQuery.Where(w => w.Complete == 1).Count();
            builder.Append($"{{ name: 'แล้วเสร็จ', y: {pcount} }}");

            ViewBag.PlanProgress = builder.ToString();
        }

        public ActionResult Other(int startYear, int endYear)
        {
            var start = new DateTime(startYear - 544, 10, 1);
            var end = new DateTime(endYear - 543, 9, 30);

            var regions = DB.Table.Regions.ToList();
            var royals = DB.Table.Royalties.Where(w => w.Code != null).ToList();
            OffBudgetData(startYear, endYear);
            ConferData(start, end);
            return View();
        }

        private void OffBudgetData(int startYear, int endYear)
        {
            var builder = new System.Text.StringBuilder();

            var offQuery = DB.Table.OffBudgetProjectAddresses.Where(w => w.OffBudgetProject.Year >= startYear && w.OffBudgetProject.Year <= endYear);
            foreach (var item in regions)
            {
                var count = offQuery.Where(w => w.ProvinceID.HasValue && w.Province.RegionID == item.ID).Count();
                builder.Append($"{{ name: '{item.Name}', y: {count} }},");
            }
            ViewBag.ProjectOff = builder.Remove(builder.Length - 1, 1).ToString();

        }

        private void ConferData(DateTime start, DateTime end)
        {
            var builder = new System.Text.StringBuilder();
            var conferQuery = DB.Table.Confers.Where(w => w.ProjectDate >= start && w.ProjectDate <= end);
            foreach (var item in royals)
            {
                var count = conferQuery.Where(w => w.RoyalID == item.ID).Count();
                builder.Append($"{{ name: '{item.Code}', y: {count} }},");
            }
            ViewBag.ConferRoyal = builder.Remove(builder.Length - 1, 1).ToString();
            builder.Clear();

            foreach (var item in regions)
            {
                var count = conferQuery.Where(w => w.Province.RegionID == item.ID).Count();
                builder.Append($"{{ name: '{item.Name}', y: {count} }},");
            }
            ViewBag.ConferRegion = builder.Remove(builder.Length - 1, 1).ToString();

        }

        [Route("benefit")]
        public ActionResult Track()
        {
            ViewBag.Title = "ระบบฐานข้อมูลการติดตามการใช้ประโยชน์ของโครงการอันเนื่องมาจากพระราชดำริ";
            Session["login"] = "track";
            var year = 0;
            if (DateTime.Now.Month > 9)
            {
                year = DateTime.Now.Year + 544;
            }
            else
            {
                year = DateTime.Now.Year + 543;
            }

            var yearList = new List<SelectListItem>();
            for (int i = 0; i < 20; i++)
            {
                var yearText = (year - i).ToString();
                yearList.Add(new SelectListItem
                {
                    Text = yearText,
                    Value = yearText
                });
            }
            ViewBag.YearList = yearList;

            TrackData(year);

            return View();
        }

        
        public ActionResult TrackYear(int year)
        {
            TrackData(year);
            return PartialView();
        }

        private void TrackData(int startYear)
        {
           

            //year.FiscalDate(out var start, out var end);
            var tracks = DB.Table.Tracks.Where(w => w.Year ==  startYear).OrderByDescending(o => o.UpdateDate).ToList();

            StringBuilder builder = new StringBuilder();
            var projects = DB.Table.AllProjects.Where(w => !w.IsDelete).ToList();

            ViewBag.Report = $"{{ name: 'จำนวนโครงการ', y: {projects.Count()} }},{{ name: 'จำนวนโครงการที่รายงาน', y: {tracks.Count()} }}";

            var sbAll = new StringBuilder();
            sbAll.Append("{name: 'จำนวนโครงการ',data: [");

            var sbProblem = new StringBuilder();
            sbProblem.Append("{name: 'จำนวนโครงการที่เกิดปัญหา',data: [");

            var sbReport = new StringBuilder();
            sbReport.Append("{name: 'จำนวนโครงการที่รายงาน',data: [");

            foreach (var item in regions)
            {
                var data = tracks.Where(w => w.AllProject.ProvinceID.HasValue && w.AllProject.Province.RegionID == item.ID).ToList();
                var problem = data.Where(w => !string.IsNullOrEmpty(w.Problem)).Count();
                var all = projects.Where(w => w.ProvinceID.HasValue && w.Province.RegionID == item.ID).Count();

                sbAll.Append($"{all},");
                sbReport.Append($"{data.Count},");
                sbProblem.Append($"{problem},");

                //builder.Append($"{{ name: '{item.Name}' ,data: [{data.Count()},{problem}] }},");
            }
            ViewBag.Region = string.Join(",", regions.Select(s => $"'{s.Name}'"));
            ViewBag.TrackRegion = $"{sbAll.Remove(sbAll.Length - 1, 1).ToString()}]}},{sbReport.Remove(sbReport.Length - 1, 1).ToString()}]}},{sbProblem.Remove(sbProblem.Length - 1, 1).ToString()}]}}";

            ViewBag.Update = tracks.Take(10).Select(s => new {
                Date = s.UpdateDate.ToDate(),
                s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Office = s.AllProject.ReportOfficetID.HasValue ? s.AllProject.Office.Name : "",
                Text = s.BenefitAbstract
            }).ToList().ToExpando();

            ViewBag.Problem = tracks.Where(w => !string.IsNullOrEmpty(w.Problem)).Take(10).Select(s => new {
                Date = s.UpdateDate.ToDate(),
                s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Office = s.AllProject.ReportOfficetID.HasValue ? s.AllProject.Office.Name : "",
                Text = s.Problem
            }).ToList().ToExpando();
        }
    }
}