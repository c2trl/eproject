using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Text;
using System.Web.Mvc;
using eProject.Models;


    public class EMonLib
    {
        public static List<PlanQuarter> CalcQuarter(DateTime start, int duration)
        {
            DateTime time;
            int year = start.Year;
            
            var result = new List<PlanQuarter>();
            int Q = FindQuarter(start);
            int month;
            int num = duration / 3 + 1;
            if (duration % 3 != 0)
            {
                num++;
            }

            if(Q == 1){
                month = 10;
            }
            else if (Q == 2)
            {
                month = 1;
            }
            else if (Q == 3)
            {
                month = 4;
            }
            else
            {
                month = 7;
            }

            for (int i = 0; i < num; i++)
            {
                if (Q > 4)
                {
                    Q = 1;
                }
                if (month > 10)
                {
                    year++;
                    month = month % 12;
                }

                if (Q == 1)
                {
                    time = new DateTime(year, 12, 31);
                }
                else if (Q == 2)
                {
                    time = new DateTime(year, 3, 31);
                }
                else if (Q == 3)
                {
                    time = new DateTime(year, 6, 30);
                }
                else 
                {
                    time = new DateTime(year, 9, 30);
                }

                result.Add(new PlanQuarter { Quarter = Q, QuarterTime = time });
                Q++;
                month = month + 3;
            }
            result.Add(new PlanQuarter { Target = 100 , Complete = 100 });

            return result;
        }

        public static int FindQuarter(DateTime start)
        {
            int Q = 0;
            if (start.Month >= 10 && start.Month <= 12)
            {
                Q = 1;
            }
            else if (start.Month >= 1 && start.Month <= 3)
            {
                Q = 2;
            }
            else if (start.Month >= 4 && start.Month <= 6)
            {
                Q = 3;
            }
            else
            {
                Q = 4;
            }
            return Q;
        }

        public static MvcHtmlString Header(int year)
        {
            StringBuilder result = new StringBuilder();
            result.Append("<table class='ghead' cellpadding='0' cellspacing='0'>");
            result.AppendFormat("<tr><th colspan='12'>{0}</th></tr>", year);
            result.Append("<tr>");
            for (int i = 1; i < 13; i++)
            {
                result.AppendFormat("<td>{0}</td>", i);
            }
            result.Append("</tr>");
            result.Append("</table>");
            return MvcHtmlString.Create(result.ToString());
        }

        public static MvcHtmlString row(DateTime start, DateTime end, int year, int index)
        {
            if (index == 1)
            {
                if (start.Year == year)
                {
                    if (start.Year != end.Year)
                    {
                        return DrawRow(start, new DateTime(start.Year, 12, 31) , index);
                    }
                    else
                    {
                        return DrawRow(start, end , index);
                    }
                }
                else
                {
                    return DrawRow();
                }
            }
            else
            {
                if (start.Year == (year+1))
                {
                    return DrawRow(start, end , index);
                }
                else if (start.Year != end.Year){
                    return DrawRow(new DateTime(end.Year, 1, 1), end , index);
                }
                else
                {
                    return DrawRow();
                }
            }
        }

        private static MvcHtmlString DrawRow(DateTime start, DateTime end , int index)
        {
            StringBuilder result = new StringBuilder();
        //result.Append("<table class='grow' cellpadding='0' cellspacing='0'><tr>");
        //for (int i = 1; i < 13; i++)
        //{
        //    result.Append("<td>");
        //    if (start.Month == end.Month && start.Month == i)
        //    {
        //        result.Append(Day(start.Day, end.Day));
        //    }
        //    else if (start.Month == i)
        //    {
        //        result.Append(StartDay(start.Day));
        //    }
        //    else if (end.Month == i)
        //    {
        //        result.Append(EndDay(end.Day));
        //    }
        //    else if (start.Month <= i && end.Month >= i)
        //    {
        //        result.Append("<div class='gfull'><span></span></div>");
        //    }
        //    else
        //    {
        //        result.Append("&nbsp;");
        //    }
        //    result.Append("</td>");
        //}
        //result.Append("</tr></table>");


            result.Append("<div class='progress grow' style='border-radius:0;margin-bottom:0;background-color: transparent;'>");
            var size = ((float)(start.DayOfYear-1) / (float)(end.Year % 4 == 0 ? 366 : 365)) * (float)100;
            result.AppendFormat("<div class='progress-bar' style='box-shadow:none;width: {0}%;;background-color: transparent;'><span class='sr-only'>{0}</span></div>", size.ToString("0.##"));
            size = ((float)(end - start).Days / (float)(end.Year % 4 == 0 ? 366 : 365)) * (float)100;
            result.AppendFormat("<div class='progress-bar' style='width: {0}%;'><span class='sr-only'>{0}</span></div></div>", size.ToString("0.##"));
            return MvcHtmlString.Create(result.ToString());
        }

        public static MvcHtmlString DrawRow()
        {
            StringBuilder result = new StringBuilder();
            result.Append("<table class='grow' style='margin-top:auto;margin-bottom:auto' cellpadding='0' cellspacing='0'><tr>");
            for (int i = 1; i < 13; i++)
            {
                result.Append("<td>");
                result.Append("&nbsp;");
                result.Append("</td>");
            }
            result.Append("</tr></table>");
            return null;
        }

        private static MvcHtmlString StartDay(int day)
        {
            var value = 3;
            StringBuilder result = new StringBuilder();
            for (int i = 1; i < 11; i++)
            {
                result.Append("<div class='gsub'>");
                if (day <= value * i)
                {
                    result.Append("<span class='gbar'></span>");
                }
                else
                {
                    result.Append("<span></span>");
                }
                result.Append("</div>");
            }
            return MvcHtmlString.Create(result.ToString());
        }


        private static MvcHtmlString EndDay(int day)
        {
            var value = 3;
            StringBuilder result = new StringBuilder();
            for (int i = 1; i < 11; i++)
            {
                result.Append("<div class='gsub'>");
                if (day < 3 && i == 1)
                {
                    result.Append("<span class='gbar'></span>");
                }
                else if (day >= value * i)
                {
                    result.Append("<span class='gbar'></span>");
                }
                else
                {
                    result.Append("<span></span>");
                }
                result.Append("</div>");
            }
            return MvcHtmlString.Create(result.ToString());
        }

        private static MvcHtmlString Day(int start , int end)
        {
            var value = 3;
            StringBuilder result = new StringBuilder();
            for (int i = 1; i < 11; i++)
            {
                result.Append("<div class='gsub'>");
                if (end < 3 && i == 1)
                {
                    result.Append("<span class='gbar'></span>");
                }
                else if (start <= value * i && end >= value * i)
                {
                    result.Append("<span class='gbar'></span>");
                }
                else
                {
                    result.Append("<span></span>");
                }
                result.Append("</div>");
            }
            return MvcHtmlString.Create(result.ToString());

        }
    }
