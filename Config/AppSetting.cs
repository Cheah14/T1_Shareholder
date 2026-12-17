namespace netcore6Project.Config
{
    public static class AppSetting
    {
        public static IConfiguration Configuration;

    }

    public class GlobalSettings
    {
        public string SYSTEM_NAME { get; set; }

        public bool IS_ADMIN { get; set; }
    }
}