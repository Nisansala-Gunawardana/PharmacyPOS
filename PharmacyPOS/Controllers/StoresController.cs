using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PharmacyPOS.Controllers
{
    public class StoresController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /Stores/

        public ActionResult Index()
        {
            if (Session["active"] != null)
            {
                return View(db.tblStores.ToList());
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Stores/Details/5

        public ActionResult Details(string id )
        {
            if (Session["active"] != null)
            {
                tblStore tblstore = db.tblStores.Find(id);
                if (tblstore == null)
                {
                    return HttpNotFound();
                }
                return View(tblstore);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Stores/Create

        public ActionResult Create()
        {
            //List<tbLocation> all = new List<tbLocation>();
            //all = db.tbLocations.OrderBy(a => a.locationID).ToList();
            //ViewBag.locations = all;
            if (Session["active"] != null)
            {
                ViewData["locations"] = new SelectList(db.tbLocations, "locationID", "location");
                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Stores/Create

        [HttpPost]
        public ActionResult Create(tblStore tblstore)
        {
            if (ModelState.IsValid)
            {
                var storid = "";
                var maxid = db.tblStores.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.st_id);
                if (maxid.Equals("0"))
                {
                    storid = "ST" + 1;
                }
                else
                {
                    var sid = maxid.Substring(2, (maxid.Length - 2));
                    storid = "ST" + (Convert.ToInt32(sid) + 1);
                }

                tblstore.st_id = storid;
                db.tblStores.Add(tblstore);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tblstore);
        }

        //
        // GET: /Stores/Edit/5

        public ActionResult Edit(string id )
        {
            if (Session["active"] != null)
            {
                tblStore tblstore = db.tblStores.Find(id);
                if (tblstore == null)
                {
                    return HttpNotFound();
                }
                ViewData["locations"] = new SelectList(db.tbLocations, "locationID", "location");
                return View(tblstore);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Stores/Edit/5

        [HttpPost]
        public ActionResult Edit(tblStore tblstore)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tblstore).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tblstore);
        }

        //
        // GET: /Stores/Delete/5

        public ActionResult Delete(string id )
        {
            if (Session["active"] != null)
            {
                tblStore tblstore = db.tblStores.Find(id);
                if (tblstore == null)
                {
                    return HttpNotFound();
                }
                return View(tblstore);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Stores/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(string id)
        {
            tblStore tblstore = db.tblStores.Find(id);
            db.tblStores.Remove(tblstore);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}