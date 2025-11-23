namespace SchoolERP.Api.Common.Models
{
    public class ErrorResponse(string message, int statusCode, List<string>? errors = null)
    {
        public string Message { get; set; } = message;
        public int StatusCode { get; set; } = statusCode;
        public List<string>? Errors { get; set; } = errors;
    }
}
