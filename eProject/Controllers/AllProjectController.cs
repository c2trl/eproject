using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using eProject.Models;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace eProject.Controllers
{
    public class AllProjectController : Controller
    {
        int pageSize = Utility.AppSettings["PageSize"].ToInt();
        static System.Web.Caching.Cache cache = HttpRuntime.Cache;
        // GET: AllProject
        public ActionResult Index()
        {
            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.RMinistry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.RDepartment = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.FinishReason = DB.Table.ProjectFinishReasons.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");

            var projectState = State();
            ViewBag.State = projectState;


            ViewBag.PageTotal = DB.Table.AllProjects.Where(w=>!w.IsDelete).Count();
            
            var result = DB.Table.AllProjects.ToList().Where(w => !w.IsDelete).Select(s => new
            {
                s.Code4810,
                s.ID,
                s.Name,
                Royal = s.Royalty != null ? s.Royalty.Name : null,
                Type = s.ProjectType.Name,
                Source = s.Source != null ? s.Source.Name : null,
                Province = s.Province != null ? s.Province.Name : null,
                Offices = s.AllProjectOffices != null ? s.AllProjectOffices.Select(o => o.Office.Name) : new List<string>(),
                s.State,
                Report = s.ReportOfficetID.HasValue ? s.Office.Name : ""
                
            }).OrderByDescending(o=>o.Code4810).Take(pageSize).ToList();

            return View(result.Select(s => new
            {
                s.Code4810,
                s.ID,
                s.Name,
                s.Royal,
                s.Type,
                s.Source,
                s.Province,
                State = projectState.Where(w => w.Value == s.State.ToString()).FirstOrDefault()?.Text,
                Offices = string.Join(",", s.Offices),
                s.Report
            }).ToExpando());
        }

        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            int page = form["Page"] == "" ? 1 : form["Page"].ToInt();
            ViewBag.PageIndex = page;

            ViewBag.Royalty = DB.Table.Royalties.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Source = DB.Table.Sources.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Ministry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Department = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.RMinistry = DB.Table.Offices.Where(c => c.Parent == null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.RDepartment = DB.Table.Offices.Where(c => c.Parent != null).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.FinishReason = DB.Table.ProjectFinishReasons.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");

            var projectState = State();
            ViewBag.State = projectState;

            var data = DB.Table.AllProjects.Where(w => !w.IsDelete).ToList();

            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                ViewBag.FName = name;
                data = data.Where(w => w.Code4810?.Contains(name) == true || w.Name?.Contains(name) == true).ToList();
            }

            if (form["FRoyalty"] != "")
            {
                data = data.Where(w => w.RoyalID == form["FRoyalty"].ToInt()).ToList();
                (ViewBag.Royalty as List<SelectListItem>).Select(form["FRoyalty"]);
            }

            if (form["FSource"] != "")
            {
                data = data.Where(w => w.SourceID == form["FSource"].ToInt()).ToList();
                (ViewBag.Source as List<SelectListItem>).Select(form["FSource"]);
            }

            if (!string.IsNullOrEmpty(form["FDepartment"]))
            {
                var office = new List<int>();
                office.Add(form["FDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FDepartment"].ToInt());
                data = data.Where(w => w.AllProjectOffices.Any(a=> office.Contains(a.OfficeID))).ToList();
                (ViewBag.Department as List<SelectListItem>).Select(form["FDepartment"]);
            }

            if (!string.IsNullOrEmpty(form["FMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FMinistry"].ToInt());
                    data = data.Where(w =>w.AllProjectOffices.Any(a => office.Contains(a.OfficeID))).ToList();
                }
                (ViewBag.Ministry as List<SelectListItem>).Select(form["FMinistry"]);
            }

            if (!string.IsNullOrEmpty(form["FRDepartment"]))
            {
                var office = new List<int>();
                office.Add(form["FRDepartment"].ToInt());
                UserEngine.SubOffice(office, form["FRDepartment"].ToInt());
                data = data.Where(w => w.ReportOfficetID.HasValue && office.Contains(w.ReportOfficetID.Value)).ToList();
                (ViewBag.RDepartment as List<SelectListItem>).Select(form["FRDepartment"]);
            }

            if (!string.IsNullOrEmpty(form["FRMinistry"]))
            {
                if (string.IsNullOrEmpty(form["FRDepartment"]))
                {
                    var office = new List<int>();
                    office.Add(form["FRMinistry"].ToInt());
                    UserEngine.SubOffice(office, form["FRMinistry"].ToInt());
                    data = data.Where(w => w.ReportOfficetID.HasValue && office.Contains(w.ReportOfficetID.Value)).ToList();
                }
                (ViewBag.RMinistry as List<SelectListItem>).Select(form["FRMinistry"]);
            }

            if (form["FProjectType"] != "")
            {
                data = data.Where(w => w.TypeID == form["FProjectType"].ToInt()).ToList();
                (ViewBag.Type as List<SelectListItem>).Select(form["FProjectType"]);
            }

            if (form["FProvince"] != "")
            {
                data = data.Where(w => w.ProvinceID == form["FProvince"].ToInt()).ToList();
                (ViewBag.Province as List<SelectListItem>).Select(form["FProvince"]);
            }

            if (form["FState"] != "")
            {
                data = data.Where(w => w.State == form["FState"].ToInt()).ToList();
                (ViewBag.State as List<SelectListItem>).Select(form["FState"]);
            }

            if (form["FFinishReason"] != "")
            {
                data = data.Where(w => w.FinishReasonID == form["FFinishReason"].ToInt()).ToList();
                (ViewBag.FinishReason as List<SelectListItem>).Select(form["FFinishReason"]);
            }

            ViewBag.PageTotal = data.Count;

            var result = data.Select(s => new
            {
                s.Code4810,
                s.ID,
                s.Name,
                Royal = s.Royalty != null ? s.Royalty.Name : null,
                Type = s.ProjectType.Name,
                Source = s.Source != null ? s.Source.Name : null,
                Province = s.Province != null ? s.Province.Name : null,
                Offices = s.AllProjectOffices != null ? s.AllProjectOffices.Select(o => o.Office.Name) : new List<string>(),
                s.State,
                Report = s.ReportOfficetID.HasValue ? s.Office.Name : ""
            }).OrderByDescending(o => o.Code4810).Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return View(result.Select(s => new
            {
                s.Code4810,
                s.ID,
                s.Name,
                s.Royal,
                s.Type,
                s.Source,
                s.Province,
                State = projectState.Where(w => w.Value == s.State.ToString()).FirstOrDefault()?.Text,
                Offices = string.Join(",", s.Offices),
                s.Report
            }).ToExpando());
        }

        public ActionResult Save(int? id)
        {
            ViewBag.Royal = DB.Table.Royalties.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Source = DB.Table.Sources.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Office = DB.Table.Offices.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Province = DB.Table.Provinces.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.FinishReason = DB.Table.ProjectFinishReasons.ToSelectList(v => v.ID, t => t.Name);

            var projectState = State();
            projectState.RemoveAt(0);
            ViewBag.StateData = projectState;

            if (id.HasValue)
            {
                var path = Server.MapPath($"/Content/uploads/allproject/{id}/");
                Directory.CreateDirectory(path + "รายงาน");
                Directory.CreateDirectory(path + "รูปภาพ");
                ViewBag.ElfinderHash = HttpServerUtility.UrlTokenEncode(System.Text.UTF8Encoding.UTF8.GetBytes($"\\allproject\\{id}"));

                var result = DB.Table.AllProjects.Where(w => w.ID == id.Value).FirstOrDefault();
                ViewBag.OfficeValue = string.Join(",", result.AllProjectOffices.Select(s => s.OfficeID).ToList());
                return View(result);
            }

            return View();
        }

        [HttpPost]
        public ActionResult Save(AllProject obj)
        {
            var file = Request.Files["file"];
            if (file.ContentLength > 0)
            {
                var upload = DateTime.Now.Ticks + Path.GetExtension(file.FileName);
                var ImageUrl = "/Content/uploads/allproject/" + upload;
                var path = Path.Combine(Server.MapPath("~/Content/uploads/allproject/"), upload);
                file.SaveAs(path);

                if(obj.Image != null)
                {
                    var oldPath = Server.MapPath(obj.Image);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                obj.Image = ImageUrl;
            }
            var ticks = DateTime.Now.Ticks;
            for (int i = 0; i < Request.Files.Count; i++)
            {
                file = Request.Files[i];
                if (file.ContentLength > 0)
                {
                    var upload = ticks + Path.GetExtension(file.FileName);
                    var url = "/Content/uploads/allproject/" + upload;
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

            obj.IsDelete = false;

            DB.Save(obj);
            DB.SubmitChanges();

            DB.Delete<AllProjectOffice>(p => p.ProjectID == obj.ID);
            if (!string.IsNullOrEmpty(Request.Form["OfficeList"]))
            {
                var offices = Request.Form["OfficeList"].Split(',');
                for (int i = 0; i < offices.Length; i++)
                {
                    DB.Insert(new AllProjectOffice { ProjectID = obj.ID, OfficeID = offices[i].ToInt() });
                }
            }
            
            DB.SubmitChanges();

            return RedirectToAction("Save",new { id = obj.ID});
        }

        public ActionResult Delete(int id)
        {
            var project = DB.Table.AllProjects.Where(w => w.ID == id).FirstOrDefault();
            if(project != null)
            {
                project.IsDelete = true;
                DB.SubmitChanges();
            }

            return RedirectToAction("Index");
        }

        public ActionResult Map()
        {
            ViewBag.ECount = DB.Table.Projects.Where(w => w.IsMap == null || !w.IsMap.Value).Count();
            ViewBag.Region = DB.Table.Regions.ToSelectList(v => v.ID, t => t.Name, "");
            return View();
        }

        public ActionResult NewProject()
        {
            var data = DB.Table.InitProjects.Where(w => w.IsNewProject && !w.IsCreateProject).ToList();
            return View(data);
        }

        public ActionResult AddProject(int id)
        {
            ViewBag.Royal = DB.Table.Royalties.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Source = DB.Table.Sources.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Office = DB.Table.Offices.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Province = DB.Table.Provinces.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.StateData = new List<SelectListItem>
            {
                new SelectListItem{ Text="",Value=""},
                new SelectListItem{ Text="ข้อมูลไม่สมบูรณ์",Value="0"},
                new SelectListItem{ Text="ปรับปรุงเบื้องต้น",Value="1"},
                new SelectListItem{ Text="ข้อมูลสมบูรณ์",Value="2"},
                new SelectListItem{ Text="ข้อมูลสมบูรณ์พร้อมรูป",Value="3"},
            };

            var init = DB.Table.InitProjects.Where(w => w.ID == id).FirstOrDefault();
            var project = new AllProject
            {
                Amphur = init.AmphurID.HasValue ? init.Amphur.Name : null,
                Area = init.Location,
                Detail = init.Detail,
                TypeID = init.TypeID,
                Name = init.Name,
                SourceID = init.SourceID,
                ProvinceID = init.ProvinceID,
                Tumbon = init.Tambon,
                YearStart = init.Year,
                State = 0
            };

            project.RoyalID = init.RoyalID;

            if (init.SourceID == 1)
            {
                var list = init.InitProjectSpeeches.ToList();
                if(list.Count != 0)
                {
                   
                    project.Idea = string.Join("\n", list.Select(s=>s.Speech.Detail));
                }
                
            }
            else if (init.SourceID == 2 && init.PetitionID.HasValue)
            {
                
            }
            else if(init.SourceID == 3 && init.ConferID.HasValue)
            {
                project.RoyalID = init.Confer.RoyalID;
            }

            if (init.OffBudgetProjectID.HasValue)
            {
                project.RoyalID = init.OffBudgetProject.OfficeID;
                project.Detail = init.OffBudgetProject.Detail;
                project.YearStart = init.OffBudgetProject.Year;
            }

            if (init.InitProjectPlans != null && init.InitProjectPlans.Count != 0)
            {
                
            }

            return View(project);
        }

        public ActionResult FindAllProject(string text,int? region)
        {
            var where = LinqQuery.ConditionTrue<AllProject>();
            where = where.And(w => !w.IsDelete);
            if (!string.IsNullOrEmpty(text))
            {
                where = where.And(w => w.Name.Contains(text));
            }

            if (region.HasValue)
            {
                where = where.And(w => w.ProvinceID.HasValue && w.Province.RegionID == region);
            }

            var result = DB.Table.AllProjects.Where(where).ToList();
            return PartialView(result);
        }

        public ActionResult FindEProject(string text, int? region)
        {
            var where = LinqQuery.ConditionTrue<Project>();
            where = where.And(w => w.IsMap == null || !w.IsMap.Value);
            if (!string.IsNullOrEmpty(text))
            {
                where = where.And(w => w.Name.Contains(text));
            }

            if (region.HasValue)
            {
                where = where.And(w => w.ProvinceID.HasValue && w.Province.RegionID == region);
            }

            var result = DB.Table.Projects.Where(where).ToList();

            ViewBag.ECount = DB.Table.Projects.Where(w => w.IsMap == null || !w.IsMap.Value).Count();

            return PartialView(result);
        }

        public ActionResult AddMapData(int aid,int eid)
        {
            var project = DB.Table.Projects.Where(w => w.ID == eid).FirstOrDefault();
            project.IsMap = true;

            DB.Insert(new AllProjectEProject { AllProjectID = aid, EProjectID = eid });
            DB.SubmitChanges();

            var result = DB.Table.AllProjectEProjects.Where(w => w.AllProjectID == aid).Select(s => s.Project).ToList();
            return PartialView("MapData", result);
        }

        public ActionResult DeleteMapData(int aid, int eid)
        {
            var project = DB.Table.Projects.Where(w => w.ID == eid).FirstOrDefault();
            project.IsMap = false;

            DB.Delete(new AllProjectEProject { AllProjectID = aid, EProjectID = eid });
            DB.SubmitChanges();

            var result = DB.Table.AllProjectEProjects.Where(w => w.AllProjectID == aid).Select(s => s.Project).ToList();
            return PartialView("MapData", result);
        }

        public ActionResult MapData(int id)
        {
            var result = DB.Table.AllProjectEProjects.Where(w=>w.AllProjectID == id).Select(s=>s.Project).ToList();
 
            return PartialView(result);
        }


        public ActionResult DeleteFile(int id, string url, string type)
        {
            var result = DB.Table.AllProjects.Where(w => w.ID == id).FirstOrDefault();
            if (result != null && (!string.IsNullOrEmpty(result.Files) || !string.IsNullOrEmpty(result.Images)))
            {
                if (type == "file")
                {
                    result.Files = result.Files.Replace("," + url, "");
                }
                else
                {
                    result.Images = result.Images.Replace("," + url, "");
                }

                var path = Path.Combine(Server.MapPath(url));
                System.IO.File.Delete(path);
            }
            DB.SubmitChanges();
            return Redirect($"/AllProject/Save/{id}");
        }

        public FileResult FactSheet(int id)
        {
            var track = DB.Table.Tracks.Where(w => w.ID == id).FirstOrDefault();
            var project = DB.Table.AllProjects.Where(w => w.ID == track.ProjectID).FirstOrDefault();
            
            var template = new FileInfo(Server.MapPath("~") + "\\factsheet.xlsx");


            using (var excelPackage = new ExcelPackage(template))
            {
                var sheet = excelPackage.Workbook.Worksheets.First();
                var cells = sheet.Cells;
                if(project != null)
                {
                    if (project.Image != null)
                    {
                        var path = Server.MapPath(project.Image);
                        if (System.IO.File.Exists(path))
                        {
                            Image image = Image.FromFile(path);
                            var excelImage1 = sheet.Drawings.AddPicture("pic1", image.GetThumbnailImage(346, 173, null, IntPtr.Zero));
                            excelImage1.SetPosition(23, 1, 1, 1);
                        }
                        
                    }
                    cells["O1"].Value = track.Year;
                    cells["O3"].Value = project.Code4810;
                    cells["D4"].Value = project.Name;
                    cells["D5"].Value = $"{(!string.IsNullOrEmpty(project.Location) ? project.Location.Trim() + " " : "")}{(!string.IsNullOrEmpty(project.Tumbon) ? "ต." + project.Tumbon.Trim() + " " : "")}{(!string.IsNullOrEmpty(project.Amphur) ? "อ." + project.Amphur.Trim() + " ": "")}{(project.Province != null && !string.IsNullOrEmpty(project.Province.Name) ? "จ." + project.Province.Name : "")}";
                    cells["D6"].Value = project.ProjectType?.Name;
                    cells["M6"].Value = project.Source?.Name;
                    cells["D7"].Value = project.Royalty?.Name;
                    cells["D8"].Value = string.Join(",", project.AllProjectOffices.Select(s=>s.Office.Name).ToArray());

                    cells["D11"].Value = project.YearStart;
                    cells["H11"].Value = project.YearEnd;

                    cells["D12"].Value = project.Latitude;
                    cells["G12"].Value = project.Longitude;

                    cells["B14"].Value = project.IdeaAbstract;
                    cells["J9"].Value = project.DetailAbstract;

                    cells["O19"].Value = project.BenefitAreaRainy;
                    cells["O20"].Value = project.BenefitAreaSummer;
                    cells["O21"].Value = project.BenefitVillage;
                    cells["O22"].Value = project.BenefitHouseHold;
                    cells["O23"].Value = project.BenefitCitizen;
                    cells["O24"].Value = project.Capacity;

                    cells["J26"].Value = project.Benefit;
                }

                if(track != null)
                {
                    if (track.Image != null)
                    {
                        var path = Server.MapPath(track.Image);
                        if (System.IO.File.Exists(path))
                        {
                            Image image2 = Image.FromFile(path);
                            var excelImage2 = sheet.Drawings.AddPicture("pic2", image2.GetThumbnailImage(332, 211, null, IntPtr.Zero));
                            excelImage2.SetPosition(38, 1, 9, 1);
                        }
                        
                    }

                    //cells["M1"].Value = track.Year;

                    cells["G33"].Value = string.IsNullOrEmpty(track.Problem) ? "ไม่มี" : "มี";
                    

                    cells["G35"].Value = track.BenefitAreaRainy;
                    cells["G36"].Value = track.BenefitAreaSummer;
                    cells["G37"].Value = track.BenefitVillage;
                    cells["G38"].Value = track.BenefitHouseHold;
                    cells["G39"].Value = track.BenefitCitizen;
                    cells["G40"].Value = track.Capacity;

                    cells["B42"].Value = track.Benefit;

                    cells["M33"].Value = track.Report;
                    cells["M34"].Value = track.Position;
                    cells["J36"].Value = track.Office;
                    cells["L37"].Value = track.Phone;
                }

                
                return File(excelPackage.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "factsheet.xlsx");
            }

            
        }

        public FileResult FactSheetPDPA(int id)
        {
            var track = DB.Table.Tracks.Where(w => w.ID == id).FirstOrDefault();
            var project = DB.Table.AllProjects.Where(w => w.ID == track.ProjectID).FirstOrDefault();

            var template = new FileInfo(Server.MapPath("~") + "\\FactSheetPDPA-2026-05-12.xlsx");


            using (var excelPackage = new ExcelPackage(template))
            {
                var sheet = excelPackage.Workbook.Worksheets.First();
                var cells = sheet.Cells;
                if (project != null)
                {
                    if (project.Image != null)
                    {
                        var path = Server.MapPath(project.Image);
                        if (System.IO.File.Exists(path))
                        {
                            Image image = Image.FromFile(path);
                            var excelImage1 = sheet.Drawings.AddPicture("pic1", image.GetThumbnailImage(346, 173, null, IntPtr.Zero));
                            excelImage1.SetPosition(23, 1, 1, 1);
                        }

                    }
                    cells["O1"].Value = track.Year;
                    cells["O3"].Value = project.Code4810;
                    cells["D4"].Value = project.Name;
                    cells["D5"].Value = $"{(!string.IsNullOrEmpty(project.Location) ? project.Location.Trim() + " " : "")}{(!string.IsNullOrEmpty(project.Tumbon) ? "ต." + project.Tumbon.Trim() + " " : "")}{(!string.IsNullOrEmpty(project.Amphur) ? "อ." + project.Amphur.Trim() + " " : "")}{(project.Province != null && !string.IsNullOrEmpty(project.Province.Name) ? "จ." + project.Province.Name : "")}";
                    cells["D6"].Value = project.ProjectType?.Name;
                    cells["M6"].Value = project.Source?.Name;
                    cells["D7"].Value = project.Royalty?.Name;
                    cells["D8"].Value = string.Join(",", project.AllProjectOffices.Select(s => s.Office.Name).ToArray());

                    cells["D11"].Value = project.YearStart;
                    cells["H11"].Value = project.YearEnd;

                    cells["D12"].Value = project.Latitude;
                    cells["G12"].Value = project.Longitude;

                    cells["B14"].Value = project.IdeaAbstract;
                    cells["J9"].Value = project.DetailAbstract;

                    cells["O19"].Value = project.BenefitAreaRainy;
                    cells["O20"].Value = project.BenefitAreaSummer;
                    cells["O21"].Value = project.BenefitVillage;
                    cells["O22"].Value = project.BenefitHouseHold;
                    cells["O23"].Value = project.BenefitCitizen;
                    cells["O24"].Value = project.Capacity;

                    cells["J26"].Value = project.Benefit;
                }

                if (track != null)
                {
                    if (track.Image != null)
                    {
                        var path = Server.MapPath(track.Image);
                        if (System.IO.File.Exists(path))
                        {
                            Image image2 = Image.FromFile(path);
                            var excelImage2 = sheet.Drawings.AddPicture("pic2", image2.GetThumbnailImage(332, 211, null, IntPtr.Zero));
                            excelImage2.SetPosition(38, 1, 9, 1);
                        }

                    }

                    //cells["M1"].Value = track.Year;

                    cells["G33"].Value = string.IsNullOrEmpty(track.Problem) ? "ไม่มี" : "มี";


                    cells["G35"].Value = track.BenefitAreaRainy;
                    cells["G36"].Value = track.BenefitAreaSummer;
                    cells["G37"].Value = track.BenefitVillage;
                    cells["G38"].Value = track.BenefitHouseHold;
                    cells["G39"].Value = track.BenefitCitizen;
                    cells["G40"].Value = track.Capacity;

                    cells["B42"].Value = track.Benefit;

                    //cells["M33"].Value = track.Report;
                    //cells["M34"].Value = track.Position;
                    cells["J36"].Value = track.Office;
                    var sb = new StringBuilder();
                    if (track.Achieve1)
                    {
                        sb.Append("/เศรษฐกิจ");
                    }
                    if (track.Achieve2)
                    {
                        sb.Append("/สังคม");
                    }
                    if (track.Achieve3)
                    {
                        sb.Append("/คุณภาพชีวิต");
                    }
                    if (track.Achieve4)
                    {
                        sb.Append("/สิ่งแวดล้อม");
                    }
                    if (track.Achieve5)
                    {
                        sb.Append("/องค์ความรู้");
                    }
                    cells["J34"].Value = sb.Length > 0 ? sb.Remove(0, 1).ToString() : string.Empty;
                    //cells["L37"].Value = track.Phone;
                }


                return File(excelPackage.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "factsheet.xlsx");
            }


        }

        public ActionResult Survey(int id)
        {
            ViewBag.Royal = DB.Table.Royalties.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Source = DB.Table.Sources.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.Office = DB.Table.Offices.ToSelectList(v => v.ID, t => t.Name);
            ViewBag.SubTypeTag = "'อ่างเก็บน้ำ/เขื่อน','อาคารทดน้ำ/ปตร./ทรบ./ฝายทดน้ำ','สระเก็บน้ำ','สถานีสูบน้ำ','คลองส่งน้ำ','ท่อส่งน้ำ','ประปาชนบท','บ่อน้ำตื้น','บ่อบาดาล'";
            ViewBag.Continue = new List<SelectListItem>
            {
                new SelectListItem{ Text="",Value=""},
                new SelectListItem{ Text="โครงการเดี่ยว (ให้งบประมาณ 1 ปี)",Value="True"},
                new SelectListItem{ Text="โครงการต่อเนื่อง (ให้งบประมาณมากกว่า 1 ปี)",Value="False"},
            };

            var result = DB.Table.AllProjects.FirstOrDefault(f=>f.ID == id);
            ViewBag.OfficeValue = string.Join(",", result.AllProjectOffices.Select(s => s.OfficeID).ToList());
            if (!string.IsNullOrEmpty(result.Project))
            {
                ViewBag.Project = JsonConvert.DeserializeObject<List<SurveyProject>>(result.Project);
            }
            if(!string.IsNullOrEmpty(result.Success))
            {
                ViewBag.Success = JsonConvert.DeserializeObject<List<SurveySuccess>>(result.Success);
            }
            if (!string.IsNullOrEmpty(result.BudgetDep))
            {
                ViewBag.Budget = JsonConvert.DeserializeObject<List<SurveyBudget>>(result.BudgetDep);
            }

            return View(result);
        }

        [HttpPost]
        public ActionResult Survey(AllProject obj)
        {
            var project = DB.Table.AllProjects.FirstOrDefault(f => f.ID == obj.ID);
            project.Name = obj.Name;
            project.RoyalID = obj.RoyalID;
            project.SourceID = obj.SourceID;
            project.TypeID = obj.TypeID;
            project.SubType = obj.SubType;
            project.IsContinue = obj.IsContinue;
            project.Latitude = obj.Latitude;
            project.Longitude = obj.Longitude;
 
            project.MainOfficeID = obj.MainOfficeID;
            project.SupportOfficeID = obj.SupportOfficeID;
            project.YearStart = obj.YearStart;
            project.YearEnd = obj.YearEnd;
            project.YearUsage = obj.YearUsage;
            project.BudgetReq = obj.BudgetReq;
            project.BudgetRdpb = obj.BudgetRdpb;
            project.BudgetUsage = obj.BudgetUsage;
            project.Location = obj.Location;
            project.Idea = obj.Idea;
            project.Background = obj.Background;
            project.Objective = obj.Objective;


            var form = Request.Form;
            var byear = form["p-year[]"].Split(',');
            var boffice = form["p-plan[]"].Split(',');
            var bbudget = form["p-result[]"].Split(',');
            var blist = new List<SurveyBudget>();
            for (int i = 0; i < byear.Length; i++)
            {
                if (byear[i] != "" && boffice[i] != "" && bbudget[i] != "")
                {
                    blist.Add(new SurveyBudget
                    {
                        Budget = bbudget[i],
                        Office = byear[i],
                        Year = byear[i]
                    });
                }
            }
            project.BudgetDep = JsonConvert.SerializeObject(blist);

            var pyear = form["p-year[]"].Split(',');
            var pplan = form["p-plan[]"].Split(',');
            var presult = form["p-result[]"].Split(',');
            var pbenefit= form["p-benefit[]"].Split(',');
            var plist = new List<SurveyProject>();
            for (int i = 0; i < pyear.Length; i++)
            {
                if(pyear[i] != "" && pplan[i] != "" && presult[i] != "" && pbenefit[i] != "")
                {
                    plist.Add(new SurveyProject
                    {
                        Benefit = pbenefit[i],
                        Plan = pplan[i],
                        Result = presult[i],
                        Year = pyear[i]
                    });
                }
            }
            project.Project = JsonConvert.SerializeObject(plist);

            var senv = form["s-env[]"].Split(',');
            var ssocial = form["s-social[]"].Split(',');
            var slife = form["s-life[]"].Split(',');
            var seco = form["s-eco[]"].Split(',');
            var slist = new List<SurveySuccess>();
            for (int i = 0; i < senv.Length; i++)
            {
                if (senv[i] != "" && ssocial[i] != "" && slife[i] != "" && seco[i] != "")
                {
                    slist.Add(new SurveySuccess
                    {
                        Economy = seco[i],
                        Environment = senv[i],
                        QualityOfLife = slife[i],
                        Social = ssocial[i]
                    });
                }
            }
            project.Success = JsonConvert.SerializeObject(slist);
            project.UpdateDate = DateTime.Now;
            DB.Save(project);
            DB.SubmitChanges();
            return Redirect("/AllProject/Index");
        }

        public ActionResult TrackDashboard()
        {
            var year = DateTime.Now.Year + 543;
            year.FiscalDate(out var start, out var end);

            var data = DB.Table.Tracks.Where(w => w.Year == year).ToList();
            return View();
        }

        public ActionResult Track()
        {
            var office = UserEngine.RoleOffice(Module.TrackYear);
            var province = UserEngine.RoleProvince(Module.TrackYear);

            var projects = DB.Table.AllProjects.Where(w => !w.IsDelete).ToList().AsEnumerable();
            if (office != null)
            {
                projects = projects.Where(w => w.ReportOfficetID.HasValue && office.Contains(w.ReportOfficetID.Value));
            }
            if (province != null)
            {
                projects = projects.Where(w => w.ProvinceID.HasValue && province.Contains(w.ProvinceID.Value));
            }
            projects = projects.ToList();

            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Project = projects.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Track>();

            

            if (office != null)
            {
                query = query.And(w => w.AllProject.ReportOfficetID.HasValue && office.Contains(w.AllProject.ReportOfficetID.Value));
            }
            if (province != null)
            {
                query = query.And(w => w.AllProject.ProvinceID.HasValue && province.Contains(w.AllProject.ProvinceID.Value));
            }

            var data = DB.Table.Tracks.Where(query);
            ViewBag.PageTotal = data.Count();
            var result = data.Select(s=> new
            {
               s.ID,
               s.Year,
               Project = s.AllProject.Name,
               Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
               Office = s.AllProject.ReportOfficetID.HasValue ? s.AllProject.Office.Name : "",
               IsProblem = s.Problem != null,
               s.UpdateDate
            }).OrderByDescending(o=>o.UpdateDate).Take(pageSize).ToExpando();
            return View(result);
        }

        [HttpPost]
        public ActionResult Track(FormCollection form)
        {
            var office = UserEngine.RoleOffice(Module.TrackYear);
            var province = UserEngine.RoleProvince(Module.TrackYear);

            var projects = DB.Table.AllProjects.Where(w=>!w.IsDelete).ToList().AsEnumerable();
            if (office != null)
            {
                projects = projects.Where(w => w.ReportOfficetID.HasValue && office.Contains(w.ReportOfficetID.Value));
            }
            if (province != null)
            {
                projects = projects.Where(w => w.ProvinceID.HasValue && province.Contains(w.ProvinceID.Value));
            }
            projects = projects.ToList();

            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Project = projects.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            int page = form["Page"] == "" ? 1 : form["Page"].ToInt();
            ViewBag.PageIndex = page;

            var query = LinqQuery.ConditionTrue<Track>();

            if (office != null)
            {
                query = query.And(w => w.AllProject.ReportOfficetID.HasValue && office.Contains(w.AllProject.ReportOfficetID.Value));
            }

            if (province != null)
            {
                query = query.And(w => w.AllProject.ProvinceID.HasValue && province.Contains(w.AllProject.ProvinceID.Value));
            }

            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                query = query.And(s => s.AllProject.Name.Contains(name));
                ViewBag.FName = name;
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

            if (!string.IsNullOrEmpty(form["FProject"]))
            {
                query = query.And(s => s.ProjectID== form["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.AllProject.ProvinceID == form["FProvince"].ToInt());
                if (!string.IsNullOrEmpty(form["FRegion"]))
                {
                    ViewBag.Province = DB.Table.Provinces.Where(w=>w.RegionID == form["FRegion"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }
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
            ViewBag.PageTotal = DB.Table.Tracks.Where(query).Count();
            var result = DB.Table.Tracks.Where(query).Skip((page - 1) * pageSize).Take(pageSize).Select(s => new
            {
                s.ID,
                s.Year,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Office = s.AllProject.ReportOfficetID.HasValue ? s.AllProject.Office.Name : "",
                IsProblem = s.Problem != null,
                s.UpdateDate
            }).OrderByDescending(o => o.UpdateDate).ToExpando();
            return View(result);
        }

        public ActionResult TrackAll()
        {
             var projects = DB.Table.AllProjects.Where(w => !w.IsDelete).ToList();
           
            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Project = projects.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var query = LinqQuery.ConditionTrue<Track>();

            var data = DB.Table.Tracks.Where(query);
            ViewBag.PageTotal = data.Count();
            var result = data.Select(s => new
            {
                s.ID,
                s.Year,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Office = s.AllProject.ReportOfficetID.HasValue ? s.AllProject.Office.Name : "",
                IsProblem = s.Problem != null,
                s.UpdateDate
            }).OrderByDescending(o => o.UpdateDate).Take(pageSize).ToExpando();
            return View(result);
        }

        [HttpPost]
        public ActionResult TrackAll(FormCollection form)
        {

            var projects = DB.Table.AllProjects.Where(w => !w.IsDelete).ToList();
            projects = projects.ToList();

            ViewBag.StartYear = Utility.CreateYearList();
            ViewBag.EndYear = Utility.CreateYearList();
            ViewBag.Project = projects.ToSelectList(v => v.ID, t => t.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            int page = form["Page"] == "" ? 1 : form["Page"].ToInt();
            ViewBag.PageIndex = page;

            var query = LinqQuery.ConditionTrue<Track>();

           
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                var name = form["FName"].Trim();
                query = query.And(s => s.AllProject.Name.Contains(name));
                ViewBag.FName = name;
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

            if (!string.IsNullOrEmpty(form["FProject"]))
            {
                query = query.And(s => s.ProjectID == form["FProject"].ToInt());
                (ViewBag.Project as List<SelectListItem>).Select(form["FProject"]);
            }

            if (!string.IsNullOrEmpty(form["FProvince"]))
            {
                query = query.And(s => s.AllProject.ProvinceID == form["FProvince"].ToInt());
                if (!string.IsNullOrEmpty(form["FRegion"]))
                {
                    ViewBag.Province = DB.Table.Provinces.Where(w => w.RegionID == form["FRegion"].ToInt()).ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
                }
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
            ViewBag.PageTotal = DB.Table.Tracks.Where(query).Count();
            var result = DB.Table.Tracks.Where(query).Skip((page - 1) * pageSize).Take(pageSize).Select(s => new
            {
                s.ID,
                s.Year,
                Project = s.AllProject.Name,
                Province = s.AllProject.ProvinceID.HasValue ? s.AllProject.Province.Name : "",
                Office = s.AllProject.ReportOfficetID.HasValue ? s.AllProject.Office.Name : "",
                IsProblem = s.Problem != null,
                s.UpdateDate
            }).OrderByDescending(o => o.UpdateDate).ToExpando();
            return View(result);
        }

        public ActionResult TrackDelete(int id)
        {
            DB.Delete<Track>(id);
            return Redirect("/AllProject/Track");
        }

        public ActionResult TrackSave(int? id)
        {
            var query = LinqQuery.ConditionTrue<AllProject>();

            var office = UserEngine.RoleOffice(Module.TrackYear);
            var province = UserEngine.RoleProvince(Module.TrackYear);

            query = query.And(w => !w.IsDelete);
            if(office != null)
            {
                query = query.And(w => w.ReportOfficetID.HasValue && office.Contains(w.ReportOfficetID.Value));
            }
            if(province != null)
            {
                query = query.And(w => w.ProvinceID.HasValue && province.Contains(w.ProvinceID.Value));
            }

            ViewBag.Project = DB.Table.AllProjects.Where(query).Select(s => new { s.ID, s.Name, Royal = s.Royalty.Name, Type = s.ProjectType.Name, Source = s.Source.Name, Province = s.Province != null ? s.Province.Name : "", s.Amphur, s.Tumbon, s.Code4810}).ToExpando();
            if (id.HasValue)
            {
                var result = DB.Table.Tracks.FirstOrDefault(f => f.ID == id.Value);
                return View(result);
            }
            else
            {
                ViewBag.Year = DateTime.Now.Year + 543;
            }
            
            return View();
        }

        [HttpPost]
        public ActionResult TrackSave(Track obj)
        {
            var ticks = DateTime.Now.Ticks;

            var file = Request.Files["image"];
            if (file.ContentLength > 0)
            {
                ticks++;
                var upload = ticks + Path.GetExtension(file.FileName);
                var url = "/Content/uploads/track/" + upload;
                var path = Path.Combine(Server.MapPath("~" + url));
                file.SaveAs(path);

                if (obj.Image != null)
                {
                    var oldPath = Server.MapPath(obj.Image);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                obj.Image = url;
            }

            file = Request.Files["problem"];
            if (file != null && file.ContentLength > 0)
            {
                ticks++;
                var upload = ticks + Path.GetExtension(file.FileName);
                var url = "/Content/uploads/track/" + upload;
                var path = Path.Combine(Server.MapPath("~" + url));
                file.SaveAs(path);

                if (obj.ImageProblem != null)
                {
                    var oldPath = Server.MapPath(obj.ImageProblem);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                obj.ImageProblem = url;
            }

            
            for (int i = 0; i < Request.Files.Count; i++)
            {
                file = Request.Files[i];
                if (file.ContentLength > 0 && (Request.Files.AllKeys[i] == "files-upload" || Request.Files.AllKeys[i] == "images-upload"))
                {
                    ticks++;
                    var upload = ticks + Path.GetExtension(file.FileName);
                    var url = "/Content/uploads/track/" + upload;
                    var path = Path.Combine(Server.MapPath("~" + url));
                    file.SaveAs(path);
                    if (Request.Files.AllKeys[i] == "files-upload")
                    {
                        obj.Files += "," + url;
                    }
                    else if (Request.Files.AllKeys[i] == "images-upload")
                    {
                        obj.Images += "," + url;
                    }

                }
                
            }
            
            if(obj.UpdateDate == DateTime.MinValue)
            {

            }
            DB.Save(obj);
            //if (obj.YearEnd.HasValue)
            //{
            //    var projetc = DB.Table.AllProjects.Where(w => w.ID == obj.ProjectID).FirstOrDefault();
            //    if (projetc != null)
            //    {
            //        projetc.YearEnd = obj.YearEnd;
            //    }
            //}
            
            DB.SubmitChanges();
            return Redirect("/AllProject/Track");
        }

        public ActionResult TrackDeleteFile(int id, string url, string type)
        {
            var result = DB.Table.Tracks.Where(w => w.ID == id).FirstOrDefault();
            if (result != null && (!string.IsNullOrEmpty(result.Files) || !string.IsNullOrEmpty(result.Images)))
            {
                if (type == "file")
                {
                    result.Files = result.Files.Replace("," + url, "");
                }
                else
                {
                    result.Images = result.Images.Replace("," + url, "");
                }
                var path = Path.Combine(Server.MapPath(url));
                System.IO.File.Delete(path);
            }
            DB.SubmitChanges();
            return Redirect($"/AllProject/TrackSave/{id}");
        }

        public static List<SelectListItem> State()
        {
            return new List<SelectListItem>
            {
                new SelectListItem{ Text="ทั้งหมด",Value=""},
                new SelectListItem{ Text="ข้อมูลไม่สมบูรณ์",Value="0"},
                new SelectListItem{ Text="ปรับปรุงเบื้องต้น",Value="1"},
                new SelectListItem{ Text="ข้อมูลสมบูรณ์",Value="2"},
                new SelectListItem{ Text="ข้อมูลสมบูรณ์พร้อมรูป",Value="3"},
            };
        }
    }
}