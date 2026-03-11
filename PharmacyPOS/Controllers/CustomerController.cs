using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
//using Microsoft.AspNet.Identity;
using WebMatrix.WebData;
using System.Linq.Dynamic;
namespace PharmacyPOS.Controllers
{
    public class CustomerController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();
        //
        // GET: /Customer/

        public ActionResult Index(int page = 1, string sort = "cusname", string sortdir = "asc", string search = "")
        {
            if (Session["active"] != null)
            {
                int pageSize = 100;
                int totalRecord = 0;
                if (page < 1) page = 1;
                int skip = (page * pageSize) - pageSize;
                var data = GetCustomers(search, sort, sortdir, skip, pageSize, out totalRecord);
                ViewBag.TotalRows = totalRecord;
                ViewBag.search = search;
                return View(data);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        public List<PharmacyPOS.tbCustomer> GetCustomers(string search, string sort, string sortdir, int skip, int pageSize, out int totalRecord)
        {

            var v = (from a in db.tbCustomers
                     where
                            //a.cust_id.Contains(search) ||
                             a.Cusname.Contains(search) ||
                             a.Cusaddress.Contains(search) ||
                             a.Custelephone.Contains(search) ||
                             a.Cusemail.Contains(search)
                     select a);
            totalRecord = v.Count();
            v = v.OrderBy(sort + " " + sortdir);
            if (pageSize > 0)
            {
                v = v.Skip(skip).Take(pageSize);
            }
            return v.ToList();
        }
        //
        // GET: /Customer/Details/5

        public ActionResult Details(int id)
        {
            if (Session["active"] != null)
            {
                tbCustomer customer = db.tbCustomers.Find(id);
                if (customer == null)
                {
                    return HttpNotFound();
                }
                return View(customer);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Customer/Create

        public ActionResult Create()
        {
            if (Session["active"]!=null)
            {
                ViewData["Salesrep"] = new SelectList(db.tblSalesReps, "rep_id", "first_name");
                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

       
        //
        // POST: /Customer/Create

        [HttpPost]
        public ActionResult Create(tbCustomer customer)
        {
            ViewData["Salesrep"] = new SelectList(db.tblSalesReps, "rep_id", "first_name");
            if (ModelState.IsValid)
            {
                //var vid = "";
                //var maxid = db.Vendors.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.vendor_id);
                //if (maxid.Equals("0"))
                //{
                //    vid = "VI" + 1;
                //}
                //else
                //{
                //    var sid = maxid.Substring(2, (maxid.Length - 2));
                //    vid = "VI" + (Convert.ToInt32(sid) + 1);
                //}

               // cutomer.vendor_id = vid;
                //customer.rep_id = Convert.ToInt32(customer.rep_id);
                customer.Due_amount = 0.0;
                db.tbCustomers.Add(customer);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(customer);
        }

        public PartialViewResult CreateCustomer()
        {
            return PartialView("_CreateCustomer");
        }

        [HttpPost]
        public ActionResult CreateCustomer(tbCustomer customer)
        {
            // ViewData["Salesrep"] = new SelectList(db.tblSalesReps, "rep_id", "first_name");
            if (ModelState.IsValid)
            {
                //var vid = "";
                //var maxid = db.Vendors.DefaultIfEmpty().Max(r => r.Equals(null) ? "0" : r.vendor_id);
                //if (maxid.Equals("0"))
                //{
                //    vid = "VI" + 1;
                //}
                //else
                //{
                //    var sid = maxid.Substring(2, (maxid.Length - 2));
                //    vid = "VI" + (Convert.ToInt32(sid) + 1);
                //}

                // cutomer.vendor_id = vid;
                //customer.rep_id = Convert.ToInt32(customer.rep_id);
                customer.Due_amount = 0.0;
                db.tbCustomers.Add(customer);
                db.SaveChanges();
                return RedirectToAction("POSIndex", "ItemSale");
            }
            else
            {
                return View("_CreateCustomer");
            }
        }

        //
        // GET: /Customer/Edit/5

        public ActionResult Edit(int id)
        {
            if (Session["active"] != null)
            {
                ViewData["Salesrep"] = new SelectList(db.tblSalesReps, "rep_id", "namewithinit");
                tbCustomer customer = db.tbCustomers.Find(id);
                if (customer == null)
                {
                    return HttpNotFound();
                }
                return View(customer);
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // POST: /Customer/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, tbCustomer cutomer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cutomer).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cutomer);
        }

        //
        // GET: /Customer/Delete/5

        //public ActionResult Delete(int id)
        //{
        //    tbCustomer customer = db.tbCustomers.Find(id);
        //    if (customer == null)
        //    {
        //        return HttpNotFound();
        //    }
        //    return View(customer);
        //}

        //
        // POST: /Customer/Delete/5

        [HttpPost]
        //public ActionResult Delete(int id)
        //{
        //    tbCustomer customer = db.tbCustomers.Find(id);
        //    db.tbCustomers.Remove(customer);
        //    db.SaveChanges();
        //    return RedirectToAction("Index");
        //}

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
