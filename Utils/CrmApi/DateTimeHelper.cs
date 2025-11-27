using System;

namespace JobSettingSystem.Utils.CrmApi
{
    public static class DateTimeHelper
    {
        public static long GetTimestampFromMilliseconds(DateTime? dateTime)
        {
            if (dateTime == null)
                return 0;
            DateTimeOffset dateTimeOffset = new DateTimeOffset(dateTime.Value);
            long timestamp = dateTimeOffset.ToUnixTimeMilliseconds();
            return timestamp;
        }
    }
}
