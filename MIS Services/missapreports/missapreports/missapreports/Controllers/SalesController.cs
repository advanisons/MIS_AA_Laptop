using dataclass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using missapreports.Model.Asset;
using missapreports.Model.Sap;
using missapreports.Param.Sap;
using Nancy.Json;
using Newtonsoft.Json;
using System.Data;
using System.Net;
using System.Text.Json;
using missapreports.Param.Sap;
using missapreports.Model.Sap;
using dataclass;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Nancy.Json;
using missapreports.Model.Asset;
using globalservices;
using Microsoft.Extensions.Options;
using System.Xml.Linq;
using System.Text.Json.Nodes;

namespace missapreports.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : Controller
    {
        private readonly IConfiguration _configuration;
        public SalesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [Route("GetPlantBrand")]
        public IActionResult GetPlantBrand(pPlantBrand _pb)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string jsondata = "";
            globalservices.CommanClass _cc = new CommanClass();

            string sapurl = _configuration.GetSection("SapURL").Value;
            //string sapurl = "https://wbdrpl.rptechindia.co:3221/"; //Add by santosh for testing on 17012023

            DataSet _dsbranchplat = new DataSet();
            mBrandPlant objbp = new mBrandPlant();

            try
            {
                _dsbranchplat = GetBranchName(_pb.tokan);
                string apivalues = "&mailid=" + _pb.mailid;


                var url = sapurl + "empsalessrv/empsales?sap-client=900" + apivalues;

                WebRequest req = WebRequest.Create(url);
                req.Method = "GET";
                // req.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("portal1:rptech#123"));
                // req.Headers["X-CSRF-Token"] = "Fetch";
                req.ContentType = "application/json; charset=utf-8";

                WebResponse resp = req.GetResponse();
                Stream stream = resp.GetResponseStream();

                StreamReader re = new StreamReader(stream);

                json = re.ReadToEnd();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,

                };
                var result = System.Text.Json.JsonSerializer.Deserialize<List<mPlantBrand>>(json, options);

                //string value = result.Find("BRAND_CODE", StringComparison.Ordinal);


                if (result != null)
                {
                    foreach (var s in result)
                    {
                        if (string.IsNullOrEmpty(s.mvgr1))
                        {

                            if (String.IsNullOrEmpty(s.brandcode))
                            {
                                if (s.salesoffice != "2000" && s.salesoffice != "2080" && s.salesoffice != "2070" && s.salesoffice != "2020")
                                {
                                    if (_dsbranchplat != null)
                                    {
                                        if (_dsbranchplat.Tables[0].Rows.Count > 0)
                                        {
                                            objbp.reftype = "pcode";
                                            mBrandPlantDtl rcode = new mBrandPlantDtl();


                                            for (int i = 0; i < _dsbranchplat.Tables[0].Rows.Count; i++)
                                            {
                                                if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["plant"].ToString())
                                                {
                                                    rcode.refcode = s.salesoffice;
                                                    rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["Name"].ToString();
                                                    if (objbp.BrandPlantDtl == null)
                                                        objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
                                                    objbp.BrandPlantDtl.Add(rcode);
                                                    SuccessFlag = "T";
                                                }
                                            }
                                        }
                                    }
                                }
                                else if (s.salesoffice == "2000" || s.salesoffice == "2080" || s.salesoffice == "2070" || s.salesoffice == "2020")//update by santosh on 31012023
                                {
                                    if (_dsbranchplat != null)
                                    {
                                        if (_dsbranchplat.Tables[0].Rows.Count > 0)
                                        {
                                            objbp.reftype = "all";
                                            mBrandPlantDtl rcode = new mBrandPlantDtl();


                                            for (int i = 0; i < _dsbranchplat.Tables[0].Rows.Count; i++)
                                            {
                                                if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["plant"].ToString())
                                                {
                                                    rcode.refcode = s.salesoffice;
                                                    rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["Name"].ToString();
                                                    if (objbp.BrandPlantDtl == null)
                                                        objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
                                                    objbp.BrandPlantDtl.Add(rcode);
                                                    SuccessFlag = "T";
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                            else
                            {
                                objbp.reftype = "bcode";
                                mBrandPlantDtl rcode = new mBrandPlantDtl();

                                rcode.refcode = s.brandcode;
                                rcode.plantname = s.brandcode;
                                if (objbp.BrandPlantDtl == null)
                                    objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
                                objbp.BrandPlantDtl.Add(rcode);
                                SuccessFlag = "T";
                            }
                        }
                        else
                        {
                            if (s.salesoffice != "2000")
                            {
                                if (_dsbranchplat != null)
                                {
                                    if (_dsbranchplat.Tables[0].Rows.Count > 0)
                                    {
                                        objbp.reftype = "pcode";
                                        mBrandPlantDtl rcode = new mBrandPlantDtl();


                                        for (int i = 0; i < _dsbranchplat.Tables[0].Rows.Count; i++)
                                        {
                                            if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["plant"].ToString())
                                            {
                                                rcode.refcode = s.salesoffice;
                                                rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["Name"].ToString();
                                                rcode.mvgr1 = s.mvgr1;
                                                if (objbp.BrandPlantDtl == null)
                                                    objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
                                                objbp.BrandPlantDtl.Add(rcode);
                                                SuccessFlag = "T";
                                            }
                                        }
                                    }
                                }
                            }

                            else if (s.salesoffice == "2000")
                            {
                                if (_dsbranchplat != null)
                                {
                                    if (_dsbranchplat.Tables[0].Rows.Count > 0)
                                    {
                                        objbp.reftype = "all";
                                        mBrandPlantDtl rcode = new mBrandPlantDtl();


                                        for (int i = 0; i < _dsbranchplat.Tables[0].Rows.Count; i++)
                                        {
                                            if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["plant"].ToString())
                                            {
                                                rcode.refcode = s.salesoffice;
                                                rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["Name"].ToString();
                                                rcode.mvgr1 = s.mvgr1;
                                                if (objbp.BrandPlantDtl == null)
                                                    objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
                                                objbp.BrandPlantDtl.Add(rcode);
                                                SuccessFlag = "T";
                                            }
                                        }
                                    }
                                }
                            }
                            else if (!string.IsNullOrEmpty(s.mvgr1))//Update by santosh on 07102023
                            {
                                if (_dsbranchplat != null)
                                {
                                    if (_dsbranchplat.Tables[0].Rows.Count > 0)
                                    {
                                        objbp.reftype = "blpcode";
                                        mBrandPlantDtl rcode = new mBrandPlantDtl();

                                        rcode.refcode = s.salesoffice;
                                        rcode.plantname = s.brandcode;
                                        rcode.mvgr1 = s.mvgr1;
                                        if (objbp.BrandPlantDtl == null)
                                            objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
                                        objbp.BrandPlantDtl.Add(rcode);
                                        SuccessFlag = "T";
                                    }
                                }
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                SuccessFlag = "F";
                string _exception = ex.Message;
                _Return = _cc.Message("ex", "Exception Occuy.");
               
            }
            finally
            {
             
                _cc.Dispose();
            }
            var response = (Object)null;
            if (SuccessFlag == "T")
            {
                response = new
                {
                    Success = true,
                    Responsedata = objbp,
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

        [NonAction]
        public DataSet GetBranchName(string _ltokan)
        {
            DataSet _retds = null;
            string _Return = "";
            List<mBrandPlantDtl> objmbrandplant = new List<mBrandPlantDtl>();
            try
            {

                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                oDbUtil.AddParameters("@Active", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                DataSet dsGetPlant = new DataSet();
                dsGetPlant = oDbUtil.Execute_StoreProc_DataSet("GetPlantByPlantCode", _configuration.GetConnectionString(_ltokan));
                if (dsGetPlant != null)
                {
                    if (dsGetPlant.Tables[0].Rows.Count > 0)
                    {
                        _retds = dsGetPlant;
                    }
                    else
                    {
                        _retds = null;
                    }
                }
                else
                {
                    _retds = null;
                }
            }
            catch (Exception ex)
            {
                _retds = null;
            }
            return _retds;
        }

        //Sales Report API
        [HttpPost]
        [Route("GetSalesData")]
        public IActionResult GetSalesData(pSalesData _sd)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string jsonJ = "";
            string Vjson = "";
            Dictionary<string, object>[] result12 = null;
            //Dictionary<string, object>[] Vjson = null;
            string sapurl = _configuration.GetSection("SapURL").Value;
            //string sapurl = "https://wbdrpl.rptechindia.co:3221/";
            string apivalues = "";
            try
            {
                string[] _getrefcode = _sd.plantbrand.Split("=");
                string[] _token = _sd.token.Split("~");

                if (_sd.businessline == "businessline=[{MVGR1:none}]")
                {
                    apivalues = "&" + _sd.period + "&" + _sd.plantbrand + "&company=" + "[{company:" + _token[2] + "}]" + "&nocndn=" + _sd.nocndn;
                }
                else
                {
                    apivalues = "&" + _sd.period + "&" + _sd.plantbrand + "&company=" + "[{company:" + _token[2] + "}]" + "&" + _sd.businessline;
                }

                var url = sapurl + "reporting/sales?sap-client=900" + apivalues;

                WebRequest req = WebRequest.Create(url);
                req.Method = "GET";

                req.ContentType = "application/json; charset=utf-8";
                req.Timeout = Timeout.Infinite;
                WebResponse resp = req.GetResponse();
                Stream stream = resp.GetResponseStream();

                StreamReader re = new StreamReader(stream);

                json = re.ReadToEnd();
                
                jsonJ = json.Replace("", "");

                DataSet dsCompanyList = new DataSet();
                //if (_sd.refcode == "bcode")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 4);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));

                //}
                //else if (_sd.refcode == "pcode")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 6);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));

                //}
                //else if (_sd.refcode == "all")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 6);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));
                //}
                //else if (_sd.refcode == "blpcode")
                //{
                //    DataClass oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 6);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));
                //}
                var name = "";

                JavaScriptSerializer js1 = new JavaScriptSerializer();
                json = json.Replace("", "");

                // Deserialize JSON to List<ApiNamestock>
                var options2 = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                result12 = JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);
                List<ApiNamestock> result2 = JsonSerializer.Deserialize<List<ApiNamestock>>(json, options2);
                var uniqueStockNames = result2.Where(stock => !string.IsNullOrEmpty(stock.BWTAR)).Select(stock => stock.BWTAR).Distinct().ToList();
                // Output the unique StockNames
                Console.WriteLine("Unique Stock Names:");
                //string[] uniqueStockNamesArray = uniqueStockNames.ToArray();
                foreach (var name1 in uniqueStockNames)
                {
                    Console.WriteLine(name1);
                }
                //Vjson=JsonSerializer.Deserialize<Dictionary<string, object>[]>(JsonConvert.SerializeObject(uniqueStockNames));
                Vjson = JsonConvert.SerializeObject(uniqueStockNames);

                //added by surbhi 07-05-2024
                var options1 = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                };
                var result1 = System.Text.Json.JsonSerializer.Deserialize<List<ApiNamestock>>(json, options1);
                 //result12 = JsonSerializer.Deserialize<ApiNamestock[]>(json, options1);
                json = JsonConvert.SerializeObject(result12);
                if (_token[4] == "RMA")
                {
                    List<ApiNamestock> fileArray = new List<ApiNamestock>();
                    for (int i = 0; i < result1.Count; i++)
                    {
                        var CompanyCode = result1[i].VKORG;
                        string Prefix = result1[i].LGORT;
                        var CompanyCodeSelected = _token[2];
                        //if (CompanyCodeSelected == "RPPL" && Prefix.Length > 1)
                        if (Prefix.Length > 1)
                        {
                            var code = Prefix.Substring(0, 1).ToUpper();
                            if (code == "R" && _token[3] == "false")
                            {
                                fileArray.Add(result1[i]);
                            }
                        }
                    }
                    json = JsonConvert.SerializeObject(fileArray);
                    result12 = JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);
                }
                else
                {
                    if (_token[3] == "true")
                    {
                        var options = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true,
                        };

                        var result = System.Text.Json.JsonSerializer.Deserialize<List<ApiNamestock>>(json, options);
                        List<ApiNamestock> fileArray = new List<ApiNamestock>();
                        for (int i = 0; i < result.Count; i++)
                        {
                            var CompanyCode = result[i].VKORG;
                            string Prefix = result[i].LGORT;
                            var CompanyCodeSelected = _token[2];
                            if (CompanyCodeSelected == "RPPL" && Prefix.Length > 1)
                            {
                                var code = Prefix.Substring(0, 1).ToUpper();
                                if (code == "S")
                                {
                                    fileArray.Add(result[i]);
                                }
                            }
                        }
                        json = JsonConvert.SerializeObject(fileArray);
                        result12=JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);
                    }
                    else
                    {

                    }
                }
                if (result12.Length > 0)
                {

                    SuccessFlag = "T";
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = "i~500~o-c-1~" + "Record Not Found";
                }

                jsonJ = jsonJ.Replace("\u0002", ""); // Clean weird character if needed

                
                var data = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(jsonJ);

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
                    //jsonarrya = JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);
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
                    Responsedata = result12,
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
