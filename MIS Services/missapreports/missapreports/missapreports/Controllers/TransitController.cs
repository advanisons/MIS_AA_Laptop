using dataclass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using missapreports.Param.Sap;
using Newtonsoft.Json;
using RestSharp;
using System.Data;
using System.Net;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Newtonsoft.Json.Linq;
using missapreports.Model.Sap;

namespace missapreports.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransitController : Controller
    {
        private readonly IConfiguration _configuration;
        public TransitController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [Route("Transit")]
        public IActionResult GetTransit(pTransitData _td)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string sapurl = _configuration.GetSection("SapURL").Value;
            Dictionary<string, object>[] jsonarrya = null;
            try
            {
                string[] _token = _td.token.Split("~");
                string apivalues = "";
                apivalues = "&date=" + _td.date + "&" + _td.brand + "&material=" + _td.material + "&company=" + "[{company:" + _token[1] + "}]" + "&inrma=" + _td.inrma; ;
                string _URL = sapurl + "/reporting/transit?sap-client=900" + apivalues;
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
                //if (_td.refcode == "bcode")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 10);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));
                //}
                //else if (_td.refcode == "pcode")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 10);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));
                //}
                //else if (_td.refcode == "all")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 10);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));
                //}
                var name = "";
                json = json.Replace("", "");
                var data = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
 
                if (data != null && data.Count > 0 && data[0].ContainsKey("Data") && string.Equals(data[0]["Data"], "No Data found", StringComparison.OrdinalIgnoreCase))
                {
                    SuccessFlag = "F";
                    _Return = "i~404~o-c-1~Data Not Found";
                }
                else
                {
                    SuccessFlag = "T";
                    json = json.Replace("", "");
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    jsonarrya = JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);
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

        //[HttpPost]
        //[Route("UserDetails")]
        //public IActionResult GetUserDetails(pUserData _td)
        //{
        //    string SuccessFlag = "F";
        //    string _Return = "";
        //    string json = "";
        //    string sapurl = _configuration.GetSection("SapURL").Value;
        //    Dictionary<string, object>[] jsonarrya = null;
        //    try
        //    {
        //        var options = new RestClientOptions("http://masters.hkitechnologies.com")
        //        {
        //            ThrowOnAnyError = true,  // Throws exceptions for failed requests
        //            MaxTimeout = 10000       // Set timeout in milliseconds (10 seconds)
        //        };
        //        var client = new RestClient(options);
        //        var request = new RestRequest("/api/Employee/GetEmpDtlByUserID",Method.Post);

        //        request.AddHeader("Content-Type", "application/json");

        //        var body = new
        //        {
        //            tokan = "rpt",
        //            querytype = "kyRyJfX1",
        //            locationid = "",
        //            statusid = "",
        //            recordid = "",
        //            fromdate = "",
        //            todate = "",
        //            id = "2",
        //            id2 = "4",
        //            search = "",
        //            isactive = "1"
        //        };

        //        request.AddJsonBody(body);

                
        //            RestResponse responseU = client.Execute(request);

                    
        //                // Parse response JSON
        //                JObject jsonResponse = JObject.Parse(responseU.Content);

        //                // Extract the array inside the JSON object (Change "EmployeeDetails" to the actual key)
        //                JArray jsonArray = (JArray)jsonResponse["Responsedata"];

        //                // Convert JSON array to DataTable
        //                DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(jsonArray.ToString());
        //         json = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
        //        json = json.Replace("", "");
        //        SuccessFlag = "T";
        //        json = json.Replace("", "");
        //        //var options1 = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        //        jsonarrya = JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);
        //        // Create DataSet and add DataTable
        //        DataSet dataSet = new DataSet();
        //                dataSet.Tables.Add(dataTable);
                   
        //            }
        //    catch (Exception ex)
        //    {
        //        SuccessFlag = "F";
        //        _Return = "ex~700~o-c-1~" + ex.Message;
        //    }
        //    var response = (Object)null;
        //    if (SuccessFlag == "T")
        //    {
        //        response = new
        //        {
        //            Success = true,
        //            Responsedata = jsonarrya,
        //        };
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        response = new
        //        {
        //            Success = false,
        //            Responsedata = _Return,
        //        };
        //        return Ok(response);
        //    }
        //}

        //public DataSet GetuserdetailsFromAPI(string _ltokan)
        //{
        //    DataSet _retds = null;
        //    string _Return = "";
        //    string json;
        //    List<mBrandPlantDtl> objmbrandplant = new List<mBrandPlantDtl>();
        //    try
        //    {
        //        var options = new RestClientOptions("http://applications.hkitechnologies.com")
        //        {
        //            ThrowOnAnyError = true,  // Throws exceptions for failed requests
        //            MaxTimeout = 10000       // Set timeout in milliseconds (10 seconds)
        //        };

        //        var client = new RestClient(options);
        //        var request = new RestRequest("/api/LocationCredentials/GetLocationCredentials", Method.Post);

        //        request.AddHeader("Content-Type", "application/json");

        //        var body = new
        //        {
        //            tokan = "rpt",
        //            querytype = "lMqVmtq1",
        //            userid = "2",
        //            isactive = "1",
        //            locationid = ""
        //        };

        //        request.AddJsonBody(body);

        //        RestResponse response = client.Execute(request);
        //        Console.WriteLine(response.Content);
        //        JObject jsonResponse = JObject.Parse(response.Content);

        //        // Extract the array inside the JSON object (change "LocationCredentials" to the actual key)
        //        JArray jsonArray = (JArray)jsonResponse["Responsedata"];

        //        // Convert JSON array to DataTable
        //        DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(jsonArray.ToString());
        //        DataSet dataSet = new DataSet();
        //        dataSet.Tables.Add(dataTable);
        //        if (dataSet.Tables[0].Rows.Count > 0)
        //        {
        //            _retds = dataSet;
        //        }
        //        else
        //        {
        //            _retds = null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _retds = null;
        //    }
        //    return _retds;
        //}
    }
}
