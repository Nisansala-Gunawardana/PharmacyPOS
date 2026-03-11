using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyPOS.Models
{
    [Table("GRN_MainDetails")]
    public class GRNDetails
    {
        public string grn_no { get; set; }
        public string po_no { get; set; }
        public string vendor_id { get; set; }
        public string vendor { get; set; }
        public string invoice_no { get; set; }
        public string total_amount { get; set; }
        [Required(ErrorMessage = "Please Select Date")]
        public Nullable<System.DateTime> grn_date { get; set; }
        [Required(ErrorMessage = "Please Select Date")]
        public Nullable<System.DateTime> goodreceived_date { get; set; }
        public string store_id { get; set; }
        public Boolean priceupdate { get; set; }
        public List<GRNItemDetails> GRNItemDetails { get; set; }
    }
}