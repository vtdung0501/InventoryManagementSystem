using Microsoft.EntityFrameworkCore;

public class Product
{
    public int Id { get; set; }
    public string Code { get; set; }              // Mã hàng
    public string TenHangHoa { get; set; }        // Tên hàng hóa
    public string MaHang { get; set; }            // Mã hàng chi tiết
    public string NSX { get; set; }               // Nhà sản xuất
    public int? SoLuong { get; set; }             // Số lượng
    public string DVT { get; set; }               // Đơn vị tính
    public float? TrongLuongKg { get; set; }      // Trọng lượng
    public string PurTim { get; set; }            // Mua tìm
    public string SalesNote { get; set; }         // Ghi chú Sales

    // Thông tin bổ sung
    public string GroupKhach { get; set; }        // Cột "Khách"
    public string NVMH { get; set; }              // Người vận/mua hàng?
    public string NYC { get; set; }               // Nơi giao hàng?
    public string ThongTinDayDu { get; set; }     // Thông tin mô tả
    public string Ngay { get; set; }       // Cột "DATE"
}
