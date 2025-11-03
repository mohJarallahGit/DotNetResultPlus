
// -----------------------------------------------------------
// SmartLogger.NET
// Developed by Eng. Mohamed Ahmed Jarallah
// GitHub: https://github.com/mohJarallahGit
// -----------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DotNetResultPlus.Core;
using System.IO;

namespace DotNetResultPlus.Logging
{
    /// <summary>
    /// Provides simple logging functionality for results and errors.
    /// </summary>
    public class ResultLogger
    {
        private readonly string _filePath;
        private readonly object _lockObj = new object();

        public ResultLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void LogResult(Result result)
        {
            if (result == null)
                return;

            string line = DateTime.Now.ToString("u") + " | ";

            if (result.IsSuccess)
                line += "[SUCCESS]";
            else
                line += "[FAILURE] " + result.Error;

            WriteToFile(line);
        }

        public void LogError(Error error)
        {
            if (error == null)
                return;

            string line = DateTime.Now.ToString("u") + " | [" + error.Level + "] " + error.Code + ": " + error.Message;
            WriteToFile(line);
        }

        private void WriteToFile(string line)
        {
            lock (_lockObj)
            {
                File.AppendAllText(_filePath, line + Environment.NewLine);
            }
        }
    }
}
