using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace eProject
{
    public class AuthorizeFilter : AuthorizeAttribute
    {
        string user = string.Empty;
        public AuthorizeFilter(string user)
        {
            this.user = user;
        }

        public AuthorizeFilter()
        {
        }

        public override void OnAuthorization(AuthorizationContext Context)
        {
			//UserEngine.Login("admin", "adminrdpb");
            
            if(System.Configuration.ConfigurationManager.AppSettings["Project"] == "cdb" && (Context.HttpContext.Request.RawUrl.ToLower().Contains("home/index")))
			{

                return;
            }
			


			if (user != string.Empty && UserEngine.UserName != user)
            {
                Context.HttpContext.Response.Redirect("/");
            }

            //if (user != string.Empty && !UserEngine.Admin)
            //{
            //    Context.HttpContext.Response.Redirect("/");

            //}

            
            if (!UserEngine.Authentication)
            {
                if (Context.HttpContext.Request.RawUrl != "/" 
                    && Context.HttpContext.Request.RawUrl != "/benefit" 
                    && !Context.HttpContext.Request.RawUrl.StartsWith("/Dashboard") 
                    && !Context.HttpContext.Request.RawUrl.ToLower().Contains("/api/")
                    && !Context.HttpContext.Request.RawUrl.ToLower().Contains("/allproject/factsheetpdpa")
                    && !Context.HttpContext.Request.RawUrl.ToLower().Contains("/allproject/trackall")
                    && !Context.HttpContext.Request.RawUrl.ToLower().Contains("/project/province/")
                )
                {
                    Context.HttpContext.Response.Redirect("/");
                }

            }


        }
    }
}