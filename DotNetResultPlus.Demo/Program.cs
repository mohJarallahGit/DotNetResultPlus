using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DotNetResultPlus.Core;
using DotNetResultPlus.Enums;
using DotNetResultPlus.Logging;

namespace DotNetResultPlus.Demo
{
    class Program
    {
        static void Main()
        {
            var logger = new ResultLogger("app_log.txt");

            // عملية ناجحة
            var success = Result.Success().Log(logger);

            // عملية فاشلة
            var fail = Result.Failure("Unable to connect to server.").Log(logger);

            // تسجيل خطأ مباشر
            var error = new Error("NET001", "Database not reachable", ErrorLevel.Critical);
            logger.LogError(error);

            Console.WriteLine("Logs written successfully!");
        }
    }
}
