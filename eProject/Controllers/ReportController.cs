using DevExpress.Entity.Model.Metadata;
using DevExpress.XtraReports.UI;
using eProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace eProject.Controllers
{
    public class ReportController : Controller
    {
        // GET: Report
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult Department(int ID)
        {
            var result = DB.Table.Offices.Where(o => o.Parent == ID).Select(p => new { value = p.ID, text = p.Name }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Province(int ID)
        {
            var result = DB.Table.Provinces.Where(p => p.RegionID == ID).Select(p => new { value = p.ID, text = p.Name }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult State()
        {
            var result = new List<TextValue>();
            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            var ListYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListYear;
            ViewBag.EYear = ListYear;
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = DB.Table.Plans.Where(p => p.Year == year && p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false).Select(s => s.MinBudget.HasValue ? s.MinBudget : s.DepBudget);
            var sum = query.Sum(s => s);
            result.Add(new TextValue
            {
                Text = "อยู่ระหว่างการพิจารณา",
                Value = sum.HasValue ? sum.Value : 0,
                Count = query.Count()
            });


            query = DB.Table.Plans.Where(p => p.Year == year && p.SubProjectID.HasValue == true).Select(s => s.RDPBBudget);
            sum = query.Sum(s => s);
            result.Add(new TextValue
            {
                Text = "อนุมัติ",
                Value = sum.HasValue ? sum.Value : 0,
                Count = query.Count()
            });

            query = DB.Table.Plans.Where(p => p.Year == year && p.StateRefuse.HasValue == true).Select(s => s.MinBudget.HasValue ? s.MinBudget : s.DepBudget);
            sum = query.Sum(s => s);
            result.Add(new TextValue
            {
                Text = "ปฏิเสธ",
                Value = sum.HasValue ? sum.Value : 0,
                Count = query.Count()
            });

            var scount = DB.Table.Plans.Where(p => p.Year == year && p.SubProjectID.HasValue == true).Select(s => s.SubProjectID).Distinct().Count();
            var pcount = result.Sum(r => (Double)r.Count).ToString("#,0");
            Session["State"] = new { list = result, plan = pcount , sub = scount , sum = result.Sum(r => r.Value).ToString("#,0"), QS = string.Format("&FSYear={0}&FEYear={0}", year) };

            return View();
        }

        [HttpPost]
        public ActionResult State(FormCollection form)
        {

            var result = new List<TextValue>();
   
            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            string QS = "";
            var filter = CreateQueryPlan(form, out QS);
            var plan = DB.Table.Plans.Where(filter);
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            var query = plan.Where(p => p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false).Select(s => s.MinBudget.HasValue ? s.MinBudget : s.DepBudget);
            var sum = query.Sum(s => s);
            result.Add(new TextValue
            {
                Text = "อยู่ระหว่างการพิจารณา",
                Value = sum.HasValue ? sum.Value : 0,
                Count = query.Count()
            });

            query = plan.Where(p => p.SubProjectID.HasValue == true).Select(s => s.RDPBBudget);
            sum = query.Sum(s => s);
            result.Add(new TextValue
            {
                Text = "อนุมัติ",
                Value = sum.HasValue ? sum.Value : 0,
                Count = query.Count()
            });

            query = plan.Where(p =>  p.StateRefuse.HasValue == true).Select(s => s.MinBudget.HasValue ? s.MinBudget : s.DepBudget);
            sum = query.Sum(s => s);
            result.Add(new TextValue
            {
                Text = "ปฏิเสธ",
                Value = sum.HasValue ? sum.Value : 0,
                Count = query.Count()
            });



            var pcount = result.Sum(r => (Double)r.Count).ToString("#,0");
            Session["State"] = new { list = result, plan = pcount, sub = scount, sum = result.Sum(r => r.Value).ToString("#,0"), QS  = QS };

            return View();
        }


        public ActionResult StateSubProject()
        {
            var result = new List<TextValue>();
            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            var ListYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListYear;
            ViewBag.EYear = ListYear;
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            //List<int> sub;
            var data = DB.Table.SubProjects.Where(p => p.Year == year).ToList();
            var x = data.Where(w => w.Plans.Count > 0).Count();
            result.Add(new TextValue
            {
                Text = "อยู่ระหว่างหน่วยงานขออนุมัติเงินงวด",
                Value = data.Where(w=>w.State == -1 && w.DateSendBB.HasValue == false).Count()
            });
            
            result.Add(new TextValue
            {
                Text = "อยู่ระหว่างสงป.พิจารณาอนุมัติเงินงวด",
                Value = data.Where(w=>w.State == -1 && w.DateSendBB.HasValue == true).Count()
            });

            result.Add(new TextValue
            {
                Text = "อยู่ระหว่างดำเนินการ",
                Value = data.Where(w => w.State == 0).Count()
            });

            result.Add(new TextValue
            {
                Text = "โครงการแล้วเสร็จ",
                Value = data.Where(w => w.State == 1).Count()
            });

            var plan = data.Select(s => s.Plans.Count()).Sum();
            var count = result.Sum(r => r.Value).ToString("#,0");

            Session["StateSubProject"] = new { list = result, count = count, plan = plan, QS = string.Format("&FSYear={0}&FEYear={0}", year) };

            return View();
        }

        [HttpPost]
        public ActionResult StateSubProject(FormCollection form)
        {

            var result = new List<TextValue>();

            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            string QS = "";
            var filter = CreateQuerySubProject(form, out QS);
            var data = DB.Table.SubProjects.Where(filter).ToList();

            result.Add(new TextValue
            {
                Text = "อยู่ระหว่างหน่วยงานขออนุมัติเงินงวด",
                Value = data.Where(w => w.State == -1 && w.DateSendBB.HasValue == false).Count()
            });

            result.Add(new TextValue
            {
                Text = "อยู่ระหว่างสงป.พิจารณาอนุมัติเงินงวด",
                Value = data.Where(w => w.State == -1 && w.DateSendBB.HasValue == true).Count()
            });

            result.Add(new TextValue
            {
                Text = "อยู่ระหว่างดำเนินการ",
                Value = data.Where(w => w.State == 0 ).Count()
            });

            result.Add(new TextValue
            {
                Text = "โครงการแล้วเสร็จ",
                Value = data.Where(w => w.State == 1).Count()
            });

            var count = result.Sum(r => r.Value).ToString("#,0");
            var plan = data.Select(s => s.Plans.Count()).Sum();

            Session["StateSubProject"] = new { list = result, count = count, plan = plan, QS = QS };

            return View();
        }


        public ActionResult SubProject()
        {
            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            var ListYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListYear;
            ViewBag.EYear = ListYear;
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.State = new List<SelectListItem>
            {
                new SelectListItem { Text="ทั้งหมด" , Value="" },
                new SelectListItem { Text="อยู่ระหว่างหน่วยงานขออนุมัติเงินงวด" , Value="1" },
                new SelectListItem { Text="อยู่ระหว่างสงป.พิจารณาอนุมัติเงินงวด" , Value="2" },
                new SelectListItem { Text="อยู่ระหว่างดำเนินการ" , Value="3" },
                new SelectListItem { Text="โครงการแล้วเสร็จ" , Value="4" },
            };

            var query = LinqQuery.ConditionTrue<SubProject>();

            if (Request.QueryString["FState"] != null)
            {
                (ViewBag.State as List<SelectListItem>).Select(Request.QueryString["FState"]);

                if (Request.QueryString["FState"] == "1")
                {
                    query = query.And(w => w.State == -1 && w.DateSendBB.HasValue == false);
                }
                if (Request.QueryString["FState"] == "2")
                {
                    query = query.And(w => w.State == -1 && w.DateSendBB.HasValue == true);
                }
                if (Request.QueryString["FState"] == "3")
                {
                    query = query.And(w => w.State == 0);
                }
                if (Request.QueryString["FState"] == "4")
                {
                    query = query.And(w => w.State == 1);
                }
            }

            if (Request.QueryString["FSYear"] != null)
            {
                (ViewBag.SYear as List<SelectListItem>).Select(Request.QueryString["FSYear"]);
                query = query.And(w => w.Year >= Request.QueryString["FSYear"].ToInt());
            }

            if (Request.QueryString["FEYear"] != null)
            {
                (ViewBag.EYear as List<SelectListItem>).Select(Request.QueryString["FEYear"]);
                query = query.And(w => w.Year <= Request.QueryString["FEYear"].ToInt());
            }



            var result = DB.Table.SubProjects.Where(query).OrderBy(o => o.Project.Name).OrderByDescending(s => s.Year).ToList().Select(s => new
            {
                Name = s.Name,
                Project = s.ProjectID.HasValue ? s.Project.Name : "",
                Type = s.ProjectType.Name,
                Province = s.ProvinceID.HasValue ? s.Province.Name : "",
                Year = s.Year,
                State = s.State == -1 && s.DateSendBB.HasValue == false ? "อยู่ระหว่างหน่วยงานขออนุมัติเงินงวด"
                            : s.State == -1 && s.DateSendBB.HasValue == true ? "อยู่ระหว่างสงป.พิจารณาอนุมัติเงินงวด"
                            : s.State == 0 ? "อยู่ระหว่างดำเนินการ"
                            :  "โครงการแล้วเสร็จ"
            }).ToList();

            Session["SubProject"] = new { list = result, count = result.Count()};

            return View();
        }

        [HttpPost]
        public ActionResult SubProject(FormCollection form)
        {

            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.State = new List<SelectListItem>
            {
                new SelectListItem { Text="ทั้งหมด" , Value="" },
                new SelectListItem { Text="อยู่ระหว่างหน่วยงานขออนุมัติเงินงวด" , Value="1" },
                new SelectListItem { Text="อยู่ระหว่างสงป.พิจารณาอนุมัติเงินงวด" , Value="2" },
                new SelectListItem { Text="อยู่ระหว่างดำเนินการ" , Value="3" },
                new SelectListItem { Text="โครงการแล้วเสร็จ" , Value="4" },
            };

            var query = LinqQuery.ConditionTrue<SubProject>();

            if (form["FState"] != null)
            {
                (ViewBag.State as List<SelectListItem>).Select(form["FState"]);

                if (form["FState"] == "1")
                {
                    query = query.And(w => w.State == -1 && w.DateSendBB.HasValue == false);
                }
                if (form["FState"] == "2")
                {
                    query = query.And(w => w.State == -1 && w.DateSendBB.HasValue == true);
                }
                if (form["FState"] == "3")
                {
                    query = query.And(w => w.State == 0);
                }
                if (form["FState"] == "4")
                {
                    query = query.And(w => w.State == 1);
                }
            }

            if (form["FSYear"] != null)
            {
                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);
                query = query.And(w => w.Year >= form["FSYear"].ToInt());
            }

            if (form["FEYear"] != null)
            {
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
                query = query.And(w => w.Year <= form["FEYear"].ToInt());
            }

            var result = DB.Table.SubProjects.Where(query).OrderBy(o => o.Project.Name).OrderByDescending(s => s.Year).ToList().Select(s => new
            {
                Name = s.Name,
                Project = s.Project.Name,
                Type = s.ProjectType.Name,
                Province = s.ProvinceID.HasValue ? s.Province.Name : "",
                Year = s.Year,
                State = s.State == -1 && s.DateSendBB.HasValue == false ? "อยู่ระหว่างหน่วยงานขออนุมัติเงินงวด"
                            : s.State == -1 && s.DateSendBB.HasValue == true ? "อยู่ระหว่างสงป.พิจารณาอนุมัติเงินงวด"
                            : s.State == 0 ? "อยู่ระหว่างดำเนินการ"
                            : "โครงการแล้วเสร็จ"
            }).ToList();

            Session["SubProject"] = new { list = result, count = result.Count() };

            return View();
        }


        public ActionResult Type()
        {

            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            var ListYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListYear;
            ViewBag.EYear = ListYear;
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");


            var plan = DB.Table.Plans.Where(p => p.Year == year && p.SubProjectID.HasValue == true);
            var chart = DB.Table.ProjectTypes.Select(t => new TextValue { Text = t.Name, Value = plan.Where(p => p.SubProject.ProjectTypeID == t.ID).Count() }).ToList();
            var list = DB.Table.ProjectTypes.Select(t => new { ID = t.ID, Name = t.Name, Count = plan.Where(p => p.SubProject.ProjectTypeID == t.ID).Count(), BudgetBB = plan.Where(p => p.SubProject.ProjectTypeID == t.ID).Sum(p => p.BBBudget), BudgetRDPB = plan.Where(p => p.SubProject.ProjectTypeID == t.ID).Sum(p => p.RDPBBudget), BudgetRequest = plan.Where(p => p.SubProject.ProjectTypeID == t.ID).Sum(p => p.MinBudget.HasValue ? p.MinBudget : p.DepBudget) }).ToList();
            var QS = string.Format("&FSYear={0}&FEYear={0}", year);

            var pcount = plan.Count().ToString("#,0");
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Type"] = new { list = list, chart = chart, qs = QS, sub = scount, plan = pcount };

            return View();
        }

        [HttpPost]
        public ActionResult Type(FormCollection form)
        {
            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด"); ViewBag.Department = Utility.CreateSelectList("ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            string qs = "";
            var query = CreateQueryPlan(form, out qs);
            query = query.And(w => w.SubProjectID.HasValue == true);
            var plan = DB.Table.Plans.Where(query);
            var chart = DB.Table.ProjectTypes.Select(t => new TextValue { Text = t.Name, Value = plan.Where(s => s.SubProject.ProjectTypeID == t.ID).Count() }).ToList();
            var list = DB.Table.ProjectTypes.Select(t => new { ID = t.ID, Name = t.Name, Count = plan.Where(p => p.SubProject.ProjectTypeID == t.ID).Count(), BudgetBB = plan.Where(p => p.SubProject.ProjectTypeID == t.ID).Sum(p => p.BBBudget), BudgetRDPB = plan.Where(p => p.SubProject.ProjectTypeID == t.ID).Sum(p => p.RDPBBudget), BudgetRequest = plan.Where(p => p.SubProject.ProjectTypeID == t.ID).Sum(p => p.MinBudget.HasValue ? p.MinBudget : p.DepBudget) }).ToList();


            var pcount = plan.Count().ToString("#,0");
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Type"] = new { list = list, chart = chart, qs = ViewBag.QS, sub = scount, plan = pcount };
            return View();
        }

        public ActionResult Region()
        {
            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            var ListYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListYear;
            ViewBag.EYear = ListYear;
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            var plan = DB.Table.Plans.Where(p => p.SubProject.Year == year && p.SubProjectID.HasValue == true && p.SubProject.ProvinceID.HasValue == true) ;
            var list = DB.Table.Regions.Select(r => new { ID = r.ID, Region = r.Name, Count = plan.Where(p => p.SubProject.Province.RegionID == r.ID).Count(), BudgetBB = plan.Where(p => p.SubProject.Province.RegionID == r.ID).Sum(p => p.BBBudget), BudgetRDPB = plan.Where(p => p.SubProject.Province.RegionID == r.ID).Sum(p => p.RDPBBudget), BudgetRequest = plan.Where(p => p.SubProject.Province.RegionID == r.ID).Sum(p => p.MinBudget.HasValue ? p.MinBudget : p.DepBudget) }).ToList();
            var chart = DB.Table.Regions.Select(r => new TextValue { Text = r.Name, Value = plan.Where(p => p.SubProject.Province.RegionID == r.ID).Count() }).ToList();
            var qs = string.Format("&FSYear={0}&FEYear={0}", year);

            var pcount = plan.Count().ToString("#,0");

            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Region"] = new { list = list, chart = chart, qs = qs, sub = scount, plan = pcount };


            return View();
        }

        [HttpPost]
        public ActionResult Region(FormCollection form)
        {
            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            string qs = "";
            var query = CreateQueryPlan(form, out qs);
            query = query.And(w => w.SubProjectID.HasValue == true);
            var plan = DB.Table.Plans.Where(query);
            var list = DB.Table.Regions.Select(r => new { ID = r.ID, Region = r.Name, Count = plan.Where(p => p.Province.RegionID == r.ID).Count(), BudgetBB = plan.Where(p => p.Province.RegionID == r.ID).Sum(p => p.BBBudget), BudgetRDPB = plan.Where(p => p.Province.RegionID == r.ID).Sum(p => p.RDPBBudget), BudgetRequest = plan.Where(p => p.Province.RegionID == r.ID).Sum(p => p.MinBudget.HasValue ? p.MinBudget : p.DepBudget) }).ToList();
            var chart = DB.Table.Regions.Select(r => new TextValue { Text = r.Name, Value = plan.Where(p => p.Province.RegionID == r.ID).Count() }).ToList();

            var pcount = plan.Count().ToString("#,0");
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Region"] = new { list = list, chart = chart, qs = qs, sub = scount, plan = pcount };

            return View();
        }

        public ActionResult Royalty()
        {
            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            var ListYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListYear;
            ViewBag.EYear = ListYear;
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = Utility.CreateSelectList("ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var plan = DB.Table.Plans.Where(s => s.SubProject.Year == year && s.SubProjectID.HasValue == true);
            var idea = DB.Table.IdeaTypes;

            
            var list = DB.Table.Royalties.Select(s=> new { ID = s.ID, Royalty = s.Name,  Subproject = plan.Where(p => p.SubProject.RoyaltyID == s.ID).Select(p => p.SubProjectID.Value).Distinct().Count(), Plan = plan.Where(p => p.SubProject.RoyaltyID == s.ID).Count() }).OrderBy(r => r.ID).ToList();
            string qs = string.Format("&FSYear={0}&FEYear={0}", year);

            var pcount = plan.Count().ToString("#,0");
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Royalty"] = new { list = list, qs = qs, sub = scount, plan = pcount };
            return View();
        }

        [HttpPost]
        public ActionResult Royalty(FormCollection form)
        {
            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = Utility.CreateSelectList("ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            string qs = "";
            var query = CreateQueryPlan(form, out qs);
            query = query.And(w => w.SubProjectID.HasValue == true);
            var plan = DB.Table.Plans.Where(query);
            var idea = DB.Table.IdeaTypes;
            var list = DB.Table.Royalties.Select(s => new { ID = s.ID, Royalty = s.Name, Subproject = plan.Where(p => p.SubProject.RoyaltyID == s.ID).Select(p => p.SubProjectID.Value).Distinct().Count(), Plan = plan.Where(p => p.SubProject.RoyaltyID == s.ID).Count() }).OrderBy(r => r.ID).ToList();

            var pcount = plan.Count().ToString("#,0");
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Royalty"] = new { list = list, qs = qs, sub = scount, plan = pcount };

            return View();
        }

        public ActionResult Ministry()
        {

            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            var ListYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListYear;
            ViewBag.EYear = ListYear;
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var result = new List<MinistryBudget>();
            var sub = new List<int>();
            foreach (var root in DB.Table.Offices.Where(o => o.Parent == null).ToList())
            {
                var office = UserEngine.ListSubOffice(root.ID);
                var plan = DB.Table.Plans.Where(p => p.Year == year && p.SubProjectID.HasValue == true && office.Contains(p.OfficeID));
                var data = new MinistryBudget
                {
                    ID = root.ID,
                    Name = root.Name,
                    Count = plan.Count(),
                    BudgetRequest = plan.Sum(p => p.MinBudget.HasValue ? p.MinBudget : p.DepBudget),
                    BudgetRDPB = plan.Sum(p => p.RDPBBudget),
                    BudgetBB = plan.Sum(p => p.BBBudget)
                };
                result.Add(data);
                sub.AddRange(plan.Select(p => p.SubProjectID.Value).ToList());
            }

            result = result.Where(r => r.Count != 0).ToList();
            string qs = string.Format("&FSYear={0}&FEYear={0}", year);
            var pcount = result.Sum(r => r.Count);
            var scount = sub.Distinct().Count();
            Session["Ministry"] = new { list = result, qs = qs, sub = scount, plan = pcount };

            return View();
        }

        [HttpPost]
        public ActionResult Ministry(FormCollection form)
        {
            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            string qs = "";
            var query = CreateQueryPlan(form, out qs);
            query = query.And(w => w.SubProjectID.HasValue == true);
            var count = DB.Table.Plans.Where(query);

            var result = new List<MinistryBudget>();
            var sub = new List<int>();
            foreach (var root in DB.Table.Offices.Where(o => o.Parent == null).ToList())
            {
                var office = UserEngine.ListSubOffice(root.ID);
                var plan = count.Where(p => office.Contains(p.OfficeID));
                var data = new MinistryBudget
                {
                    ID = root.ID,
                    Name = root.Name,
                    Count = plan.Count(),
                    BudgetRequest = plan.Sum(p => p.MinBudget.HasValue ? p.MinBudget : p.DepBudget),
                    BudgetRDPB = plan.Sum(p => p.RDPBBudget),
                    BudgetBB = plan.Sum(p => p.BBBudget)

                };
                result.Add(data);
                sub.AddRange(plan.Select(p => p.SubProjectID.Value).ToList());
            }
            result = result.Where(r => r.Count != 0).ToList();
            var pcount = result.Sum(r => r.Count);
            var scount = sub.Distinct().Count();
            Session["Ministry"] = new { list = result, qs = qs, sub = scount, plan = pcount };

            return View();
        }

        public ActionResult Plan()
        {
            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            var ListSYear = Utility.CreateYearList(year);
            var ListEYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListSYear;
            ViewBag.EYear = ListEYear;
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.State = new List<SelectListItem>
            {
                new SelectListItem { Text="ทั้งหมด" , Value="" },
                new SelectListItem { Text="อยู่ระหว่างการพิจารณา" , Value="1" },
                new SelectListItem { Text="อนุมัติ" , Value="2" },
                new SelectListItem { Text="ปฏิเสธ" , Value="3" },
            };

          

            var query = LinqQuery.ConditionTrue<Plan>();
            var QueryString = Request.QueryString;


            if (string.IsNullOrEmpty(QueryString["FSYear"]) && string.IsNullOrEmpty(QueryString["FEYear"]))
            {
                query = query.And(s => s.Year == year);
            }


            if (!string.IsNullOrEmpty(QueryString["Name"]))
            {
                query = query.And(s => s.Name.Contains(QueryString["Name"]));
                ViewBag.Name = QueryString["Name"];
            }

            if (!string.IsNullOrEmpty(QueryString["FProject"]))
            {
                query = query.And(s => s.SubProject.ProjectID == QueryString["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(QueryString["FProject"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FSYear"]))
            {
                query = query.And(s => s.Year >= QueryString["FSYear"].ToInt());
                (ViewBag.SYear as List<SelectListItem>).Select(QueryString["FSYear"]);
            }


            if (!string.IsNullOrEmpty(QueryString["FEYear"]))
            {
                query = query.And(s => s.Year <= QueryString["FEYear"].ToInt());
                (ViewBag.EYear as List<SelectListItem>).Select(QueryString["FEYear"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FRoyalty"]))
            {
                query = query.And(s => s.SubProject.RoyaltyID == QueryString["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(QueryString["FRoyalty"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FIdea"]))
            {
                query = query.And(s => s.SubProject.IdeaTypeID == QueryString["FIdea"].ToInt());
                (ViewBag.Idea as List<SelectListItem>).Select(QueryString["FIdea"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FType"]))
            {
                query = query.And(s => s.SubProject.ProjectTypeID == QueryString["FType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(QueryString["FType"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FDepartment"]))
            {
                ViewBag.Department = DB.Table.Offices.Where(o => o.Parent == QueryString["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                var office = new List<int>();
                office.Add(QueryString["FDepartment"].ToInt());
                UserEngine.SubOffice(office, QueryString["FDepartment"].ToInt());
                query = query.And(s => office.Contains(s.OfficeID));
                (ViewBag.Department as List<SelectListItem>).Select(QueryString["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FMinistry"]))
            {
                if (string.IsNullOrEmpty(QueryString["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(QueryString["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, QueryString["FMinistry"].ToInt());
                    query = query.And(s => office.Contains(s.OfficeID));
                    ViewBag.Department = DB.Table.Offices.Where(o => o.Parent == QueryString["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(QueryString["FMinistry"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FProvince"]))
            {
                query = query.And(s => s.ProvinceID == QueryString["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(QueryString["FProvince"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FRegion"]))
            {
                if (string.IsNullOrEmpty(QueryString["FProvince"]))
                {
                    query = query.And(s => s.Province.RegionID == QueryString["FRegion"].ToInt());
                    (ViewBag.Region as List<SelectListItem>).Select(QueryString["FRegion"]);
                }
            }

            if (!string.IsNullOrEmpty(QueryString["FState"]))
            {
                if (QueryString["FState"] == "1")
                {
                    query = query.And(p => p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false);
                }
                else if (QueryString["FState"] == "2")
                {
                    query = query.And(p => p.SubProjectID.HasValue == true);
                }
                else
                {
                    query = query.And(p => p.StateRefuse.HasValue == true);
                }

               (ViewBag.State as List<SelectListItem>).Select(QueryString["FState"]);
            }

            var plan = DB.Table.Plans.Where(query);

            var pcount = plan.Count().ToString("#,0");
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Plan"] = new
            {
                list = plan.OrderByDescending(s => s.ID).Select(p => new
                {
                    ID = p.SubProjectID,
                    Plan = p.Name + (p.SubProjectID.HasValue ? p.SubProject.Project.Name + " ( " + p.SubProject.Name + " )" : ""),
                    Province = p.Province.Name,
                    Year = p.Year,
                    Office = p.Office.Name,
                    Budget = p.StateRefuse.HasValue ? null : p.MinBudget.HasValue ? p.MinBudget : p.DepBudget,
                    p.BBBudget,
                    p.RDPBBudget,
                    p.BBApprove,
                    Complete = p.Complete,
                    File = p.PlanQuarterFiles.Any() ? "√" : "",
                    Activity = p.Activities.Any() ? "√" : "",
                    Progres = p.PlanQuarters.OrderByDescending(o => o.ID).FirstOrDefault(),
                    State = p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false ? "อยู่ระหว่างการดำเนินงาน" : p.StateRefuse.HasValue == true ? "ปฏิเสธ" : "อนุมัติ",
                }).ToList(),
                sub = scount,
                plan = pcount
            };

            return View();
        }

        [HttpPost]
        public ActionResult Plan(FormCollection form)
        {
            string filter = "";

            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

             ViewBag.State = new List<SelectListItem>
            {
                new SelectListItem { Text="ทั้งหมด" , Value="" },
                new SelectListItem { Text="อยู่ระหว่างการพิจารณา" , Value="1" },
                new SelectListItem { Text="อนุมัติ" , Value="2" },
                new SelectListItem { Text="ปฏิเสธ" , Value="3" },
            };

            var query = LinqQuery.ConditionTrue<Plan>();

            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                query = query.And(s => s.Name.Contains(form["FName"]));
                ViewBag.Name = form["FName"];
                filter = "Name:" + form["FName"] + ",";
            }

            if (!string.IsNullOrEmpty(form["FProject"]))
            {
                query = query.And(s => s.SubProject.ProjectID == form["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
                filter = "FProject:" + (ViewBag.Project as List<SelectListItem>).SelectName() + ",";
            }

            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                query = query.And(s => s.Year >= form["FSYear"].ToInt());
                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);
                filter = "FSYear: " + (ViewBag.SYear as List<SelectListItem>).SelectName() + ",";
            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                query = query.And(s => s.Year <= form["FEYear"].ToInt());
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
            }

            if (!string.IsNullOrEmpty(form["FRoyalty"]))
            {
                query = query.And(s => s.SubProject.RoyaltyID == form["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
            }

            if (!string.IsNullOrEmpty(form["FIdea"]))
            {
                query = query.And(s => s.SubProject.IdeaTypeID == form["FIdea"].ToInt());
                (ViewBag.Idea as List<SelectListItem>).Select(form["FIdea"]);
            }

            if (!string.IsNullOrEmpty(form["FType"]))
            {
                query = query.And(s => s.SubProject.ProjectTypeID == form["FType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(form["FType"]);
            }

            if (!string.IsNullOrEmpty(form["FDepartment"]))
            {
                ViewBag.Department = DB.Table.Offices.Where(o => o.Parent == form["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                var office = new List<int>();
                office.Add(form["FDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FDepartment"].ToInt());
                query = query.And(s => office.Contains(s.OfficeID));
                (ViewBag.Department as List<SelectListItem>).Select(form["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(form["FMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FMinistry"].ToInt());
                    query = query.And(s => office.Contains(s.OfficeID));
                    ViewBag.Department = DB.Table.Offices.Where(o => o.Parent == form["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด"); ;
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(form["FMinistry"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.Province.RegionID == form["FRegion"].ToInt());
                    (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
                }
            }

            if (!string.IsNullOrEmpty(form["FState"]))
            {
                if(form["FState"] == "1")
                {
                    query = query.And(p => p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false);
                }
                else if (form["FState"] == "2")
                {
                    query = query.And(p => p.SubProjectID.HasValue == true);
                }
                else
                {
                    query = query.And(p=> p.StateRefuse.HasValue == true);
                }
                
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            var plan = DB.Table.Plans.Where(query);

            var list = plan.OrderByDescending(s => s.ID).Select(p => new
            {
                ID = p.SubProjectID,
                Plan = p.Name + (p.SubProjectID.HasValue ? p.SubProject.Project.Name + " ( " + p.SubProject.Name + " )" : ""),
                Province = p.Province.Name,
                Year = p.Year,
                Office = p.Office.Name,
                Budget = p.StateRefuse.HasValue ? null : p.MinBudget.HasValue ? p.MinBudget : p.DepBudget,
                p.BBBudget,
                p.RDPBBudget,
                p.BBApprove,
                Complete = p.Complete,
                File = p.PlanQuarterFiles.Any() ? "√" : "",
                Activity = p.Activities.Any() ? "√" : "",
                Progres = p.PlanQuarters.OrderByDescending(o => o.Complete).FirstOrDefault(),
                State = p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false ? "อยู่ระหว่างการดำเนินงาน" : p.StateRefuse.HasValue == true ? "ปฏิเสธ" : "อนุมัติ",
            }).ToList();

            var pcount = plan.Count().ToString("#,0");
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Plan"] = new
            {
                list = list,
                sub = scount,
                plan = pcount
            };

            return View();
        }


        public ActionResult Progress()
        {
            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            var ListSYear = Utility.CreateYearList(year);
            var ListEYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListSYear;
            ViewBag.EYear = ListEYear;
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Plan>();
            var QueryString = Request.QueryString;

            if (string.IsNullOrEmpty(QueryString["FSYear"]) && string.IsNullOrEmpty(QueryString["FEYear"]))
            {
                query = query.And(s => s.SubProject.Year == year);
            }

            if (!string.IsNullOrEmpty(QueryString["Name"]))
            {
                query = query.And(s => s.Name.Contains(QueryString["Name"]));
                ViewBag.Name = QueryString["Name"];
            }

            if (!string.IsNullOrEmpty(QueryString["FProject"]))
            {
                query = query.And(s => s.SubProject.ProjectID == QueryString["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(QueryString["FProject"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FSYear"]))
            {
                query = query.And(s => s.Year >= QueryString["FSYear"].ToInt());
                (ViewBag.SYear as List<SelectListItem>).Select(QueryString["FSYear"]);
            }


            if (!string.IsNullOrEmpty(QueryString["FEYear"]))
            {
                query = query.And(s => s.Year <= QueryString["FEYear"].ToInt());
                (ViewBag.EYear as List<SelectListItem>).Select(QueryString["FEYear"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FRoyalty"]))
            {
                query = query.And(s => s.SubProject.RoyaltyID == QueryString["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(QueryString["FRoyalty"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FIdea"]))
            {
                query = query.And(s => s.SubProject.IdeaTypeID == QueryString["FIdea"].ToInt());
                (ViewBag.Idea as List<SelectListItem>).Select(QueryString["FIdea"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FType"]))
            {
                query = query.And(s => s.SubProject.ProjectTypeID == QueryString["FType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(QueryString["FType"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FDepartment"]))
            {
                ViewBag.Department = DB.Table.Offices.Where(o => o.Parent == QueryString["FMinistry"].ToInt()).ToList();
                var office = new List<int>();
                office.Add(QueryString["FDepartment"].ToInt());
                UserEngine.SubOffice(office, QueryString["FDepartment"].ToInt());
                var sub = DB.Table.Plans.Where(p => office.Contains(p.OfficeID)).Select(p => p.SubProjectID).Distinct().ToList();
                query = query.And(s => sub.Contains(s.ID));
                (ViewBag.Department as List<SelectListItem>).Select(QueryString["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FMinistry"]))
            {
                if (string.IsNullOrEmpty(QueryString["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(QueryString["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, QueryString["FMinistry"].ToInt());
                    var sub = DB.Table.Plans.Where(p => office.Contains(p.OfficeID)).Select(p => p.SubProjectID).Distinct().ToList();
                    query = query.And(s => sub.Contains(s.ID));
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(QueryString["FMinistry"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FProvince"]))
            {
                query = query.And(s => s.ProvinceID == QueryString["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(QueryString["FProvince"]);
            }

            if (!string.IsNullOrEmpty(QueryString["FRegion"]))
            {
                if (string.IsNullOrEmpty(QueryString["FProvince"]))
                {
                    query = query.And(s => s.Province.RegionID == QueryString["FRegion"].ToInt());
                    (ViewBag.Region as List<SelectListItem>).Select(QueryString["FRegion"]);
                }
            }

            var plan = DB.Table.Plans.Where(query);

            var pcount = plan.Count().ToString("#,0");
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Progress"] = new
            {
                list = plan.OrderByDescending(s => s.ID).Select(p => new
                {
                    ID = p.SubProjectID,
                    Plan = p.Name,
                    Office = p.Office.Name,
                    Project = p.SubProject.Project.Name + "( " + p.SubProject.Name + " )",
                    Province = p.Province.Name,
                    Year = p.Year,
                    Complete = p.Complete.HasValue ? p.Complete.Value.ToString() : "-",
                    State = p.State == 0 ? "อยู่ระหว่างการดำเนินงาน" : p.State == 1 ? "แล้วเสร็จ" : "ล่าช้า",
                }).ToList(),
                sub = scount,
                plan = pcount
            };

            return View();
        }

        [HttpPost]
        public ActionResult Progress(FormCollection form)
        {
            string filter = "";

            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Plan>();

            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                query = query.And(s => s.Name.Contains(form["FName"]));
                ViewBag.Name = form["FName"];
                filter = "FName:" + form["FName"] + ",";
            }

            if (!string.IsNullOrEmpty(form["FProject"]))
            {
                query = query.And(s => s.SubProject.ProjectID == form["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
                filter = "FProject:" + (ViewBag.Project as List<SelectListItem>).SelectName() + ",";
            }

            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                query = query.And(s => s.Year >= form["FSYear"].ToInt());
                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);
                filter = "FSYear: " + (ViewBag.SYear as List<SelectListItem>).SelectName() + ",";
            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                query = query.And(s => s.Year <= form["FEYear"].ToInt());
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
            }

            if (!string.IsNullOrEmpty(form["FRoyalty"]))
            {
                query = query.And(s => s.SubProject.RoyaltyID == form["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
            }

            if (!string.IsNullOrEmpty(form["FIdea"]))
            {
                query = query.And(s => s.SubProject.IdeaTypeID == form["FIdea"].ToInt());
                (ViewBag.Idea as List<SelectListItem>).Select(form["FIdea"]);
            }

            if (!string.IsNullOrEmpty(form["FType"]))
            {
                query = query.And(s => s.SubProject.ProjectTypeID == form["FType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(form["FType"]);
            }

            if (!string.IsNullOrEmpty(form["FDepartment"]))
            {
                ViewBag.Department = DB.Table.Offices.Where(o => o.Parent == form["FMinistry"].ToInt()).ToList();
                var office = new List<int>();
                office.Add(form["FDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FDepartment"].ToInt());
                var sub = DB.Table.Plans.Where(p => office.Contains(p.OfficeID)).Select(p => p.SubProjectID).Distinct().ToList();
                query = query.And(s => sub.Contains(s.ID));
                (ViewBag.Department as List<SelectListItem>).Select(form["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(form["FMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FMinistry"].ToInt());
                    var sub = DB.Table.Plans.Where(p => office.Contains(p.OfficeID)).Select(p => p.SubProjectID).Distinct().ToList();
                    query = query.And(s => sub.Contains(s.ID));
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(form["FMinistry"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.Province.RegionID == form["FRegion"].ToInt());
                    (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
                }
            }

            var plan = DB.Table.Plans.Where(query);

            var pcount = plan.Count().ToString("#,0");
            var scount = plan.Select(p => p.SubProjectID).Distinct().Count().ToString("#,0");

            Session["Progress"] = new
            {
                list = plan.OrderByDescending(s => s.ID).Select(p => new
                {
                    ID = p.SubProjectID,
                    Plan = p.Name,
                    Office = p.Office.Name,
                    Project = p.SubProject.Project.Name + "( " + p.SubProject.Name + " )",
                    Province = p.Province.Name,
                    Year = p.Year,
                    Complete = p.Complete.HasValue ? p.Complete.Value.ToString() : "-",
                    State = p.State == 0 ? "อยู่ระหว่างการดำเนินงาน" : p.State == 1 ? "แล้วเสร็จ" : "ล่าช้า",
                }).ToList(),
                sub = scount,
                plan = pcount
            };

            return View();
        }

        public ActionResult Summary()
        {
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var result = DB.Table.SubProjects.Select(s => s.Year).Distinct().OrderByDescending(o => o).ToArray().Select(s =>
            {
                var plan = DB.Table.Plans.Where(w => w.Year == s && w.State != 3);
                var BudgetRequest = plan.Sum(b => b.MinBudget);
                var BudgetRDPB = plan.Sum(b => b.RDPBBudget);
                var BudgetBB = plan.Sum(b => b.BBBudget);
                return new
                {
                    Year = s,
                    Plan = plan.Count(),
                    Office = plan.Select(o => o.OfficeID).Distinct().Count(),
                    BudgetRequest = BudgetRequest ?? 0,
                    BudgetRDPB = BudgetRDPB ?? 0,
                    BudgetBB = BudgetBB ?? 0,
                };
            }).ToArray();



            Session["Summary"] = new
            {
                list = result
            };

            return View();
        }

        [HttpPost]
        public ActionResult Summary(FormCollection form)
        {
            ViewBag.Project = DB.Table.Projects.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Idea = DB.Table.IdeaTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Plan>();
            query = query.And(s => s.State != 3);


            if (!string.IsNullOrEmpty(form["FProject"]))
            {
                query = query.And(s => s.SubProject.ProjectID == form["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
            }

            if (!string.IsNullOrEmpty(form["FRoyalty"]))
            {
                query = query.And(s => s.SubProject.RoyaltyID == form["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
            }

            if (!string.IsNullOrEmpty(form["FIdea"]))
            {
                query = query.And(s => s.SubProject.IdeaTypeID == form["FIdea"].ToInt());
                (ViewBag.Idea as List<SelectListItem>).Select(form["FIdea"]);
            }

            if (!string.IsNullOrEmpty(form["FProjectType"]))
            {
                query = query.And(s => s.SubProject.ProjectTypeID == form["FProjectType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(form["FProjectType"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.Province.RegionID == form["FRegion"].ToInt());
                    (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
                }
            }

            var result = DB.Table.SubProjects.Select(s => s.Year).Distinct().OrderByDescending(o => o).ToArray().Select(s =>
            {
                var plan = DB.Table.Plans.Where(query.And(q => q.Year == s));
                var BudgetRequest = plan.Sum(b => b.MinBudget);
                var BudgetRDPB = plan.Sum(b => b.RDPBBudget);
                var BudgetBB = plan.Sum(b => b.BBBudget);
                return new
                {
                    Year = s,
                    Plan = plan.Count(),
                    Office = plan.Select(o => o.OfficeID).Distinct().Count(),
                    BudgetRequest = BudgetRequest ?? 0,
                    BudgetRDPB = BudgetRDPB ?? 0,
                    BudgetBB = BudgetBB ?? 0,
                };
            }).ToArray();
            
            

            Session["Summary"] = new
            {
                list = result
            };

            return View();
        }

        public ActionResult Duty()
        {
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            year.FiscalDate(out var start, out var end);
            var ListSYear = Utility.CreateYearList(year);
            var ListEYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListSYear;
            ViewBag.EYear = ListEYear;

            var qs = Request.QueryString;
            var query = LinqQuery.ConditionTrue<DutyAddress>();

            if (!string.IsNullOrEmpty(qs["StartYear"]) && !string.IsNullOrEmpty(qs["EndYear"]) && !string.IsNullOrEmpty(qs["Royal"]))
            {
                qs["StartYear"].ToInt().FiscalDate(out start, out _);
                qs["EndYear"].ToInt().FiscalDate(out _ , out end);

                query = query.And(w => w.Speeches.Any(a=>a.RoyalID == qs["Royal"].ToInt()) && w.Duty.IsDelete == false && w.Date >= start && w.Date <= end);

                (ViewBag.SYear as List<SelectListItem>).Select(qs["StartYear"]);
                (ViewBag.EYear as List<SelectListItem>).Select(qs["EndYear"]);
                (ViewBag.Royalty as List<SelectListItem>).Select(qs["Royal"]);

            }
            else
            {
                query = query.And(w => w.Duty.IsDelete == false && w.Date >= start && w.Date <= end);
            }




            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;


            var data = DB.Table.DutyAddresses.Where(query).Select(s => new
            {
                ID = s.DutyID,
                Royal = string.Join(",", s.Duty.DutyRoyals.Select(r => r.Royalty.Code).ToList()),
                s.Date,
                Province = s.Province.Name,
                s.Location,
                IsSpeech = s.Speeches.Any() ? "√" : "",
                IsProject = s.Speeches.Where(w => w.IsProject).Any() ? "√" : ""
            }).OrderByDescending(o => o.ID).ToList();

            var count = data.Select(s=>s.ID).Distinct().Count().ToString("#,0");

            Session["Duty"] = new { data, count };

            return View();
        }

        [HttpPost]
        public ActionResult Duty(FormCollection form)
        {
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var ListSYear = Utility.CreateYearList();
            var ListEYear = Utility.CreateYearList();

            ViewBag.SYear = ListSYear;
            ViewBag.EYear = ListEYear;

            var query = LinqQuery.ConditionTrue<DutyAddress>();

            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                query = query.And(s => s.Duty.Detail.Contains(name) || s.Location.Contains(name));
                ViewBag.FName = form["FName"];
            }

            if (!string.IsNullOrEmpty(form["FSYear"]) && !string.IsNullOrEmpty(form["FEYear"]))
            {
                form["FSYear"].ToInt().FiscalDate(out var start, out  _);
                form["FEYear"].ToInt().FiscalDate(out  _, out var end);

                query = query.And(s => (s.Duty.StartDate >= start && s.Duty.StartDate <= end) || (s.Duty.EndDate >= start && s.Duty.EndDate <= end));

                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
            }
            else
            {
                if (!string.IsNullOrEmpty(form["FSYear"]))
                {
                    form["FSYear"].ToInt().FiscalDate(out var start, out var end);
                    query = query.And(s => (s.Duty.StartDate >= start && s.Duty.StartDate <= end) || (s.Duty.EndDate >= start && s.Duty.EndDate <= end));
                    (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);

                }

                if (!string.IsNullOrEmpty(form["FEYear"]))
                {
                    form["FEYear"].ToInt().FiscalDate(out var start, out var end);
                    query = query.And(s => (s.Duty.StartDate >= start && s.Duty.StartDate <= end) || (s.Duty.EndDate >= start && s.Duty.EndDate <= end));
                    (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
                }
            }
            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }
            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.Province.RegionID == form["FRegion"].ToInt());
                }
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }
            if (!string.IsNullOrEmpty(form["FRoyal"]))
            {
                query = query.And(s => s.Speeches.Where(w => w.RoyalID == form["FRoyal"].ToInt()).Any());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyal"]);
            }

            var data = DB.Table.DutyAddresses.Where(query).Select(s => new
            {
                ID = s.DutyID,
                Royal = string.Join(",", s.Duty.DutyRoyals.Select(r => r.Royalty.Code).ToList()),
                s.Date,
                Province = s.Province.Name,
                s.Location,
                IsSpeech = s.Speeches.Any() ? "√" : "",
                IsProject = s.Speeches.Where(w => w.IsProject).Any() ? "√" : ""
            }).OrderByDescending(o => o.ID).ToList();

            var count = data.Count().ToString("#,0");

            Session["Duty"] = new { data, count };

            return View();
        }

        public ActionResult Speech()
        {
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var date = new DateTime(DateTime.Now.Year, 1, 1);
            ViewBag.FStartDate = date.ToDate();
            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;

            var query = LinqQuery.ConditionTrue<Speech>();


            var qs = Request.QueryString;

           
            if (!string.IsNullOrEmpty(qs["Royal"]))
            {
                query = query.And(w => w.RoyalID == qs["Royal"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(qs["Royal"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["StartYear"]) && !string.IsNullOrEmpty(Request.QueryString["EndYear"]))
            {
                var startDate = new DateTime(Request.QueryString["StartYear"].ToInt() - 544, 10, 1);
                var endDate = new DateTime(Request.QueryString["EndYear"].ToInt() - 543, 9, 30);
                query = query.And(w => w.DutyAddress.Date >= startDate && w.DutyAddress.Date <= endDate);
                ViewBag.FStartDate = startDate.ToString("dd/MM/yyyy");
                ViewBag.FEndDate = endDate.ToString("dd/MM/yyyy");
            }


            if (string.IsNullOrEmpty(Request.QueryString["StartYear"]) && string.IsNullOrEmpty(Request.QueryString["EndYear"]))
            {
                query = query.And(w => w.DutyAddress.Date >= date);
            }


            if (!string.IsNullOrEmpty(Request.QueryString["Region"]))
            {
                var rid = (ViewBag.Region as List<SelectListItem>).Where(w => w.Text == Request.QueryString["Region"]).FirstOrDefault();
                query = query.And(w => w.DutyAddress.Province.RegionID == rid.Value.ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(rid.Value);
            }

            var data = DB.Table.Speeches.Where(query).Select(s => new
            {
                s.DutyID,
                s.DutyAddress.Date,
                s.Detail,
                Royal = s.Royalty.Code,
                Province = s.DutyAddressID.HasValue ? s.DutyAddress.Province.Name : "",
                Location = s.DutyAddressID.HasValue ? s.DutyAddress.Location : "",
                IsProject = s.IsProject ? "√" : "",
                Respond = s.InitProjectSpeeches.Where(w => w.InitProject.State == 3).Any() ? "√" : "",
            }).OrderByDescending(o => o.Date).ToList();


            var count = data.Count().ToString("#,0");

            Session["Speech"] = new { data, count };

            return View();
        }

        [HttpPost]
        public ActionResult Speech(FormCollection form)
        {
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Code, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Speech>();

            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                query = query.And(s => s.Detail.Contains(name) || s.DutyAddress.Location.Contains(name));
                ViewBag.FName = form["FName"];
            }
            if (!string.IsNullOrEmpty(form["FStartDate"]))
            {
                query = query.And(s => s.DutyAddressID.HasValue && s.DutyAddress.Date >= form["FStartDate"].ToDateTime());
                ViewBag.FStartDate = form["FStartDate"];
            }
            if (!string.IsNullOrEmpty(form["FEndDate"]))
            {
                query = query.And(s => s.DutyAddressID.HasValue && s.DutyAddress.Date <= form["FEndDate"].ToDateTime());
                ViewBag.FEndDate = form["FEndDate"];
            }

            if (!string.IsNullOrEmpty(form["FRegion"]) && string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(w => w.DutyAddress.Province.RegionID == form["FRegion"].ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.DutyAddressID.HasValue && s.DutyAddress.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            

            if (!string.IsNullOrEmpty(form["FRoyal"]))
            {
                query = query.And(s => s.RoyalID == form["FRoyal"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyal"]);
            }

            var data = DB.Table.Speeches.Where(query).Select(s => new
            {
                s.DutyID,
                Date = s.DutyAddressID.HasValue ? s.DutyAddress.Date : DateTime.Now,
                s.Detail,
                
                Royal = s.Royalty.Code,
                Province = s.DutyAddressID.HasValue ? s.DutyAddress.Province.Name : "",
                Location = s.DutyAddressID.HasValue ? s.DutyAddress.Location : "",
                IsProject = s.IsProject ? "√" : "",
                Respond = s.InitProjectSpeeches.Where(w => w.InitProject.State == 3).Any() ? "√" : "",
            }).OrderByDescending(o => o.Date).ToList();

            var count = data.Count().ToString("#,0");

            Session["Speech"] = new { data, count };

            return View();
        }

        public ActionResult InitProject()
        {
            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Code, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            var stateLists = InitProjectController.State();
            ViewBag.StateLists = stateLists;

            var year = DateTime.Now.Year + 543;
            ViewBag.FStartDate = year;
            

            var query = LinqQuery.ConditionTrue<InitProject>();

            if (!string.IsNullOrEmpty(Request.QueryString["Royal"]))
            {
                var rid = (ViewBag.Royalty as List<SelectListItem>).Where(w => w.Text == Request.QueryString["Royal"]).FirstOrDefault();
                query = query.And(w => w.RoyalID == rid.Value.ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(rid.Value);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["StartYear"]))
            {
                query = query.And(w => w.Year >= Request.QueryString["StartYear"].ToInt());
                ViewBag.FStartYear = Request.QueryString["StartYear"];
            }
            if (!string.IsNullOrEmpty(Request.QueryString["EndYear"]))
            {
                query = query.And(w => w.Year <= Request.QueryString["EndYear"].ToInt());
                ViewBag.FEndYear = Request.QueryString["EndYear"];
            }

            if (string.IsNullOrEmpty(Request.QueryString["StartYear"]) && string.IsNullOrEmpty(Request.QueryString["EndYear"]))
            {
                query = query.And(w => w.Year >= year);
            }


            if (!string.IsNullOrEmpty(Request.QueryString["Region"]))
            {
                var rid = (ViewBag.Region as List<SelectListItem>).Where(w => w.Text == Request.QueryString["Region"]).FirstOrDefault();
                query = query.And(w => w.Province.RegionID == rid.Value.ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(rid.Value);
            }

            var data = DB.Table.InitProjects.Where(query).Select(s => new
            {
                s.ID,
                s.Name,
                Royal = s.RoyalID.HasValue ? s.Royalty.Name : null,
                s.Year,
                Province = s.ProvinceID.HasValue ? s.Province.Name : null,
                Source = s.Source.Name,
                Type = s.ProjectType.Name,
                State = s.State,
                OfficeList = s.InitProjectOffices.Select(o => o.Office.Name).ToList()
            }).OrderByDescending(o => o.ID).ToList().Select(s => new
            {
                s.ID,
                s.Name,
                s.Royal,
                Office = string.Join(",", s.OfficeList),
                s.Year,
                s.Province,
                s.Source,
                s.Type,
                State = stateLists.Where(w => w.Value == s.State.ToString()).FirstOrDefault()?.Text,
            }).ToList();

            var count = data.Count().ToString("#,0");

            Session["InitProject"] = new { data, count };

            return View();
        }

        [HttpPost]
        public ActionResult InitProject(FormCollection form)
        {
            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Code, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            var stateLists = new List<SelectListItem>()
            {
                new SelectListItem{ Text = "สำรวจ/ศึกษา/ออกแบบ", Value = "0" },
                new SelectListItem{ Text = "ประมาณการงบประมาณ", Value = "1" },
                new SelectListItem{ Text = "อื่นๆ", Value = "2" },
                new SelectListItem{ Text = "ของบประมาณ", Value = "3" },
            };
            ViewBag.StateLists = stateLists;

            var query = LinqQuery.ConditionTrue<InitProject>();

            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                query = query.And(s => s.Name.Contains(name) || s.Location.Contains(name) || s.Detail.Contains(name));
                ViewBag.FName = form["FName"];
            }
            if (!string.IsNullOrEmpty(form["FStartYear"]))
            {
                query = query.And(s => s.Year >= form["FStartYear"].ToInt());
                (ViewBag.SYear as List<SelectListItem>).Select(form["FStartYear"]);
            }
            if (!string.IsNullOrEmpty(form["FEndYear"]))
            {
                query = query.And(s => s.Year <= form["FEndYear"].ToInt());
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEndYear"]);
            }
            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }
            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.Province.RegionID == form["FRegion"].ToInt());
                }
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }
            if (!string.IsNullOrEmpty(form["FRoyal"]))
            {
                query = query.And(s => s.RoyalID == form["FRoyal"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyal"]);
            }

            var data = DB.Table.InitProjects.Where(query).Select(s => new
            {
                s.ID,
                s.Name,
                Royal = s.RoyalID.HasValue ? s.Royalty.Name : null,
                s.Year,
                Province = s.ProvinceID.HasValue ? s.Province.Name : null,
                Source = s.Source.Name,
                Type = s.ProjectType.Name,
                State = s.State,
                OfficeList = s.InitProjectOffices.Select(o => o.Office.Name).ToList()
            }).OrderByDescending(o => o.ID).ToList().Select(s => new
            {
                s.ID,
                s.Name,
                s.Royal,
                Office = string.Join(",", s.OfficeList),
                s.Year,
                s.Province,
                s.Source,
                s.Type,
                State = stateLists.Where(w => w.Value == s.State.ToString()).FirstOrDefault()?.Text,
            }).ToList();

            var count = data.Count().ToString("#,0");

            Session["InitProject"] = new { data, count };

            return View();
        }

        public ActionResult AllProject()
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.FinishReason = DB.Table.ProjectFinishReasons.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");

            var state = AllProjectController.State();
            ViewBag.State = state;


            var query = LinqQuery.ConditionTrue<AllProject>();
            query = query.And(w => !w.IsDelete);

            if (string.IsNullOrEmpty(Request.Params["FStartYear"]) && string.IsNullOrEmpty(Request.Params["FEndYear"]))
            {
                var year = DateTime.Now.Year + 538;
                query = query.And(w => w.YearStart >= year);
                (ViewBag.StartYear as List<SelectListItem>).Select(year);
            }

            if (!string.IsNullOrEmpty(Request.Params["FStartYear"]))
            {
                query = query.And(w => w.YearStart >= Request.Params["FStartYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(Request.Params["FStartYear"]);
            }

            if (!string.IsNullOrEmpty(Request.Params["FEndYear"]))
            {
                query = query.And(w => w.YearStart <= Request.Params["FEndYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(Request.Params["FEndYear"]);
            }

            if (!string.IsNullOrEmpty(Request.Params["FRoyal"]))
            {
                var rid = (ViewBag.Royalty as List<SelectListItem>).Where(w => w.Text == Request.Params["FRoyal"]).FirstOrDefault();
                query = query.And(w => w.RoyalID == rid.ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(rid.Value);
            }

            if (!string.IsNullOrEmpty(Request.QueryString["FRegion"]))
            {
                var rid = (ViewBag.Region as List<SelectListItem>).Where(w => w.Text == Request.QueryString["FRegion"]).FirstOrDefault();
                query = query.And(w => w.Province.RegionID == rid.Value.ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(rid.Value);
            }

            var data = DB.Table.AllProjects.Where(query).Select(s => new
            {
                s.ID,
                s.Name,
                Royal = s.RoyalID.HasValue ? s.Royalty.Code : null,
                s.YearStart,
                s.YearEnd,
                Province = s.ProvinceID.HasValue ? s.Province.Name : null,
                Source = s.Source.Name,
                Type = s.ProjectType.Name,
                s.State,
                //OfficeList = s.AllProjectOffices.Select(o => o.Office.Name).ToList(),
                Office = s.ReportOfficetID.HasValue ? s.Office.Name : null,
                Finish = s.FinishReasonID.HasValue ? s.ProjectFinishReason.Name : null,
            }).OrderByDescending(o => o.ID).ToList().Select(s => new
            {
                s.ID,
                s.Name,
                s.Royal,
                //Office = string.Join(",", s.OfficeList),
                Year = s.YearStart.ToString() + (s.YearEnd.HasValue ? "-" + s.YearEnd.ToString() : null),
                s.Province,
                s.Source,
                s.Type,
                State = state.Where(w => w.Value == s.State.ToString()).FirstOrDefault()?.Text,
                s.Office,
                s.Finish
            }).ToList();

            var count = data.Count().ToString("#,0");

            Session["AllProject"] = new { data, count };

            return View();
        }

        [HttpPost]
        public ActionResult AllProject(FormCollection form)
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.FinishReason = DB.Table.ProjectFinishReasons.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");

            var state = AllProjectController.State();
            ViewBag.State = state;

            var query = LinqQuery.ConditionTrue<AllProject>();
            query = query.And(w => !w.IsDelete);
            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                query = query.And(s => s.Name.Contains(form["FName"]) || s.Code4810.Contains(form["FName"]) || s.Detail.Contains(form["FName"]) || s.Idea.Contains(form["FName"]) || s.Location.Contains(form["FName"]));
                ViewBag.Name = form["FName"];
            }

            if (!string.IsNullOrEmpty(form["FStartYear"]))
            {
                query = query.And(w => w.YearStart >= form["FStartYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(Request.Params["FStartYear"]);
            }

            if (!string.IsNullOrEmpty(form["FEndYear"]))
            {
                query = query.And(w => w.YearStart <= form["FEndYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(Request.Params["FEndYear"]);
            }

            if (!string.IsNullOrEmpty(form["FRoyal"]))
            {
                query = query.And(w => w.RoyalID == form["FRoyal"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyal"]);
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                query = query.And(w => w.Province.RegionID == form["FRegion"].ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(w => w.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            if (!string.IsNullOrEmpty(form["FType"]))
            {
                query = query.And(w => w.TypeID == form["FType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(form["FType"]);
            }

            if (!string.IsNullOrEmpty(form["FSource"]))
            {
                query = query.And(w => w.SourceID == form["FSource"].ToInt());
                (ViewBag.Source as List<SelectListItem>).Select(form["FSource"]);
            }

            if (!string.IsNullOrEmpty(form["FDepartment"]))
            {
                if (!string.IsNullOrEmpty(form["FMinistry"]))
                {
                    ViewBag.Department = DB.Table.Offices.Where(o => o.Parent != form["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }

                var office = new List<int>();
                office.Add(form["FDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FDepartment"].ToInt());
                query = query.And(s => s.ReportOfficetID.HasValue && office.Contains(s.ReportOfficetID.Value));
                (ViewBag.Department as List<SelectListItem>).Select(form["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(form["FMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FMinistry"].ToInt());
                    query = query.And(s => s.ReportOfficetID.HasValue && office.Contains(s.ReportOfficetID.Value));
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(form["FMinistry"]);
            }

            if (!string.IsNullOrEmpty(form["FState"]))
            {
                query = query.And(w => w.State == form["FState"].ToInt());
                (ViewBag.State as List<SelectListItem>).Select(form["FState"]);
            }

            if (form["FFinishReason"] != "")
            {
                query = query.And(w => w.FinishReasonID == form["FFinishReason"].ToInt());
                (ViewBag.FinishReason as List<SelectListItem>).Select(form["FFinishReason"]);
            }

            var data = DB.Table.AllProjects.Where(query).Select(s => new
            {
                s.ID,
                s.Name,
                Royal = s.RoyalID.HasValue ? s.Royalty.Code : null,
                s.YearStart,
                s.YearEnd,
                Province = s.ProvinceID.HasValue ? s.Province.Name : null,
                Source = s.Source.Name,
                Type = s.ProjectType.Name,
                s.State,
                //OfficeList = s.AllProjectOffices.Select(o => o.Office.Name).ToList(),
                Office = s.ReportOfficetID.HasValue ? s.Office.Name : null,
                Finish = s.FinishReasonID.HasValue ? s.ProjectFinishReason.Name : null,
            }).OrderByDescending(o => o.ID).ToList().Select(s => new
            {
                s.ID,
                s.Name,
                s.Royal,
                //Office = string.Join(",", s.OfficeList),
                Year = s.YearStart.ToString() + (s.YearEnd.HasValue ? "-" + s.YearEnd.ToString() : null),
                s.Province,
                s.Source,
                s.Type,
                State = state.Where(w => w.Value == s.State.ToString()).FirstOrDefault()?.Text,
                s.Office,
                s.Finish
            }).ToList();

            var count = data.Count().ToString("#,0");

            Session["AllProject"] = new { data, count };

            return View();
        }

        public ActionResult AllProjectId()
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.FinishReason = DB.Table.ProjectFinishReasons.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");

            var state = AllProjectController.State();
            ViewBag.State = state;


            var query = LinqQuery.ConditionTrue<AllProject>();
            query = query.And(w => !w.IsDelete);

            if (string.IsNullOrEmpty(Request.Params["FStartYear"]) && string.IsNullOrEmpty(Request.Params["FEndYear"]))
            {
                var year = DateTime.Now.Year + 538;
                query = query.And(w => w.YearStart >= year);
                (ViewBag.StartYear as List<SelectListItem>).Select(year);
            }

            if (!string.IsNullOrEmpty(Request.Params["FStartYear"]))
            {
                query = query.And(w => w.YearStart >= Request.Params["FStartYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(Request.Params["FStartYear"]);
            }

            if (!string.IsNullOrEmpty(Request.Params["FEndYear"]))
            {
                query = query.And(w => w.YearStart <= Request.Params["FEndYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(Request.Params["FEndYear"]);
            }

            if (!string.IsNullOrEmpty(Request.Params["FRoyal"]))
            {
                var rid = (ViewBag.Royalty as List<SelectListItem>).Where(w => w.Text == Request.Params["FRoyal"]).FirstOrDefault();
                query = query.And(w => w.RoyalID == rid.ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(rid.Value);
            }

            if (!string.IsNullOrEmpty(Request.QueryString["FRegion"]))
            {
                var rid = (ViewBag.Region as List<SelectListItem>).Where(w => w.Text == Request.QueryString["FRegion"]).FirstOrDefault();
                query = query.And(w => w.Province.RegionID == rid.Value.ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(rid.Value);
            }

            var data = DB.Table.AllProjects.Where(query).Select(s => new
            {
                s.ID,
                s.Code4810,
                s.Name,
                Royal = s.RoyalID.HasValue ? s.Royalty.Code : null,
                s.YearStart,
                s.YearEnd,
                Province = s.ProvinceID.HasValue ? s.Province.Name : null,
                Source = s.Source.Name,
                Type = s.ProjectType.Name,
                s.State,
                //OfficeList = s.AllProjectOffices.Select(o => o.Office.Name).ToList(),
                Office = s.ReportOfficetID.HasValue ? s.Office.Name : null,
                Finish = s.FinishReasonID.HasValue ? s.ProjectFinishReason.Name : null,
            }).OrderByDescending(o => o.ID).ToList().Select(s => new
            {
                s.ID,
                s.Code4810,
                s.Name,
                s.Royal,
                //Office = string.Join(",", s.OfficeList),
                Year = s.YearStart.ToString() + (s.YearEnd.HasValue ? "-" + s.YearEnd.ToString() : null),
                s.Province,
                s.Source,
                s.Type,
                State = state.Where(w => w.Value == s.State.ToString()).FirstOrDefault()?.Text,
                s.Office,
                s.Finish
            }).ToList();

            var count = data.Count().ToString("#,0");

            Session["AllProjectId"] = new { data, count };

            return View();
        }

        [HttpPost]
        public ActionResult AllProjectId(FormCollection form)
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.FinishReason = DB.Table.ProjectFinishReasons.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");

            var state = AllProjectController.State();
            ViewBag.State = state;

            var query = LinqQuery.ConditionTrue<AllProject>();
            query = query.And(w => !w.IsDelete);
            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                query = query.And(s => s.Name.Contains(form["FName"]) || s.Code4810.Contains(form["FName"]) || s.Detail.Contains(form["FName"]) || s.Idea.Contains(form["FName"]) || s.Location.Contains(form["FName"]));
                ViewBag.Name = form["FName"];
            }

            if (!string.IsNullOrEmpty(form["FStartYear"]))
            {
                query = query.And(w => w.YearStart >= form["FStartYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(Request.Params["FStartYear"]);
            }

            if (!string.IsNullOrEmpty(form["FEndYear"]))
            {
                query = query.And(w => w.YearStart <= form["FEndYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(Request.Params["FEndYear"]);
            }

            if (!string.IsNullOrEmpty(form["FRoyal"]))
            {
                query = query.And(w => w.RoyalID == form["FRoyal"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyal"]);
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                query = query.And(w => w.Province.RegionID == form["FRegion"].ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(w => w.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            if (!string.IsNullOrEmpty(form["FType"]))
            {
                query = query.And(w => w.TypeID == form["FType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(form["FType"]);
            }

            if (!string.IsNullOrEmpty(form["FSource"]))
            {
                query = query.And(w => w.SourceID == form["FSource"].ToInt());
                (ViewBag.Source as List<SelectListItem>).Select(form["FSource"]);
            }

            if (!string.IsNullOrEmpty(form["FDepartment"]))
            {
                if (!string.IsNullOrEmpty(form["FMinistry"]))
                {
                    ViewBag.Department = DB.Table.Offices.Where(o => o.Parent != form["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }

                var office = new List<int>();
                office.Add(form["FDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FDepartment"].ToInt());
                query = query.And(s => s.ReportOfficetID.HasValue && office.Contains(s.ReportOfficetID.Value));
                (ViewBag.Department as List<SelectListItem>).Select(form["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(form["FMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FMinistry"].ToInt());
                    query = query.And(s => s.ReportOfficetID.HasValue && office.Contains(s.ReportOfficetID.Value));
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(form["FMinistry"]);
            }

            if (!string.IsNullOrEmpty(form["FState"]))
            {
                query = query.And(w => w.State == form["FState"].ToInt());
                (ViewBag.State as List<SelectListItem>).Select(form["FState"]);
            }

            if (form["FFinishReason"] != "")
            {
                query = query.And(w => w.FinishReasonID == form["FFinishReason"].ToInt());
                (ViewBag.FinishReason as List<SelectListItem>).Select(form["FFinishReason"]);
            }

            var data = DB.Table.AllProjects.Where(query).Select(s => new
            {
                s.ID,
                s.Code4810,
                s.Name,
                Royal = s.RoyalID.HasValue ? s.Royalty.Code : null,
                s.YearStart,
                s.YearEnd,
                Province = s.ProvinceID.HasValue ? s.Province.Name : null,
                Source = s.Source.Name,
                Type = s.ProjectType.Name,
                s.State,
                //OfficeList = s.AllProjectOffices.Select(o => o.Office.Name).ToList(),
                Office = s.ReportOfficetID.HasValue ? s.Office.Name : null,
                Finish = s.FinishReasonID.HasValue ? s.ProjectFinishReason.Name : null,
            }).OrderByDescending(o => o.ID).ToList().Select(s => new
            {
                s.ID,
                s.Code4810,
                s.Name,
                s.Royal,
                //Office = string.Join(",", s.OfficeList),
                Year = s.YearStart.ToString() + (s.YearEnd.HasValue ? "-" + s.YearEnd.ToString() : null),
                s.Province,
                s.Source,
                s.Type,
                State = state.Where(w => w.Value == s.State.ToString()).FirstOrDefault()?.Text,
                s.Office,
                s.Finish
            }).ToList();

            var count = data.Count().ToString("#,0");

            Session["AllProjectId"] = new { data, count };

            return View();
        }

        public ActionResult AllProjectOffice()
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.FinishReason = DB.Table.ProjectFinishReasons.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");

            var state = AllProjectController.State();
            ViewBag.State = state;


            var query = LinqQuery.ConditionTrue<AllProject>();
            query = query.And(w => !w.IsDelete);

            if (string.IsNullOrEmpty(Request.Params["FStartYear"]) && string.IsNullOrEmpty(Request.Params["FEndYear"]))
            {
                var year = DateTime.Now.Year + 538;
                query = query.And(w => w.YearStart >= year);
                (ViewBag.StartYear as List<SelectListItem>).Select(year);
            }

            if (!string.IsNullOrEmpty(Request.Params["FStartYear"]))
            {
                query = query.And(w => w.YearStart >= Request.Params["FStartYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(Request.Params["FStartYear"]);
            }

            if (!string.IsNullOrEmpty(Request.Params["FEndYear"]))
            {
                query = query.And(w => w.YearStart <= Request.Params["FEndYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(Request.Params["FEndYear"]);
            }

            if (!string.IsNullOrEmpty(Request.Params["FRoyal"]))
            {
                var rid = (ViewBag.Royalty as List<SelectListItem>).Where(w => w.Text == Request.Params["FRoyal"]).FirstOrDefault();
                query = query.And(w => w.RoyalID == rid.ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(rid.Value);
            }

            if (!string.IsNullOrEmpty(Request.QueryString["FRegion"]))
            {
                var rid = (ViewBag.Region as List<SelectListItem>).Where(w => w.Text == Request.QueryString["FRegion"]).FirstOrDefault();
                query = query.And(w => w.Province.RegionID == rid.Value.ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(rid.Value);
            }

            var data = DB.Table.AllProjects.Where(query).Select(s => new
            {
                s.ID,
                s.Code4810,
                s.Name,
                Royal = s.RoyalID.HasValue ? s.Royalty.Code : null,
                s.YearStart,
                s.YearEnd,
                Province = s.ProvinceID.HasValue ? s.Province.Name : null,
                Source = s.Source.Name,
                Type = s.ProjectType.Name,
                OfficeList = s.AllProjectOffices.Select(o => o.Office.Name).ToList(),
                Office = s.ReportOfficetID.HasValue ? s.Office.Name : null,
            }).OrderByDescending(o => o.ID).ToList().Select(s => new
            {
                s.ID,
                s.Code4810,
                s.Name,
                s.Royal,
                OfficeList = string.Join(",", s.OfficeList),
                s.Province,
                s.Source,
                s.Type,
                s.YearStart,
                s.YearEnd,
                s.Office,
            }).ToList();

            var count = data.Count().ToString("#,0");

            Session["AllProjectOffice"] = new { data, count };

            return View();
        }

        [HttpPost]
        public ActionResult AllProjectOffice(FormCollection form)
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.FinishReason = DB.Table.ProjectFinishReasons.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");

            var state = AllProjectController.State();
            ViewBag.State = state;

            var query = LinqQuery.ConditionTrue<AllProject>();
            query = query.And(w => !w.IsDelete);
            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                query = query.And(s => s.Name.Contains(form["FName"]) || s.Code4810.Contains(form["FName"]) || s.Detail.Contains(form["FName"]) || s.Idea.Contains(form["FName"]) || s.Location.Contains(form["FName"]));
                ViewBag.Name = form["FName"];
            }

            if (!string.IsNullOrEmpty(form["FStartYear"]))
            {
                query = query.And(w => w.YearStart >= form["FStartYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(Request.Params["FStartYear"]);
            }

            if (!string.IsNullOrEmpty(form["FEndYear"]))
            {
                query = query.And(w => w.YearStart <= form["FEndYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(Request.Params["FEndYear"]);
            }

            if (!string.IsNullOrEmpty(form["FRoyal"]))
            {
                query = query.And(w => w.RoyalID == form["FRoyal"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyal"]);
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                query = query.And(w => w.Province.RegionID == form["FRegion"].ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(w => w.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            if (!string.IsNullOrEmpty(form["FType"]))
            {
                query = query.And(w => w.TypeID == form["FType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(form["FType"]);
            }

            if (!string.IsNullOrEmpty(form["FSource"]))
            {
                query = query.And(w => w.SourceID == form["FSource"].ToInt());
                (ViewBag.Source as List<SelectListItem>).Select(form["FSource"]);
            }

            if (!string.IsNullOrEmpty(form["FDepartment"]))
            {
                if (!string.IsNullOrEmpty(form["FMinistry"]))
                {
                    ViewBag.Department = DB.Table.Offices.Where(o => o.Parent != form["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }

                var office = new List<int>();
                office.Add(form["FDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FDepartment"].ToInt());
                query = query.And(s => s.ReportOfficetID.HasValue && office.Contains(s.ReportOfficetID.Value));
                (ViewBag.Department as List<SelectListItem>).Select(form["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(form["FMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FMinistry"].ToInt());
                    query = query.And(s => s.ReportOfficetID.HasValue && office.Contains(s.ReportOfficetID.Value));
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(form["FMinistry"]);
            }

            if (!string.IsNullOrEmpty(form["FState"]))
            {
                query = query.And(w => w.State == form["FState"].ToInt());
                (ViewBag.State as List<SelectListItem>).Select(form["FState"]);
            }

            if (form["FFinishReason"] != "")
            {
                query = query.And(w => w.FinishReasonID == form["FFinishReason"].ToInt());
                (ViewBag.FinishReason as List<SelectListItem>).Select(form["FFinishReason"]);
            }

            var data = DB.Table.AllProjects.Where(query).Select(s => new
            {
                s.ID,
                s.Code4810,
                s.Name,
                Royal = s.RoyalID.HasValue ? s.Royalty.Code : null,
                s.YearStart,
                s.YearEnd,
                Province = s.ProvinceID.HasValue ? s.Province.Name : null,
                Source = s.Source.Name,
                Type = s.ProjectType.Name,
                OfficeList = s.AllProjectOffices.Select(o => o.Office.Name).ToList(),
                Office = s.ReportOfficetID.HasValue ? s.Office.Name : null,
            }).OrderByDescending(o => o.ID).ToList().Select(s => new
            {
                s.ID,
                s.Code4810,
                s.Name,
                s.Royal,
                OfficeList = string.Join(",", s.OfficeList),
                s.Province,
                s.Source,
                s.Type,
                s.YearStart,
                s.YearEnd,
                s.Office,
            }).ToList();

            var count = data.Count().ToString("#,0");

            Session["AllProjectOffice"] = new { data, count };

            return View();
        }

        public ActionResult Track()
        {
            ViewBag.Project = DB.Table.AllProjects.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Track>();

            if (!string.IsNullOrEmpty(Request.QueryString["StartYear"]))
            {
                query = query.And(w => w.Year >= Request.QueryString["StartYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(Request.QueryString["StartYear"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["EndYear"]))
            {
                query = query.And(w => w.Year <= Request.QueryString["EndYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(Request.QueryString["EndYear"]);
            }

            if (string.IsNullOrEmpty(Request.QueryString["StartYear"]) && string.IsNullOrEmpty(Request.QueryString["EndYear"]))
            {
                var year = DateTime.Now.Year + 543;
                query = query.And(w => w.Year >= year);
            }


            if (!string.IsNullOrEmpty(Request.QueryString["Region"]))
            {
                var rid = (ViewBag.Region as List<SelectListItem>).Where(w => w.Text == Request.QueryString["Region"]).FirstOrDefault();
                query = query.And(w => w.AllProject.Province.RegionID == rid.Value.ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(rid.Value);
            }

            var data = DB.Table.Tracks.Where(query).Select(s => new
            {
                s.ID,
                s.Year,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Region = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Region.Name : "",
                s.Office,
                s.Problem,
                s.UpdateDate
            }).OrderByDescending(o => o.UpdateDate).ToList();

            var count = data.Count().ToString("#,0");

            Session["Track"] = new { data, count };

            return View();
        }

        [HttpPost]
        public ActionResult Track(FormCollection form)
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Project = DB.Table.AllProjects.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Track>();


            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                query = query.And(s => s.AllProject.Name.Contains(form["FName"]) || s.Benefit.Contains(form["FName"]) || s.BenefitAbstract.Contains(form["FName"]));
                ViewBag.Name = form["FName"];
            }

            if (!string.IsNullOrEmpty(form["FStartYear"]))
            {
                query = query.And(s => s.Year >= form["FStartYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(form["FStartYear"]);
            }
            if (!string.IsNullOrEmpty(form["FEndYear"]))
            {
                query = query.And(s => s.Year <= form["FEndYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(form["FEndYear"]);
            }
            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.AllProject.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }
            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.AllProject.Province.RegionID == form["FRegion"].ToInt());
                }
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }
            if (!string.IsNullOrEmpty(form["FProject"]))
            {
                query = query.And(s => s.ProjectID == form["FRoyal"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
            }

            if (!string.IsNullOrEmpty(form["FDepartment"]))
            {
                if (!string.IsNullOrEmpty(form["FMinistry"]))
                {
                    ViewBag.Department = DB.Table.Offices.Where(o => o.Parent != form["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }

                var office = new List<int>();
                office.Add(form["FDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FDepartment"].ToInt());
                query = query.And(s => s.AllProject.ReportOfficetID.HasValue && office.Contains(s.AllProject.ReportOfficetID.Value));
                (ViewBag.Department as List<SelectListItem>).Select(form["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(form["FMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FMinistry"].ToInt());
                    query = query.And(s => s.AllProject.ReportOfficetID.HasValue && office.Contains(s.AllProject.ReportOfficetID.Value));
                    ViewBag.Department = DB.Table.Offices.Where(o => o.Parent == form["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(form["FMinistry"]);
            }

            var data = DB.Table.Tracks.Where(query).Select(s => new
            {
                s.ID,
                s.Year,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Region = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Region.Name : "",
                s.Office,
                s.Problem,
                s.UpdateDate
            }).OrderByDescending(o => o.UpdateDate).ToList();

            var count = data.Count().ToString("#,0");

            Session["Track"] = new { data, count };

            return View();
        }


        public ActionResult TrackProblem()
        {
            ViewBag.Project = DB.Table.AllProjects.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            var yearList = Utility.CreateYearList();
            yearList.RemoveAt(0);
            yearList[0].Selected = true;
            ViewBag.Year = yearList;

            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;

            var rawData = DB.Table.Tracks.Where(w=> w.Year <= year && w.Year >= year -2).Select(s => new
            {
                s.ID,
                s.Year,
                ProjectID = s.AllProject.ID,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Region = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Region.Name : "",
                s.Problem,

            }).OrderByDescending(o => o.Year).ToList();

            var data = rawData.GroupBy(g => g.ProjectID).Select(s =>
              {
                  var Problem1 = "";
                  var Problem2 = "";
                  var Problem3 = "";
                  var list = s.ToList();
                  
                  for (int i = 0; i < list.Count; i++)
                  {
                      if(year == list[i].Year)
                      {
                          Problem1 = string.IsNullOrEmpty(list[i].Problem) ? "ไม่มีปัญหา" : list[i].Problem;
                      }
                      else if (year -1 == list[i].Year)
                      {
                          Problem2 = string.IsNullOrEmpty(list[i].Problem) ? "ไม่มีปัญหา" : list[i].Problem;
                      }
                      else if (year - 2 == list[i].Year)
                      {
                          Problem3 = string.IsNullOrEmpty(list[i].Problem) ? "ไม่มีปัญหา" : list[i].Problem;
                      }
                  }
                  return new { list[0].ID, list[0].Project, list[0].Province, list[0].Region, Problem1, Problem2, Problem3 };
  
              }).ToList();

            var count = data.Count().ToString("#,0");

            Session["TrackProblem"] = new { data, count , year };

            return View();
        }

        [HttpPost]
        public ActionResult TrackProblem(FormCollection form)
        {
            var yearList = Utility.CreateYearList();
            yearList.RemoveAt(0);
            ViewBag.Year = yearList;

            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Project = DB.Table.AllProjects.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Track>();

            var year = form["FYear"].ToInt();
            query = query.And(s => s.Year <= year && s.Year >= year - 2);
            (ViewBag.Year as List<SelectListItem>).Select(form["FYear"]);


            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                query = query.And(s => s.AllProject.Name.Contains(form["FName"]) || s.Benefit.Contains(form["FName"]) || s.BenefitAbstract.Contains(form["FName"]));
                ViewBag.Name = form["FName"];
            }

         
            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.AllProject.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }
            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.AllProject.Province.RegionID == form["FRegion"].ToInt());
                }
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }
            if (!string.IsNullOrEmpty(form["FProject"]))
            {
                query = query.And(s => s.ProjectID == form["FRoyal"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
            }

            if (!string.IsNullOrEmpty(form["FDepartment"]))
            {
                if (!string.IsNullOrEmpty(form["FMinistry"]))
                {
                    ViewBag.Department = DB.Table.Offices.Where(o => o.Parent != form["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }

                var office = new List<int>();
                office.Add(form["FDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FDepartment"].ToInt());
                query = query.And(s => s.AllProject.ReportOfficetID.HasValue && office.Contains(s.AllProject.ReportOfficetID.Value));
                (ViewBag.Department as List<SelectListItem>).Select(form["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(form["FMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FMinistry"].ToInt());
                    query = query.And(s => s.AllProject.ReportOfficetID.HasValue && office.Contains(s.AllProject.ReportOfficetID.Value));
                    ViewBag.Department = DB.Table.Offices.Where(o => o.Parent == form["FMinistry"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(form["FMinistry"]);
            }

            var rawData = DB.Table.Tracks.Where(query).Select(s => new
            {
                s.ID,
                s.Year,
                ProjectID = s.AllProject.ID,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Region = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Region.Name : "",
                s.Problem,

            }).OrderByDescending(o => o.Year).ToList();

            var data = rawData.GroupBy(g => g.ProjectID).Select(s =>
            {
                var Problem1 = "";
                var Problem2 = "";
                var Problem3 = "";
                var list = s.ToList();

                for (int i = 0; i < list.Count; i++)
                {
                    if (year == list[i].Year)
                    {
                        Problem1 = string.IsNullOrEmpty(list[i].Problem) ? "ไม่มีปัญหา" : list[i].Problem;
                    }
                    else if (year - 1 == list[i].Year)
                    {
                        Problem2 = string.IsNullOrEmpty(list[i].Problem) ? "ไม่มีปัญหา" : list[i].Problem;
                    }
                    else if (year - 2 == list[i].Year)
                    {
                        Problem3 = string.IsNullOrEmpty(list[i].Problem) ? "ไม่มีปัญหา" : list[i].Problem;
                    }
                }
                return new { list[0].ID, list[0].Project, list[0].Province, list[0].Region, Problem1, Problem2, Problem3 };

            }).ToList();

            var count = data.Count().ToString("#,0");

            Session["TrackProblem"] = new { data, count, year };

            return View();
        }
        public ActionResult TrackPerson()
        {
            var year = DateTime.Now.Year + 543;


            ViewBag.StartYear = Utility.CreateYearList().Select(year);


            var data = DB.Table.Tracks.Where(w=>w.Year == year).Select(s => new
            {
                s.ID,
                s.AllProject.Code4810,
                s.Year,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Region = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Region.Name : "",
                s.Position,
                s.Report,
                s.Office,
                s.Phone
            }).OrderByDescending(o => o.ID).ToList();

            var count = data.Count().ToString("#,0");

            Session["TrackPerson"] = new { data, count, year };

            return View();
        }

        [HttpPost]
        public ActionResult TrackPerson(FormCollection form)
        {
            var year = 0;

            var query = LinqQuery.ConditionTrue<Track>();
            if (!string.IsNullOrEmpty(form["FStartYear"]))
            {
                year = form["FStartYear"].ToInt();
                query = query.And(s => s.Year == year);

            }
            else
            {
                year = DateTime.Now.Year + 543;
            }

            ViewBag.StartYear = Utility.CreateYearList().Select(year);


            var data = DB.Table.Tracks.Where(w => w.Year == year).Select(s => new
            {
                s.ID,
                s.AllProject.Code4810,
                s.Year,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Region = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Region.Name : "",
                s.Position,
                s.Report,
                s.Office,
                s.Phone
            }).OrderByDescending(o => o.ID).ToList();

            var count = data.Count().ToString("#,0");

            Session["TrackPerson"] = new { data, count };

            return View();
        }

        public ActionResult TrackBenefit()
        {
            var year = DateTime.Now.Year + 543;

            ViewBag.StartYear = Utility.CreateYearList().Select(year);

            var data = DB.Table.Tracks.Where(w => w.Year == year).Select(s => new
            {
                s.ID,
                s.AllProject.Code4810,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Region = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Region.Name : "",
                BenefitAreaRainy = s.AllProject.BenefitAreaRainy,
                BenefitAreaRainy2 = s.BenefitAreaRainy,
                BenefitAreaSummer = s.AllProject.BenefitAreaSummer,
                BenefitAreaSummer2 = s.BenefitAreaSummer,
                BenefitVillage = s.AllProject.BenefitVillage,
                BenefitVillage2 = s.BenefitVillage,
                BenefitHouseHold = s.AllProject.BenefitHouseHold,
                BenefitHouseHold2 = s.BenefitHouseHold,
                BenefitCitizen = s.AllProject.BenefitCitizen,
                BenefitCitizen2 = s.BenefitCitizen,
                Capacity = s.AllProject.Capacity,
                Capacity2 = s.Capacity,
                Problem = string.IsNullOrEmpty(s.Problem) ? "ไม่มี":"มี"
            }).OrderByDescending(o => o.ID).ToList();

            var count = data.Count().ToString("#,0");

            Session["TrackBenefit"] = new { data, count };

            return View();
        }

        [HttpPost]
        public ActionResult TrackBenefit(FormCollection form)
        {
            var year = 0;

            var query = LinqQuery.ConditionTrue<Track>();
            if (!string.IsNullOrEmpty(form["FStartYear"]))
            {
                year = form["FStartYear"].ToInt();
                query = query.And(s => s.Year == year);

            }
            else
            {
                year = DateTime.Now.Year + 543;
            }

            ViewBag.StartYear = Utility.CreateYearList().Select(year);

            var data = DB.Table.Tracks.Where(w => w.Year == year).Select(s => new
            {
                s.ID,
                s.AllProject.Code4810,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Region = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Region.Name : "",
                BenefitAreaRainy = s.AllProject.BenefitAreaRainy,
                BenefitAreaRainy2 = s.BenefitAreaRainy,
                BenefitAreaSummer = s.AllProject.BenefitAreaSummer,
                BenefitAreaSummer2 = s.BenefitAreaSummer,
                BenefitVillage = s.AllProject.BenefitVillage,
                BenefitVillage2 = s.BenefitVillage,
                BenefitHouseHold = s.AllProject.BenefitHouseHold,
                BenefitHouseHold2 = s.BenefitHouseHold,
                BenefitCitizen = s.AllProject.BenefitCitizen,
                BenefitCitizen2 = s.BenefitCitizen,
                Capacity = s.AllProject.Capacity,
                Capacity2 = s.Capacity,
                Problem = string.IsNullOrEmpty(s.Problem) ? "ไม่มี" : "มี"
            }).OrderByDescending(o => o.ID).ToList();

            var count = data.Count().ToString("#,0");

            Session["TrackBenefit"] = new { data, count };

            return View();
        }


        public ActionResult Confer()
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.Where(w=>w.Code != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            

            var data = DB.Table.Confers.Select(s => new
            {
                s.ID,
                s.Name,
                s.PetitionNumber,
                s.ProjectDate,
                Royal = s.Royalty.Name,
                Province = s.Province.Name,
            }).OrderByDescending(o => o.ProjectDate).ToList();

            var count = data.Count().ToString("#,0");

            Session["Confer"] = new { data, count };

            return View();
        }

        [HttpPost]
        public ActionResult Confer(FormCollection form)
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royalty = DB.Table.Royalties.Where(w => w.Code != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Confer>();


            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                query = query.And(s => s.Name.Contains(form["FName"]) || s.Idear.Contains(form["FName"]));
                ViewBag.Name = form["FName"];
            }

            //if (!string.IsNullOrEmpty(form["FSYear"]))
            //{
            //    query = query.And(s => s.ProjectDate >= form["FStartDate"].ToDateTime());
            //    ViewBag.FStartDate = form["FStartDate"];
            //}
            //if (!string.IsNullOrEmpty(form["FEYear"]))
            //{
            //    query = query.And(s => s.ProjectDate <= form["FEndDate"].ToDateTime());
            //    ViewBag.FEndDate = form["FEndDate"];
            //}

            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                query = query.And(s => (s.ProjectDate.Month > 9 ? s.ProjectDate.Year + 1 : s.ProjectDate.Year) >= (form["FSYear"].ToInt() - 543));
                (ViewBag.StartYear as List<SelectListItem>).Select(form["FSYear"]);

            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                query = query.And(s => (s.ProjectDate.Month > 9 ? s.ProjectDate.Year +1 : s.ProjectDate.Year) <= (form["FEYear"].ToInt() - 543));
                (ViewBag.EndYear as List<SelectListItem>).Select(form["FEYear"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }
            if (!string.IsNullOrEmpty(form["FRoyal"]))
            {
                query = query.And(s => s.RoyalID == form["FRoyal"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyal"]);
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.Province.RegionID == form["FRegion"].ToInt());
                }
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }
            
            var data = DB.Table.Confers.Where(query).Select(s => new
            {
                s.ID,
                s.Name,
                s.PetitionNumber,
                s.ProjectDate,
                Royal = s.Royalty.Name,
                Province = s.Province.Name,
            }).OrderByDescending(o => o.ProjectDate).ToList();

            var count = data.Count().ToString("#,0");

            Session["Confer"] = new { data, count };

            return View();
        }


        public ActionResult Petition()
        {
            //var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var year = DateTime.Now.Year + 543;
            ViewBag.StartYear = Utility.CreateYearList(year);
            ViewBag.EndYear = Utility.CreateYearList(year);
            
            var data = DB.Table.Petitions.Where(w => w.Year == year).ToList();
            var result = Petition(data);

            var count = data.Count().ToString("#,0");

            Session["Petition"] = new { result, count };

            return View();
        }

        [HttpPost]
        public ActionResult Petition(FormCollection form)
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();

            var query = LinqQuery.ConditionTrue<Petition>();

            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                query = query.And(s => s.Year >= form["FSYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(form["FSYear"]);

            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                query = query.And(s => s.Year <= form["FEYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(form["FEYear"]);
            }

            var data = DB.Table.Petitions.Where(query).ToList();
            var result = Petition(data);

            var count = data.Count().ToString("#,0");

            Session["Petition"] = new { result, count };

            return View();
        }

        public ActionResult PetitionStep()
        {
            var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            ViewBag.StartYear = Utility.CreateYearList(year);
            ViewBag.EndYear = Utility.CreateYearList(year);
           
            var data = DB.Table.Petitions.Where(w => w.Year == year).ToList();
            var result = PetitionStep(data);

            var count = data.Count().ToString("#,0");

            Session["PetitionStep"] = new { result, count };

            return View();
        }

        [HttpPost]
        public ActionResult PetitionStep(FormCollection form)
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();

            var query = LinqQuery.ConditionTrue<Petition>();

            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                query = query.And(s => s.Year >= form["FSYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(form["FSYear"]);

            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                query = query.And(s => s.Year <= form["FEYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(form["FEYear"]);
            }

            var data = DB.Table.Petitions.Where(query).ToList();
            var result = PetitionStep(data);

            var count = data.Count().ToString("#,0");

            Session["PetitionStep"] = new { result, count };

            return View();
        }

        public ActionResult PetitionYear()
        {
            var year =  DateTime.Now.Year + 543;
            ViewBag.StartYear = Utility.CreateYearList(year);
            ViewBag.EndYear = Utility.CreateYearList(year);
            
            var data = DB.Table.Petitions.Where(w => w.Year == year).ToList();
            var result = PetitionYear(data);

            var count = data.Count().ToString("#,0");

            Session["PetitionYear"] = new {  result, count };

            return View();
        }

        [HttpPost]
        public ActionResult PetitionYear(FormCollection form)
        {
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();

            var query = LinqQuery.ConditionTrue<Petition>();

            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                query = query.And(s => s.Year >= form["FSYear"].ToInt());
                (ViewBag.StartYear as List<SelectListItem>).Select(form["FSYear"]);

            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                query = query.And(s => s.Year <= form["FEYear"].ToInt());
                (ViewBag.EndYear as List<SelectListItem>).Select(form["FEYear"]);
            }

            var data = DB.Table.Petitions.Where(query).ToList();
            var result = PetitionYear(data);

            var count = data.Count().ToString("#,0");

            Session["PetitionYear"] = new { result, count };

            return View();
        }


        private List<ReportData> PetitionYear(List<Petition> data)
        {
            var result = new List<ReportData>();

            var years = data.Select(s => s.Year).Distinct().ToList();

            int sum1 = 0, sum2 = 0, sum3 = 0, sum4 = 0, sum5 = 0, sum6 =0, sum7 = 0;

            var count = 0;

            foreach (var item in years)
            {
                var dataYear = data.Where(w => w.Year == item).ToList();
                var obj = new ReportData { Text = item.ToString() };

                count = dataYear.Count();
                obj.Data.Add(count);
                sum1 += count;

                count = data.Where(w => w.LastStep >= 5 && w.LastStep < 7 && w.PetitionSteps.Any(a => a.Step == 6 && a.Person != null) == false).Count();
                obj.Data.Add(count);
                sum2 += count;

                count = data.Where(w => w.LastStep >= 5 && w.LastStep < 7 && w.PetitionSteps.Any(a => a.Step == 6 && a.Person == null) == false).Count();
                obj.Data.Add(count);
                sum3 += count;

                count = data.Where(w => w.LastStep > 10 && w.LastStep < 13).Count();
                obj.Data.Add(count);
                sum4 += count;

                count = data.Where(w => w.LastStep == 13).Count();
                obj.Data.Add(count);
                sum5 += count;

                count = data.Where(w => w.PetitionProjects.Any(a => a.Type == 1)).Count();
                obj.Data.Add(count);
                sum6 += count;

                count = data.Where(w => w.PetitionProjects.Any(a => a.Type == 2)).Count();
                obj.Data.Add(count);
                sum7 += count;

                result.Add(obj);
            }

            result.Add(new ReportData { Text = "รวม", Data = new List<int> { sum1, sum2, sum3, sum4, sum5, sum6, sum7 } });

            return result;
        }

        private List<ReportData> PetitionStep(List<Petition> data)
        {
            var result = new List<ReportData>();

            var regions = DB.Table.Regions.Where(w => w.ID < 5).OrderBy(o => o.Priority).Select(s => new
            {
                s.ID,
                s.Name
            }).ToList();

            var sum = 0;

            var row1 = new ReportData { Text = "รอทำหนังสือแจ้งหน่วย" };
            var data1 = data.Where(w => w.LastStep == 1).ToList();
            foreach (var item in regions)
            {
                var count = data1.Where(w => w.Province.RegionID == item.ID).Count();
                row1.Data.Add(count);
                sum += count;
            }
            row1.Data.Add(sum);
            result.Add(row1);

            sum = 0;
            var row2 = new ReportData { Text = "รอลงพื้นที่" };
            var data2 = data.Where(w => w.LastStep >= 5 && w.LastStep < 7 && w.PetitionSteps.Any(a => a.Step == 6 && a.Person != null) == false).ToList();
            foreach (var item in regions)
            {
                var count = data2.Where(w => w.Province.RegionID == item.ID).Count();
                row2.Data.Add(count);
                sum += count;
            }
            row2.Data.Add(sum);
            result.Add(row2);

            sum = 0;
            var row3 = new ReportData { Text = "รอข้อมูลจากหน่วยงาน" };
            var data3 = data.Where(w => w.LastStep >= 5 && w.LastStep < 7 && w.PetitionSteps.Any(a=>a.Step == 6 && a.Person == null) == false).ToList();
            foreach (var item in regions)
            {
                var count = data3.Where(w => w.Province.RegionID == item.ID).Count();
                row3.Data.Add(count);
                sum += count;
            }
            row3.Data.Add(sum);
            result.Add(row3);

            sum = 0;
            var row4 = new ReportData { Text = "ข้อมูลครบรอตอบสำนักพระราชวัง" };
            var data4 = data.Where(w => w.LastStep > 10 && w.LastStep < 13).ToList();
            foreach (var item in regions)
            {
                var count = data4.Where(w => w.Province.RegionID == item.ID).Count();
                row4.Data.Add(count);
                sum += count;
            }
            row4.Data.Add(sum);
            result.Add(row4);

            sum = 0;
            var row5 = new ReportData { Text = "รอหนังสือตอบกลับจากสำนักพระราชวัง" };
            var data5 = data.Where(w => w.LastStep == 13).ToList();
            foreach (var item in regions)
            {
                var count = data5.Where(w => w.Province.RegionID == item.ID).Count();
                row5.Data.Add(count);
                sum += count;
            }
            row5.Data.Add(sum);
            result.Add(row5);

            sum = 0;
            var row6 = new ReportData { Text = "ได้รับหนังสือตอบกลับจากสำนักพระราชวัง" };
            var data6 = data.Where(w => w.LastStep == 14).ToList();
            foreach (var item in regions)
            {
                var count = data6.Where(w => w.Province.RegionID == item.ID).Count();
                row6.Data.Add(count);
                sum += count;
            }
            row6.Data.Add(sum);
            result.Add(row6);

            sum = 0;
            var row7 = new ReportData { Text = "ทรงรับ" };
            var data7 = data.Where(w => w.PetitionProjects.Any(a=>a.Type == 1)).ToList();
            foreach (var item in regions)
            {
                var count = data7.Where(w => w.Province.RegionID == item.ID).Count();
                row7.Data.Add(count);
                sum += count;
            }
            row7.Data.Add(sum);
            result.Add(row7);

            sum = 0;
            var row8 = new ReportData { Text = "ทรงช่วยเหลือแนวทางอื่น" };
            var data8 = data.Where(w => w.PetitionProjects.Any(a => a.Type == 2)).ToList();
            foreach (var item in regions)
            {
                var count = data8.Where(w => w.Province.RegionID == item.ID).Count();
                row8.Data.Add(count);
                sum += count;
            }
            row8.Data.Add(sum);
            result.Add(row8);

            return result;
        }

        private List<ReportData> Petition(List<Petition> data)
        {
            var result = new List<ReportData>();

            var regions = DB.Table.Regions.Where(w => w.ID < 5).OrderBy(o => o.Priority).Select(s => new
            {
                s.ID,
                s.Name
            }).ToList();

            var sum = 0;

            var row1 = new ReportData { Text = "ฎีกาเข้า" };
            foreach (var item in regions)
            {
                var count = data.Where(w => w.Province.RegionID == item.ID).Count();
                row1.Data.Add(count);
                sum += count;
            }
            row1.Data.Add(sum);
            result.Add(row1);

            sum = 0;
            var row2 = new ReportData { Text = "ฎีกาตอบที่ตอบสำนักพระราชวัง" };
            var data2 = data.Where(w => w.PetitionSteps.Any(a => a.Step == 9 || a.Step == 13)).ToList();
            foreach (var item in regions)
            {
                var count = data2.Where(w => w.Province.RegionID == item.ID).Count();
                row2.Data.Add(count);
                sum += count;
            }
            row2.Data.Add(sum);
            result.Add(row2);

            sum = 0;
            var row3 = new ReportData { Text = "ฎีกาที่ทรงรับเป็นโครงการอันเนื่องมาจากพระราชดำริ" };
            var data3 = data.Where(w => w.PetitionProjects.Any(a => a.Type == 1)).ToList();
            foreach (var item in regions)
            {
                var count = data3.Where(w => w.Province.RegionID == item.ID).Count();
                row3.Data.Add(count);
                sum += count;
            }
            row3.Data.Add(sum);
            result.Add(row3);

            sum = 0;
            var row4 = new ReportData { Text = "ฎีกาที่ทรงช่วยเหลือแนวทางอื่นๆ" };
            var data4 = data.Where(w => w.PetitionProjects.Any(a => a.Type == 2)).ToList();
            foreach (var item in regions)
            {
                var count = data4.Where(w => w.Province.RegionID == item.ID).Count();
                row4.Data.Add(count);
                sum += count;
            }
            row4.Data.Add(sum);
            result.Add(row4);

            return result;
        }

        

        public ActionResult Report(string reportID)
        {
            XtraReport report = null;
            if (reportID == "Plan")
            {
                var data = Session["Plan"];
                report = new Report.Plan(data);
            }
            else if (reportID == "Type")
            {
                var data = Session["Type"];
                report = new Report.Type(data);
            }
            else if (reportID == "Region")
            {
                var data = Session["Region"];
                report = new Report.Region(data);
            }
            else if (reportID == "Royalty")
            {
                var data = Session["Royalty"];
                report = new Report.Royalty(data); 
            }
            else if (reportID == "State")
            {
                var data = Session["State"];
                report = new Report.State(data);
            }
            else if (reportID == "StateSubProject")
            {
                var data = Session["StateSubProject"];
                report = new Report.StateSubProject(data);
            }
            else if (reportID == "SubProject")
            {
                var data = Session["SubProject"];
                report = new Report.SubProject(data);
            }
            else if (reportID == "Ministry")
            {
                var data = Session["Ministry"];
                report = new Report.Ministry(data);
            }
            else if (reportID == "Progress")
            {
                var data = Session["Progress"];
                report = new Report.Progress(data);
            }
            else if (reportID == "Summary")
            {
                var data = Session["Summary"];
                report = new Report.Summary(data);
            }
            else if (reportID == "Duty")
            {
                var data = Session["Duty"];
                report = new Report.Duty(data);
            }
            else if (reportID == "Speech")
            {
                var data = Session["Speech"];
                report = new Report.Speech(data); 
            }
            else if (reportID == "InitProject")
            {
                var data = Session["InitProject"];
                report = new Report.InitProject(data);
            }
            else if (reportID == "AllProject")
            {
                var data = Session["AllProject"];
                report = new Report.AllProject(data); 
            }
            else if (reportID == "AllProjectId")
            {
                var data = Session["AllProjectId"];
                report = new Report.AllProjectId(data);
            }
            else if (reportID == "AllProjectId")
            {
                var data = Session["AllProjectId"];
                report = new Report.AllProjectId(data);
            }
            else if (reportID == "AllProjectOffice")
            {
                var data = Session["AllProjectOffice"];
                report = new Report.AllProjectOffice(data);
            }
            else if (reportID == "Track")
            {
                var data = Session["Track"];
                report = new Report.Track(data);
            }
            else if (reportID == "TrackProblem")
            {
                var data = Session["TrackProblem"];
                report = new Report.TrackProblem(data);
            }
            else if (reportID == "Confer")
            {
                var data = Session["Confer"];
                report = new Report.Confer(data);
            }
            else if (reportID == "TrackPerson")
            {
                var data = Session["TrackPerson"];
                report = new Report.TrackPerson(data);
            }
            else if (reportID == "TrackBenefit")
            {
                var data = Session["TrackBenefit"];
                report = new Report.TrackBenefit(data);
            }
            else if (reportID == "Petition")
            {
                var data = Session["Petition"];
                report = new Report.Petition(data);
            }
            else if (reportID == "PetitionStep")
            {
                var data = Session["PetitionStep"];
                report = new Report.PetitionStep(data);
            }
            else if (reportID == "PetitionYear")
            {
                var data = Session["PetitionYear"];
                report = new Report.PetitionYear(data);
            }
            return PartialView(report);
        }

        public ActionResult Export(string reportID)
        {
            XtraReport report = null;
            if (reportID == "Plan")
            {
                var data = Session["Plan"];
                report = new Report.PlanExcel(data);
            }
            else if (reportID == "Type")
            {
                var data = Session["Type"];
                report = new Report.Type(data);
            }
            else if (reportID == "Region")
            {
                var data = Session["Region"];
                report = new Report.Region(data);
            }
            else if (reportID == "Royalty")
            {
                var data = Session["Royalty"];
                report = new Report.Royalty(data);
            }
            else if (reportID == "State")
            {
                var data = Session["State"];
                report = new Report.State(data);
            }
            else if (reportID == "Ministry")
            {
                var data = Session["Ministry"];
                report = new Report.Ministry(data);
            }
            else if (reportID == "Progress")
            {
                var data = Session["Progress"];
                report = new Report.Progress(data);
            }
            else if (reportID == "StateSubProject")
            {
                var data = Session["StateSubProject"];
                report = new Report.StateSubProject(data);
            }
            else if (reportID == "SubProject")
            {
                var data = Session["SubProject"];
                report = new Report.SubProject(data);
            }
            else if (reportID == "Summary")
            {
                var data = Session["Summary"];
                report = new Report.Summary(data);
            }
            else if (reportID == "Duty")
            {
                var data = Session["Duty"];
                report = new Report.Duty(data);
            }
            else if (reportID == "Speech")
            {
                var data = Session["Speech"];
                report = new Report.Speech(data);
            }
            else if (reportID == "InitProject")
            {
                var data = Session["InitProject"];
                report = new Report.InitProject(data);
            }
            else if (reportID == "AllProject")
            {
                var data = Session["AllProject"];
                report = new Report.AllProject(data);
            }
            else if (reportID == "AllProjectId")
            {
                var data = Session["AllProjectId"];
                report = new Report.AllProjectId(data);
            }
            else if (reportID == "AllProjectOffice")
            {
                var data = Session["AllProjectOffice"];
                report = new Report.AllProjectOffice(data);
            }
            else if (reportID == "Track")
            {
                var data = Session["Track"];
                report = new Report.Track(data);
            }
            else if (reportID == "TrackProblem")
            {
                var data = Session["TrackProblem"];
                report = new Report.TrackProblem(data);
            }
            else if (reportID == "Confer")
            {
                var data = Session["Confer"];
                report = new Report.Confer(data);
            }
            else if (reportID == "TrackPerson")
            {
                var data = Session["TrackPerson"];
                report = new Report.TrackPerson(data);
            }
            else if (reportID == "TrackBenefitExcel")
            {
                var data = Session["TrackBenefit"];
                report = new Report.TrackBenefitExcel(data);
            }
            else if (reportID == "Petition")
            {
                var data = Session["Petition"];
                report = new Report.Petition(data);
            }
            else if (reportID == "PetitionStep")
            {
                var data = Session["PetitionStep"];
                report = new Report.PetitionStep(data);
            }
            else if (reportID == "PetitionYear")
            {
                var data = Session["PetitionYear"];
                report = new Report.PetitionYear(data);
            }
            return DevExpress.Web.Mvc.ReportViewerExtension.ExportTo(report);
        }

        

        //private List<SelectListItem> CreateSubProjectState()
        //{
        //    return  new List<SelectListItem>
        //    {
        //        new SelectListItem { Text="ทั้งหมด" , Value="" },
        //        new SelectListItem { Text="อยู่ระหว่างหน่วยงานขออนุมัติเงินงวด" , Value="1" },
        //        new SelectListItem { Text="อยู่ระหว่างสงป.พิจารณาอนุมัติเงินงวด" , Value="2" },
        //        new SelectListItem { Text="อยู่ระหว่างดำเนินการ" , Value="3" },
        //        new SelectListItem { Text="โครงการแล้วเสร็จ" , Value="4" },
        //    };
        //}

        private System.Linq.Expressions.Expression<Func<Models.Plan, bool>> CreateQueryPlan(FormCollection form, out string QS)
        {
            var query = LinqQuery.ConditionTrue<Plan>();
            QS = "";

            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                query = query.And(s => s.Name.Contains(name) || s.SubProject.Name.Contains(name) || s.SubProject.Project.Name.Contains(name));
                ViewBag.FName = form["FName"];
                QS += "&Name=" + form["FName"];
            }

            if (!string.IsNullOrEmpty(form["FProject"]))
            {
                query = query.And(s => s.SubProject.ProjectID == form["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
                QS += "&FProject=" + form["FProject"];
            }

            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                query = query.And(s => s.Year >= form["FSYear"].ToInt());
                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);
                QS += "&FSYear=" + form["FSYear"];
            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                query = query.And(s => s.Year <= form["FEYear"].ToInt());
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
                QS += "&FEYear=" + form["FEYear"];
            }

            if (!string.IsNullOrEmpty(form["FRoyalty"]))
            {
                query = query.And(s => s.SubProject.RoyaltyID == form["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
                QS += "&FRoyalty=" + form["FRoyalty"];
            }

            if (!string.IsNullOrEmpty(form["FIdea"]))
            {
                query = query.And(s => s.SubProject.IdeaTypeID == form["FIdea"].ToInt());
                (ViewBag.Idea as List<SelectListItem>).Select(form["FIdea"]);
                QS += "&FIdea=" + form["FIdea"];
            }

            if (!string.IsNullOrEmpty(form["FType"]))
            {
                query = query.And(s => s.SubProject.ProjectTypeID == form["FType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(form["FType"]);
                QS += "&FType=" + form["FType"];
            }

            if (!string.IsNullOrEmpty(form["FDepartment"]))
            {
                var office = new List<int>();
                office.Add(form["FDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FDepartment"].ToInt());
                query = query.And(s => office.Contains(s.OfficeID));
                (ViewBag.Department as List<SelectListItem>).Select(form["FDepartment"]);
                QS += "&FDepartment=" + form["FDepartment"];
            }

            if (!string.IsNullOrEmpty(form["FMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FMinistry"].ToInt());
                    query = query.And(s => office.Contains(s.OfficeID));
                    QS += "&FMinistry=" + form["FMinistry"];
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(form["FMinistry"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.SubProject.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
                QS += "&FProvince=" + form["FProvince"];
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.SubProject.Province.RegionID == form["FRegion"].ToInt());
                    QS += "&FRegion=" + form["FRegion"];
                }
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }

            ViewBag.QS = QS;
            return query;
        }

        private System.Linq.Expressions.Expression<Func<Models.SubProject, bool>> CreateQuerySubProject(FormCollection form, out string QS)
        {
            var query = LinqQuery.ConditionTrue<SubProject>();
            QS = "";

            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                query = query.And(s => s.Name.Contains(name) || s.Project.Name.Contains(name));
                ViewBag.FName = form["FName"];
                QS += "&Name=" + form["FName"];
            }

            if (!string.IsNullOrEmpty(form["FProject"]))
            {
                query = query.And(s => s.ProjectID == form["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
                QS += "&FProject=" + form["FProject"];
            }

            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                query = query.And(s => s.Year >= form["FSYear"].ToInt());
                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);
                QS += "&FSYear=" + form["FSYear"];
            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                query = query.And(s => s.Year <= form["FEYear"].ToInt());
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
                QS += "&FEYear=" + form["FEYear"];
            }

            if (!string.IsNullOrEmpty(form["FRoyalty"]))
            {
                query = query.And(s => s.RoyaltyID == form["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
                QS += "&FRoyalty=" + form["FRoyalty"];
            }

            if (!string.IsNullOrEmpty(form["FIdea"]))
            {
                query = query.And(s => s.IdeaTypeID == form["FIdea"].ToInt());
                (ViewBag.Idea as List<SelectListItem>).Select(form["FIdea"]);
                QS += "&FIdea=" + form["FIdea"];
            }

            if (!string.IsNullOrEmpty(form["FType"]))
            {
                query = query.And(s => s.ProjectTypeID == form["FType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(form["FType"]);
                QS += "&FType=" + form["FType"];
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
                QS += "&FProvince=" + form["FProvince"];
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    query = query.And(s => s.Province.RegionID == form["FRegion"].ToInt());
                    QS += "&FRegion=" + form["FRegion"];
                }
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
            }

            ViewBag.QS = QS;
            return query;
        }
    }
}