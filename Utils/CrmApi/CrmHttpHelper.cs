using JobSettingSystem.Models.Roles;
using Newtonsoft.Json;
using RestSharp;
using System.Collections.Generic;

namespace JobSettingSystem.Utils.CrmApi
{
    /// <summary>
    /// Crm Api
    /// </summary>
    public class CrmHttpHelper
    {
        private const string ContentType = "application/json";
        //private string _token;

        private readonly ApiInfo _apiConfigInfo = new SqlHelper(GlobalData.PublicDbConnection)
            .QueryFirstOrDefault<ApiInfo>(UserRoleSql.GetApiInfo());

        /// <summary>
        /// Get
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="req"></param>
        /// <returns></returns>
        public T HttpGet<T>(string url, List<HttpGetPara> req)
        {

            var client = new RestClient(_apiConfigInfo?.ApiUrl + url);
            var request = new RestRequest
            {
                Method = Method.GET,
                Timeout = 10000
            };
            foreach (var item in req)
            {
                request.AddParameter(item.Title, item.Value);
            }

            //var token = GetToken(out _);
            request.AddHeader("Authorization", $"Bearer {""}");
            try
            {
                var responseSpot = client.Execute(request);
                var result = JsonConvert.DeserializeObject<T>(responseSpot.Content);
                return result;
            }
            catch
            {
                return default;
            }

        }

        /// <summary>
        /// Post
        /// </summary>
        /// <typeparam name="TI">传入类型</typeparam>
        /// <typeparam name="TO">返回类型</typeparam>
        /// <param name="url"></param>
        /// <param name="content"></param>
        /// <param name="contentType"></param>
        /// <returns></returns>
        public TO HttpPost<TI, TO>(string url, TI content,  string contentType = ContentType)
        {
            var client = new RestClient(_apiConfigInfo?.ApiUrl  + url);
            var request = new RestRequest
            {
                Method = Method.POST,
                Timeout = 100000
            };
            if (content != null)
            {
                var body = content is string ? content.ToString() : JsonConvert.SerializeObject(content);
                request.AddParameter(contentType, body, ParameterType.RequestBody);
            }

            try
            {
                var responseSpot = client.Execute(request);
                var result = JsonConvert.DeserializeObject<TO>(responseSpot.Content);
                return result;
            }
            catch
            {
                return default;
            }

        }
 
 
    }

    public class HttpGetPara
    {
        public string Title { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public class ApiInfo : UserInfo
    {
        public string ApiUrl { get; set; }
    }

    public class UserInfo
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
    public class ResponseToken
    {

        /// <summary>
        /// JWT Token
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// 用于刷新token的刷新令牌
        /// </summary>
        public string RefreshToken { get; set; } = string.Empty;
    }


}
