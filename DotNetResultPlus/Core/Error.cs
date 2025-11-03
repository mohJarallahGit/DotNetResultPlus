using DotNetResultPlus.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetResultPlus.Core
{   
    
    /// <summary>
    /// Represents an error with a code, message, and severity level.
    /// </summary>
   public class Error
    {


        public string Code { get; private set; }
        public string Message { get; private set; }
        public ErrorLevel Level { get; private set; }

        public Error(string code, string message, ErrorLevel level)
        {
            Code = code;
            Message = message;
            Level = level;
        }

        public override string ToString()
        {
            return "[" + Level + "] " + Code + ": " + Message;
        }

        public static Error None
        {
            get { return new Error("", "", ErrorLevel.Info); }
        }
    }
}
