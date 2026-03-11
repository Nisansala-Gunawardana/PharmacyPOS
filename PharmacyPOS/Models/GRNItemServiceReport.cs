using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class GRNItemServiceReport
    {
        public int item_category { get; set; }
        public Nullable<int> item_brand { get; set; }
         [Display(Name = "Qty Received")]
        public string qtyreceived { get; set; }
         [Display(Name = "Brand")]
        public string brand { get; set; }
         [Display(Name = "Category")]
        public string category { get; set; }
         [Display(Name = "Date")]
        public DateTime sale_date { get; set; }
        [Display(Name ="Item Name")]
         public string itemname { get; set; }
       
    }
}