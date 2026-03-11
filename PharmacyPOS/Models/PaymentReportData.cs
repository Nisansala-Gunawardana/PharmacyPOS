using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class PaymentReportData
    {
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string rtype { get; set; }
        public string ptype { get; set; }
        public string salesrep { get; set; }
        public string customer { get; set; }
        public string itemname { get; set; }
    }
}