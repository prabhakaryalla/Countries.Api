using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Countries.Controllers.v1.Models
{
    public class CountryDetailsResponse
    {
        public string Name { get; set; }
        public string Capital { get; set; }
        public string[] TimeZones { get; set; }
    }
}
