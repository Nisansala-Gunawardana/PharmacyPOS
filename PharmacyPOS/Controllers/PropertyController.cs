using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PharmacyPOS.Controllers
{
    public class PropertyController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /Property/

        public ActionResult Index()
        {
            return View(db.Properties.ToList());
        }

        //
        // GET: /Property/Details/5

        public ActionResult Details(string id )
        {
            Property property = db.Properties.Find(id);
            if (property == null)
            {
                return HttpNotFound();
            }
            return View(property);
        }

        //
        // GET: /Property/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Property/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Property property)
        {
            if (ModelState.IsValid)
            {
                var prid = "";
                var maxid = db.Properties.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.pid);
                if (maxid.Equals("0"))
                {
                    prid = "PR" + 1;
                }
                else
                {
                    var pid = maxid.Substring(2, (maxid.Length - 2));
                    prid = "PR" + (Convert.ToInt32(pid) + 1);
                }

                property.pid = prid;
                db.Properties.Add(property);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(property);
        }

        //
        // GET: /Property/Edit/5

        public ActionResult Edit(string id )
        {
            Property property = db.Properties.Find(id);
            if (property == null)
            {
                return HttpNotFound();
            }
            return View(property);
        }

        //
        // POST: /Property/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Property property)
        {
            if (ModelState.IsValid)
            {
                db.Entry(property).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(property);
        }

        //
        // GET: /Property/Delete/5

        public ActionResult Delete(string id )
        {
            Property property = db.Properties.Find(id);
            if (property == null)
            {
                return HttpNotFound();
            }
            return View(property);
        }

        //
        // POST: /Property/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Property property = db.Properties.Find(id);
            db.Properties.Remove(property);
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