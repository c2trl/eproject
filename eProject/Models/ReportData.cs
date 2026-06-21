using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace eProject.Models
{
    public sealed class ReportData
    {
        public string Text { get; set; }
        public List<int> Data { get; set; } = new List<int>();

    }
}