using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PharmacyPOS.Models;
namespace PharmacyPOS.Controllers
{
    public class StockReturnController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();
        public ActionResult Index()
        {
            if (Session["active"] != null)
            {
                var returnNote = (from i in db.tblCreditNotes
                                  select i).ToList();
                return View(returnNote);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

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
        public JsonResult GetItemNo(string iname)
        {
            List<SelectListItem> states = new List<SelectListItem>();
            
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

        public JsonResult AutoCompleteItem(string term)
        {

            List<string> items = new List<string>();
           
            var query = db.invt_Item.Where(x => x.item_name.Contains(term))
         .Select(y => y.item_name).ToList();


            items = query;
          
            return Json(items, JsonRequestBehavior.AllowGet);
        }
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
                    unitprice = v.unit_price;
                    // st = v.new_balance.ToString();
                }
            }
            //}

            return Json(new { iname = itemname, ino = itemno, rate = unitprice }, JsonRequestBehavior.AllowGet);

        }
        public JsonResult AutoCompleteCode(string term)
        {

            List<string> items = new List<string>();
          
            var query = db.invt_Item.Where(x => x.item_no.Contains(term))
                .Select(y => y.item_no).ToList();


            items = query;
         
            return Json(items, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult SaveItemReturn(ReturnNoteDetailscs R)
        {
            bool status = false;
            // string sales_id = "";
            //string pstatus = "";
            var returnid = "";
            Double total = 0;
            //  string invstatus = "";
            if (ModelState.IsValid)
            {

                var maxid = (from o in db.tblCreditNotes
                             let num = db.tblCreditNotes.Select(i => i.return_id.Substring(2, (int)i.return_id.Length - 2)).Cast<int>().Max()
                             // let num = db.tblSalesDetails.Select(i => i.sales_id).Cast<int>().Max()
                             select num).FirstOrDefault();


                if (maxid == 0)
                {
                    returnid = "RE"+1;
                    // saleid = "1";
                }
                else
                {
                    // var sid = maxid.Substring(2, (maxid.Length - 2));
                    var sid = maxid;
                    returnid = "RE" +(Convert.ToInt32(sid) + 1);
                    //saleid = (Convert.ToInt32(sid) + 1).ToString();
                }

                var saledetails = new tblCreditNote { return_id = returnid,store_id = "ST1", returned_date = R.returned_date,remarks= R.remarks };
                     db.tblCreditNotes.Add(saledetails);
                db.SaveChanges();


                foreach (var i in R.ReturnItemDetails)
                {
                  
                        var itemdetails = new tblReturnItemDetail { return_id = returnid, item_no = i.item_no,item_name=i.item_name, returned_qty = i.returned_qty ,reason=i.reason};


                        ItemStoreDetail stockbalance = (from s in db.ItemStoreDetails
                                                        where s.item_no == i.item_no
                                                        select s).First();
                        var balanceqty = stockbalance.new_balance;
                        var newbalance = balanceqty - Convert.ToInt32(i.returned_qty);
                      
                        db.tblReturnItemDetails.Add(itemdetails);
                        db.SaveChanges();

                        var transactions = new ItemTransaction { item_no = i.item_no, trn_type = "Return", trn_date = DateTime.Now, store_id = "ST1", qty_in_hand = balanceqty, trn_qty = Convert.ToInt32(i.returned_qty), balance_qty = newbalance };
                        db.ItemTransactions.Add(transactions);
                        db.SaveChanges();



                        ItemStoreDetail d = db.ItemStoreDetails.Where(s => s.item_no == i.item_no).First();
                        if (d != null)
                        {
                            var pbalance = d.new_balance;

                            d.new_balance = (Int32)newbalance;
                            d.prev_balance = (Int32)pbalance;
                            d.trn_qty = Convert.ToInt32(i.returned_qty);
                            d.trn_date = DateTime.Now;

                            db.Entry(d).State = EntityState.Modified;
                            db.SaveChanges();
                        }

                                      
                    status = true;
                }
            }

            var result = new { status = status, return_id = returnid };
            return new JsonResult { Data = result };
        }

        public ActionResult ViewStockReturn(string return_id)
        {
            if (Session["active"] != null)
            {

                ReturnNoteDetailscs returndetails = new ReturnNoteDetailscs();
                List<ReturnNoteItemDtls> returnItemdetails = new List<ReturnNoteItemDtls>();
                returnItemdetails = (from i in db.tblReturnItemDetails.Where(x => x.return_id == return_id)
                                     join r in db.invt_Item on i.item_no equals r.item_no
                                     select new ReturnNoteItemDtls() { return_id = i.return_id, item_no = i.item_no, item_name = i.item_name, returned_qty = i.returned_qty, reason = i.reason }).ToList();

                returndetails = (from n in db.tblCreditNotes
                                 where n.return_id == return_id
                                 select new ReturnNoteDetailscs { return_id = n.return_id, returned_date = n.returned_date, remarks = n.remarks }).FirstOrDefault();


                returndetails.ReturnItemDetails = returnItemdetails;

                //foreach (var i in saleitems)
                //{
                //    ftotal = ftotal + i.total;
                //}

                //ViewBag.FullTotal = ftotal;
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

                return View(returndetails);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }
    }
}