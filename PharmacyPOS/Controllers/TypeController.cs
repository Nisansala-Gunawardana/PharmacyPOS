using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PharmacyPOS.Controllers
{
    public class TypeController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /Type/

        public ActionResult Index()
        {
            return View(db.tblTypes.ToList());
        }

        //
        // GET: /Type/Details/5

        public ActionResult Details(int id )
        {
            tblType tbltype = db.tblTypes.Find(id);
            if (tbltype == null)
            {
                return HttpNotFound();
            }
            return View(tbltype);
        }

        //
        // GET: /Type/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Type/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(tblType tbltype)
        {
            if (ModelState.IsValid)
            {
                db.tblTypes.Add(tbltype);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tbltype);
        }

        //
        // GET: /Type/Edit/5

        public ActionResult Edit(int id )
        {
            tblType tbltype = db.tblTypes.Find(id);
            if (tbltype == null)
            {
                return HttpNotFound();
            }
            return View(tbltype);
        }

        //
        // POST: /Type/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(tblType tbltype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbltype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tbltype);
        }

        //
        // GET: /Type/Delete/5

        public ActionResult Delete(int id )
        {
            tblType tbltype = db.tblTypes.Find(id);
            if (tbltype == null)
            {
                return HttpNotFound();
            }
            return View(tbltype);
        }

        //
        // POST: /Type/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tblType tbltype = db.tblTypes.Find(id);
            db.tblTypes.Remove(tbltype);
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