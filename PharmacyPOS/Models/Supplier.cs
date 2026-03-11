using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    [Table("Vendor")]
    public class Supplier
    {
        public string vendor_id { get; set; }
        public string category_id { get; set; }
        public string item_no { get; set; }
        public string item_type { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string vendor_name { get; set; }
        public string contact_person { get; set; }
        [Required(ErrorMessage = "Address is required.")]
        public string address { get; set; }
        public string phone { get; set; }
        public string mobile { get; set; }
        public string fax { get; set; }
        public string email { get; set; }
        public string vat_regno { get; set; }
        public string description { get; set; }
        public string v_status { get; set; }

        public virtual ICollection<invt_Item> invt_Item { get; set; }
        public virtual ICollection<GRN_MainDetails> GRN_MainDetails { get; set; }
    }
}