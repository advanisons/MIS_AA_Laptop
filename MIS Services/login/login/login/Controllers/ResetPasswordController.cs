using dataclass;
using globalservices;
using login.Model;
using login.Param;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Runtime.Intrinsics.X86;
using System.Transactions;
using SecurityHelper;
using clib;

namespace login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResetPasswordController : Controller
    {

        [HttpPost]
        [Route("ResetPassword")]
        public IActionResult GetEmailidList(pemailidlist _pel)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            LoginCommanClass sentmail = new LoginCommanClass();
            SecurityHelper.SecurityHelper sh = new SecurityHelper.SecurityHelper();
            string ReturnText = "";

            bool validmail = sentmail.IsValidEmail(_pel.emailid);
            if (validmail == true)
            {
                try
                {

                    if (_pel.urlname != null)
                    {
                        DataClass oDbUtil = new DataClass();
                        oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "jEBb94u1");
                        oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                        oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                        oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pel.emailid);
                        oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                        DataSet ds = new DataSet();
                        ds = oDbUtil.Execute_StoreProc_DataSet("Check_EmailID_Get", _dal.GetConnectionString(_pel.tokan));
                        if (ds != null)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    string useremailid = Convert.ToString(ds.Tables[0].Rows[i]["USER_EMAILID"]);
                                    string registrationid = Convert.ToString(ds.Tables[0].Rows[i]["REGISTRATION_ID"]);
                                    string mail_userid = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_USERID"]);
                                    string mail_password = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_PASSWORD"]);
                                    string mail_port = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_PORT"]);
                                    string mail_host = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_HOST"]);
                                    string from_email = Convert.ToString(ds.Tables[0].Rows[i]["FROM_EMAIL"]);
                                    string emailid = Convert.ToString(ds.Tables[0].Rows[i]["EMAILID"]);
                                    string saltvalue = Convert.ToString(ds.Tables[0].Rows[i]["SALTVALUE"]);
                                    string companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYID"]);
                                    string _urlcode = Convert.ToString(ds.Tables[0].Rows[i]["URL_CODE"]);

                                    if (_urlcode != null && _urlcode.Length >0)
                                    {
                                        if (_pel.urlname.Contains(_urlcode))
                                        {
                                            string companyname = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_NAME"]);

                                            if (saltvalue == null | saltvalue == "")
                                            {
                                                saveflag = "F";
                                                _Return = _cc.Message("e", "Company Detail Mismatched.");
                                            }
                                            else
                                            {

                                                string _rev = companyid + "xIqcwydgH" + registrationid;
                                                string _plaintext = useremailid;
                                                //http://brick.hkitechnologies.com/fg
                                                //http://localhost:5000
                                                string signedUrl = sh.GenerateSignedUrl(_dal.GetConfigurationValue("baseurl"), _rev, 300, saltvalue);


                                                saveflag = "T";
                                                /*sentmail.SendMail("pepedonotreply@gmail.com", "dharmendra@hkiinfotech.com", "test subject", "test body", "smtp.gmail.com","pepedonotreply@gmail.com", "yrkcwhantjfxofal", "587", true);*/
                                                //bool isSent = sentmail.SendMail("pepedonotreply@gmail.com", "dharmendra@hkiinfotech.com", "Reset Password",
                                                //    signedUrl, "smtp.gmail.com", "pepedonotreply@gmail.com", "yrkcwhantjfxofal", 587, true);
                                                bool isSent = sentmail.SendMail(from_email, useremailid, "Reset Password For Company:" + companyname,
                                                    signedUrl, mail_host, mail_userid, mail_password, Convert.ToInt16(mail_port), true);

                                                if (isSent == true)
                                                {
                                                    ReturnText = "Email sent successfully To Your Register Email Id For Company : " + companyname;
                                                    saveflag = "T";
                                                }
                                                else
                                                {
                                                    saveflag = "F";
                                                    ReturnText = "Email sending failed.";
                                                }
                                            }
                                        }
                                        
                                    }
                                   
                                }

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
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Error in sending mail");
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

            }
            else
            {
                saveflag = "F";
                _Return = "Email id is not valid";
            }

            var response = (Object)null;
            if (saveflag == "T")
            {
                        response = new
                        {
                            Success = true,
                            Responsedata = _Return,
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
        [Route("UsrChangePassword")]
        public IActionResult UsrChangePassword(Param.pusrchangepass _pucp)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pucp.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
              
                            string UpdateRecord = "Update REGISTRATION Set " +
                             "USER_PASSWORD =" + "'" + Convert.ToString(_pucp.newpassword) + "'" +
                              " WHERE USER_LICENSENO =" + "'" + Convert.ToString(_pucp.license) + "'";

                            if (_clib.ExecuteTSQL(UpdateRecord) == true)
                            {
                                saveflag = "T";
                                _Return = _cc.Message("s", "Password Update Successfully");

                            }
                            else
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "Error in Password Updating");
                            }

                        
                
                if (saveflag == "T")
                {
                    _clib.Commit();
                }
                else
                {
                    _clib.RollBack();
                }
            }
            catch (Exception ex)
            {
                saveflag = "F";
                _clib.RollBack();
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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

    }
}
