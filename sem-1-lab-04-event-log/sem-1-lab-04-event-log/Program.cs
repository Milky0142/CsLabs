using System.Globalization;

namespace sem_1_lab_04_event_log
{
    public class Program
    {
        static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("event_server.log");
            LogEntry[] entries = ParseLog(lines);
            Console.WriteLine(entries[0].Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            Console.WriteLine(entries[0].Level);
            Console.WriteLine(entries[0].Category);
            Console.WriteLine(entries[0].Message);

            var ServerStatus = GetServerStatus(entries);
            Console.WriteLine(ServerStatus);
        }
        public class LogEntry()
        {
            public DateTime Timestamp;
            public string Level;
            public string Category;
            public string Message;
        }
        public static LogEntry[] ParseLog(string[] lines)
        {
            LogEntry[] entries = new LogEntry[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                entries[i] = ParseLine(lines[i]);
            }
            return entries;

        }

        public static LogEntry ParseLine(string line)
        {
            string timeStr = line.Substring(0, 23);
            DateTime timestamp = DateTime.ParseExact(timeStr, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
            var entry = new LogEntry();

            int firstOpenBracket = line.IndexOf('[');
            int firstCloseBracket = line.IndexOf(']', firstOpenBracket);
            int secondOpenBracket = line.IndexOf('[', firstCloseBracket);
            int secondCloseBracket = line.IndexOf(']', secondOpenBracket);

            entry.Level = line.Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1);
            entry.Category = line.Substring(secondOpenBracket + 1, secondCloseBracket - secondOpenBracket - 1);
            entry.Message = line.Substring(secondCloseBracket + 2);
            entry.Timestamp = timestamp;

            return entry;

        }

        public static int CountByLevel(LogEntry[] entries, string level)
        {
            var cnt = 0;
            for (var i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == level)
                {
                    cnt++;
                }

            }
            return cnt;
        }

        public static List<LogEntry> FilterByLevel(LogEntry[] entries, string level)
        {
            var result = new List<LogEntry>();

            for (var i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == level)
                {
                    result.Add(entries[i]);

                }
            }
            return result;
        }

        public static List<LogEntry> FilterByCategory(LogEntry[] entries, string category)
        {
            var result = new List<LogEntry>();

            for (var i = 0; i < entries.Length; i++)
            {
                if (entries[i].Category == category)
                {
                    result.Add(entries[i]);
                }
            }
            return result;
        }

        public static List<LogEntry> FilterByDate(LogEntry[] entries, DateTime date)
        {
            var result = new List<LogEntry>();

            for (var i = 0; i < entries.Length; i++)
            {
                if (entries[i].Timestamp.Date == date.Date)
                {
                    result.Add(entries[i]);
                }
            }
            return result;
        }

        public static List<LogEntry> Search(LogEntry[] entries, string text)
        {
            var result = new List<LogEntry>();

            for (var i = 0; i < entries.Length; i++)
            {
                if (entries[i].Message.ToLower().Contains(text.ToLower()))
                {
                    result.Add(entries[i]);
                }
            }
            return result;
        }

        public static string GetServerStatus(LogEntry[] entries)
        {
            var CriticalMessage = "";

            bool Critical = false;
            bool Error = false;

            for (var i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
                {
                    if (Critical == false)
                    {
                        CriticalMessage = entries[i].Message;
                    }
                    Critical = true;
                    
                }
                if (entries[i].Level == "Error")
                {
                    Error = true;
                }
            }
            if (Critical == true)
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: " + CriticalMessage;
            }
            if (Error == true)
            {
                return "Есть ошибки: требуется проверка";
            }

               return "Сервер работает штатно";
            
        }
    }
}
