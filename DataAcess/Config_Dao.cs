using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dto;
using System.Data.SqlClient;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace DataAcess
{
    public class Config_Dao
    {
        public string GetToken(List_Dto objThongTinTaiKhoan)
        {
            string result = "";
            JObject jObj = JObject.Parse(objThongTinTaiKhoan.Notes);
            //object obj = new
            //{
            //    code = jObj["code"] + "",
            //    app_id = jObj["app_id"] + "",
            //    grant_type = jObj["grant_type"] + "",
            //    code_verifier = jObj["code_verifier"] + "",
            //    refresh_token = jObj["refresh_token"] + ""
            //};

            var formData = new Dictionary<string, string>
            {
                { "code", jObj["code"] + ""},
                { "app_id", jObj["app_id"] + "" },
                { "grant_type", jObj["grant_type"] + "" },
                { "code_verifier",  jObj["code_verifier"] + "" },
                { "refresh_token",jObj["refresh_token"] + "" }
            };

            using (var httpClient = new HttpClient())
            {
                var formContent = new FormUrlEncodedContent(formData);
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                httpClient.DefaultRequestHeaders.Add("secret_key", jObj["secret_key"] + "");
                var response = httpClient.PostAsync("https://oauth.zaloapp.com/v4/oa/access_token", formContent).Result;
                if (response.IsSuccessStatusCode)
                {
                    // Xử lý dữ liệu trả về
                    result = response.Content.ReadAsStringAsync().Result;
                    JObject jObjectRe = JObject.Parse(result);
                    jObj["refresh_token"] = jObjectRe["refresh_token"];
                    jObj["access_token"] = jObjectRe["access_token"];
                    objThongTinTaiKhoan.Notes = JsonConvert.SerializeObject(jObj);
                    new List_Dao().List_Update(objThongTinTaiKhoan);
                }

            }
            return result;
        }
        public string SendMessger(object body)
        {
            string result = "";
            List_Dto objThongTinTaiKhoan = new List_Dao().List_GetByName("Thông tin Zalo OA");
            JObject jObj = JObject.Parse(objThongTinTaiKhoan.Notes);
            using (var httpClient = new HttpClient())
            {
                string data = JsonConvert.SerializeObject(body);
                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("access_token", jObj["access_token"] + "");
                HttpResponseMessage response = httpClient.PostAsync("https://business.openapi.zalo.me/message/template", content).Result;
                if (response.IsSuccessStatusCode)
                {
                    // Xử lý dữ liệu trả về
                    result = response.Content.ReadAsStringAsync().Result;
                    // neu token het han thi lay token moi và gửi lại thông tin;
                    JObject jOjbectRe = JObject.Parse(result);
                    if ((int)jOjbectRe["error"] == -124)
                    {
                        string reToken = GetToken(objThongTinTaiKhoan);
                        JObject objToken = JObject.Parse(reToken);
                        if (objToken["access_token"] + "" != "")
                        {
                            result = SendMessger(body);
                        }
                    }
                }

            }
            return result;
        }

        public int Config_Update(Config_Dto Item)
        {
            return (int)SqlHelper.ExecuteNonQuery(Connection.ConnecString, "Config_Update", Item.ID, Item.Edit, Item.DateEdit, Item.DateAdd);
        }
        public Config_Dto Config_GetByID(int ID)
        {
            return CBO.FillObject<Config_Dto>((IDataReader)SqlHelper.ExecuteReader(Connection.ConnecString, "Config_GetByID", ID));

        }
        public DateTime Config_GetDateNow()
        {
            return (DateTime)SqlHelper.ExecuteScalar(Connection.ConnecString, "Config_GetDateNow");

        }

    }
}
