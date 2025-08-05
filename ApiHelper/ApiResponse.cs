using System.Net;

namespace ApiHelper
{
    public class ApiResponse
    {
        private HttpStatusCode statusCode;
        private string message;
        private object jsonData;

        public ApiResponse(HttpStatusCode statusCode, string message, string jsonData)
        {
            this.statusCode = statusCode;
            this.message = message;
            this.jsonData = jsonData;
        }

        public HttpStatusCode StatusCode
        {
            get => statusCode;
            set => statusCode = value;
        }

        public string Message
        {
            get => message;
            set => message = value;
        }

        public object JsonData
        {
            get => jsonData;
            set => jsonData = value;
        }
    }
}