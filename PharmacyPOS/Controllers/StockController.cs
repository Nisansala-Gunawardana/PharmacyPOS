using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PharmacyPOS.Models;
using Microsoft.Reporting.WebForms;
using PagedList;
using WebMatrix.WebData;
using System.Linq.Dynamic;
namespace PharmacyPOS.Controllers
{
    public class StockController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();
        //
        // GET: /Stock/

        public ActionResult Index(string Item_name="")
        {
            if (Session["active"] != null)
            {
               
                var iname = Item_name.Trim();
                //var itemlist = from i in db.invt_Item
                //           join s in db.ItemStoreDetails on i.item_no equals s.item_no
                //          // join g in db.tblProductGroups on i.groupid equals g.groupId
                //           join c in db.tbItemCategories on i.item_category equals c.category_id
                //          // join b in db.tbBrands on i.item_brand equals b.brandId
                //          // select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itembrand = b.brand, itemname = i.item_name, onhand = (int)s.new_balance };
                //select new ItemStock { itemno = i.item_no, itemcategory = c.category, itemname = i.item_name, onhand = (int)s.new_balance };
                if (iname == "")
                {
                    var itemlist = from i in db.InvtItemDetailsVws
                                   select new ItemStock { itemno = i.item_no, itemcategory = i.category, itemname = i.item_name, onhand = (int)i.new_balance };
                    return View(itemlist);
                }
                else
                {
                    var itemlist = from i in db.InvtItemDetailsVws where i.item_name==iname
                                   select new ItemStock { itemno = i.item_no, itemcategory = i.category, itemname = i.item_name, onhand = (int)i.new_balance };
                    return View(itemlist);
                }


                
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //public ActionResult Edit(string id)
        //{

        //  var itemlist = from i in db.invt_Item
        //                 join s in db.ItemStoreDetails on i.item_no equals s.item_no
        //                 join g in db.tblProductGroups on i.groupid equals g.groupId
        //                 join c in db.tbItemCategories on i.item_category equals c.category_id where i.item_no==id
        //                 select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itemname = i.item_name, onhand = (int)s.new_balance };
        //  return PartialView(itemlist);

        //}

        [HttpPost]
        public ActionResult Index(FormCollection t)
        {
            int j = 0;
            ItemStock itemstock = new ItemStock();
            if (ModelState.IsValid)
            {
                var itemidArray = t.GetValues("item.itemno");
                var onhandArray = t.GetValues("item.onhand");
                var qtyreceivedArray = t.GetValues("item.count");

                for (j = 0; j < itemidArray.Count(); j++)
                {
                    //User usr = db.Users.Find(Convert.ToInt32(UserIDArray[i]));
                    //usr.FirstName = UserFirstNameArray[i];
                    //usr.LastName = UserLastNameArray[i];
                    //db.Entry(usr).State = EntityState.Modified;
                    if (Convert.ToInt32(qtyreceivedArray[j]) > 0)
                    {
                        var balanceqty = Convert.ToInt32(onhandArray[j]) + Convert.ToInt32(qtyreceivedArray[j]);
                        var transactions = new ItemTransaction { item_no = itemidArray[j], trn_type = "IN", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = Convert.ToInt32(onhandArray[j]), trn_qty = Convert.ToInt32(qtyreceivedArray[j]), balance_qty = balanceqty };
                        db.ItemTransactions.Add(transactions);
                        db.SaveChanges();

                        var ino = itemidArray[j];

                        ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == ino).First();
                        if (d != null)
                        {
                            var pbalance = d.new_balance;

                            d.new_balance = (Int32)balanceqty;
                            d.prev_balance = (Int32)pbalance;
                            d.trn_qty = Convert.ToInt32(qtyreceivedArray[j]);
                            d.trn_date = DateTime.Now;

                            db.Entry(d).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                    }
                }

                //itemstock = from i in db.invt_Item
                //               join s in db.ItemStoreDetails on i.item_no equals s.item_no
                //               join g in db.tblProductGroups on i.groupid equals g.groupId
                //               join c in db.tbItemCategories on i.item_category equals c.category_id
                //               select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itemname = i.item_name, onhand = (int)s.new_balance };

                //return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        public ActionResult SearchStock(int page = 1, string sort = "itemname", string sortdir = "asc", string Item_name = "")
        {
            if (Session["active"] != null)
            {
                string search = Item_name;
                int pageSize = 30;
                int totalRecord = 0;
                if (page < 1) page = 1;
                int skip = (page * pageSize) - pageSize;
                var data = GetStock(search, sort, sortdir, skip, pageSize, out totalRecord);
                ViewBag.TotalRows = totalRecord;
                ViewBag.search = search;
                return View(data.ToPagedList(pageNumber: page, pageSize: pageSize));
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }
        public List<PharmacyPOS.Models.ItemStock> GetStock(string search, string sort, string sortdir, int skip, int pageSize, out int totalRecord)
        {

            //var v = (from i in db.invt_Item
            //         join s in db.ItemStoreDetails on i.item_no equals s.item_no
            //        // join g in db.tblProductGroups on i.groupid equals g.groupId
            //         join c in db.tbItemCategories on i.item_category equals c.category_id
            //       //  join b in db.tbBrands on i.item_brand equals b.brandId
            //         where
            //                // g.pgroup.Contains(search) ||
            //                 c.category.Contains(search) ||
            //                // b.brand.Contains(search) ||
            //                 i.item_name.Contains(search) //||
            //                // s.new_balance.Contains(search)
            //         //select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itembrand = b.brand, itemname = i.item_name, onhand = (int)s.new_balance });
            //select new ItemStock { itemno = i.item_no, itemcategory = c.category, itemname = i.item_name, onhand = (int)s.new_balance });
            var v = (from i in db.InvtItemDetailsVws
                     where i.category.Contains(search) || i.item_name.Contains(search)
                     select new ItemStock { itemno = i.item_no, itemcategory = i.category, itemname = i.item_name, onhand = (int)i.new_balance });

            totalRecord = v.Count();

            v = v.OrderBy(sort + " " + sortdir);
            //if (pageSize > 0)
            //{
            //    v = v.Skip(skip).Take(pageSize);
            //}
            return v.ToList();
        }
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
            var query = db.invt_Item.Where(x => x.item_name.StartsWith(term))
          .Select(y => y.item_name).ToList();

            items = query;
            // return Json(items, JsonRequestBehavior.AllowGet);
            return Json(items, JsonRequestBehavior.AllowGet);
        }

        //public ActionResult StockDetails()
        //{
        //    var categorylst = (from i in db.tbItemCategories
        //                       select i
        //                       );
        //    ViewBag.Categories = categorylst;
        //    return View();
        //}
        //[HttpPost]
        public ActionResult StockDetails(int ? page,int? category)
        {
            if (Session["active"] != null)
            {
                if (category != null)
                { 
                ViewBag.category = category;
            }
                List<SelectListItem> states = new List<SelectListItem>();
                var query = (from i in db.tbItemCategories
                                   select i);
                if (query.Count() > 0)
                {
                    foreach (var v in query)
                    {
                        states.Add(new SelectListItem { Text = v.category, Value = v.category_id.ToString() });
                    }
                }
                ViewBag.Categories = states;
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

                List<ItemStock> itemstock = new List<ItemStock>();
                if (category.Equals(null))
                {
                    itemstock = (from i in db.invt_Item
                                 join s in db.ItemStoreDetails on i.item_no equals s.item_no
                                 //join g in db.tblProductGroups on i.groupid equals g.groupId
                                 join c in db.tbItemCategories on i.item_category equals c.category_id
                                 // join b in db.tbBrands on i.item_brand equals b.brandId
                                 //select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itembrand = b.brand, itemname = i.item_name, onhand = (int)s.new_balance }).ToList();
                                 select new ItemStock { itemno = i.item_no, itemcategory = c.category, itemname = i.item_name, onhand = (int)s.new_balance }).ToList();

                    return View(itemstock.OrderBy(c => c.itemgroup).ToPagedList(pageNumber: page ?? 1, pageSize: 20));
                }
                else
                {
                   
                    //int cat = Convert.ToInt32( Session["category"]);
                    itemstock = (from i in db.invt_Item
                                 join s in db.ItemStoreDetails on i.item_no equals s.item_no
                                 //join g in db.tblProductGroups on i.groupid equals g.groupId
                                 join c in db.tbItemCategories on i.item_category equals c.category_id
                                 where i.item_category==category
                                 // join b in db.tbBrands on i.item_brand equals b.brandId
                                 //select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itembrand = b.brand, itemname = i.item_name, onhand = (int)s.new_balance }).ToList();
                                 select new ItemStock { itemno = i.item_no, itemcategory = c.category, itemname = i.item_name, onhand = (int)s.new_balance }).ToList();

                    return View(itemstock.OrderBy(c => c.itemcategory).ToPagedList(pageNumber: page ?? 1, pageSize: 20));
                }
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //public ActionResult GetCategoryStockDetails()
        //{
        //    return View()
        //}

        public PartialViewResult ItemStock(int ? page)
        {
            List<ItemStock> itemstock = new List<ItemStock>();
            itemstock = (from i in db.invt_Item
                         join s in db.ItemStoreDetails on i.item_no equals s.item_no
                         //join g in db.tblProductGroups on i.groupid equals g.groupId
                         join c in db.tbItemCategories on i.item_category equals c.category_id
                       //  join b in db.tbBrands on i.item_brand equals b.brandId
                       //  select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itembrand = b.brand, itemname = i.item_name, onhand = (int)s.new_balance }).ToList();
                         select new ItemStock { itemno = i.item_no,itemcategory = c.category,itemname = i.item_name, onhand = (int)s.new_balance }).ToList();

            return PartialView("_ItemStock", itemstock.OrderBy(c => c.itemgroup).ToPagedList(pageNumber: page ?? 1, pageSize: 20));
        }

        public ActionResult SearchItemStock(int page = 1, string sort = "itemname", string sortdir = "asc", string search = "")
        {
            if (Session["active"] != null)
            {
                int pageSize = 10;
                int totalRecord = 0;
                if (page < 1) page = 1;
                int skip = (page * pageSize) - pageSize;
                List<ItemStock> itemstock = new List<ItemStock>();
                itemstock = GetStock(search, sort, sortdir, skip, pageSize, out totalRecord);
                ViewBag.TotalRows = totalRecord;
                ViewBag.search = search;
                return PartialView("_ItemStock", itemstock.OrderBy(c => c.itemgroup).ToPagedList(pageNumber: page, pageSize: 20));
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }
        //public ActionResult SearchStock(string item_brand, string search)
        //{
        //    ViewData["brand"] = new SelectList(db.tbBrands, "brandId", "Brand");
        //    List<ItemStock> sitem = new List<ItemStock>();

        //    int ibrand = Convert.ToInt32(item_brand);

        //    if (search != null)
        //    {
        //        sitem = (from i in db.invt_Item
        //                 join s in db.ItemStoreDetails on i.item_no equals s.item_no
        //                 join g in db.tblProductGroups on i.groupid equals g.groupId
        //                 join c in db.tbItemCategories on i.item_category equals c.category_id
        //                 join b in db.tbBrands on i.item_brand equals b.brandId
        //                 where i.item_name.Contains(search) && i.item_brand == ibrand
        //                 select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itembrand = b.brand, itemname = i.item_name, onhand = (int)s.new_balance }).ToList();

        //    }
        //    else
        //    {
        //        sitem = (from i in db.invt_Item
        //                 join s in db.ItemStoreDetails on i.item_no equals s.item_no
        //                 join g in db.tblProductGroups on i.groupid equals g.groupId
        //                 join c in db.tbItemCategories on i.item_category equals c.category_id
        //                 join b in db.tbBrands on i.item_brand equals b.brandId
        //                 select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itembrand = b.brand, itemname = i.item_name, onhand = (int)s.new_balance }).ToList();

        //    }
        //    return View("Searchstock",sitem);
        //}

        public ActionResult Report(string id)
        {
            if (Session["active"] != null)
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

                LocalReport lr = new LocalReport();
                string path = Path.Combine(Server.MapPath("~/Report"), "StockReport.rdlc");
                if (System.IO.File.Exists(path))
                {
                    lr.ReportPath = path;
                }
                else
                {
                    return View("StockDetails");
                }

                List<StockView> istock = new List<StockView>();
                //istock = (from i in db.invt_Item
                //             join s in db.ItemStoreDetails on i.item_no equals s.item_no
                //             join g in db.tblProductGroups on i.groupid equals g.groupId
                //             join c in db.tbItemCategories on i.item_category equals c.category_id
                //             join b in db.tbBrands on i.item_brand equals b.brandId
                //             join t in db.tblTypes on i.item_type equals t.typeid
                //             select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category,itemtype=t.type, itembrand = b.brand, itemname = i.item_name, onhand = (int)s.new_balance }).ToList();
                //
                istock = db.StockViews.ToList();

                ReportDataSource rd = new ReportDataSource("StockDtlDataSet", istock);
                lr.DataSources.Add(rd);
                string reportType = id;
                string mimeType;
                string encoding;
                string fileNameExtension;

                string deviceInfo = "<DeviceInfo>" +
                                     "  <OutputFormat>" + id + "</OutputFormat>" +
                                     "  <PageWidth>8.3in</PageWidth>" +
                                     "  <PageHeight>11.7in</PageHeight>" +
                                     "  <MarginTop>0.5in</MarginTop>" +
                                     "  <MarginLeft>0.5in</MarginLeft>" +
                                     "  <MarginRight>0.5in</MarginRight>" +
                                     "  <MarginBottom>0.5in</MarginBottom>" +
                                     "</DeviceInfo>";

                Warning[] warnings;
                string[] streams;
                byte[] renderedBytes;

                renderedBytes = lr.Render(
                    reportType,
                    deviceInfo,
                    out mimeType,
                    out encoding,
                    out fileNameExtension,
                    out streams,
                    out warnings);
                return File(renderedBytes, mimeType);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        [HttpGet]
        public ActionResult AddEditRecord(string id)
        {
            if (Session["active"] != null)
            {
                if (this.ControllerContext.HttpContext.Request.IsAjaxRequest())
                {

                    if (id != null)
                    {

                        ViewBag.IsUpdate = true;
                        ItemStock itemstock = new ItemStock();
                        itemstock = (from i in db.invt_Item
                                     join s in db.ItemStoreDetails on i.item_no equals s.item_no
                                    // join g in db.tblProductGroups on i.groupid equals g.groupId
                                     join c in db.tbItemCategories on i.item_category equals c.category_id
                                     where i.item_no == id
                                    // select new ItemStock { itemno = i.item_no, itemgroup = g.pgroup, itemcategory = c.category, itemname = i.item_name, onhand = (int)s.new_balance }).Single();
                                    select new ItemStock { itemno = i.item_no, itemcategory = c.category, itemname = i.item_name, onhand = (int)s.new_balance }).Single();



                        return PartialView("_Edit", itemstock);

                    }

                    ViewBag.IsUpdate = false;

                    return PartialView("_Edit");

                }
                return PartialView("_Edit");
                //else
                //{

                //    if (id != null)
                //    {

                //        ViewBag.IsUpdate = true;

                //        Student student = db.Students.Where(m => m.StudentID == id).FirstOrDefault();

                //        return PartialView("StudentData", student);

                //    }

                //    ViewBag.IsUpdate = false;

                //    return View("StudentData");

                //}
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }

        }

        [HttpPost]
        public ActionResult AddEditRecord(ItemStock itemstock)
        {
            if (ModelState.IsValid)
            {

                try
                {


                    var balanceqty = (Int32)itemstock.onhand + (Int32)itemstock.count;

                    var transactions = new ItemTransaction { item_no = itemstock.itemno, trn_type = "IN", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = itemstock.onhand, trn_qty = itemstock.count, balance_qty = balanceqty };
                    db.ItemTransactions.Add(transactions);
                    db.SaveChanges();

                    // if (ModelState.IsValid)
                    // {
                    // db.Entry(itemstock).State = EntityState.Modified;
                    ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == itemstock.itemno).First();
                    if (d != null)
                    {
                        var pbalance = d.new_balance;

                        d.new_balance = (Int32)balanceqty;
                        d.prev_balance = (Int32)pbalance;
                        d.trn_qty = (Int32)itemstock.count;
                        d.trn_date = DateTime.Now;

                        db.Entry(d).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    return RedirectToAction("Index");
                    //}



                }
                catch { return RedirectToAction("Index"); }

            }
            return View(itemstock);

        }


        public ActionResult GRNDetails()
        {
            if (Session["active"] != null)
            {
                ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category");
           // ViewData["brand_id"] = new SelectList(db.tbBrands, "brandId", "brand");
            ViewData["vendor"] = new SelectList(db.Vendors.OrderBy(x=>x.vendor_name), "vendor_id", "vendor_name");
            return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        public ActionResult GetGRNs(int? page,string search="")
        {
            if (search == "")
            {
                var item = db.GRN_MainDetails.OrderByDescending(c => c.grn_no.Length).ThenByDescending(c => c.grn_no).ToPagedList(pageNumber: page ?? 1, pageSize: 20);
                return View(item);
            }
            else
            {
                var item = db.GRN_MainDetails.Where(z => z.grn_no.Contains(search) || z.Vendor.vendor_name.Contains(search)).OrderByDescending(c => c.grn_no.Length).ThenByDescending(c => c.grn_no).ToPagedList(pageNumber: page ?? 1, pageSize: 20);
                return View(item);
            }
           
        }

        public ActionResult ExpireDateReport()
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
            return View();
        }

        //[HttpPost]
        //public ActionResult ExpireDateReport(string fdate, string tdate, string t)
        //{
        //    return RedirectToAction("GetExpireDetails", new { fromdate = fdate, todate = tdate, type = t });
        //}

        public ActionResult GetExpireDetails(ExpireDateReportData srdetails)
        {
            if (Session["active"] != null)
            {
                List<DrugsExpireReport> list = new List<DrugsExpireReport>();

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
                   // string category = srdetails.catergory;
                   // string ptype = srdetails.paytype;
                   // int categoryid = int.Parse(category);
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
                        //if (srdetails.catergory.Equals("0") && srdetails.paytype.Equals("0"))
                        //{
                            var data = (from i in db.GRNItemViews
                                        select new
                                        {
                                            item_no = i.item_no,
                                          
                                            batch_code = i.batch_code,
                                            expire_date = i.expire_date,
                                         
                                            category = i.category,
                                            itemname = i.item_name,
                                           
                                        }).ToList();
                           
                            if (srdetails.rtype.Equals("DP"))
                            {
                                                       
                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.expire_date).Date >= fdate && Convert.ToDateTime(d.expire_date).Date <= tdate
                                        group d by new
                                        {
                                            d.expire_date,
                                            d.item_no,
                                          
                                            d.category,
                                            d.itemname,
                                            d.batch_code
                                        } into g
                                        select new DrugsExpireReport()
                                        {
                                            item_no = g.Key.item_no,
                                           
                                            category = g.Key.category,
                                            expire_date = Convert.ToDateTime(g.Key.expire_date),
                                            itemname = g.Key.itemname,
                                            batch_code = g.Key.batch_code
                                        }
                                       ).ToList();
                            }
                            else if (srdetails.rtype.Equals("DO"))
                            {

                                list = (from d in data
                                        where
                                        Convert.ToDateTime(d.expire_date).Date == fdate
                                        group d by new
                                        {
                                            d.expire_date,
                                            d.item_no,
                                           
                                            d.category,
                                            d.itemname,
                                            d.batch_code
                                        } into g
                                        select new DrugsExpireReport()
                                        {
                                            item_no = g.Key.item_no,
                                            
                                            category = g.Key.category,
                                            expire_date = Convert.ToDateTime(g.Key.expire_date),
                                            itemname = g.Key.itemname,
                                            batch_code = g.Key.batch_code
                                        }
                                       ).ToList();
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

        public ActionResult ViewGRN(string grnno)
        {
            if (Session["active"] != null)
            {
                // string grnno=sid;
                double ftotal = 0.0;
            GRNDetails grndtls = new GRNDetails();
          //  ItemSales salesdetails = new ItemSales();
            List<GRNItemDetails> grnitems = new List<GRNItemDetails>();
            grnitems = (from i in db.GRNItemViews.Where(x => x.grn_no == grnno)
                        select new GRNItemDetails() { item_no = i.item_no, item_name = i.item_name,batch_code=i.batch_code,expiry_date=(DateTime)i.expire_date, qty_ordered = i.qty_ordered, qty_received = i.qty_received, unit_price = i.unit_price, total = i.total }).ToList();
                         //.Union
                         //(from s in db.SaleServicesViews.Where(y => y.sales_id == saleid)
                         // select new ItemServicesSaleDetails() { item_no = s.service_id, item_name = s.itemname, qty_issued = ((float)s.qty), unit_price = ((float)s.unit_price), total = ((float)s.total) }).ToList();



            grndtls = (from n in db.GRNMainDetailsViews.Where(n => n.grn_no == grnno)
                            select new GRNDetails { grn_no = n.grn_no,po_no=n.po_no,invoice_no=n.invoice_no,total_amount=n.total_amount,vendor=n.vendor_name, grn_date =n.grn_date,goodreceived_date = n.goodreceived_date }).FirstOrDefault();


            grndtls.GRNItemDetails = grnitems;

            foreach (var i in grnitems)
            {
                ftotal = ftotal +Convert.ToDouble(i.total);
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

                return View(grndtls);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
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

        public JsonResult GetItemNo(string iname)
        {
            List<SelectListItem> states = new List<SelectListItem>();

            //int tbid;

            //if (!bid.Equals(""))
            //{
            //    tbid = Convert.ToInt32(bid);
            //}
            //else
            //{
            //    tbid = 0;
            //}

            //if (id > 0 && tbid > 0)
            //{
                var result = (from r in db.invt_Item
                              where r.item_name.ToLower().Equals(iname.ToLower())
                              select new { r.item_no, r.item_name });
                if (result.Count() > 0)
                {
                    foreach (var v in result)
                    {
                        states.Add(new SelectListItem { Text = v.item_name, Value = v.item_no.ToString() });
                    }
                }
            //}

            return Json(new SelectList(states, "Value", "Text"));

        }

        //public JsonResult AutoCompleteItem(string term)
        //{

        //    List<string> items = new List<string>();
        //    //items = db.invt_Item.Where(x => x.item_name.Contains(term))
        //    // .Select(y => y.item_name).ToList();
        //    //var query = db.invt_Item.Where(x => x.item_category == id && x.item_type == tid && x.item_brand == bid && x.item_name.Contains(term))
        //    // .Select(y => y.item_name).ToList();
        //    var query = db.invt_Item.Where(x =>x.item_name.Contains(term))
        //              .Select(y => y.item_name).ToList();
        //    items = query;
        //    // return Json(items, JsonRequestBehavior.AllowGet);
        //    return Json(items, JsonRequestBehavior.AllowGet);
        //}

        [HttpPost]
        public JsonResult SaveGRN(GRNDetails O)
        {
            bool status = false;
            //string sales_id = "";
            var grnno = "";
            int itno=1;
            if (ModelState.IsValid)
            {

                  var maxid = (from o in db.GRN_MainDetails
                                 let num = db.GRN_MainDetails.Select(i => i.grn_no.Substring(3, (int)i.grn_no.Length - 3)).Cast<int>().Max()
                                 select num).FirstOrDefault();


                    if (maxid==0)
                    {
                        grnno = "GRN" + 1;
                    }
                    else
                    {
                        // var sid = maxid.Substring(2, (maxid.Length - 2));
                        var sid = maxid;
                        grnno = "GRN" + (Convert.ToInt32(sid) + 1);
                    }

                DateTime grndate = Convert.ToDateTime(O.grn_date);
                DateTime goodrdate = Convert.ToDateTime(O.goodreceived_date);
                var sessionuser = "";
                if (Session["active"] != null)
                {
                    sessionuser = Session["active"].ToString();
                }

                var grndetails = new GRN_MainDetails { grn_no = grnno, po_no = O.po_no, vendor_id = O.vendor_id,invoice_no=O.invoice_no,total_amount=O.total_amount,locationID = "ST1", grn_date =grndate,goodreceived_date=goodrdate};
                    db.GRN_MainDetails.Add(grndetails);
                    db.SaveChanges();

                var syslog = new logtable { table_name = "GRN_MainDetails", table_values = grnno + "," + O.po_no + "," + O.vendor_id + "," + O.invoice_no + "," + O.total_amount + "," + "ST1" + "," + grndate + "," + goodrdate,activity = "Insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                db.logtables.Add(syslog);
                db.SaveChanges();

                foreach (var i in O.GRNItemDetails)
                    {
                        if (i.item_no.ToLower()!=null)
                        {
                            Double total = (Convert.ToDouble(i.unit_price)) * (Convert.ToDouble(i.qty_received));
                            var itemdetails = new GRN_ItemDetails {grnitem_no=itno.ToString(), grn_no = grnno, item_no = i.item_no, qty_ordered= i.qty_ordered, qty_received = i.qty_received,batch_code=i.batch_code,expire_date=i.expiry_date, unit_price = i.unit_price,runit_price=i.runit_price, total = total.ToString() };
                             db.GRN_ItemDetails.Add(itemdetails);
                             db.SaveChanges();

                        var syslog1 = new logtable { table_name = "GRN_ItemDetails", table_values = itno.ToString() + "," + grnno + "," + i.item_no + "," + i.qty_ordered + "," + i.qty_received + "," + i.unit_price + ","+i.runit_price+"," + total.ToString(), activity = "Insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                        db.logtables.Add(syslog1);
                        db.SaveChanges();

                        if (O.priceupdate)
                        {
                            PriceList_ItemDtls d = db.PriceList_ItemDtls.Where(s => s.item_no == i.item_no).First();
                            if (d != null)
                            {
                                d.unit_price = i.runit_price;
                                db.Entry(d).State = EntityState.Modified;
                                db.SaveChanges();
                            }
                        }

                        ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
                                                            where s.item_no == i.item_no
                                                            select s).First();
                            var balanceqty = stockbalance.new_balance;
                            var newbalance = Convert.ToInt32(balanceqty) + Convert.ToInt32(i.qty_received);
                            if (newbalance >= 0)
                            {
                               

                                var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "IN", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = (Convert.ToInt32(i.qty_received)), balance_qty = newbalance };
                                db.ItemTransactions.Add(transactions);
                                db.SaveChanges();

                            var syslog2 = new logtable { table_name = "ItemTransaction", table_values = i.item_no + "," + "IN" + "," + DateTime.Now + "," + "ST1" + "," + balanceqty + "," + i.qty_received + "," + newbalance, activity = "Insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                            db.logtables.Add(syslog2);
                            db.SaveChanges();

                            ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
                            var syslog3 = new logtable { table_name = "ItemStoreDetails", table_values = "ST1," + d.item_no + "," + d.prev_balance + "," + d.trn_qty + "," + d.new_balance + "," + d.trn_date, activity = "Edit", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                            db.logtables.Add(syslog3);
                            db.SaveChanges();

                            if (d != null)
                                {
                                    var pbalance = d.new_balance;

                                    d.new_balance = (Int32)newbalance;
                                    d.prev_balance = (Int32)pbalance;
                                    d.trn_qty = Convert.ToInt32(i.qty_received);
                                    d.trn_date = DateTime.Now;

                                    db.Entry(d).State = EntityState.Modified;
                                    db.SaveChanges();
                                }
                            }
                        }
                        //else if (i.item_no.ToLower().Contains("SV".ToLower()))
                        //{

                        //    Double total1 = ((Double)i.unit_price) * ((Int32)i.qty_issued);
                        //    var servicedetails = new tblServiceSaleDetail { sales_id = saleid, service_id = i.item_no, qty = i.qty_issued, unit_price = i.unit_price, total = total1 };
                        //    db.tblServiceSaleDetails.Add(servicedetails);
                        //    db.SaveChanges();
                        //}

                        itno = itno + 1;


                    }

                var paymentdetails = new tblSupplierPayment { invoice_id=O.invoice_no,vendor_id = O.vendor_id,pay_amount=0,invoice_amount=Convert.ToDouble(O.total_amount),balance_amount=Convert.ToDouble(O.total_amount),pay_status="Due" };
                db.tblSupplierPayments.Add(paymentdetails);
                db.SaveChanges();

                var syslog4 = new logtable { table_name = "tblSupplierPayment", table_values = O.invoice_no+"," + O.vendor_id + ",0" + O.total_amount + "," + O.total_amount + "," + "Due", activity = "Insert", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                db.logtables.Add(syslog4);
                db.SaveChanges();
                // db.tblSalesDetails.Add(sales);
                // db.SaveChanges();

                //}
                status = true;
                }
                else
                {
                    status = false;
                }

            var result = new { status = status, grn_no = grnno };

               
                return new JsonResult { Data = result };
           // }
           
        }
        public ActionResult GRNStockReport()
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
            // ViewData["category"] = catergory;



            return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        [HttpPost]
        public ActionResult GRNStockReport(GRNReportData salesrdetails)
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
        public ActionResult GetGRNDetails(GRNReportData srdetails)
        {

            if (Session["active"] != null)
            {
                List<GRNItemServiceReport> list = new List<GRNItemServiceReport>();

            if (ModelState.IsValid)
            {

                DateTime fdate;
                DateTime tdate;
                string category = srdetails.catergory;
                int categoryid = int.Parse(category);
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



                if (!srdetails.rtype.Equals(""))
                {
                    if (srdetails.catergory.Equals("0"))
                    {
                        var data = (from i in db.GRNItemViews
                                    select new
                                    {
                                        item_category = i.item_category,
                                      //  item_brand = i.item_brand,
                                        qty_received = i.qty_received,
                                       // total = i.total,
                                        sale_date = i.grn_date,
                                      //  brand = i.brand,
                                        category = i.category,
                                        item_name = i.item_name
                                    }).ToList();
                        

                        if (srdetails.rtype.Equals("DP"))
                        {

                            list = (from d in data
                                    where
                                    Convert.ToDateTime(d.sale_date) >= fdate && Convert.ToDateTime(d.sale_date) <= tdate
                                    group d by new
                                    {
                                        d.sale_date,
                                        d.item_category,
                                       // d.item_brand,
                                        //d.brand,
                                        d.category,
                                        d.qty_received,
                                        d.item_name
                                    } into g
                                    select new GRNItemServiceReport()
                                    {
                                        item_category = (Int32)g.Key.item_category,
                                      //  item_brand = (Int32)g.Key.item_brand,
                                        qtyreceived = g.Key.qty_received,
                                        //brand = g.Key.brand,
                                        category = g.Key.category,
                                        sale_date = Convert.ToDateTime(g.Key.sale_date),
                                        itemname= g.Key.item_name
                                    }).ToList();
                        }
                        else if (srdetails.rtype.Equals("DO"))
                        {

                            list = (from d in data
                                    where
                                    Convert.ToDateTime(d.sale_date) == fdate
                                    group d by new
                                    {
                                        d.sale_date,
                                        d.item_category,
                                      //  d.item_brand,
                                       // d.brand,
                                        d.category,
                                        d.qty_received,
                                        d.item_name
                                    } into g
                                    select new GRNItemServiceReport()
                                    {
                                        item_category = (Int32)g.Key.item_category,
                                      //  item_brand = (Int32)g.Key.item_brand,
                                        qtyreceived = g.Key.qty_received,
                                        //brand = g.Key.brand,
                                        category = g.Key.category,
                                        sale_date = Convert.ToDateTime(g.Key.sale_date),
                                        itemname=g.Key.item_name
                                    }
                                   ).ToList();
                        }
                    }
                    else
                    {

                        var data = (from i in db.GRNItemViews
                                    where i.item_category == categoryid
                                    select new
                                    {
                                        item_category = i.item_category,
                                    //    item_brand = i.item_brand,
                                        qty_received = i.qty_received,
                                        // total = i.total,
                                        sale_date = i.grn_date,
                                    //    brand = i.brand,
                                        category = i.category,
                                        item_name = i.item_name
                                    }).ToList();

                        if (srdetails.rtype.Equals("DP"))
                        {

                            list = (from d in data
                                    where  Convert.ToDateTime(d.sale_date) >= fdate && Convert.ToDateTime(d.sale_date) <= tdate
                                    group d by new
                                    {
                                        d.sale_date,
                                        d.item_category,
                                    //    d.item_brand,
                                      //  d.brand,
                                        d.category,
                                        d.qty_received,
                                        d.item_name
                                    } into g
                                    select new GRNItemServiceReport()
                                    {
                                        item_category = (Int32)g.Key.item_category,
                                      //  item_brand = (Int32)g.Key.item_brand,
                                        qtyreceived = g.Key.qty_received,
                                      //  brand = g.Key.brand,
                                        category = g.Key.category,
                                        sale_date = Convert.ToDateTime(g.Key.sale_date),
                                        itemname=g.Key.item_name
                                    }
                                    ).ToList();
                        }
                        else if (srdetails.rtype.Equals("DO"))
                        {

                            list = (from d in data
                                    where  Convert.ToDateTime(d.sale_date) == fdate
                                    group d by new
                                    {
                                        d.sale_date,
                                        d.item_category,
                                    //    d.item_brand,
                                      //  d.brand,
                                        d.category,
                                        d.qty_received,
                                        d.item_name
                                    } into g
                                    select new GRNItemServiceReport()
                                    {
                                        item_category = (Int32)g.Key.item_category,
                                     //   item_brand = (Int32)g.Key.item_brand,
                                        qtyreceived = g.Key.qty_received,
                                       // brand = g.Key.brand,
                                        category = g.Key.category,
                                        sale_date = Convert.ToDateTime(g.Key.sale_date),
                                        itemname=g.Key.item_name
                                    }
                                   
                                   ).ToList();
                        }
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
        [HttpPost]
        public ActionResult Report(List<GRNItemServiceReport> list)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/Report"), "GRNReport.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            else
            {
                return View("GRNStockReport");
            }


            ReportDataSource rd = new ReportDataSource("GRNStockDataSet", list);
            lr.DataSources.Add(rd);
            string reportType = "PDF";
            string mimeType;
            string encoding;
            string fileNameExtension;

            string deviceInfo = "<DeviceInfo>" +
                                 "  <OutputFormat>" + "PDF" + "</OutputFormat>" +
                                 "  <PageWidth>8.5in</PageWidth>" +
                                 "  <PageHeight>11in</PageHeight>" +
                                 "  <MarginTop>0.5in</MarginTop>" +
                                 "  <MarginLeft>1in</MarginLeft>" +
                                 "  <MarginRight>1in</MarginRight>" +
                                 "  <MarginBottom>0.5in</MarginBottom>" +
                                 "</DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
            return File(renderedBytes, mimeType);
        }

        //public ActionResult NewStockReport()
        //{
        //    return View();
        //}
        public JsonResult GetItemName(string icode)
        {
            List<SelectListItem> states = new List<SelectListItem>();

            string unitprice = "";
            string itemname = "";
            string itemno = "";
            // string st = "";

            var result = (from r in db.invt_Item
                          where r.item_no.Equals(icode)
                          select new { r.item_no, r.item_name, r.PriceList_ItemDtls.unit_price });
            if (result.Count() > 0)
            {
                foreach (var v in result)
                {
                    //states.Add(new SelectListItem { Text = v.item_name, Value = v.item_no.ToString() });
                    itemname = v.item_name;
                    itemno = v.item_no;
                  //  unitprice = v.unit_price;
                    // st = v.new_balance.ToString();
                }
            }
            //}

            return Json(new { iname = itemname, ino = itemno, rate = unitprice }, JsonRequestBehavior.AllowGet);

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
            var query = db.invt_Item.Where(x => x.item_no.Contains(term))
                .Select(y => y.item_no).ToList();


            items = query;
            // return Json(items, JsonRequestBehavior.AllowGet);
            return Json(items, JsonRequestBehavior.AllowGet);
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