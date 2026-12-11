
using TM.Common.Utils;

namespace TM.Common.EntityFrameworkCore.Models.Dtos
{
    public record ResponseDto<T>
    {
        public T? Result { get; set; } = default;
        public bool IsSuccess { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public string SessionId { get; set; } = Security.GenerateExtendedGuid(string.Empty, 2);
        public string Code { get; set; }

        public static ResponseDto<T> Nothing()
        {
            return new()
            {
                IsSuccess = false,
                Message = string.Empty,
                Code = "204"
            };
        }

        public static ResponseDto<T> Bad(string message)
        {
            return new() 
            {
                IsSuccess = false,
                Message = message,
                Code = "400"
            };
        }

        public static ResponseDto<T> Error(string message)
        {
            return new()
            {
                IsSuccess = true,
                Message = message,
                Code = "500"
            };
        }

        public static ResponseDto<T> Ok(string message, T data)
        {
            return new()
            {
                Result = data,
                IsSuccess = true,
                Message = message,
                Code = "200"
            };
        }
    }

}
