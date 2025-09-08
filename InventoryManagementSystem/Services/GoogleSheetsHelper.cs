using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;

namespace InventoryManagementSystem.Services
{
    public static class GoogleSheetsHelper
    {
        public static GoogleSheetRow ParseRow(IList<object> row)
        {
            var r = new GoogleSheetRow();

            r.Khach = row.ElementAtOrDefault(0)?.ToString();
            r.NVMH = row.ElementAtOrDefault(1)?.ToString();
            r.Code = row.ElementAtOrDefault(2)?.ToString();
            r.Date = TryParseDate(row.ElementAtOrDefault(3));
            r.NYC = row.ElementAtOrDefault(4)?.ToString();
            r.ThongTinDayDu = row.ElementAtOrDefault(5)?.ToString();
            r.TenHangHoa = row.ElementAtOrDefault(6)?.ToString();
            r.MaHang = row.ElementAtOrDefault(7)?.ToString();
            r.NSX = row.ElementAtOrDefault(8)?.ToString();
            r.SoLuong = TryParseInt(row.ElementAtOrDefault(9));
            r.DVT = row.ElementAtOrDefault(10)?.ToString();
            r.SalesNote = row.ElementAtOrDefault(11)?.ToString();
            r.PurTim = row.ElementAtOrDefault(12)?.ToString();
            r.TrongLuongKg = TryParseFloat(row.ElementAtOrDefault(13));

            r.Sup1 = row.ElementAtOrDefault(14)?.ToString();
            r.VND1 = TryParseDecimal(row.ElementAtOrDefault(15));
            r.Kg1 = TryParseFloat(row.ElementAtOrDefault(16));
            r.Time1 = row.ElementAtOrDefault(17)?.ToString();
            r.ThongTin1 = row.ElementAtOrDefault(18)?.ToString();
            r.RMB1 = TryParseDecimal(row.ElementAtOrDefault(19));
            r.MaNcc1 = row.ElementAtOrDefault(20)?.ToString();

            r.Sup2 = row.ElementAtOrDefault(21)?.ToString();
            r.VND2 = TryParseDecimal(row.ElementAtOrDefault(22));
            r.Kg2 = TryParseFloat(row.ElementAtOrDefault(23));
            r.Time2 = row.ElementAtOrDefault(24)?.ToString();
            r.ThongTin2 = row.ElementAtOrDefault(25)?.ToString();
            r.RMB2 = TryParseDecimal(row.ElementAtOrDefault(26));
            r.MaNcc2 = row.ElementAtOrDefault(27)?.ToString();

            return r;
        }

        private static object C(object? v) => v ?? ""; // ⬅ biến null thành ""

        public static IList<object> ToRowData(GoogleSheetRow r)
        {
            return new object[]
            {
            C(r.Khach), C(r.NVMH), C(r.Code), C(r.Date?.ToString("yyyy-MM-dd")), C(r.NYC), C(r.ThongTinDayDu),
            C(r.TenHangHoa), C(r.MaHang), C(r.NSX), C(r.SoLuong), C(r.DVT), C(r.SalesNote), C(r.PurTim), C(r.TrongLuongKg),
            C(r.Sup1), C(r.VND1), C(r.Kg1), C(r.Time1), C(r.ThongTin1), C(r.RMB1), C(r.MaNcc1),
            C(r.Sup2), C(r.VND2), C(r.Kg2), C(r.Time2), C(r.ThongTin2), C(r.RMB2), C(r.MaNcc2)
            };
        }

        private static DateTime? TryParseDate(object? value)
            => DateTime.TryParse(value?.ToString(), out var dt) ? dt : null;

        private static int? TryParseInt(object? value)
            => int.TryParse(value?.ToString(), out var i) ? i : null;

        private static float? TryParseFloat(object? value)
            => float.TryParse(value?.ToString(), out var f) ? f : null;

        private static decimal? TryParseDecimal(object? value)
            => decimal.TryParse(value?.ToString(), out var d) ? d : null;
    }

}