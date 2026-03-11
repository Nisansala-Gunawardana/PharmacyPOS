using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class ItemServicesSaleDetails
    {
        public string item_no { get; set; }
       // public string balancebf { get; set; }
        public string item_name { get; set; }
        [Required(ErrorMessage = "Please Enter Qty")]
        public float qty_issued { get; set; }
        [Required(ErrorMessage = "Please Enter Price")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public float unit_price { get; set; }
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public float total { get; set; }
       // [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public float discount { get; set; }
        //[Required(ErrorMessage = "Please Enter Amount")]
        //public float payamount { get; set; }
        //public float balanceamount { get; set; }
        //public string service_id { get; set; }
        
    }
}