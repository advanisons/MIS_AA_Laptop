using dataclass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using missapreports.Model.Asset;
using Newtonsoft.Json;
using System.Data;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace missapreports.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public StockController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [Route("StockDetail")]
        public IActionResult GetStockDetail(Param.Sap.pStock _s)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string sapurl = _configuration.GetSection("SapURL").Value;
            string Vjson = "";
            //string sapurl = "https://wbdrpl.rptechindia.co:3221/";
            Dictionary<string, object>[] jsonarrya = null;

            try
            {
                string apivalues = "";
                string[] _token = _s.token.Split("~");
                //  string[] _getrefcode = _s.refcode.Split("=");

                apivalues = "&date=" + _s.date + "&" + _s.brand + "&" + _s.material + "&company=" + "[{company:" + _token[1] + "}]" + "&zerostk=" + "N" + "&inrma=" + _s.inrma + "&ins = X";

                string _URL = sapurl + "/reporting/stock?sap-client=900" + apivalues;
                //string _URL="https://wbdrpl.rptechindia.co:3223//reporting/stock?sap-client=900&date=[{date:20220114,20220114}]&plant=[{plant:1100}]&material=[{material:0F23005}]";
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
                json = json.Replace("", "");
                //DataSet dsCompanyList = new DataSet();
                //if (_s.refcode == "bcode")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 5);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));

                //}
                //else if (_s.refcode == "pcode")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 501);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));

                //}
                //else if (_s.refcode == "all")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 501);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));
                //}
                var name = "";

                var options2 = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                List<ApiNamestock> result2 = JsonSerializer.Deserialize<List<ApiNamestock>>(json, options2);
                var uniqueStockNames = result2.Where(stock => !string.IsNullOrEmpty(stock.BWTAR)).Select(stock => stock.BWTAR).Distinct().ToList();
                Vjson = JsonConvert.SerializeObject(uniqueStockNames);

                //Add by santosh on 19022025
                // Deserialize JSON
                var data = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
                jsonarrya = JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);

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
                    ValuvationType = Vjson,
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
