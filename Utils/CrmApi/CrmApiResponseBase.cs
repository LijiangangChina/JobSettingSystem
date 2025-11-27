namespace JobSettingSystem.Utils.CrmApi
{
    public class CrmApiResponseBase
    {
        public int ErrorCode { get; set; } = 9999;

        public string Message { get; set; }

        public object Data { get; set; }
    }
}
