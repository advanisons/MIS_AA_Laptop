using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using login.Model;
using login.Param;
using login.Helper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServerController : Controller
    {
        SPLINCENSE.CryptoGraphyExample _CheckLic;

        [HttpPost]
        [Route("LicenseGenerateSave")]
        public IActionResult LicenseGenerateSave(pLicence _pls)
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pls.tokan));
            string servertext = "";
            string _nxtdate = "";
            string updatedlicenseno = "";
            /*       protected void dbLicense_RowCommand(object sender, GridViewCommandEventArgs e)
               {*/
            try
            {
               


                // string servertext;
                servertext = _pls.securitycode + _pls.registrationid;
                // string txtNextDt = ("txtNextDt");

                string _txtNextDt = Convert.ToString(_pls.nxtdate);
                if (_txtNextDt == "null" || _txtNextDt == "" || _txtNextDt == "undefined" || _txtNextDt == null)
                {
                    _nxtdate = "null";
                }
                else
                {
                    _txtNextDt = Convert.ToString(_txtNextDt);
                    var datestrings = _txtNextDt;
                    var mfgdate = DateTime.Parse(new string(datestrings.Take(24).ToArray()));
                    _nxtdate = mfgdate.ToString("dd-MMM-yyyy");
                }

                if (_nxtdate == "")
                {

                    saveflag = "F";
                    _Return = _cc.Message("e", " Value should not be left blank");


                }
                else
                {
                    saveflag = "T";
                }
                var _CreateString = servertext + "~" + _nxtdate;
                var encryptedText = SPLINCENSE.CryptoGraphyExample.EncryptPlainTextToCipherText(_CreateString);
                //updatedlicenseno =_pls.license;
                updatedlicenseno = Convert.ToString(encryptedText);
                _clib = new Clib(_dal.GetConnectionString(_pls.tokan));
                /* DataSet dbLicense = new DataSet();

                 if (dbLicense != null && dbLicense.Tables[0].Rows.Count > 0)
                 {*/
                string _UpdLocation = " Update REGISTRATION SET " +
                                 " USER_LICENSENO =" + "'" + Convert.ToString(encryptedText) + "'" + "," +
                                "LAST_EXP_DATE=" + "'" + _nxtdate + "'" +
                             "  WHERE REGISTRATION_ID  =  " + Convert.ToInt32(_pls.registrationid) + "";
                if (_clib.ExecuteSQL(_UpdLocation) == true)
                {
                    saveflag = "T";
                    _Return = _cc.Message("s", "License Updated Successfully");

                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Error in Record Saving");
                }
            }

            // }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                // _clib.RollBack();
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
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



        [HttpPost]
        [Route("GetServerCompanyList")]
        public IActionResult GetServerCompanyList(pservercompanylist _pl)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mservercompanylist> objservercompany = new List<mservercompanylist>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pl.querytype);
                oDbUtil.AddParameters("@Companyid", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pl.companyid);

                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pl.search);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("GetCompany", _dal.GetConnectionString(_pl.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_pl.querytype)
                            {

                                case "1":



                                    objservercompany.Add(new mservercompanylist()
                                    {

                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYID"]),
                                        companyname = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_NAME"]),
                                        companycode = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_CODE"]),
                                        dbname = Convert.ToString(ds.Tables[0].Rows[i]["DB_NAME"]),
                                        dbuser = Convert.ToString(ds.Tables[0].Rows[i]["DB_USER"]),
                                        dbpassword = Convert.ToString(ds.Tables[0].Rows[i]["DB_PASSWORD"]),
                                        securitycode = Convert.ToString(ds.Tables[0].Rows[i]["SECURITY_CODE"]),
                                        acyear = Convert.ToString(ds.Tables[0].Rows[i]["ACYEAR"]),
                                        fyear = Convert.ToString(ds.Tables[0].Rows[i]["FYEAR"]),
                                        logopath = Convert.ToString(ds.Tables[0].Rows[i]["LOGOPATH"]),
                                        mail_userid = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_USERID"]),
                                        mail_password = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_PASSWORD"]),
                                        mail_port = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_PORT"]),
                                        mail_host = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_HOST"]),
                                        from_email = Convert.ToString(ds.Tables[0].Rows[i]["FROM_EMAIL"]),
                                        project_type = Convert.ToString(ds.Tables[0].Rows[i]["PROJECT_TYPE"]),
                                        business_nature = Convert.ToString(ds.Tables[0].Rows[i]["BUSINESS_NATURE"]),
                                        main_logo = Convert.ToString(ds.Tables[0].Rows[i]["MAIN_LOGO"]),
                                        schedule_app = Convert.ToString(ds.Tables[0].Rows[i]["SCHEDULE_APP"]),
                                        project = Convert.ToString(ds.Tables[0].Rows[i]["PROJECT"]),
                                        businessnature = Convert.ToString(ds.Tables[0].Rows[i]["BUSINESSNATURE"]),



                                    });
                                    break;







                            }

                        }

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "location Not Fount");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "location Not Fount");
                }
            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("e", ex.Message);
            }
            finally
            {
                _dal.Dispose();
                _cc.Dispose();

            }
            var response = (Object)null;
            if (saveflag == "T")
            {
                switch (_pl.querytype)
                {


                    case "1":

                        response = new
                        {
                            Success = true,
                            Responsedata = objservercompany,
                        };
                        break;
                }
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
        [Route("GetRegisterList")]
        public IActionResult GetRegisterList(pregisterlist _pl)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mregisterlist> objregister = new List<mregisterlist>();
            List<mregdtl> objregdtl = new List<mregdtl>();
            List<mregisterdatalist> objregisterdata = new List<mregisterdatalist>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pl.querytype);
                oDbUtil.AddParameters("@Companyid", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pl.companyid);
                oDbUtil.AddParameters("@RegID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pl.regid);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pl.search);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("GetRegister", _dal.GetConnectionString(_pl.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        switch (_pl.querytype)
                        {
                            case "1":
                            case "2":
                            case "3":
                            case "4":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {

                                    objregister.Add(new mregisterlist()
                                    {

                                        regID = Convert.ToString(ds.Tables[0].Rows[i]["REGID"]),
                                        registrationid = Convert.ToString(ds.Tables[0].Rows[i]["REGISTRATION_ID"]),
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYID"]),
                                        username = Convert.ToString(ds.Tables[0].Rows[i]["USER_NAME"]),
                                        userpassword = Convert.ToString(ds.Tables[0].Rows[i]["USER_PASSWORD"]),
                                        useremailid = Convert.ToString(ds.Tables[0].Rows[i]["USER_EMAILID"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        securitycode = Convert.ToString(ds.Tables[0].Rows[i]["SECURITY_CODE"]),
                                        isloggedin = Convert.ToString(ds.Tables[0].Rows[i]["ISLOGGEDIN"]),
                                        companyname = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_NAME"]),
                                        userlicenseno = Convert.ToString(ds.Tables[0].Rows[i]["USER_LICENSENO"]),
                                        registrationdate = Convert.ToString(ds.Tables[0].Rows[i]["REGISTRATION_DATE"]),
                                        applicexpdate = Convert.ToString(ds.Tables[0].Rows[i]["APP_LIC_EXP_DATE"]),
                                        applictype = Convert.ToString(ds.Tables[0].Rows[i]["APP_LIC_TYPE"]),
                                        lastexpdate = Convert.ToString(ds.Tables[0].Rows[i]["LAST_EXP_DATE"]),

                                    });
                                }
                                break;
                            case "6":
                            case "7":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {

                                    objregdtl.Add(new mregdtl()
                                    {

                                        regID = Convert.ToString(ds.Tables[0].Rows[i]["REGID"]),
                                        registrationid = Convert.ToString(ds.Tables[0].Rows[i]["REGISTRATION_ID"]),
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYID"]),
                                        username = Convert.ToString(ds.Tables[0].Rows[i]["USER_NAME"]),
                                        userpassword = Convert.ToString(ds.Tables[0].Rows[i]["USER_PASSWORD"]),
                                        useremailid = Convert.ToString(ds.Tables[0].Rows[i]["USER_EMAILID"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        securitycode = Convert.ToString(ds.Tables[0].Rows[i]["SECURITY_CODE"]),
                                        isloggedin = Convert.ToString(ds.Tables[0].Rows[i]["ISLOGGEDIN"]),
                                        companyname = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_NAME"]),
                                        userlicenseno = Convert.ToString(ds.Tables[0].Rows[i]["USER_LICENSENO"]),
                                        registrationdate = Convert.ToString(ds.Tables[0].Rows[i]["REGISTRATION_DATE"]),
                                        applicexpdate = Convert.ToString(ds.Tables[0].Rows[i]["APP_LIC_EXP_DATE"]),
                                        applictype = Convert.ToString(ds.Tables[0].Rows[i]["APP_LIC_TYPE"]),
                                        lastexpdate = Convert.ToString(ds.Tables[0].Rows[i]["LAST_EXP_DATE"]),
                                        userimg = Convert.ToString(ds.Tables[0].Rows[i]["USER_IMG"]),
                                    });
                                }
                                break;

                            case "1a21IHw8":
                            case "1a33IHw9":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {

                                    objregisterdata.Add(new mregisterdatalist()
                                    {
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYID"]),
                                        username = Convert.ToString(ds.Tables[0].Rows[i]["USER_NAME"]),
                                        useremailid = Convert.ToString(ds.Tables[0].Rows[i]["USER_EMAILID"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        isloggedin = Convert.ToString(ds.Tables[0].Rows[i]["ISLOGGEDIN"]),
                                        companyname = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_NAME"]),
                                        userlicenseno = Convert.ToString(ds.Tables[0].Rows[i]["USER_LICENSENO"]),
                                        registrationdate = Convert.ToString(ds.Tables[0].Rows[i]["REGISTRATION_DATE"]),
                                        applicexpdate = Convert.ToString(ds.Tables[0].Rows[i]["APP_LIC_EXP_DATE"]),
                                        applictype = Convert.ToString(ds.Tables[0].Rows[i]["APP_LIC_TYPE"]),
                                        lastexpdate = Convert.ToString(ds.Tables[0].Rows[i]["LAST_EXP_DATE"]),

                                    });
                                }
                                break;
                        }

                    }

                    saveflag = "T";
                }

                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "location Not Fount");
                }

            }

            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("e", ex.Message);
            }
            finally
            {
                _dal.Dispose();
                _cc.Dispose();

            }
            var response = (Object)null;
            if (saveflag == "T")
            {

                switch (_pl.querytype)
                {
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                        response = new
                        {
                            Success = true,
                            Responsedata = objregister,
                        };
                        break;
                    case "6":
                    case "7":
                        response = new
                        {
                            Success = true,
                            Responsedata = objregdtl,
                        };
                        break;
                    case "1a21IHw8":
                    case "1a33IHw9":
                        response = new
                        {
                            Success = true,
                            Responsedata = objregisterdata,
                        };
                        break;

                }


                /*      response = new
                      {
                          Success = true,
                          Responsedata = objregister,
                      };
      */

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
        [Route("ServerActiveUpdate")]
        public IActionResult ServerActiveUpdate(pServerUserActiveInactive _pua)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string updStatus;
            string servertokan = "";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pua.tokan));
            clib.Clib _clib1 = new Clib(_dal.GetConnectionString(_pua.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            globalservices.CommanClass _cc1 = new CommanClass();
            try
            {


                _clib.Connect();
                _clib.Begin();

                            updStatus = " UPDATE " + "USR_INFO" + " SET " +
                               "ISACTIVE" + "=" + Convert.ToInt32(_pua.fieldvalue) + " WHERE " +
                               "USERID" + "=" + Convert.ToInt64(_pua.regid)+
                               " AND COMPANYID" + "=" + Convert.ToInt64(_pua.companyid);

                            if (_clib.ExecuteTSQL(updStatus) == true)
                            {
                                SuccessFlag = "T";
                    _clib.Commit();

                                servertokan = _dal.GetConnectionString("serverConnection");
                                _clib1 = new Clib(servertokan);
                                _clib1.Connect();
                                _clib1.Begin();
                                _cc1 = new CommanClass();

                                updStatus = " UPDATE " + "REGISTRATION" + " SET " +
                               "ISACTIVE" + "=" + Convert.ToInt32(_pua.fieldvalue) + " WHERE " +
                               "REGID" + "=" + Convert.ToInt64(_pua.regid) +
                               " AND COMPANYID" + "=" + Convert.ToInt64(_pua.companyid);


                    if (_clib1.ExecuteTSQL(updStatus) == true)
                   {
                        _clib1.Commit();
                        SuccessFlag = "T";
                        _Return = _cc.Message("s", "Record Updated Successfully");

                    }
                    else
                    {
                        _clib1.RollBack(); ;
                        SuccessFlag = "F";
                        _Return = _cc.Message("e", "Error in Record Updation");
                    }

                }

            }

            catch (Exception ex)
            {
                _clib.RollBack();
                _clib1.RollBack();
                SuccessFlag = "F";
                _Return = "ex~700~o-c-1~" + ex.Message;
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
                _clib1.DisposeResources();
                _cc.Dispose();

                _cc1.Dispose();
            }
            if (SuccessFlag == "T")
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

