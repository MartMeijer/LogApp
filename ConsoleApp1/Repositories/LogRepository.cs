using LogApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogApp.Reposotories
{
    internal class LogRepository
    {
        public List<LogModel> Logs { get; set; }

        public LogRepository()
        {
            Logs = new List<LogModel>();
        }

        public void SaveLog(LogModel log)
        {
            Logs.Add(log);
        }

        public List<LogModel> LoadLogs()
        {
            return Logs;
        }
    }
}
