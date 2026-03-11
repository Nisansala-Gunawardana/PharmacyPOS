using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PharmacyPOS.Models;
namespace PharmacyPOS.Controllers
{
    public class SuppliersController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /Suppliers/

        public ActionResult Index()
        {
            if (Session["active"] != null)
            {
               
                return View(db.Vendors.OrderBy(x=>x.vendor_name).ToList());
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Suppliers/Details/5

        public ActionResult Details(string id )
        {
            if (Session["active"] != null)
            {
                Vendor vendor = db.Vendors.Find(id);
                if (vendor == null)
                {
                    return HttpNotFound();
                }
                return View(vendor);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Suppliers/Create

        public ActionResult Create()
        {
            if (Session["active"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Suppliers/Create

        [HttpPost]
        public ActionResult Create(Vendor vendor)
        {
            if (ModelState.IsValid)
            {
                var vid = "";
              //  var maxid = db.Vendors.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.vendor_id);
                var maxid = (from o in db.Vendors
                             let num = db.Vendors.Select(i => i.vendor_id.Substring(2, (int)i.vendor_id.Length - 2)).Cast<int>().Max()
                             select num).FirstOrDefault();

                if (maxid.Equals("0"))
                {
                    vid = "VI" + 1;
                }
                else
                {
                   // var sid = maxid.Substring(2, (maxid.Length - 2));
                    vid = "VI" + (Convert.ToInt32(maxid) + 1);
                }

                vendor.vendor_id = vid;
                db.Vendors.Add(vendor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(vendor);
        }

        //
        // GET: /Suppliers/Edit/5

        public ActionResult Edit(string id )
        {
            if (Session["active"] != null)
            {
                Vendor vendor = db.Vendors.Find(id);
             //  Supplier supp = db.Vendors.Where(x=>x.vendor_id.Equals(Convert.ToInt32(id))).Select(c=> new Supplier {vendor_id=c.vendor_id,address=c.address,category_id=c.category_id,contact_person=c.contact_person,description=c.description,email=c.email,phone=c.phone,vat_regno=c.vat_regno,mobile=c.mobile,vendor_name=c.vendor_name,v_status=c.v_status,fax=c.f })
                if (vendor == null)
                {
                    return HttpNotFound();
                }
                return View(vendor);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Suppliers/Edit/5

        [HttpPost]
        public ActionResult Edit(Vendor vendor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(vendor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(vendor);
        }

        //
        // GET: /Suppliers/Delete/5

        public ActionResult Delete(string id )
        {
            if (Session["active"] != null)
            {
                Vendor vendor = db.Vendors.Find(id);
                if (vendor == null)
                {
                    return HttpNotFound();
                }
                return View(vendor);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Suppliers/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(string id)
        {
            Vendor vendor = db.Vendors.Find(id);
            db.Vendors.Remove(vendor);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public JsonResult GetDueInvoices(string id)
        {
            List<SelectListItem> states = new List<SelectListItem>();
            var query = db.tblSupplierPayments.Where(x => x.vendor_id == id && x.balance_amount>0).OrderBy(a => a.invoice_id);
            if (query.Count() > 0)
            {
                states.Add(new SelectListItem { Text = "Select Invoice", Value = "-" });
                foreach (var v in query)
                {
                    states.Add(new SelectListItem { Text = v.invoice_id, Value = v.invoice_id.ToString() });
                }
            }
            return Json(new SelectList(states, "Value", "Text"));
        }

        public JsonResult GetInvoiceDtls(string id,string supid)
        {
            //List<SelectListItem> states = new List<SelectListItem>();
            string totamt = "";
            string totdue = "";
            string sid = "";
            //tbCustomer customer = new tbCustomer();
           // int cid = Convert.ToInt32(id);
            /// tbCustomer custdtls = new tbCustomer();
            var supdtls = db.tblSupplierPayments.Where(x => x.invoice_id == id && x.vendor_id==supid).ToList();
            if (supdtls.Count() > 0)
            {
                foreach (var v in supdtls)
                {
                    totamt = v.invoice_amount.ToString();
                    totdue = v.balance_amount.ToString();
                    sid = v.spid.ToString();
                   // states.Add(new SelectListItem { Text = v.Cusaddress, Value = v.Cusaddress.ToString() });
                }
            }

            return Json(new { tot = totamt, tdue = totdue,spid=sid }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult SupplierPaymentDetails()
        {
            ViewData["category_id"] = new SelectList(db.Vendors, "vendor_id", "vendor_name");
           
            return View();
        }

        [HttpPost]
        public JsonResult SaveInvoicePayment(SupplierPayment P)
        {
            bool status = false;
           
            string pstatus = "";
          
            if (ModelState.IsValid)
            {

                if (P.balance_amount == 0)
                {
                    pstatus = "C";
                }
                else
                {
                    pstatus = "P";
                }

                var paydtls = db.tblSupplierPayments.Where(x => x.spid.Equals(P.spid)).FirstOrDefault();
                if(paydtls !=null)
                {
                    paydtls.pay_amount = P.pay_amount;
                    paydtls.pay_method = P.pay_method;
                    paydtls.bank_name = P.bank_name;
                    paydtls.cheque_no = P.cheque_no;
                    paydtls.chequedue_date = P.chequedue_date;
                    paydtls.payment_date = P.payment_date;
                    paydtls.balance_amount = P.balance_amount;
                    paydtls.remarks = P.remarks;
                    paydtls.pay_status = pstatus;
                    db.Entry(paydtls).State = EntityState.Modified;
                    db.SaveChanges();
                }

                status = true;
            }
            else
            {
                status = false;
            }

            var result = new { status = status, sales_id = P.invoice_id };
            return new JsonResult { Data = result };
        }
        public ActionResult SupplierPaymentReport()
        {
            List<SelectListItem> types = new List<SelectListItem>();
            types.Add(new SelectListItem
            {
                Text = "Date",
                Value = "DO"
            });
            types.Add(new SelectListItem
            {
                Text = "Date Period",
                Value = "DP"
            });
            ViewBag.DDLItems = types;

            List<SelectListItem> ptypes = new List<SelectListItem>();
            ptypes.Add(new SelectListItem
            {
                Text = "All",
                Value = "All"
            });
            ptypes.Add(new SelectListItem
            {
                Text = "Paid",
                Value = "Paid"
            });
            ptypes.Add(new SelectListItem
            {
                Text = "Due",
                Value = "Due"
            });
            ViewBag.DDLPItems = ptypes;

            List<SelectListItem> vendorlst = new List<SelectListItem>();
            vendorlst.Add(new SelectListItem
            {
                Text = "All Suppliers",
                Value = "0"
            });

            vendorlst.AddRange(new SelectList(db.Vendors, "vendor_id", "vendor_name"));

          
            ViewData["vendor"] = vendorlst;



            return View();
        }

        public ActionResult GetSuppPaymentRptDetails(SupplierPaymentReportData srdetails)
        {
            List<PaymentSupplierReportDtls> list = new List<PaymentSupplierReportDtls>();

            if (ModelState.IsValid)
            {

                DateTime fdate;
                DateTime tdate;
             //   string rep = srdetails.salesrep;
               // int rep_id = int.Parse(rep);
                string vendor = srdetails.vendor.Trim();
               // int vendor_id = int.Parse(vendor);
                if (srdetails.fromdate != null)
                {
                    fdate = Convert.ToDateTime(srdetails.fromdate);
                }
                else
                {
                    fdate = Convert.ToDateTime("1/1/1999");
                }

                if (srdetails.todate != null)
                {
                    tdate = Convert.ToDateTime(srdetails.todate);
                }
                else
                {
                    tdate = Convert.ToDateTime("1/1/1999");
                }

                tbLocation locations = new tbLocation();
                locations = db.tbLocations.FirstOrDefault();
                if (locations != null)
                {
                    ViewBag.Company = locations.location;
                    ViewBag.Address1 = locations.address1;
                    ViewBag.Address2 = locations.address2;
                    ViewBag.Phone1 = locations.telephone1;
                    ViewBag.Phone2 = locations.telephone2;
                    ViewBag.Email = locations.email;
                    ViewBag.Whatsapp = locations.whatsapp;
                }

                if (!srdetails.vendor.Equals("") && !srdetails.ptype.Equals("") && !srdetails.rtype.Equals(""))
                {
                    
                        if (srdetails.vendor.Trim().Equals("0"))
                        {

                            if (srdetails.ptype.Trim().Equals("All"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.GRNMainDetailsViews.OrderByDescending(b => b.invoice_no)
                                            where a.grn_date >= fdate && a.grn_date <= tdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSupplierPayments.Where(a => a.invoice_id.Equals(i.invoice_no)).ToList();
                                        list.Add(new PaymentSupplierReportDtls { invoice=i, supppaymentDetails = od });
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.GRNMainDetailsViews.OrderByDescending(b => b.invoice_no)
                                            where a.grn_date == fdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSupplierPayments.Where(a => a.invoice_id.Equals(i.invoice_no)).ToList();
                                        list.Add(new PaymentSupplierReportDtls { invoice = i, supppaymentDetails = od });
                                    }


                                }

                            }//end of ptype(0)
                            else
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.GRNMainDetailsViews.OrderByDescending(b => b.invoice_no)
                                            where a.grn_status.Equals(srdetails.ptype) && a.grn_date >= fdate && a.grn_date <= tdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSupplierPayments.Where(a => a.invoice_id.Equals(i.invoice_no)).ToList();
                                        list.Add(new PaymentSupplierReportDtls { invoice = i, supppaymentDetails = od });
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.GRNMainDetailsViews.OrderByDescending(b => b.invoice_no)
                                            where a.grn_status.Equals(srdetails.ptype) && a.grn_date == fdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSupplierPayments.Where(a => a.invoice_id.Equals(i.invoice_no)).ToList();
                                        list.Add(new PaymentSupplierReportDtls { invoice = i, supppaymentDetails = od });
                                    }


                                }
                            } //end ptype check


                        } // end of customer(0)check
                        else
                        {

                            if (srdetails.ptype.Trim().Equals("All"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.GRNMainDetailsViews.OrderByDescending(b => b.invoice_no)
                                            where a.vendor_id == vendor && a.grn_date >= fdate && a.grn_date <= tdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSupplierPayments.Where(a => a.invoice_id.Equals(i.invoice_no)).ToList();
                                        list.Add(new PaymentSupplierReportDtls { invoice = i, supppaymentDetails = od });
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.GRNMainDetailsViews.OrderByDescending(b => b.invoice_no)
                                            where a.vendor_id == vendor && a.grn_date == fdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSupplierPayments.Where(a => a.invoice_id.Equals(i.invoice_no)).ToList();
                                        list.Add(new PaymentSupplierReportDtls { invoice = i, supppaymentDetails = od });
                                    }


                                }

                            }//end of ptype(0)
                            else
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.GRNMainDetailsViews.OrderByDescending(b => b.invoice_no)
                                            where a.vendor_id == vendor && a.grn_status.Equals(srdetails.ptype) && a.grn_date >= fdate && a.grn_date <= tdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSupplierPayments.Where(a => a.invoice_id.Equals(i.invoice_no)).ToList();
                                        list.Add(new PaymentSupplierReportDtls { invoice = i, supppaymentDetails = od });
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.GRNMainDetailsViews.OrderByDescending(b => b.invoice_no)
                                            where a.vendor_id == vendor && a.grn_status.Equals(srdetails.ptype) && a.grn_date == fdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSupplierPayments.Where(a => a.invoice_id.Equals(i.invoice_no)).ToList();
                                        list.Add(new PaymentSupplierReportDtls { invoice = i, supppaymentDetails = od });
                                    }


                                }


                            }//end of ptype(0)
                        }//end cus

                   
                   



                }
            }
            return View(list);
        }


        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}