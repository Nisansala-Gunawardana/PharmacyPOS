using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace PharmacyPOS.Models
{
    [Table("invt_Item")]
    public class ItemStock
    {
        public string itemno { get; set; }
        public string itemgroup { get; set; }
        public string itemtype { get; set; }
        public string itemcategory { get; set; }
        public string itembrand { get; set; }
        public string itemname { get; set; }
        public int onhand { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "The value must be greater than or equal to 0")]
        public int count { get; set; }
    }
}