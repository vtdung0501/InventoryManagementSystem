using Google.Apis.Sheets.v4;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Model;
using InventoryManagementSystem.Repositories.Interfaces;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.ViewModel;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.IO;

namespace InventoryManagementSystem
{
    public partial class Form1 : Form
    {
        private readonly IInventoryService _inventoryService;
        private readonly IProductRepository _productRepo;
        private readonly IProductSupplierRepository _productSupplierRepo;
        private readonly ISupplierRepository _supplierRepo;
        private readonly IServiceProvider _sp;
        private readonly IAuthService _auth;
        private string currentKeyword = "";
        private readonly HashSet<string> _dirtyCodes = new(StringComparer.OrdinalIgnoreCase);


        public Form1(IServiceProvider sp, IAuthService auth, IInventoryService inventoryService,
                     IProductRepository productRepo,
                     IProductSupplierRepository productSupplierRepo,
                     ISupplierRepository supplierRepo)
        {
            InitializeComponent();
            _sp = sp;
            _auth = auth;
            _inventoryService = inventoryService;
            _productRepo = productRepo;
            _productSupplierRepo = productSupplierRepo;
            _supplierRepo = supplierRepo;
            dgvProducts.AutoGenerateColumns = false;
            // dgvProducts.AllowUserToAddRows = true;
            btnDelete.Visible = false; // chỉ admin mới được xoá

        }


        private void LoadAllOffersToGrid()
        {
            var products = _productRepo.GetAll();

            // cache NCC để tránh gọi DB lặp lại
            var supplierCache = new Dictionary<int, Supplier>();

            var rows = new BindingList<ProductOfferRow>();
            foreach (var p in products)
            {
                var offers = _productSupplierRepo.GetOffers(p.Id);
                if (offers.Count == 0)
                {
                    //Nếu muốn vẫn hiển thị dòng sản phẩm dù chưa có nguồn, bỏ comment:
                    rows.Add(new ProductOfferRow
                    {
                        ProductId = p.Id,
                        Code = p.Code,
                        TenHangHoa = p.TenHangHoa,
                        MaHang = p.MaHang,
                        NSX = p.NSX,
                        SoLuong = p.SoLuong,
                        DVT = p.DVT
                    });
                    continue;
                }

                foreach (var o in offers)
                {
                    Supplier? sup;
                    if (!supplierCache.TryGetValue(o.SupplierId, out sup!))
                    {
                        sup = _supplierRepo.GetById(o.SupplierId);
                        if (sup != null) supplierCache[o.SupplierId] = sup;
                    }

                    rows.Add(new ProductOfferRow
                    {
                        // Product
                        ProductId = p.Id,
                        GroupKhach = p.GroupKhach,
                        NVMH = p.NVMH,
                        NYC = p.NYC,
                        Code = p.Code,
                        TenHangHoa = p.TenHangHoa,
                        MaHang = p.MaHang,
                        NSX = p.NSX,
                        SoLuong = p.SoLuong,
                        DVT = p.DVT,
                        ThongTinDayDu = p.ThongTinDayDu,
                        PurTim = p.PurTim,
                        SalesNote = p.SalesNote,
                        Ngay = p.Ngay,
                        TrongLuongKg = p.TrongLuongKg,

                        // Offer
                        OfferId = o.Id,
                        SourceLabel = o.SourceLabel,
                        VND = o.VND,
                        RMB = o.RMB,
                        Kg = o.Kg,
                        TimeText = o.TimeText,
                        Note = o.Note,
                        IsPreferred = o.IsPreferred,

                        // Supplier
                        SupplierId = sup?.Id ?? 0,
                        SupplierName = sup?.Name,
                        MaNcc = sup?.MaNcc
                    });
                }
            }

            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.DataSource = rows;
            dgvProducts.AllowUserToAddRows = true;
            if (dgvProducts.Columns.Count == 0)
            {
                // Cột sản phẩm
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GroupKhach", HeaderText = "Nhóm khách" });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NVMH", HeaderText = "NVMH", FillWeight = 80 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Code", HeaderText = "Mã", FillWeight = 120 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenHangHoa", HeaderText = "Tên hàng", FillWeight = 220 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaHang", HeaderText = "Mã hàng", FillWeight = 120 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NSX", HeaderText = "NSX", FillWeight = 100 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuong", HeaderText = "SL", FillWeight = 60 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DVT", HeaderText = "ĐVT", FillWeight = 60 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NYC", HeaderText = "NYC", FillWeight = 80 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThongTinDayDu", HeaderText = "Thông tin đầy đủ", FillWeight = 200 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PurTim", HeaderText = "PurTim", FillWeight = 150 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SalesNote", HeaderText = "Ghi chú Sales", FillWeight = 150 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ngay", HeaderText = "Ngày", FillWeight = 90 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TrongLuongKg", HeaderText = "Trọng lượng (Kg)", FillWeight = 110 });



                // Cột NCC/Offer
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SupplierName", HeaderText = "Nhà cung cấp", FillWeight = 160 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaNcc", HeaderText = "Mã NCC", FillWeight = 100 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SourceLabel", HeaderText = "Nguồn", FillWeight = 80 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "VND", HeaderText = "Giá (VND)", FillWeight = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RMB", HeaderText = "Giá (RMB)", FillWeight = 100 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Kg", HeaderText = "Kg", FillWeight = 80 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TimeText", HeaderText = "Time", FillWeight = 120 });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Note", HeaderText = "Thông tin", FillWeight = 180 });
                dgvProducts.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsPreferred", HeaderText = "Ưu tiên", FillWeight = 70, Visible = false });
            }

            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //dgvProducts.AllowUserToAddRows = true;
            dgvProducts.ReadOnly = false; // nếu chỉ xem
            WireGridChangeTracking();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            var roles = _auth.Current?.Roles ?? new HashSet<string>();
            var canEdit = roles.Contains("ADMIN") || roles.Contains("SALES") || roles.Contains("SEEKER");
            this.Text = $"Xin chào: {_auth.Current?.FullName ?? _auth.Current?.Username}";
            lblStatus.Text = "Đang đồng bộ từ Google Sheet...";
            await _inventoryService.SyncFromGoogleSheetAsync();
            lblStatus.Text = "✔ Đồng bộ xong. Đang nạp dữ liệu...";
            LoadAllOffersToGrid();
            dgvProducts.AllowUserToAddRows = true;
            lblStatus.Text = "✔ Đã nạp danh sách nguồn cung.";
            btnDelete.Enabled = roles.Contains("ADMIN");
            btnDelete.Visible = roles.Contains("ADMIN");
            btnManageUser.Enabled = roles.Contains("ADMIN");
            btnManageUser.Visible = roles.Contains("ADMIN");
        }

        private void WireGridChangeTracking()
        {
            dgvProducts.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvProducts.IsCurrentCellDirty)
                    dgvProducts.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };

            dgvProducts.CellValueChanged += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var rowObj = dgvProducts.Rows[e.RowIndex].DataBoundItem;
                if (rowObj == null) return;

                // Nếu bạn dùng DTO ProductOfferRow như đã hướng dẫn trước đó
                // thì code dưới sẽ lấy Code của dòng đang sửa
                var codeProp = rowObj.GetType().GetProperty("Code");
                var code = codeProp?.GetValue(rowObj)?.ToString();
                if (!string.IsNullOrWhiteSpace(code))
                    _dirtyCodes.Add(code.Trim());
            };
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_dirtyCodes.Count == 0)
            {
                MessageBox.Show("Chưa có thay đổi nào.", "Thông báo");
                return;
            }

            try
            {
                // 1) Lấy toàn bộ rows hiện có từ DataGridView
                var allRows = (dgvProducts.DataSource as IEnumerable<object>)?.ToList() ?? new List<object>();

                // 2) Group theo Code nhưng chỉ giữ lại các Code nằm trong _dirtyCodes
                var byCode = allRows
                    .GroupBy(r =>
                    {
                        var code = r.GetType().GetProperty("Code")?.GetValue(r)?.ToString() ?? "";
                        return code.Trim();
                    })
                    .Where(g => _dirtyCodes.Contains(g.Key))
                    .ToList();

                foreach (var g in byCode)
                {
                    var code = g.Key;
                    if (string.IsNullOrWhiteSpace(code)) continue;

                    // 2.1) Map lại Product từ 1 dòng đầu tiên của group
                    var first = g.First();

                    string? TenHangHoa = first.GetType().GetProperty("TenHangHoa")?.GetValue(first)?.ToString();
                    string? MaHang = first.GetType().GetProperty("MaHang")?.GetValue(first)?.ToString();
                    string? NSX = first.GetType().GetProperty("NSX")?.GetValue(first)?.ToString();
                    int? SoLuong = TryInt(first.GetType().GetProperty("SoLuong")?.GetValue(first));
                    string? DVT = first.GetType().GetProperty("DVT")?.GetValue(first)?.ToString();

                    // Upsert product
                    var p = new Product
                    {
                        Code = code,
                        TenHangHoa = TenHangHoa,
                        MaHang = MaHang,
                        NSX = NSX,
                        SoLuong = SoLuong,
                        DVT = DVT,
                        // Nếu bạn có các cột khác (NYC, PurTim, ...) trong lưới, map thêm tương tự:
                        // NYC = ...
                        // PurTim = ...
                    };
                    _productRepo.Upsert(p);

                    // Lấy lại để biết ProductId
                    var inserted = _productRepo.GetByCode(code);
                    if (inserted == null) continue;

                    // 2.2) XÓA toàn bộ offers cũ (snapshot) rồi thêm lại theo các dòng trong group
                    _productSupplierRepo.DeleteOffersByProductId(inserted.Id);

                    foreach (var r in g)
                    {
                        var supplierName = r.GetType().GetProperty("SupplierName")?.GetValue(r)?.ToString();
                        var maNcc = r.GetType().GetProperty("MaNcc")?.GetValue(r)?.ToString();
                        var sourceLabel = r.GetType().GetProperty("SourceLabel")?.GetValue(r)?.ToString();
                        var vnd = TryDecimal(r.GetType().GetProperty("VND")?.GetValue(r));
                        var rmb = TryDecimal(r.GetType().GetProperty("RMB")?.GetValue(r));
                        var kg = TryFloat(r.GetType().GetProperty("Kg")?.GetValue(r));
                        var timeText = r.GetType().GetProperty("TimeText")?.GetValue(r)?.ToString();
                        var note = r.GetType().GetProperty("Note")?.GetValue(r)?.ToString();

                        if (string.IsNullOrWhiteSpace(supplierName)) continue;

                        var sup = _supplierRepo.GetOrCreateByCodeOrName(maNcc, supplierName);
                        _productSupplierRepo.AddOffer(new ProductSupplier
                        {
                            ProductId = inserted.Id,
                            SupplierId = sup.Id,
                            SourceLabel = sourceLabel, // có thể null
                            VND = vnd,
                            RMB = rmb,
                            Kg = kg,
                            TimeText = timeText,
                            Note = note,
                            IsPreferred = false,
                            ValidFrom = null,
                            ValidTo = null
                        });
                    }
                }

                // 3) Đồng bộ lên Google Sheet CHỈ CÁC CODE đã sửa
                await _inventoryService.SyncToGoogleSheetAsync(_dirtyCodes);

                // 4) Clear trạng thái bẩn & báo OK
                _dirtyCodes.Clear();
                MessageBox.Show("Đã lưu và đồng bộ các dòng thay đổi lên Google Sheet.", "Thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu/đồng bộ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int? TryInt(object? v) => int.TryParse(v?.ToString(), out var x) ? x : null;
        private static float? TryFloat(object? v) => float.TryParse(v?.ToString(), out var x) ? x : null;
        private static decimal? TryDecimal(object? v) => decimal.TryParse(v?.ToString(), out var x) ? x : null;

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            // Lấy Code của dòng đang chọn trong dgv (DTO có cột Code)
            if (dgvProducts.CurrentRow?.DataBoundItem == null) return;
            var rowObj = dgvProducts.CurrentRow.DataBoundItem;
            var code = rowObj.GetType().GetProperty("Code")?.GetValue(rowObj)?.ToString();

            if (string.IsNullOrWhiteSpace(code)) return;

            if (MessageBox.Show($"Xoá sản phẩm Code: {code}?", "Xác nhận",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var ok = await _inventoryService.DeleteByCodeAsync(code, deleteOnSheet: true);
                if (ok)
                {
                    // reload lưới
                    LoadAllOffersToGrid();
                    MessageBox.Show("Đã xoá.", "OK");
                }
                else MessageBox.Show("Không tìm thấy sản phẩm trong DB/Sheet.", "Thông báo");
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadAllOffersToGrid();
        }

        private void btnManageUser_Click(object sender, EventArgs e)
        {
            //if (_auth.Current?.Roles.Contains("ADMIN") != true)
            //{
            //    MessageBox.Show("Bạn không có quyền truy cập trang này.");
            //    return;
            //}
            using var f = _sp.GetRequiredService<ManageUserForm>();
            f.ShowDialog();
        }

        private void Seaching()
        {
            var filtered = string.IsNullOrWhiteSpace(currentKeyword)
                ? _productRepo.GetAll() :
                _productRepo.GetByProductCode(currentKeyword);

        }
    }
}