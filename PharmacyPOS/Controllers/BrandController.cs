using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PharmacyPOS.Controllers
{
    public class BrandController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /Brand/

        public ActionResult Index()
        {
            //  var tbbrands = db.tbBrands.Include(t => t.tbItemCategory);
            // return View(tbbrands.ToList());
            return View();
        }

        //
        // GET: /Brand/Details/5

        public ActionResult Details(int id )
        {
            tbBrand tbbrand = db.tbBrands.Find(id);
            if (tbbrand == null)
            {
                return HttpNotFound();
            }
            return View(tbbrand);
        }

        //
        // GET: /Brand/Create

        public ActionResult Create()
        {
            ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category");
            return View();
        }

        //
        // POST: /Brand/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(tbBrand tbbrand)
        {
            if (ModelState.IsValid)
            {
                db.tbBrands.Add(tbbrand);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.category_id = new SelectList(db.tbItemCategories, "category_id", "category", tbbrand.category_id);
            return View(tbbrand);
        }

        //
        // GET: /Brand/Edit/5

        public ActionResult Edit(int id )
        {
            tbBrand tbbrand = db.tbBrands.Find(id);
            if (tbbrand == null)
            {
                return HttpNotFound();
            }
            ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category");
            return View(tbbrand);
        }

        //
        // POST: /Brand/Edit/5

        [HttpPost]
       
        public ActionResult Edit(tbBrand tbbrand)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbbrand).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            
            return View(tbbrand);
        }

        //
        // GET: /Brand/Delete/5

        public ActionResult Delete(int id )
        {
            tbBrand tbbrand = db.tbBrands.Find(id);
            if (tbbrand == null)
            {
                return HttpNotFound();
            }
            return View(tbbrand);
        }

        //
        // POST: /Brand/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            tbBrand tbbrand = db.tbBrands.Find(id);
            db.tbBrands.Remove(tbbrand);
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