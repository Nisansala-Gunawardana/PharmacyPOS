using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class DrugsExpireReport
    {
        public string item_no { get; set; }
        [Display(Name = "Category")]
        public string category { get; set; }
        [Display(Name = "Item Name")]
        public string itemname { get; set; }
        [Display(Name = "Expire Date")]
        public DateTime expire_date { get; set; }
        [Display(Name = "Batch")]
        public string batch_code { get; set; }
    }
}