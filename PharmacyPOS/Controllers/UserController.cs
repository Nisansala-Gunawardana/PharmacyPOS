using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using PharmacyPOS;
using PharmacyPOS.Models;
namespace PharmacyPOS.Controllers
{
    public class UserController : Controller
    {
        private posstoredbEntities db = new posstoredbEntities();
        [HttpGet]
        public ActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(Models.UserModel user)
        {
            if (ModelState.IsValid)
            {
                if (IsValid(user.username, user.password))
                {

                    if (user.username.Equals("Administrator"))
                    {
                        FormsAuthentication.SetAuthCookie(user.username, false);
                        Session["active"] = "Admin";
                        Session["umenu"] = GetUserMenu("Admin");
                    }
                    else if (user.username.Equals("U1"))
                    {
                        FormsAuthentication.SetAuthCookie(user.username, false);
                        Session["active"] = "U1";
                    }
                    else if (user.username.Equals("U2"))
                    {
                        FormsAuthentication.SetAuthCookie(user.username, false);
                        Session["active"] = "U2";
                    }
                    else if (user.username.Equals("U3"))
                    {
                        FormsAuthentication.SetAuthCookie(user.username, false);
                        Session["active"] = "U3";
                    }
                    return RedirectToAction("AdminIndex", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Login Data is Incorrect");
                }
            }
            return View();
        }

        public List<Menu> GetUserMenu(string uname)
        {
            List<Menu> myMenu = (from a in db.Roles
                                 join b in db.UserRoles on a.RoleID equals b.roleid
                                 join c in db.Login_master on b.userid equals c.userid
                                 join d in db.RolesMenuItems on a.RoleID equals d.RoleID
                                 join e in db.Menus on d.Menu_ID equals e.Menu_ID
                                 where a.RoleName.Equals(uname)
                                 select e).ToList<Menu>();
            return myMenu;
        }

        [HttpGet]
        public ActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Registration(Models.UserModel user)
        {
            if (ModelState.IsValid)
            {
                //using (var db = new posstoredbEntities())
                //{
                try
                {
                    var crypto = new SimpleCrypto.PBKDF2();
                    var encrpPass = crypto.Compute(user.password);
                    var sysUser = db.Login_master.Create();
                    sysUser.emp_id = user.emp_id;
                    sysUser.username = user.username;
                    sysUser.password = encrpPass;
                    sysUser.passwordsalt = crypto.Salt;
                    sysUser.emp_id = user.emp_id;
                    sysUser.login_status = user.login_status;
                    sysUser.userid = Guid.NewGuid();
                    db.Login_master.Add(sysUser);
                    db.SaveChanges();

                    return RedirectToAction("Index", "Home");
                }
                catch (Exception e)
                {
                    return RedirectToAction("Index", "Home");
                }
                // }
            }
            else
            {
                ModelState.AddModelError("", "Login Data is incorrect");
            }
            return View();
        }


        public ActionResult LogOut()
        {
            Session["active"] = null; //it's my session variable
            Session.Clear();
            Session.Abandon();
            
            FormsAuthentication.SignOut();
            return RedirectToAction("Login","User");
        }

        private bool IsValid(string username, string password)
        {
            var crypto = new SimpleCrypto.PBKDF2();

            bool isValid = false;

            //using (var db = new posstoredbEntities())
            //{
            var user = db.Login_master.FirstOrDefault(u => u.username == username);

            if (user != null)
            {

                if (user.password == crypto.Compute(password, user.passwordsalt))
                {

                    isValid = true;
                }
            }

            //}

            return isValid;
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

    //}
}
