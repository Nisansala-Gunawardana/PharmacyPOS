using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PharmacyPOS.Models
{
    [Table("tblItemCategory")]
    public class ItemCategory
    {
        public int category_id { get; set; }
        public Nullable<int> group_id { get; set; }
        [Required(ErrorMessage = "Category is required.")]
        public string category { get; set; }
        public string description { get; set; }
        public string category_type { get; set; }
        public string category_status { get; set; }

        public virtual ICollection<invt_Item> invt_Item { get; set; }
        public virtual ICollection<tblService> tblServices { get; set; }
    }
}