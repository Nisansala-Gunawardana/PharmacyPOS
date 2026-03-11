using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PharmacyPOS.Controllers
{
    public class LocationController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /Location/

        public ActionResult Index()
        {
            if (Session["active"] != null)
            {
                return View(db.tbLocations.ToList());
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Location/Details/5

        public ActionResult Details(int id )
        {
            if (Session["active"] != null)
            {
                tbLocation tblocation = db.tbLocations.Find(id);
                if (tblocation == null)
                {
                    return HttpNotFound();
                }
                return View(tblocation);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Location/Create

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

        //
        // POST: /Location/Create

        [HttpPost]
        public ActionResult Create(tbLocation tblocation)
        {
            if (ModelState.IsValid)
            {
                db.tbLocations.Add(tblocation);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tblocation);
        }

        //
        // GET: /Location/Edit/5

        public ActionResult Edit(int id )
        {
            if (Session["active"] != null)
            {
                tbLocation tblocation = db.tbLocations.Find(id);
                ViewData["status"] = tblocation.lstatus.Trim().ToString();
                if (tblocation == null)
                {
                    return HttpNotFound();
                }
                return View(tblocation);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Location/Edit/5

        [HttpPost]
        public ActionResult Edit(tbLocation tblocation)
        {
            if (ModelState.IsValid)
            {
               
                db.Entry(tblocation).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tblocation);
        }

        //
        // GET: /Location/Delete/5

        public ActionResult Delete(int id )
        {
            if (Session["active"] != null)
            {
                tbLocation tblocation = db.tbLocations.Find(id);
                if (tblocation == null)
                {
                    return HttpNotFound();
                }
                return View(tblocation);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Location/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            tbLocation tblocation = db.tbLocations.Find(id);
            db.tbLocations.Remove(tblocation);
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