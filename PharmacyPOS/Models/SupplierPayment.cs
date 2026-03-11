using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    [Table("tblSupplierPayment")]
    public class SupplierPayment
    {
       
        public int spid { get; set; }
        [Required(ErrorMessage = "Invoice No is required.")]
        public string invoice_id { get; set; }
        [Required(ErrorMessage = "Supplier is required.")]
        public string vendor_id { get; set; }
        public Nullable<double> pay_amount { get; set; }
        public string pay_method { get; set; }
        public string bank_name { get; set; }
        public string cheque_no { get; set; }
        public Nullable<System.DateTime> chequedue_date { get; set; }
        public Nullable<System.DateTime> payment_date { get; set; }
        public Nullable<double> invoice_amount { get; set; }
        public Nullable<double> balance_amount { get; set; }
        public string remarks { get; set; }
        public string pay_status { get; set; }
    }
}