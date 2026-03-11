using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Helpers;
using System.Configuration;
using System.Web.Routing;
using System.Web.SessionState;



namespace PharmacyPOS.Controllers
{
    public class HomeController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();

        public ActionResult GetrolItems()
        {
            if (Session["active"] != null)
            {
               
                    IList<InvtItemDetailsVw> ilist = (from x in db.InvtItemDetailsVws
                                                      where x.ropoint >= x.new_balance
                                                      select new { x.category, x.item_name, x.new_balance, x.rol }).ToList()
                                 .Select(y => new InvtItemDetailsVw { category = y.category, item_name = y.item_name, new_balance = y.new_balance, rol = y.rol }).Take(25).ToList();
                    return PartialView(ilist);
               
               
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }


        public ActionResult Index()
        {
            if (Session["active"] != null)
            {
               
                var g1 = (from i in db.ItemSaleDetlsVws
                          where i.sale_date.Value.Year == DateTime.Now.Year
                          group i by i.item_category into g
                          select new
                          {
                              cid = g.Key,
                              saleamt = g.Sum(x => x.qty_issued)
                          }).OrderByDescending(a => a.saleamt).ToList();

                if (!g1.Equals(null))
                {
                    if (g1.Count > 7)
                    {
                        ViewBag.sl = g1[0].saleamt != 0 ? g1[0].saleamt : 0;
                        ViewBag.ma = g1[1].saleamt != 0 ? g1[1].saleamt : 0;
                        ViewBag.st = g1[2].saleamt != 0 ? g1[2].saleamt : 0;
                        ViewBag.ac = g1[3].saleamt != 0 ? g1[3].saleamt : 0;
                        ViewBag.pi = g1[4].saleamt != 0 ? g1[4].saleamt : 0;
                        ViewBag.man = g1[5].saleamt != 0 ? g1[5].saleamt : 0;
                        ViewBag.sp = g1[6].saleamt != 0 ? g1[6].saleamt : 0;
                        ViewBag.ab = g1[7].saleamt != 0 ? g1[7].saleamt : 0;
                    }
                }
                else
                {
                    ViewBag.sl = 0;
                }
                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        //
        // GET: /Home/Details/5

        public ActionResult Details(int id)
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
        // GET: /Home/Create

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
        // POST: /Home/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Home/Edit/5

        public ActionResult Edit(int id)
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
        // POST: /Home/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // [Authorize(Roles="Admin")]
        public ActionResult AdminIndex()
        {
            if (Session["active"] != null)
            {
                // var myMenu = PharmacyPOS.Models.MainMenu.GetMenus("Adminstrator");
                // return PartialView(myMenu);
                return View();
            }
            else
            {
                return RedirectToAction("LogIn", "User");
            }
        }

        [HttpGet]
        // [Authorize(Roles = "Admin")]
        public ActionResult AdminIndex(string role)
        {
           // var myMenu = PharmacyPOS.Models.MainMenu.GetMenus("Admin");
            //return PartialView(myMenu);
            //if (role != null)
            //{
            //    Session["active"] = role;
            //}

            //return PartialView(myMenu);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "User")]
        public ActionResult UserIndex()
        {
            return View();
        }

        [HttpGet]
        [Authorize(Roles = "User")]
        public ActionResult UserIndex(string role)
        {
            //var myMenu = HRM.Models.MainMenu.GetMenus("Admin");
            //return PartialView(myMenu);
            if (role != null)
            {
                Session["active"] = role;
            }

            return View();
        }

        //
        // GET: /Home/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Home/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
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
            if (disposing && db != null)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
