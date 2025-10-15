using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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

namespace sapreports.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VenderAgingController : Controller
    {

        private readonly IConfiguration _configuration;
        public VenderAgingController(IConfiguration configuration)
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
                _Return = "ex~700~o-c-1~" + ex.Message;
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

        [HttpPost]
        [Route("VenderAgeing")]
        public IActionResult GetVenderAgeing(pAgeingData _ad)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string updatedJson = "";
            string sapurl = _configuration.GetSection("SapURL").Value;
            Dictionary<string, object>[] jsonarrya = null;

            try
            {
                DataClass oDbUtil = new DataClass();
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
                //DataSet dsCompanyList = new DataSet();
                //if (_ad.refcode == "bcode")
                //{
                //    oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 1121);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));
                //}
                //else if (_ad.refcode == "pcode")
                //{
                //    oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 1121);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));
                //}
                //else if (_ad.refcode == "all")
                //{
                //    oDbUtil = new DataClass();
                //    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, 1);
                //    oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, 1121);
                //    dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _configuration.GetConnectionString("rpt"));
                //}
                var name = "";

                JavaScriptSerializer js1 = new JavaScriptSerializer();
                json = json.Replace("", "");

                //string[] _pushtype = _ad.param.Split("#");
                //if (_pushtype[1] == "LPD")
                //{
                    List<MaterialData> objmstatus = new List<MaterialData>();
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

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    jsonarrya = JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);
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
                //}
                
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
                    ResponsedataM = updatedJson,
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
                };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("MessagePrint")]
        public IActionResult GetMessagePrint(pTestMessagePrint _ad)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string updatedJson = "";
            //string sapurl = _configuration.GetSection("SapURL").Value;
            Dictionary<string, object>[] jsonarrya = null;

            try
            {
                json = "[{\"Name\":\"Santosh\",\"Message\":\"Hello Santosh\"}]";

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                jsonarrya = JsonSerializer.Deserialize<Dictionary<string, object>[]>(json);
                //}
                if (json.Length > 0)
                {
                    SuccessFlag = "T";
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = "e~404~o-c-1~Record Not Found";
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
