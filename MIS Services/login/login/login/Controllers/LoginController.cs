//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;

//using login.Model;
//using login.Param;
//using SPLINCENSE;
//using clib;
//using globalservices;
//using dataclass;
//using System.Data.SqlClient;
//using Microsoft.AspNetCore.Authorization;
//using System.Security.Claims;
//// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

//namespace login.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class LoginController : Controller
//    {

//        [HttpPost]
//        [Route("CheckLogin")]
//        public IActionResult CheckLogin(pLogin.pCheckLogin _pcl)
//        {

//            Helper.Dal _dal = new Helper.Dal();

//            globalservices.CommanClass _cc= new CommanClass();
//            dataclass.DataClass oDbUtil;
//            string _Return;
//            string _continuelogin = "false";
//            string licencestaus = "";

//            SPLINCENSE.CryptoGraphyExample _CheckLic;
//            List<mLogin.mchecklogin> objchccklogin = new List<mLogin.mchecklogin>();
//            try
//            {
//                oDbUtil = new dataclass.DataClass();
//                oDbUtil.AddParameters("@USER_EMAILID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pcl.username);
//                oDbUtil.AddParameters("@USER_PASSWORD", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pcl.password);
//                DataSet dscheckLogin = new DataSet();
//                dscheckLogin = oDbUtil.Execute_StoreProc_DataSet("CheckLogin", _dal.GetConnectionString("serverConnection"));
//                if (dscheckLogin != null)
//                {
//                    if (dscheckLogin.Tables[0].Rows.Count > 0)
//                    {
//                        string isalreadylogin = dscheckLogin.Tables[0].Rows[0]["ISLOGGEDIN"].ToString();
//                        if (isalreadylogin == "N")
//                        {
//                            #region Check licence 

//                            string securitycode = dscheckLogin.Tables[0].Rows[0]["SECURITY_CODE"].ToString();
//                            string defaultpage = dscheckLogin.Tables[0].Rows[0]["DEAULTPAGE"].ToString();
//                            string registrationid = dscheckLogin.Tables[0].Rows[0]["REGISTRATION_ID"].ToString();
//                            string userlicence = dscheckLogin.Tables[0].Rows[0]["USER_LICENSENO"].ToString();
//                            String Serverdetails = Convert.ToString(securitycode + registrationid);
//                            _CheckLic = new SPLINCENSE.CryptoGraphyExample();
//                            String _LicValue = Convert.ToString(_CheckLic.Licence(userlicence, Serverdetails));
//                            String[] _LicenceDaysLeft = _LicValue.Split('~');
//                            if (_LicenceDaysLeft[0] == "0")
//                            {
//                                if (Convert.ToInt32(_LicenceDaysLeft[1]) >= 0)
//                                {
//                                    licencestaus = _LicenceDaysLeft[1] + " Days Left for License Expire";
//                                    _continuelogin = "true";
//                                }
//                                else
//                                {
//                                    licencestaus = "Licence Expired";
//                                    _continuelogin = "false";
//                                }
//                            }
//                            else if (_LicenceDaysLeft[0] == "2")
//                            {
//                                licencestaus = "Licence Expired";
//                                _continuelogin = "false";
//                            }
//                            else if (_LicenceDaysLeft[0] == "3")
//                            {
//                                licencestaus = "System Detail Not Match";
//                                _continuelogin = "false";
//                            }
//                            else
//                            {
//                                licencestaus = "Licence Not Set";
//                                _continuelogin = "false";
//                            }
//                            #endregion
//                            if (_continuelogin == "true")
//                            {
//                                objchccklogin.Add(new mLogin.mchecklogin()
//                                {
//                                    securitycode = dscheckLogin.Tables[0].Rows[0]["SECURITY_CODE"].ToString(),
//                                    defaultpage = dscheckLogin.Tables[0].Rows[0]["DEAULTPAGE"].ToString(),
//                                    registrationid = dscheckLogin.Tables[0].Rows[0]["REGISTRATION_ID"].ToString(),
//                                    imgpath = dscheckLogin.Tables[0].Rows[0]["IMG_PATH"].ToString(),
//                                    dkimg = dscheckLogin.Tables[0].Rows[0]["DK_IMG"].ToString(),
//                                    regid = dscheckLogin.Tables[0].Rows[0]["REGID"].ToString(),
//                                    companyname = dscheckLogin.Tables[0].Rows[0]["COMPANY_NAME"].ToString(),
//                                    username = dscheckLogin.Tables[0].Rows[0]["USER_NAME"].ToString(),
//                                    companycode = dscheckLogin.Tables[0].Rows[0]["COMPANY_CODE"].ToString(),
//                                    mainlogo = dscheckLogin.Tables[0].Rows[0]["MAIN_LOGO"].ToString(),
//                                    companyid = dscheckLogin.Tables[0].Rows[0]["COMPANYID"].ToString(),
//                                    userlicence = dscheckLogin.Tables[0].Rows[0]["USER_LICENSENO"].ToString(),
//                                    fyear = dscheckLogin.Tables[0].Rows[0]["FYEAR"].ToString(),
//                                    acyear = dscheckLogin.Tables[0].Rows[0]["ACYEAR"].ToString(),
//                                    _continuelogin = _continuelogin,
//                                    licencestaus = licencestaus,
//                                    useremail = _pcl.username,
//                                    acdatefrom = dscheckLogin.Tables[0].Rows[0]["AC_DATE_FROM"].ToString(),
//                                    acdateto = dscheckLogin.Tables[0].Rows[0]["AC_DATE_TO"].ToString(),
//                                    otpreq = dscheckLogin.Tables[0].Rows[0]["OTP_REQUIRED"].ToString(),
//                                    otpmobile = dscheckLogin.Tables[0].Rows[0]["MOBILE_NO"].ToString(),
//                                    userimage = dscheckLogin.Tables[0].Rows[0]["USER_IMG"].ToString(),
//                                    whitelabelname = dscheckLogin.Tables[0].Rows[0]["WHITE_LABEL_NAME"].ToString(),
//                                    isadmin = dscheckLogin.Tables[0].Rows[0]["ISADMIN"].ToString(),

//                                    margintop = dscheckLogin.Tables[0].Rows[0]["MARGIN_TOP"].ToString(),
//                                    marginright = dscheckLogin.Tables[0].Rows[0]["MARGIN_RIGHT"].ToString(),
//                                    marginbottom = dscheckLogin.Tables[0].Rows[0]["MARGIN_BOTTOM"].ToString(),
//                                    marginleft = dscheckLogin.Tables[0].Rows[0]["MARGIN_LEFT"].ToString(),
//                                    width = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WIDTH"]),
//                                    height = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["HEIGHT"]),
//                                    logopath = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["LOGOPATH"]),

//                                    wlheight = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WL_HEIGHT"]),
//                                    wlwidth = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WL_WIDTH"]),
//                                    wlmarginleft = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WL_MARGIN_LEFT"]),
//                                    wlmargintop = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WL_MARGIN_TOP"]),


//                                });
//                                _Return = "true";
//                            }
//                            else
//                            {
//                                _Return = _cc.Message("i", licencestaus);
//                            }
//                        }
//                        else
//                        {
//                            _Return = _cc.Message("e", "Conflict-User Already Login");
//                        }

//                    }
//                    else
//                    {
//                        _Return = _cc.Message("e", "Unauthorized-Invalid Username or password");


//                    }
//                }
//                else
//                {
//                    _Return = _cc.Message("e", "Unauthorized-Invalid Username or password");
//                }
//            }
//            catch (Exception ex)
//            {
//                _Return = _cc.Message("e", "Exception:"+ex.Message);
//            }
//            finally
//            {
//                _dal.Dispose();
//                _cc.Dispose();
//            }
//            if (_Return == "true")
//            {
//                var response = new
//                {
//                    Success = true,
//                    Responsedata = objchccklogin,
//                };
//                return Ok(response);
//            }
//            else
//            {
//                var response = new
//                {
//                    Success = false,
//                    Responsedata = _Return,
//                };
//                return Ok(response);
//            }
//        }



//    }
//}

using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using login.Model;
using login.Param;
using SPLINCENSE;
using clib;
using globalservices;
using dataclass;
using static System.Runtime.InteropServices.JavaScript.JSType;
using login.Helper;


namespace login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : Controller
    {
        private readonly IConfiguration _config;
        public LoginController(IConfiguration config)
        {
            _config = config;
        }

      
            [HttpPost]
            [Route("CheckLogin")]
            public IActionResult CheckLogin(pLogin.pCheckLogin _pcl)
            {

                Helper.Dal _dal = new Helper.Dal();

                globalservices.CommanClass _cc = new CommanClass();
                dataclass.DataClass oDbUtil;
                string _Return;
                string _continuelogin = "false";
                string licencestaus = "";

                SPLINCENSE.CryptoGraphyExample _CheckLic;
                List<mLogin.mchecklogin> objchccklogin = new List<mLogin.mchecklogin>();
                try
                {
                    oDbUtil = new dataclass.DataClass();
                    oDbUtil.AddParameters("@USER_EMAILID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pcl.username);
                    oDbUtil.AddParameters("@USER_PASSWORD", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pcl.password);
                    DataSet dscheckLogin = new DataSet();
                    dscheckLogin = oDbUtil.Execute_StoreProc_DataSet("CheckLogin", _dal.GetConnectionString("serverConnection"));
                    if (dscheckLogin != null)
                    {
                        if (dscheckLogin.Tables[0].Rows.Count > 0)
                        {
                            string isalreadylogin = dscheckLogin.Tables[0].Rows[0]["ISLOGGEDIN"].ToString();
                            if (isalreadylogin == "N")
                            {
                                #region Check licence 

                                string securitycode = dscheckLogin.Tables[0].Rows[0]["SECURITY_CODE"].ToString();
                                string defaultpage = dscheckLogin.Tables[0].Rows[0]["DEAULTPAGE"].ToString();
                                string registrationid = dscheckLogin.Tables[0].Rows[0]["REGISTRATION_ID"].ToString();
                                string userlicence = dscheckLogin.Tables[0].Rows[0]["USER_LICENSENO"].ToString();
                            string _isadmin = dscheckLogin.Tables[0].Rows[0]["ISADMIN"].ToString();
                            string Serverdetails = Convert.ToString(securitycode + registrationid);
                                _CheckLic = new SPLINCENSE.CryptoGraphyExample();
                                string _LicValue = Convert.ToString(_CheckLic.Licence(userlicence, Serverdetails));
                                string[] _LicenceDaysLeft = _LicValue.Split('~');
                                if (_LicenceDaysLeft[0] == "0")
                                {
                                    if (Convert.ToInt32(_LicenceDaysLeft[1]) >= 0)
                                    {
                                        licencestaus = _LicenceDaysLeft[1] + " Days Left for License Expire";
                                        _continuelogin = "true";
                                    }
                                    else
                                    {
                                        licencestaus = "License Expired";
                                        _continuelogin = "false";
                                    }
                                }
                                else if (_LicenceDaysLeft[0] == "2")
                                {
                                    licencestaus = "License Expired";
                                    _continuelogin = "false";
                                }
                                else if (_LicenceDaysLeft[0] == "3")
                                {
                                    licencestaus = "System Detail Not Match";
                                    _continuelogin = "false";
                                }
                                else
                                {
                                    licencestaus = "License Not Set";
                                    _continuelogin = "false";
                                }
                                #endregion
                                if (_continuelogin == "true" || _isadmin.ToLower()=="true")
                                {
                                    objchccklogin.Add(new mLogin.mchecklogin()
                                    {
                                        securitycode = dscheckLogin.Tables[0].Rows[0]["SECURITY_CODE"].ToString(),
                                        defaultpage = dscheckLogin.Tables[0].Rows[0]["DEAULTPAGE"].ToString(),
                                        registrationid = dscheckLogin.Tables[0].Rows[0]["REGISTRATION_ID"].ToString(),
                                        imgpath = dscheckLogin.Tables[0].Rows[0]["IMG_PATH"].ToString(),
                                        dkimg = dscheckLogin.Tables[0].Rows[0]["DK_IMG"].ToString(),
                                        regid = dscheckLogin.Tables[0].Rows[0]["REGID"].ToString(),
                                        companyname = dscheckLogin.Tables[0].Rows[0]["COMPANY_NAME"].ToString(),
                                        username = dscheckLogin.Tables[0].Rows[0]["USER_NAME"].ToString(),
                                        companycode = dscheckLogin.Tables[0].Rows[0]["COMPANY_CODE"].ToString(),
                                        mainlogo = dscheckLogin.Tables[0].Rows[0]["MAIN_LOGO"].ToString(),
                                        companyid = dscheckLogin.Tables[0].Rows[0]["COMPANYID"].ToString(),
                                        userlicence = dscheckLogin.Tables[0].Rows[0]["USER_LICENSENO"].ToString(),
                                        fyear = dscheckLogin.Tables[0].Rows[0]["FYEAR"].ToString(),
                                        acyear = dscheckLogin.Tables[0].Rows[0]["ACYEAR"].ToString(),
                                        _continuelogin = _continuelogin,
                                        licencestaus = licencestaus,
                                        useremail = _pcl.username,
                                        acdatefrom = dscheckLogin.Tables[0].Rows[0]["AC_DATE_FROM"].ToString(),
                                        acdateto = dscheckLogin.Tables[0].Rows[0]["AC_DATE_TO"].ToString(),
                                        otpreq = dscheckLogin.Tables[0].Rows[0]["OTP_REQUIRED"].ToString(),
                                        otpmobile = dscheckLogin.Tables[0].Rows[0]["MOBILE_NO"].ToString(),
                                        userimage = dscheckLogin.Tables[0].Rows[0]["USER_IMG"].ToString(),
                                        whitelabelname = dscheckLogin.Tables[0].Rows[0]["WHITE_LABEL_NAME"].ToString(),
                                        isadmin = dscheckLogin.Tables[0].Rows[0]["ISADMIN"].ToString(),

                                        margintop = dscheckLogin.Tables[0].Rows[0]["MARGIN_TOP"].ToString(),
                                        marginright = dscheckLogin.Tables[0].Rows[0]["MARGIN_RIGHT"].ToString(),
                                        marginbottom = dscheckLogin.Tables[0].Rows[0]["MARGIN_BOTTOM"].ToString(),
                                        marginleft = dscheckLogin.Tables[0].Rows[0]["MARGIN_LEFT"].ToString(),
                                        width = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WIDTH"]),
                                        height = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["HEIGHT"]),
                                        logopath = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["LOGOPATH"]),

                                        wlheight = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WL_HEIGHT"]),
                                        wlwidth = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WL_WIDTH"]),
                                        wlmarginleft = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WL_MARGIN_LEFT"]),
                                        wlmargintop = Convert.ToString(dscheckLogin.Tables[0].Rows[0]["WL_MARGIN_TOP"]),


                                    });
                                    _Return = "true";
                                }
                                else
                                {
                                    _Return = _cc.Message("i", licencestaus);
                                }
                            }
                            else
                            {
                                _Return = _cc.Message("e", "Conflict-User Already Login");
                            }

                        }
                        else
                        {
                            _Return = _cc.Message("e", "Unauthorized-Invalid Username or password");


                        }
                    }
                    else
                    {
                        _Return = _cc.Message("e", "Unauthorized-Invalid Username or password");
                    }
                }
                catch (Exception ex)
                {
                    _Return = _cc.Message("e", "Exception:" + ex.Message);
                }
                finally
                {
                    _dal.Dispose();
                    _cc.Dispose();
                }
                if (_Return == "true")
                {
                    var response = new
                    {
                        Success = true,
                        Responsedata = objchccklogin,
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
        [Route("CheckAuthentication")]
        public IActionResult CheckAuthentication(pLogin.pCheckLogin _pcl)
        {
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            dataclass.DataClass oDbUtil;
            jwtAuthentication jwa = new jwtAuthentication();
          
            string _Return;
            string message="";
            string _continuelogin = "false";
            string licencestaus = "";
            string Serverdetails = "";
            string _LicValue = "";
          
            SPLINCENSE.CryptoGraphyExample _CheckLic;
            //List<mLogin.mchecklogin> objchccklogin = new List<mLogin.mchecklogin>();
            List<mLogin.mAuthLogin> objmAuthLogin = new List<mLogin.mAuthLogin>();

            try
            {
                oDbUtil = new dataclass.DataClass();
                oDbUtil.AddParameters("@USER_EMAILID", DBUtilDBType.Varchar, DBUtilDirection.In, 25, _pcl.username);
                oDbUtil.AddParameters("@USER_PASSWORD", DBUtilDBType.Varchar, DBUtilDirection.In, 25, _pcl.password);
                DataSet dscheckLogin = oDbUtil.Execute_StoreProc_DataSet("AuthenticationLogin", _dal.GetConnectionString("serverConnection"));
               

                if (dscheckLogin != null && dscheckLogin.Tables[0].Rows.Count > 0)
                {
                    string isalreadylogin = dscheckLogin.Tables[0].Rows[0]["ISLOGGEDIN"].ToString();
                    if (isalreadylogin == "N")
                    {
                        _continuelogin = "true";

                        string securitycode = dscheckLogin.Tables[0].Rows[0]["SECURITY_CODE"].ToString();
                      
                        string registrationid = dscheckLogin.Tables[0].Rows[0]["REGISTRATION_ID"].ToString();
                        string userlicence = dscheckLogin.Tables[0].Rows[0]["USER_LICENSENO"].ToString();
                        string _isadmin = dscheckLogin.Tables[0].Rows[0]["ISADMIN"].ToString();

                        Serverdetails = Convert.ToString(securitycode + registrationid);
                        _CheckLic = new SPLINCENSE.CryptoGraphyExample();
                        _LicValue = Convert.ToString(_CheckLic.Licence(userlicence, Serverdetails));
                        string[] _LicenceDaysLeft = _LicValue.Split('~');
                        if (_LicenceDaysLeft[0] == "0")
                        {
                            if (Convert.ToInt32(_LicenceDaysLeft[1]) >= 0)
                            {
                                licencestaus = _LicenceDaysLeft[1] + " Days Left for License Expire";
                                _continuelogin = "true";
                            }
                            else
                            {
                                licencestaus = "License Expired";
                                _continuelogin = "false";
                            }
                        }
                        else if (_LicenceDaysLeft[0] == "2")
                        {
                            licencestaus = "License Expired";
                            _continuelogin = "false";
                        }
                        else if (_LicenceDaysLeft[0] == "3")
                        {
                            licencestaus = "System Detail Not Match";
                            _continuelogin = "false";
                        }
                        else
                        {
                            licencestaus = "License Not Set";
                            _continuelogin = "false";
                        }
                        if (_continuelogin == "true" || _isadmin.ToLower()=="true" )
                        {
                            string token = jwa.GenerateJwtToken(userlicence,
                                  dscheckLogin.Tables[0].Rows[0]["SECURITY_CODE"].ToString(),
                                  _config["Jwt:Key"], _config["Jwt:Issuer"]
                                  );
                            objmAuthLogin.Add(new mLogin.mAuthLogin()
                            {
                                licenceno = userlicence,
                                continuelogin = _continuelogin,
                                token = token
                            });
                            _Return = "true";

                        }
                        else
                        {
                            message= _cc.Message("i", licencestaus);
                            _Return = "flase";
                        }
                        
                    }
                    else
                    {
                        message = _cc.Message("e", "Conflict-User Already Login");
                        _Return = "flase";
                    }
                }
                else
                {
                    message = _cc.Message("e", "Unauthorized-Invalid Username or password");
                    _Return = "flase";
                }
            }
            catch (Exception ex)
            {
                message = _cc.Message("e", "Exception Occurs.");
                _Return = "flase";
            }
            finally
            {
                _dal.Dispose();
                _cc.Dispose();
            }

            if (_Return == "true")
            {
                return Ok(new { Success = true, Responsedata = objmAuthLogin });
            }
            else
            {
                return Ok(new { Success = false, Responsedata = message });
            }
        }

        [Authorize]
        [HttpPost]
        [Route("GetUserProfile")]
        public IActionResult GetUserProfile(Param.pLogin.pGetUserProfile _pGup)
        {
            //var licenceno = User.FindFirst(ClaimTypes.Name)?.Value;
            //var securitycode = User.FindFirst(ClaimTypes.Authentication)?.Value;
            string saveflag = "F";
            SPLINCENSE.CryptoGraphyExample _CheckLic;
            Helper.Dal _dal = new Helper.Dal();
            jwtAuthentication jwa = new jwtAuthentication();

            globalservices.CommanClass _cc = new CommanClass();
            dataclass.DataClass oDbUtil;
            string _Return="";
            List<mLogin.mGetUserProfile> objgetuserprofile = new List<mLogin.mGetUserProfile>();
            string licencestaus = "";
            string _continuelogin = "";



            string authHeader = Request.Headers["Authorization"];

            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                _Return = "Invalid or missing Authorization header.";
            }
            else
            {
                string token = authHeader.Substring("Bearer ".Length).Trim();
                string jwttoken = authHeader.Substring("Bearer ".Length).Trim();
                var claims = _cc.DecodeJwtToken(jwttoken, _config["Jwt:Key"]);
                if (claims == null)
                {
                    _Return = "Invalid token.";
                }
                else
                {
                    var licenceno = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value;
                    var securitycode = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/authentication")?.Value;
                    var expiration = User.FindFirst("exp")?.Value;
                    var issuer = User.FindFirst("iss")?.Value;
                    var audience = User.FindFirst("aud")?.Value;
                    if (_pGup.licenceno == licenceno)
                    {

                        oDbUtil = new dataclass.DataClass();
                        oDbUtil.AddParameters("@USER_LICENSENO", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pGup.licenceno);

                        DataSet dsGetUserProfile = new DataSet();
                        dsGetUserProfile = oDbUtil.Execute_StoreProc_DataSet("UserProFile_Get", _dal.GetConnectionString("serverConnection"));


                        string registrationid = dsGetUserProfile.Tables[0].Rows[0]["REGISTRATION_ID"].ToString();
                        string userlicence = dsGetUserProfile.Tables[0].Rows[0]["USER_LICENSENO"].ToString();
                        string _isadmin = dsGetUserProfile.Tables[0].Rows[0]["ISADMIN"].ToString();

                        string Serverdetails = Convert.ToString(securitycode + registrationid);
                        _CheckLic = new SPLINCENSE.CryptoGraphyExample();
                        string _LicValue = Convert.ToString(_CheckLic.Licence(userlicence, Serverdetails));
                        string[] _LicenceDaysLeft = _LicValue.Split('~');
                        if (_LicenceDaysLeft[0] == "0")
                        {
                            if (Convert.ToInt32(_LicenceDaysLeft[1]) >= 0)
                            {
                                licencestaus = _LicenceDaysLeft[1] + " Days Left for License Expire";
                                _continuelogin = "true";
                            }
                            else
                            {
                                licencestaus = "License Expired";
                                _continuelogin = "false";
                            }
                        }
                        else if (_LicenceDaysLeft[0] == "2")
                        {
                            licencestaus = "License Expired";
                            _continuelogin = "false";
                        }
                        else if (_LicenceDaysLeft[0] == "3")
                        {
                            licencestaus = "System Detail Not Match";
                            _continuelogin = "false";
                        }
                        else
                        {
                            licencestaus = "License Not Set";
                            _continuelogin = "false";
                        }


                        if (dsGetUserProfile != null && dsGetUserProfile.Tables[0].Rows.Count > 0 && (_continuelogin == "true"|| _isadmin.ToLower()=="true"))
                        {
                            objgetuserprofile.Add(new mLogin.mGetUserProfile()
                            {
                                securitycode = dsGetUserProfile.Tables[0].Rows[0]["SECURITY_CODE"].ToString(),
                                defaultpage = dsGetUserProfile.Tables[0].Rows[0]["DEAULTPAGE"].ToString(),
                                registrationid = dsGetUserProfile.Tables[0].Rows[0]["REGISTRATION_ID"].ToString(),
                                imgpath = dsGetUserProfile.Tables[0].Rows[0]["IMG_PATH"].ToString(),
                                dkimg = dsGetUserProfile.Tables[0].Rows[0]["DK_IMG"].ToString(),
                                regid = dsGetUserProfile.Tables[0].Rows[0]["REGID"].ToString(),
                                companyname = dsGetUserProfile.Tables[0].Rows[0]["COMPANY_NAME"].ToString(),
                                username = dsGetUserProfile.Tables[0].Rows[0]["USER_NAME"].ToString(),
                                companycode = dsGetUserProfile.Tables[0].Rows[0]["COMPANY_CODE"].ToString(),
                                mainlogo = dsGetUserProfile.Tables[0].Rows[0]["MAIN_LOGO"].ToString(),
                                companyid = dsGetUserProfile.Tables[0].Rows[0]["COMPANYID"].ToString(),
                                userlicence = dsGetUserProfile.Tables[0].Rows[0]["USER_LICENSENO"].ToString(),
                                licencestaus = licencestaus,
                                fyear = dsGetUserProfile.Tables[0].Rows[0]["FYEAR"].ToString(),
                                acyear = dsGetUserProfile.Tables[0].Rows[0]["ACYEAR"].ToString(),
                                useremail = dsGetUserProfile.Tables[0].Rows[0]["USER_EMAILID"].ToString(),
                                acdatefrom = dsGetUserProfile.Tables[0].Rows[0]["AC_DATE_FROM"].ToString(),
                                acdateto = dsGetUserProfile.Tables[0].Rows[0]["AC_DATE_TO"].ToString(),
                                otpreq = dsGetUserProfile.Tables[0].Rows[0]["OTP_REQUIRED"].ToString(),
                                otpmobile = dsGetUserProfile.Tables[0].Rows[0]["MOBILE_NO"].ToString(),
                                userimage = dsGetUserProfile.Tables[0].Rows[0]["USER_IMG"].ToString(),
                                whitelabelname = dsGetUserProfile.Tables[0].Rows[0]["WHITE_LABEL_NAME"].ToString(),
                                isadmin = dsGetUserProfile.Tables[0].Rows[0]["ISADMIN"].ToString(),
                                margintop = dsGetUserProfile.Tables[0].Rows[0]["MARGIN_TOP"].ToString(),
                                marginright = dsGetUserProfile.Tables[0].Rows[0]["MARGIN_RIGHT"].ToString(),
                                marginbottom = dsGetUserProfile.Tables[0].Rows[0]["MARGIN_BOTTOM"].ToString(),
                                marginleft = dsGetUserProfile.Tables[0].Rows[0]["MARGIN_LEFT"].ToString(),
                                width = Convert.ToString(dsGetUserProfile.Tables[0].Rows[0]["WIDTH"]),
                                height = Convert.ToString(dsGetUserProfile.Tables[0].Rows[0]["HEIGHT"]),
                                logopath = Convert.ToString(dsGetUserProfile.Tables[0].Rows[0]["LOGOPATH"]),
                                wlheight = Convert.ToString(dsGetUserProfile.Tables[0].Rows[0]["WL_HEIGHT"]),
                                wlwidth = Convert.ToString(dsGetUserProfile.Tables[0].Rows[0]["WL_WIDTH"]),
                                wlmarginleft = Convert.ToString(dsGetUserProfile.Tables[0].Rows[0]["WL_MARGIN_LEFT"]),
                                wlmargintop = Convert.ToString(dsGetUserProfile.Tables[0].Rows[0]["WL_MARGIN_TOP"]),

                            });
                            saveflag = "T";
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Unauthorized-Invalid Username or password");
                        }
                    }
                    else
                    {
                        saveflag = "F";
                    }
                }

            }

            if (saveflag == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = objgetuserprofile,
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

        //private string GenerateJwtToken(string licencekey,string securitycode)
        //{
        //    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        //    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        //    var claims = new[] {
        //        new Claim(ClaimTypes.Name, licencekey),
        //        new Claim(ClaimTypes.Authentication, securitycode)                    
        //    };
        //    var token = new JwtSecurityToken(
        //        _config["Jwt:Issuer"],
        //        _config["Jwt:Issuer"],
        //        claims,
        //        expires: DateTime.Now.AddHours(6),
        //        signingCredentials: credentials);
        //    return new JwtSecurityTokenHandler().WriteToken(token);
        //}
    }
}
