using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class Locations
    {
        public int locationID { get; set; }
        public string location { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string telephone1 { get; set; }
        public string telephone2 { get; set; }
        public string email { get; set; }
        public string website { get; set; }
        public string whatsapp { get; set; }
        public Nullable<int> nousersstoreaccress { get; set; }
        public Nullable<int> noofregisters { get; set; }
        public string lstatus { get; set; }
    }
}