using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Jam.Editor.Setup
{
    /// <summary>
    /// Kökteki CREDITS.md'yi TMP rich text jenerik metnine çevirir: Assets/_Project/Data/Credits/credits_roll.txt.
    /// "## Başlık" → bölüm; tablo satırı → ilk sütun kalın, diğerleri " · " ile; URL'ler küçük ayrı satırda.
    /// "Projede nerede" ve "Eklenme tarihi" sütunları jeneriğe girmez. B-07 CreditsRoll bu TextAsset'i okur.
    /// </summary>
    internal static class SetupCreditsRoll
    {
        public const string OutputPath = JamSetupPaths.Root + "/Data/Credits/credits_roll.txt";
        private static readonly string[] SkippedColumns = { "Projede nerede", "Eklenme tarihi" };
        private const string SectionFormat = "<size=130%><b>{0}</b></size>";
        private const string UrlFormat = "<size=70%>{0}</size>";

        [MenuItem(JamSetupUtil.MenuRoot + "8 - Jenerik Metnini Üret (CREDITS.md)", priority = 108)]
        public static void Run()
        {
            string sourcePath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "CREDITS.md");
            if (!File.Exists(sourcePath))
            {
                JamSetupUtil.Error($"CREDITS.md bulunamadı: {sourcePath}");
                return;
            }

            string roll = Convert(File.ReadAllLines(sourcePath, Encoding.UTF8));
            JamSetupUtil.EnsureFolder(Path.GetDirectoryName(OutputPath)?.Replace('\\', '/'));
            File.WriteAllText(OutputPath, roll, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(OutputPath);
            JamSetupUtil.Log($"Jenerik metni üretildi: {OutputPath}");
        }

        public static string Convert(IEnumerable<string> lines)
        {
            var sb = new StringBuilder();
            string[] header = null;
            string pendingTitle = null; // boş tablolu bölüm jeneriğe girmesin
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line.StartsWith("## "))
                {
                    pendingTitle = Clean(line.Substring(3));
                    header = null;
                    continue;
                }
                if (!line.StartsWith("|")) continue;

                string[] cells = SplitRow(line);
                if (header == null) { header = cells; continue; }
                if (cells.All(c => c.Trim('-', ':').Length == 0)) continue; // |---|---| ayırıcı satırı
                if (pendingTitle != null)
                {
                    if (sb.Length > 0) sb.AppendLine();
                    sb.AppendLine(string.Format(SectionFormat, pendingTitle));
                    pendingTitle = null;
                }
                AppendRow(sb, header, cells);
            }
            return sb.ToString();
        }

        private static void AppendRow(StringBuilder sb, string[] header, string[] cells)
        {
            var parts = new List<string>();
            var urls = new List<string>();
            for (int i = 0; i < cells.Length && i < header.Length; i++)
            {
                if (SkippedColumns.Contains(header[i]) || cells[i].Length == 0) continue;
                if (cells[i].StartsWith("http", StringComparison.OrdinalIgnoreCase)) urls.Add(cells[i]);
                else parts.Add(cells[i]);
            }
            if (parts.Count == 0) return;

            sb.Append("<b>").Append(parts[0]).Append("</b>");
            if (parts.Count > 1) sb.Append(" — ").Append(string.Join(" · ", parts.Skip(1)));
            sb.AppendLine();
            foreach (string url in urls) sb.AppendLine(string.Format(UrlFormat, url));
        }

        private static string[] SplitRow(string line)
        {
            return line.Trim('|').Split('|').Select(c => Clean(c.Trim())).ToArray();
        }

        private static string Clean(string text)
        {
            return text.Replace("`", string.Empty).Replace("**", string.Empty);
        }
    }
}
