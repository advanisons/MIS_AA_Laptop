using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Threading.Tasks;
//using Newtonsoft.Json.Linq;
using checkduplicate;
using clib;
using globalservices;

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Registration : ControllerBase
    {
        // GET: Registration
        Clib _clib,_clib1;
        //DataClass oDbUtil;
        CommanClass _cc,_cc1;
     //   SPLINCENSE.CryptoGraphyExample _CheckLic;

        private readonly IConfiguration _configuration;

        string _Return;
        public Registration(IConfiguration configuration)
        {  
            this._configuration = configuration;
        }



        [HttpPost]
        [Route("RegisttrationSave")]
        public IActionResult RegisttrationSave(Param.pRegistration _pls)
        {
            string _Return = "";
            string saveflag = "";
            string password = "";
            string userID = "";
            string servertokan = "";
            string isloggedin = "N";
            string isactiveuser = "1";
            string Flagremail = "", Flaguemail = "", Flagremobile = "";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pls.tokan));
            clib.Clib _clib1 = new Clib(_dal.GetConnectionString(_pls.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pls.tokan));
            checkduplicate.CheckDuplicate _cd1 = new CheckDuplicate(_dal.GetConnectionString(_pls.securitycode));
            globalservices.CommanClass _cc = new CommanClass();
            globalservices.CommanClass _cc1 = new CommanClass();
            try
            {

                if (_pls.regdate == null || _pls.regdate == "")
                {
                    _pls.regdate = "NULL";
                }
                else
                {
                    string _recdt = _pls.regdate;
                    var datestring = _recdt;
                    var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                    _pls.regdate = date.ToString("dd-MMM-yyyy");
                }
                _cc = new CommanClass();


                string _checkuemail = _cd1.CheckDuplicateRecord("USER_EMAILID", "USR_INFO", _pls.useremail);
                if (_checkuemail == "NF")
                {
                    Flaguemail = "Y";
                }
                else
                {
                    Flaguemail = "N";
                }

                string _checkremail = _cd.CheckDuplicateRecord("USER_EMAILID", "REGISTRATION", _pls.useremail);
                if (_checkremail == "NF")
                {
                    Flagremail = "Y";
                }
                else
                {
                    Flagremail = "N";
                }


                string _checkrmobile = _cd.CheckDuplicateRecord("MOBILE_NO", "REGISTRATION", _pls.phonenumber);
                if (_checkrmobile == "NF")
                {
                    Flagremobile = "Y";
                }
                else
                {
                    Flagremobile = "N";
                }


                if (Flagremail == "Y" && Flaguemail == "Y" && Flagremobile == "Y") //ContinueFlagcode == "Y" && 
                {


                    _clib = new Clib(_dal.GetConnectionString(_pls.securitycode));

                    _clib.Connect();
                    _clib.Begin();


                    //password = _cc.GenerateRandomCode(7, "withspecualcharacter");

                    DataSet dsSeqID = new DataSet();

                    dsSeqID = _clib.ExecuteProcedures("SeqVal", "USERID_SEQ");
                    if (dsSeqID != null)
                    {


                        userID = Convert.ToString(dsSeqID.Tables[0].Rows[0][0]);
                        if (dsSeqID != null && dsSeqID.Tables[0].Rows.Count > 0)
                        {
                            userID = Convert.ToString(dsSeqID.Tables[0].Rows[0][0]);
                        }
                        else
                        {
                            userID = "";
                        }
                        if (userID != "")
                        {

                            String Insertregister = "Insert Into USR_INFO (USERID," +
                                 " USERNAME,COMPANYID,ACTIVEUSER,ISACTIVE,USER_EMAILID,SECURITY_CODE,VIEW_ALLTASK,ISMANAGER, ISTASKMANAGER)" +
                                 "Values (" + Convert.ToInt32(userID) + "," +
                                 "'" + Convert.ToString(_pls.username) + "'" + ", " +
                                      Convert.ToInt32(_pls.companyid) + ", " +
                               Convert.ToInt32(isactiveuser) + ", "
                                   + Convert.ToInt32(isactiveuser) + ", " +
                                  "'" + Convert.ToString(_pls.useremail) + "'" + ", " +
                                    "'" + Convert.ToString(_pls.securitycode) + "'" + ", " +
                                      Convert.ToInt32(0) + "," +
                                        Convert.ToInt32(1) + "," +
                                       Convert.ToInt32(1) + ")";
                            if (_clib.ExecuteTSQL(Insertregister) == true)
                            {
                                // _clib.Commit();
                                servertokan = _dal.GetConnectionString("serverConnection");
                                _clib1 = new Clib(servertokan);
                                _clib1.Connect();
                                _clib1.Begin();
                                _cc1 = new CommanClass();
                                String Insertrole = "Insert Into REGISTRATION (REGID," +
                            " USER_NAME,USER_PASSWORD,USER_EMAILID,ISACTIVE,SECURITY_CODE,COMPANYID,MOBILE_NO,ISLOGGEDIN,REGISTRATION_DATE)" +
                            "Values (" + Convert.ToInt32(userID) + "," +
                            "'" + Convert.ToString(_pls.username) + "'" + ", " +
                             "'" + Convert.ToString(_pls.password) + "'" + ", " +
                           "'" + Convert.ToString(_pls.useremail) + "'" + ", "
                              + Convert.ToInt32(1) + ", " +
                             "'" + Convert.ToString(_pls.securitycode) + "'" + ", " +
                             Convert.ToInt32(_pls.companyid) + ", " +
                                "'" + Convert.ToString(_pls.phonenumber) + "'" + ", " +
                                   "'" + Convert.ToString(isloggedin) + "'" + ", " +
                             "'" + Convert.ToString(_pls.regdate) + "'" + ")";
                                if (_clib1.ExecuteTSQL(Insertrole) == true)
                                {
                                    saveflag = "T";
                                    _Return = _cc1.Message("s", "Record Save Successfully.");
                                    _clib.Commit();
                                    _clib1.Commit();

                                }
                                else
                                {
                                    saveflag = "F";
                                    _Return = _cc1.Message("e", "Error in Saving");
                                    _clib.RollBack();
                                    _clib1.RollBack();
                                }

                            }
                            else
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "Error in Saving");

                                _clib.RollBack();
                            }
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Sequence Not Found");
                        }
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("i", "Duplicate Record Found= " + _pls.useremail + "or" + _pls.phonenumber);
                }
            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc1.Message("ex", "Exception Occur:-" + ex.Message);
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
                _clib1.DisposeResources();
                _cd.Dispose();
                _cd1.Dispose();
                _cc.Dispose();
                _cc1.Dispose();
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






        //[HttpPost]
        //[Route("RegisttrationUpdate")]
        //public IActionResult RegisttrationUpdate(Param.pRegistration _pls)
        //{
        //    string _Return = "";
        //    string saveflag = "";
        //    string userID = "";
        //    string servertokan = "";
        //    string isloggedin = "N";
        //    string isactiveuser = "1";
        //    string ContinueFlag = "";
        //    Helper.Dal _dal = new Helper.Dal();
        //    clib.Clib _clib = new Clib(_dal.GetConnectionString(_pls.tokan));
        //    clib.Clib _clib1 = new Clib(_dal.GetConnectionString(_pls.tokan));
        //    checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pls.tokan));
        //    globalservices.CommanClass _cc = new CommanClass();
        //    globalservices.CommanClass _cc1 = new CommanClass();
        //    try
        //    {

        //        if (_pls.regdate == null || _pls.regdate == "")
        //        {
        //            _pls.regdate = "NULL";
        //        }
        //        else
        //        {
        //            string _recdt = _pls.regdate;
        //            var datestring = _recdt;
        //            var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
        //            _pls.regdate = date.ToString("dd-MMM-yyyy");
        //        }

        //        _clib = new Clib(_dal.GetConnectionString(_pls.securitycode));
        //        _clib.Connect();
        //        _clib.Begin();
        //        String UpdateRecord = "UPDATE USR_INFO SET " +
        //                                "USERNAME =" + "'" + Convert.ToString(_pls.username) + "'" + "," +
        //       "USER_EMAILID =" + "'" + Convert.ToString(_pls.useremail) + "'" +

        //                            " WHERE USERID=" + Convert.ToInt32(_pls.editid);


        //        if (_clib.ExecuteTSQL(UpdateRecord) == true)
        //        {
        //            _clib.Commit();
        //            servertokan = _dal.GetConnectionString("serverConnection");
        //            _clib1 = new Clib(servertokan);
        //            _clib1.Connect();
        //            _clib1.Begin();
        //            _cc1 = new CommanClass();

        //            string UpdateRecord1 = "Update REGISTRATION Set " +
        //       "USER_NAME =" + "'" + Convert.ToString(_pls.username) + "'" + "," +
        //       "USER_EMAILID =" + "'" + Convert.ToString(_pls.useremail) + "'" + "," +
        //       "MOBILE_NO =" + "'" + Convert.ToString(_pls.phonenumber) + "'" + "," +
        //       "REGISTRATION_DATE =" + "'" + Convert.ToString(_pls.regdate) + "'" +
        //       " WHERE REGID  =" + Convert.ToInt32(_pls.editid);

        //            if (_clib1.ExecuteTSQL(UpdateRecord1) == true)
        //            {
        //                saveflag = "T";
        //                _Return = _cc1.Message("s", "Record Save Successfully.");
        //                _clib1.Commit();

        //            }
        //            else
        //            {
        //                saveflag = "F";
        //                _Return = _cc1.Message("e", "Error in Saving");
        //                _clib1.RollBack();
        //            }

        //        }
        //        else
        //        {
        //            saveflag = "F";
        //            _Return = _cc1.Message("e", "Error in Updating");
        //            _clib.RollBack();
        //        }




        //    }
        //    catch (Exception ex)
        //    {
        //        saveflag = "F";
        //        _Return = _cc1.Message("ex", "Exception Occur:-" + ex.Message);
        //    }
        //    finally
        //    {
        //        _dal.Dispose();
        //        _clib.DisposeResources();
        //        _clib1.DisposeResources();
        //        _cd.Dispose();
        //        _cc.Dispose();
        //        _cc1.Dispose();
        //    }
        //    if (saveflag == "T")
        //    {
        //        var response = new
        //        {
        //            Success = true,
        //            Responsedata = _Return,
        //        };
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        var response = new
        //        {
        //            Success = false,
        //            Responsedata = _Return,
        //        };
        //        return Ok(response);
        //    }
        //}


















    }
}
