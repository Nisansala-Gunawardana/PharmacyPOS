using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class PaymentSupplierReportDtls
    {
        public GRNMainDetailsView invoice { get; set; }
        public List<tblSupplierPayment> supppaymentDetails { get; set; }
    }
}