using dataclass;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using globalservices;
using reportengine.Param;
using reportengine.Model;
using reportengine.Helper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace reportengine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportEngineController : ControllerBase
    {
       


        [HttpPost]
        [Route("ReportEngine")]
        public IActionResult ReportEngine(pReportEngine _pmre)
        {
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            string SuccessFlag = "F";
            string _Return = "";
            List<mReportEngine> _objmReportEngine = new List<mReportEngine>();

            try
            {
                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pmre.querytype);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pmre.id);
                oDbUtil.AddParameters("@IsActive", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pmre.isactive);
                oDbUtil.AddParameters("@MODULE", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pmre.module);
                oDbUtil.AddParameters("@parentmenuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pmre.parentmenuid);
                DataSet dswms = new DataSet();
                dswms = oDbUtil.Execute_StoreProc_DataSet("ReportEngine_Get", _dal.GetConnectionString(_pmre.tokan));
                if (dswms != null)
                {
                    if (dswms.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dswms.Tables[0].Rows.Count; i++)
                        {
                            _objmReportEngine.Add(new mReportEngine()
                            {
                                reportdisplay = Convert.ToString(dswms.Tables[0].Rows[i]["REPORT_DISPLAY"]),
                                querytype = Convert.ToString(dswms.Tables[0].Rows[i]["QUERYTYPE"]),
                                reid = Convert.ToString(dswms.Tables[0].Rows[i]["RE_ID"]),
                                pname = Convert.ToString(dswms.Tables[0].Rows[i]["PROCEDURE_NAME"]),
                                api = Convert.ToString(dswms.Tables[0].Rows[i]["API"]),
                                menufieldid = Convert.ToString(dswms.Tables[0].Rows[i]["MENU_FIELD_ID"]),
                                pquerytype = Convert.ToString(dswms.Tables[0].Rows[i]["PQUERTTYPE"]),
                                param = Convert.ToString(dswms.Tables[0].Rows[i]["PARAM"]),
                                fromdtapp = Convert.ToString(dswms.Tables[0].Rows[i]["FROM_DT_APP"]),
                                todtapp = Convert.ToString(dswms.Tables[0].Rows[i]["TO_DT_APP"]),
                                excelex = Convert.ToString(dswms.Tables[0].Rows[i]["EXCEL_EXP"]),
                                csvexp = Convert.ToString(dswms.Tables[0].Rows[i]["CSV_EXP"]),
                                printapp = Convert.ToString(dswms.Tables[0].Rows[i]["PRINT_APP"]),
                                viewimage = Convert.ToString(dswms.Tables[0].Rows[i]["VIEWIMAGE"]),
                                gridwidth = Convert.ToString(dswms.Tables[0].Rows[i]["GRID_WIDTH"]),

                            }); ;

                        }
                        SuccessFlag = "T";
                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = "e~404~o-c-1~Record Not Found";
                    }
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

            finally
            {
                _dal.Dispose();

                _cc.Dispose();
            }
            var response = (Object)null;
            if (SuccessFlag == "T")
            {

                response = new
                {
                    Success = true,
                    Responsedata = _objmReportEngine,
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


        [HttpPost]
        [Route("Reports")]
        public IActionResult GetReports(pReportEnginedtl _preport)
        {
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            string SuccessFlag = "F";
            string _Return = "";
            List<Dictionary<string, string>> reportenginelist = new List<Dictionary<string, string>>();
            try
            {

                DataClass oDbUtil = new DataClass();


                string[] newparam = _preport.param.Split("~");

                if (_preport.param == "" || _preport.param == " ")
                {

                    oDbUtil.AddParameters("QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(200), _preport.querytype);


                    oDbUtil.AddParameters("locationid", DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(200), _preport.locationid);

                    oDbUtil.AddParameters("statusid", DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(200), _preport.statusid);

                    oDbUtil.AddParameters("recordid", DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(200), _preport.recordid);



                    string _fdt = Convert.ToString(_preport.fromdate);
                    var datestring = _fdt;
                    var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                    string fdt = date.ToString("dd-MMM-yyyy");
                    oDbUtil.AddParameters("fromdate", DBUtilDBType.DateTime, DBUtilDirection.In, Convert.ToInt32(200), fdt);

                    string _tdt = Convert.ToString(_preport.todate);
                    var datestring2 = _tdt;
                    var date2 = DateTime.Parse(new string(datestring2.Take(24).ToArray()));
                    string tdt = date2.ToString("dd-MMM-yyyy");

                    oDbUtil.AddParameters("todate", DBUtilDBType.DateTime, DBUtilDirection.In, Convert.ToInt32(200), tdt);

                    oDbUtil.AddParameters("search", DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(200), _preport.search);

                    oDbUtil.AddParameters("projectid", DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(200), _preport.projectid);

                    oDbUtil.AddParameters("id", DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(200), _preport.id);

                    oDbUtil.AddParameters("id2", DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(200), _preport.id2);
                    string _p3 = _preport.procedurename;
                }
                else
                {

                    for (int x = 0; x < newparam.Length; x++)
                    {
                        string[] sundata = newparam[x].Split(";");
                        string _p0 = sundata[0].ToString().Replace("\"", "").Trim();
                        string _p1 = sundata[1];
                        string _p2 = sundata[2];
                        string _p3 = "";
                        switch (sundata[3])
                        {
                            case "querytype":
                                _p3 = _preport.querytype;
                                break;
                            case "@LocaionID":
                            case "locationid":
                                _p3 = _preport.locationid;
                                break;
                            case "statusid":
                                _p3 = _preport.statusid;
                                break;
                            case "recordid":
                                _p3 = _preport.recordid;
                                break;
                            case "fromdate":
                                string _fdt = Convert.ToString(_preport.fromdate);
                                var datestring = _fdt;
                                var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                                string fdt = date.ToString("dd-MMM-yyyy");
                                _p3 = fdt;
                                break;
                            case "todate":
                                string _tdt = Convert.ToString(_preport.todate);
                                var datestring2 = _tdt;
                                var date2 = DateTime.Parse(new string(datestring2.Take(24).ToArray()));
                                string tdt = date2.ToString("dd-MMM-yyyy");
                                _p3 = tdt;
                                break;
                            case "search":
                                _p3 = _preport.search;
                                break;
                            case "procedurename":
                                _p3 = _preport.procedurename;
                                break;
                            case "param":
                                _p3 = _preport.param;
                                break;
                            case "projectid":
                                _p3 = _preport.projectid;
                                break;
                            case "id":
                                _p3 = _preport.id;
                                break;
                            case "id2":
                                _p3 = _preport.id2;
                                break;
                            case "recordtype":
                                _p3 = _preport.recordtype;
                                break;
                            case "acyear":
                                _p3 = _preport.acyear;
                                break;
                        }

                        switch (_p1.Trim())
                        {
                            case "Varchar":
                                oDbUtil.AddParameters(_p0, DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(_p2), _p3);
                                break;
                            case "DateTime":
                                oDbUtil.AddParameters(_p0, DBUtilDBType.DateTime, DBUtilDirection.In, Convert.ToInt32(_p2), _p3);
                                break;
                        }
                    }





                }

                /*switch (_p1.Trim())
                {
                    case "Varchar":
                        oDbUtil.AddParameters(_p0, DBUtilDBType.Varchar, DBUtilDirection.In, Convert.ToInt32(_p2), _p3);
                        break;
                    case "DateTime":
                        oDbUtil.AddParameters(_p0, DBUtilDBType.DateTime, DBUtilDirection.In, Convert.ToInt32(_p2), _p3);
                        break;
                }*/

                DataSet dswms = new DataSet();
                dswms = oDbUtil.Execute_StoreProc_DataSet(_preport.procedurename, _dal.GetConnectionString(_preport.tokan));
                if (dswms != null)
                {
                    if (dswms.Tables[0].Rows.Count > 0)
                    {

                        for (int j = 0; j < dswms.Tables[0].Rows.Count; j++)
                        {
                            var Dict = new Dictionary<string, string>();

                            foreach (DataRow dr in dswms.Tables[1].Rows)
                            {
                                if (Convert.ToString(dr["ISACTIVE"]) == "True")
                                {
                                    Dict.Add(Convert.ToString(dr["DISPLAY_NAME"]), Convert.ToString(dswms.Tables[0].Rows[j][Convert.ToString(dr["COLOUMN_NAME"])]));
                                }
                            }
                        reportenginelist.Add(Dict);
                        }

                        SuccessFlag = "T";
                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = "e~404~o-c-1~Record Not Found";
                    }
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
            finally
            {
                _dal.Dispose();

                _cc.Dispose();
            }
            var response = (Object)null;
            if (SuccessFlag == "T")
            {
                response = new
                {
                    Success = true,
                    Responsedata = reportenginelist,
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
