using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem.ViewModel
{
    public class ProductOfferRow
    {
        // Product
        public int ProductId { get; set; }
        public string Code { get; set; } = "";
        public string TenHangHoa { get; set; } = "";
        public string? MaHang { get; set; }
        public string? NSX { get; set; }
        public int? SoLuong { get; set; }
        public string? DVT { get; set; }

        // Offer
        public int OfferId { get; set; }
        public string? SourceLabel { get; set; } // Sup1/Sup2...
        public decimal? VND { get; set; }
        public decimal? RMB { get; set; }
        public float? Kg { get; set; }
        public string? TimeText { get; set; }
        public string? Note { get; set; }
        public bool IsPreferred { get; set; }

        // Supplier
        public int SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public string? MaNcc { get; set; }
        public string GroupKhach { get; internal set; }
        public string NVMH { get; internal set; }
        public string NYC { get; internal set; }
        public string ThongTinDayDu { get; internal set; }
        public string PurTim { get; internal set; }
        public string SalesNote { get; internal set; }
        public string Ngay { get; internal set; }
        public float? TrongLuongKg { get; internal set; }
    }

}
