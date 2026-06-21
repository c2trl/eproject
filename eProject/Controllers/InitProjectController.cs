using eProject.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace eProject.Controllers
{
    public class InitProjectController : Controller
    {
        static int PageSize = Utility.AppSettings["PageSize"].ToInt();
        // GET: StartProject
        public ActionResult Index()
        {
            var year =  DateTime.Now.Year + 543;
            var ListSYear = Utility.CreateYearList(year);
            var ListEYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListSYear;
            ViewBag.EYear = ListEYear;
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.State = State();

            var query = DB.Table.InitProjects.Where(w => w.Year == year);

            this.CreatePageData(query.Count());

            var result = query.OrderByDescending(o=>o.ID).Take(PageSize).ToList();
            return View(result);
        }

        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            int page = form["Page"] == "" ? 1 : form["Page"].ToInt();
            var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var ListSYear = Utility.CreateYearList();
            var ListEYear = Utility.CreateYearList();

            ViewBag.SYear = ListSYear;
            ViewBag.EYear = ListEYear;
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.State = State();

            var filter = LinqQuery.ConditionTrue<InitProject>();

            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                filter = filter.And(s => s.Name.Contains(form["FName"]) || s.Detail.Contains(form["FName"]));
                ViewBag.FName = form["FName"];
            }


            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                filter = filter.And(s => s.Year >= form["FSYear"].ToInt());
                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);

            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                filter = filter.And(s => s.Year <= form["FEYear"].ToInt());
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
            }

            if (!string.IsNullOrEmpty(form["FRoyalty"]))
            {
                filter = filter.And(s => s.RoyalID == form["FRoyalty"].ToInt());
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
            }


            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                filter = filter.And(s => s.ProvinceID == form["FProvince"].ToInt());
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    filter = filter.And(s => s.ProvinceID.HasValue &&  s.Province.RegionID == form["FRegion"].ToInt());
                    (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
                }
            }

            if (!string.IsNullOrEmpty(form["FState"]))
            {
                filter = filter.And(s => s.State == form["FState"].ToInt());
                (ViewBag.State as List<SelectListItem>).Select(form["FState"]);
            }

            var query = DB.Table.InitProjects.Where(filter);
            this.CreatePageData(query.Count(), page);

            var result = query.OrderByDescending(o => o.ID).Skip((page - 1) * PageSize).Take(PageSize).ToList();

            return View(result);
        }

        public ActionResult Save(int? id)
        {
            ViewBag.Province = DB.Table.Provinces.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Office = DB.Table.Offices.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Source = DB.Table.Sources.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(v => v.ID, t => t.Name, "");
            ViewBag.Duty = new List<SelectListItem>();
            ViewBag.Speech = new List<SelectListItem>();
            ViewBag.Confer = new List<SelectListItem>();
            ViewBag.Petition = new List<SelectListItem>();
            ViewBag.SubProject = new List<SelectListItem>();
            ViewBag.OffBudgetProject = new List<SelectListItem>();
            ViewBag.Amphur = new List<SelectListItem>();
            var stateList = State();
            ViewBag.StateList = stateList;
            stateList.RemoveAt(0);

            if (id.HasValue)
            {
                var result = DB.Table.InitProjects.Where(w => w.ID == id.Value).FirstOrDefault();
                ViewBag.OfficeValue = string.Join(",", result.InitProjectOffices.Select(s => s.OfficeID).ToList());
                if (result.ProvinceID.HasValue)
                {
                    ViewBag.Amphur = DB.Table.Amphurs.Where(w => w.ProvinceID == result.ProvinceID).ToSelectList(r => r.ID, r => r.Name, "");
                }
                

                if (result.SourceID == 1)
                {
                    //ViewBag.Duty = DB.Table.Duties.Where(w => (w.StartDate.Month > 9 ? w.StartDate.Year + 1 : w.StartDate.Year) == result.Year - 543).ToList().ToSelectList(v => v.ID, t => $"{t.StartDate.ToDate()} - {t.EndDate.ToDate()}");
                    ViewBag.Speech = DB.Table.InitProjects.Where(w=>w.ID == id).Select(s=>s.InitProjectSpeeches).ToList();
                }
                else if(result.SourceID == 3)
                {
                    ViewBag.Petition = DB.Table.Petitions.Where(w => w.Year == result.Year).ToSelectList(v => v.ID, t => $"{t.Subject} ({t.RoyalBookNumber})");
                }

                if (result.SourceID == 2)
                {
                    ViewBag.Confer = DB.Table.Confers.Where(w => w.ProjectDate.Year == result.Year - 543).ToSelectList(v => v.ID, t => $"{t.PetitionNumber} ({t.Royalty.Name})").Select(result.ConferID.HasValue ? result.ConferID.ToString() : "");
                }
                else if (result.PetitionID.HasValue)
                {
                    (ViewBag.Petition as List<SelectListItem>).Select(result.PetitionID);
                }

                //if (result.SubProjectProvinceID.HasValue && result.SubProjectYear.HasValue )
                //{
                //    ViewBag.SubProject = DB.Table.SubProjects.Where(w => w.Year == result.SubProjectYear && w.ProvinceID == result.SubProjectProvinceID).ToSelectList(v => v.ID, t => t.Name);
                //}

                if (result.OffBudgetProvinceID.HasValue && result.OffBudgetYear.HasValue)
                {
                    ViewBag.OffBudgetProject = DB.Table.OffBudgetProjects.Where(w => w.Year == result.OffBudgetYear && w.OffBudgetProjectAddresses.Any(a=>a.ProvinceID == result.OffBudgetProvinceID)).ToSelectList(v => v.ID, t => t.Name);
                }

                return View(result);
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult Save(InitProject obj)
        {
            var ticks = DateTime.Now.Ticks;
            for (int i = 0; i < Request.Files.Count; i++)
            {
                var file = Request.Files[i];
                if (file.ContentLength > 0)
                {
                    var upload = ticks + Path.GetExtension(file.FileName);
                    var url = "/Content/uploads/duty/" + upload;
                    var path = Path.Combine(Server.MapPath("~" + url));
                    file.SaveAs(path);
                    obj.Files += "," + url;
                }
                ticks++;
            }

            if(obj.SourceID == 1 && !string.IsNullOrEmpty(Request.Form["sid"]) && Request.Form["sid"].Length > 0)
            {
                var id = Request.Form["sid"].Split(',')[0].ToInt();
                var speech = DB.Table.Speeches.FirstOrDefault(f => f.ID == id);
                obj.RoyalID = speech.RoyalID;
            }
            else if (obj.SourceID == 2 && obj.ConferID.HasValue)
            {
                var confer = DB.Table.Confers.FirstOrDefault(f => f.ID == obj.ConferID);
                obj.RoyalID = confer.RoyalID;
            }
            else if (obj.SourceID == 3)
            {
                obj.RoyalID = new DateTime(2016, 10, 13) > obj.ReceiveDate ? 1 : 4;
            }
            else
            {
                obj.RoyalID = null;
            }

            DB.Save(obj);
            DB.SubmitChanges();

            DB.Delete<InitProjectOffice>(p => p.InitProjectID == obj.ID);
            DB.SubmitChanges();
            if (!string.IsNullOrEmpty(Request.Form["OfficeList"]))
            {
                var offices = Request.Form["OfficeList"].Split(',');
                for (int i = 0; i < offices.Length; i++)
                {
                    DB.Insert(new InitProjectOffice { InitProjectID = obj.ID, OfficeID = offices[i].ToInt() });
                }
            }

            DB.Delete<InitProjectSpeech>(p => p.InitProjectID == obj.ID);
            if (!string.IsNullOrEmpty(Request.Form["sid"]))
            {
                var speech = Request.Form["sid"].Split(',');
                for (int i = 0; i < speech.Length; i++)
                {
                    DB.Insert(new InitProjectSpeech { InitProjectID = obj.ID, SpeechID = speech[i].ToInt() });
                }
            }

            DB.Delete<InitProjectPlan>(p => p.InitProjectID == obj.ID);
            if (!string.IsNullOrEmpty(Request.Form["pid"]))
            {
                var plan = Request.Form["pid"].Split(',');
                for (int i = 0; i < plan.Length; i++)
                {
                    DB.Insert(new InitProjectPlan { InitProjectID = obj.ID, PlanID = plan[i].ToInt() });
                }
            }

            DB.SubmitChanges();


            return Redirect("/InitProject/Save/" + obj.ID);
        }

        //public ActionResult SaveSpeech(InitProjectSpeech obj)
        //{
        //    DB.Save(obj);
        //    DB.SubmitChanges();
        //    return Redirect("/InitProject/Save/" + obj.InitProjectID);
        //}

        public ActionResult ListProject()
        {
            var year = Request.QueryString["year"].ToInt();
            var result = DB.Table.InitProjects.Where(w => w.Year == year ).ToList().Select(s =>
            {
                var royal = "";
                if (s.Confer != null)
                {
                    royal = s.Confer.Royalty.Name;
                }
                //else if (s.Speech != null)
                //{
                //    royal = s.Speech.Royalty.Name;
                //}

                return new
                {
                    value = s.ID,
                    text = s.Name,
                    royal = royal,
                    type = s.ProjectType.Name,
                    source = s.Source.Name
                };
            }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListPlan(int officeID, int year)
        {
            var result = DB.Table.Plans.Where(w => w.Year == year && w.OfficeID == officeID).ToList().Select(s => new
            {
                value = s.ID,
                text = s.Name,
                project = s.SubProject?.Name
            }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListOffBudgetProject(int year, int provinceID)
        {
            var result = DB.Table.OffBudgetProjects.Where(w => w.Year == year && w.OffBudgetProjectAddresses.Any(o=> o.ProvinceID == provinceID)).ToList().Select(s => new
            {
                value = s.ID,
                text = s.Name,
            }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DeleteImage(int id, string url)
        {
            var result = DB.Table.InitProjects.Where(w => w.ID == id).FirstOrDefault();
            if (result != null && !string.IsNullOrEmpty(result.Files))
            {
                result.Files = result.Files.Replace("," + url, "");
                var path = Path.Combine(Server.MapPath(url));
                System.IO.File.Delete(path);
            }
            DB.SubmitChanges();
            return Redirect($"/InitProject/Save/{id}");
        }

        public ActionResult ListPetition()
        {
            var year = Request.QueryString["year"].ToInt();
            var result = DB.Table.Petitions.Where(w=>w.Year == year).ToList().Select(s => new
            {
                value = s.ID,
                text = $"{s.Subject} ({s.RoyalBookNumber})",
            }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public static List<SelectListItem> State()
        {
            return new List<SelectListItem>()
            {
                new SelectListItem{ Text = "ทั้งหทด", Value = "" },
                new SelectListItem{ Text = "สำรวจ/ศึกษา/ออกแบบ", Value = "0" },
                new SelectListItem{ Text = "ประมาณการงบประมาณ", Value = "1" },
                new SelectListItem{ Text = "อื่นๆ", Value = "2" },
                new SelectListItem{ Text = "ของบประมาณ", Value = "3" },
            };
        }
    }
}