using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DevExpress.Xpo.DB.Helpers;
using eProject.Models;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using static DevExpress.XtraPrinting.Native.PageSizeInfo;

namespace eProject.Controllers
{
    public class PetitionController : Controller
    {
        // GET: Petition
        static int PageSize = Utility.AppSettings["PageSize"].ToInt();
        public ActionResult Index()
        {
            var result = DB.Table.Petitions.OrderByDescending(o=>o.ID).Take(PageSize).ToList();
            ViewBag.Royal = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            this.CreatePageData(DB.Table.Petitions.Count());
            return View(result);
        }

        [HttpPost]
        public ActionResult Index(FormCollection form)
        {
            int page = form["Page"] == "" ? 1 : form["Page"].ToInt();

            ViewBag.Royal = DB.Table.Royalties.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Region = DB.Table.Regions.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(c => c.ID, c => c.Name, "ทั้งหมด");

            var filter = LinqQuery.ConditionTrue<Petition>();

            form["FName"] = form["FName"].Trim();
            if (!string.IsNullOrEmpty(form["FName"]))
            {
                filter = filter.And(s => s.Detail.Contains(form["FName"]) || s.Subject.Contains(form["FName"]));
                ViewBag.FName = form["FName"];
            }

            if (!string.IsNullOrEmpty(form["FRoyal"]))
            {
                filter = filter.And(s => s.RoyalID == form["FRoyal"].ToInt());
                (ViewBag.Royal as List<SelectListItem>).Select(form["FRoyal"]);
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
            var query = DB.Table.Petitions.Where(filter).OrderByDescending(o => o.ID);
            var result = query.Skip((page - 1) * PageSize).Take(PageSize).ToList();
            this.CreatePageData(query.Count(), page);
            return View(result);
        }

        public ActionResult Add(int? id)
        {
            var result = DB.Table.Petitions.Where(w => w.ID == id).FirstOrDefault();
            ViewBag.Royal = DB.Table.Royalties.ToSelectList(v => v.ID, t => t.Name, "");
            ViewBag.Type = DB.Table.ProjectTypes.ToSelectList(v => v.ID, t => t.Name, "");
            ViewBag.Province = DB.Table.Provinces.ToSelectList(v => v.ID, t => t.Name, "");
            return View(result);
        }

        [HttpPost]
        public ActionResult Add(Petition petition)
        {
            var addMode = petition.ID == 0 ? true : false;
            petition.Year = (petition.RoyalBookDate.Month > 9 ? petition.RoyalBookDate.Year + 1 : petition.Year) + 543;
            petition.Person = petition.Person ?? "";
            if (addMode)
            {
                petition.LastStep = 1;
            }
            DB.Save(petition);
            DB.SubmitChanges();

            if (addMode)
            {
                var step1 = new PetitionStep
                {
                    PetitionID = petition.ID,
                    Step = 1,
                    BookNumber = petition.RoyalBookNumber,
                    Date = petition.RoyalBookDate
                };
                DB.Save(step1);

                var step2 = new PetitionStep
                {
                    PetitionID = petition.ID,
                    Step = 2,
                };
                DB.Save(step2);

                var step3 = new PetitionStep
                {
                    PetitionID = petition.ID,
                    Step = 3,
                };
                DB.Save(step3);

                var step4 = new PetitionStep
                {
                    PetitionID = petition.ID,
                    Step = 4,
                };
                DB.Save(step4);

                var step5 = new PetitionStep
                {
                    PetitionID = petition.ID,
                    Step = 5,
                };
                DB.Save(step5);

                DB.SubmitChanges();
            }

            return Redirect($"/Petition/Save/{petition.ID}");
        }

        public ActionResult Save(int id)
        {
            ViewBag.Office = DB.Table.Offices.ToSelectList(v => v.ID, t => t.Name, "");
            ViewBag.BudgetType = new List<SelectListItem> {
                new SelectListItem { Text = "", Value = "", },
                new SelectListItem { Text = "งบ กปร.", Value = "1", },
                new SelectListItem { Text = "งบปกติ", Value = "2", },
                new SelectListItem { Text = "งบ สถ.", Value = "3", },
            };
            var petition = DB.Table.Petitions.Where(w => w.ID == id).FirstOrDefault();
            if(petition != null)
            {
                var path = Server.MapPath($"/Content/uploads/petition/{id}/");
                Directory.CreateDirectory(path + "เอกสาร");
                Directory.CreateDirectory(path + "รายงาน");
                Directory.CreateDirectory(path + "รูปภาพ");

                //path = Server.MapPath($"/Content/uploads/petition/{id}/g6/");
                //Directory.CreateDirectory(path + "เอกสาร");
                //Directory.CreateDirectory(path + "รายงาน");
                //Directory.CreateDirectory(path + "รูปภาพ");
                ViewBag.ElfinderHashG1 = HttpServerUtility.UrlTokenEncode(System.Text.UTF8Encoding.UTF8.GetBytes($"\\petition\\{id}"));
                //ViewBag.ElfinderHashG6 = HttpServerUtility.UrlTokenEncode(System.Text.UTF8Encoding.UTF8.GetBytes($"\\petition\\{id}\\g6"));
            }

            var step = petition.PetitionSteps.ToList();
            var count = step.Count;
            for (int i = count; i < 5; i++)
            {
                if (i == 0)
                {
                    var step1 = new PetitionStep
                    {
                        PetitionID = petition.ID,
                        Step = 1,
                        BookNumber = petition.RoyalBookNumber,
                        Date = petition.RoyalBookDate
                    };
                    DB.Save(step1);
                }
                else if (i == 1)
                {
                    var step2 = new PetitionStep
                    {
                        PetitionID = petition.ID,
                        Step = 2,
                    };
                    DB.Save(step2);
                }
                else if (i == 2)
                {
                    var step3 = new PetitionStep
                    {
                        PetitionID = petition.ID,
                        Step = 3,
                    };
                    DB.Save(step3);
                }
                else if (i == 3)
                {
                    var step4 = new PetitionStep
                    {
                        PetitionID = petition.ID,
                        Step = 4,
                    };
                    DB.Save(step4);
                }
                else if (i == 4)
                {
                    var step5 = new PetitionStep
                    {
                        PetitionID = petition.ID,
                        Step = 5,
                    };
                    DB.Save(step5);
                }
            }

            if(count < 5)
            {
                DB.SubmitChanges();
                return Redirect($"/Petition/Save/{petition.ID}");
            }



            var group11 = step.Where(w => w.Step >= 11 && w.Step <= 14).ToList();
            count = group11.Count;
            if(count > 0)
            {
                for (int i = count; i < 4; i++)
                {
                    if (i == 1)
                    {
                        var step12 = new PetitionStep
                        {
                            PetitionID = petition.ID,
                            Step = 12,
                        };
                        DB.Save(step12);

                    }
                    else if (i == 2)
                    {
                        var step13 = new PetitionStep
                        {
                            PetitionID = petition.ID,
                            Step = 13,
                        };
                        DB.Save(step13);

                    }
                    else if (i == 3)
                    {
                        var step14 = new PetitionStep
                        {
                            PetitionID = petition.ID,
                            Step = 14,
                        };
                        DB.Save(step14);
                        
                    }
                   
                }

                if (count < 4)
                {
                    DB.SubmitChanges();
                    return Redirect($"/Petition/Save/{petition.ID}");
                }
            }
            


            return View(petition);
        }

        [HttpPost]
        public ActionResult SaveG1(FormCollection form)
        {
            var step = new PetitionStep
            {
                ID = form["ID"].ToInt(),
                PetitionID = form["PetitionID"].ToInt(),
                Step = form["Step"].ToInt(),
                Date = form["Date"].ToDate(),
                Person = form["Person"],
                Comment = form["Comment"],
                Data = form["Data"],
                Group = form["Group"].ToIntOrNull(),
                BookNumber = form["BookNumber"],
            };

            if(step.Step == 7 || step.Step == 11)
            {
                var data = DB.Table.PetitionSteps.Where(w => w.PetitionID == step.PetitionID).ToList();
                var hasDate = data.Where(w => w.RefDate.HasValue).Any();
                if (!hasDate)
                {
                    step.RefDate = data.Where(w => w.Step == 6).Max(m => m.Date);
                }
            }

            DB.Save(step);
            DB.SubmitChanges();

            LastStep(step.PetitionID);

            return Redirect($"/Petition/Save/{step.PetitionID}");

        }

        [HttpPost]
        public ActionResult SaveG6(PetitionStep6 data)
        {
            var form = Request.Form;
            var step = new PetitionStep
            {
                ID = form["ID"].ToInt(),
                OfficeID = data.OfficeId,
                PetitionID = form["PetitionID"].ToInt(),
                Step = 6,
                Date = data.OficialDate,
                Comment = form["Comment"],
                BookNumber = form["BookNumber"],
                Data = Newtonsoft.Json.JsonConvert.SerializeObject(data)
            };

            DB.Save(step);
            DB.SubmitChanges();

            LastStep(step.PetitionID);

            return Redirect($"/Petition/Save/{step.PetitionID}");

        }

        [HttpPost]
        public ActionResult SaveG61(FormCollection form)
        {
            var step = new PetitionStep
            {
                ID = form["ID"].ToInt(),
                Person = form["Person"],
                PetitionID = form["PetitionID"].ToInt(),
                Step = 6,
                Date = form["Date"].ToDate(),
                Data = form["Data"],
                Comment = form["Comment"]
            };

            DB.Save(step);
            DB.SubmitChanges();

            LastStep(step.PetitionID);

            return Redirect($"/Petition/Save/{step.PetitionID}");

        }


        public ActionResult SaveG7(int id)
        {
            var group = DB.Table.PetitionSteps.Where(w => w.PetitionID == id && w.Step == 7).Count() + 1;
            var step7 = new PetitionStep
            {
                PetitionID = id,
                Step = 7,
                Group = group
            };

            DB.Save(step7);

            var step8 = new PetitionStep
            {
                PetitionID = id,
                Step = 8,
                Group = group
            };

            DB.Save(step8);

            var step9 = new PetitionStep
            {
                PetitionID = id,
                Step = 9,
                Group = group
            };

            DB.Save(step9);

            var step10 = new PetitionStep
            {
                PetitionID = id,
                Step = 10,
                Group = group
            };

            DB.Save(step10);


            DB.SubmitChanges();

            LastStep(id);

            return Redirect($"/Petition/Save/{id}");
        }

        public ActionResult SaveG11(int id)
        {
            var step11 = new PetitionStep
            {
                PetitionID = id,
                Step = 11,
            };

            DB.Save(step11);

            var step12 = new PetitionStep
            {
                PetitionID = id,
                Step = 12,
            };

            DB.Save(step12);

            var step13 = new PetitionStep
            {
                PetitionID = id,
                Step = 13,
            };

            DB.Save(step13);

            var step14 = new PetitionStep
            {
                PetitionID = id,
                Step = 14,
            };

            DB.Save(step14);


            DB.SubmitChanges();

            LastStep(id);

            return Redirect($"/Petition/Save/{id}");
        }

        public ActionResult SaveProject(PetitionProject project)
        {
            project.Budget = Request.Form["Budget"];
            DB.Save(project);
            DB.SubmitChanges();

            LastStep(project.PetitionID);
            return Redirect($"/Petition/Save/{project.PetitionID}");
        }

        private void LastStep(int id)
        {
            var result = DB.Table.Petitions.Where(w => w.ID == id).FirstOrDefault();
            if(result != null)
            {
                var hasProject = DB.Table.PetitionProjects.Where(w => w.PetitionID == id).Any();
                if (hasProject)
                {
                    result.LastStep = 15;
                }
                else
                {
                    var last = DB.Table.PetitionSteps.Where(w => w.PetitionID == id && w.Date.HasValue).Max(m => m.Step);
                    if (last != 0)
                    {
                        result.LastStep = last;
                    }
                }
                DB.SubmitChanges();

            }
        }
    }
}