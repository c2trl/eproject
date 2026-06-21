using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using eProject.Models;

namespace eProject.Controllers
{
    [AuthorizeFilter("admin")]
    public class SetupController : Controller
    {
        // GET: Setup
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Royalty()
        {
            var obj = DB.Table.Royalties.OrderBy(r => r.ID).ToList();
            return View(obj);
        }

        [HttpPost]
        public RedirectToRouteResult Royalty(Royalty obj)
        {
            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("Royalty");
        }

        public ActionResult RoyaltyDelete(int id)
        {
            DB.Delete<Royalty>(id);
            DB.SubmitChanges();
            return RedirectToAction("Royalty");
        }

        public ActionResult Region()
        {
            var obj = DB.Table.Regions.OrderBy(r => r.ID).ToList();
            return View(obj);
        }

        [HttpPost]
        public RedirectToRouteResult Region(Region obj)
        {
            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("Region");
        }

        public RedirectToRouteResult RegionDelete(int id)
        {
            DB.Delete<Region>(id);
            DB.SubmitChanges();
            return RedirectToAction("Region");
        }



        public ActionResult Province()
        {
            ViewBag.Region = DB.Table.Regions.ToSelectList(r => r.ID, r => r.Name);
            var obj = DB.Table.Provinces.OrderBy(p => p.ID).Select(p => new { ID = p.ID, Name = p.Name, Region = p.Region.Name, RegionID = p.RegionID }).ToExpando();
            return View(obj);
        }

        [HttpPost]
        public RedirectToRouteResult Province(Province obj)
        {
            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("Province");
        }

        public ActionResult ProvinceDelete(int id)
        {

            DB.Delete<Province>(id);
            DB.SubmitChanges();
            return RedirectToAction("Province");
        }

        public ActionResult ProjectType()
        {
            var obj = DB.Table.ProjectTypes.ToList();
            return View(obj);
        }

        [HttpPost]
        public RedirectToRouteResult ProjectType(ProjectType obj)
        {
            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("ProjectType");
        }

        public ActionResult ProjectTypeDelete(int id)
        {
            DB.Delete<ProjectType>(id);
            DB.SubmitChanges();
            return RedirectToAction("ProjectType");
        }

        public ActionResult IdeaType()
        {
            var obj = DB.Table.IdeaTypes.ToList();
            return View(obj);
        }

        [HttpPost]
        public RedirectToRouteResult IdeaType(IdeaType obj)
        {
            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("IdeaType");
        }

        public ActionResult IdeaTypeDelete(int id)
        {
            DB.Delete<IdeaType>(id);
            DB.SubmitChanges();
            return RedirectToAction("IdeaType");
        }

        public ActionResult Office()
        {
            var list = Utility.MakeListForTreeTable(DB.Table.Offices.OrderBy(d => d.ID).ToList());
            return View(list);
        }

        [HttpPost]
        public RedirectToRouteResult Office(Office obj)
        {
            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("Office");
        }

        public ActionResult OfficeDelete(int id)
        {
            DB.Delete<Office>(id);
            DB.SubmitChanges();
            return RedirectToAction("Office");
        }



        public ActionResult User()
        {
            var obj = DB.Table.Users.OrderByDescending(t => t.ID).Select(t => new { ID = t.ID, Name = t.Name, OfficeID = t.OfficeID, Office = t.Office.Name, ReadOnly = t.ReadOnly }).ToExpando();
            ViewBag.Office = Utility.MakeListForTreeTable(DB.Table.Offices.OrderBy(d => d.ID).ToList()).ToSelectList(p => p.ID, p => p.Name);
            //ViewBag.Office = DB.Table.Offices.ToSelectList(p => p.ID, p => p.Name);
            return View(obj);
        }

        [HttpPost]
        public RedirectToRouteResult User(User obj)
        {
            if (string.IsNullOrEmpty(obj.Password))
            {
                var user = DB.Table.Users.Where(t => t.ID == obj.ID).FirstOrDefault();
                user.Name = obj.Name;
                user.OfficeID = obj.OfficeID;
                user.ReadOnly = obj.ReadOnly;
                obj = user;
            }
            else
            {
                obj.Password = Utility.Md5Hash(obj.Password);
            }
            DB.Save(obj);
            DB.SubmitChanges();
            return RedirectToAction("User");
        }

        public ActionResult UserDelete(int id)
        {
            DB.Delete<User>(id);
            DB.SubmitChanges();
            return RedirectToAction("User");
        }

        public ActionResult UserCenter()
        {
            var data = DB.Table.UserCenters.Where(w=>w.IsDelete == false).OrderByDescending(t => t.ID).ToList();
            var roles = DB.Table.UserRoles.ToDictionary(k => k.ID, v => v.Name);
            ViewBag.Roles = roles.ToSelectList(c => c.Key, c => c.Value, "");

            var result = data.Select(s => new { s.ID, s.Admin, s.Name, s.UserRole ,  UserRoleText = roles.ToString(s.UserRole) }).ToExpando();
            return View(result);
        }

        [HttpPost]
        public RedirectToRouteResult UserCenter(UserCenter obj)
        {
            obj.UserRole = Request.Form["UserRole"];

            if (obj.ID != 0)
            {
                var user = DB.Table.UserCenters.Where(t => t.ID == obj.ID).FirstOrDefault();
                user.Name = obj.Name;
                user.UserRole = obj.UserRole;
                user.Admin = obj.Admin;
                if (!string.IsNullOrEmpty(obj.Password))
                {
                    user.Password = Utility.Md5Hash(obj.Password);
                }
            }
            else
            {
                obj.Password = Utility.Md5Hash(obj.Password);
                DB.Save(obj);
            }
            
            DB.SubmitChanges();
            return RedirectToAction("UserCenter");
        }

        public ActionResult UserCenterDelete(int id)
        {
            var user = DB.Table.UserCenters.Where(t => t.ID == id).FirstOrDefault();
            if(user != null)
            {
                user.IsDelete = true;
                DB.SubmitChanges();
            }
            return RedirectToAction("User");
        }

        public ActionResult UserRole()
        {
            var data = DB.Table.UserRoles.Where(w => w.IsDelete == false).OrderByDescending(t => t.ID).Select(s=> new { s.ID, s.Name, Office = s.Office.Name, s.UserModule , s.ProvinceList, s.AddEdit , s.Delete  }).ToList();
            var province = DB.Table.Provinces.ToDictionary(k=> k.ID, v => v.Name).AddKeyValue(int.MaxValue, "ทั้งหมด");
            
            var result = data.Select(s => new { s.ID, s.Name, s.Office , UserModule = s.UserModule.Display, Province = province.ToString(s.ProvinceList), s.AddEdit, s.Delete }).ToExpando();

            return View(result);
        }

        public ActionResult UserRoleSave(int? id)
        {
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด", int.MaxValue.ToString());
            ViewBag.Module = DB.Table.UserModules.ToSelectList(c => c.ID, c => c.Display, "");
            ViewBag.Office = DB.Table.Offices.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด", "");
            if (id.HasValue)
            {
                var obj = DB.Table.UserRoles.Where(w => w.IsDelete == false && w.ID == id).FirstOrDefault();
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        public RedirectToRouteResult UserRoleSave(UserRole obj)
        {

            obj.ProvinceList = Request.Form["ProvinceList"];
            DB.Save(obj);
            DB.SubmitChanges();
            

            return RedirectToAction("UserRole");
        }

    }
}