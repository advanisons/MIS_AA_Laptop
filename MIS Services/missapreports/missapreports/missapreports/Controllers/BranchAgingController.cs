using dataclass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nancy.Json;
using System.Data;
using System.Net;
using System.Text.Json.Nodes;
using System.Text.Json;
using Newtonsoft.Json;

namespace missapreports.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchAgingController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public BranchAgingController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [Route("Ageing")]
        public IActionResult GetAgeing(Param.Sap.pAgeingData _ad)
        {

            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string sapurl = _configuration.GetSection("SapURL").Value;
            Dictionary<string, object>[] jsonarrya = null;
            try
            {
                DataClass oDbUtil = new DataClass();
                string[] _token = _ad.token.Split("~");
                string apivalues = "";
                apivalues = "&date=" + _ad.date + "&" + _ad.brand + "&material=" + _ad.material + "&company=" + "[{company:" + _token[1] + "}]&inrma = " + _ad.inrma;
                string _URL = sapurl + "/reporting/ageing?sap-client=900" + apivalues;
                //hdnReq.Value = string.Empty;
                //hdnReq.Value = _URL;
                WebRequest req = WebRequest.Create(_URL);
                req.Method = "GET";
                ////req.Headers.Add("key");
                //req.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("portal1:rptech#123"));
                //req.Headers["X-CSRF-Token"] = "Fetch";
                req.ContentType = "application/json; charset=utf-8";
                req.Timeout = Timeout.Infinite;
                WebResponse resp = req.GetResponse();

                Stream stream = resp.GetResponseStream();

                StreamReader re = new StreamReader(stream);

                json = re.ReadToEnd();
                DataSet dsCompanyList = new DataSet();
                //if (_ad.refcode == "bcode")
                //{
                //    oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 19);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));

                //}
                //else if (_ad.refcode == "pcode")
                //{
                //    oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 19);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));

                //}
                //else if (_ad.refcode == "all")
                //{
                //    oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 19);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));

                //}
                var name = "";
                
                JavaScriptSerializer js1 = new JavaScriptSerializer();
                json = json.Replace("", "");

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                //jsonarrya = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);

                var data = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
                jsonarrya = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);

                if (data != null && data.Count > 0 && data[0].ContainsKey("Data") && string.Equals(data[0]["Data"], "No Data found", StringComparison.OrdinalIgnoreCase))
                {
                    SuccessFlag = "F";
                    _Return = "i~404~o-c-1~Data Not Found";
                }
                else
                {
                    SuccessFlag = "T";

                }
            }
            catch (Exception ex)
            {
                SuccessFlag = "F";
                _Return = "ex~700~o-c-1~" + ex.Message;
            }
            var response = (Object)null;

            if (SuccessFlag == "T")
            {
                response = new
                {
                    Success = true,
                    Responsedata = jsonarrya,
                };

                return Ok(response);
            }
            else
            {
                response = new
                {
                    Success = false,
                    Responsedata = _Return,
                };

                return Ok(response);
            }
        }
    }
}
