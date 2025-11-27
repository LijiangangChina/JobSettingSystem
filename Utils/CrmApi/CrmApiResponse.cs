namespace JobSettingSystem.Utils.CrmApi
{
    public class CrmApiResponse<T> : CrmApiResponseBase
    {
        public CrmApiResponse(T responseBody)
        {
            Data = responseBody;
        }
        public new T Data { get; set; }
    }

}
