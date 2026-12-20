using System;
using System.IO;
using System.Diagnostics;
using System.Text;

namespace RequestAccountingSystem
{
    public static class LabLog
    {
        private static readonly object Gate = new object();
        public static void Write(string level, string message) { Record(level, "Search", message); }
        public static void Record(string level, string module, string message)
        {
            string line = DateTimeOffset.Now.ToString("o") + " | " + level + " | " + module + " | " +
                message.Replace("\r", "").Replace("\n", " <- ");
            Trace.WriteLine(line);
            try
            {
                lock (Gate)
                {
                    var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RequestAccountingLab");
                    Directory.CreateDirectory(path);
                    File.AppendAllText(Path.Combine(path, "events.log"), line + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch (IOException) { Trace.WriteLine("Log unavailable"); }
            catch (UnauthorizedAccessException) { Trace.WriteLine("Log access denied"); }
        }
    }
}
