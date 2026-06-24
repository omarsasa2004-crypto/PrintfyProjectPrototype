namespace ElRehabPrinting.API.DTOs.Common
{
    public class ApiResponse<T>
    {
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public bool Succeeded { get; set; }

        public static ApiResponse<T> Success(
            T data,
            string message = "")
        {
            return new ApiResponse<T>
            {
                Succeeded = true,
                Message = message,
                Data = data
            };
        }
    }
}