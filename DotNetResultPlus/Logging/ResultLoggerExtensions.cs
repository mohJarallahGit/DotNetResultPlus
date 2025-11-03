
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

namespace DotNetResultPlus.Logging
{

    /// <summary>
    /// Adds logging capabilities directly to the Result type.
    /// </summary>
    public static class ResultLoggerExtensions
    {
        public static Result Log(this Result result, ResultLogger logger)
        {
            if (logger != null)
                logger.LogResult(result);
            return result;
        }

        public static Result<T> Log<T>(this Result<T> result, ResultLogger logger)
        {
            if (logger != null)
                logger.LogResult(result);
            return result;
        }
    }
}
