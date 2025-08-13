namespace EatMapBackend.Dtos
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public T Data { get; set; } = default!;
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }

        public static Result<T> Success(T data, string message = "Success", int statusCode = 200)
        {
            return new Result<T> { IsSuccess = true, Data = data, Message = message, StatusCode = statusCode };
        }

        public static Result<T> Fail(string message, int statusCode = 400)
        {
            return new Result<T> { IsSuccess = false, Data = default!, Message = message, StatusCode = statusCode };
        }
    }

    public class Result
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }

        public static Result Success(string message = "Success", int statusCode = 200)
        {
            return new Result { IsSuccess = true, Message = message, StatusCode = statusCode };
        }

        public static Result Fail(string message, int statusCode = 400)
        {
            return new Result { IsSuccess = false, Message = message, StatusCode = statusCode };
        }
    }
}