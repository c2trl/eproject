using eProject.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace eProject
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);


            //ImportTrack2024();

            //PettitionYear();
            //Pettition();
            //ImportTrack();
            //var office = new HashSet<int> { 91 };
            //var id = office.First();
            //var all = DB.Table.AllProjects.Where(w => w.ReportOfficetID == null && w.AllProjectOffices.Count > 0).ToList();
            //var count = 0;
            //foreach (var item in all)
            //{
            //    count++;
            //    item.ReportOfficetID = item.AllProjectOffices[0].OfficeID;
            //}
            //DB.SubmitChanges();
            //var file = new FileInfo(Server.MapPath("~") + "\\ตชด.xlsx");
            //var projects = DB.Table.AllProjects.ToList();
            //var count = 0;
            //var miss = new List<string>();
            //using (var excelPackage = new ExcelPackage(file))
            //{
            //    var sheet = excelPackage.Workbook.Worksheets.First();
            //    var cells = sheet.Cells;

            //    for (int i = 2; i < 1000; i++)
            //    {
            //        if(cells["A"+i].Value == null)
            //        {
            //            break;
            //        }

            //        var name = cells["B" + i].Value as string;
            //        var obj = projects.Where(w => w.Name.Trim() == name.Trim()).FirstOrDefault();
            //        if(obj != null)
            //        {
            //            obj.ReportOfficetID = 310;
            //            count++;
            //        }
            //        else
            //        {
            //            miss.Add(name);
            //        }

            //    }

            //    DB.SubmitChanges();
            //}
            //var id2565 = DB.Table.Tracks.Where(w => w.Year == 2565).Select(s=>s.ProjectID).ToList();
            //var tracks = DB.Table.Tracks.Where(w => w.Year == 2564 && !id2565.Contains(w.ProjectID)).OrderByDescending(o=>o.UpdateDate).OrderByDescending(o => o.ProjectID).ToList();
            //var hasTrack = new HashSet<int>();
            //foreach (var item in tracks)
            //{
            //    if (!hasTrack.Contains(item.ProjectID))
            //    {
            //        DB.Table.Tracks.InsertOnSubmit(new Track
            //        {
            //            Benefit = item.Benefit,
            //            BenefitAbstract = item.BenefitAbstract,
            //            BenefitAreaRainy = item.BenefitAreaRainy,
            //            BenefitAreaSummer = item.BenefitAreaSummer,
            //            BenefitCitizen = item.BenefitCitizen,
            //            BenefitHouseHold = item.BenefitHouseHold,
            //            BenefitVillage = item.BenefitVillage,
            //            Capacity = item.Capacity,
            //            Files = item.Files,
            //            Image = item.Image,
            //            ImageProblem = item.ImageProblem,
            //            Images = item.Images,
            //            OfficeID = item.OfficeID,
            //            Office = item.Office,
            //            Phone = item.Phone,
            //            Position = item.Position,
            //            Problem = item.Problem,
            //            ProjectID = item.ProjectID,
            //            Report = item.Report,
            //            UpdateDate = WorkingDate(),
            //            Year = 2565,
            //            YearEnd = item.YearEnd
            //        });
            //        hasTrack.Add(item.ProjectID);
            //    }

            //}

            //DB.SubmitChanges();
        }

        private void Pettition()
        {
			if (DB.Table.Petitions.Any())
			{
                return;
			}


            var proince = DB.Table.Provinces.ToDictionary(k => k.Name, v => v.ID);
            var office = DB.Table.Offices.ToList();
            var db = new ePetitionDataContext();
            var attach = db.Attachments.ToList();
            var root = Server.MapPath($"/Content/uploads/petition/");


            foreach (var item in db.Petitions)
            {
                var pettition = new Petition();
                pettition.Address = item.Address;
                pettition.Detail = item.Detail;
                pettition.IsFinish = item.IsFinish;
                pettition.Requester = item.Requester;
                pettition.RoyalBookNumber = item.AtNumber;
                pettition.RoyalBookDate = item.PetitionDate;
                pettition.Year = item.FiscalYear;
                pettition.RoyalID = 1;
                pettition.Subject = item.Subject;
                pettition.TypeID = item.CategoryID;
                if (proince.TryGetValue(item.Province.ProvinceName.Trim(), out var id))
                {
                    pettition.ProvinceID = id;
                }
                else
                {
                    pettition.ProvinceID = 81;
                }

                pettition.Person = "";

                DB.Save(pettition);
                DB.SubmitChanges();

                var path = Server.MapPath($"/Content/uploads/petition/{pettition.ID}/");
                if (!Directory.Exists(path))
                {

                    Directory.CreateDirectory(path + "เอกสาร");
                    Directory.CreateDirectory(path + "รายงาน");
                    Directory.CreateDirectory(path + "รูปภาพ");
                }

                var steps = item.PetitionSteps.ToList();

                var isStep3 = false;
                var isStep10 = false;
                var refDate = DateTime.Now;

                foreach (var s in steps)
                {
                    int index = 0;
                    foreach (var a in attach.Where(w => w.PetitionStepID == s.PetitionStepID))
                    {
                        var stepPath = Path.Combine(path, "step_" + s.StepID.ToString());
                        if (!Directory.Exists(stepPath))
                        {
                            Directory.CreateDirectory(stepPath);
                        }

                        var source = "D:\\PT\\Upload\\" + a.FileName;
                        if (System.IO.File.Exists(source))
                        {
                            var dst = stepPath + "\\" + string.Join("_", a.Description.Split(Path.GetInvalidFileNameChars())) + a.FileType;

                            if (System.IO.File.Exists(dst))
                            {
                                index++;
                                dst = stepPath + "\\" + string.Join("_", a.Description.Split(Path.GetInvalidFileNameChars())) + "_" + index + a.FileType;

                            }

                            System.IO.File.Copy(source, dst, true);
                        }

                    }
                }

                foreach (var s in steps.Where(w => w.StepID < 7 || w.StepID >= 9))
                {
                   
                    int index = 0;
                    foreach (var a in attach.Where(w=>w.PetitionStepID == s.PetitionStepID))
                    {
                        var stepPath = Path.Combine(path, "step_" +s.StepID.ToString());
                        if (!Directory.Exists(stepPath))
                        {
                            Directory.CreateDirectory(stepPath);
                        }

                        var source = "D:\\PT\\Upload\\" + a.FileName;
                        if (System.IO.File.Exists(source))
                        {
                            var dst = stepPath + "\\" + string.Join("_", a.Description.Split(Path.GetInvalidFileNameChars()))  + a.FileType;

                            if (System.IO.File.Exists(dst))
                            {
                                index++;
                                dst = stepPath + "\\" + string.Join("_", a.Description.Split(Path.GetInvalidFileNameChars())) + "_" + index + a.FileType;

                            }
                            
                            System.IO.File.Copy(source, dst, true);
                        }
                     
                    }

                    if (s.StepID == 3 && isStep3)
                    {
                        continue;
                    }
                    else if (s.StepID == 10 && isStep10)
                    {
                        continue;
                    }

                    var step = new PetitionStep();
                    pettition.PetitionSteps.Add(step);

                    step.Step = s.StepID;
                    step.Date = s.FinishDate;
                    step.Comment = s.Remark;
                    step.Person = s.ExecutiveName;

                    if (s.StepID == 3)
                    {
                        isStep3 = true;
                    }
                    else if (s.StepID == 5)
                    {
                        step.BookNumber = s.Group1_OutNumber;
                    }
                    else if (s.StepID == 6)
                    {
                        refDate = step.Date.Value;
                        step.Data = "1";
                    }
                    else if (s.StepID == 9)
                    {
                        step.Step = 11;
                        step.Date = refDate;
                    }
                    else if (s.StepID == 10)
                    {
                        isStep10 = true;
                        step.Step = 12;
                        step.Date = refDate;
                    }
                    else if (s.StepID == 11)
                    {
                        step.BookNumber = s.Group2_OutNumber;
                        step.Step = 13;
                        step.Date = refDate;
                    }
                    else if (s.StepID == 12)
                    {
                        step.Step = 14;
                        step.Date = refDate;

                    }
                }

                foreach (var s in steps.Where(w => w.StepID == 7))
                {
                    var step = new PetitionStep();
                    pettition.PetitionSteps.Add(step);
                    step.Step = 6;
                    step.Date = s.FinishDate;
                    var o = office.Where(w => w.Name == s.ExecutiveName).FirstOrDefault();
                    if (o != null)
                    {
                        step.OfficeID = o.ID;
                    }
                    else
                    {
                        step.OfficeID = 25;
                    }

                    var d1 = step.Date.Value.Year + step.Date.Value.ToString("-MM-ddT00:00:00");
                    var step8 = steps.Where(w => w.StepID == 8 && w.ExternalAgency == s.ExternalAgency).FirstOrDefault();
                    if (step8 != null)
                    {
                        var d2 = step8.FinishDate.Year + step8.FinishDate.ToString("-MM-ddT00:00:00");
                        step.Data = $@"{{""OfficeId"":{step.OfficeID},""OficialDate"":""{d1}"",""ArchiveDate"":""{d1}"",""AreaDate"":""{d2}""}}";
                    }
                    else
                    {
                        step.Data = $@"{{""OfficeId"":{step.OfficeID},""OficialDate"":""{d1}"",""ArchiveDate"":""{d1}"",""AreaDate"":""{d1}""}}";
                    }

                }

                DB.SubmitChanges();
            }



        }

        private void ImportTrack()
        {
            var file = new FileInfo(Server.MapPath("~") + "\\track.xlsx");
            using (var excelPackage = new ExcelPackage(file))
            {
                var sheet = excelPackage.Workbook.Worksheets.First();
                var cells = sheet.Cells;
                var data = new List<Track>();

                for (int i = 2; i < 1500; i++)
                {
                    if (cells["A" + i].Value == null)
                    {
                        break;
                    }

                    var track = new Track();
                    track.ProjectID = cells["C" + i].Value.ToString().ToInt();
                    track.Year = 2565;
                    track.Report = cells["G" + i].Value.ToString();
                    track.Phone = cells["H" + i].Value != null ? cells["H" + i].Value.ToString() : "";
                    track.Position = cells["I" + i].Value != null  ? cells["I" + i].Value.ToString() : "";
                    track.Office = cells["J" + i].Value != null ? cells["J" + i].Value.ToString() : "";
                    track.Benefit = cells["K" + i].Value != null ? cells["K" + i].Value.ToString() : "";
                    track.BenefitAbstract = "";
                    track.BenefitAreaSummer = cells["M" + i].Value != null ? cells["M" + i].Value.ToString().ToIntOrNull() : null;
                    track.BenefitAreaRainy = cells["N" + i].Value != null ? cells["N" + i].Value.ToString().ToIntOrNull() : null;
                    track.BenefitVillage = cells["O" + i].Value != null ? cells["O" + i].Value.ToString().ToIntOrNull() : null;
                    track.BenefitHouseHold = cells["P" + i].Value != null ? cells["P" + i].Value.ToString().ToIntOrNull() : null;
                    track.BenefitCitizen = cells["Q" + i].Value != null ? cells["Q" + i].Value.ToString().ToIntOrNull() : null;
                    track.Capacity = cells["R" + i].Value != null ? cells["R" + i].Value.ToString().ToDecimalOrNull() : null;
                    track.Problem = cells["S" + i].Value != null ? cells["S" + i].Value.ToString() : "";
                    track.UpdateDate = DateTime.FromOADate(cells["T" + i].Value.ToString().ToInt());
                    data.Add(track);
                    DB.Table.Tracks.InsertOnSubmit(track);

                    try
                    {
                        DB.SubmitChanges();
                    }
                    catch(Exception ex)
                    {
                        var cc = ex.ToString();
                    }
                       
                    

                }

                DB.SubmitChanges();
            }
        }

        private static DateTime WorkingDate()
        {
            var date = DateTime.Now.Date;
            while (true)
            {
                var rand = new System.Random();
                date = new DateTime(2022, 9, rand.Next(1, 30));
                if(date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    break;
                }
                 
            }
            return date;
        }

        private void PettitionYear()
        {
            var Petitions = DB.Table.Petitions.ToList();



            foreach (var item in Petitions)
            {
                var year = item.RoyalBookDate.Year;
                if(item.RoyalBookDate.Month > 9)
                {
                    item.Year = year + 543 + 1;
                }
                else
                {
                    item.Year = year + 543;
                }

                DB.SubmitChanges();
            }



        }

        private void ImportTrack2024()
        {
            var excel = new FileInfo(Server.MapPath("~") + $"test\\data_{DateTime.Now.ToString("yyyy-MM-dd")}.xlsx");

            
            if (!excel.Exists)
            {
                return;
            }

            var ticks = DateTime.Now.Ticks;

            using (var excelPackage = new ExcelPackage(excel))
            {
                var sheet = excelPackage.Workbook.Worksheets.First();
                var cells = sheet.Cells;
                var data = new List<Track>();

                for (int i = 3; i < 3522; i++)
                {
                    try
                    {
                        if (cells["A" + i].Value == null)
                        {
                            break;
                        }

                        var reporter = cells["U" + i].Value?.ToString();
                        var id = cells["A" + i].Value.ToString().ToInt();

                        if (string.IsNullOrEmpty(reporter))
                        {
                            continue;
                        }

                        var track = new Track();
                        track.Year = 2567;
                        track.Office = cells["V" + i].Value != null ? cells["V" + i].Value.ToString() : "กรมชลประทาน";
                        track.ProjectID = cells["A" + i].Value.ToString().ToInt();
                        track.YearEnd = cells["M" + i].Value?.ToString().ToIntOrNull();
                        track.BenefitAreaRainy = cells["N" + i].Value?.ToString().ToIntOrNull();
                        track.BenefitAreaSummer = cells["O" + i].Value?.ToString().ToIntOrNull();
                        track.BenefitVillage = cells["P" + i].Value?.ToString().ToIntOrNull();
                        track.BenefitHouseHold = cells["Q" + i].Value?.ToString().ToIntOrNull();
                        track.BenefitCitizen = cells["R" + i].Value?.ToString().ToIntOrNull();
                        track.Capacity = cells["S" + i].Value?.ToString().ToDecimalOrNull();
                        track.Benefit = cells["T" + i].Value != null ? cells["T" + i].Value.ToString() : "";
                        track.Report = reporter;
                        track.Position = cells["V" + i].Value != null ? cells["V" + i].Value.ToString() : "";
                        track.Phone = cells["X" + i].Value != null ? cells["X" + i].Value.ToString() : "";
                        track.Problem = cells["Z" + i].Value != null ? cells["Z" + i].Value.ToString() : "";
                        track.UpdateDate = cells["AC" + i].Value != null ? cells["AC" + i].Value.ToString().ToDateOrNow() : DateTime.Now;


                        var picPath = Server.MapPath("~") + $"test\\{id}pic";
                        var firstPic = true;
                        if (Directory.Exists(picPath))
                        {
                            foreach (var file in Directory.EnumerateFiles(picPath))
                            {
                                ticks++;
                                var upload = ticks + Path.GetExtension(file);
                                var url = "/Content/uploads/track/" + upload;
                                var path = Path.Combine(Server.MapPath("~" + url));
                                System.IO.File.Copy(file, path);

                                track.Images += "," + url;

                                if (firstPic)
                                {
                                    firstPic = false;
                                    track.Image = path;
                                }
                            }
                        }

                        var docPath = Server.MapPath("~") + $"test\\{id}doc";
                        if (Directory.Exists(docPath))
                        {
                            foreach (var file in Directory.EnumerateFiles(docPath))
                            {
                                ticks++;
                                var upload = ticks + Path.GetExtension(file);
                                var url = "/Content/uploads/track/" + upload;
                                var path = Path.Combine(Server.MapPath("~" + url));
                                System.IO.File.Copy(file, path, true);

                                track.Files += "," + url;
                            }
                        }



                        //track.UpdateDate = DateTime.Now;
                        data.Add(track);
                        DB.Table.Tracks.InsertOnSubmit(track);


                        DB.SubmitChanges();
                    }
                    catch (Exception ex)
                    {
                        System.IO.File.WriteAllText(Server.MapPath("~") + "test\\error.txt", $"row : {i}\n{ex.ToString()}");
                        continue;
                    }
                }

                DB.SubmitChanges();
            }

            //excel.MoveTo(Server.MapPath("~") + $"test\\data_{DateTime.Now.ToString("yyyy-MM-dd")}.xlsx");

        }
    }
}
