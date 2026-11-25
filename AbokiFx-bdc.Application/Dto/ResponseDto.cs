namespace AbokiFx_bdc.Application.Dto
{
    public class ResponseDto<T>
    {
        public int Code { get; set; } = 200;
        public bool IsSuccess { get; set; } = true;
        public string Message { get; set; } = "Operation successful";
        public T Data { get; set; }


        public static ResponseDto<T> Success(T data, string message = "Operation successful", int code = 200)
        {
            return new ResponseDto<T>
            {
                Data = data,
                Message = message,
                Code = code,
                IsSuccess = true
            };
        }


        public static ResponseDto<T> Fail(string message, int code = 400)
        {
            return new ResponseDto<T>
            {
                Data = default,
                Message = message,
                Code = code,
                IsSuccess = false
            };
        }
    }
}
