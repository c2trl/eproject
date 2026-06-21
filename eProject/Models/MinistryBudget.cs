using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace eProject.Models
{
    public class MinistryBudget
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Count { get; set; }
        public double? BudgetRequest { get; set; }
        public double? BudgetRDPB { get; set; }
        public double? BudgetBB { get; set; }
    }
}