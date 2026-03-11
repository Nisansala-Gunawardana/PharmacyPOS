using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class ItemPaymentDtls
    {
       
        public string invoice_no { get; set; }
        public Nullable<int> customer_id { get; set; }
         [Required(ErrorMessage = "Please Enter Amount")]
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public Nullable<double> pay_amount { get; set; }
         [Required(ErrorMessage = "Please Select Pay Method")]
        public string pay_method { get; set; }
        public Nullable<System.DateTime> payment_date { get; set; }
         //[Required(ErrorMessage = "Please Enter Balance")]
        public Nullable<double> balance_amount { get; set; }
        public string remarks { get; set; }
        public string pay_status { get; set; }
        public string bank_name { get; set; }
        public Nullable<System.DateTime> chequedue_date { get; set; }
        public string cheque_no { get; set; }
         //[Required(ErrorMessage = "Please Enter Invoice Amount")]
        public Nullable<double> invoice_amount { get; set; }
        public string referance_no { get; set; }

        public virtual tbCustomer tbCustomer { get; set; }
        public virtual tblSalesDetail tblSalesDetail { get; set; }
    }
}