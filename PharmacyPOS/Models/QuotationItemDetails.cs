using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class QuotationItemDetails
    {
        public string quot_id { get; set; }
        public string item_no { get; set; }
        public string item_name { get; set; }
        public string balancebf { get; set; }
        public string qty_inhand { get; set; }
        public string received_qty { get; set; }
         [Required(ErrorMessage = "Please Enter Qty")]
        public double qty_issued { get; set; }
        public string brackages_qty { get; set; }
         [Required(ErrorMessage = "Please Enter Price")]
        public double unit_price { get; set; }
        public double discount { get; set; }
        public double total { get; set; }

        public virtual invt_Item invt_Item { get; set; }
    }
}