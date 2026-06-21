using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Dynamic;
using System.Linq;
using System.Web.Mvc;
using System.IO;
using DevExpress.XtraPrinting.Native;

public static class Utility
    {
        static string _SiteUrl = string.Empty;

        public static string SiteUrl
        {
            get
            {
                if (_SiteUrl == string.Empty)
                {
                    _SiteUrl = string.Format("http://{0}{1}", HttpContext.Current.Request.Url.Authority, HttpContext.Current.Request.ApplicationPath);
                    if (_SiteUrl[_SiteUrl.Length - 1] == '/')
                    {
                        _SiteUrl = _SiteUrl.Substring(0, _SiteUrl.Length - 1);
                    }
                }
                return _SiteUrl;
            }
        }

        public static string Icon(string path)
        {
            var ext = Path.GetExtension(path.ToLower());
            if(ext == ".jpg" || ext == ".png" || ext == ".gif")
            {
                return path;
            }
            else if (ext == ".doc" || ext == ".docx")
            {
                return "/content/icon/word.png";
            }
            else if(ext == ".xls" || ext == ".xlsx")
            {
                return "/content/icon/excel.png";
            }
            else if (ext == ".pdf")
            {
                return "/content/icon/pdf.png";
            }
            else
            {
                return "/content/icon/text.png";
            }

        }

        public static System.Collections.Specialized.NameValueCollection AppSettings
        {
            get
            {
                return System.Configuration.ConfigurationManager.AppSettings;
            }
        }

        public static ExpandoObject ToExpando(this object anonymousObject)
        {

            IDictionary<string, object> anonymousDictionary = System.Web.Mvc.HtmlHelper.AnonymousObjectToHtmlAttributes(anonymousObject);
            IDictionary<string, object> expando = new ExpandoObject();
            foreach (var item in anonymousDictionary)
                expando.Add(item);
            return (ExpandoObject)expando;
        }

        public static List<ExpandoObject> ToExpando(this System.Collections.IEnumerable source)
        {
            var list = new List<ExpandoObject>();
            foreach (var item in source)
            {
                list.Add(item.ToExpando());
            }
             return list;
        }

        public static IEnumerable<T> RandomSample<T>(this IEnumerable<T> source, int count, int seed = -1, bool allowDuplicates = false)
        {

            List<T> buffer = new List<T>(source);
            Random random;
            if (seed < 0)
                random = new Random();
            else
                random = new Random(seed);

            count = Math.Min(count, buffer.Count);

            if (count > 0)
            {
                for (int i = 1; i <= count; i++)
                {
                    int randomIndex = random.Next(buffer.Count);
                    yield return buffer[randomIndex];
                    if (!allowDuplicates)
                        buffer.RemoveAt(randomIndex);
                }
            }
        }

        public static List<eProject.Models.Office> MakeListForTreeTable(List<eProject.Models.Office> list)
        {
            var result = new List<eProject.Models.Office>();
            var sub = list.Where(o => o.Parent != null).ToList();
            foreach (var obj in list.Where(o => o.Parent == null))
            {
                result.Add(obj);
                FindSubTreeTable(result, sub, obj.ID);
            }
        //var data = new StringBuilder();
        //foreach (var item in sub.Where(w=> !result.Contains(w)).OrderBy(o=>o.Parent))
        //    {
        //    data.Append($"{item.ID},{item.Parent},{item.Name}\r\n");

        //    }
        //var path = @"D:\Projects\eProject\eProject\data.csv";
        //System.IO.File.WriteAllText(path, data.ToString(), Encoding.UTF8);
        return result;
        }

        private static void FindSubTreeTable(List<eProject.Models.Office> result, List<eProject.Models.Office> sub, int ID)
        {
            foreach (var obj in sub.Where(o => o.Parent == ID))
            {
                result.Add(obj);
                FindSubTreeTable(result, sub, obj.ID);
            }
        }


        public static List<eProject.Models.Activity> MakeListForTreeTable(List<eProject.Models.Activity> list)
        {
            var result = new List<eProject.Models.Activity>();
            var sub = list.Where(o => o.Parent != null).ToList();
            foreach (var obj in list.Where(o => o.Parent == null))
            {
                result.Add(obj);
                FindSubTreeTable(result, sub, obj.ID);
            }
            return result;
        }

        private static List<eProject.Models.Activity> FindSubTreeTable(List<eProject.Models.Activity> result, List<eProject.Models.Activity> sub, int ID)
        {
            foreach (var obj in sub.Where(o => o.Parent == ID))
            {
                result.Add(obj);
                FindSubTreeTable(result, sub, obj.ID);
            }
            return result;
        }

        public static void Select(object list, object value)
        {

            if (value != null)
            {
                var obj = list as IEnumerable<SelectListItem>;
                var select = obj.Where(i => i.Value == value.ToString()).FirstOrDefault();
                if (select != null)
                {
                    select.Selected = true;
                }
            }
        }

        public static IEnumerable<SelectListItem> Select(this IEnumerable<SelectListItem> item, object value)
        {
            if (value != null)
            {
                var select = item.Where(i => i.Value == value.ToString()).FirstOrDefault();
                if (select != null)
                {
                    select.Selected = true;
                }
            }
            return item;
        }


        public static string SelectName(this IEnumerable<SelectListItem> item)
        {
            var select = item.Where(i => i.Selected == true).FirstOrDefault();
            return select.Text;
        }

        public static List<SelectListItem> ToSelectList<t>(this IEnumerable<t> items, Func<t, int> value, Func<t, string> text, string firstText = "", string firstValue = "")
        {
            var result = items.Select(item => new SelectListItem
            {
                Text = text(item),
                Value = value(item).ToString(),
            }).ToList();
            result.Insert(0, new SelectListItem { Text =  firstText, Value =firstValue });
            return result;
        }

        public static List<SelectListItem> ToSelectList<t>(this IEnumerable<t> items, Func<t, string> value, Func<t, string> text, string firstText = "", string firstValue = "")
        {
            var result = items.Select(item => new SelectListItem
            {
                Text = text(item),
                Value = value(item),
            }).ToList();
            result.Insert(0, new SelectListItem { Text = firstText != null ? firstText : "", Value = "" });
            return result;
        }

        public static IList<SelectListItem> Select(this IList<SelectListItem> items, object select)
        {
            if (select != null)
            {
                var obj = items.Where(i => i.Value == select.ToString()).FirstOrDefault();
                if (obj != null)
                {
                    obj.Selected = true;
                }
            }
            return items;
        }

        public static IList<SelectListItem> ClearSelect(this IList<SelectListItem> items)
        {
            items.ForEach(a => a.Selected = false);
            return items;
        }

    public static IList<SelectListItem> Text(this IList<SelectListItem> items, string Text)
        {
            items.Insert(0, new SelectListItem { Text = Text, Value = "" });
            return items;
        }

        public static IList<SelectListItem> Add(this IList<SelectListItem> items, string Text,string Value = "NULL")
        {
            items.Insert(0, new SelectListItem { Text = Text, Value = Value });
            return items;
        }

        public static IList<SelectListItem> CreateSelectList(string firsttext = "")
        {
            var result = new List<SelectListItem>();
            result.Insert(0, new SelectListItem { Text = firsttext, Value = "" });
            return result;
        }

        public static IList<SelectListItem> CreateYearList(int select = 0)
        {
        var result = new List<SelectListItem>();
            var now = DateTime.Now.Month > 9 ? DateTime.Now.Year + 544 : DateTime.Now.Year + 543;
            var start = AppSettings["StartYear"].ToInt();

            for (int i = now; i >= start; i--)
            {
                result.Add(new SelectListItem
                {
                    Text = (i).ToString(),
                    Value = (i).ToString(),
                    Selected = i == select
                });
            }
        result.Insert(0, new SelectListItem { Text = "ทั้งหมด" , Value="" });
            return result;
        }

        public static Dictionary<K,V> AddKeyValue<K,V>(this Dictionary<K, V> input, K key, V value)
    {
        
        input.Add(key, value);
        return input;
    }

    public static string GetValue(this Dictionary<int, string> input, int? key, string defaultValue = "")
    {

        if(key.HasValue && input.TryGetValue(key.Value, out string data))
        {
            return data;
        }
        else
        {
            return defaultValue;
        }
    }

    public static void Each<T>(this IEnumerable<T> source, Action<T> action)
        {
            foreach (T item in source)
                action(item);
        }
        public static void Each<T>(this IEnumerable<T> source, Action<T, int> action)
        {
            int i = 0;

            foreach (T item in source)
                action(item, i++);
        }

        public static string Md5Hash(string input)
        {
            System.Security.Cryptography.MD5 md5Hasher = System.Security.Cryptography.MD5.Create();
            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(input));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }

        public static string[] Split(this string input, string key)
        {
            if (input == null)
            {
                return null;
            }
            List<string> result = new List<string>();
            int index = -1;
            int pos = 0;

            for (; ; )
            {
                index = input.IndexOf(key, pos);
                if (index > -1)
                {
                    string temp = input.Substring(pos, index - pos);
                    result.Add(temp);
                    pos = index + key.Length;
                }
                else
                {
                    string temp = input.Substring(pos, input.Length - pos);
                    if (temp != null && temp != "")
                    {
                        result.Add(temp);
                    }
                    break;
                }
            }
            return result.ToArray();
        }

        public static int ToInt(this object obj)
        {
            try
            {
                return (int)obj;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }


        public static int ToInt(this string input)
        {
            try
            {
                input = input.Replace(",", "");
                return int.Parse(input);
            }
            catch
            {
                throw;
            }
        }

        public static int? ToIntOrNull(this string input)
        {
            if(int.TryParse(input,out var result)) 
            {
                return result;
            }
            return null;
        }

    public static bool TryToInt(this string input)
        {
            int test;
            return int.TryParse(input, out test);
        }

        public static bool TryToInt(this string input,out int output)
        {
            return int.TryParse(input, out output);
        }

        public static int ToShort(this string input)
        {
            try
            {
                input = input.Replace(",", "");
                return short.Parse(input);
            }
            catch
            {
                throw;
            }
        }

    public static long ToLong(this string input)
        {
            try
            {
                input = input.Replace(",","");
                return long.Parse(input);
            }
            catch
            {
                throw;
            }
        }

        public static float ToFloat(this string input)
        {
            try
            {
                return float.Parse(input, System.Globalization.CultureInfo.InvariantCulture);
            }
            catch
            {
                throw;
            }
        }

        public static double ToDouble(this string input)
        {
            try
            {
                return double.Parse(input, System.Globalization.CultureInfo.InvariantCulture);
            }
            catch
            {
                throw;
            }
        }

    public static decimal? ToDecimalOrNull(this string input)
    {
        if (decimal.TryParse(input, out var result))
        {
            return result;
        }
        return null;
    }

    public static string ToNumber(this float? input)
    {
        if (input.HasValue)
        {
            return input.Value.ToString("#,0.00");
        }
        return "";
    }


        public static string ToNumber(this double? input)
        {
            if (input.HasValue)
            {
                return input.Value.ToString("#,0.00");
            }
            return "";
        }

        public static bool TryToDouble(this string obj)
        {
            double test;
            return double.TryParse(obj, out test);
        }

    public static DateTime ToDate(this string input)
    {
        try
        {
            return DateTime.ParseExact(input, "dd/MM/yyyy", null);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public static DateTime ToDateOrNow(this string input)
    {
        try
        {
            return DateTime.ParseExact(input, "dd/MM/yyyy", null);
        }
        catch
        {
            return DateTime.Now;
        }
    }

    public static DateTime ToDateTime(this string input)
        {
            try
            {
                return DateTime.ParseExact(input, "dd/MM/yyyy", null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string ToDate(this DateTime obj)
        {
            return obj.ToString("dd/MM/yyyy");
        }

    public static string ToLongDate(this DateTime obj)
    {
        return obj.ToString("dd MMMM yyyy");
    }

    public static string ToLongDate(this DateTime? obj, string defaultText = "")
    {
        if (obj.HasValue)
        {
            return obj.Value.ToString("dd MMMM yyyy");
        }
        else
        {
            return defaultText;
        }
    }

    public static string ToDate(this DateTime? obj)
        {
            if (obj.HasValue)
            {
                return obj.Value.ToString("dd/MM/yyyy");
            }
            else
            {
                return "";
            }
        }

        public static string ToDateTime(this DateTime obj)
        {
            return obj.ToString("dd/MM/yyyy HH:mm");
        }

        public static string ThaiNum(string input)
        {
            return input.Replace('1', '๑').Replace('2', '๒').Replace('3', '๓').Replace('4', '๔').Replace('5', '๕').Replace('6', '๖').Replace('7', '๗').Replace('8', '๘').Replace('9', '๙');
        }


    public static void CreatePageData(this Controller controller, int total, int page = 1)
    {
        controller.ViewData["PageTotal"] = total;
        controller.ViewData["PageIndex"] = page;
    }

    public static HtmlString Paging(this HtmlHelper helper)
        {
            var PageIndex = helper.ViewData["PageIndex"] != null ? (int)helper.ViewData["PageIndex"] : 1;
            var PageSize = helper.ViewData["PageSize"] != null ? (int)helper.ViewData["PageSize"] : Utility.AppSettings["PageSize"].ToInt();
            var PageTotal = (int)helper.ViewData["PageTotal"];
            string PageUrl = helper.ViewData["PageUrl"] as string;
            string Anchor = helper.ViewData["Anchor"] as string;
            int DisplayPage = 2;
            int StartPage = 0;
            int EndPage = 0;
            int totalDisplayPage = DisplayPage * 2 + 1;
            StringBuilder sb = new StringBuilder();
            int Page = 0;
            if (true || PageTotal > PageSize)
            {
                Page = PageTotal / PageSize;
                if (PageTotal % PageSize > 0)
                {
                    Page++;
                }

                StartPage = PageIndex - DisplayPage > 1 ? PageIndex - DisplayPage : 1;
                EndPage = PageIndex + DisplayPage < Page ? PageIndex + DisplayPage : Page;

                if (StartPage == 1 && EndPage - StartPage < totalDisplayPage)
                {
                    EndPage = DisplayPage * 2 + 1;
                }
                else if (EndPage == Page && EndPage - StartPage < DisplayPage * 2 + 1)
                {
                    StartPage = EndPage - (DisplayPage * 2);
                }

                if (Page < totalDisplayPage)
                {
                    StartPage = 1;
                    EndPage = Page;
                }

                sb.AppendFormat("<ul class='pagination'>");


                if (PageIndex > 1)
                {
                    if (!(Page < totalDisplayPage))
                    {
                        if (PageIndex != 1)
                        {
                            sb.AppendFormat("<li><a data-page='1' href='{0}{1}{2}'>&laquo;</a></li>", PageUrl, 1, Anchor);
                            sb.AppendFormat("<li><a data-page='{1}' href='{0}{1}{2}'>&lsaquo;</a></li>", PageUrl, PageIndex - 1, Anchor);
                        }
                    }
                }

                for (int i = StartPage; i <= EndPage; i++)
                {
                    sb.AppendFormat("<li class='{3}'><a data-page='{1}' href='{0}{1}{2}'>{1}</a></li>", PageUrl, i, Anchor, PageIndex == i ? "active" : "");
                }

                if (PageIndex < Page)
                {
                    if (!(Page < totalDisplayPage))
                    {
                        sb.AppendFormat("<li><a data-page='{1}' href='{0}{1}{2}'>&rsaquo;</a></li>", PageUrl, PageIndex + 1, Anchor);
                        sb.AppendFormat("<li><a data-page='{1}' href='{0}{1}{2}'>&raquo;</a></li>", PageUrl, Page, Anchor);
                    }


                }

                sb.Append("</ul>");
                return new HtmlString(sb.ToString());
            }
            return null;
        }

    public static string ToString(this Dictionary<string, string> dict, string data, char splitChar = ',')
    {
        StringBuilder builder = new StringBuilder();
        foreach (var item in data.Split(splitChar))
        {
            if(dict.TryGetValue(item, out var value))
            {
                builder.Append($", {value}");
            }
        }
        return builder.Length != 0 ? builder.Remove(0, 2).ToString() : "";
    }

    public static string ToString(this Dictionary<int, string> dict, string data, char splitChar = ',')
    {
        if (string.IsNullOrEmpty(data))
        {
            return "";
        }

        StringBuilder builder = new StringBuilder();
        foreach (var item in data.Split(splitChar))
        {
            if (int.TryParse(item, out var key) && dict.TryGetValue(key, out var value))
            {
                builder.Append($", {value}");
            }
        }
        return builder.Length != 0 ? builder.Remove(0, 2).ToString() : "";
    }

    public static void FiscalDate(this int year, out DateTime start, out DateTime end)
    {
        start = new DateTime(year - 544, 10, 1);
        end = new DateTime(year - 543, 9, 30);
    }

    public static string DiffDate(this DateTime? start,  DateTime? end, DateTime[] holidays = null)
    {
        if(start.HasValue && end.HasValue)
        {
            var firstDay = start.Value.Date;
            var lastDay = end.Value.Date;
            if (firstDay > lastDay)
            {
                return "การคำนวนวันที่ผิดพลาด";
            }

            TimeSpan timeSpan = lastDay - firstDay;
            int businessDays = timeSpan.Days + 1;
            int fullWeekCount = businessDays / 7;
            // find out if there are weekends during the time exceedng the full weeks
            if (businessDays > fullWeekCount * 7)
            {
                // we are here to find out if there is a 1-day or 2-days weekend
                // in the time interval remaining after subtracting the complete weeks
                int firstDayOfWeek = (int)firstDay.DayOfWeek;
                int lastDayOfWeek = (int)lastDay.DayOfWeek;
                if (lastDayOfWeek < firstDayOfWeek)
                    lastDayOfWeek += 7;
                if (firstDayOfWeek <= 6)
                {
                    if (lastDayOfWeek >= 7)// Both Saturday and Sunday are in the remaining time interval
                        businessDays -= 2;
                    else if (lastDayOfWeek >= 6)// Only Saturday is in the remaining time interval
                        businessDays -= 1;
                }
                else if (firstDayOfWeek <= 7 && lastDayOfWeek >= 7)// Only Sunday is in the remaining time interval
                    businessDays -= 1;
            }

            // subtract the weekends during the full weeks in the interval
            businessDays -= fullWeekCount + fullWeekCount;

            // subtract the number of bank holidays during the time interval
            if(holidays != null)
            {
                foreach (DateTime bankHoliday in holidays)
                {
                    DateTime bh = bankHoliday.Date;
                    if (firstDay <= bh && bh <= lastDay)
                        --businessDays;
                }
            }
           
            return businessDays.ToString();
        }
        return "";
    }
}



   


