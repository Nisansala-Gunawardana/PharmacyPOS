using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PharmacyPOS.Controllers
{
    public class ProductGroupController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /ProductGroup/

        public ActionResult Index()
        {
            return View(db.tblProductGroups.ToList());
        }

        //
        // GET: /ProductGroup/Details/5

        public ActionResult Details(int id )
        {
            tblProductGroup tblproductgroup = db.tblProductGroups.Find(id);
            if (tblproductgroup == null)
            {
                return HttpNotFound();
            }
            return View(tblproductgroup);
        }

        //
        // GET: /ProductGroup/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /ProductGroup/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(tblProductGroup tblproductgroup)
        {
            if (ModelState.IsValid)
            {
                db.tblProductGroups.Add(tblproductgroup);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tblproductgroup);
        }

        //
        // GET: /ProductGroup/Edit/5

        public ActionResult Edit(int id )
        {
            tblProductGroup tblproductgroup = db.tblProductGroups.Find(id);
            if (tblproductgroup == null)
            {
                return HttpNotFound();
            }
            return View(tblproductgroup);
        }

        //
        // POST: /ProductGroup/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(tblProductGroup tblproductgroup)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tblproductgroup).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tblproductgroup);
        }

        //
        // GET: /ProductGroup/Delete/5

        public ActionResult Delete(int id )
        {
            tblProductGroup tblproductgroup = db.tblProductGroups.Find(id);
            if (tblproductgroup == null)
            {
                return HttpNotFound();
            }
            return View(tblproductgroup);
        }

        //
        // POST: /ProductGroup/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tblProductGroup tblproductgroup = db.tblProductGroups.Find(id);
            db.tblProductGroups.Remove(tblproductgroup);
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