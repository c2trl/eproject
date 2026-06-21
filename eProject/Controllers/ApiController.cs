using eProject.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static DevExpress.Xpo.Helpers.AssociatedCollectionCriteriaHelper;
using static DevExpress.XtraPrinting.Native.PageSizeInfo;

namespace eProject.Controllers
{
    public class ApiController : Controller
    {
        public ActionResult Project()
        {
            var data = HttpContext.Cache.GetOrSet("api_project", ()=>
            {
                var result = DB.Table.AllProjects.ToList().Where(w => !w.IsDelete).Select(s => new
                {
                    id = s.ID,
                    name = s.Name,
                    royal = s.Royalty.Name,
                    source = s.Source.Name,
                    type = s.ProjectType.Name,
                    location = s.Location,
                    province = s.Province.Name,
                    amphur = s.Amphur,
                    tumbon = s.Tumbon,
                    latitude = s.Latitude,
                    longitude = s.Longitude,
                    detail = s.Detail,
                    initiative = s.Idea,
                    benefit = s.Benefit,
                    agency = s.AllProjectOffices != null ? s.AllProjectOffices.Select(o => o.Office.Name) : new List<string>(),
                    agencyReport = s.ReportOfficetID.HasValue ? s.Office.Name : null,
                    year = s.YearStart

                }).ToList();

                var json = Json(result, JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = int.MaxValue;
                return json;
            }, CacheMode.Expire,60);
            
            return data;
        }
    }
}