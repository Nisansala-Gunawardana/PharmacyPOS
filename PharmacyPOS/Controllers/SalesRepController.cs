using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PharmacyPOS.Controllers
{
    public class SalesRepController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        public ActionResult Index()
        {
            return View(db.tblSalesReps.ToList());
        }

        //
        // GET: /SalesRep/Details/5

        public ActionResult Details(string id)
        {
            tblSalesRep salesrep = db.tblSalesReps.Find(id);
            if (salesrep == null)
            {
                return HttpNotFound();
            }
            return View(salesrep);
        }

        //
        // GET: /SalesRep/Create

        public ActionResult Create()
        {
            
            ViewData["Store"] = new SelectList(db.tblStores, "st_id", "st_name");
            return View();
        }

        //
        // POST: /SalesRep/Create

        [HttpPost]
        public ActionResult Create(tblSalesRep SalesRep)
        {
            if (ModelState.IsValid)
            {
              /*  var vid = "";
                var maxid = db.Vendors.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.vendor_id);
                if (maxid.Equals("0"))
                {
                    vid = "VI" + 1;
                }
                else
                {
                    var sid = maxid.Substring(2, (maxid.Length - 2));
                    vid = "VI" + (Convert.ToInt32(sid) + 1);
                }*/

               // vendor.vendor_id = vid;
                db.tblSalesReps.Add(SalesRep);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(SalesRep);
        }

        //
        // GET: /SalesRep/Edit/5

        public ActionResult Edit(string id)
        {
            ViewData["Store"] = new SelectList(db.tblStores, "st_id", "st_name");
            tblSalesRep salerep = db.tblSalesReps.Find(id);
            if (salerep == null)
            {
                return HttpNotFound();
            }
            return View(salerep);
        }

        //
        // POST: /SalesRep/Edit/5

        [HttpPost]
        public ActionResult Edit(tblSalesRep salesrep)
        {
            if (ModelState.IsValid)
            {
                db.Entry(salesrep).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(salesrep);
        }

        //
        // GET: /SalesRep/Delete/5

        public ActionResult Delete(string id)
        {
            return View();
        }

        //
        // POST: /SalesRep/Delete/5

        [HttpPost]
        public ActionResult Delete(string id, FormCollection collection)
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
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}
