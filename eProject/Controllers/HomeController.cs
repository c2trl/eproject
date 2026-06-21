using eProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace eProject.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            var project = System.Configuration.ConfigurationManager.AppSettings["Project"];
            if(project == "cdb")
            {
                var user = DB.Table.UserCenters.Where(t => t.Name == form["User"] && t.Password == Utility.Md5Hash(form["Password"])).FirstOrDefault();
                if (user != null)
                {
                    var roleData = DB.Table.UserRoles.ToList();
                    var modules = DB.Table.UserModules.ToList();
                    var userRole = new List<UserRoleSession>();
                    
                    var roles = user.UserRole != null ? user.UserRole.Split(',') : null;
                    string url = null;


                    if (roles != null)
                    {
                        
                        foreach (var role in roleData.Where(w=> roles.Contains(w.ID.ToString())))
                        {
                            if(url == null)
                            {
                                url = modules.First(f => f.ID == role.UserModuleID).Url;
                            }



                            userRole.Add(new UserRoleSession
                            {
                                ID = role.ID,
                                UserModuleID = role.UserModuleID,
                                UserModule = role.UserModule.Name,
                                AddEdit = role.AddEdit,
                                Delete = role.Delete,
                                Office = role.OfficeID.HasValue ? UserEngine.ListSubOffice(role.OfficeID.Value) : new List<int>(),
                                Province = role.ProvinceList != null ? role.ProvinceList.Split(',').Select(s=>s.ToInt()).ToList() : new List<int>()
                            });
                        }
                    }
                    
                    HttpContext.Session["User"] = new UserCenterSession { Admin = user.Admin , Name = user.Name, UserRole = userRole };
                    var track = Session["login"] as string == "track";
                    if (track)
                    {
                        return Redirect("/AllProject/Track");
                    }
                    else
                    {
                        return Redirect(url != null ? url : "/Dashboard");
                    }

                }
            }
            else
            {
                if (UserEngine.Login(form["User"], form["Password"]))
                {
                    if (UserEngine.Office.Count != 0)
                    {
                        return Redirect("/Emon/Manage");
                    }
                    else
                    {
                        return Redirect("/Project/SubProject");
                    }
                }
            }
           
          
            return View();
        }

        public ActionResult Logout()
        {
            UserEngine.Logout();
            return Redirect("/");
        }
    }
}