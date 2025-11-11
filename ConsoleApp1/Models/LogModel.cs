using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogApp.Models
{
    internal class LogModel
    {

        public string Message { get; set; }

        public DateTime LogDate { get; set; }

        public LogModel(string message, DateTime logDate)
        {
            Message = message;
            LogDate = logDate;
        }

    }
}
