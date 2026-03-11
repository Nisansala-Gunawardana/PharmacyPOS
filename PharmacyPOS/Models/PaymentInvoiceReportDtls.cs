using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class PaymentInvoiceReportDtls
    {
        public RepCustomerSaleDtlsVw invoice { get; set; }
        public List<tblPaymentDetail> paymentDetails { get; set; }
    }
}