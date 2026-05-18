namespace UserAuthCQRS.Application.Models
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
        public List<string> Errors { get; set; }
        public static ApiResponse SuccessResponse(string message, object data = null)
        {
            return new ApiResponse
            {
                Success = true,
                Message = message,
                Data = data,
                Errors = null
            };
        }
        public static ApiResponse FailureResponse(string message, List<string> errors = null)
        {
            return new ApiResponse
            {
                Success = false,
                Message = message,
                Data = null,
                Errors = errors ?? new List<string>()
            };
        }
    }
}