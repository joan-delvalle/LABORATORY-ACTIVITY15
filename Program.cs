using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY15
{
    internal class Program
    {
        class LogEntry
        {
            public string Severity { get; set; }
            public string Code { get; set; }

            public static LogEntry Parse(string line)
            {
                string upperLine = line.ToUpper();

                if (upperLine.Contains("ERROR:") || upperLine.Contains("WARN:"))
                {
                    string severity = "";
                    string code = "";

                    if (upperLine.Contains("ERROR:"))
                    {
                        severity = "ERROR";
                        code = ExtractCode(line, "ERROR:");
                    }
                    else if (upperLine.Contains("WARN:"))
                    {
                        severity = "WARN";
                        code = ExtractCode(line, "WARN:");
                    }

                    if (!string.IsNullOrWhiteSpace(code))
                    {
                        return new LogEntry { Severity = severity, Code = code };
                    }
                }

                return null;
            }

            private static string ExtractCode(string line, string prefix)
            {
                int index = line.ToUpper().IndexOf(prefix);
                if (index >= 0)
                {
                    string after = line.Substring(index + prefix.Length).Trim();
                    int spaceIndex = after.IndexOf(' ');
                    if (spaceIndex >= 0)
                        after = after.Substring(0, spaceIndex);
                    return after;
                }
                return "";
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine(" Log Analyzer: Error Frequency ");

            Console.Write("Enter number of log lines: ");
            int n = Convert.ToInt32(Console.ReadLine());

            List<LogEntry> entries = new List<LogEntry>();

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Log line #{i + 1}: ");
                string line = Console.ReadLine();
                var entry = LogEntry.Parse(line);
                if (entry != null)
                {
                    entries.Add(entry);
                }
            }

            Console.Write("\nEnter top K codes to display: ");
            int k = Convert.ToInt32(Console.ReadLine());

            Dictionary<string, int> codeCounts = new Dictionary<string, int>();

            foreach (var e in entries)
            {
                if (!codeCounts.ContainsKey(e.Code))
                    codeCounts[e.Code] = 0;
                codeCounts[e.Code]++;
            }

            int totalCodes = entries.Count;

            var sorted = codeCounts.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(k);

            Console.WriteLine("\n Top Codes ");
            Console.WriteLine("Code\tCount\tPercentage");
            foreach (var kv in sorted)
            {
                double percentage = (kv.Value * 100.0) / totalCodes;
                Console.WriteLine($"{kv.Key}\t{kv.Value}\t{percentage:F2}%");
            }
        }
    }
}

        
