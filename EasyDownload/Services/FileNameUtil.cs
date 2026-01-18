using System.IO;

namespace EasyDownload.Services
{
    public static class FileNameUtil
    {
        public static string BuildUniquePdfPath(string folder, string rawFileName)
        {
            var safeName = SanitizeFileName(rawFileName);

            if (string.IsNullOrWhiteSpace(safeName))
                safeName = "file";

            safeName = safeName.Trim();

            if (!safeName.EndsWith(".pdf", System.StringComparison.OrdinalIgnoreCase))
                safeName += ".pdf";

            var full = Path.Combine(folder, safeName);

            if (!File.Exists(full))
                return full;

            var nameOnly = Path.GetFileNameWithoutExtension(safeName);
            var extOnly = Path.GetExtension(safeName);

            int n = 1;
            while (true)
            {
                var candidate = Path.Combine(folder, $"{nameOnly} ({n}){extOnly}");
                if (!File.Exists(candidate))
                    return candidate;
                n++;
            }
        }

        public static string SanitizeFileName(string name)
        {
            name ??= "";
            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }
    }
}
