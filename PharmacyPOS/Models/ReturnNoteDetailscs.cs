using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class ReturnNoteDetailscs
    {
        public string return_id { get; set; }
       // public string rep_id { get; set; }
        //public Nullable<int> cust_id { get; set; }
        //public string cust_address { get; set; }
        public string store_id { get; set; }
        public string invoice_no { get; set; }
        public Nullable<System.DateTime> returned_date { get; set; }
        public Nullable<double> credit_amount { get; set; }
        public string remarks { get; set; }
        public string status { get; set; }

        //public virtual tbCustomer tbCustomer { get; set; }
        //public virtual tblSalesRep tblSalesRep { get; set; }
        public virtual tblStore tblStore { get; set; }
        public virtual List<ReturnNoteItemDtls> ReturnItemDetails { get; set; }
        public virtual tblSalesDetail tblSalesDetail { get; set; }
    }
}