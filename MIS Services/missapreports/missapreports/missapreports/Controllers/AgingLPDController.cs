using dataclass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using missapreports.Param.Sap;
using Nancy.Json;
using Newtonsoft.Json;
using System.Data;
using System.Net;
using System.Text.Json.Nodes;

namespace missapreports.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgingLPDController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public AgingLPDController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [Route("VenderAgeingLPD")]
        public IActionResult GetVenderAgeingLPD(Param.Sap.pAgeingData _ad)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string jsonBA = "";
            string updatedJson = "";
            string updatedJsonBA = "";
            string sapurl = _configuration.GetSection("SapURL").Value;

            try
            {
                //vender Aging API
                string[] _token = _ad.token.Split("~");
                string apivalues = "";
                apivalues = "&company=" + "[{company:" + _token[1] + "}]" + "&" + _ad.brand + "&date=" + _ad.date + "&material=" + "[{material:" + "" + "}]&inrma=" + _ad.inrma;
                string _URL = sapurl + "/reporting/venstkage?" + apivalues;

                WebRequest req = WebRequest.Create(_URL);
                req.Method = "GET";

                req.ContentType = "application/json; charset=utf-8";
                req.Timeout = Timeout.Infinite;
                WebResponse resp = req.GetResponse();

                Stream stream = resp.GetResponseStream();

                StreamReader re = new StreamReader(stream);

                json = re.ReadToEnd();

                string apivaluesBA = "";
                apivaluesBA = "&date=" + _ad.date + "&" + _ad.brand + "&material=" + "[{material:" + "" + "}]&company=" + "[{company:" + _token[1] + "}]" + "&inrma=" + _ad.inrma;
                string _URLBA = sapurl + "/reporting/ageing?sap-client=900" + apivaluesBA;
                WebRequest reqBA = WebRequest.Create(_URLBA);
                reqBA.Method = "GET";

                reqBA.ContentType = "application/json; charset=utf-8";
                reqBA.Timeout = Timeout.Infinite;
                WebResponse respBA = reqBA.GetResponse();

                Stream streamBA = respBA.GetResponseStream();

                StreamReader reBA = new StreamReader(streamBA);

                jsonBA = reBA.ReadToEnd();
                jsonBA = jsonBA.Replace("", "");

                var name = "";

                JavaScriptSerializer js1 = new JavaScriptSerializer();
                json = json.Replace("", "");

                string[] _pushtype = _ad.param.Split("#");
                if (_pushtype[1] == "LPD")
                {
                    List<MaterialData> objmstatus = new List<MaterialData>();
                    List<MaterialDataBA> materialsBA = JsonConvert.DeserializeObject<List<MaterialDataBA>>(jsonBA);
                    // Deserialize JSON data into a list of MaterialData
                    var materials = JsonConvert.DeserializeObject<List<MaterialData>>(json);
                    foreach (var material in materials)
                    {
                        if (material.LAST_PURDAT.HasValue)
                        {
                            material.AGING = (DateTime.Now - material.LAST_PURDAT.Value).Days; // Difference in days
                        }
                        else
                        {
                            // Set AGING to 0 or some default value if LAST_PURDAT is null
                            material.AGING = 0;
                        }
                    }
                    updatedJson = JsonConvert.SerializeObject(materials, Formatting.Indented);

                    // Extract Mat.Code values
                    HashSet<string> matCodes = new HashSet<string>(objmstatus.Select(m => m.MATNR));
                    // Check which Mat.Code exist in jsonBA
                    HashSet<string> matCodesBA = new HashSet<string>(materialsBA.Select(m => m.MATNR));

                    // Create a new list to store matched results
                    List<MaterialDataBA> matchedMaterials = new List<MaterialDataBA>();

                    // Loop through json and check in jsonBA
                    foreach (var material in materials)
                    {
                        var matchedRows = materialsBA.Where(m => m.MATNR == material.MATNR).ToList();

                        foreach (var matchedRow in matchedRows)
                        {
                            // Add LAST_PURDAT and AGING to each matched row
                            matchedRow.LAST_PURDAT = material.LAST_PURDAT;
                            matchedRow.AGING = material.LAST_PURDAT.HasValue
                                ? (DateTime.Now - material.LAST_PURDAT.Value).Days
                                : 0; // Default to 0 if LAST_PURDAT is null

                            matchedMaterials.Add(matchedRow);
                        }
                    }

                    // Convert updated jsonBA back to JSON
                    updatedJsonBA = JsonConvert.SerializeObject(matchedMaterials, Formatting.Indented);

                    // Output the result
                    //Console.WriteLine("Updated json with matched records:\n" + updatedJsonBA);
                }
                //if (json.Length > 0)
                //{
                //    SuccessFlag = "T";
                //}
                //else
                //{
                //    SuccessFlag = "F";
                //    _Return = "e~404~o-c-1~Record Not Found";
                //}

                var data = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);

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
                    Responsedata = json,
                    ResponsedataM = updatedJson,
                    ResponsedataB = updatedJsonBA,
                };
                return Ok(response);
            }
            else
            {
                response = new
                {
                    Success = false,
                    Responsedata = _Return,
                    ResponsedataM = _Return,
                    ResponsedataB = _Return,
                };
                return Ok(response);
            }
        }

    }
}
