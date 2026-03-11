using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PharmacyPOS.Controllers
{
    public class ServicesController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        //
        // GET: /Services/

        public ActionResult Index()
        {
            var tblservices = db.tblServices.Include(t => t.tbItemCategory).Include(t => t.tblProductGroup);
            return View(tblservices.ToList());
        }

        //
        // GET: /Services/Details/5

        public ActionResult Details(string id )
        {
            tblService tblservice = db.tblServices.Find(id);
            if (tblservice == null)
            {
                return HttpNotFound();
            }
            return View(tblservice);
        }

        //
        // GET: /Services/Create

        public ActionResult Create()
        {
            ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category");
            ViewData["group_id"] = new SelectList(db.tblProductGroups, "groupId", "pgroup");
            return View();
        }

        //
        // POST: /Services/Create

        [HttpPost]
        public ActionResult Create(tblService tblservice)
        {
            if (ModelState.IsValid)
            {
                var sid = "";
               // var maxid = db.tblServices.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.service_id);
                var maxid = (from o in db.tblServices
                             let num = db.tblServices.Select(i => i.service_id.Substring(2, (int)i.service_id.Length - 2)).Cast<int>().Max()
                             select num).FirstOrDefault();

                if (maxid.Equals("0"))
                {
                    sid = "SV" + 1;
                }
                else
                {
                    //var seid = maxid.Substring(2, (maxid.Length - 2));
                    sid = "SV" + (Convert.ToInt32(maxid) + 1);
                }
                tblservice.service_id = sid;
                db.tblServices.Add(tblservice);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category", tblservice.item_category);
            ViewData["group_id"] = new SelectList(db.tblProductGroups, "groupId", "pgroup", tblservice.group_id);
            return View(tblservice);
        }

        //
        // GET: /Services/Edit/5

        public ActionResult Edit(string id )
        {
            tblService tblservice = db.tblServices.Find(id);
            if (tblservice == null)
            {
                return HttpNotFound();
            }
            ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category", tblservice.item_category);
            ViewData["group_id"] = new SelectList(db.tblProductGroups, "groupId", "pgroup", tblservice.group_id);
            return View(tblservice);
        }

        //
        // POST: /Services/Edit/5

        [HttpPost]
        public ActionResult Edit(tblService tblservice)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tblservice).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewData["category_id"] = new SelectList(db.tbItemCategories, "category_id", "category", tblservice.item_category);
            ViewData["group_id"] = new SelectList(db.tblProductGroups, "groupId", "pgroup", tblservice.group_id);
            return View(tblservice);
        }

        //
        // GET: /Services/Delete/5

        public ActionResult Delete(string id )
        {
            tblService tblservice = db.tblServices.Find(id);
            if (tblservice == null)
            {
                return HttpNotFound();
            }
            return View(tblservice);
        }

        //
        // POST: /Services/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(string id)
        {
            tblService tblservice = db.tblServices.Find(id);
            db.tblServices.Remove(tblservice);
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