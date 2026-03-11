using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class SaleReportData
    {
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string rtype { get; set; }
        public string catergory { get; set; }
        public string itemname { get; set; }
        public string paytype { get; set; }
    }
}