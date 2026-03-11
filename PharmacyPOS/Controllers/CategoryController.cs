using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PharmacyPOS.Controllers
{
    public class CategoryController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /Category/

        public ActionResult Index()
        {
            if (Session["active"] != null)
            {
                return View(db.tbItemCategories.ToList());
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Category/Details/5

        public ActionResult Details(int id )
        {
            if (Session["active"] != null)
            {
                tbItemCategory tbitemcategory = db.tbItemCategories.Find(id);
                if (tbitemcategory == null)
                {
                    return HttpNotFound();
                }
                return View(tbitemcategory);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Category/Create

        public ActionResult Create()
        {
            if (Session["active"] != null)
            {
                //ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Category/Create

        [HttpPost]
        public ActionResult Create(tbItemCategory tbitemcategory)
        {
            if (ModelState.IsValid)
            {
               // ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
                db.tbItemCategories.Add(tbitemcategory);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tbitemcategory);
        }

        public PartialViewResult CreateCatergory()
        {
          //  ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
            return PartialView("_CreateCatergory");
        }
        [HttpPost]
        public ActionResult CreateCatergory(tbItemCategory tbitemcategory)
        {
            if (Session["active"] != null)
            {

                if (ModelState.IsValid)
                {
                    //  ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
                    db.tbItemCategories.Add(tbitemcategory);
                    db.SaveChanges();
                    return RedirectToAction("POSIndex", "ItemSale");
                }
                else
                {
                    return View("CreateCatergory");
                }
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }
        //
        // GET: /Category/Edit/5

        public ActionResult Edit(int id )
        {
            if (Session["active"] != null)
            {
                //  ViewData["group"] = new SelectList(db.tblProductGroups, "groupid", "pgroup");
                tbItemCategory tbitemcategory = db.tbItemCategories.Find(id);
                if (tbitemcategory == null)
                {
                    return HttpNotFound();
                }
                return View(tbitemcategory);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Category/Edit/5

        [HttpPost]
        public ActionResult Edit(tbItemCategory tbitemcategory)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbitemcategory).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tbitemcategory);
        }

        //
        // GET: /Category/Delete/5

        public ActionResult Delete(int id )
        {
            if (Session["active"] != null)
            {
                tbItemCategory tbitemcategory = db.tbItemCategories.Find(id);
                if (tbitemcategory == null)
                {
                    return HttpNotFound();
                }
                return View(tbitemcategory);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Category/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            tbItemCategory tbitemcategory = db.tbItemCategories.Find(id);
            db.tbItemCategories.Remove(tbitemcategory);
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