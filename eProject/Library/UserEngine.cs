using eProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace eProject
{
    public class UserEngine
    {
        static List<Models.Office>  office;

        static UserEngine()
        {
            office = DB.Table.Offices.ToList();
        }

        public static bool Login(string UserName, string Password)
        {
            var user = DB.Table.Users.Where(t => t.Name == UserName && t.Password == Utility.Md5Hash(Password)).Select(t => new UserSession()
            {
                ID = t.ID,
                UserName = t.Name,
                OfficeID = t.OfficeID,
                ReadOnly = t.ReadOnly,
                Office = new List<int>()
            }).FirstOrDefault();
            if (user != null)
            {
                if (user.OfficeID.HasValue)
                {
                    user.Office.Add(user.OfficeID.Value);
                    SubOffice(user.Office, user.OfficeID.Value);
                }
                HttpContext.Current.Session["User"] = user;
                return true;
            }
            return false;
        }

        public static void Logout()
        {
            HttpContext.Current.Session["User"] = null;
        }

        public static UserSession User
        {
            get
            {
                var user = HttpContext.Current.Session["User"] as UserSession;
                return user;
            }
        }

        public static UserCenterSession UserCenter
        {
            get
            {
                var user = HttpContext.Current.Session["User"] as UserCenterSession;
                return user;
            }
        }

        public static bool Authentication
        {
            get
            {
                return HttpContext.Current.Session["User"] != null ? true : false;
            }
        }

        public static int UserID
        {
            get
            {
                return User != null ? User.ID : 0;
            }
        }

        public static bool ReadOnly
        {
            get
            {
                return User != null ? User.ReadOnly : true;
            }
        }

        public static string UserName
        {
            get
            {
                if (UserCenter != null)
                {
                    return UserCenter.Name;
                }
                else if (User != null)
                {
                    return User.UserName;
                }
                else
                {
                    return "";
                }
            }
        }

        public static List<int> Office
        {
            get
            {
                return User != null ? User.Office : new List<int>();
            }
        }

        public static bool Admin
        {
            get
            {
                return UserCenter != null ? UserCenter.Admin : false;
            }
        }

        public static void SubOffice(List<int> result, int ID)
        {
            foreach (var obj in office)
            {
                if (obj.Parent == ID)
                {
                    result.Add(obj.ID);
                    SubOffice(result, obj.ID);
                }
            }
        }

        public static List<int> ListSubOffice(int ID)
        {
            var result = new List<int>();
            result.Add(ID);
            SubOffice(result, ID);
            return result;
        }

        public static List<UserRoleSession> UserRole()
        {
            if (UserCenter != null)
            {

                return UserCenter.UserRole;
                
            }
            return new List<UserRoleSession>();
        }

        public static bool AddEdit(Module module)
        {
            if(UserCenter != null)
            {
                if (UserCenter.Admin)
                {
                    return true;
                }

                var role = UserCenter.UserRole.Where(w => w.UserModule == module.ToString()).FirstOrDefault();
                if (role != null)
                {
                    return role.AddEdit;
                }
            }
            return false;
        }

        public static bool Delete(Module module)
        {
            if (UserCenter != null)
            {
                if (UserCenter.Admin)
                {
                    return true;
                }

                var role = UserCenter.UserRole.Where(w => w.UserModule == module.ToString()).FirstOrDefault();
                if (role != null)
                {
                    return role.Delete;
                }
            }
            return false;
        }

        public static List<int> RoleOffice(Module module)
        {
            var result = new List<int>();

            if (UserCenter != null)
            {
                if (UserCenter.Admin)
                {
                    return null;
                }

                var role = UserCenter.UserRole.Where(w => w.UserModule == module.ToString()).ToList();
                foreach (var item in role)
                {
                    if (item.Office.Count == 0)
                    {
                        return null;
                    }
                    else
                    {
                        result.AddRange(item.Office);
                    }
                }
            }
            return result;
        }

        public static List<int> RoleProvince(Module module)
        {
            var result = new List<int>();
            if (UserCenter != null)
            {
                if (UserCenter.Admin)
                {
                    return null;
                }

                
                var role = UserCenter.UserRole.Where(w => w.UserModule == module.ToString()).ToList();
                foreach(var item in role)
                {
                    if (item.Province.Contains(int.MaxValue) || item.Province.Count == 0)
                    {
                        return null;
                    }
                    else
                    {
                        result.AddRange(item.Province);
                    }
                }
               
            }
            return result;
        }

    }

    public class UserSession
    {
        public int ID { get; set; }
        public string UserName { get; set; }
        public int? OfficeID { get; set; }
        public bool ReadOnly { get; set; }
        public List<int> Office { get; set; }

    }

    public class UserCenterSession
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public bool Admin { get; set; }
        public List<UserRoleSession> UserRole { get; set; } = new List<UserRoleSession>();
        public bool IsRdpb { get; set; }
    }

    public class UserRoleSession
    {
        public int ID { get; set; }
        public int UserModuleID { get; set; }
        public string UserModule { get; set; }
        public List<int> Province { get; set; } = new List<int>();
        public List<int> Office { get; set; } = new List<int>();
        public bool AddEdit { get; set; }
        public bool Delete { get; set; }
        
    }



}
