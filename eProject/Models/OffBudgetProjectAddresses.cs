using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace eProject.Models
{
    public partial class OffBudgetProjectAddress
    {
        public string AddressText
        {
            get
            {
                var text = Location;
                if (!string.IsNullOrEmpty(Tambon))
                {
                    text += " ต." + Tambon;
                }
                if (AmphurID.HasValue)
                {
                    text += " อ." + Amphur.Name;
                }
                if (ProvinceID.HasValue)
                {
                    text += " จ." + Province.Name;
                }
                if (!string.IsNullOrEmpty(Postcode))
                {
                    text += " " + Postcode;
                }
                return text.Trim();
            }
        }
    }
}