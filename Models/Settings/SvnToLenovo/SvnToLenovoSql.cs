using System;
using System.Text;

namespace JobSettingSystem.Models.Settings.SvnToLenovo
{
    public static class SvnToLenovoSql
    {
        private static readonly StringBuilder SQL = new StringBuilder();
        public static string GetSvnToLenovoMapping()
        {
            SQL.Clear();
            SQL.Append("SELECT *,Case WHEN FStatus =1 THEN '√' else '' end FStatusDisplay");
            SQL.Append(
                ",  CASE WHEN FLenovoLastUpdateTime IS NULL THEN '' ELSE CONVERT(varchar(19), FLenovoLastUpdateTime, 120) END AS FLenovoLastUpdateTimeDisplay ");
            SQL.Append(" FROM Itech_SvnToLenovoMapping");
            return SQL.ToString();
         

            
        }

        public static string UpdateSvnToLenovoMappingStatus(string idStr,int status)
        {
            SQL.Clear();
            SQL.Append($" UPDATE Itech_SvnToLenovoMapping SET FStatus ={status}   ");
            SQL.Append($" ,FUpdater = '{GlobalData.Username}' , FUpdateTime = '{DateTime.Now}' ");
            SQL.Append($" WHERE FId in ({idStr})");
            return SQL.ToString();
        }

        public static string DeleteSvnToLenovoMapping(string idStr)
        {
            SQL.Clear();
            SQL.Append($" DELETE FROM Itech_SvnToLenovoMapping   ");
            SQL.Append($" WHERE FId in ({idStr})");
            return SQL.ToString();
        }

        public static string InsertSvnToLenovoMapping(ItechSvnToLenovoMapping entity)
        {
            SQL.Clear();
            SQL.Append(" INSERT INTO Itech_SvnToLenovoMapping ( ");
            SQL.Append(" FShortCode, FSvnUrl,FLenovoUrl,FStatus,FUpdater,FUpdateTime ");
            SQL.Append(" ) VALUES ( ");
            SQL.Append($" '{entity.FShortCode}', '{entity.FSvnUrl}', '{entity.FLenovoUrl}', {entity.FStatus}, '{GlobalData.Username}', '{DateTime.Now}' ");
            SQL.Append(" ) ");
            return SQL.ToString();
        }
    }
}
