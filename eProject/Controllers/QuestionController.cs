using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using eProject.Models;

namespace eProject.Controllers
{
    public class QuestionController : Controller
    {
        // GET: Question
        public ActionResult Index()
        {
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            var result = DB.Table.Questions.Select(s => new { s.ID, s.Name, Project = s.AllProject.Name, s.Date, s.AllProject.ProjectType.Question }).ToExpando();
            return View(result);
        }

        public ActionResult Save(int? id)
        {
            ViewBag.Project = DB.Table.AllProjects.Select(s => new {  s.ID, s.Name , Type = s.ProjectType.Question , s.TypeID }).ToExpando();
            ViewBag.Amphur = new List<SelectListItem>();
            ViewBag.Province = DB.Table.Provinces.ToSelectList(v => v.ID, t => t.Name, "");
            if (id.HasValue)
            {
                var result = DB.Table.Questions.Where(w => w.ID == id.Value).FirstOrDefault();
                if (result != null)
                {
                    (ViewBag.Province as List<SelectListItem>).Select(result.ProvinceID);
                    ViewBag.Amphur = DB.Table.Amphurs.Where(w => w.ProvinceID == result.ProvinceID).ToSelectList(v => v.ID, t => t.Name).Select(result.AmphurID);
                    ViewBag.TypeID = result.AllProject.TypeID;
                    return View(result);
                }
                
            }

            return View();
        }

        [HttpPost]
        public ActionResult Save(Question obj)
        {
            var form = Request.Form;
            obj.Part1 = $"{form["Part11"]},{form["Part12"]},{form["Part13"].Replace(",", "")},{form["Part14"].Replace(",", "")},{form["Part15"].Replace(",", "")}";
            obj.Part3 = $"{form["Part31"]},{form["Part32"]},{form["Part33"]},{form["Part34"]},{form["Part35"]},{form["Part36"]},{form["Part37"]}";

            var type = form["TypeID"].ToInt();
            var num = 0;
            if(type == 1)
            {
                num = 10;
            }
            else if(type == 2)
            {
                num = 17;
            }
            else if(type == 3)
            {
                num = 13;
            }
            else if (type == 4)
            {
                num = 16;
            }
            else if (type == 5)
            {
                num = 16;
            }
            else if (type == 6)
            {
                num = 10;
            }
            else if (type == 7)
            {
                num = 13;
            }
            else if (type == 10)
            {
                num = 20;
            }
            num++;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            var first = true;
            for (int i = 1; i < num; i++)
            {
                if (first)
                {
                    sb.Append(form["Part2" + i]);
                    first = false;
                }
                else
                {
                    sb.Append(","+form["Part2" + i]);
                }
            }

            obj.Part2 = sb.ToString();

            DB.Save(obj);
            DB.SubmitChanges();
            return Redirect("/Question/Index");
        }

        public JsonResult Amphur(int id)
        {
            var result = DB.Table.Amphurs.Where(w => w.ProvinceID == id).Select(s=> new { s.ID, s.Name }).ToList();
            return Json(result,JsonRequestBehavior.AllowGet);
        }

        public ActionResult Type(int id)
        {

            return PartialView("Type" + id);
        }
    }
}