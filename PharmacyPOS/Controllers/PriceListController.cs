using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using WebMatrix.WebData;
using System.Linq.Dynamic;
namespace PharmacyPOS.Controllers
{
    public class PriceListController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /PriceList/

        public ActionResult Index(int page = 1, string sort = "item_no", string sortdir = "asc", string Item_name = "")
        {
            if (Session["active"] != null)
            {
                string search = Item_name.Trim();
                int pageSize = 30;
                int totalRecord = 0;
                if (page < 1) page = 1;
                int skip = (page * pageSize) - pageSize;
                var data = GetPriceListItems(search, sort, sortdir, skip, pageSize, out totalRecord);
                ViewBag.TotalRows = totalRecord;
                ViewBag.search = search;
                return View(data.ToPagedList(pageNumber: page, pageSize: pageSize));
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }

            //var tbpricelist = db.PriceList_ItemDtls.ToList();
            //return View(tbpricelist);

        }

        public List<PharmacyPOS.PriceList_ItemDtls> GetPriceListItems(string search, string sort, string sortdir, int skip, int pageSize, out int totalRecord)
        {

            var v = (from a in db.PriceList_ItemDtls
                     where
                             a.item_no.Contains(search) ||
                             a.invt_Item.item_name.Contains(search) ||
                             a.invt_Item.tblUnit.unit.Contains(search) ||
                             a.invt_Item.tblsize.size.Contains(search) ||
                             a.test_price.Contains(search)||
                             a.unit_price.Contains(search)
                     select a);
            totalRecord = v.Count();
            v = v.OrderBy(sort + " " + sortdir);
            //if (pageSize > 0)
            //{
            //    v = v.Skip(skip).Take(pageSize);
            //}
            return v.ToList();
        }

        //
        // GET: /PriceList/Details/5

        public ActionResult Details(int id)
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
        // GET: /PriceList/Create

        public ActionResult Create()
        {
            //var itemlist = from i in db.invt_Item
            //             //  join s in db.ItemStoreDetails on i.item_no equals s.item_no
            //               join g in db.tblProductGroups on i.groupid equals g.groupId
            //               join c in db.tbItemCategories on i.item_category equals c.category_id
            //               //join b in db.tbBrands on i.item_brand equals b.brandId
            //               join u in db.tblUnits on i.unitid equals u.unitid
            //               join s in db.tblsizes on i.size equals s.sizeid
            //               select new PriceList_ItemDtls { item_no = i.item_no,  = g.pgroup, itemcategory = c.category, itembrand = b.brand, itemname = i.item_name, onhand = (int)s.new_balance };

            //return View(itemlist);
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
        // POST: /PriceList/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /PriceList/Edit/5

        public ActionResult Edit(string id)
        {
            if (Session["active"] != null)
            {
                PriceList_ItemDtls tbplist = db.PriceList_ItemDtls.Find(id);
                if (tbplist == null)
                {
                    return HttpNotFound();
                }

                return View(tbplist);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /PriceList/Edit/5

        [HttpPost]
        public ActionResult Edit(PriceList_ItemDtls plist)
        {
            try
            {
                var sessionuser = "";
                if (Session["active"] != null)
                {
                    sessionuser = Session["active"].ToString();
                }
                PriceList_ItemDtls tbplist = db.PriceList_ItemDtls.Find(plist.item_no);
                var syslog1 = new logtable { table_name = "PriceList_ItemDtls", table_values = tbplist.item_no + "," + tbplist.unit_price + "," + tbplist.price_status, activity = "Edit", performedby = sessionuser, username = sessionuser, performeddate = DateTime.Now };
                db.logtables.Add(syslog1);
                db.SaveChanges();

                if (ModelState.IsValid)
                {
                    PriceList_ItemDtls d = db.PriceList_ItemDtls.Where(s => s.item_no == plist.item_no).First();
                    if(d!=null)
                    {
                        d.unit_price = plist.unit_price;
                        d.price_status = plist.price_status;
                        db.Entry(d).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                   

                   
                }


                return RedirectToAction("Index");
            }
            catch(Exception e)
            {
                return View(plist);
            }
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

        //
        // GET: /PriceList/Delete/5

        public ActionResult Delete(int id)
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
        // POST: /PriceList/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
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
