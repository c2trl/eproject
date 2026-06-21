using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using eProject.Models;
using System.IO;

namespace eProject.Controllers
{
    public class ConferController : Controller
    {
        static int PageSize = Utility.AppSettings["PageSize"].ToInt();
        // GET: Confer
        public ActionResult Index()
        {
            var year = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var ListSYear = Utility.CreateYearList(year);
            var ListEYear = Utility.CreateYearList(year);
            ViewBag.SYear = ListSYear;
            ViewBag.EYear = ListEYear;
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Royal = DB.Table.Royalties.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");
            var query = DB.Table.Confers.Where(w => w.ProjectDate.Year == (year - 543));
            var result = query.OrderByDescending(o => o.ID).ToList();
            this.CreatePageData(query.Count());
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
            ViewBag.Royal = DB.Table.Royalties.ToSelectList(r => r.ID, r => r.Name, "ทั้งหมด");

            var filter = LinqQuery.ConditionTrue<Confer>();

            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                filter = filter.And(s => s.Idear.Contains(form["FName"]) || s.Name.Contains(form["FName"]) || s.PetitionNumber.Contains(form["FName"]));
                ViewBag.FName = form["FName"];
            }


            if (!string.IsNullOrEmpty(form["FSYear"]))
            {
                filter = filter.And(s => s.ProjectDate.Year >= (form["FSYear"].ToInt() - 543));
                (ViewBag.SYear as List<SelectListItem>).Select(form["FSYear"]);

            }

            if (!string.IsNullOrEmpty(form["FEYear"]))
            {
                filter = filter.And(s => s.ProjectDate.Year <= (form["FEYear"].ToInt() - 543));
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
                    filter = filter.And(s => s.Province.RegionID == form["FRegion"].ToInt());
                    (ViewBag.Region as List<SelectListItem>).Select(form["FRegion"]);
                }
            }

            var query = DB.Table.Confers.Where(filter);
            var result = query.OrderByDescending(o => o.ID).Skip((page - 1) * PageSize).Take(PageSize).ToList();

            this.CreatePageData(query.Count(), page);

            return View(result);
        }

        public ActionResult Save(int? id)
        {
            ViewBag.Royal = DB.Table.Royalties.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(r => r.ID, r => r.Name, "");

            if (id.HasValue)
            {
                var path = Server.MapPath($"/Content/uploads/confer/{id}/");
                Directory.CreateDirectory(path + "รายงาน");
                Directory.CreateDirectory(path + "รูปภาพ");
                ViewBag.ElfinderHash = HttpServerUtility.UrlTokenEncode(System.Text.UTF8Encoding.UTF8.GetBytes($"\\confer\\{id}"));

                var result = DB.Table.Confers.Where(w => w.ID == id.Value).FirstOrDefault();
                return View(result);
            }
            else
            {
                ViewBag.Amphur = new List<SelectListItem> { new SelectListItem() { Text = "", Value = null } };
                return View();
            }
        }

        [HttpPost]
        public ActionResult Save(Confer obj)
        {
            var ticks = DateTime.Now.Ticks;

            for (int i = 0; i < Request.Files.Count; i++)
            {
                var file = Request.Files[i];
                if (file.ContentLength > 0)
                {
                    var upload = ticks + Path.GetExtension(file.FileName);
                    var url = "/Content/uploads/confer/" + upload;
                    var path = Path.Combine(Server.MapPath("~" + url));
                    file.SaveAs(path);
                    if (Request.Files.AllKeys[i] == "files-upload")
                    {
                        obj.Files += "," + url;
                    }
                    else
                    {
                        obj.Images += "," + url;
                    }

                }
                ticks++;
            }

           

            DB.Save(obj);
            DB.SubmitChanges();
            return Redirect($"/Confer/Save/{obj.ID}");
        }

        public ActionResult DeleteImage(int id, string url)
        {
            var result = DB.Table.Confers.Where(w => w.ID == id).FirstOrDefault();
            if (result != null && (!string.IsNullOrEmpty(result.Images) || !string.IsNullOrEmpty(result.Images)))
            {
                result.Images = result.Images.Replace("," + url, "");
                var path = Path.Combine(Server.MapPath(url));
                System.IO.File.Delete(path);
            }
            DB.SubmitChanges();
            return Redirect($"/Confer/Save/{id}");
        }

        public ActionResult DeleteFile(int id, string url, string type)
        {
            var result = DB.Table.Confers.Where(w => w.ID == id).FirstOrDefault();
            if (result != null && !string.IsNullOrEmpty(result.Files))
            {
                result.Files = result.Files.Replace("," + url, "");
                var path = Path.Combine(Server.MapPath(url));
                System.IO.File.Delete(path);
            }
            DB.SubmitChanges();
            return Redirect($"/Confer/Save/{id}");
        }

        public ActionResult ListConfer()
        {
            var year = Request.QueryString["year"].ToInt();
            var result = DB.Table.Confers.Where(w => (w.ProjectDate.Month > 9 ? w.ProjectDate.Year + 1 : w.ProjectDate.Year)  == year - 543).ToList().Select(s => new
            {
                value = s.ID,
                text = $"{s.PetitionNumber} ({s.Royalty.Name})" 
            }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}