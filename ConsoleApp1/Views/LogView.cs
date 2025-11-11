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

        public void DisplayLog(LogModel log)
        {
            if (log == null)
            {
                return;
            }
            Console.WriteLine($"Log date: {log.LogDate}. Message: {log.Message}");
        }

        public LogModel Readlog()
        {
            Console.WriteLine("Enter a log message:");
            string message = Console.ReadLine() ?? "";
            LogModel log = new(message, DateTime.Now);
            return log;
        }
    }
}
