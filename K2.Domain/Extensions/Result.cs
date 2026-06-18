namespace K2.Domain.Extensions
{
    public sealed class Result<T>
    {
        private Result(T? data, bool succeeded, List<string> errors)
        {
            Data = data;
            Succeeded = succeeded;
            Errors = errors;
        }

        public T? Data { get; set; }
        public bool Succeeded { get; set; }
        public List<string>? Errors { get; set; }

        public static Result<T> Success(T data)
        {
            return new Result<T>(data, true, []);
        }

        public static Result<T> Failure(params string[] errors)
        {
            return new Result<T>(default, false, errors.ToList());
        }
    }
}
