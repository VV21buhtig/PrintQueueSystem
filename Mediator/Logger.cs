using System;
using System.Collections.Generic;

namespace PrintQueueSystem.Mediator
{
    public class Logger : Colleague
    {
        private List<string> _logs = new List<string>();

        public void WriteMessage(string message)
        {
            var logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            _logs.Add(logEntry);
            Console.WriteLine($"[Logger] {message}");
        }

        public List<string> GetLogs() => _logs;
    }
}