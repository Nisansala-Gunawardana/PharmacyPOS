using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class BankSalesReportData
    {
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string rtype { get; set; }
        public string bank { get; set; }
        //public string itemname { get; set; }
    }
}