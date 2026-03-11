using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    [Table("tblSalesDetail")]
    public class ItemSales
    {
        public string sales_id { get; set; }
       // [Required(ErrorMessage = "Please Select SalesRep")]
        public string rep_id { get; set; }
        public string rep_name { get; set; }
      //  [Required(ErrorMessage = "Please Select Customer")]
        public Nullable<int> cust_id { get; set; }
        public string custname { get; set; }
        public string contact_person { get; set; }
        public string  cust_address { get; set; }
        public string Street { get; set; }
        public string Town { get; set; }
        public string phone { get; set; }
        public string mobile { get; set; }
        public string store_id { get; set; }
        [Required(ErrorMessage = "Please Select Date")]
        public Nullable<System.DateTime> sale_date { get; set; }
        public string sale_type { get; set; }
        public DateTime approved_date { get; set; }
        public string approved_by { get; set; }
        public string print_status { get; set; }
        public string approve_status { get; set; }
        public string invoice_status { get; set; }
        public string remarks { get; set; }
        public double invoice_amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public double paid_amount { get; set; }
        public double tax { get; set; }
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public double balance { get; set; }
        [DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
        public double discount { get; set; }
        public string refno { get; set; }
       
       
        public List<ItemServicesSaleDetails> SaleItemDetails { get; set; }
        public List<ItemPaymentDtls> PaymentDetails { get; set; }


        public virtual tblStore tblStore { get; set; }
        public virtual tbCustomer tbCustomer { get; set; }
        public virtual tblSalesRep tblSalesRep { get; set; }
        public virtual tblPaymentDetail tblPaymentDetail { get; set; }
    }
}