using System.IO.Compression;
using System.Xml.Linq;

namespace Fapanese.Helpers
{
    /// <summary>
    /// Lightweight xlsx reader that returns each data row as a List&lt;string&gt;.
    /// - Row 0 in the file is treated as the header and is skipped.
    /// - Returns null if the stream cannot be parsed as a valid xlsx.
    /// - Uses ZipArchive + XDocument (no third-party library required).
    /// </summary>
    public static class ExcelHelper
    {
        /// <summary>
        /// Parses an xlsx stream and returns a list of data rows (header row skipped).
        /// Each row is a list of cell values indexed 0-based (column A = index 0).
        /// Returns null on parse failure.
        /// </summary>
        public static List<List<string>>? ParseSheetRows(Stream stream)
        {
            try
            {
                // Copy to MemoryStream so ZipArchive can seek
                using var ms = new MemoryStream();
                stream.CopyTo(ms);
                ms.Position = 0;

                using var zip = new ZipArchive(ms, ZipArchiveMode.Read, leaveOpen: false);

                // ── Shared strings ────────────────────────────────────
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
                        .Select(si => string.Concat(si.Descendants(ns + "t").Select(t => t.Value ?? "")))
                        .ToList();
                }

                // ── Find first worksheet ──────────────────────────────
                // Try Content_Types.xml first
                const string WsContentType =
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml";
                var worksheetPaths = new List<string>();

                var ctEntry = zip.Entries.FirstOrDefault(e =>
                    e.FullName.Equals("[Content_Types].xml", StringComparison.OrdinalIgnoreCase));
                if (ctEntry != null)
                {
                    using var ctStream = ctEntry.Open();
                    var ctDoc = XDocument.Load(ctStream);
                    XNamespace ctNs = "http://schemas.openxmlformats.org/package/2006/content-types";
                    worksheetPaths = ctDoc.Descendants(ctNs + "Override")
                        .Where(e => string.Equals(e.Attribute("ContentType")?.Value, WsContentType,
                                                  StringComparison.OrdinalIgnoreCase))
                        .Select(e => (e.Attribute("PartName")?.Value ?? "").TrimStart('/'))
                        .Where(p => !string.IsNullOrEmpty(p))
                        .ToList();
                }

                // Fallback: scan entries
                if (worksheetPaths.Count == 0)
                {
                    worksheetPaths = zip.Entries
                        .Where(e => e.FullName.Replace('\\', '/').Contains("worksheets/",
                                        StringComparison.OrdinalIgnoreCase)
                                    && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                        .OrderBy(e => e.FullName)
                        .Select(e => e.FullName)
                        .ToList();
                }

                if (worksheetPaths.Count == 0) return null;

                var entryLookup = zip.Entries.ToDictionary(
                    e => e.FullName.Replace('\\', '/').TrimStart('/').ToLowerInvariant(),
                    e => e,
                    StringComparer.OrdinalIgnoreCase);

                ZipArchiveEntry? sheetEntry = null;
                foreach (var path in worksheetPaths)
                {
                    var key = path.Replace('\\', '/').TrimStart('/').ToLowerInvariant();
                    if (entryLookup.TryGetValue(key, out sheetEntry)) break;
                }
                sheetEntry ??= zip.Entries
                    .Where(e => e.FullName.Replace('\\', '/').Contains("worksheets/",
                                    StringComparison.OrdinalIgnoreCase)
                                && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(e => e.FullName)
                    .FirstOrDefault();

                if (sheetEntry == null) return null;

                // ── Parse worksheet rows ──────────────────────────────
                using var wsStream = sheetEntry.Open();
                var wsDoc = XDocument.Load(wsStream);
                XNamespace wsNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

                var result = new List<List<string>>();

                foreach (var rowEl in wsDoc.Descendants(wsNs + "row"))
                {
                    var rowIdxAttr = rowEl.Attribute("r")?.Value;
                    if (int.TryParse(rowIdxAttr, out var rowIdx) && rowIdx <= 1)
                        continue; // Skip header row (row 1)

                    // Find max column index in this row
                    var cellEls = rowEl.Elements(wsNs + "c").ToList();
                    if (!cellEls.Any()) continue;

                    var cells = new Dictionary<int, string>();
                    foreach (var cellEl in cellEls)
                    {
                        var colIdx = GetColIndex(cellEl.Attribute("r")?.Value);
                        if (colIdx < 0) continue;

                        var cellType  = cellEl.Attribute("t")?.Value;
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
                                cellEl.Descendants(wsNs + "t").Select(t => t.Value ?? ""));
                        }
                        else
                        {
                            cellValue = cellEl.Element(wsNs + "v")?.Value ?? "";
                        }

                        cellValue = cellValue.Trim();
                        if (!string.IsNullOrWhiteSpace(cellValue))
                            cells[colIdx] = cellValue;
                    }

                    if (!cells.Any()) continue;

                    // Convert to ordered list (0-based)
                    int maxCol = cells.Keys.Max();
                    var row = Enumerable.Range(0, maxCol + 1)
                        .Select(i => cells.TryGetValue(i, out var v) ? v : "")
                        .ToList();
                    result.Add(row);
                }

                return result;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Returns 0-based column index from a cell reference like "A1", "BC3".</summary>
        private static int GetColIndex(string? cellRef)
        {
            if (string.IsNullOrEmpty(cellRef)) return -1;
            int col = 0;
            foreach (var ch in cellRef)
            {
                if (!char.IsLetter(ch)) break;
                col = col * 26 + (char.ToUpperInvariant(ch) - 'A' + 1);
            }
            return col - 1; // 0-based
        }
    }
}
