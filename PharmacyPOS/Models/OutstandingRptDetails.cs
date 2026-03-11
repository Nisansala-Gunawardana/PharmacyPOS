using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class OutstandingRptDetails
    {
        public tbCustomer customer { get; set; }
        public List<tblSalesDetail> salesDetails { get; set; }
        public int duedays { get; set; }
    }
}