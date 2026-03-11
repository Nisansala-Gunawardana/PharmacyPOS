using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace PharmacyPOS.Models
{
    public class UserModel
    {
        public string userId { get; set; }

        [StringLength(50)]
        public string emp_id { get; set; }
        [Required]
        [StringLength(50)]
        [Display(Name = "User Name")]
        public string username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [StringLength(20, MinimumLength = 6)]
        [Display(Name = "Password")]
        public string password { get; set; }
        public string user_type { get; set; }
        public string login_status { get; set; }

    }
}