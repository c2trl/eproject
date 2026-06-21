using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace eProject.Models
{
    public class SurveyProject
    {
        public string Year { get; set; }
        public string Plan { get; set; }
        public string Result { get; set; }
        public string Benefit { get; set; }
    }

    public class SurveySuccess
    {
        public string Environment { get; set; }
        public string Social { get; set; }
        public string QualityOfLife { get; set; }
        public string Economy { get; set; }
    }

    public class SurveyBudget
    {
        public string Office { get; set; }
        public string Year { get; set; }
        public string Budget { get; set; }
    }
}