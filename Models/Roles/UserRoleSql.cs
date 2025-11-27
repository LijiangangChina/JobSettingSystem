namespace JobSettingSystem.Models.Roles
{
    public static class UserRoleSql
    {
        public static string GetApiInfo()
        {
            return "SELECT FAPIUrl ApiUrl ,FAuthCode Password ,FCrypt UserName  FROM APIInfo  WHERE  FCode = 'CRMApi'";
        }
        public static string GetUserInfo(string userName,string userNumber)
        {
           return "select FName Name,FNumber Number from t_Emp where FName = '" + userName + "' and FNumber = '" + userNumber + "';";
        }

        public static string GetUserRoleInfo(string userNumber,bool isAdmin)
        {
            if (!isAdmin)
                return "SELECT FNumber Number ,FSettingName Name FROM Itech_JobSettings_UserRole WHERE FNumber = '" +
                       userNumber + "';";
            return "SELECT Distinct FSettingName Name FROM Itech_JobSettings_UserRole;";
        }
    }
}
