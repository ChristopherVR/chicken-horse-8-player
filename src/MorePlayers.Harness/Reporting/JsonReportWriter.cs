using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace MorePlayers.Harness.Reporting
{
    /// <summary>
    /// Writes a report as JSON. The game has no JSON library that can do it: Unity's JsonUtility
    /// silently leaves out lists of classes that come from plugins.
    /// </summary>
    internal sealed class JsonReportWriter : IReportWriter
    {
        private const string FileName = "report.json";
        private const string ItemSeparator = ",\n";

        private readonly string folder;

        public JsonReportWriter(string folder) => this.folder = folder;

        public void Write(Report report) => File.WriteAllText(Path.Combine(folder, FileName), ToJson(report));

        private static string ToJson(object value)
        {
            switch (value)
            {
                case null: return "null";
                case string text: return Quote(text);
                case bool flag: return flag ? "true" : "false";
                case IFormattable number: return number.ToString(null, CultureInfo.InvariantCulture);
                case IEnumerable items: return $"[{string.Join(ItemSeparator, items.Cast<object>().Select(ToJson))}]";
                default: return $"{{{string.Join(ItemSeparator, value.GetType().GetProperties().Select(p => $"{Quote(p.Name)}: {ToJson(p.GetValue(value))}"))}}}";
            }
        }

        private static string Quote(string text)
        {
            var json = new StringBuilder("\"");
            foreach (var c in text)
            {
                if (c == '"' || c == '\\')
                {
                    json.Append('\\').Append(c);
                }
                else if (char.IsControl(c))
                {
                    json.Append($"\\u{(int)c:x4}");
                }
                else
                {
                    json.Append(c);
                }
            }

            return json.Append('"').ToString();
        }
    }
}
