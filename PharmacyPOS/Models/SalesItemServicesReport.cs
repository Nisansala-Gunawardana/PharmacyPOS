using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class SalesItemServicesReport
    { 
        public int item_category { get; set; }
        public Nullable<int> item_brand { get; set; }
        public float salecount {get;set;}
        public float saletotal{get;set;}
         [Display(Name = "Brand")]
        public string brand {get;set;}
         [Display(Name = "Catergory")]
        public string category{get;set;}
        [Display(Name="Item Name")]
         public string itemname { get; set; }
         [Display(Name = "Date")]
        public DateTime sale_date{get;set;}
        [Display(Name = "Payment Type")]
        public string sale_type { get; set; }
       
    }
}