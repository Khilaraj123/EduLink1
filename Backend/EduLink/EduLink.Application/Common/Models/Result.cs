namespace EduLink.Application.Common.Models
{
    public class Result
    {
            public bool Succeeded { get; protected set; }
            public List<Error> Errors { get; protected set; } = [];
            protected Result(bool succeeded, IEnumerable<Error>? errors = null)
            {
                Succeeded = succeeded;

                if(errors is not null)
                {
                    Errors = errors.ToList();
                }
            }

        public static Result Success()
        {
            return new Result(true);
        }

        public static Result Failure(params Error[] errors)
        {
            return new Result(false, errors);
        }

        public static Result Failure(IEnumerable<Error> errors)
        {
            return new Result(false, errors);
        }
    }


    public class Result<T> : Result
    {
        public T? Data { get; private set; }

        private Result(
            bool succeeded,
            T? data,
            IEnumerable<Error>? errors = null) : base(succeeded, errors)
        {
            Data = data;
        }

        public static Result<T> Success(T data)
        {
            return new Result<T>(true, data);
        }

        public static new Result<T> Failure(params Error[] errors)
        {
            return new Result<T>(false, default, errors);
        }

        public static new Result<T> Failure(IEnumerable<Error> errors)
        {
            return new Result<T>(false, default, errors);
        }
    }
}
