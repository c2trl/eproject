using eProject.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace eProject.Controllers
{
    public class EmonController : Controller
    {
        // GET: Emon
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Manage()
        {
            var result = new List<TextValue>();
            var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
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

            if (UserEngine.Office.Count != 0)
            {
                ViewBag.Plans = DB.Table.Plans.Where(p => UserEngine.Office.Contains(p.OfficeID) && p.SubProjectID.HasValue && p.SubProject.Year == year).ToList();
                var head = DB.Table.Plans.Where(p => UserEngine.Office.Contains(p.OfficeID) && p.SubProjectID.HasValue && p.SubProject.Year == year).Select(t => new { ID = t.SubProjectID, SubProject = t.SubProject.Name, Project = t.SubProject.Project.Name }).Distinct().ToExpando();
                return View(head);
            }
            else
            {
                var plan = DB.Table.Plans.Where(p => p.SubProjectID.HasValue && p.SubProject.Year == year).ToList();
                ViewBag.Plans = plan;
                var head = plan.Select(t => new { ID = t.SubProjectID, SubProject = t.SubProjectID.HasValue ? t.SubProject.Name : "", Project = t.SubProjectID.HasValue && t.SubProject.ProjectID.HasValue ? t.SubProject.Project.Name : "" }).Distinct().ToExpando();
                //var head1 = DB.Table.Plans.Where(p => p.SubProjectID.HasValue && p.SubProject.Year == year).Select(t => new { ID = t.SubProjectID, SubProject = t.SubProject.Name, Project = t.SubProject.Project.Name }).Distinct().ToExpando();
                return View(head);
            }

        }

        [HttpPost]
        public ActionResult Manage(FormCollection form)
        {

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

            string qs = "";
            var query = CreateQuery(form, out qs);
            query = query.And(w => w.SubProjectID.HasValue);
            if (UserEngine.Office.Count != 0)
            {
                query = query.And(w => UserEngine.Office.Contains(w.OfficeID));
            }

            var plan = DB.Table.Plans.Where(query).ToList();
            ViewBag.Plans = plan;
            var head = plan.Select(t => new { ID = t.SubProjectID, SubProject = t.SubProjectID.HasValue ? t.SubProject.Name : "", Project = t.SubProjectID.HasValue && t.SubProject.ProjectID.HasValue ? t.SubProject.Project.Name : "" }).Distinct().ToExpando();
            //var head1 = DB.Table.Plans.Where(query).Select(t => new { ID = t.SubProjectID, SubProject = t.SubProject.Name, Project = t.SubProject.Project.Name }).Distinct().ToExpando();
            return View(head);

        }

        private System.Linq.Expressions.Expression<Func<Models.Plan, bool>> CreateQuery(FormCollection form, out string QS)
        {
            var query = LinqQuery.ConditionTrue<Plan>();
            QS = "";

            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                query = query.And(s => s.SubProject.Name.Contains(name) || s.SubProject.Project.Name.Contains(name));
                ViewBag.FName = name;
                QS += "&Name=" + name;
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

        public ActionResult Plan(int id)
        {
            var obj = DB.Table.Plans.Where(p => p.ID == id).Select(p => new
            {
                ID = p.ID,
                Name = p.Name,
                Project = p.SubProject.Project.Name,
                SubProject = p.SubProject.Name,
                BudgetRequest = p.MinBudget.HasValue ? p.MinBudget.Value : p.DepBudget.Value,
                BudgetRDPB = p.RDPBBudget,
                BudgetBB = p.BBBudget,
                Duration = p.SubProject.Duration,
                Start = p.BBApprove.Value,
                End = p.BBApprove.Value.AddMonths(p.SubProject.Duration),
                Quarter = p.PlanQuarters.ToList(),
                Activity = Utility.MakeListForTreeTable(p.Activities.ToList()),
                State = p.State,
                Files = p.PlanQuarterFiles.ToList()
            }).First();

            //if(obj.Start == DateTime.MinValue)
            //{
            //    TempData["Msg"] = "กรุณาใส่ข้อมูลวันที่ สงป. อนุมัติและงบประมาณที่อนุมัติ";
            //    return Redirect("/Project/SubProjectSave/" + obj.ID);
            //}

            ViewBag.Start = obj.Start.ToDate();
            ViewBag.End = obj.End.ToDate();
            ViewBag.Next = obj.Start.Year == obj.End.Year ? false : true;
            var quarter = EMonLib.CalcQuarter((DateTime)obj.Start, (int)obj.Duration);
            var list = obj.Quarter;
            ViewBag.Quarter = obj.Quarter;

            if (list.Count != quarter.Count)
            {
                DB.Delete<PlanQuarterFile>(p => p.PlanID == id);
                DB.Delete<PlanQuarter>(p => p.PlanID == id);
                foreach (var q in quarter)
                {
                    q.PlanID = obj.ID;
                    DB.Save(q);
                }
                DB.SubmitChanges();
                ViewBag.Quarter = DB.Table.PlanQuarters.Where(p => p.PlanID == obj.ID).ToList();
            }
            if (obj.State != 1)
            {
                var report = (ViewBag.Quarter as List<PlanQuarter>).Where(q => q.Time == null).FirstOrDefault();
                if (report != null)
                {
                    if (report.Quarter == null)
                    {
                        ViewBag.QReport = "ความคืบหน้า";
                        ViewBag.Late = true;
                    }
                    else
                    {
                        ViewBag.QReport = string.Format("ความคืบหน้าประจำไตมาส {0} (เป้าหมาย {1} %)", report.Quarter, report.Target);
                    }
                    ViewBag.QID = report.ID;
                }
            }
            //AddBreadcrumb("แผนงานในความรับผิดชอบ", "/Emon/Manage");
            //AddBreadcrumb(obj.Name);
            return View(obj.ToExpando());
        }

        [HttpPost]
        public RedirectResult PlanSaveTarget(FormCollection form)
        {
            var plans = DB.Table.PlanQuarters.Where(p => p.PlanID == form["PlanID"].ToInt() && p.Quarter != null).ToList();
            if (form.Count >= plans.Count)
            {
                for (int i = 0; i < plans.Count; i++)
                {
                    plans[i].Target = form[i].ToFloat();
                }
                DB.SubmitChanges();
            }



            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult PlanReport(FormCollection form)
        {
            var obj = DB.Table.PlanQuarters.Where(q => q.ID == form["QID"].ToInt()).First();
            var plan = DB.Table.Plans.Where(p => p.ID == obj.PlanID).First();
            obj.Complete = form["Complete"].ToFloat();
            obj.Detail = form["Detail"];
            obj.Problem = form["Problem"];
            obj.Time = DateTime.Now;
            plan.Complete = obj.Complete;
            if (plan.Complete == 100)
            {
                plan.State = 1;
                foreach (var act in DB.Table.Activities.Where(a => a.PlanID == obj.PlanID))
                {
                    act.State = 1;
                }
                var count = DB.Table.Plans.Where(p => p.SubProjectID == plan.SubProjectID && p.State != 1).Count();
                if (count == 0)
                {
                    DB.Table.SubProjects.Where(p => p.ID == plan.SubProjectID).First().State = 1;
                }
            }
            else if (plan.Complete < obj.Target)
            {
                plan.State = -1;
            }
            else
            {
                plan.State = 0;
            }

            for (int i = 0; i < Request.Files.Count; i++)
            {
                var file = Request.Files[i];
                if (file != null && file.ContentLength > 0)
                {
                    var upload = DateTime.Now.Ticks + Path.GetExtension(file.FileName);
                    DB.Save(new PlanQuarterFile
                    {
                        PlanID = plan.ID,
                        PlanQuarterID = obj.ID,
                        Url = "/Content/uploads/report/" + upload
                    });
                    var path = Path.Combine(Server.MapPath("~/Content/uploads/report/"), upload);
                    file.SaveAs(path);
                }
            }

            if(form["ID[]"] != null)
            {
                var files = DB.Table.PlanQuarterFiles.Where(w => w.PlanQuarterID == obj.ID).ToList();
                var fid = form["ID[]"].Split(',');
                foreach (var f in files)
                {
                    if (!fid.Where(w => w == f.ID.ToString()).Any())
                    {
                        DB.Delete(f);
                        var path = Server.MapPath(f.Url);
                        if (System.IO.File.Exists(path))
                        {
                            System.IO.File.Delete(Server.MapPath(f.Url));
                        }
                    }
                }
            }

            DB.SubmitChanges();
            if (!string.IsNullOrEmpty(form["return"]))
            {
                return Redirect(form["return"]);
            }
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult PlanSaveActivity(Activity obj)
        {
            var form = Request.Form;
            if (!string.IsNullOrEmpty(form["BudgetRequest"]))
            {
                obj.BudgetRequest = form["BudgetRequest"].ToDouble();
            }
            if (!string.IsNullOrEmpty(form["BudgetAccept"]))
            {
                obj.BudgetAccept = form["BudgetAccept"].ToDouble();
            }
            DB.Save(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        public RedirectResult ActDelte(int id)
        {
            DB.Delete<Activity>(id);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        public void ActStatus(int id, int value)
        {
            var obj = DB.Table.Activities.Where(p => p.ID == id).First();
            obj.State = value;
            DB.SubmitChanges();
        }

        public ActionResult ReportEdit(int id)
        {
            var obj = DB.Table.PlanQuarters.Where(q => q.ID == id).First();
            //var plan = DB.Table.Plans.Where(p => p.ID == obj.PlanID).Select(p => p.Name).First();
            ViewBag.Files = DB.Table.PlanQuarterFiles.Where(w => w.PlanQuarterID == id).ToList();
            return View(obj);
        }

        [HttpPost]
        public ActionResult ReportEdit(FormCollection form)
        {
            var obj = DB.Table.PlanQuarters.Where(q => q.ID == form["QID"].ToInt()).First();
            obj.Detail = form["Detail"];
            obj.Problem = form["Problem"];
            var files = DB.Table.PlanQuarterFiles.Where(w => w.PlanQuarterID == obj.ID).ToList();
            var fid = form["ID[]"].Split(',');
            foreach (var f in files)
            {
                if (!fid.Where(w => w == f.ID.ToString()).Any())
                {
                    DB.Delete(f);
                    var path = Server.MapPath(f.Url);
                    if (System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(Server.MapPath(f.Url));
                    }
                }
            }

            

            for (int i = 0; i < Request.Files.Count; i++)
            {
                var file = Request.Files[i];
                if (file != null && file.ContentLength > 0)
                {
                    var upload = DateTime.Now.Ticks + Path.GetExtension(file.FileName);
                    DB.Save(new PlanQuarterFile
                    {
                        PlanID = obj.ID,
                        PlanQuarterID = obj.ID,
                        Url = "/Content/uploads/report/" + upload
                    });
                    var path = Path.Combine(Server.MapPath("~/Content/uploads/report/"), upload);
                    file.SaveAs(path);
                }
            }

            DB.SubmitChanges();
            return Redirect("/Emon/Plan/" + obj.PlanID);
        }
    }
}