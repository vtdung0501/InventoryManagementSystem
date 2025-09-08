using InventoryManagementSystem.Model;

using InventoryManagementSystem.Repositories.Interfaces;
using InventoryManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryManagementSystem.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IGoogleSheetsService _sheetsService;
        private readonly IProductRepository _productRepo;
        private readonly ISupplierRepository _supplierRepo;
        private readonly IProductSupplierRepository _productSupplierRepo;

        public InventoryService(
            IGoogleSheetsService sheetsService,
            IProductRepository productRepo,
            ISupplierRepository supplierRepo,
            IProductSupplierRepository productSupplierRepo)
        {
            _sheetsService = sheetsService;
            _productRepo = productRepo;
            _supplierRepo = supplierRepo;
            _productSupplierRepo = productSupplierRepo;
        }

        public async Task SyncFromGoogleSheetAsync()
        {
            var sheetRows = await _sheetsService.ReadRowsAsync();

            foreach (var row in sheetRows)
            {
                if (string.IsNullOrWhiteSpace(row.Code))
                    continue;

                // Upsert Product (đã đủ cột)
                var product = new Product
                {
                    Code = row.Code,
                    TenHangHoa = row.TenHangHoa,
                    MaHang = row.MaHang,
                    NSX = row.NSX,
                    SoLuong = row.SoLuong,
                    DVT = row.DVT,
                    TrongLuongKg = row.TrongLuongKg,
                    PurTim = row.PurTim,
                    SalesNote = row.SalesNote,
                    GroupKhach = row.Khach,
                    NVMH = row.NVMH,
                    NYC = row.NYC,
                    ThongTinDayDu = row.ThongTinDayDu,
                    // Lưu dạng yyyy-MM-dd nếu DB dùng TEXT
                    Ngay = row.Date?.ToString("yyyy-MM-dd")
                };

                _productRepo.Upsert(product);

                var inserted = _productRepo.GetByCode(row.Code);
                if (inserted == null) continue;

                _productSupplierRepo.DeleteOffersByProductId(inserted.Id);
                // ====== Sup1 -> Offer 1 ======
                if (!string.IsNullOrWhiteSpace(row.Sup1))
                {
                    var sup = _supplierRepo.GetOrCreateByCodeOrName(row.MaNcc1, row.Sup1);
                    _productSupplierRepo.AddOffer(new ProductSupplier
                    {
                        ProductId = inserted.Id,
                        SupplierId = sup.Id,
                        SourceLabel = "Sup1",
                        VND = row.VND1,
                        RMB = row.RMB1,
                        Kg = row.Kg1,
                        TimeText = row.Time1,
                        Note = row.ThongTin1,
                        // Có thể set ưu tiên theo quy tắc của bạn
                        IsPreferred = false,
                        ValidFrom = row.Date?.ToString("yyyy-MM-dd"),
                        ValidTo = null
                    });
                }

                // ====== Sup2 -> Offer 2 ======
                if (!string.IsNullOrWhiteSpace(row.Sup2))
                {
                    var sup = _supplierRepo.GetOrCreateByCodeOrName(row.MaNcc2, row.Sup2);
                    _productSupplierRepo.AddOffer(new ProductSupplier
                    {
                        ProductId = inserted.Id,
                        SupplierId = sup.Id,
                        SourceLabel = "Sup2",
                        VND = row.VND2,
                        RMB = row.RMB2,
                        Kg = row.Kg2,
                        TimeText = row.Time2,
                        Note = row.ThongTin2,
                        IsPreferred = false,
                        ValidFrom = row.Date?.ToString("yyyy-MM-dd"),
                        ValidTo = null
                    });
                }
            }
        }

        // InventoryService.cs
        public async Task SyncToGoogleSheetAsync()
        {
            // 1) Lấy map Code -> rowIndex đang có trên sheet
            var codeToRow = await _sheetsService.GetCodeToRowMapAsync();

            // 2) Lấy toàn bộ product trong DB
            var allProducts = _productRepo.GetAll();

            foreach (var product in allProducts)
            {
                // Build 1 GoogleSheetRow từ Product + Offers (giống phiên bản cũ)
                var offers = _productSupplierRepo
                    .GetOffers(product.Id)
                    .OrderByDescending(o => o.IsPreferred)
                    .ThenBy(o => o.VND ?? decimal.MaxValue)
                    .ToList();

                var row = new GoogleSheetRow
                {
                    Khach = product.GroupKhach,
                    NVMH = product.NVMH,
                    Code = product.Code,
                    TenHangHoa = product.TenHangHoa,
                    MaHang = product.MaHang,
                    NSX = product.NSX,
                    SoLuong = product.SoLuong,
                    DVT = product.DVT,
                    TrongLuongKg = product.TrongLuongKg,
                    PurTim = product.PurTim,
                    SalesNote = product.SalesNote,
                    NYC = product.NYC,
                    ThongTinDayDu = product.ThongTinDayDu,
                    Date = string.IsNullOrWhiteSpace(product.Ngay) ? (DateTime?)null : DateTime.Parse(product.Ngay!)
                };

                if (offers.Count > 0)
                {
                    var o1 = offers[0];
                    var s1 = _supplierRepo.GetById(o1.SupplierId);
                    row.Sup1 = s1?.Name;
                    row.MaNcc1 = s1?.MaNcc;
                    row.VND1 = o1.VND;
                    row.RMB1 = o1.RMB;
                    row.Kg1 = o1.Kg;
                    row.Time1 = o1.TimeText;
                    row.ThongTin1 = o1.Note;
                }

                if (offers.Count > 1)
                {
                    var o2 = offers[1];
                    var s2 = _supplierRepo.GetById(o2.SupplierId);
                    row.Sup2 = s2?.Name;
                    row.MaNcc2 = s2?.MaNcc;
                    row.VND2 = o2.VND;
                    row.RMB2 = o2.RMB;
                    row.Kg2 = o2.Kg;
                    row.Time2 = o2.TimeText;
                    row.ThongTin2 = o2.Note;
                }

                // 3) Update nếu đã có trên sheet; nếu chưa có thì append
                if (!string.IsNullOrWhiteSpace(product.Code) &&
                    codeToRow.TryGetValue(product.Code.Trim(), out var rowIndex))
                {
                    await _sheetsService.UpdateRowAsync(rowIndex, row);
                }
                else
                {
                    await _sheetsService.AppendRowAsync(row);
                }
            }
        }

        public async Task SyncToGoogleSheetAsync(IEnumerable<string> codes)
        {
            var codeSet = new HashSet<string>(codes.Where(c => !string.IsNullOrWhiteSpace(c))
                                                   .Select(c => c.Trim()),
                                              StringComparer.OrdinalIgnoreCase);

            if (codeSet.Count == 0) return;

            var codeToRow = await _sheetsService.GetCodeToRowMapAsync();

            foreach (var code in codeSet)
            {
                var product = _productRepo.GetByCode(code);
                if (product == null) continue;

                // build GoogleSheetRow từ product + offers (giống hàm full)
                var offers = _productSupplierRepo
                    .GetOffers(product.Id)
                    .OrderByDescending(o => o.IsPreferred)
                    .ThenBy(o => o.VND ?? decimal.MaxValue)
                    .ToList();

                var row = new GoogleSheetRow
                {
                    Khach = product.GroupKhach,
                    NVMH = product.NVMH,
                    Code = product.Code,
                    TenHangHoa = product.TenHangHoa,
                    MaHang = product.MaHang,
                    NSX = product.NSX,
                    SoLuong = product.SoLuong,
                    DVT = product.DVT,
                    TrongLuongKg = product.TrongLuongKg,
                    PurTim = product.PurTim,
                    SalesNote = product.SalesNote,
                    NYC = product.NYC,
                    ThongTinDayDu = product.ThongTinDayDu,
                    Date = string.IsNullOrWhiteSpace(product.Ngay) ? (DateTime?)null : DateTime.Parse(product.Ngay!)
                };

                if (offers.Count > 0)
                {
                    var o1 = offers[0];
                    var s1 = _supplierRepo.GetById(o1.SupplierId);
                    row.Sup1 = s1?.Name; row.MaNcc1 = s1?.MaNcc;
                    row.VND1 = o1.VND; row.RMB1 = o1.RMB;
                    row.Kg1 = o1.Kg; row.Time1 = o1.TimeText;
                    row.ThongTin1 = o1.Note;
                }
                if (offers.Count > 1)
                {
                    var o2 = offers[1];
                    var s2 = _supplierRepo.GetById(o2.SupplierId);
                    row.Sup2 = s2?.Name; row.MaNcc2 = s2?.MaNcc;
                    row.VND2 = o2.VND; row.RMB2 = o2.RMB;
                    row.Kg2 = o2.Kg; row.Time2 = o2.TimeText;
                    row.ThongTin2 = o2.Note;
                }

                if (!string.IsNullOrWhiteSpace(product.Code) &&
                    codeToRow.TryGetValue(product.Code.Trim(), out var rowIndex))
                {
                    await _sheetsService.UpdateRowAsync(rowIndex, row);
                }
                else
                {
                    await _sheetsService.AppendRowAsync(row);
                }
            }
        }

        public async Task<bool> DeleteByCodeAsync(string code, bool deleteOnSheet = true)
        {
            if (string.IsNullOrWhiteSpace(code)) return false;

            // Xoá trong DB
            var product = _productRepo.GetByCode(code);
            if (product != null)
            {
                _productSupplierRepo.DeleteOffersByProductId(product.Id);
                _productRepo.Delete(product.Id); // cần có Delete(Id) trong ProductRepository
            }

            // Xoá trên Google Sheet (nếu bật)
            if (deleteOnSheet)
            {
                await _sheetsService.DeleteProductByCodeAsync(code);
            }

            return product != null;
        }



    }
}
