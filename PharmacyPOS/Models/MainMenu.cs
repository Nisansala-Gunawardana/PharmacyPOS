using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    public class MainMenu
    {
        public static List<Menu> GetMenus(string role)
        {
            using (posstoredbEntities db = new posstoredbEntities())
            {
                return (from a in db.Roles
                        join b in db.UserRoles on a.RoleID equals b.roleid
                        join c in db.Login_master on b.userid equals c.userid
                        join d in db.RolesMenuItems on a.RoleID equals d.RoleID
                        join e in db.Menus on d.Menu_ID equals e.Menu_ID
                        where a.RoleName.Equals(role)
                        select e).ToList<Menu>();


            }
        }
    }
}