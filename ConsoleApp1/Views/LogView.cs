using LogApp.Enums;
using LogApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogApp.Views
{
    internal class LogView
    {
        public LogView()
        {
        }

        public void DisplayLogs(List<LogModel> logs)
        {
            if (logs == null)
            {
                return;
            }

            logs = logs.OrderByDescending(log => log.LogDate).ToList();

            foreach (LogModel log in logs)
            {
                switch (log.LogType)
                {
                    case LogTypeEnum.Error:
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                    case LogTypeEnum.Info:
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    case LogTypeEnum.Debug:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    default:
                        break;
                }
                Console.WriteLine($"<{log.LogType}> Log date: {log.LogDate}. Message: {log.Message}");
                Console.ResetColor();
            }
        }

        public LogModel Readlog()
        {
            Console.WriteLine("Enter a log type (Error/Info/Debug), case-sensitive:");
            string logTypeInput = Console.ReadLine() ?? "";

            // Convert the string input of log type to an Enu
            LogTypeEnum logType = (LogTypeEnum)Enum.Parse(typeof(LogTypeEnum), logTypeInput);

            Console.WriteLine("Enter a log message:");
            string message = Console.ReadLine() ?? "";
            LogModel log = new LogModel(message, DateTime.Now, logType);
            return log;
        }
    }
}
