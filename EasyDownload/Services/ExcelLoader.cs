using ClosedXML.Excel;
using EasyDownload.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EasyDownload.Services
{
    public static class ExcelLoader
    {
        public static List<DownloadRow> Load(string excelPath)
        {
            var rows = new List<DownloadRow>();

            using var wb = new XLWorkbook(excelPath);
            var ws = wb.Worksheets.First();

            var lastRow = ws.LastRowUsed()?.RowNumber() ?? 0;
            if (lastRow == 0)
                return rows;

            for (int r = 1; r <= lastRow; r++)
            {
                var name = ws.Cell(r, 1).GetString()?.Trim();
                var url = ws.Cell(r, 2).GetString()?.Trim();

                if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(url))
                    continue;

                if (r == 1 && LooksLikeHeaderRow(name, url))
                    continue;

                rows.Add(new DownloadRow
                {
                    FileName = name ?? "",
                    Url = url ?? "",
                    Status = "Pending"
                });
            }

            return rows;
        }

        private static bool LooksLikeHeaderRow(string a, string b)
        {
            var aa = (a ?? "").ToLowerInvariant();
            var bb = (b ?? "").ToLowerInvariant();
            return aa.Contains("file") && (bb.Contains("url") || bb.Contains("link"));
        }
    }
}
