using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using dataclass;
using Microsoft.AspNetCore.Mvc;
using masters.Param;
using masters.Model;
using checkduplicate;
using clib;
using globalservices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModuleStatusController : Controller
    {
        [HttpPost]
        [Route("GetStatusByStatusId")]
        public IActionResult GetStatusByStatusId(pStatusByStatusId pStatusByStatusId)
        {
            string _Return = "";
            string _flag = "";
            Helper.Dal _dal = new Helper.Dal();
            List<mStatusByStatusId> mStatusByStatusIds = new List<mStatusByStatusId>();
            try
            {
                DataClass oDbUtil = new DataClass();
                DataSet ds = new DataSet();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 10, pStatusByStatusId.queryType);
                oDbUtil.AddParameters("@Status_id", DBUtilDBType.Varchar, DBUtilDirection.In, 50, pStatusByStatusId.statusID);
                oDbUtil.AddParameters("@Active", DBUtilDBType.Varchar, DBUtilDirection.In, 10, pStatusByStatusId.active10);
                ds = oDbUtil.Execute_StoreProc_DataSet("ModuleStatus_Get", _dal.GetConnectionString(pStatusByStatusId.tokan));

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        mStatusByStatusIds.Add(new mStatusByStatusId()
                        {
                            statusid = Convert.ToString(ds.Tables[0].Rows[i]["STATUSID"]),
                            status = Convert.ToString(ds.Tables[0].Rows[i]["STATUS"]),
                        });
                    }
                    _Return = "true";
                }
                else
                {
                    _Return = "e~500~o-c-1~Status Not Found";
                }
            }

            catch (Exception ex)
            {
                _Return = "UD02~ex_Something Went Wrong";
            }
            finally
            {
                _dal.Dispose();
                
            }

            if (_Return == "true")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = mStatusByStatusIds,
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



        [HttpPost]
        [Route("ModulestatusUpdate")]
        public IActionResult ModulestatusUpdate(pModuleStatus _pua)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pua.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pua.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            string _logstatusmaxvalue = "", _logstatus = "";
            _clib.Connect();
            _clib.Begin();
            try
            {

                string updStatus = " UPDATE " + _pua.tablename + " SET " +
                     _pua.fieldname + "=" + Convert.ToInt32(_pua.fieldvalue) + "," +
                     _pua.fieldname1 + "=" + "'" + Convert.ToString(_pua.remarkvalue) + "'" + " WHERE " +
                     _pua.wherename + "=" + Convert.ToInt64(_pua.wherevalue);
                if (_clib.ExecuteTSQL(updStatus) == true)
                {
                    saveflag = "T";
                    switch (_pua.menuid)
                    {
                        case "569":
                            _cd.InsertLog("2", "Qc Manager Review", _pua.wherevalue, _pua.userid, _pua.fieldvalue,_pua.remarkvalue, _dal.GetConnectionString(_pua.tokan));
                            break;
                        case "558":
                            _cd.InsertLog("3", "QA Approved", _pua.wherevalue, _pua.userid, _pua.fieldvalue,_pua.remarkvalue, _dal.GetConnectionString(_pua.tokan));
                            break;
                        case "556":
                            _cd.InsertLog("5", "QA Processing", _pua.wherevalue, _pua.userid, _pua.fieldvalue, _pua.remarkvalue, _dal.GetConnectionString(_pua.tokan));
                            break;
                        case "557":
                            _cd.InsertLog("6", "QA Release", _pua.wherevalue, _pua.userid, _pua.fieldvalue, _pua.remarkvalue, _dal.GetConnectionString(_pua.tokan));
                            break;
                        case "555":
                            _cd.InsertLog("7", "QA Review", _pua.wherevalue, _pua.userid, _pua.fieldvalue, _pua.remarkvalue, _dal.GetConnectionString(_pua.tokan));
                            break;
                    }






                    switch (_pua.menuid)
                    {
                        case "554":
                            if (_pua.fieldvalue == "1" && _pua.prevstatusid == "3")
                            {


                                DataClass oDbUtil = new DataClass();

                                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "8");
                                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "1");
                                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pua.wherevalue);
                                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "3");
                                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "01-JAN-1900");
                                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "01-JAN-1900");

                                DataSet ds = new DataSet();
                                ds = oDbUtil.Execute_StoreProc_DataSet("TestCertificate_Get", _dal.GetConnectionString(_pua.tokan));
                                if (ds != null)
                                {
                                    if (ds.Tables[0].Rows.Count > 0)
                                    {
                                        _logstatusmaxvalue = Convert.ToString(ds.Tables[0].Rows[0]["LOG_STATUS"]);
                                    }
                                }

                                int logStatusMaxValue = 0;
                                if (int.TryParse(_logstatusmaxvalue, out logStatusMaxValue))
                                {
                                    _logstatus = (logStatusMaxValue + 1).ToString(); // Increment the value by 1
                                }
                                else
                                {
                                    _logstatus = "0";
                                }

                                DataClass oDbUtils = new DataClass();

                                oDbUtils.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "9");
                                oDbUtils.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                                oDbUtils.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "1");
                                oDbUtils.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pua.wherevalue);
                                oDbUtils.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "3");
                                oDbUtils.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "01-JAN-1900");
                                oDbUtils.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "01-JAN-1900");

                                DataSet dss = new DataSet();
                                dss = oDbUtils.Execute_StoreProc_DataSet("TestCertificate_Get", _dal.GetConnectionString(_pua.tokan));
                                if (dss != null)
                                {
                                    if (dss.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < dss.Tables[0].Rows.Count; i++)
                                        {
                                            int tcdocid = Convert.ToInt16(dss.Tables[0].Rows[i]["TC_DOC_ID"]);

                                            string update = " Update TEST_CERTIFICATE_DOCS Set " +
                                                            " EDIT_STATUS_ID= " + Convert.ToInt32(_pua.prevstatusid) + "," +
                                                            " LOG_STATUS= " + Convert.ToInt32(_logstatus) +
                                                            " WHERE TC_DOC_ID  =" + Convert.ToInt32(tcdocid);

                                            if (_clib.ExecuteTSQL(update) == true)
                                            {
                                                saveflag = "T";

                                            }
                                            else
                                            {
                                                saveflag = "F";
                                            }



                                        }
                                    }
                                    else
                                    {
                                        _logstatus = "0";
                                    }


                                }
                                else
                                {
                                    saveflag = "T";
                                }




                            }
                            else
                            {
                                saveflag = "T";
                            }
                            break;
                    }

                    if (saveflag == "T")
                    {
                        saveflag = "T";
                        _clib.Commit();
                        _Return = _cc.Message("s", "Record Update Successfully.");
                    }

                    else
                    {
                        if (saveflag == "F")
                        {

                            saveflag = "F";
                            _clib.RollBack();
                            _Return = _cc.Message("e", "Error in Updating");
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                _clib.RollBack();
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
                _cd.Dispose();
                _cc.Dispose();
            }
            if (saveflag == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = _Return,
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

    }
}

