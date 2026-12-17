using Microsoft.AspNetCore.Mvc;
using netcore6Project.Resources;

namespace netcore6Project.Config
{
    public class AppLocale
    {
        public const string SessionExpired = "Invalid session, session expired!";
        public const string SessionDisplay = "Welcome to X9!";
        public const string UpdateSuccess = "Record Saved.";

        public static string Text(string key_code)
        {
            return key_code;
        }
    }
}