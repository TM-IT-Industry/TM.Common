
using TM.Common.Utils;

namespace TM.Common.EntityFrameworkCore.Models.Dtos
{
    public record ResponseDto
    {
        public object? Result { get; set; } = null;
        public bool IsSuccess { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public string SessionId { get; set; } = Security.GenerateExtendedGuid(string.Empty, 2);
        public string Code { get; set; }
    }

    public record ResponseDto<T> : ResponseDto
    {
        public new T? Result
        {
            get => (T?)base.Result;
            set => base.Result = value;
        }

        public static ResponseDto Nothing()
        {
            return new()
            {
                Result = default(T),
                IsSuccess = false,
                Message = string.Empty,
                Code = "204"
            };
        }

        public static ResponseDto Bad(string message)
        {
            return new() 
            {
                Result = default(T),
                IsSuccess = false,
                Message = message,
                Code = "400"
            };
        }

        public static ResponseDto<T> Error(string message)
        {
            return new()
            {
                Result = default(T),
                IsSuccess = true,
                Message = message,
                Code = "500"
            };
        }

        public static ResponseDto Ok(string message, T data)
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
