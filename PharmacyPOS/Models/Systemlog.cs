using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class Systemlog
    {
        public int log_id { get; set; }
        public string table_name { get; set; }
        public string table_values { get; set; }
        public string activity { get; set; }
        public string performedby { get; set; }
        public string username { get; set; }
        public Nullable<System.DateTime> performeddate { get; set; }
    }
}