using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace netcore6Project.HelperClass
{
    public static class SessionExtensions
    {
        public static void SetSession(this ISession session, string key, object value) 
        { 
            session.SetString(key, JsonConvert.SerializeObject(value)); 
        }

        public static T GetSession<T>(this ISession session, string key) 
        { 
            var value = session.GetString(key);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value); 
        } 
    }
}