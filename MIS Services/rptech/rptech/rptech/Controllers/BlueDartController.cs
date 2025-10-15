using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using rptech.Model;
using rptech.Param;
using System.Xml;
using Formatting = Newtonsoft.Json.Formatting;

namespace rptech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlueDartController : Controller
    {
        Helper.Dal _dal = new Helper.Dal();
        clib.Clib _clib;
        globalservices.CommanClass _cc = new CommanClass();
        private readonly IConfiguration _configuration;
        static string jwtToken1 = string.Empty;
        private readonly IMemoryCache _cache;
        static DateTime tokenExpiryTime;
               
        public BlueDartController(IConfiguration configuration, IMemoryCache memoryCache)
        {
            _configuration = configuration;
            _cache = memoryCache;
        }

        [HttpPost]
        [Route("BlueDartToken")]
        public async Task<IActionResult> BlueDartT(pBlueDart _cu)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string bldurl = _configuration.GetSection("BlueDartTokenURL").Value;
            string apivalues = "";
            string jwtToken = "";
            string jsonR = "";
            List<ScanDetail> objscanDetailsList = new List<ScanDetail>();

            try
            {
                if (!_cache.TryGetValue("BlueDartJWT", out jwtToken))
                {
                    //var client2 = new RestClient("https://apigateway-sandbox.bluedart.com/in/transportation/token/v1/login?ClientID=HNeMA5GudYOk6Wo4s7cDGy3C8hT0UdX1&clientSecret=rMWhmAybeV8o1llr");
                    var client2 = new RestClient("https://apigateway.bluedart.com/in/transportation/token/v1/login?ClientID=rLmR0n2ePOO8VmHJ1Uefs2hVXnoIykGm&clientSecret=vnM8LMD5Shzq2Wr2");
                    client2.Timeout = -1;
                    var request2 = new RestRequest(Method.GET);
                    request2.AddHeader("Content-Type", "application/json");
                    request2.AddParameter("application/json", "", ParameterType.RequestBody);

                    IRestResponse apiResponse2 = client2.Execute(request2);
                    var responseContent2 = apiResponse2.Content;
                    JObject jsonResponse2 = JObject.Parse(responseContent2);
                    jwtToken = jsonResponse2["JWTToken"].ToString();

                    // 🧠 Cache token for 23.5 hours
                    var cacheEntryOptions = new MemoryCacheEntryOptions()
                        .SetAbsoluteExpiration(TimeSpan.FromHours(23.5));
                    _cache.Set("BlueDartJWT", jwtToken, cacheEntryOptions);
                }

                //var client3 = new RestClient("https://apigateway.bluedart.com/in/transportation/tracking/v1/shipment?handler=tnt&loginid=BOM02866&numbers="+ _cu.numbers + "&format=xml&lickey=rmetthog8opbmpulujqs2lqrihpk0fen&scan=1&action=custawbquery&verno=1&awb=awb");
                var client3 = new RestClient("https://apigateway.bluedart.com/in/transportation/tracking/v1/shipment?handler=tnt&loginid=BOM02866&numbers=" + _cu.arwayno + "&format=xml&lickey=rmetthog8opbmpulujqs2lqrihpk0fen&scan=1&action=custawbquery&verno=1&awb=awb");
                client3.Timeout = -1;
                var request3 = new RestRequest(Method.GET);
                request3.AddHeader("JWTToken", jwtToken);
                //request3.AddHeader("JWTToken", "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJzdWJqZWN0LXN1YmplY3QiLCJhdWQiOlsiYXVkaWVuY2UxIiwiYXVkaWVuY2UyIl0sImlzcyI6InVybjpcL1wvYXBpZ2VlLWVkZ2UtSldULXBvbGljeS10ZXN0IiwiZXhwIjoxNzUxNDM1MTAwLCJpYXQiOjE3NTEzNDg3MDAsImp0aSI6IjBmNTI1YzUzLTFmODYtNDUxMy1hZmFkLTI0OTA4YTRiNWMwNSJ9.cU6VsmYJKzUkzBnqWQ1c6N5-Doi402DDT36PGddZ2PE'");

                IRestResponse response3 = client3.Execute(request3);
                string xmlContent3 = response3.Content;

                if (!response3.IsSuccessful || string.IsNullOrWhiteSpace(response3.Content))
                    throw new Exception("BlueDart API call failed or returned empty content.");

                XmlDocument doc3 = new XmlDocument();
                doc3.LoadXml(xmlContent3);
                json = JsonConvert.SerializeXmlNode(doc3, Newtonsoft.Json.Formatting.Indented);
                JObject parsedJson = JObject.Parse(json);
                //dynamic jsonObj = JsonConvert.DeserializeObject(json);
                string waybillNo = parsedJson["ShipmentData"]?["Shipment"]?["@WaybillNo"]?.ToString();
                JToken scanDetailsToken = parsedJson["ShipmentData"]?["Shipment"]?["Scans"]?["ScanDetail"];
                if (scanDetailsToken != null)
                {
                    // Option 1: Get it as raw JSON string
                    string scanDetailsJson = scanDetailsToken.ToString();
                    Console.WriteLine(scanDetailsJson);

                    // Option 2: Deserialize to C# list
                    var scanDetailsList = scanDetailsToken.ToObject<List<Model.ScanDetail>>();

                    jsonR = JsonConvert.SerializeObject(scanDetailsList, Formatting.Indented);
                    // Example use
                    foreach (var scan in scanDetailsList)
                    {
                        // Console.WriteLine($"{scan.ScanDate} - {scan.Scan} at {scan.ScannedLocation}");
                        objscanDetailsList.Add(new ScanDetail()
                        {
                            Scan = Convert.ToString(scan.Scan),
                            ScanCode = Convert.ToString(scan.ScanCode),
                            ScanType = Convert.ToString(scan.ScanType),
                            ScanGroupType = Convert.ToString(scan.ScanGroupType),
                            ScanDate = Convert.ToString(scan.ScanDate),
                            ScanTime = Convert.ToString(scan.ScanTime),
                            ScannedLocation = Convert.ToString(scan.ScannedLocation),
                            ScannedLocationCode = Convert.ToString(scan.ScannedLocationCode),
                            WaybillNo = waybillNo
                        });
                    }
                    jsonR = JsonConvert.SerializeObject(objscanDetailsList, Formatting.Indented);
                    SuccessFlag = "T";
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = "i~701~o - c - 1~Details not found in the JSON.";
                }
                //---------------------------------------------------------
                //if (!_cache.TryGetValue("BlueDartJWT", out jwtToken))
                //{
                //    var client2 = new RestClient("https://apigateway-sandbox.bluedart.com/in/transportation/token/v1/login?ClientID=rMWhmAybeV8o1llr&clientSecret=HNeMA5GudYOk6Wo4s7cDGy3C8hT0UdX1");
                //    client2.Timeout = -1;
                //    var request2 = new RestRequest(Method.GET);
                //    request2.AddHeader("Content-Type", "application/json");
                //    request2.AddParameter("application/json", "", ParameterType.RequestBody);

                //    IRestResponse apiResponse2 = client2.Execute(request2);
                //    var responseContent2 = apiResponse2.Content;
                //    JObject jsonResponse2 = JObject.Parse(responseContent2);
                //    jwtToken = jsonResponse2["JWTToken"].ToString();

                //    // 🧠 Cache token for 23.5 hours
                //    var cacheEntryOptions = new MemoryCacheEntryOptions()
                //        .SetAbsoluteExpiration(TimeSpan.FromHours(23.5));

                //    _cache.Set("BlueDartJWT", jwtToken, cacheEntryOptions);
                //}

                //var client3 = new RestClient("https://apigateway.bluedart.com/in/transportation/tracking/v1/shipment?handler=tnt&loginid=BOM02866&numbers=51602884793&format=xml&lickey=rmetthog8opbmpulujqs2lqrihpk0fen&scan=1&action=custawbquery&verno=1&awb=awb");
                //client3.Timeout = -1;
                //var request3 = new RestRequest(Method.GET);
                //request3.AddHeader("JWTToken", jwtToken);

                //IRestResponse response3 = client3.Execute(request3);
                //string xmlContent3 = response3.Content;

                //XmlDocument doc3 = new XmlDocument();
                //doc3.LoadXml(xmlContent3);
                //json = JsonConvert.SerializeXmlNode(doc3, Newtonsoft.Json.Formatting.Indented);

                //SuccessFlag = "T";

                //var client = new RestClient("https://apigateway-sandbox.bluedart.com/in/transportation/token/v1/login?ClientID=rMWhmAybeV8o1llr&clientSecret=HNeMA5GudYOk6Wo4s7cDGy3C8hT0UdX1");
                //client.Timeout = -1;
                //var request = new RestRequest(Method.GET);
                //request.AddHeader("Content-Type", "application/json");
                //var body = @"";
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                //IRestResponse apiResponse = client.Execute(request);
                //Console.WriteLine(apiResponse.Content);
                //string responseContent = apiResponse.Content;
                //JObject jsonResponse = JObject.Parse(responseContent);
                ////string jwtToken = jsonResponse["JWTToken"].ToString();
                //jwtToken = jsonResponse["JWTToken"].ToString();

                //var client1 = new RestClient("https://apigateway.bluedart.com/in/transportation/tracking/v1/shipment?handler=tnt&loginid=BOM02866&numbers=51602884793&format=xml&lickey=rmetthog8opbmpulujqs2lqrihpk0fen&scan=1&action=custawbquery&verno=1&awb=awb");
                //client1.Timeout = -1;
                //var request1 = new RestRequest(Method.GET);
                //request1.AddHeader("JWTToken", jwtToken);
                ////request1.AddHeader("JWTToken", "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJzdWJqZWN0LXN1YmplY3QiLCJhdWQiOlsiYXVkaWVuY2UxIiwiYXVkaWVuY2UyIl0sImlzcyI6InVybjpcL1wvYXBpZ2VlLWVkZ2UtSldULXBvbGljeS10ZXN0IiwiZXhwIjoxNzQ5ODk1NTk2LCJpYXQiOjE3NDk4MDkxOTYsImp0aSI6IjUwMDExNWUwLWZmOWItNDcxYy1iYzhhLWYzN2JiZmJjYzZjNiJ9.HdzmVXqJZnBIJq2YzYmHx0nKUpTAiTmpdNxVbEvePsg");
                ////request1.AddHeader("Cookie", "JSESSIONID=zM-49Lavr5nAvSI7pZMcqhuz-urV8d15-NTliTMc.mykullspc000960; TS01f29a10=01914b743d01d5bf9a129496219bd74711ff180e1100c1538dd7681079450752688111b15d170d9c28fd3f49506415fc78a4a10be0");
                //IRestResponse response1 = client1.Execute(request1);
                //Console.WriteLine(response1.Content);
                //string xmlContent = response1.Content; // XML from Blue Dart
                //XmlDocument doc = new XmlDocument();
                //doc.LoadXml(xmlContent);

                //// Convert to JSON string
                //json = JsonConvert.SerializeXmlNode(doc, Newtonsoft.Json.Formatting.Indented);

                //if (string.IsNullOrEmpty(jwtToken1) || DateTime.UtcNow >= tokenExpiryTime)
                //{
                //    GenerateToken();
                //}

                //MakeTrackingRequest();
            }
            catch (Exception ex)
            {
                SuccessFlag = "F";
                _Return = "ex~700~o-c-1~Record Not Found";
            }
            var response = (Object)null;
            if (SuccessFlag == "T")
            {

                response = new
                {
                    Success = true,
                    Responsedata = objscanDetailsList,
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

        static void GenerateToken()
        {
            var client = new RestClient("https://apigateway-sandbox.bluedart.com/in/transportation/token/v1/login?ClientID=rMWhmAybeV8o1llr&clientSecret=HNeMA5GudYOk6Wo4s7cDGy3C8hT0UdX1");
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");

            IRestResponse apiResponse = client.Execute(request);
            JObject jsonResponse = JObject.Parse(apiResponse.Content);
            jwtToken1 = jsonResponse["JWTToken"].ToString();

            // Extract expiry time (assuming expiry is in the JWT payload)
            var tokenPayload = jwtToken1.Split('.')[1];
            var decodedPayload = Convert.FromBase64String(tokenPayload);
            JObject payloadJson = JObject.Parse(System.Text.Encoding.UTF8.GetString(decodedPayload));
            tokenExpiryTime = DateTimeOffset.FromUnixTimeSeconds((long)payloadJson["exp"]).UtcDateTime;
        }

        static void MakeTrackingRequest()
        {
            var client = new RestClient("https://apigateway.bluedart.com/in/transportation/tracking/v1/shipment?handler=tnt&loginid=BOM02866&numbers=51602884793&format=xml&lickey=rmetthog8opbmpulujqs2lqrihpk0fen&scan=1&action=custawbquery&verno=1&awb=awb");
            var request = new RestRequest(Method.GET);
            request.AddHeader("JWTToken", jwtToken1);

            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
        }
    }
}
