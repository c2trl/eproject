using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using eProject.Models;

namespace eProject.Controllers
{
    public class OffBudgetProjectController : Controller
    {
        // GET: OffBudgetProject
        public ActionResult Index()
        {
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            var result = DB.Table.OffBudgetProjects.ToList();
            return View(result);
        }

        public ActionResult Save(int? id)
        {
            ViewBag.Office = DB.Table.Offices.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.Amphur = DB.Table.Amphurs.ToSelectList(r => r.ID, r => r.Name, "");
            ViewBag.StateList = new List<SelectListItem>()
            {
                new SelectListItem{ Text = "อยู่ระหว่างการดำเนินการ", Value = "0" },
                new SelectListItem{ Text = "แล้วเสร็จ", Value = "1" },
            };

            if (id.HasValue)
            {
                var result = DB.Table.OffBudgetProjects.Where(w => w.ID == id.Value).FirstOrDefault();
                

                if (result.InitProjects.Count != 0)
                {
                    var initProject = result.InitProjects.First();
                    ViewBag.Royal = initProject.RoyalID.HasValue ? initProject.Royalty.Name : null;
                    ViewBag.Project = initProject.Name;
                    ViewBag.Source = initProject.Source.Name;
                    ViewBag.Type = initProject.ProjectType.Name;
                }
                
;
                ViewBag.InitProject = DB.Table.InitProjects.Where(w => w.ID == result.Year).ToList().Select(s => new
                {
                    value = s.ID,
                    text = s.Name,
                    royal = s.RoyalID.HasValue ? s.Royalty.Name : null,
                    type = s.ProjectType.Name,
                    source = s.Source.Name
                }).ToExpando();

                return View(result);
            }
            else
            {
                ViewBag.InitProject = new List<SelectListItem>();
                return View();
            }
        }

        [HttpPost]
        public ActionResult Save(OffBudgetProject obj)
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

            DB.Save(obj);
            DB.SubmitChanges();

            DB.Delete<OffBudgetProjectAddress>(p => p.ProjectID == obj.ID);

            var province = Request["Province"].Split(',');
            var amphur = Request["Amphur"].Split(',');
            var tambon = Request["Tambon"].Split(',');
            var location = Request["Location"].Split(',');
            var postcode = Request["Postcode"].Split(',');

            for (int i = 0; i < province.Length - 1; i++)
            {
                if (location[i] != "")
                {
                    DB.Insert(new OffBudgetProjectAddress
                    {
                        AmphurID = amphur[i].ToInt(),
                        Location = location[i],
                        Postcode = postcode[i],
                        ProjectID = obj.ID,
                        ProvinceID = province[i].ToInt(),
                        Tambon = tambon[i]
                    });
                }
            }

            DB.SubmitChanges();

            return Redirect("/OffBudgetProject/Index");
        }

        public ActionResult DeleteImage(int id, string url)
        {
            var result = DB.Table.OffBudgetProjects.Where(w => w.ID == id).FirstOrDefault();
            if (result != null && !string.IsNullOrEmpty(result.Files))
            {
                result.Files = result.Files.Replace("," + url, "");
                var path = Path.Combine(Server.MapPath(url));
                System.IO.File.Delete(path);
            }
            DB.SubmitChanges();
            return Redirect($"/InitProject/Save/{id}");
        }
    }
}