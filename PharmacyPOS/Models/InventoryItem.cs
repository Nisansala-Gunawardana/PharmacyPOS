using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyPOS.Models
{
    [Table("invt_Item")]
    public class InventoryItem
    {
        public string item_no { get; set; }
        public string serial_no { get; set; }
        public int groupid { get; set; }
        [Required(ErrorMessage = "Item is required.")]
        public int item_category { get; set; }
        public int item_brand { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string item_name { get; set; }
        public Nullable<int> item_type { get; set; }
        [Required(ErrorMessage = "Unit is required.")]
        public Nullable<int> unitid { get; set; }
        public Nullable<int> size { get; set; }
        public Nullable<int> rol { get; set; }
        public Nullable<int> ropoint { get; set; }
        public string remarks { get; set; }
        public string volumn { get; set; }
        [Required(ErrorMessage = "Store is required.")]
        public string store_id { get; set; }
        public string item_status { get; set; }
        [Required(ErrorMessage = "Price is required.")]
        public string unit_price { get; set; }
        public string test_price { get; set; }
        public Nullable<System.DateTime> expiry_date { get; set; }

        public virtual tbBrand tbBrand { get; set; }
        public virtual tbItemCategory tbItemCategory { get; set; }
        public virtual tblProductGroup tblProductGroup { get; set; }
        public virtual tblStore tblStore { get; set; }
        public virtual tblType tblType { get; set; }
        public virtual Vendor Vendor { get; set; }
        public virtual ICollection<ItemTransaction> ItemTransactions { get; set; }
        public virtual ICollection<tblSalesItemDetail> tblSalesItemDetails { get; set; }
        public virtual tblUnit tblUnit { get; set; }
        public virtual PriceList_ItemDtls PriceList_ItemDtls { get; set; }
    }
}