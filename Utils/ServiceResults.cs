namespace ConfidentVotesAPI.Services
{
        public enum CrudResult
    {
        Success,
        Conflict,
        Bad,
        NotAllowed,
        NotFound,
        InternalError
    }
    public record ServiceResult(CrudResult Code, Dictionary<string, string[]>? Errors = null)
    {
        public bool IsSuccess =>  Code == CrudResult.Success;
        public static ServiceResult Ok( ) => new(CrudResult.Success);
        public static ServiceResult Fail(CrudResult code, Dictionary<string, string[]> errors) => new(code, errors);
    }

    public record ServiceResult<T>(CrudResult Code, T? Data = default, Dictionary<string, string[]>? Errors = null)
    {
        public bool IsSuccess => Code == CrudResult.Success;
        public static ServiceResult<T> Ok(T data) => new(CrudResult.Success, data);
        public static ServiceResult<T> Fail(CrudResult code, Dictionary<string, string[]> errors) => new(code, Errors: errors);
    }


}