using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    [Table("tblQuotationDetail")]
    public class QuotationDetails
    {
        public string quot_id { get; set; }
          //[Required(ErrorMessage = "Please Select SalesRep")]
        public string rep_id { get; set; }
          public string rep_name { get; set; }
          [Required(ErrorMessage = "Please Select Customer")]
        public Nullable<int> cust_id { get; set; }
          public string custname { get; set; }
        public string cust_address { get; set; }
        public string store_id { get; set; }
         [Required(ErrorMessage = "Please Select Date")]
        public Nullable<System.DateTime> quot_date { get; set; }
        public string quot_type { get; set; }
        public Nullable<System.DateTime> approved_date { get; set; }
        public string approved_by { get; set; }
        public Nullable<double> quot_amount { get; set; }
        public Nullable<double> tax_amount { get; set; }
        public string remarks { get; set; }
        public string print_status { get; set; }
        public string quot_status { get; set; }

        public List<QuotationItemDetails> QuotationItemDetails { get; set; }

        public virtual tbCustomer tbCustomer { get; set; }
        public virtual tblSalesRep tblSalesRep { get; set; }
        public virtual tblStore tblStore { get; set; }

    }
}