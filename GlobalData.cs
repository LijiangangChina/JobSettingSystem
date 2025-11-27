using System.Configuration;

namespace JobSettingSystem
{
    public static class GlobalData
    {
        public static string Username = string.Empty;
        public static string DefaultConnection = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public static string PublicDbConnection = ConfigurationManager.ConnectionStrings["PublicDbConnection"].ConnectionString;
    }
}
