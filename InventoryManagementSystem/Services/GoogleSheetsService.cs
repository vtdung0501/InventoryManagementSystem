using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Text;

namespace InventoryManagementSystem.Services
{
    using Google.Apis.Auth.OAuth2;
    using Google.Apis.Services;
    using Google.Apis.Sheets.v4;
    using Google.Apis.Sheets.v4.Data;
    using Microsoft.Extensions.Options;
    using System.Text.Json;

    public class GoogleSheetsService : IGoogleSheetsService
    {
        private readonly SheetsService _sheetsService;
        private readonly string _sheetId;
        private readonly string _range;          // ví dụ "A2:AB30000"
        private readonly int _startRowIndex;     // 2 trong ví dụ trên
        private readonly string _credentialsPath;

        public GoogleSheetsService(IOptions<AppSettings> options)
        {
            var settings = options.Value;
            _sheetId = settings.SheetId;
            _range = settings.Range;

            // Parse start row từ range trái (vd A2:AB30000 -> 2)
            _startRowIndex = ExtractStartRow(_range);
            _credentialsPath = settings.GoogleSheets?.CredentialsPath ?? "credentials.json";

            GoogleCredential credential;
            using (var stream = new FileStream(_credentialsPath, FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream)
                    .CreateScoped(SheetsService.Scope.Spreadsheets);
            }

            _sheetsService = new SheetsService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "Inventory Google Sheets Sync"
            });
        }

        private static int ExtractStartRow(string range)
        {
            // lấy phần trước dấu ':' => "A2"
            var left = range.Split(':')[0];
            // lấy số trong "A2"
            var digits = new string(left.Where(char.IsDigit).ToArray());
            return int.TryParse(digits, out var n) ? n : 2;
        }

        public async Task<Dictionary<string, int>> GetCodeToRowMapAsync()
        {
            // Dựa trên thứ tự ReadRowsAsync() trả về và _startRowIndex
            var rows = await ReadRowsAsync();
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < rows.Count; i++)
            {
                var code = rows[i]?.Code?.Trim();
                if (!string.IsNullOrEmpty(code) && !map.ContainsKey(code))
                {
                    // row index 1-based trong sheet
                    map[code] = _startRowIndex + i;
                }
            }
            return map;
        }

        public async Task UpdateRowAsync(int rowIndex, GoogleSheetRow row)
        {
            // ghép range đúng dòng, đúng số cột
            var targetRange = $"A{rowIndex}:AB{rowIndex}"; // khớp số cột của bạn
            var body = new ValueRange
            {
                Values = new List<IList<object>> { GoogleSheetsHelper.ToRowData(row) }
            };
            var req = _sheetsService.Spreadsheets.Values.Update(body, _sheetId, targetRange);
            req.ValueInputOption = SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;
            await req.ExecuteAsync();
        }

        public async Task AppendRowAsync(GoogleSheetRow row)
        {
            var body = new ValueRange
            {
                Values = new List<IList<object>> { GoogleSheetsHelper.ToRowData(row) }
            };
            // Append vào cuối, đúng bề rộng A:AB
            var req = _sheetsService.Spreadsheets.Values.Append(body, _sheetId, "A:AB");
            req.ValueInputOption = SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.USERENTERED;
            req.InsertDataOption = SpreadsheetsResource.ValuesResource.AppendRequest.InsertDataOptionEnum.INSERTROWS;
            await req.ExecuteAsync();
        }

        public async Task<IList<GoogleSheetRow>> ReadRowsAsync()
        {
            var request = _sheetsService.Spreadsheets.Values.Get(_sheetId, _range);
            var response = await request.ExecuteAsync();

            var rows = new List<GoogleSheetRow>();

            foreach (var row in response.Values ?? new List<IList<object>>())
            {
                try
                {
                    var sheetRow = GoogleSheetsHelper.ParseRow(row);
                    if (!string.IsNullOrWhiteSpace(sheetRow?.Code)) // bỏ trống dòng rỗng
                        rows.Add(sheetRow);
                }
                catch { continue; } // bỏ qua dòng lỗi
            }

            return rows;
        }

        public async Task WriteRowsAsync(IList<GoogleSheetRow> rows)
        {
            // Xoá dữ liệu cũ trước (nếu cần)
            var clearRequest = new ClearValuesRequest();
            await _sheetsService.Spreadsheets.Values.Clear(clearRequest, _sheetId, _range).ExecuteAsync();

            // Chuyển sang dạng IList<IList<object>>
            var values = rows.Select(r => GoogleSheetsHelper.ToRowData(r)).ToList();

            var valueRange = new ValueRange
            {
                Values = values
            };

            var updateRequest = _sheetsService.Spreadsheets.Values.Update(valueRange, _sheetId, _range);
            updateRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.RAW;

            await updateRequest.ExecuteAsync();
        }

        private async Task<int> GetFirstSheetIdAsync()
        {
            var meta = await _sheetsService.Spreadsheets.Get(_sheetId).ExecuteAsync();
            return (int)(meta.Sheets[0].Properties.SheetId ?? 0);
        }

        public async Task<bool> DeleteProductByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return false;

            // Map Code -> rowIndex (1-based theo sheet)
            var map = await GetCodeToRowMapAsync();
            if (!map.TryGetValue(code.Trim(), out var row1Based))
                return false; // không có dòng nào mang Code này

            // DeleteDimensionRequest dùng chỉ số 0-based
            var startIndex0 = row1Based - 1; // ví dụ: row 2 (dữ liệu) => 1

            var sheetId = await GetFirstSheetIdAsync();

            var deleteReq = new Request
            {
                DeleteDimension = new DeleteDimensionRequest
                {
                    Range = new DimensionRange
                    {
                        SheetId = sheetId,
                        Dimension = "ROWS",
                        StartIndex = startIndex0,
                        EndIndex = startIndex0 + 1
                    }
                }
            };

            var batch = new BatchUpdateSpreadsheetRequest
            {
                Requests = new List<Request> { deleteReq }
            };

            await _sheetsService.Spreadsheets.BatchUpdate(batch, _sheetId).ExecuteAsync();
            return true;
        }
    }

}