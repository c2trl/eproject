using eProject.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace eProject.Controllers
{
    public class ProjectController : Controller
    {
        // GET: Project
        public ActionResult Index()
        {
            ViewBag.InitProject = DB.Table.InitProjects.ToSelectList(v => v.ID, t => t.Name);

            var royalty = DB.Table.Royalties.ToList();
            ViewBag.Royalty = royalty.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");
            ViewBag.RoyaltyID = royalty.ToSelectList(r => r.ID, r => r.Name);

            var type = DB.Table.ProjectTypes.ToList();
            ViewBag.ProjectType = type.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.ProjectTypeID = type.ToSelectList(t => t.ID, t => t.Name);

            var province = DB.Table.Provinces.ToList();
            ViewBag.Province = province.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.ProvinceID = province.ToSelectList(p => p.ID, p => p.Name);

            var region = DB.Table.Regions.ToList();
            ViewBag.Region = region.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");
            ViewBag.RegionID = region.ToSelectList(r => r.ID, r => r.Name);


            ViewBag.Total = DB.Table.Projects.Count();
            ViewData["PageTotal"] = ViewBag.Total;
            ViewData["PageIndex"] = 1;
            ViewData["PageUrl"] = null;
            var PageSize = Utility.AppSettings["PageSize"].ToInt();
            ViewData["PageSize"] = PageSize;

            var obj = DB.Table.Projects.OrderByDescending(p => p.ID).Take(PageSize).Select(p => new
            {
                ID = p.ID,
                Name = p.Name,
                Type = p.ProjectType.Name,
                TypeID = p.ProjectTypeID,
                Royalty = p.Royalty.Name,
                RoyaltyID = p.RoyaltyID,
                Province = p.Province.Name,
                ProvinceID = p.ProvinceID,
                Show = p.Show
            }).ToExpando();
            return View(obj);
        }

        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            int page = form["Page"] == "" ? 1 : form["Page"].ToInt();
            ViewBag.Title = "ฐานข้อมูลโครงการ";
            ViewBag.PageIndex = page;
            //AddBreadcrumb("/Project/MainProject", "ฐานข้อมูลโครงการ");

            ViewBag.InitProject = DB.Table.InitProjects.ToSelectList(v => v.ID, t => t.Name);

            var royalty = DB.Table.Royalties.ToList();
            ViewBag.Royalty = royalty.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");
            ViewBag.RoyaltyID = royalty.ToSelectList(r => r.ID, r => r.Name);

            var type = DB.Table.ProjectTypes.ToList();
            ViewBag.ProjectType = type.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.ProjectTypeID = type.ToSelectList(t => t.ID, t => t.Name);

            var province = DB.Table.Provinces.ToList();
            ViewBag.Province = province.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.ProvinceID = province.ToSelectList(p => p.ID, p => p.Name);

            var region = DB.Table.Regions.ToList();
            ViewBag.Region = region.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");
            ViewBag.RegionID = region.ToSelectList(r => r.ID, r => r.Name);

            var query = LinqQuery.ConditionTrue<Project>();
            form["FName"] = form["FName"].Trim();
            if (form["FName"] != "")
            {
                query = query.And(p => p.Name.Contains(form["FName"]));
                ViewBag.FName = form["FName"];
            }
            if (form["FRoyalty"] != "")
            {
                query = query.And(p => p.RoyaltyID == form["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
            }
            if (form["FProjectType"] != "")
            {
                query = query.And(p => p.ProjectTypeID == form["FProjectType"].ToInt());
                (ViewBag.ProjectType as List<SelectListItem>).Select(form["FProjectType"]);
            }
            if (form["FRegion"] != "")
            {
                query = query.And(p => p.Province.RegionID == form["FRegion"].ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
                ViewBag.Province = DB.Table.Provinces.Where(p => p.RegionID == form["FRegion"].ToInt()).ToSelectList(p => p.ID, p => p.Name);
            }
            if (form["FProvince"] != "" && form["FProvince"] != null)
            {
                query = query.And(p => p.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            ViewBag.Total = DB.Table.Projects.Where(query).Count();
            ViewData["PageTotal"] = ViewBag.Total;
            ViewData["PageIndex"] = page;
            ViewData["PageUrl"] = null;
            var PageSize = Utility.AppSettings["PageSize"].ToInt();
            ViewData["PageSize"] = PageSize;
            var obj = DB.Table.Projects.Where(query).OrderByDescending(p => p.ID).Skip((page - 1) * PageSize).Take(PageSize).Select(p => new
            {
                ID = p.ID,
                Name = p.Name,
                Type = p.ProjectType.Name,
                TypeID = p.ProjectTypeID,
                Royalty = p.Royalty.Name,
                RoyaltyID = p.RoyaltyID,
                Province = p.Province.Name,
                ProvinceID = p.ProvinceID,
                Show = p.Show
            }).ToExpando();
            return View(obj);
        }

        public RedirectToRouteResult DeleteProject(int id)
        {
            DB.ExecuteNonQuery("UPDATE [dbo].[SubProject] SET [ProjectID] = null WHERE [ProjectID] = @id", id);
            DB.Delete<Project>(id);
            return RedirectToAction("Index");
        }

        public ActionResult Plan()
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

            ViewBag.State = new List<SelectListItem>
            {
                new SelectListItem { Text="ทั้งหมด" , Value="" },
                new SelectListItem { Text="อยู่ระหว่างการพิจารณา" , Value="1" },
                new SelectListItem { Text="อนุมัติ" , Value="2" },
                new SelectListItem { Text="ปฏิเสธ" , Value="3" },
            };

            ViewBag.Total = DB.Table.Plans.Where(w => w.Year == year).Count();
            ViewData["PageTotal"] = ViewBag.Total;
            ViewData["PageIndex"] = 1;
            ViewData["PageUrl"] = null;
            var PageSize = Utility.AppSettings["PageSize"].ToInt();
            ViewData["PageSize"] = PageSize;
            
            var obj = DB.Table.Plans.Where(w=>w.Year == year).OrderByDescending(p => p.ID).Take(PageSize).Select(p => new
            {
                ID = p.ID,
                Name = p.Name,
                Province = p.Province.Name,
                ProvinceID = p.ProvinceID,
                Office = p.Office.Name,
                Year = p.Year,
                DepBudget = p.DepBudget,
                MinBudget = p.MinBudget,
                //State = p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false ? "อยู่ระหว่างการพิจารณา" : p.StateRefuse.HasValue == true ? "ปฏิเสธ" : "อนุมัติ",
                State = p.BBApprove.HasValue? "อนุมัติ" : "อยู่ระหว่างการพิจารณา",
            }).ToExpando();
            return View(obj);
        }

        [HttpPost]
        public ActionResult Plan(FormCollection form)
        {
            int page = form["Page"] == "" ? 1 : form["Page"].ToInt();
            ViewBag.Title = "ฐานข้อมูลโครงการ";
            ViewBag.PageIndex = page;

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

            string qs = "";
            var query = CreateQuery(form, out qs);

            ViewBag.Total = DB.Table.Plans.Where(query).Count();
            ViewData["PageTotal"] = ViewBag.Total;
            ViewData["PageIndex"] = page;
            ViewData["PageUrl"] = null;
            var PageSize = Utility.AppSettings["PageSize"].ToInt();
            ViewData["PageSize"] = PageSize;
            var obj = DB.Table.Plans.Where(query).OrderByDescending(p => p.ID).Skip((page - 1) * PageSize).Take(PageSize).Select(p => new
            {
                ID = p.ID,
                Name = p.Name,
                Province = p.Province.Name,
                ProvinceID = p.ProvinceID,
                Office = p.Office.Name,
                Year = p.Year,
                DepBudget = p.DepBudget,
                MinBudget = p.MinBudget,
                State = p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false ? "อยู่ระหว่างการพิจารณา" : p.StateRefuse.HasValue == true ? "ปฏิเสธ" : "อนุมัติ",
            }).ToExpando();
            return View(obj);
        }

        private System.Linq.Expressions.Expression<Func<Models.Plan, bool>> CreateQuery(FormCollection form, out string QS)
        {
            var query = LinqQuery.ConditionTrue<Plan>();
            QS = "";

            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                query = query.And(s => s.Name.Contains(name));
                ViewBag.FName = form["FName"];
                QS += "&Name=" + form["FName"];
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

            if (!string.IsNullOrEmpty(form["FState"]))
            {
                if (form["FState"] == "1")
                {
                    query = query.And(p => p.SubProjectID.HasValue == false && p.StateRefuse.HasValue == false);
                }
                else if (form["FState"] == "2")
                {
                    query = query.And(p => p.SubProjectID.HasValue == true);
                }
                else
                {
                    query = query.And(p => p.StateRefuse.HasValue == true);
                }

               (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            ViewBag.QS = QS;
            return query;
        }

        public ActionResult PlanSave(int? id)
        {

            var province = DB.Table.Provinces.ToSelectList(p => p.ID, p => p.Name);
            ViewBag.Province = province;

            var offcie = DB.Table.Offices.ToSelectList(p => p.ID, p => $"{p.Name}({p.ID})");
            ViewBag.Office = offcie;

            var now = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;

            var year = new List<SelectListItem>();
            for (int i = 0; i < 50; i++)
            {
                year.Add(new SelectListItem { Text = now.ToString(), Value = now.ToString() });
                now--;
            }
            ViewBag.Year = year;

            if (id.HasValue)
            {
                var plan = DB.Table.Plans.Where(w => w.ID == id.Value).FirstOrDefault();


                if (plan != null)
                {
                    province.Select(plan.ProvinceID);
                    offcie.Select(plan.OfficeID);
                    year.Select(plan.Year);

                    return View(plan);
                }
            }

            return View();
        }

        [HttpPost]
        public RedirectToRouteResult PlanSave(Plan obj)
        {
            if (Request.Files.Count > 0)
            {
                var file = Request.Files[0];
                if (file != null && file.ContentLength > 0)
                {
                    var oldFile = Server.MapPath("~" + obj.RefuseFileURL);
                    if (!string.IsNullOrEmpty(obj.RefuseFileURL) && System.IO.File.Exists(oldFile))
                    {
                        System.IO.File.Delete(oldFile);
                    }
                    var upload = DateTime.Now.Ticks + Path.GetExtension(file.FileName);
                    obj.RefuseFileURL = "/Content/uploads/plan/" + upload;
                    var path = Path.Combine(Server.MapPath("~/Content/uploads/plan/"), upload);
                    file.SaveAs(path);
                }
            }

            if (obj.SubProjectID.HasValue && obj.BBBudget.HasValue && obj.Complete != 100)
            {
                DB.Update<SubProject>(new { ID = obj.SubProjectID.Value , State = 0 });
            }
            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("Plan");
        }

        public void PlanDelFile(int id)
        {
            var obj = DB.Table.Plans.Where(w => w.ID == id).FirstOrDefault();
            if (obj != null)
            {
                obj.RefuseFileURL = null;
            }
            DB.SubmitChanges();
        }

        public RedirectToRouteResult PlanDelete(int id)
        {
            DB.Delete<PlanQuarterFile>("PlanID=@id", id);
            DB.Delete<PlanQuarter>("PlanID=@id", id);
            DB.Delete<Plan>(id);
            DB.SubmitChanges();
            return RedirectToAction("Plan");
        }


        [HttpPost]
        public RedirectToRouteResult MainProjectSave(Project obj)
        {
            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("Index");
        }

        public ActionResult MainProjectDelete(int id)
        {
            DB.Delete<Project>(id);
            DB.SubmitChanges();
            return RedirectToAction("Index");
        }

        public JsonResult Province(int id)
        {
            var result = DB.Table.Provinces.Where(p => p.RegionID == id).Select(p => new { value = p.ID, text = p.Name }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Amphur(int id)
        {
            var result = DB.Table.Amphurs.Where(p => p.ProvinceID == id).Select(p => new { value = p.ID, text = p.Name }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Department(int ID)
        {
            var result = DB.Table.Offices.Where(o => o.Parent == ID).Select(p => new { value = p.ID, text = p.Name }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SubProject()
        {
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.State = DB.Table.ProjectStatus.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");

            var province = DB.Table.Provinces.ToList();
            ViewBag.Province = province.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");

            var region = DB.Table.Regions.ToList();
            ViewBag.Region = region.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");

            var Project = DB.Table.Projects.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Project = Project;

            

            var qs = Request.QueryString["FProject"];
            var query = LinqQuery.ConditionTrue<SubProject>();
            
            if (!string.IsNullOrEmpty(qs))
            {
                query = query.And(s => s.ProjectID == qs.ToInt());
                Project.Where(t => t.Value == qs).Select(qs);
            }


            ViewBag.Total = DB.Table.SubProjects.Where(query).Count();

            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();

            ViewData["PageTotal"] = ViewBag.Total;
            ViewData["PageIndex"] = 1;
            ViewData["PageUrl"] = null;
            var PageSize = Utility.AppSettings["PageSize"].ToInt();
            ViewData["PageSize"] = PageSize;

            var obj = DB.Table.SubProjects.Where(query).OrderBy(o=>o.Project.Name).OrderByDescending(s => s.Year).Take(PageSize).Select(s => new
            {
                ID = s.ID,
                Name = s.Name,
                Project = s.Project.Name,
                Type = s.ProjectType.Name,
                Royalty = s.Royalty.Name,
                Year = s.Year,
                Budget = s.Plans.Sum(b=>b.RDPBBudget),
                State = s.State == 1 ? "แล้วเสร็จ" : "ระหว่างดำเนินการ"
            }).ToExpando();
            return View(obj);
        }

        [HttpPost]
        public ActionResult SubProject(FormCollection form)
        {
            ViewBag.Title = "ฐานข้อมูลโครงการ";
            //AddBreadcrumb("/Project/MainProject", "ฐานข้อมูลโครงการ");

            int page = form["Page"] == "" ? 1 : form["Page"].ToInt();
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.State = DB.Table.ProjectStatus.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Project = DB.Table.Projects.ToSelectList(t => t.ID, t => t.Name, "ทั้งหมด");

            var province = DB.Table.Provinces.ToList();
            ViewBag.Province = province.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");

            var region = DB.Table.Regions.ToList();
            ViewBag.Region = region.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");


            ViewBag.SYear = Utility.CreateYearList();
            ViewBag.EYear = Utility.CreateYearList();

            var query = LinqQuery.ConditionTrue<SubProject>();

            form["FName"] = form["FName"].Trim();
            if (form["FName"] != "")
            {
                query = query.And(p => p.Name.Contains(form["FName"]) || p.Project.Name.Contains(form["FName"]));
                ViewBag.FName = form["FName"];
            }
            if (form["FRoyalty"] != "")
            {
                query = query.And(p => p.RoyaltyID == form["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
            }
            if (form["FProject"] != "")
            {
                query = query.And(p => p.ProjectID == form["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
            }
            if (form["FProjectType"] != "")
            {
                query = query.And(p => p.ProjectTypeID == form["FProjectType"].ToInt());
                (ViewBag.Type as List<SelectListItem>).Select(form["FProjectType"]);
            }
            if (form["FRegion"] != "")
            {
                query = query.And(p => p.Province.RegionID == form["FRegion"].ToInt());
                (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
                ViewBag.Province = DB.Table.Provinces.Where(p => p.RegionID == form["FRegion"].ToInt()).ToSelectList(p => p.ID, p => p.Name);
            }
            if (form["FProvince"] != "" && form["FProvince"] != null)
            {
                query = query.And(p => p.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }
            if (form["FSYear"] != "" && form["FSYear"] != null)
            {
                query = query.And(p => p.Year >= form["FSYear"].ToInt());
                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);
            }
            if (form["FEYear"] != "" && form["FEYear"] != null)
            {
                query = query.And(p => p.Year <= form["FEYear"].ToInt());
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
            }
            ViewBag.Total = DB.Table.SubProjects.Where(query).Count();
            ViewData["PageTotal"] = ViewBag.Total;
            ViewData["PageIndex"] = page;
            ViewData["PageUrl"] = null;
            var PageSize = Utility.AppSettings["PageSize"].ToInt();
            ViewData["PageSize"] = PageSize;

            var obj = DB.Table.SubProjects.Where(query).OrderBy(o => o.Project.Name).OrderByDescending(s => s.Year).Skip((page - 1) * PageSize).Take(PageSize).Select(s => new
            {
                ID = s.ID,
                Name = s.Name,
                Project = s.Project.Name,
                Type = s.ProjectType.Name,
                Royalty = s.Royalty.Name,
                Year = s.Year,
                Budget = s.Plans.Sum(b => b.RDPBBudget),
                State = s.State == 1 ? "แล้วเสร็จ" : "ระหว่างดำเนินการ"
            }).ToExpando();
            return View(obj);
        }

        public RedirectResult SubProjectDel(int id)
        {
            DB.Delete<SubProjectArea>(w => w.SubProjectID == id);
            DB.Delete<SubProjectBenefit>(w => w.SubProjectID == id);
            DB.Delete<SubProjectObjective>(w => w.SubProjectID == id);
            DB.Delete<SubProjectRDPB>(w => w.SubProjectID == id);
            DB.Delete<SubProjectUseful>(w => w.SubProjectID == id);
            DB.Delete<Activity>(w => w.Plan.SubProjectID == id);
            DB.Delete<PlanQuarterFile>(w => w.Plan.SubProjectID == id);
            DB.Delete<PlanQuarter>(w => w.Plan.SubProjectID == id);
            DB.Delete<Plan>(w => w.SubProjectID == id);
            DB.Delete<SubProject>(w=>w.ID == id);

            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        public ActionResult SubProjectAdd()
        {
            //AddBreadcrumb("ฐานข้อมูลโครงการย่อย", "/Project/SubProject");
            //AddBreadcrumb("เพิ่มโครงการย่อย");
            var Project = DB.Table.Projects.Where(p => p.Show == true).OrderByDescending(p => p.ID).ToSelectList(p => p.ID, p => p.Name);
            ViewBag.Project = Project;
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(p => p.ID, p => p.Name);
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(p => p.ID, p => p.Name);
            ViewBag.IdeaType = DB.Table.IdeaTypes.ToSelectList(p => p.ID, p => p.Name);
            ViewBag.Province = DB.Table.Provinces.ToSelectList(p => p.ID, p => p.Name);

            var qs = Request.QueryString["FProject"];
            if (!string.IsNullOrEmpty(qs))
            {
                Project.Where(t => t.Value == qs).Select(qs);
            }

            var ListYear = new List<SelectListItem>();
            int now = DateTime.Now.Year + 544;
            ListYear.Add(new SelectListItem { Value = "", Text = "" });
            for (int i = 0; i < 30; i++)
            {
                ListYear.Add(new SelectListItem { Text = now.ToString(), Value = now.ToString() });
                now--;
            }
            ViewBag.ListYear = ListYear;
            return View();
        }

        public ActionResult SubProjectSave(int id)
        {
            ViewBag.BudgetBB = 0;
            ViewBag.BudgetRDPB = 0;
            ViewBag.BudgetRequest = 0;
            var model = DB.Table.SubProjects.Where(p => p.ID == id).First();
            var project = DB.Table.Projects.Where(p => p.Show == true).OrderByDescending(p => p.ID).ToSelectList(p => p.ID, p => p.Name);
            ViewBag.Project = project;
            if (!project.Any(p => p.Value == model.ProjectID.ToString()))
            {
                project.Add(new SelectListItem
                {
                    Value = model.ProjectID.ToString(),
                    Text = DB.Table.Projects.First(p => p.ID == model.ProjectID).Name
                });
                project = project.OrderByDescending(p => p.Value).ToList();
            }
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(p => p.ID, p => p.Name).Select(model.RoyaltyID);
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(p => p.ID, p => p.Name).Select(model.ProjectTypeID);
            ViewBag.IdeaType = DB.Table.IdeaTypes.ToSelectList(p => p.ID, p => p.Name).Select(model.IdeaTypeID);
            ViewBag.Office = DB.Table.Offices.ToSelectList(p => p.ID, p => p.Name);
            ViewBag.Province = DB.Table.Provinces.ToSelectList(p => p.ID, p => p.Name);
            ViewBag.Amphur = new List<SelectListItem>();
            var ListYear = new List<SelectListItem>();
            int now = DateTime.Now.Year + 544;
            ListYear.Add(new SelectListItem { Value = "", Text = "" });
            for (int i = 0; i < 50; i++)
            {
                ListYear.Add(new SelectListItem { Text = now.ToString(), Value = now.ToString() });
                now--;
            }
            ViewBag.ListYear = ListYear.Select(model.Year);
            var offices = Utility.MakeListForTreeTable(DB.Table.Offices.OrderBy(d => d.ID).ToList());
        

            var Plans = DB.Table.Plans.Where(p => p.SubProjectID == id).Select(p => new
            {
                ReqBudget = p.MinBudget.HasValue ? p.MinBudget : p.DepBudget,
                BBBudget = p.BBBudget,
                RDPBBudget = p.RDPBBudget,
                ID = p.ID,
                Name = p.Name,
                Office = p.Office.Name,
                ProvinceID = p.ProvinceID,
                Province = p.ProvinceID.HasValue ? p.Province.Name : ""
            }).ToList();

            ViewBag.BBBudget = Plans.Sum(s => s.BBBudget);
            ViewBag.RDPBBudget = Plans.Sum(s => s.RDPBBudget);
            ViewBag.ReqBudget = Plans.Sum(s => s.ReqBudget);

            
            ViewBag.Benefit = DB.Table.SubProjectBenefits.Where(s => s.SubProjectID == id).FirstOrDefault();
            ViewBag.Plans = Plans.ToExpando();
            ViewBag.Objective = DB.Table.SubProjectObjectives.Where(o => o.SubProjectID == id).OrderBy(o => o.No).ToList();
            ViewBag.Area = DB.Table.SubProjectAreas.Where(a => a.SubProjectID == id).Select(a => new { ID = a.ID, Province = a.Province.Name, ProvinceID = a.ProvinceID, AmphurID = a.AmphurID, Amphur = a.AmphurID.HasValue ? a.Amphur.Name : "", District = a.District, Village = a.Village }).ToExpando();
            ViewBag.Useful = DB.Table.SubProjectUsefuls.Where(u => u.SubProjectID == id).OrderBy(u => u.No).ToList();
            ViewBag.RDPB = DB.Table.SubProjectRDPBs.Where(r => r.SubProjectID == id).OrderBy(r => r.No).ToList();
            //if ((UserEngine.Office != null && UserEngine.Office.Count != 0) || UserEngine.ReadOnly)
            //{
                ViewBag.Read = true;
            //}
            //else
            //{
            //    AddBreadcrumb("ฐานข้อมูลโครงการย่อย", "/Project/SubProject");
            //    AddBreadcrumb(model.Name);
            //}
            return View(model);
        }

        [HttpPost]
        public RedirectToRouteResult SubProjectSaveGen(SubProject obj)
        {
            var form = Request.Form;
            obj.UpdDate = DateTime.Now;
            if (Request.Files.Count > 0)
            {
                var file = Request.Files[0];
                if (file != null && file.ContentLength > 0)
                {
                    var oldFile = Server.MapPath("~" + obj.File); 
                    if (!string.IsNullOrEmpty(obj.File) && System.IO.File.Exists(oldFile))
                    {
                        System.IO.File.Delete(oldFile);
                    }
                    var upload = DateTime.Now.Ticks + Path.GetExtension(file.FileName);
                    obj.File = "/Content/uploads/subproject/" + upload;
                    var path = Path.Combine(Server.MapPath("~/Content/uploads/subproject/"), upload);
                    file.SaveAs(path);
                }
            }

            
            if (obj.ID != 0)
            {
                
                //var Duration = DB.Table.SubProjects.Where(s => s.ID == obj.ID).Select(s => s.Duration).First();
                //if (Duration != obj.Duration)
                //{
                //    foreach (var p in DB.Table.Plans.Where(p => p.SubProjectID == obj.ID))
                //    {
                //        if (p.DateBBApprove.HasValue)
                //        {
                //            var quarter = EMonLib.CalcQuarter((DateTime)p.DateBBApprove, (int)obj.Duration);
                //            var list = p.PlanQuarters.ToList();
                //            if (list.Count != quarter.Count)
                //            {
                //                foreach (var q in quarter)
                //                {
                //                    if (!list.Where(l => l.Quarter == q.Quarter && l.QuarterTime == q.QuarterTime).Any())
                //                    {
                //                        q.PlanID = p.ID;
                //                        DB.Save(q);
                //                    }
                //                }
                //                foreach (var q in list)
                //                {
                //                    if (!quarter.Where(l => l.Quarter == q.Quarter && l.QuarterTime == q.QuarterTime).Any())
                //                    {
                //                        DB.Delete(q);
                //                    }
                //                }
                //            }
                //        }
                //    }
                //}
            }

            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("SubProjectSave", new { id = obj.ID });
        }

        public void SubProjectDelFile(int id)
        {
            var obj = DB.Table.SubProjects.Where(w => w.ID == id).FirstOrDefault();
            if (obj != null)
            {
                obj.File = null;
            }
            DB.SubmitChanges();
        }

        public RedirectResult SubProjectRemovePlan(int id)
        {
            var plan = DB.Table.Plans.Where(w => w.ID == id).FirstOrDefault();
            if (plan != null)
            {
                plan.SubProjectID = null;
                //DB.Save(plan);
                //DB.SubmitChanges();

            }
            System.IO.File.AppendAllText(Server.MapPath("~") + "\\logs\\remove.txt", $"RemovePlan => Plan {plan.ID} , User {UserEngine.UserID}" + Environment.NewLine);
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public JsonResult SubProjectPlanList(FormCollection form)
        {
            var query = LinqQuery.ConditionTrue<Plan>();
            query = query.And(w => w.Year == form["FYear"].ToShort());
            query = query.And(w => w.SubProjectID.HasValue == false);
            if (!string.IsNullOrEmpty(form["FOffice"]))
            {
                var office = new List<int>();
                office.Add(form["FOffice"].ToInt());
                UserEngine.SubOffice(office, form["FOffice"].ToInt());
                query = query.And(s => office.Contains(s.OfficeID));
            }
            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(w => w.ProvinceID == form["FProvince"].ToInt());
            }
            var result = DB.Table.Plans.Where(query).Select(s => new {
                ID = s.ID,
                Name = s.Name,
                Office = s.Office.Name,
                Province = s.ProvinceID.HasValue ? s.Province.Name : ""
            }).ToList();
            return Json(result);
        }

        [HttpPost]
        public void SubProjectAddPlan(FormCollection form)
        {
            var list = form["plan"].Split(',');
            var id = form["id"].ToInt();
            foreach(var obj in list)
            {
                var plan = DB.Table.Plans.Where(w => w.ID == obj.ToInt()).FirstOrDefault();
                if(plan != null)
                {
                    plan.SubProjectID = id;
                    if (plan.BBBudget.HasValue && plan.Complete != 100)
                    {
                        var sub = DB.Table.SubProjects.Where(w => w.ID == id).FirstOrDefault();
                        if(sub != null )
                        {
                            sub.State = 0;
                        }
                    }
                }
            }
            DB.SubmitChanges();
        }

        //[HttpPost]
        //public RedirectResult SubProjectSavePlanList(FormCollection form)
        //{
        //    if (!string.IsNullOrEmpty(form["pid[]"]))
        //    {
        //        var plans = DB.Table.Plans.Where(p => p.SubProjectID == form["SubProjectID"].ToInt()).ToList();
        //        var list = form["pid[]"].Split(',');
        //        int index = 1;
        //        foreach (var obj in list)
        //        {
        //            //plans.Where(p => p.ID == obj.ToInt()).First().No = index;
        //            //index++;
        //        }
        //        DB.SubmitChanges();
        //    }
        //    return Redirect(Request.UrlReferrer.ToString());
        //}

        [HttpPost]
        public RedirectResult SubProjectSavePlan([Bind(Prefix = "p")]Plan obj)
        {
            var form = Request.Form;
            //if (obj.No == 0)
            //{
            //    obj.No = 1000;
            //}

            
            //if (!string.IsNullOrEmpty(form["pBudgetBB"]))
            //{
            //    obj.BudgetBB = form["pBudgetBB"].ToDouble();
            //}
            //if (!string.IsNullOrEmpty(form["pBudgetRDPB"]))
            //{
            //    obj.BudgetRDPB = form["pBudgetRDPB"].ToDouble();
            //}
            //if (!string.IsNullOrEmpty(form["pBudgetRequest"]))
            //{
            //    obj.BudgetRequest = form["pBudgetRequest"].ToDouble();
            //}
            if (obj.ID != 0)
            {

                //var DateBBApprove = DB.Table.Plans.Where(p => p.ID == obj.ID).Select(p => p.DateBBApprove).First();
                //if (obj.DateBBApprove != DateBBApprove)
                //{
                //    if (obj.DateBBApprove.HasValue)
                //    {
                //        DB.Delete<PlanQuarter>(w => w.PlanID == obj.ID);
                //        var Duration = DB.Table.SubProjects.Where(s => s.ID == obj.SubProjectID).Select(s => s.Duration).First();
                //        var quarter = EMonLib.CalcQuarter((DateTime)obj.DateBBApprove, Duration);
                //        foreach (var q in quarter)
                //        {
                //            q.PlanID = obj.ID;
                //            DB.Save(q);
                //        }
                //    }
                //}
            }
            DB.Save(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult SubProjectSaveObjective(FormCollection form)
        {
            var obj = new SubProjectObjective
            {
                Description = form["oDescription"],
                SubProjectID = form["SubProjectID"].ToInt(),
            };
            if (!string.IsNullOrEmpty(form["oID"]))
            {
                obj.ID = form["oID"].ToInt();
            }
            if (!string.IsNullOrEmpty(form["oNo"]))
            {
                obj.No = form["oNo"].ToInt();
            }
            else
            {
                obj.No = 1000;
            }
            DB.Save(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult SubProjectSaveObjectiveList(FormCollection form)
        {
            if (!string.IsNullOrEmpty(form["oid[]"]))
            {
                var objs = DB.Table.SubProjectObjectives.Where(p => p.SubProjectID == form["SubProjectID"].ToInt()).ToList();
                var list = form["oid[]"].Split(',');
                int index = 1;
                foreach (var obj in list)
                {
                    objs.Where(o => o.ID == obj.ToInt()).First().No = index;
                    index++;
                }
                DB.SubmitChanges();
            }
            return Redirect(Request.UrlReferrer.ToString());
        }

        public RedirectResult SubProjectDelObjective(int id)
        {
            var obj = DB.Table.SubProjectObjectives.Where(p => p.ID == id).First();
            DB.Delete(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult SubProjectSaveArea(FormCollection form)
        {
            var obj = new SubProjectArea
            {
                SubProjectID = form["SubProjectID"].ToInt(),
                AmphurID = form["aAmphurID"].ToInt(),
                District = form["aDistrict"],
                ProvinceID = form["aProvinceID"].ToInt(),
                Village = form["aVillage"]
            };
            if (!string.IsNullOrEmpty(form["aID"]))
            {
                obj.ID = form["aID"].ToInt();
            }
            DB.Save(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        public RedirectResult SubProjectDelArea(int id)
        {
            var obj = DB.Table.SubProjectAreas.Where(a => a.ID == id).First();
            DB.Delete(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult SubProjectSaveBenefit(SubProjectBenefit model)
        {
            DB.Save(model);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult SubProjectSaveUsefulList(SubProject model)
        {
            var form = Request.Form;
            if (!string.IsNullOrEmpty(form["uid[]"]))
            {
                var objs = DB.Table.SubProjectUsefuls.Where(u => u.SubProjectID == form["SubProjectID"].ToInt()).ToList();
                var list = form["uid[]"].Split(',');
                int index = 1;
                foreach (var obj in list)
                {
                    objs.Where(u => u.ID == obj.ToInt()).First().No = index;
                    index++;
                }
            }
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult SubProjectSaveUseful(FormCollection form)
        {
            var obj = new SubProjectUseful
            {
                Description = form["uDescription"],
                SubProjectID = form["SubProjectID"].ToInt(),
            };
            if (!string.IsNullOrEmpty(form["uID"]))
            {
                obj.ID = form["uID"].ToInt();
            }
            if (!string.IsNullOrEmpty(form["uNo"]))
            {
                obj.No = form["uNo"].ToInt();
            }
            else
            {
                obj.No = 1000;
            }
            DB.Save(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        public RedirectResult SubProjectDelUseful(int id)
        {
            var obj = DB.Table.SubProjectUsefuls.Where(u => u.ID == id).First();
            DB.Delete(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult SubProjectSaveRDPBList(FormCollection form)
        {
            if (!string.IsNullOrEmpty(form["rid[]"]))
            {
                var objs = DB.Table.SubProjectRDPBs.Where(u => u.SubProjectID == form["SubProjectID"].ToInt()).ToList();
                var list = form["rid[]"].Split(',');
                int index = 1;
                foreach (var obj in list)
                {
                    objs.Where(u => u.ID == obj.ToInt()).First().No = index;
                    index++;
                }
                DB.SubmitChanges();
            }
            return Redirect(Request.UrlReferrer.ToString());
        }

        [HttpPost]
        public RedirectResult SubProjectSaveRDPB(FormCollection form)
        {
            var obj = new SubProjectRDPB
            {
                Description = form["rDescription"],
                SubProjectID = form["SubProjectID"].ToInt(),
            };
            if (!string.IsNullOrEmpty(form["rID"]))
            {
                obj.ID = form["rID"].ToInt();
            }
            if (!string.IsNullOrEmpty(form["rNo"]))
            {
                obj.No = form["rNo"].ToInt();
            }
            else
            {
                obj.No = 1000;
            }
            DB.Save(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }

        public RedirectResult SubProjectDelRDPB(int id)
        {
            var obj = DB.Table.SubProjectRDPBs.Where(u => u.ID == id).First();
            DB.Delete(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.ToString());
        }
    }
}