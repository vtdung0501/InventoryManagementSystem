using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem.Model
{
    public class ProductSupplier
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int SupplierId { get; set; }

        public string? SourceLabel { get; set; } // "Sup1", "Sup2", ...
        public decimal? VND { get; set; }
        public decimal? RMB { get; set; }
        public float? Kg { get; set; }
        public string? TimeText { get; set; }     // cột Time
        public string? Note { get; set; }         // cột Thông tin

        public bool IsPreferred { get; set; }     // 1: ưu tiên
        public string? ValidFrom { get; set; }    // yyyy-MM-dd
        public string? ValidTo { get; set; }      // null => còn hiệu lực
    }
}
