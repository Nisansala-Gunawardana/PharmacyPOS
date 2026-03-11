using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class SupplierPaymentReportData
    {
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string rtype { get; set; }
        public string ptype { get; set; }
        public string vendor { get; set; }
        public string itemname { get; set; }
    }
}