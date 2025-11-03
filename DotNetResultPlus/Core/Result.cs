using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetResultPlus.Core
{

    /// <summary>
    /// Represents a result of an operation.
    /// </summary>
    public class Result
    {

        public bool IsSuccess { get; private set; }
        public string Error { get; private set; }
        
        public bool IsFailure
        {
            get { return !IsSuccess; }
        }

        protected Result(bool isSuccess, string error)
        {
            if (isSuccess && !string.IsNullOrEmpty(error))
                throw new InvalidOperationException("Successful result cannot have an error message.");

            if (!isSuccess && string.IsNullOrEmpty(error))
                throw new InvalidOperationException("Failed result must have an error message.");

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success()
        {
            return new Result(true, string.Empty);
        }

        public static Result Failure(string error)
        {
            return new Result(false, error);
        }

        public static Result<T> Success<T>(T value)
        {
            return new Result<T>(value, true, string.Empty);
        }

        public static Result<T> Failure<T>(string error)
        {
            return new Result<T>(default(T), false, error);
        }
    }
}
