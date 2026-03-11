using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PharmacyPOS.Models;

//using Microsoft.AspNet.Identity;
using WebMatrix.WebData;
using System.Linq.Dynamic;
namespace PharmacyPOS.Controllers
{
    public class ItemController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /Item/

        public ActionResult Index(int page = 1, string sort = "item_no", string sortdir = "asc", string search = "")
        {
            if (Session["active"] != null)
            {
                int pageSize = 50;
                int totalRecord = 0;
                if (page < 1) page = 1;
                int skip = (page * pageSize) - pageSize;
                var data = GetItem(search, sort, sortdir, skip, pageSize, out totalRecord);
                ViewBag.TotalRows = totalRecord;
                ViewBag.search = search;
                return View(data.ToPagedList(pageNumber: page, pageSize: pageSize));
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
         //  var item = db.invt_Item.OrderBy(c=>c.groupid).ToPagedList(pageNumber:page ?? 1, pageSize:20);
            
           // return View(item);
        }

        public List<PharmacyPOS.invt_Item> GetItem(string search, string sort, string sortdir, int skip, int pageSize, out int totalRecord)
        {

            //var v = (from a in db.invt_Item
            //         where
            //                 a.tblProductGroup.pgroup.Contains(search) ||
            //                 a.tbItemCategory.category.Contains(search) ||
            //                 a.tbBrand.brand.Contains(search) ||
            //                 a.item_name.Contains(search) //||
            //                // a.rol.ToString().Contains(search)
            //         select a);

            
                var v = (from a in db.invt_Item
                         where a.tbItemCategory.category.Contains(search) || a.item_name.Contains(search)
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
        // GET: /Item/Details/5

        public ActionResult Details(string id )
        {
            if (Session["active"] != null)
            {
                invt_Item invt_item = db.invt_Item.Find(id);
                if (invt_item == null)
                {
                    return HttpNotFound();
                }
                return View(invt_item);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

      

        public JsonResult GetBrand(int id)
        {
            List<SelectListItem> states = new List<SelectListItem>();
            var query =  db.tbBrands.Where(x => x.category_id == id);
            if (query.Count() > 0)
            {
                foreach (var v in query)
                {
                    states.Add(new SelectListItem { Text = v.brand, Value = v.brandId.ToString() });
                }
            }
            return Json(new SelectList(states, "Value", "Text"));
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

        public JsonResult GetVolumn(int uid,int sid)
        {
            List<SelectListItem> states = new List<SelectListItem>();
            var query = db.tblsizes.Where(x => x.unit_id == uid && x.sizeid==sid);
            if (query.Count() > 0)
            {
                foreach (var v in query)
                {
                    states.Add(new SelectListItem { Text = v.size, Value = v.noof_items.ToString() });
                }
            }
            return Json(new SelectList(states, "Value", "Text"));
        }

        public ActionResult Create()
        {
            if (Session["active"] != null)
            {
                ViewData["category"] = new SelectList(db.tbItemCategories, "category_id", "category");
                //ViewData["brand"] = new SelectList(db.tbBrands, "brandId", "Brand");
                // ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
                ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type");
                ViewData["Store"] = new SelectList(db.tblStores, "st_id", "st_name");
                ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");
                //ViewData["size"] = new SelectList(db.tblsizes, "sizeid", "size");

                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Item/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InventoryItem invt)
        {
            if (Session["active"] != null)
            {
                if (ModelState.IsValid)
                {
                    ViewData["category"] = new SelectList(db.tbItemCategories, "category_id", "category");
                    // ViewData["brand"] = new SelectList(db.tbBrands, "brandId", "Brand");
                    // ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
                    ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type");
                    ViewData["Store"] = new SelectList(db.tblStores, "st_id", "st_name");
                    ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");
                    var itemid = "";
                    // var maxid = db.invt_Item.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.item_no);
                    //var maxid = from invt_Item in
                    //                (from invt_Item in db.invt_Item
                    //                 select new
                    //                 {
                    //                     Column1 = Convert.ToInt32(invt_Item.item_no.Substring(3 - 1, (int)invt_Item.item_no.Length - 2)),
                    //                     Dummy = "x"
                    //                 })                                 
                    //            group invt_Item by new { invt_Item.Dummy } into g
                    //            select new
                    //            {
                    //                maxid = (int?)g.Max(p => p.Column1)
                    //            };

                    //var d = db.invt_Item.Select(i => new { maxid = i.item_no.Substring(2, (int)i.item_no.Length - 2) }).Max(f => f.maxid);


                    // }
                    //var maxid = (from o in db.invt_Item
                    //           let num = db.invt_Item.Select(i => i.item_no.Substring(2,(int)i.item_no.Length-2)).Cast<int>().Max()
                    //          select num).FirstOrDefault();
                    var maxid = (from o in db.invt_Item
                                 let num = db.invt_Item.Select(i => i.item_no).Cast<int>().Max()
                                 select num).FirstOrDefault();



                    // var maxid = max;
                    if (maxid ==0)
                    {
                        itemid = "1001";
                    }
                    else
                    {
                        // var sid = maxid.Substring(2, (maxid.Length - 2));
                        var sid = maxid;
                        // itemid = "CI" + (Convert.ToInt32(sid) + 1);
                        itemid = (Convert.ToInt32(sid) + 1).ToString();
                    }

                    // invt_item.item_no = itemid;
                    //  var itemdtls = new invt_Item { item_no = itemid, serial_no = invt.serial_no, groupid = invt.groupid, item_category = invt.item_category, item_brand = invt.item_brand, item_name = invt.item_name, item_type = invt.item_type, unitid = invt.unitid, size = invt.size, rol = invt.rol, ropoint = invt.ropoint, remarks = invt.remarks, volumn = invt.volumn, store_id = invt.store_id, item_status = invt.item_status };
                    var itemdtls = new invt_Item { item_no = itemid, serial_no = invt.serial_no, item_category = invt.item_category, item_name = invt.item_name, item_type = invt.item_type, unitid = invt.unitid, size = invt.size, rol = invt.rol, ropoint = invt.ropoint, remarks = invt.remarks, volumn = invt.volumn, store_id = invt.store_id, item_status = invt.item_status };
                    db.invt_Item.Add(itemdtls);
                    db.SaveChanges();

                    var pricelist = new PriceList_ItemDtls { item_no = itemid, unit_price = invt.unit_price, test_price = invt.test_price, price_status = "AT" };
                    db.PriceList_ItemDtls.Add(pricelist);
                    db.SaveChanges();

                    var stockdetails = new ItemStoreDetail { st_id = invt.store_id, item_no = itemid, new_balance = 0 };
                    db.ItemStoreDetails.Add(stockdetails);
                    db.SaveChanges();


                    return RedirectToAction("Create");
                }


                return View(invt);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        public PartialViewResult CreateItem()
        {
            ViewData["category"] = new SelectList(db.tbItemCategories, "category_id", "category");
            ViewData["brand"] = new SelectList(db.tbBrands, "brandId", "Brand");
            ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
            ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type");
            ViewData["Store"] = new SelectList(db.tblStores, "st_id", "st_name");
            ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");
            return PartialView("_CreateItem");
        }
        [HttpPost]
        public ActionResult CreateItem(InventoryItem invt)
        {

            if (ModelState.IsValid)
            {
                ViewData["category"] = new SelectList(db.tbItemCategories, "category_id", "category");
                ViewData["brand"] = new SelectList(db.tbBrands, "brandId", "Brand");
                ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
                ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type");
                ViewData["Store"] = new SelectList(db.tblStores, "st_id", "st_name");
                ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");
                var itemid = "";
                // var maxid = db.invt_Item.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.item_no);
                //var maxid = from invt_Item in
                //                (from invt_Item in db.invt_Item
                //                 select new
                //                 {
                //                     Column1 = Convert.ToInt32(invt_Item.item_no.Substring(3 - 1, (int)invt_Item.item_no.Length - 2)),
                //                     Dummy = "x"
                //                 })                                 
                //            group invt_Item by new { invt_Item.Dummy } into g
                //            select new
                //            {
                //                maxid = (int?)g.Max(p => p.Column1)
                //            };

                //var d = db.invt_Item.Select(i => new { maxid = i.item_no.Substring(2, (int)i.item_no.Length - 2) }).Max(f => f.maxid);


                // }
                var maxid = (from o in db.invt_Item
                             let num = db.invt_Item.Select(i => i.item_no.Substring(2, (int)i.item_no.Length - 2)).Cast<int>().Max()
                             select num).FirstOrDefault();



                // var maxid = max;
                if (maxid.Equals("0"))
                {
                    itemid = "CI" + 1;
                }
                else
                {
                    // var sid = maxid.Substring(2, (maxid.Length - 2));
                    var sid = maxid;
                    itemid = "CI" + (Convert.ToInt32(sid) + 1);
                }

                // invt_item.item_no = itemid;
                var itemdtls = new invt_Item { item_no = itemid, serial_no = invt.serial_no, groupid = invt.groupid, item_category = invt.item_category, item_brand = invt.item_brand, item_name = invt.item_name, item_type = invt.item_type, unitid = invt.unitid, size = invt.size, rol = invt.rol, ropoint = invt.ropoint, remarks = invt.remarks, volumn = invt.volumn, store_id = invt.store_id, item_status = invt.item_status };
                db.invt_Item.Add(itemdtls);
                db.SaveChanges();

                var pricelist = new PriceList_ItemDtls { item_no = itemid, unit_price = invt.unit_price, test_price = invt.test_price, price_status = "AT" };
                db.PriceList_ItemDtls.Add(pricelist);
                db.SaveChanges();

                var stockdetails = new ItemStoreDetail { st_id = invt.store_id, item_no = itemid, new_balance = 0 };
                db.ItemStoreDetails.Add(stockdetails);
                db.SaveChanges();


                return RedirectToAction("POSIndex", "ItemSale");
            }

            return View(invt);
        }
        //
        // GET: /Item/Edit/5

        public ActionResult Edit(string id )
        {
            if (Session["active"] != null)
            {
         //   ViewData["brand"] = new SelectList(db.tbBrands, "brandId", "Brand");
         //   ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
            // ViewData["type"] = new SelectList(db.tblTypes, "typeid", "type");
            ViewData["Store"] = new SelectList(db.tblStores, "st_id", "st_name");
            ViewData["unit"] = new SelectList(db.tblUnits, "unitid", "unit");
               
                invt_Item invt_item = db.invt_Item.Find(id);
          
            if (invt_item == null)
            {
                return HttpNotFound();
            }


                ViewData["category"] = new SelectList(db.tbItemCategories, "category_id", "category",invt_item.item_category.ToString());
                //  FillCatergory(invt_item.groupid);
                FillCatergory();
            // FillBrand(invt_item.item_category);
            // FillSize(invt_item.unitid);
            return View(invt_item);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //private void FillCatergory(int groupid)
        //{
        //    var query = db.tbItemCategories.Where(x => x.group_id == groupid);

        //    List<SelectListItem> categories = new List<SelectListItem>();
        //    if (query.Count() > 0)
        //    {
        //        foreach (var v in query)
        //        {
        //            categories.Add(new SelectListItem { Text = v.category, Value = v.category_id.ToString() });
        //        }
        //    }
        //    ViewData["category"] = categories;
        //}
        private void FillCatergory()
        {
            var query = db.tbItemCategories;

            List<SelectListItem> categories = new List<SelectListItem>();
            if (query.Count() > 0)
            {
                foreach (var v in query)
                {
                    categories.Add(new SelectListItem { Text = v.category, Value = v.category_id.ToString() });
                }
            }
            ViewData["category"] = categories;
        }
        private void FillBrand(int categoryid)
        {
            var query = db.tbBrands.Where(x => x.category_id == categoryid);

            List<SelectListItem> brands = new List<SelectListItem>();
            if (query.Count() > 0)
            {
                foreach (var v in query)
                {
                    brands.Add(new SelectListItem { Text = v.brand, Value = v.brandId.ToString() });
                }
            }
            ViewData["brand"] = brands;
        }
        //private void FillSize(int unitid)
        //{
        //    var query = db.tblsizes(x => x.unit_id == unitid);

        //    List<SelectListItem> sizes = new List<SelectListItem>();
        //    if (query.Count() > 0)
        //    {
        //        foreach (var v in query)
        //        {
        //            sizes.Add(new SelectListItem { Text = v.size, Value = v.sizeid.ToString() });
        //        }
        //    }
        //    ViewData["sizes"] = sizes;
        //}
        //
        // POST: /Item/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(invt_Item invt_item)
        {
            if (ModelState.IsValid)
            {
                db.Entry(invt_item).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(invt_item);
        }

        //
        // GET: /Item/Delete/5

        public ActionResult Delete(string id )
        {
            if (Session["active"] != null)
            {
                invt_Item invt_item = db.invt_Item.Find(id);
                if (invt_item == null)
                {
                    return HttpNotFound();
                }
                return View(invt_item);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Item/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            ItemStoreDetail itemstore = db.ItemStoreDetails.Find("ST1",id);
            db.ItemStoreDetails.Remove(itemstore);
            db.SaveChanges();
            PriceList_ItemDtls prlist = db.PriceList_ItemDtls.Find(id);
            db.PriceList_ItemDtls.Remove(prlist);
            db.SaveChanges();
            invt_Item invt_item = db.invt_Item.Find(id);
            db.invt_Item.Remove(invt_item);
            db.SaveChanges();
            return RedirectToAction("Index");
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