using dataclass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using missapreports.Model.Sap;
using missapreports.Param.Sap;
using Nancy.Json;
using Newtonsoft.Json;
using RestSharp;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Net;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Cryptography.Xml;
using System.Text.Json;
using Newtonsoft.Json.Linq;
using Nancy;
using System.Text.Json.Nodes;
using clib;
using globalservices;

namespace missapreports.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranPlantController : Controller
    {
        private readonly IConfiguration _configuration;
        public BranPlantController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [Route("GetPlantBrand")]
        public async Task<IActionResult> GetPlantBrand()
        {
            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string jsondata = "";
            string sapurl = _configuration.GetSection("SapURL").Value;
            globalservices.CommanClass _cc = new CommanClass();
            mBrandPlant objbp = new mBrandPlant();
            try
            {
                var formCollection = await Request.ReadFormAsync();
                string _footerdata = Convert.ToString(formCollection["file"]);
                string _Mail = Convert.ToString(formCollection["mail"]);
                //string _Mail = "santosh.kalantre@rptechindia.com";

                JsonNode jsonNode = JsonNode.Parse(_footerdata);
                DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(_footerdata);

                DataSet _dsbranchplat = new DataSet();
                _dsbranchplat.Tables.Add(dataTable);

                string apivalues = "&mailid=" + _Mail;


                var url = sapurl + "empsalessrv/empsales?sap-client=900" + apivalues;

                WebRequest req = WebRequest.Create(url);
                req.Method = "GET";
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
                                                if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["loccode"].ToString())
                                                {
                                                    rcode.refcode = s.salesoffice;
                                                    rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["locationname"].ToString();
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
                                                if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["loccode"].ToString())
                                                {
                                                    rcode.refcode = s.salesoffice;
                                                    rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["locationname"].ToString();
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
                                            if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["loccode"].ToString())
                                            {
                                                rcode.refcode = s.salesoffice;
                                                rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["locationname"].ToString();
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
                                            if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["loccode"].ToString())
                                            {
                                                rcode.refcode = s.salesoffice;
                                                rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["locationname"].ToString();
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
                _Return = _cc.Message("ex", "Exception Occur");
            }
            finally
            {
                //_dal.Dispose();
                //_clib.DisposeResources();
                //_cc.Dispose();
            }
            if (SuccessFlag == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = objbp,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _Return,
                };
                return Ok(response);
            }
        }

        //    [HttpPost]
        //[Route("GetPlantBrand")]
        //public IActionResult GetPlantBrand(pPlantBrand _pb)
        //{
        //    string SuccessFlag = "F";
        //    string _Return = "";
        //    string json = "";
        //    string jsondata = "";
        //    string sapurl = _configuration.GetSection("SapURL").Value;
        //    //string sapurl = "https://wbdrpl.rptechindia.co:3221/"; //Add by santosh for testing on 17012023

        //    DataSet _dsbranchplat = new DataSet();
        //    mBrandPlant objbp = new mBrandPlant();

        //    try
        //    {
        //        //string d = string.Join(", ", _pb.locationList.Select(l => l.LocationName));
        //        //_dsbranchplat = GetBranchName(_pb.tokan);
        //        _dsbranchplat = GetBranchNameFromAPI(_pb.tokan);
        //        string apivalues = "&mailid=" + _pb.mailid;


        //        var url = sapurl + "empsalessrv/empsales?sap-client=900" + apivalues;

        //        WebRequest req = WebRequest.Create(url);
        //        req.Method = "GET";
        //        // req.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("portal1:rptech#123"));
        //        // req.Headers["X-CSRF-Token"] = "Fetch";
        //        req.ContentType = "application/json; charset=utf-8";

        //        WebResponse resp = req.GetResponse();
        //        Stream stream = resp.GetResponseStream();

        //        StreamReader re = new StreamReader(stream);

        //        json = re.ReadToEnd();
        //        var options = new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true,

        //        };
        //        var result = System.Text.Json.JsonSerializer.Deserialize<List<mPlantBrand>>(json, options);

        //        //string value = result.Find("BRAND_CODE", StringComparison.Ordinal);


        //        if (result != null)
        //        {
        //            foreach (var s in result)
        //            {
        //                if (string.IsNullOrEmpty(s.mvgr1))
        //                {

        //                    if (String.IsNullOrEmpty(s.brandcode))
        //                    {
        //                        if (s.salesoffice != "2000" && s.salesoffice != "2080" && s.salesoffice != "2070" && s.salesoffice != "2020")
        //                        {
        //                            if (_dsbranchplat != null)
        //                            {
        //                                if (_dsbranchplat.Tables[0].Rows.Count > 0)
        //                                {
        //                                    objbp.reftype = "pcode";
        //                                    mBrandPlantDtl rcode = new mBrandPlantDtl();


        //                                    for (int i = 0; i < _dsbranchplat.Tables[0].Rows.Count; i++)
        //                                    {
        //                                        if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["loccode"].ToString())
        //                                        {
        //                                            rcode.refcode = s.salesoffice;
        //                                            rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["locationname"].ToString();
        //                                            if (objbp.BrandPlantDtl == null)
        //                                                objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
        //                                            objbp.BrandPlantDtl.Add(rcode);
        //                                            SuccessFlag = "T";
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                        }
        //                        else if (s.salesoffice == "2000" || s.salesoffice == "2080" || s.salesoffice == "2070" || s.salesoffice == "2020")//update by santosh on 31012023
        //                        {
        //                            if (_dsbranchplat != null)
        //                            {
        //                                if (_dsbranchplat.Tables[0].Rows.Count > 0)
        //                                {
        //                                    objbp.reftype = "all";
        //                                    mBrandPlantDtl rcode = new mBrandPlantDtl();


        //                                    for (int i = 0; i < _dsbranchplat.Tables[0].Rows.Count; i++)
        //                                    {
        //                                        if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["loccode"].ToString())
        //                                        {
        //                                            rcode.refcode = s.salesoffice;
        //                                            rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["locationname"].ToString();
        //                                            if (objbp.BrandPlantDtl == null)
        //                                                objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
        //                                            objbp.BrandPlantDtl.Add(rcode);
        //                                            SuccessFlag = "T";
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        objbp.reftype = "bcode";
        //                        mBrandPlantDtl rcode = new mBrandPlantDtl();

        //                        rcode.refcode = s.brandcode;
        //                        rcode.plantname = s.brandcode;
        //                        if (objbp.BrandPlantDtl == null)
        //                            objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
        //                        objbp.BrandPlantDtl.Add(rcode);
        //                        SuccessFlag = "T";
        //                    }
        //                }
        //                else
        //                {
        //                    if (s.salesoffice != "2000")
        //                    {
        //                        if (_dsbranchplat != null)
        //                        {
        //                            if (_dsbranchplat.Tables[0].Rows.Count > 0)
        //                            {
        //                                objbp.reftype = "pcode";
        //                                mBrandPlantDtl rcode = new mBrandPlantDtl();


        //                                for (int i = 0; i < _dsbranchplat.Tables[0].Rows.Count; i++)
        //                                {
        //                                    if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["loccode"].ToString())
        //                                    {
        //                                        rcode.refcode = s.salesoffice;
        //                                        rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["locationname"].ToString();
        //                                        rcode.mvgr1 = s.mvgr1;
        //                                        if (objbp.BrandPlantDtl == null)
        //                                            objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
        //                                        objbp.BrandPlantDtl.Add(rcode);
        //                                        SuccessFlag = "T";
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }

        //                    else if (s.salesoffice == "2000")
        //                    {
        //                        if (_dsbranchplat != null)
        //                        {
        //                            if (_dsbranchplat.Tables[0].Rows.Count > 0)
        //                            {
        //                                objbp.reftype = "all";
        //                                mBrandPlantDtl rcode = new mBrandPlantDtl();


        //                                for (int i = 0; i < _dsbranchplat.Tables[0].Rows.Count; i++)
        //                                {
        //                                    if (s.salesoffice == _dsbranchplat.Tables[0].Rows[i]["loccode"].ToString())
        //                                    {
        //                                        rcode.refcode = s.salesoffice;
        //                                        rcode.plantname = _dsbranchplat.Tables[0].Rows[i]["locationname"].ToString();
        //                                        rcode.mvgr1 = s.mvgr1;
        //                                        if (objbp.BrandPlantDtl == null)
        //                                            objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
        //                                        objbp.BrandPlantDtl.Add(rcode);
        //                                        SuccessFlag = "T";
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                    else if (!string.IsNullOrEmpty(s.mvgr1))//Update by santosh on 07102023
        //                    {
        //                        if (_dsbranchplat != null)
        //                        {
        //                            if (_dsbranchplat.Tables[0].Rows.Count > 0)
        //                            {
        //                                objbp.reftype = "blpcode";
        //                                mBrandPlantDtl rcode = new mBrandPlantDtl();

        //                                rcode.refcode = s.salesoffice;
        //                                rcode.plantname = s.brandcode;
        //                                rcode.mvgr1 = s.mvgr1;
        //                                if (objbp.BrandPlantDtl == null)
        //                                    objbp.BrandPlantDtl = new List<mBrandPlantDtl>();
        //                                objbp.BrandPlantDtl.Add(rcode);
        //                                SuccessFlag = "T";
        //                            }
        //                        }
        //                    }

        //                }

        //            }
        //        }
        //    }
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
        //            Responsedata = objbp,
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

        //[NonAction]
        //public DataSet GetBranchName(string _ltokan)
        //{
        //    DataSet _retds = null;
        //    string _Return = "";
        //    List<mBrandPlantDtl> objmbrandplant = new List<mBrandPlantDtl>();
        //    try
        //    {

        //        DataClass oDbUtil = new DataClass();
        //        oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
        //        oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
        //        oDbUtil.AddParameters("@Active", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
        //        DataSet dsGetPlant = new DataSet();
        //        dsGetPlant = oDbUtil.Execute_StoreProc_DataSet("GetPlantByPlantCode", _configuration.GetConnectionString(_ltokan));
        //        if (dsGetPlant != null)
        //        {
        //            if (dsGetPlant.Tables[0].Rows.Count > 0)
        //            {
        //                _retds = dsGetPlant;
        //            }
        //            else
        //            {
        //                _retds = null;
        //            }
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
        //}[NonAction]
        //public DataSet GetBranchNameFromAPI(string _ltokan)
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

        //            RestResponse response = client.Execute(request);
        //            Console.WriteLine(response.Content);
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
                

        //        //DataClass oDbUtil = new DataClass();
        //        //oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
        //        //oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
        //        //oDbUtil.AddParameters("@Active", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
        //        //DataSet dsGetPlant = new DataSet();
        //        //dsGetPlant = oDbUtil.Execute_StoreProc_DataSet("GetPlantByPlantCode", _configuration.GetConnectionString(_ltokan));
        //        //if (dsGetPlant != null)
        //        //{
        //        //    if (dsGetPlant.Tables[0].Rows.Count > 0)
        //        //    {
        //        //        _retds = dsGetPlant;
        //        //    }
        //        //    else
        //        //    {
        //        //        _retds = null;
        //        //    }
        //        //}
        //        //else
        //        //{
        //        //    _retds = null;
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        _retds = null;
        //    }
        //    return _retds;
        //}

        [HttpPost]
        [Route("GetRoll")]
        public IActionResult GetRoll(Param.Sap.pPlantBrand _pb)
        {

            string SuccessFlag = "F";
            string _Return = "";
            string json = "";
            string jsondata = "";
            string sapurl = _configuration.GetSection("SapURL").Value;


            mBrandPlant objbp = new mBrandPlant();

            try
            {

                string apivalues = "&mailid=" + _pb.mailid;


                var url = sapurl + "empsalessrv/empsales?sap-client=900" + apivalues;

                WebRequest req = WebRequest.Create(url);
                req.Method = "GET";
                //req.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("portal1:rptech#123"));
                //req.Headers["X-CSRF-Token"] = "Fetch";
                req.ContentType = "application/json; charset=utf-8";

                WebResponse resp = req.GetResponse();
                Stream stream = resp.GetResponseStream();

                StreamReader re = new StreamReader(stream);

                json = re.ReadToEnd();
                if (json.Length > 0)
                {
                    SuccessFlag = "T";
                }
                else
                {
                    SuccessFlag = "F";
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
