using ElFinder;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace eProject.Controllers
{
    public class ElFinderController : Controller
    {
        //private static FileSystemDriver _driver = ElFinderInit();
        private static Connector _connector = ElFinderInit();

        private const string _volumePrefix = "v";
        private List<Root> _roots;

        public static Connector ElFinderInit()
        {
            DirectoryInfo root = new DirectoryInfo(Path.Combine(HttpRuntime.AppDomainAppPath, "Content\\uploads"));
            DirectoryInfo thumbs = new DirectoryInfo(Path.Combine(HttpRuntime.AppDomainAppPath, "Content"));

            FileSystemDriver driver = new FileSystemDriver();
            driver.AddRoot(new Root(root)
            {
                IsLocked = false,
                IsReadOnly = false,
                IsShowOnly = false,
                ThumbnailsStorage = thumbs,
                ThumbnailsUrl = $"{Utility.SiteUrl}/ElFinder/Thumbs/"
            });

            return new Connector(driver);
        }


        public ActionResult ElFinder()
        {
            ViewBag.RootUrl = "/";
            return View();
        }

       
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return _connector.Process(this.HttpContext.Request);
        }

        public FullPath ParsePath(string target)
        {
            string volumePrefix = null;
            string pathHash = null;
            for (int i = 0; i < target.Length; i++)
            {
                if (target[i] == '_')
                {
                    pathHash = target.Substring(i + 1);
                    volumePrefix = target.Substring(0, i + 1);
                    break;
                }
            }
            Root root = _roots.First(r => r.VolumeId == volumePrefix);
            string path = DecodePath(pathHash);
            string dirUrl = path != root.Directory.Name ? path : string.Empty;
            var dir = new DirectoryInfo(root.Directory.FullName + dirUrl);
            if (dir.Exists)
            {
                return new FullPath(root, dir);
            }
            else
            {
                var file = new FileInfo(root.Directory.FullName + dirUrl);
                return new FullPath(root, file);
            }
        }

        public static string EncodePath(string path)
        {
            return HttpServerUtility.UrlTokenEncode(System.Text.UTF8Encoding.UTF8.GetBytes(path));
        }
        public static string DecodePath(string path)
        {
            return System.Text.UTF8Encoding.UTF8.GetString(HttpServerUtility.UrlTokenDecode(path));
        }

        public ActionResult SelectFile(string target)
        {
            return Json(_connector.GetFileByHash(target).FullName);
        }

        public ActionResult Thumbs(string id)
        {
            return _connector.GetThumbnail(Request, Response, id);
        }
    }
}