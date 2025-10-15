using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clib;
using globalservices;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicenseController : Controller
    {
        private readonly IConfiguration _config;
        public LicenseController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost]
        [Route("LicenseGenerateSave")]
        public IActionResult LicenseGenerateSave(Param.pLicence _pls)
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pls.tokan));
            checkduplicate.CheckDuplicate _cd = new checkduplicate.CheckDuplicate(_dal.GetConnectionString(_pls.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string servertext = "";
            string _nxtdate = "";
            string updatedlicenseno = "";
            /*       protected void dbLicense_RowCommand(object sender, GridViewCommandEventArgs e)
               {*/
            try
            {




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
                        if (_pls.securitycode == securitycode)
                        {
                            _clib = new Clib(_dal.GetConnectionString(_pls.tokan));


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

                        else
                        {
                            saveflag = "F";
                        }


                    }
                }
            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                // _clib.RollBack();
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

