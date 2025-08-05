using System;
using System.Net;

namespace ApiHelper
{
    public static class ApiHelper
    {
        public static ApiResponse Get(string url)
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    string jsonResponse = client.DownloadString(url);
                    return JsonHelper.Deserialize<ApiResponse>(jsonResponse);
                }
            }
            catch (Exception e)
            {
                return new ApiResponse(
                    HttpStatusCode.InternalServerError,
                    "something went wrong",
                    e.Message
                );
            }
        }

        public static ApiResponse Post(string url, object payload)
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Headers.Add("Content-Type", "application/json");
                    
                    string jsonPayload = JsonHelper.Serialize(payload);
                    string jsonResponse = client.UploadString(url, jsonPayload);
                    
                    return JsonHelper.Deserialize<ApiResponse>(jsonResponse);
                }
            }
            catch (Exception e)
            {
                return new ApiResponse(
                    HttpStatusCode.InternalServerError,
                    "something went wrong",
                    e.Message
                );
            }
            
        }
        
    }
}