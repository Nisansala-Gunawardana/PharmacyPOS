using System;
using System.Collections.Generic;
using System.Data.Objects.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PharmacyPOS.Models;
//using PagedList;
//using Microsoft.AspNet.Identity;
using WebMatrix.WebData;
using System.Linq.Dynamic;
namespace PharmacyPOS.Controllers
{
    public class QuotationController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        public ActionResult Index()
        {
           // ViewData["SalesRep"] = new SelectList(db.tblSalesReps, "rep_id", "first_name");
            ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category");
           // ViewData["brand_id"] = new SelectList(db.tbBrands, "brandId", "brand");
            // ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type",0);
           // ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
            ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");
            ViewData["customer"] = new SelectList(db.tbCustomers, "cust_id", "Cusname");

            return View();
        }

       
        public ActionResult Search(string search)
        {
            // PagedList<tblSalesDetail> saleinvoice = new PagedList<tblSalesDetail>();

            var saleinvoice = (from s in db.tblQuotationDetails.OrderBy(c => c.quot_date)
                               where s.rep_id == search
                               select s).ToPagedList(pageNumber: 1, pageSize: 20);

            return View("GetQuotations", saleinvoice);
        }


        //public JsonResult ItemSalecount(string iname)
        //{
        //    int t = Convert.ToInt32(iname);
        //    //List<SelectListItem> states = new List<SelectListItem>();
        //    var query = (from d in
        //                     (from d in
        //                          (
        //                              (from SaleItemViews in db.SaleItemViews
        //                               where
        //                                 SaleItemViews.item_category == t
        //                               group SaleItemViews by new
        //                               {
        //                                   Column1 = (int?)SqlFunctions.DatePart("month", SaleItemViews.sale_date)
        //                               } into g
        //                               select new
        //                               {
        //                                   smonth = g.Key.Column1,
        //                                   salecount = (double?)g.Sum(p => p.qty_issued)
        //                               }))
        //                      select new
        //                      {
        //                          Column1 =
        //                          d.smonth == 01 ? (System.Int64)d.salecount : 0,
        //                          Column2 =
        //                          d.smonth == 02 ? (System.Int64)d.salecount : 0,
        //                          Column3 =
        //                          d.smonth == 03 ? (System.Int64)d.salecount : 0,
        //                          Column4 =
        //                          d.smonth == 04 ? (System.Int64)d.salecount : 0,
        //                          Column5 =
        //                          d.smonth == 05 ? (System.Int64)d.salecount : 0,
        //                          Column6 =
        //                          d.smonth == 06 ? (System.Int64)d.salecount : 0,
        //                          Column7 =
        //                          d.smonth == 07 ? (System.Int64)d.salecount : 0,
        //                          Column8 =
        //                          d.smonth == 08 ? (System.Int64)d.salecount : 0,
        //                          Column9 =
        //                          d.smonth == 09 ? (System.Int64)d.salecount : 0,
        //                          Column10 =
        //                          d.smonth == 10 ? (System.Int64)d.salecount : 0,
        //                          Column11 =
        //                          d.smonth == 11 ? (System.Int64)d.salecount : 0,
        //                          Column12 =
        //                          d.smonth == 12 ? (System.Int64)d.salecount : 0,
        //                          Dummy = "x"
        //                      })
        //                 group d by new { d.Dummy } into g
        //                 select new
        //                 {
        //                     Jan = g.Sum(p => p.Column1),
        //                     Feb = g.Sum(p => p.Column2),
        //                     Mar = g.Sum(p => p.Column3),
        //                     Apr = g.Sum(p => p.Column4),
        //                     May = g.Sum(p => p.Column5),
        //                     Jun = g.Sum(p => p.Column6),
        //                     Jul = g.Sum(p => p.Column7),
        //                     Aug = g.Sum(p => p.Column8),
        //                     Sep = g.Sum(p => p.Column9),
        //                     Oct = g.Sum(p => p.Column10),
        //                     Nov = g.Sum(p => p.Column11),
        //                     Dec = g.Sum(p => p.Column12)
        //                 }).ToList();

        //    //if (query.Count() > 0)
        //    //{
        //    //    foreach (var v in query)
        //    //    {
        //    //        states.Add(new SelectListItem { Value = v.salecount.ToString() });
        //    //    }
        //    //}
        //    //return Json(new SelectList(states, "Value", "Text"));
        //    return Json(query);
        //}

        //have to edit these according to this
        //public ActionResult SalesReport()
        //{
        //    List<SelectListItem> types = new List<SelectListItem>();
        //    types.Add(new SelectListItem
        //    {
        //        Text = "Date",
        //        Value = "DO"
        //    });
        //    types.Add(new SelectListItem
        //    {
        //        Text = "Date Period",
        //        Value = "DP"
        //    });
        //    ViewBag.DDLItems = types;
        //    List<SelectListItem> category = new List<SelectListItem>();
        //    category.Add(new SelectListItem
        //    {
        //        Text = "All Categories",
        //        Value = "0"
        //    });
        //    category.Add(new SelectListItem
        //    {
        //        Text = "Tyre",
        //        Value = "1"
        //    });
        //    category.Add(new SelectListItem
        //    {
        //        Text = "Tube",
        //        Value = "2"
        //    });
        //    category.Add(new SelectListItem
        //    {
        //        Text = "Tape",
        //        Value = "3"
        //    });
        //    ViewBag.category = category;
        //    //  List<SelectListItem> catergory = new SelectList(db.tbItemCategories, "category_id", "category").ToList();
        //    // ViewBag.category = catergory;

        //    return View();
        //}

        //[HttpPost]
        //public ActionResult SalesReport(string fdate, string tdate, string t, string c)
        //{
        //    return RedirectToAction("GetSalesDetails", new { fromdate = fdate, todate = tdate, type = t, catergory = c });
        //}

        //public ActionResult SalesReport1()
        //{
        //    List<SelectListItem> types = new List<SelectListItem>();
        //    types.Add(new SelectListItem
        //    {
        //        Text = "Date",
        //        Value = "DO"
        //    });
        //    types.Add(new SelectListItem
        //    {
        //        Text = "Date Period",
        //        Value = "DP"
        //    });
        //    ViewBag.DDLItems = types;
        //    List<SelectListItem> category = new List<SelectListItem>();
        //    category.Add(new SelectListItem
        //    {
        //        Text = "All Categories",
        //        Value = "0"
        //    });
        //    category.Add(new SelectListItem
        //    {
        //        Text = "Tyre",
        //        Value = "1"
        //    });
        //    category.Add(new SelectListItem
        //    {
        //        Text = "Tube",
        //        Value = "2"
        //    });
        //    category.Add(new SelectListItem
        //    {
        //        Text = "Tape",
        //        Value = "3"
        //    });
        //    ViewBag.category = category;
        //    // ViewData["category"] = catergory;



        //    return View();
        //}

        //[HttpPost]
        //public ActionResult SalesReport1(SaleReportData salesrdetails)
        //{
        //    List<SelectListItem> types = new List<SelectListItem>();
        //    types.Add(new SelectListItem
        //    {
        //        Text = "Date",
        //        Value = "DO"
        //    });
        //    types.Add(new SelectListItem
        //    {
        //        Text = "Date Period",
        //        Value = "DP"
        //    });
        //    ViewBag.DDLItems = types;
        //    List<SelectListItem> category = new List<SelectListItem>();
        //    category.Add(new SelectListItem
        //    {
        //        Text = "All Categories",
        //        Value = "0"
        //    });
        //    category.Add(new SelectListItem
        //    {
        //        Text = "Tyre",
        //        Value = "1"
        //    });
        //    category.Add(new SelectListItem
        //    {
        //        Text = "Tube",
        //        Value = "2"
        //    });
        //    category.Add(new SelectListItem
        //    {
        //        Text = "Tape",
        //        Value = "3"
        //    });
        //    ViewBag.category = category;
        //    // return RedirectToAction("GetSalesDetails",salesrdetails);
        //    return View(salesrdetails);
        //}

        //public ActionResult GetSalesDetails(SaleReportData srdetails)
        //{
        //    List<SalesItemServicesReport> list = new List<SalesItemServicesReport>();

        //    if (ModelState.IsValid)
        //    {

        //        DateTime fdate;
        //        DateTime tdate;
        //        string category = srdetails.catergory;
        //        int categoryid = int.Parse(category);
        //        if (srdetails.fromdate != null)
        //        {
        //            fdate = Convert.ToDateTime(srdetails.fromdate);
        //        }
        //        else
        //        {
        //            fdate = Convert.ToDateTime("1/1/1999");
        //        }

        //        if (srdetails.todate != null)
        //        {
        //            tdate = Convert.ToDateTime(srdetails.todate);
        //        }
        //        else
        //        {
        //            tdate = Convert.ToDateTime("1/1/1999");
        //        }



        //        if (!srdetails.rtype.Equals(""))
        //        {
        //            if (srdetails.catergory.Equals("0"))
        //            {
        //                var data = (from i in db.SaleItemViews
        //                            select new
        //                            {
        //                                item_category = i.item_category,
        //                                item_brand = i.item_brand,
        //                                qty_issued = i.qty_issued,
        //                                total = i.total,
        //                                sale_date = i.sale_date,
        //                                brand = i.brand,
        //                                category = i.category,
        //                                itemname = i.item_name
        //                            }).ToList();
        //                var data1 = (from s in db.SaleServicesViews
        //                             select new
        //                             {
        //                                 item_category = s.item_category,
        //                                 item_brand = s.service_id,
        //                                 salecount = s.qty,
        //                                 saletotal = s.total,
        //                                 brand = s.service,
        //                                 category = s.category,
        //                                 sale_date = s.sale_date,
        //                                 itemname = s.itemname
        //                             }).ToList();

        //                if (srdetails.rtype.Equals("DP"))
        //                {



        //                    list = (from d in data
        //                            where
        //                            Convert.ToDateTime(d.sale_date) >= fdate && Convert.ToDateTime(d.sale_date) <= tdate
        //                            group d by new
        //                            {
        //                                d.sale_date,
        //                                d.item_category,
        //                                d.item_brand,
        //                                d.brand,
        //                                d.category,
        //                                d.itemname
        //                            } into g
        //                            select new SalesItemServicesReport()
        //                            {
        //                                item_category = (Int32)g.Key.item_category,
        //                                item_brand = (Int32)g.Key.item_brand,
        //                                salecount = (float)g.Sum(p => p.qty_issued),
        //                                saletotal = (float)g.Sum(p => p.total),
        //                                brand = g.Key.brand,
        //                                category = g.Key.category,
        //                                sale_date = Convert.ToDateTime(g.Key.sale_date),
        //                                itemname = g.Key.itemname
        //                            }
        //                           ).Union
        //                           (from t in data1
        //                            where
        //                               Convert.ToDateTime(t.sale_date) >= fdate && Convert.ToDateTime(t.sale_date) <= tdate
        //                            group t by new
        //                            {
        //                                t.sale_date,
        //                                t.item_category,
        //                                t.item_brand,
        //                                t.brand,
        //                                t.category,
        //                                t.itemname
        //                            } into g
        //                            select new SalesItemServicesReport()
        //                            {
        //                                item_category = (Int32)g.Key.item_category,
        //                                item_brand = (Int32?)null,
        //                                salecount = (float)g.Sum(p => p.salecount),
        //                                saletotal = (float)g.Sum(p => p.saletotal),
        //                                brand = g.Key.brand,
        //                                category = g.Key.category,
        //                                sale_date = Convert.ToDateTime(g.Key.sale_date),
        //                                itemname = g.Key.itemname
        //                            }
        //                           ).ToList();
        //                }
        //                else if (srdetails.rtype.Equals("DO"))
        //                {

        //                    list = (from d in data
        //                            where
        //                            Convert.ToDateTime(d.sale_date) == fdate
        //                            group d by new
        //                            {
        //                                d.sale_date,
        //                                d.item_category,
        //                                d.item_brand,
        //                                d.brand,
        //                                d.category,
        //                                d.itemname
        //                            } into g
        //                            select new SalesItemServicesReport()
        //                            {
        //                                item_category = (Int32)g.Key.item_category,
        //                                item_brand = (Int32)g.Key.item_brand,
        //                                salecount = (float)g.Sum(p => p.qty_issued),
        //                                saletotal = (float)g.Sum(p => p.total),
        //                                brand = g.Key.brand,
        //                                category = g.Key.category,
        //                                sale_date = Convert.ToDateTime(g.Key.sale_date),
        //                                itemname = g.Key.itemname
        //                            }
        //                           ).Union
        //                           (from t in data1
        //                            where
        //                               Convert.ToDateTime(t.sale_date) == fdate
        //                            group t by new
        //                            {
        //                                t.sale_date,
        //                                t.item_category,
        //                                t.item_brand,
        //                                t.brand,
        //                                t.category,
        //                                t.itemname
        //                            } into g
        //                            select new SalesItemServicesReport()
        //                            {
        //                                item_category = (Int32)g.Key.item_category,
        //                                item_brand = (Int32?)null,
        //                                salecount = (float)g.Sum(p => p.salecount),
        //                                saletotal = (float)g.Sum(p => p.saletotal),
        //                                brand = g.Key.brand,
        //                                category = g.Key.category,
        //                                sale_date = Convert.ToDateTime(g.Key.sale_date),
        //                                itemname = g.Key.itemname
        //                            }
        //                           ).ToList();
        //                }
        //            }
        //            else
        //            {

        //                var data = (from i in db.SaleItemViews
        //                            where i.item_category == categoryid
        //                            select new
        //                            {
        //                                item_category = i.item_category,
        //                                item_brand = i.item_brand,
        //                                qty_issued = i.qty_issued,
        //                                total = i.total,
        //                                sale_date = i.sale_date,
        //                                brand = i.brand,
        //                                category = i.category,
        //                                itemname = i.item_name
        //                            }).ToList();

        //                var data1 = (from s in db.SaleServicesViews
        //                             select new
        //                             {
        //                                 item_category = s.item_category,
        //                                 item_brand = s.service_id,
        //                                 salecount = s.qty,
        //                                 saletotal = s.total,
        //                                 brand = s.service,
        //                                 category = s.category,
        //                                 sale_date = s.sale_date,
        //                                 itemname = s.itemname
        //                             }).ToList();
        //                if (srdetails.rtype.Equals("DP"))
        //                {



        //                    list = (from d in data
        //                            where
        //                            Convert.ToDateTime(d.sale_date) >= fdate && Convert.ToDateTime(d.sale_date) <= tdate
        //                            group d by new
        //                            {
        //                                d.sale_date,
        //                                d.item_category,
        //                                d.item_brand,
        //                                d.brand,
        //                                d.category,
        //                                d.itemname
        //                            } into g
        //                            select new SalesItemServicesReport()
        //                            {
        //                                item_category = (Int32)g.Key.item_category,
        //                                item_brand = (Int32)g.Key.item_brand,
        //                                salecount = (float)g.Sum(p => p.qty_issued),
        //                                saletotal = (float)g.Sum(p => p.total),
        //                                brand = g.Key.brand,
        //                                category = g.Key.category,
        //                                sale_date = Convert.ToDateTime(g.Key.sale_date),
        //                                itemname = g.Key.itemname
        //                            }
        //                           ).Union
        //                           (from t in data1
        //                            where
        //                               Convert.ToDateTime(t.sale_date) >= fdate && Convert.ToDateTime(t.sale_date) <= tdate
        //                            group t by new
        //                            {
        //                                t.sale_date,
        //                                t.item_category,
        //                                t.item_brand,
        //                                t.brand,
        //                                t.category,
        //                                t.itemname
        //                            } into g
        //                            select new SalesItemServicesReport()
        //                            {
        //                                item_category = (Int32)g.Key.item_category,
        //                                item_brand = (Int32?)null,
        //                                salecount = (float)g.Sum(p => p.salecount),
        //                                saletotal = (float)g.Sum(p => p.saletotal),
        //                                brand = g.Key.brand,
        //                                category = g.Key.category,
        //                                sale_date = Convert.ToDateTime(g.Key.sale_date),
        //                                itemname = g.Key.itemname
        //                            }
        //                           ).ToList();
        //                }
        //                else if (srdetails.rtype.Equals("DO"))
        //                {

        //                    list = (from d in data
        //                            where
        //                            Convert.ToDateTime(d.sale_date) == fdate
        //                            group d by new
        //                            {
        //                                d.sale_date,
        //                                d.item_category,
        //                                d.item_brand,
        //                                d.brand,
        //                                d.category,
        //                                d.itemname
        //                            } into g
        //                            select new SalesItemServicesReport()
        //                            {
        //                                item_category = (Int32)g.Key.item_category,
        //                                item_brand = (Int32)g.Key.item_brand,
        //                                salecount = (float)g.Sum(p => p.qty_issued),
        //                                saletotal = (float)g.Sum(p => p.total),
        //                                brand = g.Key.brand,
        //                                category = g.Key.category,
        //                                sale_date = Convert.ToDateTime(g.Key.sale_date),
        //                                itemname = g.Key.itemname

        //                            }
        //                           ).Union
        //                           (from t in data1
        //                            where
        //                               Convert.ToDateTime(t.sale_date) == fdate
        //                            group t by new
        //                            {
        //                                t.sale_date,
        //                                t.item_category,
        //                                t.item_brand,
        //                                t.brand,
        //                                t.category,
        //                                t.itemname
        //                            } into g
        //                            select new SalesItemServicesReport()
        //                            {
        //                                item_category = (Int32)g.Key.item_category,
        //                                item_brand = (Int32?)null,
        //                                salecount = (float)g.Sum(p => p.salecount),
        //                                saletotal = (float)g.Sum(p => p.saletotal),
        //                                brand = g.Key.brand,
        //                                category = g.Key.category,
        //                                sale_date = Convert.ToDateTime(g.Key.sale_date),
        //                                itemname = g.Key.itemname
        //                            }
        //                           ).ToList();
        //                }
        //            }





        //        }
        //    }
        //    return View(list);
        //}

        //[HttpPost]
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

        public ActionResult GetQuotations(int page = 1, string sort = "quot_id", string sortdir = "asc", string search = "")
        {
            int pageSize = 10;
            int totalRecord = 0;
            if (page < 1) page = 1;
            int skip = (page * pageSize) - pageSize;
            var data = GetQuotationsDtl(search, sort, sortdir, skip, pageSize, out totalRecord);
            ViewBag.TotalRows = totalRecord;
            ViewBag.search = search;
            return View(data);

            //var s = result;
          //  var item = db.tblQuotationDetails.Where(s => s.quot_status == "Approved").OrderByDescending(c => c.quot_date).ToPagedList(pageNumber: page ?? 1, pageSize: 20);
            //var item = result.ToPagedList(pageNumber: page ?? 1, pageSize: 20);

           // return View(item);
        }

        public List<PharmacyPOS.tblQuotationDetail> GetQuotationsDtl(string search, string sort, string sortdir, int skip, int pageSize, out int totalRecord)
        {

            var v = (from a in db.tblQuotationDetails
                     where
                             a.quot_id.Contains(search) ||
                             a.tblSalesRep.first_name.Contains(search) ||
                             a.tbCustomer.Cusname.Contains(search) //||
                             //a.quot_date.Contains(search) //||
                            // a.invoice_status.Contains(search)
                     select a);
            totalRecord = v.Count();
            v = v.OrderBy(sort + " " + sortdir);
            if (pageSize > 0)
            {
                v = v.Skip(skip).Take(pageSize);
            }
            return v.ToList();
        }

        //public ActionResult GetTobeApprovedInvoices(int? page)
        //{


        //    //var s = result;
        //    var item = db.tblSalesDetails.Where(s => s.invoice_status == "Pending").OrderByDescending(c => c.sale_date).ToPagedList(pageNumber: page ?? 1, pageSize: 20);
        //    //var item = result.ToPagedList(pageNumber: page ?? 1, pageSize: 20);

        //    return View(item);
        //}

       
        public ActionResult PaymentDetails()
        {

            ViewData["SalesRep"] = new SelectList(db.tblSalesReps, "rep_id", "first_name");

            return View();
        }

        //public ActionResult EnterInvoicePayments(string inv)
        //{



        //}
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
           // var query = db.tbCustomers.Where(x => x.rep_id == id);
            var query = db.tbCustomers;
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
            string caddress = "";
            string totdue = "";
           
            int cid = Convert.ToInt32(id);
          
            var custdtls = db.tbCustomers.Where(x => x.cust_id == cid).ToList();
            if (custdtls.Count() > 0)
            {
                foreach (var v in custdtls)
                {
                    caddress = v.Cusaddress;
                    totdue = v.Due_amount.ToString();
                   
                }
            }

             return Json(new { cadd = caddress, tdue = totdue }, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetServiceNo(string iname)
        {
            List<SelectListItem> states = new List<SelectListItem>();
            var result = (from r in db.tblServices
                          where r.service.ToLower().Equals(iname.ToLower())
                          select new { r.service_id, r.service });
            if (result.Count() > 0)
            {
                foreach (var v in result)
                {
                    states.Add(new SelectListItem { Text = v.service, Value = v.service_id.ToString() });
                }
            }

            return Json(new SelectList(states, "Value", "Text"));
        }

        public JsonResult GetItemStock(string sid, string ino)
        {
            string stk = "";

            var results = from b in db.ItemStoreDetails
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
            string itemname = "";
            string itemno = "";
           // string st = "";

            var result = (from r in db.invt_Item
                          where r.item_name.ToLower().Equals(iname.ToLower())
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
            var query = db.invt_Item.Where(x=>x.item_name.Contains(term))
                .Select(y => y.item_name).ToList();


            items = query;
            // return Json(items, JsonRequestBehavior.AllowGet);
            return Json(items, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult AutoCompleteMachineItem(string term)
        //{

        //    List<string> items = new List<string>();
        //    //items = db.invt_Item.Where(x => x.item_name.Contains(term))
        //    // .Select(y => y.item_name).ToList();
        //    //var query = db.invt_Item.Where(x => x.item_category == id && x.item_type == tid && x.item_brand == bid && x.item_name.Contains(term))
        //    // .Select(y => y.item_name).ToList();

        //    // when we use brand to get item name we use this
        //    // var query = db.invt_Item.Where(x => x.item_category == id && x.item_brand == bid && x.item_name.Contains(term))
        //    var query = db.invt_Item.Where(x => x.groupid == 2 && x.item_name.Contains(term))
        //          .Select(y => y.item_name).ToList();




        //    items = query;
        //    // return Json(items, JsonRequestBehavior.AllowGet);
        //    return Json(items, JsonRequestBehavior.AllowGet);
        //}

        public JsonResult AutoCompleteService(string term)
        {
            List<string> service = new List<string>();
            service = db.tblServices.Where(x => x.service.Contains(term))
                    .Select(y => y.service).ToList();
            return Json(service, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewQuotation(string quotid)
        {
            // string saleid=sid;
            double ftotal = 0.0;
            QuotationDetails quotdetails = new QuotationDetails();
            List<QuotationItemDetails> quotitems = new List<QuotationItemDetails>();
            quotitems = (from i in db.QuotationItemVws.Where(x => x.quot_id == quotid)
                         select new QuotationItemDetails() { item_no = i.item_no, item_name = (i.brand + i.item_name), qty_issued = ((float)i.qty_issued), unit_price = ((float)i.unit_price), total = ((float)i.total) }).ToList();
                         //.Union
                         //(from s in db.SaleServicesViews.Where(y => y.sales_id == saleid)
                         // select new ItemServicesSaleDetails() { item_no = s.service_id, item_name = s.itemname, qty_issued = ((float)s.qty), unit_price = ((float)s.unit_price), total = ((float)s.total) }).ToList();



            quotdetails = (from n in db.tblQuotationDetails
                            join r in db.tblSalesReps on n.rep_id equals r.rep_id
                            join c in db.tbCustomers on n.cust_id equals c.cust_id
                           where n.quot_id == quotid
                            select new QuotationDetails { rep_id = n.rep_id, rep_name = r.first_name, cust_id = n.cust_id, custname = c.Cusname, cust_address = n.cust_address, quot_date = n.quot_date, quot_type = n.quot_type }).FirstOrDefault();


            quotdetails.QuotationItemDetails = quotitems;

            foreach (var i in quotitems)
            {
                ftotal = ftotal +(float) i.total;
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


            return View(quotdetails);
        }


        [HttpPost]
        public JsonResult SaveOrder(QuotationDetails O)
        {
            bool status = false;
          //  string quot_id = "";
            //string pstatus = "";
            var quotid = "";
            if (ModelState.IsValid)
            {


                //var maxid = db.tblSalesDetails.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.sales_id);

                var maxid = (from o in db.tblQuotationDetails
                             let num = db.tblQuotationDetails.Select(i => i.quot_id.Substring(6, (int)i.quot_id.Length - 4)).Cast<int>().Max()
                             select num).FirstOrDefault();


                if (maxid==0)
                {
                    quotid = "Q"+DateTime.Now.Year+"/" + 1000;
                }
                else
                {
                    // var sid = maxid.Substring(2, (maxid.Length - 2));
                    var sid = maxid;
                    quotid = "Q" + DateTime.Now.Year + "/" + (Convert.ToInt32(sid) + 1);
                }


                var quotdetails = new tblQuotationDetail { quot_id = quotid, rep_id = O.rep_id, cust_id = Convert.ToInt32(O.cust_id), cust_address = O.cust_address, store_id = "ST1", quot_date = O.quot_date, quot_type = O.quot_type, quot_amount = O.quot_amount, tax_amount = O.tax_amount,remarks = O.remarks, quot_status = "Approved" };
                db.tblQuotationDetails.Add(quotdetails);
                db.SaveChanges();



                foreach (var i in O.QuotationItemDetails)
                {
                    if (i.item_no.ToLower().Contains("CI".ToLower()))
                    {
                        Double total = ((((Double)i.unit_price) * ((Int32)i.qty_issued)) - (i.discount));
                        var itemdetails = new tblQuotationItemDetail { quot_id = quotid, item_no = i.item_no, qty_issued = ((Int32)i.qty_issued), unit_price = i.unit_price, discount = i.discount, total = total };


                        ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
                                                        where s.item_no == i.item_no
                                                        select s).First();
                        var balanceqty = stockbalance.new_balance;
                        var newbalance = (Int32)balanceqty - (Int32)i.qty_issued;
                        if (newbalance >= 0)
                        {
                            db.tblQuotationItemDetails.Add(itemdetails);
                            db.SaveChanges();

                        //    var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "OUT", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = ((Int32)i.qty_issued), balance_qty = newbalance };
                        //    db.ItemTransactions.Add(transactions);
                        //    db.SaveChanges();



                        //    ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
                        //    if (d != null)
                        //    {
                        //        var pbalance = d.new_balance;

                        //        d.new_balance = (Int32)newbalance;
                        //        d.prev_balance = (Int32)pbalance;
                        //        d.trn_qty = (Int32)i.qty_issued;
                        //        d.trn_date = DateTime.Now;

                        //        db.Entry(d).State = EntityState.Modified;
                        //        db.SaveChanges();
                        //    }
                        }
                    }
                    else if (i.item_no.ToLower().Contains("SV".ToLower()))
                    {

                        //Double total1 = ((Double)i.unit_price) * ((Int32)i.qty_issued);
                        //var servicedetails = new tblServiceSaleDetail { sales_id = saleid, service_id = i.item_no, qty = i.qty_issued, unit_price = i.unit_price, total = total1 };
                        //db.tblServiceSaleDetails.Add(servicedetails);
                        //db.SaveChanges();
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

                //if (O.PaymentDetails.Count() > 0)
                //{
                //    foreach (var p in O.PaymentDetails)
                //    {

                //        var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = p.pay_amount, pay_method = p.pay_method, bank_name = p.bank_name, cheque_no = p.cheque_no, chequedue_date = p.chequedue_date, payment_date = DateTime.Now, invoice_amount = O.invoice_amount, balance_amount = p.balance_amount, remarks = p.remarks, referance_no = p.referance_no, pay_status = pstatus };
                //        db.tblPaymentDetails.Add(paymentdtls);
                //        db.SaveChanges();

                //    }
                //}
                //else
                //{
                //    var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = O.paid_amount, pay_method = "Cash", invoice_amount = O.invoice_amount, payment_date = DateTime.Now, balance_amount = O.balance, pay_status = pstatus };

                //    db.tblPaymentDetails.Add(paymentdtls);
                //    db.SaveChanges();
                //}

                //var customerdtl = db.tbCustomers.Where(x => x.cust_id == O.cust_id).FirstOrDefault();
                //if (customerdtl != null)
                //{
                //    customerdtl.Due_amount = O.balance;
                //    db.Entry(customerdtl).State = EntityState.Modified;
                //    db.SaveChanges();
                //}

                var icount = (from tb in db.tblQuotationItemDetails.AsEnumerable()
                              where tb.quot_id == quotid
                              select tb).Count();

                //var iservice = (from sv in db.tblServiceSaleDetails.AsEnumerable()
                //                where sv.sales_id == saleid
                //                select sv).Count();

                int allrows = Convert.ToInt32(icount);// +Convert.ToInt32(iservice);
                if (allrows <= 0)
                {
                    tblQuotationDetail sdetails = db.tblQuotationDetails.Find(quotid);
                    db.tblQuotationDetails.Remove(sdetails);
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

            var result = new { status = status, quot_id = quotid };
            return new JsonResult { Data = result };
        }

        //[HttpPost]
        //public JsonResult SaveMachineOrder(ItemSales O)
        //{
        //    bool status = false;
        //    string sales_id = "";
        //    string pstatus = "";
        //    var saleid = "";
        //    if (ModelState.IsValid)
        //    {


        //        //var maxid = db.tblSalesDetails.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.sales_id);

        //        var maxid = (from o in db.tblSalesDetails
        //                     let num = db.tblSalesDetails.Select(i => i.sales_id.Substring(2, (int)i.sales_id.Length - 2)).Cast<int>().Max()
        //                     select num).FirstOrDefault();


        //        if (maxid.Equals("0"))
        //        {
        //            saleid = "SL" + 1;
        //        }
        //        else
        //        {
        //            // var sid = maxid.Substring(2, (maxid.Length - 2));
        //            var sid = maxid;
        //            saleid = "SL" + (Convert.ToInt32(sid) + 1);
        //        }


        //        var saledetails = new tblSalesDetail { sales_id = saleid, rep_id = O.rep_id, cust_id = Convert.ToInt32(O.cust_id), cust_address = O.cust_address, store_id = "ST1", sale_date = O.sale_date, sale_type = O.sale_type, invoice_amount = O.invoice_amount, tax_amount = O.tax, due_amount = O.balance, paid_amount = O.paid_amount, remarks = O.remarks, invoice_status = "Pending" };
        //        db.tblSalesDetails.Add(saledetails);
        //        db.SaveChanges();



        //        foreach (var i in O.SaleItemDetails)
        //        {
        //            if (i.item_no.ToLower().Contains("CI".ToLower()))
        //            {
        //                Double total = ((((Double)i.unit_price) * ((Int32)i.qty_issued)) - (i.discount));
        //                var itemdetails = new tblSalesItemDetail { sales_id = saleid, item_no = i.item_no, qty_issued = ((Int32)i.qty_issued), unit_price = i.unit_price, discount = i.discount, total = total };


        //                ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
        //                                                where s.item_no == i.item_no
        //                                                select s).First();
        //                var balanceqty = stockbalance.new_balance;
        //                var newbalance = (Int32)balanceqty - (Int32)i.qty_issued;
        //                if (newbalance >= 0)
        //                {
        //                    db.tblSalesItemDetails.Add(itemdetails);
        //                    db.SaveChanges();

        //                    //var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "OUT", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = ((Int32)i.qty_issued), balance_qty = newbalance };
        //                    //db.ItemTransactions.Add(transactions);
        //                    //db.SaveChanges();



        //                    //ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
        //                    //if (d != null)
        //                    //{
        //                    //    var pbalance = d.new_balance;

        //                    //    d.new_balance = (Int32)newbalance;
        //                    //    d.prev_balance = (Int32)pbalance;
        //                    //    d.trn_qty = (Int32)i.qty_issued;
        //                    //    d.trn_date = DateTime.Now;

        //                    //    db.Entry(d).State = EntityState.Modified;
        //                    //    db.SaveChanges();
        //                    //}
        //                }
        //            }
        //            else if (i.item_no.ToLower().Contains("SV".ToLower()))
        //            {

        //                Double total1 = ((Double)i.unit_price) * ((Int32)i.qty_issued);
        //                var servicedetails = new tblServiceSaleDetail { sales_id = saleid, service_id = i.item_no, qty = i.qty_issued, unit_price = i.unit_price, total = total1 };
        //                db.tblServiceSaleDetails.Add(servicedetails);
        //                db.SaveChanges();
        //            }




        //        }

        //        //if (O.balance == 0)
        //        //{
        //        //    pstatus = "C";
        //        //}
        //        //else
        //        //{
        //        //    pstatus = "P";
        //        //}
        //        pstatus = "PA";
        //        if (O.PaymentDetails.Count() > 0)
        //        {
        //            foreach (var p in O.PaymentDetails)
        //            {

        //                var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = p.pay_amount, pay_method = p.pay_method, bank_name = p.bank_name, cheque_no = p.cheque_no, chequedue_date = p.chequedue_date, payment_date = DateTime.Now, invoice_amount = O.invoice_amount, balance_amount = p.balance_amount, remarks = p.remarks, referance_no = p.referance_no, pay_status = pstatus };
        //                db.tblPaymentDetails.Add(paymentdtls);
        //                db.SaveChanges();

        //            }
        //        }
        //        else
        //        {
        //            var paymentdtls = new tblPaymentDetail { invoice_no = saleid, customer_id = Convert.ToInt32(O.cust_id), pay_amount = O.paid_amount, pay_method = "Cash", invoice_amount = O.invoice_amount, payment_date = DateTime.Now, balance_amount = O.balance, pay_status = pstatus };

        //            db.tblPaymentDetails.Add(paymentdtls);
        //            db.SaveChanges();
        //        }

        //        //var customerdtl = db.tbCustomers.Where(x => x.cust_id == O.cust_id).FirstOrDefault();
        //        //if (customerdtl != null)
        //        //{
        //        //    customerdtl.Due_amount = O.balance;
        //        //    db.Entry(customerdtl).State = EntityState.Modified;
        //        //    db.SaveChanges();
        //        //}

        //        var icount = (from tb in db.tblSalesItemDetails.AsEnumerable()
        //                      where tb.sales_id == saleid
        //                      select tb).Count();

        //        var iservice = (from sv in db.tblServiceSaleDetails.AsEnumerable()
        //                        where sv.sales_id == saleid
        //                        select sv).Count();

        //        int allrows = Convert.ToInt32(icount) + Convert.ToInt32(iservice);
        //        if (allrows <= 0)
        //        {
        //            tblSalesDetail sdetails = db.tblSalesDetails.Find(saleid);
        //            db.tblSalesDetails.Remove(sdetails);
        //            db.SaveChanges();

        //            status = false;
        //        }
        //        else
        //        {
        //            status = true;
        //        }
        //        // db.tblSalesDetails.Add(sales);
        //        // db.SaveChanges();

        //        //}
        //    }
        //    else
        //    {
        //        status = false;
        //    }

        //    ////// have to send email to knowing approve the invoice/////////////////////


        //    ////////////////////////////////////////////////////////////////////////

        //    var result = new { status = status, sales_id = saleid };
        //    return new JsonResult { Data = result };
        //}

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
