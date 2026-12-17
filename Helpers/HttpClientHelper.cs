using System.Net.Http;
using System.Text;

namespace netcore6Project.HelperClass
{
    public static class HttpHeader
    {
        public enum Headers {Token ,Appid };
    }

     public class HttpClientHelper
    {
        public enum RequestType { Get, Post, Put, Delete }

        public string Request(string url, string Appid, int UserId, string Token, string body, RequestType requestType)
        {
            if (string.IsNullOrEmpty(body))
                body = "";

            string response_json = "";
            HttpClient client = new HttpClient();

            if (Appid != null)
            {
                client.DefaultRequestHeaders.Add("AppName", AuthAPI.APPNAME);
                client.DefaultRequestHeaders.Add("Token", Token);
                client.DefaultRequestHeaders.Add("AppId", Appid);
                client.DefaultRequestHeaders.Add("UserId", UserId.ToString());
            }

            
            using (HttpContent content = new StringContent(body, Encoding.UTF8, "application/json"))
            {
                if (requestType == RequestType.Post)
                {
                    using (HttpResponseMessage response = client.PostAsync(url, content).Result)
                    {
                        response_json = response.Content.ReadAsStringAsync().Result;
                    }
                }
                else if (requestType == RequestType.Put)
                {
                    using (HttpResponseMessage response = client.PutAsync(url, content).Result)
                    {
                        response_json = response.Content.ReadAsStringAsync().Result;
                    }
                }
                else if (requestType == RequestType.Delete)
                {
                    using (HttpResponseMessage response = client.DeleteAsync(url).Result)
                    {
                        response_json = response.Content.ReadAsStringAsync().Result;
                    }
                }
                else if (requestType == RequestType.Get)
                {
                    using (HttpResponseMessage response = client.GetAsync(url).Result)
                    {
                        response_json = response.Content.ReadAsStringAsync().Result;
                    }
                }
            }

            return response_json;
        }

      
    }

}


