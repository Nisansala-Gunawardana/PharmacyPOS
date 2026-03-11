using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Objects.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PharmacyPOS.Models;
using Microsoft.Reporting.WebForms;
using PagedList;
//using Microsoft.AspNet.Identity;
using WebMatrix.WebData;
using System.Linq.Dynamic;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using Neodynamic.SDK.Web;
namespace PharmacyPOS.Controllers
{
    public class ItemSaleController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        public ActionResult Index()
        {
            if (Session["active"] != null)
            {
                ViewData["SalesRep"] = new SelectList(db.tblSalesReps, "rep_id", "first_name");
                ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category");
                ViewData["brand_id"] = new SelectList(db.tbBrands, "brandId", "brand");
                // ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type",0);
                ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
                ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");


                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        public ActionResult POSIndex()
        {
            // ViewBag.WCPPDetectionScript = Neodynamic.SDK.Web.WebClientPrint.CreateWcppDetectionScript(Url.Action("ProcessRequest", "WebClientPrintAPI", null, HttpContext.Request.Url.Scheme), HttpContext.Session.SessionID);
            if (Session["active"] != null)
            {
                ViewBag.WCPScript = WebClientPrint.CreateScript(Url.Action("ProcessRequest", "WebClientPrintAPI", null, HttpContext.Request.Url.Scheme), Url.Action("PrintImage", "ItemSale", null, HttpContext.Request.Url.Scheme), HttpContext.Session.SessionID);
                ViewData["customer"] = new SelectList(db.tbCustomers, "cust_id", "Cusname");

                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }
        public ActionResult MachineInvoiceIndex()
        {
            ViewData["SalesRep"] = new SelectList(db.tblSalesReps, "rep_id", "first_name");
            ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category");
            ViewData["brand_id"] = new SelectList(db.tbBrands, "brandId", "brand");
            // ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type",0);
            ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
            ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");
            return View();
        }

        public ActionResult Search(string search)
        {
            // PagedList<tblSalesDetail> saleinvoice = new PagedList<tblSalesDetail>();

            if (Session["active"] != null)
            {
                var saleinvoice = (from s in db.tblSalesDetails.OrderBy(c => c.sale_date)
                                   where s.rep_id == search
                                   select s).ToPagedList(pageNumber: 1, pageSize: 20);

                return View("GetSalesInvoices", saleinvoice);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        public PartialViewResult ResentSales()
        {
            var saleinvoice = (from s in db.tblSalesDetails.OrderByDescending(c => c.sale_date).Take(5)                               
                               select s);
            List<tblSalesDetail> topsale = new List<tblSalesDetail>();
            topsale = saleinvoice.ToList();
           
            return PartialView("_RecentSales", topsale);
        }

        public JsonResult ItemSalecount(string iname)
        {
            int t = Convert.ToInt32(iname);
            //List<SelectListItem> states = new List<SelectListItem>();
            var query = (from d in
                            (from d in
                                 (
                                     (from SaleItemViews in db.SaleItemViews
                                      where
                                        SaleItemViews.item_category == t
                                      group SaleItemViews by new
                                      {
                                          Column1 = (int?)SqlFunctions.DatePart("month", SaleItemViews.sale_date)
                                      } into g
                                      select new
                                      {
                                          smonth = g.Key.Column1,
                                          salecount = (double?)g.Sum(p => p.qty_issued)
                                      }))
                             select new
                             {
                                 Column1 =
                                 d.smonth == 01 ? (System.Int64)d.salecount : 0,
                                 Column2 =
                                 d.smonth == 02 ? (System.Int64)d.salecount : 0,
                                 Column3 =
                                 d.smonth == 03 ? (System.Int64)d.salecount : 0,
                                 Column4 =
                                 d.smonth == 04 ? (System.Int64)d.salecount : 0,
                                 Column5 =
                                 d.smonth == 05 ? (System.Int64)d.salecount : 0,
                                 Column6 =
                                 d.smonth == 06 ? (System.Int64)d.salecount : 0,
                                 Column7 =
                                 d.smonth == 07 ? (System.Int64)d.salecount : 0,
                                 Column8 =
                                 d.smonth == 08 ? (System.Int64)d.salecount : 0,
                                 Column9 =
                                 d.smonth == 09 ? (System.Int64)d.salecount : 0,
                                 Column10 =
                                 d.smonth == 10 ? (System.Int64)d.salecount : 0,
                                 Column11 =
                                 d.smonth == 11 ? (System.Int64)d.salecount : 0,
                                 Column12 =
                                 d.smonth == 12 ? (System.Int64)d.salecount : 0,
                                 Dummy = "x"
                             })
                        group d by new { d.Dummy } into g
                        select new
                        {
                            Jan = g.Sum(p => p.Column1),
                            Feb = g.Sum(p => p.Column2),
                            Mar = g.Sum(p => p.Column3),
                            Apr = g.Sum(p => p.Column4),
                            May = g.Sum(p => p.Column5),
                            Jun = g.Sum(p => p.Column6),
                            Jul = g.Sum(p => p.Column7),
                            Aug = g.Sum(p => p.Column8),
                            Sep = g.Sum(p => p.Column9),
                            Oct = g.Sum(p => p.Column10),
                            Nov = g.Sum(p => p.Column11),
                            Dec = g.Sum(p => p.Column12)
                        }).ToList();
           
            //if (query.Count() > 0)
            //{
            //    foreach (var v in query)
            //    {
            //        states.Add(new SelectListItem { Value = v.salecount.ToString() });
            //    }
            //}
            //return Json(new SelectList(states, "Value", "Text"));
            return Json(query);
        }

        public JsonResult ItemSaledetails(string syear)
        {
            int saleyear = Convert.ToInt32(syear);
            List<SelectListItem> sales = new List<SelectListItem>();
            var query = (from d in (from d in (from ps in db.tblSalesDetails where ps.sale_date.Value.Year == saleyear
                                       group ps by new
                                       {
                                           saleMonth = (int?)SqlFunctions.DatePart("month", ps.sale_date)
                                       } into g
                                       select new
                                       {
                                           smonth = g.Key.saleMonth,
                                           salecount = (double?)g.Sum(p => p.invoice_amount)
                                       })
                                       select new
                                         {
                                            Column1 = d.smonth == 01 ? (System.Int64)d.salecount : 0,
                                            Column2 = d.smonth == 02 ? (System.Int64)d.salecount : 0,
                                            Column3 = d.smonth == 03 ? (System.Int64)d.salecount : 0,
                                            Column4 = d.smonth == 04 ? (System.Int64)d.salecount : 0,
                                            Column5 = d.smonth == 05 ? (System.Int64)d.salecount : 0,
                                            Column6 = d.smonth == 06 ? (System.Int64)d.salecount : 0,
                                            Column7 = d.smonth == 07 ? (System.Int64)d.salecount : 0,
                                            Column8 = d.smonth == 08 ? (System.Int64)d.salecount : 0,
                                            Column9 = d.smonth == 09 ? (System.Int64)d.salecount : 0,
                                            Column10 = d.smonth == 10 ? (System.Int64)d.salecount : 0,
                                            Column11 = d.smonth == 11 ? (System.Int64)d.salecount : 0,
                                            Column12 = d.smonth == 12 ? (System.Int64)d.salecount : 0,
                                            Dummy = "x"
                                         })
                                         group d by new { d.Dummy } into g
                                         select new
                                            {
                                                Jan = g.Sum(p => p.Column1),
                                                Feb = g.Sum(p => p.Column2),
                                                Mar = g.Sum(p => p.Column3),
                                                Apr = g.Sum(p => p.Column4),
                                                May = g.Sum(p => p.Column5),
                                                Jun = g.Sum(p => p.Column6),
                                                Jul = g.Sum(p => p.Column7),
                                                Aug = g.Sum(p => p.Column8),
                                                Sep = g.Sum(p => p.Column9),
                                                Oct = g.Sum(p => p.Column10),
                                                Nov = g.Sum(p => p.Column11),
                                                Dec = g.Sum(p => p.Column12)
                                            }).ToList();

            if (query.Count() > 0)
            {
                foreach (var v in query)
                {
                    sales.Add(new SelectListItem { Value = v.Jan.ToString() });
                    sales.Add(new SelectListItem { Value = v.Feb.ToString() });
                    sales.Add(new SelectListItem { Value = v.Mar.ToString() });
                    sales.Add(new SelectListItem { Value = v.Apr.ToString() });
                    sales.Add(new SelectListItem { Value = v.May.ToString() });
                    sales.Add(new SelectListItem { Value = v.Jun.ToString() });
                    sales.Add(new SelectListItem { Value = v.Jul.ToString() });
                    sales.Add(new SelectListItem { Value = v.Aug.ToString() });
                    sales.Add(new SelectListItem { Value = v.Sep.ToString() });
                    sales.Add(new SelectListItem { Value = v.Oct.ToString() });
                    sales.Add(new SelectListItem { Value = v.Nov.ToString() });
                    sales.Add(new SelectListItem { Value = v.Dec.ToString() });
                }
            }

            
            //return Json(new SelectList(states, "Value", "Text"));
            return Json(sales, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ItemSaledetailsold(string syear)
        {
            int saleyear = Convert.ToInt32(syear);
            List<SelectListItem> sales = new List<SelectListItem>();
            var query = (from d in (from d in (from ps in db.tblSalesDetailsolds
                                               where ps.sale_date.Value.Year == saleyear
                                               group ps by new
                                               {
                                                   saleMonth = (int?)SqlFunctions.DatePart("month", ps.sale_date)
                                               } into g
                                               select new
                                               {
                                                   smonth = g.Key.saleMonth,
                                                   salecount = (double?)g.Sum(p => p.invoice_amount)
                                               })
                                    select new
                                    {
                                        Column1 = d.smonth == 01 ? (System.Int64)d.salecount : 0,
                                        Column2 = d.smonth == 02 ? (System.Int64)d.salecount : 0,
                                        Column3 = d.smonth == 03 ? (System.Int64)d.salecount : 0,
                                        Column4 = d.smonth == 04 ? (System.Int64)d.salecount : 0,
                                        Column5 = d.smonth == 05 ? (System.Int64)d.salecount : 0,
                                        Column6 = d.smonth == 06 ? (System.Int64)d.salecount : 0,
                                        Column7 = d.smonth == 07 ? (System.Int64)d.salecount : 0,
                                        Column8 = d.smonth == 08 ? (System.Int64)d.salecount : 0,
                                        Column9 = d.smonth == 09 ? (System.Int64)d.salecount : 0,
                                        Column10 = d.smonth == 10 ? (System.Int64)d.salecount : 0,
                                        Column11 = d.smonth == 11 ? (System.Int64)d.salecount : 0,
                                        Column12 = d.smonth == 12 ? (System.Int64)d.salecount : 0,
                                        Dummy = "x"
                                    })
                         group d by new { d.Dummy } into g
                         select new
                         {
                             Jan = g.Sum(p => p.Column1),
                             Feb = g.Sum(p => p.Column2),
                             Mar = g.Sum(p => p.Column3),
                             Apr = g.Sum(p => p.Column4),
                             May = g.Sum(p => p.Column5),
                             Jun = g.Sum(p => p.Column6),
                             Jul = g.Sum(p => p.Column7),
                             Aug = g.Sum(p => p.Column8),
                             Sep = g.Sum(p => p.Column9),
                             Oct = g.Sum(p => p.Column10),
                             Nov = g.Sum(p => p.Column11),
                             Dec = g.Sum(p => p.Column12)
                         }).ToList();

            if (query.Count() > 0)
            {
                foreach (var v in query)
                {
                    sales.Add(new SelectListItem { Value = v.Jan.ToString() });
                    sales.Add(new SelectListItem { Value = v.Feb.ToString() });
                    sales.Add(new SelectListItem { Value = v.Mar.ToString() });
                    sales.Add(new SelectListItem { Value = v.Apr.ToString() });
                    sales.Add(new SelectListItem { Value = v.May.ToString() });
                    sales.Add(new SelectListItem { Value = v.Jun.ToString() });
                    sales.Add(new SelectListItem { Value = v.Jul.ToString() });
                    sales.Add(new SelectListItem { Value = v.Aug.ToString() });
                    sales.Add(new SelectListItem { Value = v.Sep.ToString() });
                    sales.Add(new SelectListItem { Value = v.Oct.ToString() });
                    sales.Add(new SelectListItem { Value = v.Nov.ToString() });
                    sales.Add(new SelectListItem { Value = v.Dec.ToString() });
                }
            }


            //return Json(new SelectList(states, "Value", "Text"));
            return Json(sales, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SalesReport()
        {
            if (Session["active"] != null)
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
                List<SelectListItem> category = new List<SelectListItem>();
                category.Add(new SelectListItem
                {
                    Text = "All Categories",
                    Value = "0"
                });
                category.Add(new SelectListItem
                {
                    Text = "Tyre",
                    Value = "1"
                });
                category.Add(new SelectListItem
                {
                    Text = "Tube",
                    Value = "2"
                });
                category.Add(new SelectListItem
                {
                    Text = "Tape",
                    Value = "3"
                });
                ViewBag.category = category;
                //  List<SelectListItem> catergory = new SelectList(db.tbItemCategories, "category_id", "category").ToList();
                // ViewBag.category = catergory;

                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        [HttpPost]
        public ActionResult SalesReport(string fdate, string tdate, string t,string c)
        {
            return RedirectToAction("GetSalesDetails", new { fromdate = fdate, todate = tdate, type = t,catergory=c });
        }

        public ActionResult StockValueReport()
        {
            try
                {
            if(Session["active"]!=null)
            {
                
                    List<SelectListItem> categoryAmount = new List<SelectListItem>();

                    double fulltot = 0.0;
                    var categorylist = db.tbItemCategories.ToList();
                    foreach (var c in categorylist)
                    {
                        double ctotal = 0.0;
                        var itemlist = (from s in db.StockViews
                                        join p in db.PriceList_ItemDtls on s.item_no equals p.item_no
                                        where s.category == c.category
                                        orderby s.category, s.itemname
                                        select new { s.item_no, s.itemname, s.new_balance, s.category, p.unit_price }).ToList();

                        foreach (var i in itemlist)
                        {

                            double totprice = (Convert.ToDouble(i.new_balance) * (Convert.ToDouble(i.unit_price.Trim())));
                            ctotal = ctotal + totprice;

                        }

                        categoryAmount.Add(new SelectListItem
                        {
                            Text = c.category,
                            Value = ctotal.ToString()
                        });
                        fulltot = fulltot + ctotal;
                    }
               
                ViewBag.cAmount = categoryAmount;
                ViewBag.fulltotal = fulltot;
                
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
            }
            catch (Exception e)
            {

            }
            return View();
        }

        public ActionResult BankSalesReport()
        {
            if (Session["active"] != null)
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
                List<SelectListItem> category = new List<SelectListItem>();
                category.Add(new SelectListItem
                {
                    Text = "All Banks",
                    Value = "0"
                });

                //category.AddRange(new SelectList(db.tbItemCategories, "category_id", "category"));

                category.Add(new SelectListItem
                {
                    Text = "HNB",
                    Value = "HNB"
                });
                category.Add(new SelectListItem
                {
                    Text = "Boc",
                    Value = "Boc"
                });
                category.Add(new SelectListItem
                {
                    Text = "Sampath",
                    Value = "Sampath"
                });
                ViewBag.category = category;
                ViewData["banks"] = category;



                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        public ActionResult SalesReport1()
        {
            if (Session["active"] != null)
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
                List<SelectListItem> category = new List<SelectListItem>();
                category.Add(new SelectListItem
                {
                    Text = "All Categories",
                    Value = "0"
                });

                category.AddRange(new SelectList(db.tbItemCategories, "category_id", "category"));

                List<SelectListItem> ptypes = new List<SelectListItem>();
                ptypes.Add(new SelectListItem
                {
                    Text = "All Types",
                    Value = "0"
                });
                ptypes.Add(new SelectListItem
                {
                    Text = "Cash",
                    Value = "Cash"
                });
                ptypes.Add(new SelectListItem
                {
                    Text = "Card",
                    Value = "Card"
                });
                ptypes.Add(new SelectListItem
                {
                    Text = "Credit",
                    Value = "Credit"
                });
                ViewBag.paytype = ptypes;
                ViewData["category"] = category;



                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        [HttpPost]
        public ActionResult SalesReport1(SaleReportData salesrdetails)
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
            List<SelectListItem> category = new List<SelectListItem>();
            category.Add(new SelectListItem
            {
                Text = "All Categories",
                Value = "0"
            });
            category.Add(new SelectListItem
            {
                Text = "Tyre",
                Value = "1"
            });
            category.Add(new SelectListItem
            {
                Text = "Tube",
                Value = "2"
            });
            category.Add(new SelectListItem
            {
                Text = "Tape",
                Value = "3"
            });
            ViewBag.category = category;
           // return RedirectToAction("GetSalesDetails",salesrdetails);
            return View(salesrdetails);
        }

        public ActionResult GetBankPaymentDetails(BankSalesReportData srdetails)
        {
            List<BankPaymentReportDtls> list = new List<BankPaymentReportDtls>();
            if (ModelState.IsValid)
            {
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

                DateTime fdate;
                DateTime tdate;
                string bank = srdetails.bank;
               // int rep_id = int.Parse(rep);
               // string customer = srdetails.customer;
                //int cust_id = int.Parse(customer);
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

                if (!srdetails.bank.Equals("") && !srdetails.rtype.Equals(""))
                {
                    if (srdetails.bank.Equals("0"))
                    {

                        //if (srdetails.ptype.Equals("All"))
                        //{
                            if (srdetails.rtype.Equals("DP"))
                            {
                                var o = from a in db.CustomerPaymentVws.OrderByDescending(b => b.payment_id)
                                        where a.pay_method.Equals("Cheque") && a.chequedue_date >= fdate && a.chequedue_date <= tdate
                                        select a;
                               // list.Add(new BankPaymentReportDtls { payment = o });
                                foreach (var i in o)
                                {
                                    //var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                    list.Add(new BankPaymentReportDtls { payment = i });
                                }
                            }
                            else if (srdetails.rtype.Equals("DO"))
                            {
                                var o = from a in db.CustomerPaymentVws.OrderByDescending(b => b.payment_id)
                                        where a.pay_method.Equals("Cheque") && a.chequedue_date == fdate
                                        select a;
                               // list.Add(new BankPaymentReportDtls { payment = o.ToList() });
                                foreach (var i in o)
                                {
                                    // var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                    list.Add(new BankPaymentReportDtls { payment = i });
                                }


                            }

                      
                    } // end of customer(0)check
                    else
                    {
                        if (srdetails.rtype.Equals("DP"))
                        {
                            var o = from a in db.CustomerPaymentVws.OrderByDescending(b => b.payment_id)
                                    where a.pay_method.Equals("Cheque") && a.bank_name.Equals(srdetails.bank) && a.chequedue_date >= fdate && a.chequedue_date <= tdate
                                    select a;
                            //list.Add(new BankPaymentReportDtls { payment = o.ToList() });
                            foreach (var i in o)
                            {
                                //var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                list.Add(new BankPaymentReportDtls { payment = i });
                            }
                        }
                        else if (srdetails.rtype.Equals("DO"))
                        {
                            var o = from a in db.CustomerPaymentVws.OrderByDescending(b => b.payment_id)
                                    where a.pay_method.Equals("Cheque") && a.bank_name.Equals(srdetails.bank) && a.chequedue_date == fdate
                                    select a;

                            foreach (var i in o)
                            {
                                // var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                list.Add(new BankPaymentReportDtls { payment = i });
                            }
                            //list.Add(new BankPaymentReportDtls { payment = o.ToList() });

                        }
                        

                        
                    }



                }//ent of cutom check

            }
            return View(list);
        }
        public ActionResult GetSalesDetails(SaleReportData srdetails)
        {
            if (Session["active"] != null)
            {
                List<SalesItemServicesReport> list = new List<SalesItemServicesReport>();

                if (ModelState.IsValid)
                {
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

                    DateTime fdate;
                    DateTime tdate;
                    string category = srdetails.catergory;
                    string ptype = srdetails.paytype;
                    int categoryid = int.Parse(category);
                    if (srdetails.fromdate != null)
                    {
                        fdate = Convert.ToDateTime(srdetails.fromdate).Date;
                    }
                    else
                    {
                        fdate = Convert.ToDateTime("1/1/1999");
                    }

                    if (srdetails.todate != null)
                    {
                        tdate = Convert.ToDateTime(srdetails.todate).Date;
                    }
                    else
                    {
                        tdate = Convert.ToDateTime("1/1/1999");
                    }



                    if (!srdetails.rtype.Equals(""))
                    {
                        if (srdetails.catergory.Equals("0") && srdetails.paytype.Equals("0"))
                        {
                            var data = (from i in db.SaleItemViews
                                        select new
                                        {
                                            item_category = i.item_category,
                                            //  item_brand = i.item_brand,
                                            qty_issued = i.qty_issued,
                                            total = i.total,
                                            sale_date = i.sale_date,
                                            //  brand = i.brand,
                                            category = i.category,
                                            itemname = i.item_name,
                                            sale_type =i.sale_type
                                        }).ToList();
                            var data1 = (from s in db.SaleServicesViews
                                         select new
                                         {
                                             item_category = s.item_category,
                                             item_brand = s.service_id,
                                             salecount = s.qty,
                                             saletotal = s.total,
                                             brand = s.service,
                                             category = s.category,
                                             sale_date = s.sale_date,
                                             itemname = s.itemname
                                         }).ToList();

                            if (srdetails.rtype.Equals("DP"))
                            {



                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.sale_date).Date >= fdate && Convert.ToDateTime(d.sale_date).Date <= tdate
                                        group d by new
                                        {
                                            d.sale_date,
                                            d.item_category,
                                            // d.item_brand,
                                            //d.brand,
                                            d.category,
                                            d.itemname,
                                            d.sale_type
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            // item_brand = (Int32)g.Key.item_brand,
                                            salecount = (float)g.Sum(p => p.qty_issued),
                                            saletotal = (float)g.Sum(p => p.total),
                                            //brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname,
                                            sale_type = g.Key.sale_type
                                        }
                                       ).Union
                                       (from t in data1
                                        where
                                           Convert.ToDateTime(t.sale_date).Date >= fdate && Convert.ToDateTime(t.sale_date).Date <= tdate
                                        group t by new
                                        {
                                            t.sale_date,
                                            t.item_category,
                                            t.item_brand,
                                            t.brand,
                                            t.category,
                                            t.itemname,
                                            
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            item_brand = (Int32?)null,
                                            salecount = (float)g.Sum(p => p.salecount),
                                            saletotal = (float)g.Sum(p => p.saletotal),
                                            brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname
                                        }
                                       ).ToList();
                            }
                            else if (srdetails.rtype.Equals("DO"))
                            {

                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.sale_date).Date == fdate
                                        group d by new
                                        {
                                            d.sale_date,
                                            d.item_category,
                                            //  d.item_brand,
                                            // d.brand,
                                            d.category,
                                            d.itemname,
                                            d.sale_type
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            //   item_brand = (Int32)g.Key.item_brand,
                                            salecount = (float)g.Sum(p => p.qty_issued),
                                            saletotal = (float)g.Sum(p => p.total),
                                            // brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname,
                                            sale_type = g.Key.sale_type
                                        }
                                       ).Union
                                       (from t in data1
                                        where
                                           Convert.ToDateTime(t.sale_date).Date == fdate
                                        group t by new
                                        {
                                            t.sale_date,
                                            t.item_category,
                                            t.item_brand,
                                            t.brand,
                                            t.category,
                                            t.itemname
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            item_brand = (Int32?)null,
                                            salecount = (float)g.Sum(p => p.salecount),
                                            saletotal = (float)g.Sum(p => p.saletotal),
                                            brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname
                                        }
                                       ).ToList();
                            }
                        }
                        else if (srdetails.catergory.Equals("0") && !srdetails.paytype.Equals("0"))
                        {
                            var data = (from i in db.SaleItemViews
                                        where i.sale_type==ptype
                                        select new
                                        {
                                            item_category = i.item_category,
                                            //  item_brand = i.item_brand,
                                            qty_issued = i.qty_issued,
                                            total = i.total,
                                            sale_date = i.sale_date,
                                            //  brand = i.brand,
                                            category = i.category,
                                            itemname = i.item_name,
                                            sale_type = i.sale_type
                                        }).ToList();
                            var data1 = (from s in db.SaleServicesViews
                                         select new
                                         {
                                             item_category = s.item_category,
                                             item_brand = s.service_id,
                                             salecount = s.qty,
                                             saletotal = s.total,
                                             brand = s.service,
                                             category = s.category,
                                             sale_date = s.sale_date,
                                             itemname = s.itemname
                                         }).ToList();

                            if (srdetails.rtype.Equals("DP"))
                            {



                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.sale_date).Date >= fdate && Convert.ToDateTime(d.sale_date).Date <= tdate
                                        group d by new
                                        {
                                            d.sale_date,
                                            d.item_category,
                                            // d.item_brand,
                                            //d.brand,
                                            d.category,
                                            d.itemname,
                                            d.sale_type
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            // item_brand = (Int32)g.Key.item_brand,
                                            salecount = (float)g.Sum(p => p.qty_issued),
                                            saletotal = (float)g.Sum(p => p.total),
                                            //brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname,
                                            sale_type = g.Key.sale_type
                                        }
                                       ).Union
                                       (from t in data1
                                        where
                                           Convert.ToDateTime(t.sale_date).Date >= fdate && Convert.ToDateTime(t.sale_date).Date <= tdate
                                        group t by new
                                        {
                                            t.sale_date,
                                            t.item_category,
                                            t.item_brand,
                                            t.brand,
                                            t.category,
                                            t.itemname,

                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            item_brand = (Int32?)null,
                                            salecount = (float)g.Sum(p => p.salecount),
                                            saletotal = (float)g.Sum(p => p.saletotal),
                                            brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname
                                        }
                                       ).ToList();
                            }
                            else if (srdetails.rtype.Equals("DO"))
                            {

                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.sale_date).Date == fdate
                                        group d by new
                                        {
                                            d.sale_date,
                                            d.item_category,
                                            //  d.item_brand,
                                            // d.brand,
                                            d.category,
                                            d.itemname,
                                            d.sale_type
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            //   item_brand = (Int32)g.Key.item_brand,
                                            salecount = (float)g.Sum(p => p.qty_issued),
                                            saletotal = (float)g.Sum(p => p.total),
                                            // brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname,
                                            sale_type = g.Key.sale_type
                                        }
                                       ).Union
                                       (from t in data1
                                        where
                                           Convert.ToDateTime(t.sale_date).Date == fdate
                                        group t by new
                                        {
                                            t.sale_date,
                                            t.item_category,
                                            t.item_brand,
                                            t.brand,
                                            t.category,
                                            t.itemname
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            item_brand = (Int32?)null,
                                            salecount = (float)g.Sum(p => p.salecount),
                                            saletotal = (float)g.Sum(p => p.saletotal),
                                            brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname
                                        }
                                       ).ToList();
                            }

                        }
                        else if (!srdetails.catergory.Equals("0") && srdetails.paytype.Equals("0"))
                        {

                            var data = (from i in db.SaleItemViews
                                        where i.item_category == categoryid
                                        select new
                                        {
                                            item_category = i.item_category,
                                            //   item_brand = i.item_brand,
                                            qty_issued = i.qty_issued,
                                            total = i.total,
                                            sale_date = i.sale_date,
                                            // brand = i.brand,
                                            category = i.category,
                                            itemname = i.item_name,
                                            sale_type = i.sale_type
                                        }).ToList();

                            var data1 = (from s in db.SaleServicesViews
                                         select new
                                         {
                                             item_category = s.item_category,
                                             item_brand = s.service_id,
                                             salecount = s.qty,
                                             saletotal = s.total,
                                             brand = s.service,
                                             category = s.category,
                                             sale_date = s.sale_date,
                                             itemname = s.itemname
                                         }).ToList();
                            if (srdetails.rtype.Equals("DP"))
                            {



                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.sale_date).Date >= fdate && Convert.ToDateTime(d.sale_date).Date <= tdate
                                        group d by new
                                        {
                                            d.sale_date,
                                            d.item_category,
                                            //   d.item_brand,
                                            // d.brand,
                                            d.category,
                                            d.itemname,
                                            d.sale_type
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            //  item_brand = (Int32)g.Key.item_brand,
                                            salecount = (float)g.Sum(p => p.qty_issued),
                                            saletotal = (float)g.Sum(p => p.total),
                                            //brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname,
                                            sale_type=g.Key.sale_type
                                        }
                                       ).Union
                                       (from t in data1
                                        where
                                           Convert.ToDateTime(t.sale_date).Date >= fdate && Convert.ToDateTime(t.sale_date).Date <= tdate
                                        group t by new
                                        {
                                            t.sale_date,
                                            t.item_category,
                                            t.item_brand,
                                            t.brand,
                                            t.category,
                                            t.itemname
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            item_brand = (Int32?)null,
                                            salecount = (float)g.Sum(p => p.salecount),
                                            saletotal = (float)g.Sum(p => p.saletotal),
                                            brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname
                                        }
                                       ).ToList();
                            }
                            else if (srdetails.rtype.Equals("DO"))
                            {

                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.sale_date).Date == fdate
                                        group d by new
                                        {
                                            d.sale_date,
                                            d.item_category,
                                            //   d.item_brand,
                                            // d.brand,
                                            d.category,
                                            d.itemname,
                                            d.sale_type
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            //   item_brand = (Int32)g.Key.item_brand,
                                            salecount = (float)g.Sum(p => p.qty_issued),
                                            saletotal = (float)g.Sum(p => p.total),
                                            // brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname,
                                            sale_type=g.Key.sale_type

                                        }
                                       ).Union
                                       (from t in data1
                                        where
                                           Convert.ToDateTime(t.sale_date) == fdate
                                        group t by new
                                        {
                                            t.sale_date,
                                            t.item_category,
                                            t.item_brand,
                                            t.brand,
                                            t.category,
                                            t.itemname
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            item_brand = (Int32?)null,
                                            salecount = (float)g.Sum(p => p.salecount),
                                            saletotal = (float)g.Sum(p => p.saletotal),
                                            brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname
                                        }
                                       ).ToList();
                            }
                        }
                        else if (!srdetails.catergory.Equals("0") && !srdetails.paytype.Equals("0"))
                        {
                            var data = (from i in db.SaleItemViews
                                        where i.item_category == categoryid && i.sale_type==ptype
                                        select new
                                        {
                                            item_category = i.item_category,
                                            //   item_brand = i.item_brand,
                                            qty_issued = i.qty_issued,
                                            total = i.total,
                                            sale_date = i.sale_date,
                                            // brand = i.brand,
                                            category = i.category,
                                            itemname = i.item_name,
                                            sale_type = i.sale_type
                                        }).ToList();

                            var data1 = (from s in db.SaleServicesViews
                                         select new
                                         {
                                             item_category = s.item_category,
                                             item_brand = s.service_id,
                                             salecount = s.qty,
                                             saletotal = s.total,
                                             brand = s.service,
                                             category = s.category,
                                             sale_date = s.sale_date,
                                             itemname = s.itemname
                                         }).ToList();
                            if (srdetails.rtype.Equals("DP"))
                            {



                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.sale_date).Date >= fdate && Convert.ToDateTime(d.sale_date).Date <= tdate
                                        group d by new
                                        {
                                            d.sale_date,
                                            d.item_category,
                                            //   d.item_brand,
                                            // d.brand,
                                            d.category,
                                            d.itemname,
                                            d.sale_type
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            //  item_brand = (Int32)g.Key.item_brand,
                                            salecount = (float)g.Sum(p => p.qty_issued),
                                            saletotal = (float)g.Sum(p => p.total),
                                            //brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname,
                                            sale_type = g.Key.sale_type
                                        }
                                       ).Union
                                       (from t in data1
                                        where
                                           Convert.ToDateTime(t.sale_date).Date >= fdate && Convert.ToDateTime(t.sale_date).Date <= tdate
                                        group t by new
                                        {
                                            t.sale_date,
                                            t.item_category,
                                            t.item_brand,
                                            t.brand,
                                            t.category,
                                            t.itemname
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            item_brand = (Int32?)null,
                                            salecount = (float)g.Sum(p => p.salecount),
                                            saletotal = (float)g.Sum(p => p.saletotal),
                                            brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname
                                        }
                                       ).ToList();
                            }
                            else if (srdetails.rtype.Equals("DO"))
                            {

                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.sale_date).Date == fdate
                                        group d by new
                                        {
                                            d.sale_date,
                                            d.item_category,
                                            //   d.item_brand,
                                            // d.brand,
                                            d.category,
                                            d.itemname,
                                            d.sale_type
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            //   item_brand = (Int32)g.Key.item_brand,
                                            salecount = (float)g.Sum(p => p.qty_issued),
                                            saletotal = (float)g.Sum(p => p.total),
                                            // brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname,
                                            sale_type = g.Key.sale_type

                                        }
                                       ).Union
                                       (from t in data1
                                        where
                                           Convert.ToDateTime(t.sale_date) == fdate
                                        group t by new
                                        {
                                            t.sale_date,
                                            t.item_category,
                                            t.item_brand,
                                            t.brand,
                                            t.category,
                                            t.itemname
                                        } into g
                                        select new SalesItemServicesReport()
                                        {
                                            item_category = (Int32)g.Key.item_category,
                                            item_brand = (Int32?)null,
                                            salecount = (float)g.Sum(p => p.salecount),
                                            saletotal = (float)g.Sum(p => p.saletotal),
                                            brand = g.Key.brand,
                                            category = g.Key.category,
                                            sale_date = Convert.ToDateTime(g.Key.sale_date),
                                            itemname = g.Key.itemname
                                        }
                                       ).ToList();
                            }

                        }





                    }

                    foreach(var c in list)
                    {
                        if (c.sale_type.Equals("Card"))
                        {
                            var tmt = ((c.saletotal * 3)/100);
                            c.saletotal = c.saletotal - tmt;
                        }
                    }
                }
                return View(list);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        public ActionResult PaymentReport()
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

            List<SelectListItem> salesrep = new List<SelectListItem>();
            salesrep.Add(new SelectListItem
            {
                Text = "All SalesReps",
                Value = "0"
            });

            salesrep.AddRange(new SelectList(db.tblSalesReps, "rep_id", "first_name"));

            //category.Add(new SelectListItem
            //{
            //    Text = "Tyre",
            //    Value = "1"
            //});
            //category.Add(new SelectListItem
            //{
            //    Text = "Tube",
            //    Value = "2"
            //});
            //category.Add(new SelectListItem
            //{
            //    Text = "Tape",
            //    Value = "3"
            //});
            // ViewBag.category = category;
            ViewData["salesrep"] = salesrep;



            return View();
        }

        public ActionResult GetPaymentRptDetails(PaymentReportData srdetails)
        {
            List<PaymentInvoiceReportDtls> list = new List<PaymentInvoiceReportDtls>();

            if (ModelState.IsValid)
            {

                DateTime fdate;
                DateTime tdate;
                string rep = srdetails.salesrep;
                int rep_id = int.Parse(rep);
                string customer = srdetails.customer.Trim();
                int cust_id = int.Parse(customer);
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

                if (!srdetails.salesrep.Equals("") && !srdetails.customer.Equals("") && !srdetails.ptype.Equals("") && !srdetails.rtype.Equals(""))
                {
                    if (srdetails.salesrep.Trim().Equals("0"))
                    {
                        if (srdetails.customer.Trim().Equals("0"))
                        {

                            if (srdetails.ptype.Trim().Equals("All"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.sale_date >= fdate && a.sale_date <= tdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.sale_date == fdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }

                            }//end of ptype(0)
                            else
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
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
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.cust_id == cust_id && a.sale_date >= fdate && a.sale_date <= tdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.cust_id == cust_id && a.sale_date == fdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }

                            }//end of ptype(0)
                            else
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }


                            }//end of ptype(0)
                        }//end cus

                    }//end rep
                    else
                    {
                        // if (srdetails.salesrep.Trim().Equals("0"))
                        //{
                        if (srdetails.customer.Trim().Equals("0"))
                        {

                            if (srdetails.ptype.Trim().Equals("All"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.sale_date >= fdate && a.sale_date <= tdate && a.rep_id.Equals(srdetails.salesrep)
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.sale_date == fdate && a.rep_id.Equals(srdetails.salesrep)
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }

                            }//end of ptype(0)
                            else
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate && a.rep_id.Equals(srdetails.salesrep)
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate && a.rep_id.Equals(srdetails.salesrep)
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }
                            } //end ptype check


                        } // end of customer(0)check
                        // }
                        else
                        {

                            if (srdetails.ptype.Trim().Equals("All"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.cust_id == cust_id && a.sale_date >= fdate && a.sale_date <= tdate && a.rep_id.Equals(srdetails.salesrep)
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.cust_id == cust_id && a.sale_date == fdate && a.rep_id.Equals(srdetails.salesrep)
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }

                            }//end of ptype(0)
                            else
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate && a.rep_id.Equals(srdetails.salesrep)
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    var o = from a in db.RepCustomerSaleDtlsVws.OrderByDescending(b => b.sales_id)
                                            where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate && a.rep_id.Equals(srdetails.salesrep)
                                            select a;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblPaymentDetails.Where(a => a.invoice_no.Equals(i.sales_id)).ToList();
                                        list.Add(new PaymentInvoiceReportDtls { invoice = i, paymentDetails = od });
                                    }


                                }


                            }//end of ptype(0)
                        }//end else customer

                    }//ent of rep check

                //}//end rep else



                }
            }
            return View(list);
        }

        public ActionResult OutstandingReport()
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

            List<SelectListItem> salesrep = new List<SelectListItem>();
            salesrep.Add(new SelectListItem
            {
                Text = "All SalesReps",
                Value = "0"
            });

            salesrep.AddRange(new SelectList(db.tblSalesReps, "rep_id", "first_name"));

            //category.Add(new SelectListItem
            //{
            //    Text = "Tyre",
            //    Value = "1"
            //});
            //category.Add(new SelectListItem
            //{
            //    Text = "Tube",
            //    Value = "2"
            //});
            //category.Add(new SelectListItem
            //{
            //    Text = "Tape",
            //    Value = "3"
            //});
            // ViewBag.category = category;
            ViewData["salesrep"] = salesrep;



            return View();
        }

        public ActionResult GetOutstandingRptDetails(PaymentReportData srdetails)
        {
            List<OutstandingRptDetails> list = new List<OutstandingRptDetails>();

            if (ModelState.IsValid)
            {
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

                DateTime fdate;
                DateTime tdate;
                string rep = srdetails.salesrep;
                int rep_id = int.Parse(rep);
                string customer = srdetails.customer.Trim();
                int cust_id = int.Parse(customer);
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



                if (!srdetails.salesrep.Equals("") && !srdetails.customer.Equals("") && !srdetails.ptype.Equals("") && !srdetails.rtype.Equals(""))
                {
                    if (srdetails.salesrep.Trim().Equals("0"))
                    {
                        if (srdetails.customer.Trim().Equals("0"))
                        {

                            if (srdetails.ptype.Trim().Equals("All"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a);
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                           // where q.Due_amount > 0 
                                            select q;

                                    // list.Add(o);
                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.sale_date == fdate
                                    //        select a);
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                           // where q.Due_amount > 0 
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.sale_date == fdate).ToList();

                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }

                            }//end of ptype(0)
                            else if(srdetails.ptype.Trim().Equals("Paid"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a);

                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.Due_amount == 0 
                                            select q;


                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                    //        select a);

                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.Due_amount == 0 
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                            } //end ptype check
                            else if (srdetails.ptype.Trim().Equals("Due"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a);

                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.Due_amount > 0
                                            select q;


                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                    //        select a);

                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.Due_amount > 0
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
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
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a);
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.sale_date == fdate
                                    //        select a);
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }

                            }//end of ptype(0)
                            else if(srdetails.rtype.Trim().Equals("Paid"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a).ToList();
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id && q.Due_amount==0
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                    //        select a).ToList();
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id && q.Due_amount==0
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }


                            }//end of ptype(0)
                            else if (srdetails.rtype.Trim().Equals("Due"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a).ToList();
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id && q.Due_amount > 0
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                    //        select a).ToList();
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id && q.Due_amount > 0
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }


                            }
                        }// end customer
                    }
                    else
                    {
                        if (srdetails.customer.Trim().Equals("0"))
                        {

                            if (srdetails.ptype.Trim().Equals("All"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a);
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.rep_id.Equals(srdetails.salesrep)
                                            select q;

                                    // list.Add(o);
                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.sale_date == fdate
                                    //        select a);
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.rep_id.Equals(srdetails.salesrep)
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.sale_date == fdate).ToList();

                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }

                            }//end of ptype(0)
                            else if(srdetails.ptype.Trim().Equals("Paid"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a);

                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.Due_amount == 0 && q.rep_id.Equals(srdetails.salesrep)
                                            select q;


                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                    //        select a);

                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.Due_amount == 0 && q.rep_id.Equals(srdetails.salesrep)
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                            } //end ptype check
                            else if(srdetails.ptype.Trim().Equals("Due"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a);

                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.Due_amount > 0 && q.rep_id.Equals(srdetails.salesrep)
                                            select q;


                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                    //        select a);

                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.Due_amount > 0 && q.rep_id.Equals(srdetails.salesrep)
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                            } //end

                        } // end of customer(0)check
                        else
                        {

                            if (srdetails.ptype.Trim().Equals("All"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a);
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }
                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.sale_date == fdate
                                    //        select a);
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }

                            }//end of ptype(0)
                            else if(srdetails.ptype.Trim().Equals("Paid"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a).ToList();
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id && q.Due_amount==0
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                    //        select a).ToList();
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id && q.Due_amount==0
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }


                            }//end of ptype(0)
                            else if(srdetails.ptype.Trim().Equals("Due"))
                            {
                                if (srdetails.rtype.Trim().Equals("DP"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate
                                    //        select a).ToList();
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id && q.Due_amount>0
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date >= fdate && a.sale_date <= tdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }
                                else if (srdetails.rtype.Trim().Equals("DO"))
                                {
                                    //var o = (from a in db.RepCustomerSaleDtlsVw.OrderByDescending(b => b.sales_id)
                                    //        where a.cust_id == cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate
                                    //        select a).ToList();
                                    var o = from q in db.tbCustomers.OrderBy(b => b.Cusname)
                                            where q.cust_id == cust_id && q.Due_amount>0
                                            select q;

                                    foreach (var i in o)
                                    {
                                        var od = db.tblSalesDetails.Where(a => a.cust_id == i.cust_id && a.invoice_status.Equals(srdetails.ptype) && a.sale_date == fdate).ToList();
                                        if (od.Count != 0)
                                        {
                                            list.Add(new OutstandingRptDetails { customer = i, salesDetails = od });
                                        }
                                    }


                                }


                            }//end of ptype(0)
                        }// end customer

                    }

                }//ent of cutom check





                //}
            }
            return View(list);
        }
        //public ActionResult Report(List<SalesItemServicesReport> list)
        //{
        //    LocalReport lr = new LocalReport();
        //    string path = Path.Combine(Server.MapPath("~/Report"), "SalesReport.rdlc");
        //    if (System.IO.File.Exists(path))
        //    {
        //        lr.ReportPath = path;
        //    }
        //    else
        //    {
        //        return View("SalesReport1");
        //    }


        //    ReportDataSource rd = new ReportDataSource("SalesDataSet", list);
        //    lr.DataSources.Add(rd);
        //    string reportType = "PDF";
        //    string mimeType;
        //    string encoding;
        //    string fileNameExtension;

        //    string deviceInfo = "<DeviceInfo>" +
        //                         "  <OutputFormat>" + "PDF" + "</OutputFormat>" +
        //                         "  <PageWidth>8.5in</PageWidth>" +
        //                         "  <PageHeight>11in</PageHeight>" +
        //                         "  <MarginTop>0.5in</MarginTop>" +
        //                         "  <MarginLeft>1in</MarginLeft>" +
        //                         "  <MarginRight>1in</MarginRight>" +
        //                         "  <MarginBottom>0.5in</MarginBottom>" +
        //                         "</DeviceInfo>";

        //    Warning[] warnings;
        //    string[] streams;
        //    byte[] renderedBytes;

        //    renderedBytes = lr.Render(
        //        reportType,
        //        deviceInfo,
        //        out mimeType,
        //        out encoding,
        //        out fileNameExtension,
        //        out streams,
        //        out warnings);
        //    return File(renderedBytes, mimeType);
        //}

        //public ActionResult GetSalesInvoices(int? page)
        //{


        //    //var s = result;
        //    // var item = db.tblSalesDetails.Where(s=>s.invoice_status=="Approved").OrderByDescending(c=>c.sale_date).ToPagedList(pageNumber: page ?? 1, pageSize: 20);
        //    var item = db.tblSalesDetails.OrderByDescending(c => c.sale_date).ToPagedList(pageNumber: page ?? 1, pageSize: 20);

        //    //var item = result.ToPagedList(pageNumber: page ?? 1, pageSize: 20);

        //    return View(item);
        //}

        public ActionResult GetSalesInvoices(int page = 1, string sort = "sale_date", string sortdir = "desc", string search = "")
        {
            if (Session["active"] != null)
            {
                int pageSize = 10;
                int totalRecord = 0;
                if (page < 1) page = 1;
                int skip = (page * pageSize) - pageSize;
                List<ItemSales> data = new List<ItemSales>();
                data = GetInvoices(search, sort, sortdir, skip, pageSize, out totalRecord);
                ViewBag.TotalRows = totalRecord;
                ViewBag.search = search;
                return View(data.ToPagedList(pageNumber: page, pageSize: pageSize));
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }
        public List<ItemSales> GetInvoices(string search, string sort, string sortdir, int skip, int pageSize, out int totalRecord)
        {
           
            if (search.Equals(null))
            {
                var v = (from a in db.tblSalesDetails
                         select new ItemSales { sales_id=a.sales_id,sale_date=a.sale_date,invoice_status=a.invoice_status,sale_type=a.sale_type});
                totalRecord = v.Count();
                v = v.OrderBy(sort + " " + sortdir);
                //if (pageSize > 0)
                //{
                //    v = v.Skip(skip).Take(pageSize);
                //}

                return v.ToList();
            }
            else
            {
               var v = (from a in db.tblSalesDetails
                         where a.sales_id.Contains(search)
                         select new ItemSales { sales_id = a.sales_id, sale_date = a.sale_date, invoice_status = a.invoice_status,sale_type=a.sale_type });
                // select new tblSalesDetail { sales_id= a.sales_id,tbCustomer= a.tbCustomer,sale_date=a.sale_date,invoice_status=a.invoice_status,approve_status=a.approve_status });
                //||
                // a.tblSalesRep.first_name.Contains(search) ||
                // a.tbCustomer.Cusname.Contains(search) ||
                //  a.approve_status.Contains(search) ||
                // a.invoice_status.Contains(search)
                //  select a);
                totalRecord = v.Count();
                v = v.OrderBy(sort + " " + sortdir);
                //if (pageSize > 0)
                //{
                //    v = v.Skip(skip).Take(pageSize);
                //}

                return v.ToList();
            }
           
        }

        public ActionResult GetSalesInvoicesold(int page = 1, string sort = "sale_date", string sortdir = "desc", string search = "")
        {
            if (Session["active"] != null)
            {
                int pageSize = 10;
                int totalRecord = 0;
                if (page < 1) page = 1;
                int skip = (page * pageSize) - pageSize;
                List<ItemSales> data = new List<ItemSales>();
                data = GetInvoicesold(search, sort, sortdir, skip, pageSize, out totalRecord);
                ViewBag.TotalRows = totalRecord;
                ViewBag.search = search;
                return View(data.ToPagedList(pageNumber: page, pageSize: pageSize));
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }
        public List<ItemSales> GetInvoicesold(string search, string sort, string sortdir, int skip, int pageSize, out int totalRecord)
        {

            if (search.Equals(null))
            {
                var v = (from a in db.tblSalesDetailsolds
                         select new ItemSales { sales_id = a.sales_id, sale_date = a.sale_date, invoice_status = a.invoice_status, sale_type = a.sale_type });
                totalRecord = v.Count();
                v = v.OrderBy(sort + " " + sortdir);
                //if (pageSize > 0)
                //{
                //    v = v.Skip(skip).Take(pageSize);
                //}

                return v.ToList();
            }
            else
            {
                var v = (from a in db.tblSalesDetailsolds
                         where a.sales_id.Contains(search)
                         select new ItemSales { sales_id = a.sales_id, sale_date = a.sale_date, invoice_status = a.invoice_status, sale_type = a.sale_type });
                // select new tblSalesDetail { sales_id= a.sales_id,tbCustomer= a.tbCustomer,sale_date=a.sale_date,invoice_status=a.invoice_status,approve_status=a.approve_status });
                //||
                // a.tblSalesRep.first_name.Contains(search) ||
                // a.tbCustomer.Cusname.Contains(search) ||
                //  a.approve_status.Contains(search) ||
                // a.invoice_status.Contains(search)
                //  select a);
                totalRecord = v.Count();
                v = v.OrderBy(sort + " " + sortdir);
                //if (pageSize > 0)
                //{
                //    v = v.Skip(skip).Take(pageSize);
                //}

                return v.ToList();
            }

            }

            public ActionResult GetTobeApprovedInvoices(int? page)
        {


            //var s = result;
            var item = db.tblSalesDetails.Where(s => s.approve_status == "Pending").OrderByDescending(c => c.sale_date).ToPagedList(pageNumber: page ?? 1, pageSize: 20);
            //var item = result.ToPagedList(pageNumber: page ?? 1, pageSize: 20);

            return View(item);
        }

       

        public ActionResult InvoiceApprove(string saleid)
        {

            double ftotal = 0.0;
            double ptotal = 0.0;
            ViewData["SalesRep"] = new SelectList(db.tblSalesReps, "rep_id", "first_name");
            ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category");
            ViewData["brand_id"] = new SelectList(db.tbBrands, "brandId", "brand");
            // ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type",0);
            ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
            ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");
            ItemSales salesdetails = new ItemSales();
            List<ItemServicesSaleDetails> saleitems = new List<ItemServicesSaleDetails>();
            List<ItemPaymentDtls> paymentItems = new List<ItemPaymentDtls>();

            saleitems = (from i in db.SaleItemViews.Where(x => x.sales_id.Equals(saleid))
                         //select new ItemServicesSaleDetails() { item_no = i.item_no, item_name = (i.brand + i.item_name), qty_issued = ((float)i.qty_issued), unit_price = ((float)i.unit_price), total = ((float)i.total) })
                         select new ItemServicesSaleDetails() { item_no = i.item_no, item_name = (i.item_name), qty_issued = ((float)i.qty_issued), unit_price = ((float)i.unit_price), total = ((float)i.total) })
                         .Union
                         (from s in db.SaleServicesViews.Where(y => y.sales_id == saleid)
                          select new ItemServicesSaleDetails() { item_no = s.service_id, item_name = s.itemname, qty_issued = ((float)s.qty), unit_price = ((float)s.unit_price), total = ((float)s.total) }).ToList();



            salesdetails = (from n in db.tblSalesDetails
                            join r in db.tblSalesReps on n.rep_id equals r.rep_id
                            join c in db.tbCustomers on n.cust_id equals c.cust_id
                            where n.sales_id == saleid
                            select new ItemSales { sales_id = n.sales_id, rep_id = n.rep_id, rep_name = r.first_name, cust_id = n.cust_id, custname = c.Cusname, cust_address = n.cust_address,sale_date = n.sale_date, sale_type = n.sale_type, invoice_amount = (float)n.invoice_amount, tax = (float)n.tax_amount,paid_amount=(float)n.paid_amount,balance = (float)n.due_amount }).FirstOrDefault();

            paymentItems = (from p in db.tblPaymentDetails
                            where p.invoice_no == saleid
                            select new ItemPaymentDtls { pay_amount = p.pay_amount, pay_method = p.pay_method, bank_name = p.bank_name, cheque_no = p.cheque_no, chequedue_date = p.chequedue_date, payment_date = p.payment_date,invoice_amount=p.invoice_amount,balance_amount=p.balance_amount,remarks=p.remarks,referance_no=p.referance_no }).ToList();

            salesdetails.SaleItemDetails = saleitems;
            salesdetails.PaymentDetails = paymentItems;

            foreach (var i in saleitems)
            {
                ftotal = ftotal + i.total;
            }

            foreach (var j in paymentItems)
            {
                ptotal = ptotal +(Double)j.pay_amount;
            }

            ViewBag.FullTotal = ftotal;
            ViewBag.FullPayTotal = ptotal;

            return View(salesdetails);
        }

        [HttpPost]
        public ActionResult InvoiceApprove(ItemSales O)
        {
            if (ModelState.IsValid)
            {
                //db.Entry(O).State = EntityState.Modified;
                //db.SaveChanges();
                int customerId=0;
               // var memberId = WebSecurity.GetUserId(User.Identity.Name);

                if (O.invoice_status.Equals("Approved"))
                {
                   tblSalesDetail saledtls = db.tblSalesDetails.Where(s => s.sales_id.Equals(O.sales_id)).First();

                   if (saledtls != null)
                   {
                       customerId =(Int32)(saledtls.cust_id);
                       saledtls.approve_status = O.invoice_status;
                       saledtls.approved_date = DateTime.Now;
                       saledtls.approved_by = User.Identity.Name.ToString(); //memberId.ToString();
                       db.Entry(saledtls).State = EntityState.Modified;
                       db.SaveChanges();
                   }

                  List<tblPaymentDetail> pmtdtls = db.tblPaymentDetails.Where(n => n.invoice_no.Equals(O.sales_id) && n.pay_status.Equals("PA")).ToList();

                   foreach (var p in pmtdtls)
                   {
                       p.pay_status = "P";
                       db.Entry(p).State = EntityState.Modified;
                       db.SaveChanges();
                   }

                   tbCustomer customer = db.tbCustomers.Where(c => c.cust_id == customerId).First();

                   if (customer != null)
                   {
                       customer.Due_amount =customer.Due_amount+ saledtls.due_amount;
                       db.Entry(customer).State = EntityState.Modified;
                       db.SaveChanges();
                   }

                   List<tblSalesItemDetail> saleitems = db.tblSalesItemDetails.Where(s => s.sales_id.Equals(O.sales_id)).ToList();
                    foreach (var i in saleitems)
                    {
                        //if (i.item_no.ToLower().Contains("CI".ToLower()))
                        //{
                            //Double total = ((Double)i.unit_price) * ((Int32)i.qty_issued);
                            //var itemdetails = new tblSalesItemDetail { sales_id = O.sales_id, item_no = i.item_no, qty_issued = ((Int32)i.qty_issued), unit_price = i.unit_price, total = total };


                            ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
                                                            where s.item_no == i.item_no
                                                            select s).First();
                            var balanceqty = stockbalance.new_balance;
                            var newbalance = (Int32)balanceqty - (Int32)i.qty_issued;
                            if (newbalance >= 0)
                            {

                                var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "OUT", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = ((Int32)i.qty_issued), balance_qty = newbalance };
                                db.ItemTransactions.Add(transactions);
                                db.SaveChanges();

                                ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
                                if (d != null)
                                {
                                    var pbalance = d.new_balance;

                                    d.new_balance = (Int32)newbalance;
                                    d.prev_balance = (Int32)pbalance;
                                    d.trn_qty = (Int32)i.qty_issued;
                                    d.trn_date = DateTime.Now;

                                    db.Entry(d).State = EntityState.Modified;
                                    db.SaveChanges();
                                }
                            }
                       // }
                    }

                }

               return RedirectToAction("GetTobeApprovedInvoices");
            }
            return View(O);
        }

        public ActionResult PaymentDetails(string saleid)
        {
            double ftotal = 0.0;
            double ptotal = 0.0;
            ItemSales salesdetails = new ItemSales();
            List<ItemPaymentDtls> paymentItems = new List<ItemPaymentDtls>();

            salesdetails = (from n in db.tblSalesDetails
                           // join r in db.tblSalesReps on n.rep_id equals r.rep_id
                            join c in db.tbCustomers on n.cust_id equals c.cust_id
                            where n.sales_id == saleid
                           // select new ItemSales { sales_id = n.sales_id, rep_id = n.rep_id, rep_name = r.first_name, cust_id = n.cust_id, custname = c.Cusname, cust_address = n.cust_address, sale_date = n.sale_date, sale_type = n.sale_type, invoice_amount = (double)n.invoice_amount, tax = (double)n.tax_amount, paid_amount = (double)n.paid_amount, balance = (double)n.due_amount }).FirstOrDefault();
                            select new ItemSales { sales_id = n.sales_id, cust_id = n.cust_id, custname = c.Cusname, cust_address = n.cust_address, sale_date = n.sale_date, sale_type = n.sale_type, invoice_amount = (double)n.invoice_amount, tax = (double)n.tax_amount, paid_amount = (double)n.paid_amount, balance = (double)n.due_amount }).FirstOrDefault();

            paymentItems = (from p in db.tblPaymentDetails
                            where p.invoice_no == saleid
                            select new ItemPaymentDtls { pay_amount = p.pay_amount, pay_method = p.pay_method, bank_name = p.bank_name, cheque_no = p.cheque_no, chequedue_date = p.chequedue_date, payment_date = p.payment_date, invoice_amount = p.invoice_amount, balance_amount = p.balance_amount, remarks = p.remarks, referance_no = p.referance_no }).ToList();

           // salesdetails.SaleItemDetails = saleitems;
            salesdetails.PaymentDetails = paymentItems;
            //foreach (var i in saleitems)
            //{
            //    ftotal = ftotal + i.total;
            //}

            foreach (var j in paymentItems)
            {
                ptotal = ptotal + (Double)j.pay_amount;
            }

            ViewBag.FullTotal = ftotal;
            ViewBag.FullPayTotal = ptotal;
            return View(salesdetails);
        }

        public ActionResult ItemReturnDetails(string saleid)
        {
            if (Session["active"] != null)
            {
                double ftotal = 0.0;
                double ptotal = 0.0;
                ItemSales salesdetails = new ItemSales();
                List<ItemServicesSaleDetails> saleitems = new List<ItemServicesSaleDetails>();
                List<ItemPaymentDtls> paymentItems = new List<ItemPaymentDtls>();

                salesdetails = (from n in db.tblSalesDetails
                                join r in db.tblSalesReps on n.rep_id equals r.rep_id
                                join c in db.tbCustomers on n.cust_id equals c.cust_id
                                where n.sales_id == saleid
                                select new ItemSales { sales_id = n.sales_id, rep_id = n.rep_id, rep_name = r.first_name, cust_id = n.cust_id, custname = c.Cusname, cust_address = n.cust_address, sale_date = n.sale_date, sale_type = n.sale_type, invoice_amount = (double)n.invoice_amount, tax = (double)n.tax_amount, paid_amount = (double)n.paid_amount, balance = (double)n.due_amount }).FirstOrDefault();

                saleitems = (from i in db.SaleItemViews.Where(x => x.sales_id.Equals(saleid))
                             select new ItemServicesSaleDetails() { item_no = i.item_no, item_name = (i.item_name), qty_issued = ((float)i.qty_issued), unit_price = ((float)i.unit_price), total = ((float)i.total) }).ToList();

                salesdetails.SaleItemDetails = saleitems;

                foreach (var i in saleitems)
                {
                    ftotal = ftotal + i.total;
                }


                ViewBag.FullTotal = ftotal;
                ViewBag.FullPayTotal = ptotal;
                return View(salesdetails);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
            }

        public ActionResult ItemCancelDetails(string saleid)
        {
            if (Session["active"] != null)
            {
                double ftotal = 0.0;
                double ptotal = 0.0;
                ViewData["SalesRep"] = new SelectList(db.tblSalesReps, "rep_id", "first_name");
                ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category");
                ViewData["brand_id"] = new SelectList(db.tbBrands, "brandId", "brand");
                // ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type",0);
                ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
                ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");
                ItemSales salesdetails = new ItemSales();
                List<ItemServicesSaleDetails> saleitems = new List<ItemServicesSaleDetails>();
                List<ItemPaymentDtls> paymentItems = new List<ItemPaymentDtls>();

                saleitems = (from i in db.SaleItemViews.Where(x => x.sales_id.Equals(saleid))
                             select new ItemServicesSaleDetails() { item_no = i.item_no, item_name = (i.item_name), qty_issued = ((float)i.qty_issued), unit_price = ((float)i.unit_price), total = ((float)i.total) })
                             .Union
                             (from s in db.SaleServicesViews.Where(y => y.sales_id == saleid)
                              select new ItemServicesSaleDetails() { item_no = s.service_id, item_name = s.itemname, qty_issued = ((float)s.qty), unit_price = ((float)s.unit_price), total = ((float)s.total) }).ToList();



                salesdetails = (from n in db.tblSalesDetails
                                join r in db.tblSalesReps on n.rep_id equals r.rep_id
                                join c in db.tbCustomers on n.cust_id equals c.cust_id
                                where n.sales_id == saleid
                                select new ItemSales { sales_id = n.sales_id, rep_id = n.rep_id, rep_name = r.first_name, cust_id = n.cust_id, custname = c.Cusname, cust_address = n.cust_address, sale_date = n.sale_date, sale_type = n.sale_type, invoice_amount = (float)n.invoice_amount, tax = (float)n.tax_amount, paid_amount = (float)n.paid_amount, balance = (float)n.due_amount }).FirstOrDefault();

                paymentItems = (from p in db.tblPaymentDetails
                                where p.invoice_no == saleid
                                select new ItemPaymentDtls { pay_amount = p.pay_amount, pay_method = p.pay_method, bank_name = p.bank_name, cheque_no = p.cheque_no, chequedue_date = p.chequedue_date, payment_date = p.payment_date, invoice_amount = p.invoice_amount, balance_amount = p.balance_amount, remarks = p.remarks, referance_no = p.referance_no }).ToList();

                salesdetails.SaleItemDetails = saleitems;
                salesdetails.PaymentDetails = paymentItems;

                foreach (var i in saleitems)
                {
                    ftotal = ftotal + i.total;
                }

                foreach (var j in paymentItems)
                {
                    ptotal = ptotal + (Double)j.pay_amount;
                }

                ViewBag.FullTotal = ftotal;
                ViewBag.FullPayTotal = ptotal;

                return View(salesdetails);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        [HttpPost]
        public ActionResult ItemCancelDetails(ItemSales O)
        {
            if (ModelState.IsValid)
            {
                //db.Entry(O).State = EntityState.Modified;
                //db.SaveChanges();
                int customerId = 0;
               // var memberId = WebSecurity.GetUserId(User.Identity.Name);

                if (O.invoice_status.Equals("Cancelled"))
                {
                    tblSalesDetail saledtls = db.tblSalesDetails.Where(s => s.sales_id.Equals(O.sales_id)).First();

                    if (saledtls != null)
                    {
                        customerId = (Int32)(saledtls.cust_id);
                        saledtls.approve_status = O.invoice_status;
                        saledtls.approved_date = DateTime.Now;
                        saledtls.invoice_status = "None";
                        //saledtls.approved_by = memberId.ToString();
                        db.Entry(saledtls).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    List<tblPaymentDetail> pmtdtls = db.tblPaymentDetails.Where(n => n.invoice_no.Equals(O.sales_id) && n.pay_status.Equals("PA")).ToList();

                    foreach (var p in pmtdtls)
                    {
                        p.pay_status = "C";
                        db.Entry(p).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    tbCustomer customer = db.tbCustomers.Where(c => c.cust_id == customerId).First();

                    if (customer != null)
                    {
                        customer.Due_amount = customer.Due_amount - saledtls.due_amount;
                        db.Entry(customer).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    List<tblSalesItemDetail> saleitems = db.tblSalesItemDetails.Where(s => s.sales_id.Equals(O.sales_id)).ToList();
                    foreach (var i in saleitems)
                    {
                        //if (i.item_no.ToLower().Contains("CI".ToLower()))
                        //{
                        //Double total = ((Double)i.unit_price) * ((Int32)i.qty_issued);
                        //var itemdetails = new tblSalesItemDetail { sales_id = O.sales_id, item_no = i.item_no, qty_issued = ((Int32)i.qty_issued), unit_price = i.unit_price, total = total };


                        ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
                                                        where s.item_no == i.item_no
                                                        select s).First();
                        var balanceqty = stockbalance.new_balance;
                        var newbalance = (Int32)balanceqty + (Int32)i.qty_issued;
                        if (newbalance >= 0)
                        {

                            var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "CAN", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = ((Int32)i.qty_issued), balance_qty = newbalance };
                            db.ItemTransactions.Add(transactions);
                            db.SaveChanges();

                            ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
                            if (d != null)
                            {
                                var pbalance = d.new_balance;

                                d.new_balance = (Int32)newbalance;
                                d.prev_balance = (Int32)pbalance;
                                d.trn_qty = (Int32)i.qty_issued;
                                d.trn_date = DateTime.Now;

                                db.Entry(d).State = EntityState.Modified;
                                db.SaveChanges();
                            }
                        }
                        // }
                    }

                }

                return RedirectToAction("GetSalesInvoices");
            }
            return View(O);
        }

        public JsonResult GetCategory(int id)
        {
            List<SelectListItem> states = new List<SelectListItem>();
            var query = db.tbItemCategories.Where(x => x.group_id == id);
            if (query.Count() > 0)
            {
                foreach (var v in query)
                {
                    states.Add(new SelectListItem { Text = v.category, Value = v.category_id.ToString() });
                }
            }
            return Json(new SelectList(states, "Value", "Text"));
        }
        public JsonResult GetBrand(int id)
        {
            List<SelectListItem> states = new List<SelectListItem>();
            var query = db.tbBrands.Where(x => x.category_id == id);
            if (query.Count() > 0)
            {
                foreach (var v in query)
                {
                    states.Add(new SelectListItem { Text = v.brand, Value = v.brandId.ToString() });
                }
            }
            return Json(new SelectList(states, "Value", "Text"));
        }

        public JsonResult GetSizes(int id)
        {
            List<SelectListItem> states = new List<SelectListItem>();
            var query = db.tblsizes.Where(x => x.unit_id == id);
            if (query.Count() > 0)
            {
                foreach (var v in query)
                {
                    states.Add(new SelectListItem { Text = v.size, Value = v.sizeid.ToString() });
                }
            }
            return Json(new SelectList(states, "Value", "Text"));
        }

        public JsonResult GetCustomer(string id)
        {
            List<SelectListItem> states = new List<SelectListItem>();
            var query = db.tbCustomers.Where(x => x.rep_id == id).OrderBy(a=>a.Cusname);
            if (query.Count() > 0)
            {
                states.Add(new SelectListItem { Text = "Select Customer", Value = "-" });
                foreach (var v in query)
                {
                    states.Add(new SelectListItem { Text = v.Cusname, Value = v.cust_id.ToString() });
                }
            }
            return Json(new SelectList(states, "Value", "Text"));
        }

        public JsonResult GetCustomerAddress(string id)
        {
            //List<SelectListItem> states = new List<SelectListItem>();
            string caddress="";
            string totdue = "";
            //tbCustomer customer = new tbCustomer();
            int cid = Convert.ToInt32(id);
           /// tbCustomer custdtls = new tbCustomer();
           var custdtls = db.tbCustomers.Where(x => x.cust_id == cid).ToList();
            if (custdtls.Count() > 0)
            {
                foreach (var v in custdtls)
                {
                    caddress = v.Cusaddress;
                    totdue = v.Due_amount.ToString();
                    //states.Add(new SelectListItem { Text = v.Cusaddress, Value = v.Cusaddress.ToString() });
                }
            }

            //var duepay = from i in db.tblPaymentDetails
            //             where i.customer_id == cid && i.pay_status.Equals('P')
            //             select new { i.balance_amount };

           // var duepay = db.tblPaymentDetails.Where(x=>x.customer_id.Value.Equals(cid)).ToList();

           //// var st = db.tblPaymentDetails.Where(x => x.customer_id == cid && (!x.pay_status.Equals('C'))).AsEnumerable().Sum(y => y.balance_amount);
           // if (duepay.Count() > 0)
           // {
           //     foreach (var t in duepay)
           //     {
           //         if (t.pay_status.Trim().Equals("P"))
           //         {
           //             totdue = totdue + t.balance_amount.Value;
           //         }
           //     }
           // }
           // return Json(new SelectList(states, "Value", "Text"));
            return Json(new { cadd = caddress, tdue = totdue }, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetServiceNo(string iname)
        {
            string sid = "";
            //List<SelectListItem> states = new List<SelectListItem>();
            var result = (from r in db.tblServices
                          where r.service.ToLower().Equals(iname.ToLower())
                          select new { r.service_id, r.service });
            if (result.Count() > 0)
            {
                foreach (var v in result)
                {
                   // states.Add(new SelectListItem { Text = v.service, Value = v.service_id.ToString() });
                    sid = v.service_id.ToString();
                }
            }

            return Json(new { serviceid = sid },JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemStock(string sid,string ino)
        {
            string stk ="";

            var results = from b in db.ItemStoreDetails.AsNoTracking()
                          where b.st_id.Equals(sid) && b.item_no.Equals(ino)
                          select new { stock = b.new_balance };
            if (results.Count() > 0)
            {
                foreach (var n in results)
                {
                    stk = n.stock.ToString();
                }
            }

            return Json(new { stock = stk }, JsonRequestBehavior.AllowGet);

        }
        //public JsonResult GetItemNo(int id, string tid, string bid,string iname)
        //public JsonResult GetItemNo(int id, string bid,string iname) this is for when we use category,brand to get item
             public JsonResult GetItemNo(string iname)
        {
            List<SelectListItem> states = new List<SelectListItem>();
           // int itid;
           // int tbid;
            //if (!tid.Equals(""))
            //{
            //    itid = Convert.ToInt32(tid);
            //}
            //else
            //{
            //    itid = 0;
            //}
           
            // this is when we use brand//     
          /*  if (!bid.Equals(""))
            {
                tbid = Convert.ToInt32(bid);
            }
            else
            {
                tbid = 0;
            }*/

           // if (id > 0 && itid > 0 && tbid > 0)
            //if (id > 0 && tbid > 0)
            //{
            //    var result = (from r in db.invt_Item
            //                  where r.item_category == id && r.item_type == itid && r.item_brand == tbid && r.item_name.ToLower().Equals(iname.ToLower())
            //                  select new { r.item_no, r.item_name });
            //    if (result.Count() > 0)
            //    {
            //        foreach (var v in result)
            //        {
            //            states.Add(new SelectListItem { Text = v.item_name, Value = v.item_no.ToString() });
            //        }
            //    }
            //}
            // else  if (id > 0 && tbid > 0 && itid == 0)
           
            //if (id > 0 && tbid > 0 ) this checks category and brand is not null
            //{
               /* var result = (from r in db.invt_Item
                              where r.item_category == id && r.item_brand == tbid && r.item_name.ToLower().Equals(iname.ToLower())
                              select new { r.item_no, r.item_name });

                 */

            string unitprice = "";
            string itemname="";
            string itemno="";
           // string st = "";

            var result = (from r in db.invt_Item.AsNoTracking()
                          where r.item_name.ToLower().Equals(iname.ToLower())
                          select new { r.item_no, r.item_name,r.PriceList_ItemDtls.unit_price});
                if (result.Count() > 0)
                {
                    foreach (var v in result)
                    {
                        //states.Add(new SelectListItem { Text = v.item_name, Value = v.item_no.ToString() });
                        itemname=v.item_name;
                        itemno=v.item_no;
                        unitprice = v.unit_price;
                       // st = v.new_balance.ToString();
                    }
                }
            //}

                return Json(new { iname = itemname, ino = itemno, rate = unitprice },JsonRequestBehavior.AllowGet);
           
        }

        public JsonResult GetItemName(string icode)
        {
            List<SelectListItem> states = new List<SelectListItem>();
           
            string unitprice = "";
            string itemname = "";
            string itemno = "";
            // string st = "";

            var result = (from r in db.invt_Item.AsNoTracking()
                          where r.item_no.Equals(icode)
                          select new { r.item_no, r.item_name, r.PriceList_ItemDtls.unit_price });
            if (result.Count() > 0)
            {
                foreach (var v in result)
                {
                    //states.Add(new SelectListItem { Text = v.item_name, Value = v.item_no.ToString() });
                    itemname = v.item_name;
                    itemno = v.item_no;
                    unitprice = v.unit_price;
                    // st = v.new_balance.ToString();
                }
            }
            //}

            return Json(new { iname = itemname, ino = itemno, rate = unitprice }, JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetItemNameByBarcode(string icode)
        {
            List<SelectListItem> states = new List<SelectListItem>();

            string unitprice = "";
            string itemname = "";
            string itemno = "";
            // string st = "";

            var result = (from r in db.invt_Item
                          where r.serial_no.Equals(icode)
                          select new { r.item_no, r.item_name, r.PriceList_ItemDtls.unit_price });
            if (result.Count() > 0)
            {
                foreach (var v in result)
                {
                    //states.Add(new SelectListItem { Text = v.item_name, Value = v.item_no.ToString() });
                    itemname = v.item_name;
                    itemno = v.item_no;
                    unitprice = v.unit_price;
                    // st = v.new_balance.ToString();
                }
            }
            //}

            return Json(new { iname = itemname, ino = itemno, rate = unitprice }, JsonRequestBehavior.AllowGet);

        }

        // public JsonResult AutoCompleteItem(int id,int tid,int bid,string term)

        //public JsonResult AutoCompleteItem(string term)
        // public JsonResult AutoCompleteItem(int id,int bid,string term) when item gets according to brand we can use this
        public JsonResult AutoCompleteItem(string term)
        {
            
            List<string> items = new List<string>();
            //items = db.invt_Item.Where(x => x.item_name.Contains(term))
                   // .Select(y => y.item_name).ToList();
            //var query = db.invt_Item.Where(x => x.item_category == id && x.item_type == tid && x.item_brand == bid && x.item_name.Contains(term))
                      // .Select(y => y.item_name).ToList();

            // when we use brand to get item name we use this
           // var query = db.invt_Item.Where(x => x.item_category == id && x.item_brand == bid && x.item_name.Contains(term))
            //var query = db.invt_Item.Where(x => x.item_name.Contains(term) && x.groupid!='2')
            //      .Select(y => y.item_name).ToList();
           // var query = db.invt_Item.Where(x =>x.groupid!=2 && x.item_name.Contains(term))
                //   var query = db.invt_Item.Where(x => x.item_name.Contains(term))
                //.Select(y => y.item_name).ToList();
            var query = db.invt_Item.AsNoTracking().Where(x => x.item_name.StartsWith(term, StringComparison.OrdinalIgnoreCase))
          .Select(y => y.item_name).ToList();

            items = query;
           // return Json(items, JsonRequestBehavior.AllowGet);
           return Json(items, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AutoCompleteCode(string term)
        {

            List<string> items = new List<string>();
            //items = db.invt_Item.Where(x => x.item_name.Contains(term))
            // .Select(y => y.item_name).ToList();
            //var query = db.invt_Item.Where(x => x.item_category == id && x.item_type == tid && x.item_brand == bid && x.item_name.Contains(term))
            // .Select(y => y.item_name).ToList();

            // when we use brand to get item name we use this
            // var query = db.invt_Item.Where(x => x.item_category == id && x.item_brand == bid && x.item_name.Contains(term))
            //var query = db.invt_Item.Where(x => x.item_name.Contains(term) && x.groupid!='2')
            //      .Select(y => y.item_name).ToList();
            //var query = db.invt_Item.Where(x =>x.item_no.Contains(term))
            //    .Select(y => y.item_no).ToList();
            var query = db.invt_Item.AsNoTracking()
                .Where(x => x.item_no.StartsWith(term, StringComparison.OrdinalIgnoreCase))
                .Select(y => y.item_no).ToList();


            items = query;
            // return Json(items, JsonRequestBehavior.AllowGet);
            return Json(items, JsonRequestBehavior.AllowGet);
        }


        public JsonResult AutoCompleteMachineItem(string term)
        {

            List<string> items = new List<string>();
            //items = db.invt_Item.Where(x => x.item_name.Contains(term))
            // .Select(y => y.item_name).ToList();
            //var query = db.invt_Item.Where(x => x.item_category == id && x.item_type == tid && x.item_brand == bid && x.item_name.Contains(term))
            // .Select(y => y.item_name).ToList();

            // when we use brand to get item name we use this
            // var query = db.invt_Item.Where(x => x.item_category == id && x.item_brand == bid && x.item_name.Contains(term))
            var query = db.invt_Item.Where(x =>x.groupid==2 && x.item_name.Contains(term))
                  .Select(y => y.item_name).ToList();
                        



            items = query;
            // return Json(items, JsonRequestBehavior.AllowGet);
            return Json(items, JsonRequestBehavior.AllowGet);
        }
       
        public JsonResult AutoCompleteService(string term)
        {
            List<string> service = new List<string>();
            service = db.tblServices.Where(x => x.service.Contains(term))
                    .Select(y => y.service).ToList();
            return Json(service, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewInvoice(string saleid)
        {
            if (Session["active"] != null)
            {
                // string saleid=sid;
                double ftotal = 0.0;
                ItemSales salesdetails = new ItemSales();
                List<ItemServicesSaleDetails> saleitems = new List<ItemServicesSaleDetails>();
                saleitems = (from i in db.SaleItemViews.Where(x => x.sales_id.Equals(saleid))
                             select new ItemServicesSaleDetails() { item_no = i.item_no, item_name = (i.item_name), qty_issued = ((float)i.qty_issued), unit_price = ((float)i.unit_price), total = ((float)i.total)}).ToList();
                             //.Union
                             //(from s in db.SaleServicesViews.Where(y => y.sales_id == saleid)
                             // select new ItemServicesSaleDetails() { item_no = s.service_id, item_name = s.itemname, qty_issued = ((float)s.qty), unit_price = ((float)s.unit_price), total = ((float)s.total) }).ToList();



                salesdetails = (from n in db.tblSalesDetails
                                    // join r in db.tblSalesReps on n.rep_id equals r.rep_id
                                join c in db.tbCustomers on n.cust_id equals c.cust_id
                                where n.sales_id == saleid
                                // select new ItemSales{sales_id=n.sales_id, rep_id = n.rep_id,rep_name=r.first_name,cust_id=n.cust_id,custname=c.Cusname,cust_address=c.Cusaddress,Street=c.Street,Town=c.Town,contact_person=c.contact_person,phone=c.Custelephone,mobile=c.Cusmobile,sale_date = n.sale_date, sale_type =n.sale_type,tax=(float)n.tax_amount,invoice_amount=(float)n.invoice_amount,balance=(float)n.due_amount,paid_amount=(float)n.paid_amount,approve_status=n.approve_status}).FirstOrDefault();
                                select new ItemSales { sales_id = n.sales_id, cust_id = n.cust_id, custname = c.Cusname, cust_address = c.Cusaddress, Street = c.Street, Town = c.Town, contact_person = c.contact_person, phone = c.Custelephone, mobile = c.Cusmobile, sale_date = n.sale_date, sale_type = n.sale_type, tax = (float)n.tax_amount, invoice_amount = (float)n.invoice_amount,discount=(float)n.discount, balance = (float)n.due_amount, paid_amount = (float)n.paid_amount, approve_status = n.approve_status }).FirstOrDefault();


                salesdetails.SaleItemDetails = saleitems;

                foreach (var i in saleitems)
                {
                    ftotal = ftotal + i.total;
                }

                ViewBag.FullTotal = ftotal.ToString("0.00");
                ViewBag.Total = (salesdetails.invoice_amount - salesdetails.discount).ToString("0.00");
                tbLocation locations = new tbLocation();
                locations = db.tbLocations.FirstOrDefault();
                if(locations!=null)
                {
                    ViewBag.Company = locations.location;
                    ViewBag.Address1 = locations.address1;
                    ViewBag.Address2 = locations.address2;
                    ViewBag.Phone1 = locations.telephone1;
                    ViewBag.Phone2 = locations.telephone2;
                    ViewBag.Email = locations.email;
                    ViewBag.Whatsapp = locations.whatsapp;
                }

                return View(salesdetails);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        public PartialViewResult _ViewInvoice(string SalesId)
        {
           // ViewBag.WCPPDetectionScript = Neodynamic.SDK.Web.WebClientPrint.CreateWcppDetectionScript(Url.Action("ProcessRequest", "WebClientPrintAPI", null, HttpContext.Request.Url.Scheme), HttpContext.Session.SessionID);
          //  ViewBag.WCPScript = WebClientPrint.CreateScript(Url.Action("ProcessRequest", "WebClientPrintAPI", null, HttpContext.Request.Url.Scheme), Url.Action("PrintImage", "ItemSale", null, HttpContext.Request.Url.Scheme), HttpContext.Session.SessionID);
           // ViewBag.WCPScript = WebClientPrint.CreateScript(Url.Action("ProcessRequest", "WebClientPrintAPI", null, HttpContext.Request.Url.Scheme), Url.Action("PrintImage", "ItemSale", null, HttpContext.Request.Url.Scheme), HttpContext.Session.SessionID);

            string saleid = SalesId;
            double ftotal = 0.0;
            ItemSales salesdetails = new ItemSales();
            List<ItemServicesSaleDetails> saleitems = new List<ItemServicesSaleDetails>();
            saleitems = (from i in db.SaleItemViews.Where(x => x.sales_id.Equals(saleid))
                         select new ItemServicesSaleDetails() { item_no = i.item_no, item_name = (i.item_name), qty_issued = ((float)i.qty_issued), unit_price = ((float)i.unit_price), total = ((float)i.total) }).ToList();
                         //.Union
                         //(from s in db.SaleServicesViews.Where(y => y.sales_id == saleid)
                         // select new ItemServicesSaleDetails() { item_no = s.service_id, item_name = s.itemname, qty_issued = ((float)s.qty), unit_price = ((float)s.unit_price), total = ((float)s.total) }).ToList();



            salesdetails = (from n in db.tblSalesDetails
                           // join r in db.tblSalesReps on n.rep_id equals r.rep_id
                            join c in db.tbCustomers on n.cust_id equals c.cust_id
                            where n.sales_id == saleid
                           // select new ItemSales { sales_id = n.sales_id, rep_id = n.rep_id, rep_name = r.first_name, cust_id = n.cust_id, custname = c.Cusname, cust_address = c.Cusaddress, Street = c.Street, Town = c.Town, contact_person = c.contact_person, phone = c.Custelephone, mobile = c.Cusmobile, sale_date = n.sale_date, sale_type = n.sale_type, tax = (float)n.tax_amount, invoice_amount = (float)n.invoice_amount, balance = (float)n.due_amount, paid_amount = (float)n.paid_amount, approve_status = n.approve_status }).FirstOrDefault();
                             select new ItemSales { sales_id = n.sales_id, cust_id = n.cust_id, custname = c.Cusname, cust_address = c.Cusaddress, Street = c.Street, Town = c.Town, contact_person = c.contact_person, phone = c.Custelephone, mobile = c.Cusmobile, sale_date = n.sale_date, sale_type = n.sale_type, tax = (float)n.tax_amount, invoice_amount = (float)n.invoice_amount,discount=(float)n.discount, balance = (float)n.due_amount, paid_amount = (float)n.paid_amount,approved_by=n.approved_by, approve_status = n.approve_status }).FirstOrDefault();


            salesdetails.SaleItemDetails = saleitems;

            foreach (var i in saleitems)
            {
                ftotal = ftotal + i.total;
            }

            ViewBag.FullTotal = ftotal.ToString("0.00");
            ViewBag.Total = (salesdetails.invoice_amount - salesdetails.discount).ToString("0.00");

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


            return PartialView("_ViewInvoice",salesdetails);
        }

        [AllowAnonymous]
        public void PrintImage(string useDefaultPrinter, string printerName, string imageFileName)
        {

            //create a temp file name for our image file...

            //Because we know the Card size is 3.125in x 4.17in, we can specify 
            //it through a special format in the file name (see http://goo.gl/Owzr9o) so the
            //printing output size is honored; otherwise the output will be sized to Page Width & Height
            //specified by the printer driver default setting
            string fileName = imageFileName + "-PW=3.125-PH=4.17" + ".png";

            //Create a PrintFile object with the image file
            PrintFile file = new PrintFile(Convert.FromBase64String((string)HttpContext.Application[imageFileName]), fileName);
            //Create a ClientPrintJob and send it back to the client!
            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...
            cpj.PrintFile = file;


            //set client printer...
            if (useDefaultPrinter == "checked" || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);

            //send it...
            HttpContext.Response.ContentType = "application/octet-stream";
            HttpContext.Response.BinaryWrite(cpj.GetContent());
            HttpContext.Response.End();

        }
        public ActionResult ViewCreditNote(string saleid)
        {
            // string saleid=sid;
            double ftotal = 0.0;
            ItemSales salesdetails = new ItemSales();
            List<ItemServicesSaleDetails> saleitems = new List<ItemServicesSaleDetails>();
            saleitems = (from i in db.SaleItemViews.Where(x => x.sales_id.Equals(saleid))
                         select new ItemServicesSaleDetails() { item_no = i.item_no, item_name = ( i.item_name), qty_issued = ((float)i.qty_issued), unit_price = ((float)i.unit_price), total = ((float)i.total) })
                         .Union
                         (from s in db.SaleServicesViews.Where(y => y.sales_id == saleid)
                          select new ItemServicesSaleDetails() { item_no = s.service_id, item_name = s.itemname, qty_issued = ((float)s.qty), unit_price = ((float)s.unit_price), total = ((float)s.total) }).ToList();



            salesdetails = (from n in db.tblSalesDetails
                            join r in db.tblSalesReps on n.rep_id equals r.rep_id
                            join c in db.tbCustomers on n.cust_id equals c.cust_id
                            where n.sales_id == saleid
                            select new ItemSales { sales_id = n.sales_id, rep_id = n.rep_id, rep_name = r.first_name, cust_id = n.cust_id, custname = c.Cusname, cust_address = n.cust_address, sale_date = n.sale_date, sale_type = n.sale_type, tax = (float)n.tax_amount, invoice_amount = (float)n.invoice_amount, balance = (float)n.due_amount, paid_amount = (float)n.paid_amount }).FirstOrDefault();


            salesdetails.SaleItemDetails = saleitems;

            foreach (var i in saleitems)
            {
                ftotal = ftotal + i.total;
            }

            ViewBag.FullTotal = ftotal;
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


            return View(salesdetails);
        }
        //[HttpPost]
        //[ValidateInput(false)]
        //public FileResult Export(string content)
        //{
        //    using (MemoryStream stream = new System.IO.MemoryStream())
        //    {
        //        StringReader sr = new StringReader(content);
        //        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
        //        PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
        //        pdfDoc.Open();
        //        XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
        //        pdfDoc.Close();
        //        return File(stream.ToArray(), "application/pdf", "SalesInvoice.pdf");
        //    }
        //}

        [HttpPost]
        public JsonResult SaveItemReturn(ItemSales R)
        {
            bool status = false;
           // string sales_id = "";
            //string pstatus = "";
            var saleid = "";
            Double total=0;
          //  string invstatus = "";
            if (ModelState.IsValid)
            {

                


                foreach (var i in R.SaleItemDetails)
                {
                    if (i.item_no.ToLower().Contains("CI".ToLower()))
                    {
                        total = ((((Double)i.unit_price) * ((Int32)i.qty_issued)) - (i.discount));
                        var itemdetails = new tblSalesItemDetail { sales_id = R.sales_id, item_no = i.item_no, qty_issued = (-(Int32)i.qty_issued), unit_price = i.unit_price, discount = i.discount, total = -total };


                        ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
                                                        where s.item_no == i.item_no
                                                        select s).First();
                        var balanceqty = stockbalance.new_balance;
                        var newbalance = (Int32)balanceqty + (Int32)i.qty_issued;
                        // if (newbalance >= 0)
                        //{
                        db.tblSalesItemDetails.Add(itemdetails);
                        db.SaveChanges();

                        var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "Return", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = ((Int32)i.qty_issued), balance_qty = newbalance };
                        db.ItemTransactions.Add(transactions);
                        db.SaveChanges();



                        ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
                        if (d != null)
                        {
                            var pbalance = d.new_balance;

                            d.new_balance = (Int32)newbalance;
                            d.prev_balance = (Int32)pbalance;
                            d.trn_qty = (Int32)i.qty_issued;
                            d.trn_date = DateTime.Now;

                            db.Entry(d).State = EntityState.Modified;
                            db.SaveChanges();
                        }

                        tblSalesDetail sd = db.tblSalesDetails.Where(s => s.sales_id == R.sales_id).First();
                        if (sd != null)
                        {
                            // var pbalance = R.balance;
                            var dueamt = R.balance - i.total;
                            sd.invoice_amount = R.invoice_amount-i.total;
                            sd.due_amount = dueamt;
                            if (dueamt > 0)
                            {
                                sd.invoice_status = "Due";
                            }
                            else
                            {
                                sd.invoice_status = "Paid";
                            }

                            db.Entry(sd).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                        //}
                    }
                    else if (i.item_no.ToLower().Contains("SV".ToLower()))
                    {

                        Double total1 = ((Double)i.unit_price) * ((Int32)i.qty_issued);
                        var servicedetails = new tblServiceSaleDetail { sales_id = saleid, service_id = i.item_no, qty = i.qty_issued, unit_price = i.unit_price, total = total1 };
                        db.tblServiceSaleDetails.Add(servicedetails);
                        db.SaveChanges();
                    }




                    // }

                    //if (R.balance_amount == 0)
                    //{
                    //    pstatus = "C";
                    //}
                    //else
                    //{
                    //    pstatus = "P";
                    //}

                    //if (P.PaymentDetails.Count() > 0)
                    //{
                    //foreach (var p in O.PaymentDetails)
                    //{

                    //var paymentdtls = new tblPaymentDetail { invoice_no = P.invoice_no, customer_id = Convert.ToInt32(P.customer_id), pay_amount = P.pay_amount, pay_method = P.pay_method, bank_name = P.bank_name, cheque_no = P.cheque_no, chequedue_date = P.chequedue_date, payment_date = DateTime.Now, invoice_amount = P.invoice_amount, balance_amount = P.balance_amount, remarks = P.remarks, referance_no = P.referance_no, pay_status = pstatus };
                    //db.tblPaymentDetails.Add(paymentdtls);
                    //db.SaveChanges();

                    //}
                    //}
                    //else
                    //{
                    //    var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = O.paid_amount, pay_method = "Cash", invoice_amount = O.invoice_amount, payment_date = DateTime.Now, balance_amount = O.balance, pay_status = pstatus };

                    //    db.tblPaymentDetails.Add(paymentdtls);
                    //    db.SaveChanges();
                    //}

                    var customerdtl = db.tbCustomers.Where(x => x.cust_id == R.cust_id).FirstOrDefault();
                    if (customerdtl != null)
                    {
                        customerdtl.Due_amount = customerdtl.Due_amount - i.total;
                        db.Entry(customerdtl).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    var saledtl = db.tblSalesDetails.Where(x => x.sales_id == R.sales_id).FirstOrDefault();
                    if (saledtl != null)
                    {
                        saledtl.due_amount = R.balance - i.total;
                        // saledtl.paid_amount = saledtl.paid_amount + P.pay_amount;
                        if (saledtl.due_amount < 0)
                        {
                            saledtl.invoice_status = "Paid";
                        }
                        else
                        {
                            saledtl.invoice_status = "Due";
                        }
                        db.Entry(customerdtl).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                    //var icount = (from tb in db.tblSalesItemDetails.AsEnumerable()
                    //              where tb.sales_id == saleid
                    //              select tb).Count();

                    //var iservice = (from sv in db.tblServiceSaleDetails.AsEnumerable()
                    //                where sv.sales_id == saleid
                    //                select sv).Count();

                    //int allrows = Convert.ToInt32(icount) + Convert.ToInt32(iservice);
                    //if (allrows <= 0)
                    //{
                    //    tblSalesDetail sdetails = db.tblSalesDetails.Find(saleid);
                    //    db.tblSalesDetails.Remove(sdetails);
                    //    db.SaveChanges();

                    //    status = false;
                    //}
                    //else
                    //{
                    //    status = true;
                    //}
                    // db.tblSalesDetails.Add(sales);
                    // db.SaveChanges();

                    //}
                    //    status = true;
                    //}
                    //else
                    //{
                    //    status = false;
                    //}
                    status = true;
                }
            }

            var result = new { status = status, sales_id = R.sales_id };
            return new JsonResult { Data = result };
        }


        [HttpPost]
        public JsonResult SaveInvoicePayment(ItemPaymentDtls P)
        {
            bool status = false;
           // string sales_id = "";
            string pstatus = "";
            //var saleid = "";
            //string invstatus = "";
            if (ModelState.IsValid)
            {


                //var maxid = db.tblSalesDetails.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.sales_id);

                //var maxid = (from o in db.tblSalesDetails
                //             let num = db.tblSalesDetails.Select(i => i.sales_id.Substring(2, (int)i.sales_id.Length - 2)).Cast<int>().Max()
                //             select num).FirstOrDefault();


                //if (maxid.Equals("0"))
                //{
                //    saleid = "SL" + 1;
                //}
                //else
                //{
                //    // var sid = maxid.Substring(2, (maxid.Length - 2));
                //    var sid = maxid;
                //    saleid = "SL" + (Convert.ToInt32(sid) + 1);
                //}

                //if (P.balance > 0)
                //{
                //    invstatus = "Due";
                //}
                //else
                //{
                //    invstatus = "Paid";
                //}

                //var saledetails = new tblSalesDetail { sales_id = saleid, rep_id = O.rep_id, cust_id = Convert.ToInt32(O.cust_id), cust_address = O.cust_address, store_id = "ST1", sale_date = O.sale_date, sale_type = O.sale_type, invoice_amount = O.invoice_amount, tax_amount = O.tax, due_amount = O.balance, paid_amount = O.paid_amount, remarks = O.remarks, approve_status = "Approved", invoice_status = invstatus };
                //db.tblSalesDetails.Add(saledetails);
                //db.SaveChanges();



                //foreach (var i in O.SaleItemDetails)
                //{
                //    if (i.item_no.ToLower().Contains("CI".ToLower()))
                //    {
                //        Double total = ((((Double)i.unit_price) * ((Int32)i.qty_issued)) - (i.discount));
                //        var itemdetails = new tblSalesItemDetail { sales_id = saleid, item_no = i.item_no, qty_issued = ((Int32)i.qty_issued), unit_price = i.unit_price, discount = i.discount, total = total };


                //        ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
                //                                        where s.item_no == i.item_no
                //                                        select s).First();
                //        var balanceqty = stockbalance.new_balance;
                //        var newbalance = (Int32)balanceqty - (Int32)i.qty_issued;
                //        if (newbalance >= 0)
                //        {
                //            db.tblSalesItemDetails.Add(itemdetails);
                //            db.SaveChanges();

                //            var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "OUT", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = ((Int32)i.qty_issued), balance_qty = newbalance };
                //            db.ItemTransactions.Add(transactions);
                //            db.SaveChanges();



                //            ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
                //            if (d != null)
                //            {
                //                var pbalance = d.new_balance;

                //                d.new_balance = (Int32)newbalance;
                //                d.prev_balance = (Int32)pbalance;
                //                d.trn_qty = (Int32)i.qty_issued;
                //                d.trn_date = DateTime.Now;

                //                db.Entry(d).State = EntityState.Modified;
                //                db.SaveChanges();
                //            }
                //        }
                //    }
                //    else if (i.item_no.ToLower().Contains("SV".ToLower()))
                //    {

                //        Double total1 = ((Double)i.unit_price) * ((Int32)i.qty_issued);
                //        var servicedetails = new tblServiceSaleDetail { sales_id = saleid, service_id = i.item_no, qty = i.qty_issued, unit_price = i.unit_price, total = total1 };
                //        db.tblServiceSaleDetails.Add(servicedetails);
                //        db.SaveChanges();
                //    }




                //}

                if (P.balance_amount <= 0)
                {
                    pstatus = "C";
                }
                else
                {
                    pstatus = "P";
                }

                //if (P.PaymentDetails.Count() > 0)
                //{
                    //foreach (var p in O.PaymentDetails)
                    //{

                var paymentdtls = new tblPaymentDetail { invoice_no = P.invoice_no, customer_id = Convert.ToInt32(P.customer_id), pay_amount = P.pay_amount, pay_method = P.pay_method, bank_name = P.bank_name, cheque_no = P.cheque_no, chequedue_date = P.chequedue_date, payment_date = DateTime.Now, invoice_amount = P.invoice_amount, balance_amount = P.balance_amount, remarks = P.remarks, referance_no = P.referance_no, pay_status = pstatus };
                        db.tblPaymentDetails.Add(paymentdtls);
                        db.SaveChanges();

                    //}
                //}
                //else
                //{
                //    var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = O.paid_amount, pay_method = "Cash", invoice_amount = O.invoice_amount, payment_date = DateTime.Now, balance_amount = O.balance, pay_status = pstatus };

                //    db.tblPaymentDetails.Add(paymentdtls);
                //    db.SaveChanges();
                //}

                        var customerdtl = db.tbCustomers.Where(x => x.cust_id == P.customer_id).FirstOrDefault();
                if (customerdtl != null)
                {
                    customerdtl.Due_amount = P.balance_amount;
                    db.Entry(customerdtl).State = EntityState.Modified;
                    db.SaveChanges();
                }

                var saledtl = db.tblSalesDetails.Where(x => x.sales_id == P.invoice_no).FirstOrDefault();
                if (saledtl != null)
                {
                    saledtl.due_amount = saledtl.due_amount - P.pay_amount;
                    saledtl.paid_amount = saledtl.paid_amount + P.pay_amount;
                    if (saledtl.due_amount <= 0)
                    {
                        saledtl.invoice_status = "Paid";
                    }
                    else
                    {
                        saledtl.invoice_status = "Due";
                    }
                    db.Entry(saledtl).State = EntityState.Modified;
                    db.SaveChanges();
                }
                //var icount = (from tb in db.tblSalesItemDetails.AsEnumerable()
                //              where tb.sales_id == saleid
                //              select tb).Count();

                //var iservice = (from sv in db.tblServiceSaleDetails.AsEnumerable()
                //                where sv.sales_id == saleid
                //                select sv).Count();

                //int allrows = Convert.ToInt32(icount) + Convert.ToInt32(iservice);
                //if (allrows <= 0)
                //{
                //    tblSalesDetail sdetails = db.tblSalesDetails.Find(saleid);
                //    db.tblSalesDetails.Remove(sdetails);
                //    db.SaveChanges();

                //    status = false;
                //}
                //else
                //{
                //    status = true;
                //}
                // db.tblSalesDetails.Add(sales);
                // db.SaveChanges();

                //}
                status = true;
            }
            else
            {
                status = false;
            }

            var result = new { status = status, sales_id = P.invoice_no };
            return new JsonResult { Data = result };
        }


        [HttpPost]
        public JsonResult SaveOrder(ItemSales O)
        {
            bool astatus = false;
           // string sales_id = "";
            string pstatus="";
            var saleid = "";
           // var pamount = 0.0;
            string invstatus = "";
            if (ModelState.IsValid)
            {


                //var maxid = db.tblSalesDetails.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.sales_id);

                var maxid = (from o in db.tblSalesDetails
                                 // let num = db.tblSalesDetails.Select(i => i.sales_id.Substring(2, (int)i.sales_id.Length - 2)).Cast<int>().Max()
                             let num = db.tblSalesDetails.Select(i => i.sales_id).Cast<int>().Max()
                             select num).FirstOrDefault();


                if (maxid == 0)
                {
                    saleid = "1000";
                   // saleid = "1";
                }
                else
                {
                    // var sid = maxid.Substring(2, (maxid.Length - 2));
                    var sid = maxid;
                    //saleid = "SL" +(Convert.ToInt32(sid) + 1);
                    saleid = (Convert.ToInt32(sid) + 1).ToString();
                }
               // saleid = O.sales_id;

                if (O.paid_amount>0)
                {
                    invstatus = "Paid";
                }
                else
                {
                    invstatus = "Due";
                }
                var sessionuser = "";
                if (Session["active"] != null)
                {
                    sessionuser = Session["active"].ToString();
                }

                //if (O.sale_type == "Card")
                //{
                //    var pamt = (O.invoice_amount * 0.03);
                //    pamount =( Convert.ToDouble(O.invoice_amount) - pamt);
                //}
                //else
                //{
                //    pamount = O.paid_amount;
                //}
                // var saledetails = new tblSalesDetail { sales_id = saleid, rep_id =O.rep_id ,cust_id=Convert.ToInt32(O.cust_id),cust_address=O.cust_address, store_id = "ST1", sale_date =O.sale_date,sale_type=O.sale_type,invoice_amount=O.invoice_amount,tax_amount=O.tax,due_amount=O.balance,paid_amount=O.paid_amount,discount=O.discount,remarks=O.remarks,approve_status="Approved",invoice_status=invstatus };
                if (O.sale_type == "Credit")
                {
                    var saledetails = new tblSalesDetail { sales_id = saleid, cust_id = Convert.ToInt32(O.cust_id), cust_address = O.cust_address, store_id = "ST1", sale_date = O.sale_date, sale_type = O.sale_type, invoice_amount = O.invoice_amount, tax_amount = O.tax, due_amount = O.invoice_amount, paid_amount = O.paid_amount, discount = O.discount, remarks = O.remarks, approved_by = sessionuser, approve_status = "Approved", invoice_status = invstatus };
                    db.tblSalesDetails.Add(saledetails);
                    db.SaveChanges();

                    var syslog = new logtable { table_name = "tblSaleDetails", table_values = saleid + "," + O.cust_id + "," + O.cust_address + "," + "ST1," + O.sale_date + "," + O.sale_type + "," + O.invoice_amount + "," + O.tax + "," + O.invoice_amount + "," + O.paid_amount + "," + O.discount + "," + O.remarks + "," + sessionuser + ",Approved," + invstatus, activity = "insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                    db.logtables.Add(syslog);
                    db.SaveChanges();
                }
                else
                {
                    var saledetails = new tblSalesDetail { sales_id = saleid, cust_id = Convert.ToInt32(O.cust_id), cust_address = O.cust_address, store_id = "ST1", sale_date = O.sale_date, sale_type = O.sale_type, invoice_amount = O.invoice_amount, tax_amount = O.tax, due_amount = O.balance, paid_amount = O.paid_amount, discount = O.discount, remarks = O.remarks, approved_by = sessionuser, approve_status = "Approved", invoice_status = invstatus };
                    db.tblSalesDetails.Add(saledetails);
                    db.SaveChanges();

                    var syslog = new logtable { table_name = "tblSaleDetails", table_values = saleid + "," + O.cust_id + "," + O.cust_address + "," + "ST1," + O.sale_date + "," + O.sale_type + "," + O.invoice_amount + "," + O.tax + "," + O.balance + "," + O.paid_amount + "," + O.discount + "," + O.remarks + "," + sessionuser + ",Approved," + invstatus, activity = "insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                    db.logtables.Add(syslog);
                    db.SaveChanges();
                }

              


                    foreach (var i in O.SaleItemDetails)
                    {
                       //if(i.item_no.ToLower().Contains("CI".ToLower()))
                        if (!i.item_no.ToLower().Contains("SV".ToLower()))
                        {
                           Double total = ((((Double)i.unit_price) * ((Int32)i.qty_issued)) - (i.discount));
                          

                           ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
                                                           where s.item_no == i.item_no
                                                           select s).First();
                           var balanceqty = stockbalance.new_balance;
                           var newbalance = (Int32)balanceqty - (Int32)i.qty_issued;
                           if (newbalance >= 0)
                           {
                            var itemdetails = new tblSalesItemDetail { sales_id = saleid, item_no = i.item_no, qty_issued = ((Int32)i.qty_issued), unit_price = i.unit_price, discount = i.discount, total = total };
                            db.tblSalesItemDetails.Add(itemdetails);
                            db.SaveChanges();

                            var syslog1 = new logtable { table_name = "tblSalesItemDetail", table_values = saleid + "," + i.item_no + "," + i.qty_issued + "," + i.unit_price+"," + i.discount + "," + total, activity = "insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                            db.logtables.Add(syslog1);
                            db.SaveChanges();

                            var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "OUT", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = ((Int32)i.qty_issued), balance_qty = newbalance };
                               db.ItemTransactions.Add(transactions);
                               db.SaveChanges();

                            var syslog2 = new logtable { table_name = "ItemTransaction", table_values = i.item_no + ",OUT," + DateTime.Now + ",ST1," + balanceqty + "," + i.qty_issued + "," + newbalance, activity = "insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                            db.logtables.Add(syslog2);
                            db.SaveChanges();

                            ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
                              if (d != null)
                               {
                                   var pbalance = d.new_balance;

                                   d.new_balance = (Int32)newbalance;
                                   d.prev_balance = (Int32)pbalance;
                                   d.trn_qty = (Int32)i.qty_issued;
                                   d.trn_date = DateTime.Now;

                                   db.Entry(d).State = EntityState.Modified;
                                   db.SaveChanges();

                                var syslog3 = new logtable { table_name = "ItemStoreDetails", table_values = "ST1," + d.item_no + "," + d.prev_balance + "," + d.trn_qty + "," + d.new_balance + "," + d.trn_date, activity = "Edit", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                                db.logtables.Add(syslog3);
                                db.SaveChanges();

                               }


                        }
                       }
                       else if (i.item_no.ToLower().Contains("SV".ToLower()))
                       {

                           Double total1 = ((Double)i.unit_price) - (i.discount);// *((Int32)i.qty_issued);
                           var servicedetails = new tblServiceSaleDetail { sales_id = saleid, service_id = i.item_no, qty = i.qty_issued, unit_price = i.unit_price,discount=i.discount,total = total1 };
                           db.tblServiceSaleDetails.Add(servicedetails);
                           db.SaveChanges();
                       }


                     

                    }

                    if (O.paid_amount==0)
                    {
                        pstatus = "P";
                    }
                    else
                    {
                        pstatus = "C";
                    }

                    if (O.PaymentDetails!=null)
                    {
                        foreach (var p in O.PaymentDetails)
                        {

                            var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = p.pay_amount, pay_method = p.pay_method, bank_name = p.bank_name, cheque_no = p.cheque_no, chequedue_date = p.chequedue_date, payment_date = DateTime.Now, invoice_amount = O.invoice_amount, balance_amount = (O.invoice_amount - p.pay_amount), remarks = p.remarks, referance_no = p.referance_no, pay_status = pstatus };
                            db.tblPaymentDetails.Add(paymentdtls);
                            db.SaveChanges();
                        
                        var syslog4 = new logtable { table_name = "tblPaymentDetail", table_values = saleid +","+ O.cust_id + "," + p.pay_amount + "," + p.pay_method + "," + p.bank_name + "," + p.cheque_no +","+ p.chequedue_date+"," + DateTime.Now+"," + O.invoice_amount+"," + (p.pay_amount- O.invoice_amount) +","+ p.remarks+","+ p.referance_no+","+ pstatus, activity = "Insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                        db.logtables.Add(syslog4);
                        db.SaveChanges();

                        }
                    }
                    else
                    {
                        var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = O.paid_amount, pay_method = O.sale_type, invoice_amount = O.invoice_amount, payment_date = DateTime.Now, balance_amount = (O.invoice_amount - O.paid_amount), pay_status = pstatus };

                        db.tblPaymentDetails.Add(paymentdtls);
                        db.SaveChanges();

                        var syslog4 = new logtable { table_name = "tblPaymentDetail", table_values = saleid + "," + O.cust_id + "," + O.paid_amount + "," + O.sale_type + "," + O.invoice_amount + "," + ( O.paid_amount - O.invoice_amount) + "," + pstatus, activity = "Insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                        db.logtables.Add(syslog4);
                        db.SaveChanges();
                }


                    var customerdtl = db.tbCustomers.Where(x => x.cust_id == O.cust_id).FirstOrDefault();
                    if (customerdtl != null)
                    {
                        if (customerdtl.Due_amount != 0)
                        {
                            customerdtl.Due_amount = customerdtl.Due_amount+O.balance;
                            db.Entry(customerdtl).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                        else
                        {
                            customerdtl.Due_amount = O.invoice_amount;
                            db.Entry(customerdtl).State = EntityState.Modified;
                            db.SaveChanges();

                        }
                    }

                    var icount = (from tb in db.tblSalesItemDetails.AsEnumerable()
                                  where tb.sales_id == saleid
                                  select tb).Count();

                    var iservice = (from sv in db.tblServiceSaleDetails.AsEnumerable()
                                    where sv.sales_id == saleid
                                    select sv).Count();

                    int allrows = Convert.ToInt32(icount) + Convert.ToInt32(iservice);
                    if (allrows <= 0)
                    {
                        tblSalesDetail sdetails = db.tblSalesDetails.Find(saleid);
                        db.tblSalesDetails.Remove(sdetails);
                        db.SaveChanges();

                        astatus = false;
                    }
                    else
                    {
                        astatus = true;
                    }
                   // db.tblSalesDetails.Add(sales);
                   // db.SaveChanges();
                    
                //}
            }
            else
            {
                astatus = false;
            }

            var result = new { status = astatus, sales_id = saleid };
            return new JsonResult { Data = result };
        }

        [HttpPost]
        public JsonResult SaveMachineOrder(ItemSales O)
        {
            bool status = false;
           // string sales_id = "";
            string pstatus = "";
            var saleid = "";
            string invstatus = "";
            if (ModelState.IsValid)
            {


                //var maxid = db.tblSalesDetails.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.sales_id);

                //var maxid = (from o in db.tblSalesDetails
                //             //let num = db.tblSalesDetails.Select(i => i.sales_id.Substring(2, (int)i.sales_id.Length - 2)).Cast<int>().Max()
                //             let num = db.tblSalesDetails.Select(i => i.sales_id).Cast<int>().Max()
                //             select num).FirstOrDefault();


                //if (maxid.Equals("0"))
                //{
                //    saleid ="4029";
                //}
                //else
                //{
                //    // var sid = maxid.Substring(2, (maxid.Length - 2));
                //    var sid = maxid;
                //    saleid = (Convert.ToInt32(sid) + 1).ToString();
                //}

                saleid = O.sales_id;

                if (O.balance > 0)
                {

                    invstatus = "Due";
                }
                else
                {
                    invstatus = "Paid";
                }

                var saledetails = new tblSalesDetail { sales_id = saleid, rep_id = O.rep_id, cust_id = Convert.ToInt32(O.cust_id), cust_address = O.cust_address, store_id = "ST1", sale_date = O.sale_date, sale_type = O.sale_type, invoice_amount = O.invoice_amount, tax_amount = O.tax,due_amount=O.balance,paid_amount=O.paid_amount, remarks = O.remarks, approve_status = "Pending",invoice_status=invstatus };
                db.tblSalesDetails.Add(saledetails);
                db.SaveChanges();



                foreach (var i in O.SaleItemDetails)
                {
                    if (i.item_no.ToLower().Contains("CI".ToLower()))
                    {
                        Double total = ((((Double)i.unit_price) * ((Int32)i.qty_issued)) - (i.discount));
                        var itemdetails = new tblSalesItemDetail { sales_id = saleid, item_no = i.item_no, qty_issued = ((Int32)i.qty_issued), unit_price = i.unit_price, discount = i.discount, total = total };


                        ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
                                                        where s.item_no == i.item_no
                                                        select s).First();
                        var balanceqty = stockbalance.new_balance;
                        var newbalance = (Int32)balanceqty - (Int32)i.qty_issued;
                        if (newbalance >= 0)
                        {
                            db.tblSalesItemDetails.Add(itemdetails);
                            db.SaveChanges();

                            //var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "OUT", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = ((Int32)i.qty_issued), balance_qty = newbalance };
                            //db.ItemTransactions.Add(transactions);
                            //db.SaveChanges();



                            //ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
                            //if (d != null)
                            //{
                            //    var pbalance = d.new_balance;

                            //    d.new_balance = (Int32)newbalance;
                            //    d.prev_balance = (Int32)pbalance;
                            //    d.trn_qty = (Int32)i.qty_issued;
                            //    d.trn_date = DateTime.Now;

                            //    db.Entry(d).State = EntityState.Modified;
                            //    db.SaveChanges();
                            //}
                        }
                    }
                    else if (i.item_no.ToLower().Contains("SV".ToLower()))
                    {

                        Double total1 = ((Double)i.unit_price) * ((Int32)i.qty_issued);
                        var servicedetails = new tblServiceSaleDetail { sales_id = saleid, service_id = i.item_no, qty = i.qty_issued, unit_price = i.unit_price, total = total1 };
                        db.tblServiceSaleDetails.Add(servicedetails);
                        db.SaveChanges();
                    }




                }

                //if (O.balance == 0)
                //{
                //    pstatus = "C";
                //}
                //else
                //{
                //    pstatus = "P";
                //}
                pstatus = "PA";
                if (O.PaymentDetails!=null)
                {
                    foreach (var p in O.PaymentDetails)
                    {

                        var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = p.pay_amount, pay_method = p.pay_method, bank_name = p.bank_name, cheque_no = p.cheque_no, chequedue_date = p.chequedue_date, payment_date = DateTime.Now, invoice_amount = O.invoice_amount, balance_amount = p.balance_amount, remarks = p.remarks, referance_no = p.referance_no, pay_status = pstatus };
                        db.tblPaymentDetails.Add(paymentdtls);
                        db.SaveChanges();

                    }
                }
                else
                {
                    var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = O.paid_amount, pay_method = "Cash", invoice_amount = O.invoice_amount, payment_date = DateTime.Now, balance_amount = O.balance, pay_status = pstatus };

                    db.tblPaymentDetails.Add(paymentdtls);
                    db.SaveChanges();
                }

                //var customerdtl = db.tbCustomers.Where(x => x.cust_id == O.cust_id).FirstOrDefault();
                //if (customerdtl != null)
                //{
                //    customerdtl.Due_amount = O.balance;
                //    db.Entry(customerdtl).State = EntityState.Modified;
                //    db.SaveChanges();
                //}

                var icount = (from tb in db.tblSalesItemDetails.AsEnumerable()
                              where tb.sales_id == saleid
                              select tb).Count();

                var iservice = (from sv in db.tblServiceSaleDetails.AsEnumerable()
                                where sv.sales_id == saleid
                                select sv).Count();

                int allrows = Convert.ToInt32(icount) + Convert.ToInt32(iservice);
                if (allrows <= 0)
                {
                    tblSalesDetail sdetails = db.tblSalesDetails.Find(saleid);
                    db.tblSalesDetails.Remove(sdetails);
                    db.SaveChanges();

                    status = false;
                }
                else
                {
                    status = true;
                }
                // db.tblSalesDetails.Add(sales);
                // db.SaveChanges();

                //}
            }
            else
            {
                status = false;
            }

            ////// have to send email to knowing approve the invoice/////////////////////


            ////////////////////////////////////////////////////////////////////////

            var result = new { status = status, sales_id = saleid };
            return new JsonResult { Data = result };
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing && db != null)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

    }
}
