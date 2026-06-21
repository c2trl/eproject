using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DevExpress.Utils.Helpers;
using eProject.Models;
using Newtonsoft.Json;

namespace eProject.Controllers
{
    public class DutyController : Controller
    {
        static int PageSize = Utility.AppSettings["PageSize"].ToInt();
        static System.Web.Caching.Cache cache = HttpRuntime.Cache;
        // GET: Duty
        public ActionResult Index()
        {
            var year = DateTime.Now.Year + 543;
            year.FiscalDate(out var start, out var end);
            var ListSYear = Utility.CreateYearList(year);
            var ListEYear = Utility.CreateYearList(year);

            ViewBag.SYear = ListSYear;
            ViewBag.EYear = ListEYear;
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");


            var query = DB.Table.Duties.Where(w => w.IsDelete == false && ((w.StartDate >= start && w.StartDate <= end) || w.EndDate >= start && w.EndDate <= end));
            var result = query.OrderByDescending(o => o.ID).Take(PageSize).ToList();

            this.CreatePageData(query.Count());

            return View(result);
        }

        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            int page = form["Page"] == "" ? 1 : form["Page"].ToInt();

            var ListSYear = Utility.CreateYearList();
            var ListEYear = Utility.CreateYearList();

            ViewBag.SYear = ListSYear;
            ViewBag.EYear = ListEYear;
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var filter = LinqQuery.ConditionTrue<Duty>();
            filter = filter.And(s => s.IsDelete == false);

            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                filter = filter.And(s => s.Detail.Contains(form["FName"]) || s.DutyAddresses.Any(a=>a.Location.Contains(form["FName"])) || s.Speeches.Any(a=>a.Detail.Contains(form["FName"])));
                ViewBag.FName = form["FName"];
            }

            if(!string.IsNullOrEmpty(form["FSYear"]) && !string.IsNullOrEmpty(form["FEYear"]))
            {
                form["FSYear"].ToInt().FiscalDate(out var sStart, out var sEnd);
                form["FEYear"].ToInt().FiscalDate(out var eStart, out var eEnd);

                filter = filter.And(s => (s.StartDate >= sStart && s.StartDate <= sEnd) || (s.EndDate >= eStart && s.EndDate <= eEnd));

                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);
                (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
            }
            else
            {
                if (!string.IsNullOrEmpty(form["FSYear"]))
                {
                    form["FSYear"].ToInt().FiscalDate(out var start, out var end);
                    filter = filter.And(s => s.StartDate >= start && s.StartDate <= end);
                    (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);

                }

                if (!string.IsNullOrEmpty(form["FEYear"]))
                {
                    form["FEYear"].ToInt().FiscalDate(out var start, out var end);
                    filter = filter.And(s => s.EndDate >= start && s.EndDate <= end);
                    (ViewBag.EYear as List<SelectListItem>).Select(form["FEYear"]);
                }
            }
           

            if (!string.IsNullOrEmpty(form["FRoyalty"]))
            {
                filter = filter.And(s => s.DutyRoyals.Any(a=>a.RoyalID == form["FRoyalty"].ToInt()));
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
            }


            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                filter = filter.And(s => s.DutyAddresses.Any(a=>a.ProvinceID == form["FProvince"].ToInt()));
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            if (!string.IsNullOrEmpty(form["FRegion"]))
            {
                if (string.IsNullOrEmpty(form["FProvince"]))
                {
                    filter = filter.And(s => s.DutyAddresses.Any(a=> a.Province.RegionID == form["FRegion"].ToInt()));
                    (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
                }
            }

            var query = DB.Table.Duties.Where(filter);
            this.CreatePageData(query.Count(), page);

            var result = query.OrderByDescending(o => o.ID).Skip((page - 1) * PageSize).Take(PageSize).ToList();

            return View(result);
        }

        public ActionResult Save(int? id)
        {
            ViewBag.Province = DB.Table.Provinces.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Royal = DB.Table.Royalties.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Region = DB.Table.Regions.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Side= DB.Table.Sides.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Source = DB.Table.DutySources.ToSelectList(r => r.ID, r => r.Name, "");

            if (id.HasValue)
            {
                var path = Server.MapPath($"/Content/uploads/duty/{id}/");
                Directory.CreateDirectory(path + "รายงาน");
                Directory.CreateDirectory(path + "รูปภาพ");
                ViewBag.ElfinderHash = HttpServerUtility.UrlTokenEncode(System.Text.UTF8Encoding.UTF8.GetBytes($"\\duty\\{id}"));

                var result = DB.Table.Duties.Where(w => w.ID == id.Value).FirstOrDefault();
                //ViewBag.Amphur = DB.Table.Amphurs.Where(w => w.ProvinceID == result.Amphur.ProvinceID).ToSelectList(r => r.ID, r => r.Name, "");
                //(ViewBag.Province as List<SelectListItem>).Select(result.Amphur.ProvinceID);   
                ViewBag.RoyalValue = string.Join(",", result.DutyRoyals.Select(s => s.RoyalID).ToList());
                
                return View(result);
            }
            else
            {
                //ViewBag.Amphur = new List<SelectListItem> { new SelectListItem() { Text = "", Value=null } };
#if DEBUG
                return View(new Duty());
#else
                return View();
#endif
            }
        }

        [HttpPost]
        public ActionResult Save(Duty obj)
        {
            var file = Request.Files["file"];
            if (file.ContentLength > 0)
            {
                var upload = DateTime.Now.Ticks + Path.GetExtension(file.FileName);
                var url = "/Content/uploads/allproject/" + upload;
                var path = Path.Combine(Server.MapPath("~/Content/uploads/allproject/"), upload);
                file.SaveAs(path);

                if (obj.Scheduled != null)
                {
                    var oldPath = Server.MapPath(obj.Scheduled);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                obj.Scheduled = url;
            }

            var mode = obj.ID == 0 ? "add" : "edit";
            obj.IsDelete = false;
            DB.Save(obj);
            DB.SubmitChanges();

            


            DB.Delete<DutyRoyal>(p => p.DutyID == obj.ID);
            var royals = Request.Form["RoyalList"].Split(',');
            for (int i = 0; i < royals.Length; i++)
            {
                DB.Insert(new DutyRoyal { DutyID = obj.ID, RoyalID = royals[i].ToInt() });
            }

            if(mode == "add")
            {
                var date = Request["Date"].Split(',');
                var province = Request["Province"].Split(',');
                var amphur = Request["Amphur"].Split(',');
                var tambon = Request["Tambon"].Split(',');
                var location = Request["Location"].Split(',');
                var postcode = Request["Postcode"].Split(',');

                var list = new List<DutyAddress>();
                for (int i = 0; i < province.Length - 1; i++)
                {
                    if (location[i] != "")
                    {
                        var da = new DutyAddress
                        {
                            AmphurID = amphur[i].ToIntOrNull(),
                            Date = date[i].ToDateTime(),
                            Location = location[i],
                            Postcode = postcode[i],
                            DutyID = obj.ID,
                            ProvinceID = province[i].ToInt(),
                            Tambon = tambon[i]
                        };
                        list.Add(da);
                        DB.Insert(da);
                    }
                }

                //obj.StartDate = list.Min(s => s.Date);
                //obj.EndDate = list.Max(s => s.Date);
            }
            //else
            //{
            //    var list = DB.Table.DutyAddresses.Where(w => w.DutyID == obj.ID).ToList();
            //    obj.StartDate = list.Min(m => m.Date);
            //    obj.EndDate = list.Max(m => m.Date);
            //    DB.Save(obj);
            //}
            

            DB.SubmitChanges();
            return Redirect("/Duty/Save/" + obj.ID);

        }

        public ActionResult Delete(int id)
        {
            //DB.Delete<DutyRoyal>(d => d.DutyID == id);
            //DB.SubmitChanges();
            //DB.Delete<Duty>(id);
            DB.ExecuteNonQuery("UPDATE [dbo].[Duty] SET [IsDelete] = 1 WHERE [ID] = " + id);

            return Redirect("/Duty");
        }

        public ActionResult DeleteFile(int id, string url, string type)
        {
            var result = DB.Table.Duties.Where(w => w.ID == id).FirstOrDefault();
            var data = new List<Models.File>();

            if (type == "file" && result.Files != null && !string.IsNullOrEmpty(result.Files))
            {
                data = JsonConvert.DeserializeObject<List<eProject.Models.File>>(result.Files);
            }
            else if(result.Images != null && !string.IsNullOrEmpty(result.Images))
            {
                data = JsonConvert.DeserializeObject<List<eProject.Models.File>>(result.Files);
            }

            var obj = data.FirstOrDefault(f => f.Url == url);
            if (obj != null)
            {
                data.Remove(obj);
            }

            var path = Path.Combine(Server.MapPath(url));
            System.IO.File.Delete(path);

            if (type == "file")
            {
                result.Files = JsonConvert.SerializeObject(data);
            }
            else
            {
                result.Images = JsonConvert.SerializeObject(data);
            }

            DB.SubmitChanges();
            return Redirect($"/Duty/Save/{id}");
        }

        public ActionResult UpdateAddress(int id, string url, string type, int? addressID)
        {
            var result = DB.Table.Duties.Where(w => w.ID == id).FirstOrDefault();
            var data = new List<Models.File>();

            if (type == "file" && !string.IsNullOrEmpty(result.Files))
            {
                data = JsonConvert.DeserializeObject<List<eProject.Models.File>>(result.Files);
            }
            else if (!string.IsNullOrEmpty(result.Images))
            {
                data = JsonConvert.DeserializeObject<List<eProject.Models.File>>(result.Images);
            }

            var obj = data.FirstOrDefault(f => f.Url == url);
            if (obj != null)
            {
                obj.AddressID = addressID;
            }

            if (type == "file")
            {
                result.Files = JsonConvert.SerializeObject(data);
            }
            else
            {
                result.Images = JsonConvert.SerializeObject(data);
            }

            DB.SubmitChanges();
            return Redirect($"/Duty/Save/{id}");
        }

        public ActionResult DeleteAddress(int id,int dutyID)
        {
            DB.ExecuteNonQuery("UPDATE [dbo].[Speech] SET [DutyAddressID] = null WHERE [DutyAddressID] = "+ id);
            var duty = DB.Table.Duties.Where(w => w.ID == dutyID).FirstOrDefault();
            if(duty?.Files != null && !string.IsNullOrEmpty(duty.Files))
            {
                var data = JsonConvert.DeserializeObject<List<eProject.Models.File>>(duty.Files);
                foreach(var obj in data)
                {
                    if(obj.AddressID == id)
                    {
                        obj.AddressID = null;
                    }
                }
                duty.Files = JsonConvert.SerializeObject(data);
            }

            if (duty?.Images != null && !string.IsNullOrEmpty(duty.Images))
            {
                var data = JsonConvert.DeserializeObject<List<eProject.Models.File>>(duty.Images);
                foreach (var obj in data)
                {
                    if (obj.AddressID == id)
                    {
                        obj.AddressID = null;
                    }
                }
                duty.Images = JsonConvert.SerializeObject(data);
            }
            DB.Delete<DutyAddress>(id);
            DB.Save(duty);
            DB.SubmitChanges();

            var list = DB.Table.DutyAddresses.Where(w => w.DutyID == dutyID).ToList();
            duty.StartDate = list.Min(m => m.Date);
            duty.EndDate = list.Max(m => m.Date);
            DB.Save(duty);
            DB.SubmitChanges();

            return Redirect($"/Duty/Save/{dutyID}");
        }

        public ActionResult SaveSpeech(Speech obj)
        {
            obj.ID = Request.Form["sID"].ToInt();
            obj.Detail = Request.Form["sDetail"];
            DB.Save(obj);
            DB.SubmitChanges();

            DB.Delete<SpeechSide>(p => p.SpeechID == obj.ID);
            if (!string.IsNullOrEmpty(Request.Form["SideList"]))
            {
                var sides = Request.Form["SideList"].Split(',');
                for (int i = 0; i < sides.Length; i++)
                {
                    DB.Insert(new SpeechSide { SpeechID = obj.ID, SideID = sides[i].ToInt() });
                }
            }

            DB.Delete<SpeechProject>(p => p.SpeechID == obj.ID);
            if (!string.IsNullOrEmpty(Request.Form["ProjectList"]))
            {
                var project = Request.Form["ProjectList"].Split(',');
                for (int i = 0; i < project.Length; i++)
                {
                    DB.Insert(new SpeechProject { SpeechID = obj.ID, DutyID = obj.DutyID, ProjectID = project[i].ToInt() });
                }
            }

            DB.SubmitChanges();

            return Redirect($"/Duty/Save/{obj.DutyID}");
        }

        public ActionResult DeleteSpeech(int id, int dutyID)
        {
            DB.Delete<SpeechSide>(p => p.SpeechID == id);
            DB.SubmitChanges();
            DB.Delete<Speech>(id);
            return Redirect($"/Duty/Save/{dutyID}");
        }

        public ActionResult AddProject(int id, int dutyID)
        {
            DB.Insert(new DutyAllProject { AllProjectID = id, DutyID = dutyID, IsDelete = false });
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public ActionResult RemoveProject(int id)
        {
            DB.Update<DutyAllProject>(new { ID = id, IsDelete = true });
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        [HttpPost]
        public ActionResult SaveAddress(DutyAddress obj)
        {
            DB.Save(obj);
            DB.SubmitChanges();
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public JsonResult ListDuty()
        {
            var year = Request.QueryString["year"].ToInt();
            var result = DB.Table.Duties.Where(w => (w.StartDate.Month > 9 ? w.StartDate.Year + 1 : w.StartDate.Year) == year - 543).ToList().Select(s => new
            {
                value = s.ID,
                //text = $"{s.StartDate.ToDate()} {(s.AmphurID.HasValue ? "จ." + s.Amphur.Province.Name : "")}" 
            }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListSpeech(int id)
        {
            var result = DB.Table.Speeches.Where(w => w.DutyID == id).Select(s => new
            {
                value = s.ID,
                text = s.Royalty.Name + " : " + s.Detail.Substring(0, 150) + "...",
                speech = s.Detail
            }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListSpeech(int id, string date)
        {
            var d = DateTime.ParseExact(date, "dd/MM/yyyy", null);
            var result = DB.Table.Speeches.Where(w => w.RoyalID == id && w.DutyAddress.Date == d).Select(s => new
            {
                value = s.ID,
                text =  s.Detail.Substring(0, 150) + "...",
                speech = s.Detail
            }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public JsonResult Project(string term)
        {
            var projects = cache.GetOrSet("AllProjects", () => DB.Table.AllProjects.ToList());   
            var result = projects.Where(w => w.Name.Contains(term)).Select(s => new
            {
                text = s.Name,
                id = s.ID
            }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

    }
}