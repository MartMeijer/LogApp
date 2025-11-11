using LogApp.Models;
using LogApp.Reposotories;
using LogApp.Views;
using System;

namespace LogApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Program program = new Program();
            program.Start();
        }

        void Start()
        {
            LogRepository repo = new LogRepository();
            LogView view = new LogView();

            bool continueLoop = true;

            while (continueLoop)
            {
                LogModel log = view.Readlog();
                repo.SaveLog(log);

                List<LogModel> logs = repo.LoadLogs();
                view.DisplayLogs(logs);

                Console.WriteLine("Log saved. Do you want to add another log? (y/n):");
                string continueInput = Console.ReadLine() ?? "y";
                if (continueInput.ToLower() == "n")
                {
                    continueLoop = false;
                }
            }
        }
    }
}

