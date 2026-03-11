using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class ReturnNoteItemDtls
    {
        public string return_id { get; set; }
        public string item_no { get; set; }
        public string item_name { get; set; }
        public string returned_qty { get; set; }
        public Nullable<double> unit_price { get; set; }
        public Nullable<double> discount { get; set; }
        public Nullable<double> total { get; set; }
        public string reason { get; set; }
        public virtual invt_Item invt_Item { get; set; }
        public virtual tblCreditNote tblCreditNote { get; set; }
    }
}