using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class GRNItemDetails
    {
        public string item_no { get; set; }
        public string item_name { get; set; }
        public string batch_code { get; set; }
        public Nullable<DateTime> expiry_date { get; set; }
        public string qty_ordered { get; set; }
        public string qty_received { get; set; }
        public string unit_price { get; set; }
        public string runit_price { get; set; }
        public string total { get; set; }
    }
}