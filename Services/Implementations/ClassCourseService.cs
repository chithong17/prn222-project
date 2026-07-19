using Fapanese.Data;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;
using Fapanese.Services.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace Fapanese.Services.Implementations
{
    public class ClassCourseService : IClassCourseService
    {
        private readonly ApplicationDbContext _ctx;
        public ClassCourseService(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<List<ClassCourseResponse>> GetAllAsync(string? search = null)
        {
            var query = _ctx.ClassCourses
                .Include(c => c.Course)
                .Include(c => c.Lecturer)
                .Include(c => c.StudentClasses)
                .Include(c => c.Schedules)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var kw = search.Trim().ToLower();
                query = query.Where(c =>
                    c.ClassName.ToLower().Contains(kw) ||
                    c.Semester.ToLower().Contains(kw) ||
                    (c.Course != null && c.Course.CourseName.ToLower().Contains(kw)));
            }
            var items = await query.ToListAsync();
            return items.Select(Map).ToList();
        }
        public async Task<List<ClassCourseResponse>> GetByLecturerIdAsync(Guid lecturerId, string? search = null)
        {
            var query = _ctx.ClassCourses
                .Include(c => c.Course)
                .Include(c => c.Lecturer)
                .Include(c => c.StudentClasses)
                .Include(c => c.Schedules)
                .Where(c => c.LecturerId == lecturerId)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var kw = search.Trim().ToLower();
                query = query.Where(c =>
                    c.ClassName.ToLower().Contains(kw) ||
                    c.Semester.ToLower().Contains(kw));
            }
            var items = await query.ToListAsync();
            return items.Select(Map).ToList();
        }
        public async Task<ClassCourseResponse?> GetByIdAsync(long id)
        {
            var c = await _ctx.ClassCourses
                .Include(x => x.Course)
                .Include(x => x.Lecturer)
                .Include(x => x.StudentClasses)
                .Include(x => x.Schedules)
                .FirstOrDefaultAsync(x => x.Id == id);
            return c == null ? null : Map(c);
        }
        public async Task<ClassCourseResponse> CreateAsync(ClassCourseRequest request)
        {
            var c = new ClassCourse
            {
                ClassName = request.ClassName,
                Semester = request.Semester,
                CourseId = request.CourseId,
                LecturerId = request.LecturerId,
                GoogleMeetLink = NormalizeOptional(request.GoogleMeetLink),
                Schedule = NormalizeOptional(request.Schedule),
                StudyTime = NormalizeOptional(request.StudyTime)
            };
            ApplySchedules(c, request);
            _ctx.ClassCourses.Add(c);
            await _ctx.SaveChangesAsync();
            return Map(c);
        }
        public async Task<ClassCourseResponse> UpdateAsync(long id, ClassCourseRequest request)
        {
            var c = await _ctx.ClassCourses
                .Include(x => x.Schedules)
                .FirstOrDefaultAsync(x => x.Id == id) ?? throw new KeyNotFoundException();
            c.ClassName = request.ClassName;
            c.Semester = request.Semester;
            if (request.CourseId > 0) c.CourseId = request.CourseId;
            if (request.LecturerId != Guid.Empty) c.LecturerId = request.LecturerId;
            c.GoogleMeetLink = NormalizeOptional(request.GoogleMeetLink);
            c.Schedule = NormalizeOptional(request.Schedule);
            c.StudyTime = NormalizeOptional(request.StudyTime);
            ApplySchedules(c, request);
            await _ctx.SaveChangesAsync();
            return Map(c);
        }
        public async Task DeleteAsync(long id)
        {
            var c = await _ctx.ClassCourses.FindAsync(id) ?? throw new KeyNotFoundException();
            _ctx.ClassCourses.Remove(c);
            await _ctx.SaveChangesAsync();
        }
        public async Task<List<StudentClassResponse>> GetStudentsAsync(long classId)
        {
            var items = await _ctx.StudentClasses
                .Include(sc => sc.Student)
                .ThenInclude(s => s.User)
                .Include(sc => sc.ClassCourse)
                .ThenInclude(cc => cc.Course)
                .Include(sc => sc.ClassCourse)
                .ThenInclude(cc => cc.Lecturer)
                .Where(sc => sc.ClassCourseId == classId)
                .ToListAsync();
            return items.Select(sc => new StudentClassResponse
            {
                StudentId = sc.StudentId,
                StudentName = $"{sc.Student.FirstName} {sc.Student.LastName}".Trim(),
                StudentEmail = sc.Student.User?.Email,
                ClassCourseId = sc.ClassCourseId,
                ClassName = sc.ClassCourse?.ClassName,
                Semester = sc.ClassCourse?.Semester,
                CourseName = sc.ClassCourse?.Course?.CourseName,
                LecturerName = sc.ClassCourse?.Lecturer != null
                    ? $"{sc.ClassCourse.Lecturer.FirstName} {sc.ClassCourse.Lecturer.LastName}".Trim()
                    : null,
                EnrollDate = sc.EnrollDate
            }).ToList();
        }
        public async Task AddStudentAsync(long classId, Guid studentId)
        {
            if (await _ctx.StudentClasses.AnyAsync(sc => sc.ClassCourseId == classId && sc.StudentId == studentId))
                return;
            var classCourse = await _ctx.ClassCourses.FirstOrDefaultAsync(c => c.Id == classId) ?? throw new KeyNotFoundException();
            var student = await _ctx.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == studentId) ?? throw new KeyNotFoundException();
            _ctx.StudentClasses.Add(new StudentClass
            {
                StudentId = studentId,
                ClassCourseId = classId,
                EnrollDate = DateTime.UtcNow
            });
            AddClassNotification(student.User.Id, classCourse);
            await _ctx.SaveChangesAsync();
        }
        public async Task<ClassStudentImportResponse> ImportStudentsAsync(long classId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new InvalidOperationException("File Excel không hợp lệ.");

            var classCourse = await _ctx.ClassCourses.FirstOrDefaultAsync(c => c.Id == classId) ?? throw new KeyNotFoundException();

            var result = new ClassStudentImportResponse();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var stream = file.OpenReadStream();
            var rows = ReadWorksheetRows(stream, file.FileName);
            if (rows.Count == 0)
                throw new InvalidOperationException("File Excel khong co du lieu.");

            var header = rows[0];
            var emailColumn = FindColumn(header.Cells, "email");
            var idColumn = FindColumn(header.Cells, "studentid", "student_id", "id", "studentcode", "student_code");

            foreach (var row in rows.Skip(1))
            {
                var identifier = ReadIdentifier(row.Cells, emailColumn, idColumn);
                var item = new ClassStudentImportItemResponse
                {
                    RowNumber = row.RowNumber,
                    Identifier = identifier
                };

                if (string.IsNullOrWhiteSpace(identifier))
                {
                    item.Success = false;
                    item.Message = "Thiếu email hoặc mã tài khoản.";
                    AddImportItem(result, item);
                    continue;
                }

                if (!seen.Add(identifier.Trim()))
                {
                    item.Success = false;
                    item.Message = "Tài khoản bị trùng trong file.";
                    AddImportItem(result, item);
                    continue;
                }

                var student = await FindExistingStudentAsync(identifier.Trim());
                if (student == null)
                {
                    item.Success = false;
                    item.Message = "Không tìm thấy tài khoản student đã tồn tại.";
                    AddImportItem(result, item);
                    continue;
                }

                var exists = await _ctx.StudentClasses.AnyAsync(sc => sc.ClassCourseId == classId && sc.StudentId == student.Id);
                if (exists)
                {
                    item.Success = false;
                    item.Message = "Student đã có trong lớp.";
                    AddImportItem(result, item);
                    continue;
                }

                _ctx.StudentClasses.Add(new StudentClass
                {
                    StudentId = student.Id,
                    ClassCourseId = classId,
                    EnrollDate = DateTime.UtcNow
                });
                AddClassNotification(student.User.Id, classCourse);

                item.Success = true;
                item.Message = "Thêm vào lớp thành công.";
                AddImportItem(result, item);
            }

            await _ctx.SaveChangesAsync();
            return result;
        }
        public async Task RemoveStudentAsync(long classId, Guid studentId)
        {
            var sc = await _ctx.StudentClasses.FirstOrDefaultAsync(x => x.ClassCourseId == classId && x.StudentId == studentId);
            if (sc != null)
            {
                _ctx.StudentClasses.Remove(sc);
                await _ctx.SaveChangesAsync();
            }
        }
        private ClassCourseResponse Map(ClassCourse c) => new()
        {
            Id = c.Id,
            ClassName = c.ClassName,
            Semester = c.Semester,
            CourseId = c.CourseId,
            CourseName = c.Course?.CourseName,
            LecturerId = c.LecturerId,
            LecturerName = $"{c.Lecturer?.FirstName} {c.Lecturer?.LastName}",
            GoogleMeetLink = c.GoogleMeetLink,
            Schedules = MapSchedules(c),
            Schedule = BuildScheduleLabel(c),
            StudyTime = BuildStudyTimeLabel(c),
            StudentCount = c.StudentClasses?.Count ?? 0
        };
        private static string? NormalizeOptional(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static void ApplySchedules(ClassCourse c, ClassCourseRequest request)
        {
            c.Schedules.Clear();
            var schedules = request.Schedules
                .Where(s => s.DayOfWeek >= 1 && s.DayOfWeek <= 7)
                .Select(s => new
                {
                    s.DayOfWeek,
                    StartOk = TimeSpan.TryParse(s.StartTime, out var start),
                    Start = start,
                    EndOk = TimeSpan.TryParse(s.EndTime, out var end),
                    End = end,
                    Note = NormalizeOptional(s.Note)
                })
                .Where(s => s.StartOk && s.EndOk && s.End > s.Start)
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.Start)
                .ToList();

            foreach (var s in schedules)
            {
                c.Schedules.Add(new ClassSchedule
                {
                    DayOfWeek = s.DayOfWeek,
                    StartTime = s.Start,
                    EndTime = s.End,
                    Note = s.Note
                });
            }
        }

        private static List<ClassScheduleResponse> MapSchedules(ClassCourse c)
            => c.Schedules?
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .Select(s => new ClassScheduleResponse
                {
                    Id = s.Id,
                    DayOfWeek = s.DayOfWeek,
                    DayLabel = DayLabel(s.DayOfWeek),
                    StartTime = FormatTime(s.StartTime),
                    EndTime = FormatTime(s.EndTime),
                    TimeRange = $"{FormatTime(s.StartTime)} - {FormatTime(s.EndTime)}",
                    Note = s.Note
                })
                .ToList() ?? new();

        private static string? BuildScheduleLabel(ClassCourse c)
        {
            var schedules = MapSchedules(c);
            if (schedules.Count == 0) return c.Schedule;
            return string.Join(", ", schedules.Select(s => s.DayLabel).Distinct());
        }

        private static string? BuildStudyTimeLabel(ClassCourse c)
        {
            var schedules = MapSchedules(c);
            if (schedules.Count == 0) return c.StudyTime;
            return string.Join(", ", schedules.Select(s => s.TimeRange).Distinct());
        }

        private static string DayLabel(int dayOfWeek) => dayOfWeek switch
        {
            1 => "Thứ 2",
            2 => "Thứ 3",
            3 => "Thứ 4",
            4 => "Thứ 5",
            5 => "Thứ 6",
            6 => "Thứ 7",
            7 => "Chủ nhật",
            _ => "---"
        };

        private static string FormatTime(TimeSpan value) => value.ToString(@"hh\:mm");

        private sealed record WorksheetRow(int RowNumber, Dictionary<int, string> Cells);

        private static List<WorksheetRow> ReadWorksheetRows(Stream stream, string fileName)
        {
            // Read entire file into bytes first — allows multiple fresh reads
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            var bytes = ms.ToArray();
            if (bytes.Length == 0)
                throw new InvalidOperationException("File Excel không có dữ liệu.");

            // ZIP magic bytes → could be .xlsx, .xlsm, .xltx, .docx, etc.
            if (bytes.Length >= 4 && bytes[0] == 0x50 && bytes[1] == 0x4B)
            {
                // Attempt 1: DocumentFormat.OpenXml SDK
                try
                {
                    using var oxMs = new MemoryStream(bytes);
                    return ReadOpenXmlWorksheetRows(oxMs);
                }
                catch { /* any failure → fall through to ZipArchive fallback */ }

                // Attempt 2: ZipArchive direct XML reading (Google Sheets, LibreOffice, etc.)
                try
                {
                    using var zipMs = new MemoryStream(bytes);
                    return ReadXlsxViaZip(zipMs);
                }
                catch (InvalidOperationException) { throw; }
                catch
                {
                    throw new InvalidOperationException(
                        "Không thể đọc file .xlsx. Vui lòng mở file bằng Excel → Save As → Excel Workbook (*.xlsx).");
                }
            }

            // Old binary .xls format
            if (bytes.Length >= 4 &&
                bytes[0] == 0xD0 && bytes[1] == 0xCF && bytes[2] == 0x11 && bytes[3] == 0xE0)
            {
                throw new InvalidOperationException(
                    "File đang là .xls (định dạng cũ). Vui lòng mở bằng Excel → Save As → Excel Workbook (*.xlsx) rồi import lại.");
            }

            // Try text-based formats (CSV, TSV, HTML table)
            var rows = ReadTextWorksheetRows(bytes);
            if (rows.Count > 0)
                return rows;

            throw new InvalidOperationException(
                $"Không thể đọc file '{fileName}'. Vui lòng dùng file .xlsx hoặc CSV có cột email/studentId.");
        }

        private static List<WorksheetRow> ReadOpenXmlWorksheetRows(Stream stream)
        {
            // Uses DocumentFormat.OpenXml SDK. NOTE: SpreadsheetDocument.Open() disposes
            // the stream when its using-block exits, so callers must use a dedicated stream.
            using var document = SpreadsheetDocument.Open(stream, false);
            var workbookPart = document.WorkbookPart
                ?? throw new InvalidOperationException(
                    "OpenXml WorkbookPart is null — will retry via ZipArchive fallback.");
            var sheet = workbookPart.Workbook.Sheets?.Elements<Sheet>().FirstOrDefault()
                ?? throw new InvalidOperationException("File Excel không có worksheet.");
            var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!);
            var sharedStrings = workbookPart.SharedStringTablePart?.SharedStringTable;
            return worksheetPart.Worksheet.Descendants<Row>()
                .Select(row => new WorksheetRow(
                    (int)(row.RowIndex?.Value ?? 0),
                    row.Elements<Cell>()
                        .Select(cell => new
                        {
                            Column = GetColumnIndex(cell.CellReference?.Value),
                            Value = GetCellValue(cell, sharedStrings).Trim()
                        })
                        .Where(x => x.Column > 0 && !string.IsNullOrWhiteSpace(x.Value))
                        .GroupBy(x => x.Column)
                        .ToDictionary(g => g.Key, g => g.First().Value)))
                .Where(row => row.Cells.Count > 0)
                .ToList();
        }

        /// <summary>
        /// Fallback xlsx reader using ZipArchive + XDocument.
        /// Works with files from Google Sheets, LibreOffice, and other OOXML-compatible tools.
        /// Uses [Content_Types].xml to reliably locate worksheet parts.
        /// </summary>
        private static List<WorksheetRow> ReadXlsxViaZip(Stream stream)
        {
            const string WorksheetContentType =
                "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml";

            using var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);

            // ── Find worksheet paths via [Content_Types].xml ──────────────────
            var worksheetPaths = new List<string>();
            var ctEntry = zip.Entries.FirstOrDefault(e =>
                e.FullName.Equals("[Content_Types].xml", StringComparison.OrdinalIgnoreCase));
            if (ctEntry != null)
            {
                using var ctStream = ctEntry.Open();
                var ctDoc = XDocument.Load(ctStream);
                XNamespace ctNs = "http://schemas.openxmlformats.org/package/2006/content-types";
                worksheetPaths = ctDoc.Descendants(ctNs + "Override")
                    .Where(e => string.Equals(
                        e.Attribute("ContentType")?.Value, WorksheetContentType,
                        StringComparison.OrdinalIgnoreCase))
                    .Select(e => (e.Attribute("PartName")?.Value ?? "").TrimStart('/'))
                    .Where(p => !string.IsNullOrEmpty(p))
                    .ToList();
            }

            // Fallback: scan for xl/worksheets/*.xml if Content_Types didn't help
            if (worksheetPaths.Count == 0)
            {
                worksheetPaths = zip.Entries
                    .Where(e => e.FullName.StartsWith("xl/worksheets/", StringComparison.OrdinalIgnoreCase)
                             && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(e => e.FullName)
                    .Select(e => e.FullName)
                    .ToList();
            }

            if (worksheetPaths.Count == 0)
            {
                var allEntries = string.Join(", ", zip.Entries.Take(10).Select(e => e.FullName));
                throw new InvalidOperationException(
                    $"File không phải định dạng Excel hợp lệ (không tìm thấy worksheet). " +
                    $"Các file trong ZIP: {allEntries}");
            }

            // ── Load shared strings ───────────────────────────────────────────
            var sharedStrings = new List<string>();
            var ssEntry = zip.Entries.FirstOrDefault(e =>
                e.FullName.Replace('\\', '/').TrimStart('/')
                    .Equals("xl/sharedStrings.xml", StringComparison.OrdinalIgnoreCase));

            if (ssEntry != null)
            {
                using var ssStream = ssEntry.Open();
                var ssDoc = XDocument.Load(ssStream);
                XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                sharedStrings = ssDoc.Descendants(ns + "si")
                    .Select(si => string.Concat(
                        si.Descendants(ns + "t").Select(t => (string?)t.Value ?? "")))
                    .ToList();
            }

            // ── Read first worksheet ──────────────────────────────────────────
            // Build a normalized lookup: key = lowercase forward-slash path, value = entry
            var entryByNormPath = zip.Entries.ToDictionary(
                e => e.FullName.Replace('\\', '/').TrimStart('/').ToLowerInvariant(),
                e => e,
                StringComparer.OrdinalIgnoreCase);

            ZipArchiveEntry? sheetEntry = null;

            // Strategy 1: match by paths found in [Content_Types].xml
            foreach (var path in worksheetPaths)
            {
                var normalized = path.Replace('\\', '/').TrimStart('/').ToLowerInvariant();
                if (entryByNormPath.TryGetValue(normalized, out sheetEntry))
                    break;
            }

            // Strategy 2: broad scan — any XML under a "worksheets" folder
            if (sheetEntry == null)
            {
                sheetEntry = zip.Entries
                    .Where(e => e.FullName.Replace('\\', '/').Contains("worksheets/",
                                StringComparison.OrdinalIgnoreCase)
                             && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(e => e.FullName)
                    .FirstOrDefault();
            }

            if (sheetEntry == null)
            {
                var allEntries = string.Join(", ", zip.Entries.Select(e => e.FullName));
                throw new InvalidOperationException(
                    $"Không tìm thấy worksheet trong file. " +
                    $"Tất cả entries: {allEntries}");
            }


            using var wsStream = sheetEntry.Open();
            var wsDoc = XDocument.Load(wsStream);
            XNamespace wsNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

            var result = new List<WorksheetRow>();
            foreach (var rowEl in wsDoc.Descendants(wsNs + "row"))
            {
                var rowIdxAttr = rowEl.Attribute("r")?.Value;
                var rowIdx = rowIdxAttr != null && int.TryParse(rowIdxAttr, out var ri) ? ri : 0;
                var cells = new Dictionary<int, string>();

                foreach (var cellEl in rowEl.Elements(wsNs + "c"))
                {
                    var colIdx = GetColumnIndex(cellEl.Attribute("r")?.Value);
                    if (colIdx <= 0) continue;

                    var cellType = cellEl.Attribute("t")?.Value;
                    string cellValue;

                    if (cellType == "s" &&
                        int.TryParse(cellEl.Element(wsNs + "v")?.Value, out var ssIdx) &&
                        ssIdx >= 0 && ssIdx < sharedStrings.Count)
                    {
                        cellValue = sharedStrings[ssIdx];
                    }
                    else if (cellType == "inlineStr")
                    {
                        cellValue = string.Concat(
                            cellEl.Descendants(wsNs + "t").Select(t => (string?)t.Value ?? ""));
                    }
                    else
                    {
                        cellValue = cellEl.Element(wsNs + "v")?.Value ?? "";
                    }

                    cellValue = cellValue.Trim();
                    if (!string.IsNullOrWhiteSpace(cellValue))
                        cells[colIdx] = cellValue;
                }

                if (cells.Count > 0)
                    result.Add(new WorksheetRow(rowIdx, cells));
            }

            return result;
        }


        private static List<WorksheetRow> ReadTextWorksheetRows(byte[] bytes)
        {
            var text = DecodeText(bytes);
            if (string.IsNullOrWhiteSpace(text))
                return new List<WorksheetRow>();

            if (text.Contains("<table", StringComparison.OrdinalIgnoreCase) ||
                text.Contains("<tr", StringComparison.OrdinalIgnoreCase))
            {
                return ReadHtmlTableRows(text);
            }

            var lines = text.Replace("\r\n", "\n").Replace('\r', '\n')
                .Split('\n')
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToList();
            if (lines.Count == 0)
                return new List<WorksheetRow>();

            var delimiter = DetectDelimiter(lines[0]);
            return lines.Select((line, index) =>
            {
                var cells = SplitDelimitedLine(line, delimiter)
                    .Select((value, cellIndex) => new { Column = cellIndex + 1, Value = value.Trim() })
                    .Where(x => !string.IsNullOrWhiteSpace(x.Value))
                    .ToDictionary(x => x.Column, x => x.Value);
                return new WorksheetRow(index + 1, cells);
            }).Where(row => row.Cells.Count > 0).ToList();
        }

        private static string DecodeText(byte[] bytes)
        {
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
                return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
            return Encoding.UTF8.GetString(bytes);
        }

        private static List<WorksheetRow> ReadHtmlTableRows(string html)
        {
            var result = new List<WorksheetRow>();
            var rowMatches = Regex.Matches(html, "<tr[^>]*>(.*?)</tr>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            var rowNumber = 1;
            foreach (Match rowMatch in rowMatches)
            {
                var cells = new Dictionary<int, string>();
                var cellMatches = Regex.Matches(rowMatch.Groups[1].Value, "<t[dh][^>]*>(.*?)</t[dh]>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                var column = 1;
                foreach (Match cellMatch in cellMatches)
                {
                    var value = Regex.Replace(cellMatch.Groups[1].Value, "<[^>]+>", string.Empty);
                    value = WebUtility.HtmlDecode(value).Trim();
                    if (!string.IsNullOrWhiteSpace(value))
                        cells[column] = value;
                    column++;
                }
                if (cells.Count > 0)
                    result.Add(new WorksheetRow(rowNumber, cells));
                rowNumber++;
            }
            return result;
        }

        private static char DetectDelimiter(string headerLine)
        {
            var candidates = new[] { '\t', ';', ',' };
            return candidates
                .OrderByDescending(c => headerLine.Count(ch => ch == c))
                .First();
        }

        private static List<string> SplitDelimitedLine(string line, char delimiter)
        {
            var values = new List<string>();
            var current = new StringBuilder();
            var inQuotes = false;
            for (var i = 0; i < line.Length; i++)
            {
                var ch = line[i];
                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                    continue;
                }

                if (ch == delimiter && !inQuotes)
                {
                    values.Add(current.ToString());
                    current.Clear();
                    continue;
                }

                current.Append(ch);
            }
            values.Add(current.ToString());
            return values;
        }

        private static int GetColumnIndex(string? cellReference)
        {
            if (string.IsNullOrWhiteSpace(cellReference)) return 0;
            var column = 0;
            foreach (var ch in cellReference.TakeWhile(char.IsLetter))
            {
                column *= 26;
                column += char.ToUpperInvariant(ch) - 'A' + 1;
            }
            return column;
        }

        private static string GetCellValue(Cell cell, SharedStringTable? sharedStrings)
        {
            if (cell.DataType?.Value == CellValues.SharedString &&
                int.TryParse(cell.CellValue?.Text, out var sharedIndex))
            {
                return sharedStrings?.ElementAtOrDefault(sharedIndex)?.InnerText ?? string.Empty;
            }

            if (cell.DataType?.Value == CellValues.InlineString)
                return cell.InlineString?.Text?.Text ?? cell.InnerText ?? string.Empty;

            return cell.CellValue?.Text ?? cell.InnerText ?? string.Empty;
        }

        private static int? FindColumn(Dictionary<int, string> header, params string[] names)
        {
            var normalized = names.Select(NormalizeHeader).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var cell in header)
            {
                if (normalized.Contains(NormalizeHeader(cell.Value)))
                    return cell.Key;
            }
            return null;
        }

        private static string NormalizeHeader(string value)
            => new string((value ?? string.Empty).Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

        private static string ReadIdentifier(Dictionary<int, string> row, int? emailColumn, int? idColumn)
        {
            var email = emailColumn.HasValue && row.TryGetValue(emailColumn.Value, out var emailValue)
                ? emailValue.Trim()
                : string.Empty;
            if (!string.IsNullOrWhiteSpace(email)) return email;
            var id = idColumn.HasValue && row.TryGetValue(idColumn.Value, out var idValue)
                ? idValue.Trim()
                : string.Empty;
            if (!string.IsNullOrWhiteSpace(id)) return id;
            return row.TryGetValue(1, out var firstCell) ? firstCell.Trim() : string.Empty;
        }

        private async Task<Student?> FindExistingStudentAsync(string identifier)
        {
            var q = _ctx.Students.Include(s => s.User).ThenInclude(u => u.UserRoles).AsQueryable();
            if (Guid.TryParse(identifier, out var id))
                return await q.FirstOrDefaultAsync(s => s.Id == id && s.User.UserRoles.Any(r => r.RoleName == "STUDENT"));

            return await q.FirstOrDefaultAsync(s =>
                (s.User.Email == identifier || s.StudentCode == identifier) &&
                s.User.UserRoles.Any(r => r.RoleName == "STUDENT"));
        }

        private static void AddImportItem(ClassStudentImportResponse result, ClassStudentImportItemResponse item)
        {
            result.Items.Add(item);
            result.TotalRowsProcessed++;
            if (item.Success) result.SuccessCount++;
            else result.FailureCount++;
        }

        private void AddClassNotification(Guid userId, ClassCourse classCourse)
        {
            _ctx.Notifications.Add(new Notification
            {
                UserId = userId,
                Title = "Bạn đã được thêm vào lớp",
                Message = $"Bạn đã được thêm vào lớp {classCourse.ClassName}.",
                Link = $"/class/detail/{classCourse.Id}",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }
    }
}
