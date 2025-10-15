using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using masters.Param;
using masters.Model;
using clib;
using checkduplicate;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : Controller
    {

        [HttpPost]
        [Route("GetEmployeeDetails")]
        public IActionResult GetEmployeeDetails(pEmployeeDetails _pAcc)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mEmployeeDetails> objempdetail = new List<mEmployeeDetails>();
            List<mEmployeeDetailslist> objempdetaillist = new List<mEmployeeDetailslist>();
            List<mreporttolist> objreportlist = new List<mreporttolist>();
            List<mImages> objimg = new List<mImages>();
            try
            {
                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@Querytype", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pAcc.querytype);
                oDbUtil.AddParameters("@AccountID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pAcc.accid);
                oDbUtil.AddParameters("@AccTypeId", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pAcc.acctypeid);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pAcc.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pAcc.isactive);


                DataSet dsAccount = new DataSet();
                dsAccount = oDbUtil.Execute_StoreProc_DataSet("EmployeeDetails_Get", _dal.GetConnectionString(_pAcc.tokan));
                if (dsAccount != null)
                {
                    if (dsAccount.Tables[0].Rows.Count > 0)
                    {
                        switch (_pAcc.querytype)
                        {
                            case "fKjPYnY1":

                                for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                {
                                    objempdetail.Add(new mEmployeeDetails()
                                    {
                                        acctypeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_TYPEID"]),
                                        acctype = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_TYPE"]),
                                        accid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_ID"]),
                                        accdtlid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_DTLID"]),
                                        accname = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_NAME"]),
                                        acccode = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_CODE"]),
                                        firstname = Convert.ToString(dsAccount.Tables[0].Rows[i]["FIRSTNAME"]),
                                        middlename = Convert.ToString(dsAccount.Tables[0].Rows[i]["MIDDLENAME"]),

                                        lastname = Convert.ToString(dsAccount.Tables[0].Rows[i]["LASTNAME"]),
                                        partytypeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["PARTYTYPEID"]),
                                        gradeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["GRADEID"]),
                                        password = Convert.ToString(dsAccount.Tables[0].Rows[i]["E_Password"]),
                                        partytype = Convert.ToString(dsAccount.Tables[0].Rows[i]["PARTYTYPE"]),
                                        grade = Convert.ToString(dsAccount.Tables[0].Rows[i]["GRADE"]),
                                        mobile = Convert.ToString(dsAccount.Tables[0].Rows[i]["MOBILE"]),
                                        address = Convert.ToString(dsAccount.Tables[0].Rows[i]["ADDRESS"]),
                                        city = Convert.ToString(dsAccount.Tables[0].Rows[i]["CITY"]),

                                        state = Convert.ToString(dsAccount.Tables[0].Rows[i]["STATE"]),
                                        zip = Convert.ToString(dsAccount.Tables[0].Rows[i]["ZIP"]),
                                        sex = Convert.ToString(dsAccount.Tables[0].Rows[i]["SEX"]),
                                        email = Convert.ToString(dsAccount.Tables[0].Rows[i]["EMAIL"]),
                                        department = Convert.ToString(dsAccount.Tables[0].Rows[i]["DEPARTMENT"]),
                                        designation = Convert.ToString(dsAccount.Tables[0].Rows[i]["DESIGNATION"]),
                                        noticeperiod = Convert.ToString(dsAccount.Tables[0].Rows[i]["NOTICEPERIOD"]),
                                        reason = Convert.ToString(dsAccount.Tables[0].Rows[i]["REASON_LEAVING"]),
                                        adharno = Convert.ToString(dsAccount.Tables[0].Rows[i]["AADHAR"]),

                                        pan = Convert.ToString(dsAccount.Tables[0].Rows[i]["PAN"]),
                                        bloodgroup = Convert.ToString(dsAccount.Tables[0].Rows[i]["BLOOD_GROUP"]),
                                        reportto = Convert.ToString(dsAccount.Tables[0].Rows[i]["REPORT_TO_ID"]),
                                        isactive = Convert.ToString(dsAccount.Tables[0].Rows[i]["ISACTIVE"]),
                                        dob = Convert.ToString(dsAccount.Tables[0].Rows[i]["DOB"]),
                                        marrigeanvdt = Convert.ToString(dsAccount.Tables[0].Rows[i]["MARRIGE_ANV_DT"]),
                                        joiningdate = Convert.ToString(dsAccount.Tables[0].Rows[i]["JOINING_DT"]),
                                        resigndt = Convert.ToString(dsAccount.Tables[0].Rows[i]["RESIGNATION_DT"]),
                                        lastworkingdt = Convert.ToString(dsAccount.Tables[0].Rows[i]["LAST_WORKING_DT"]),
                                        pictureimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["PICTURE_IMG"]),
                                        signatureimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["SIGNATURE_IMG"]),
                                        registrationid = Convert.ToString(dsAccount.Tables[0].Rows[i]["REGISTRATION_ID"]),
                                        qualification = Convert.ToString(dsAccount.Tables[0].Rows[i]["QUALIFICATION"]),
                                        ccid = Convert.ToString(dsAccount.Tables[0].Rows[i]["CC_ID"]),
                                        countrycode = Convert.ToString(dsAccount.Tables[0].Rows[i]["COUNTRY_CODE"]),
                                        ispic = Convert.ToString(dsAccount.Tables[0].Rows[i]["IS_PIC"]),
                                        issign = Convert.ToString(dsAccount.Tables[0].Rows[i]["IS_SIGN"]),
                                    });
                                }
                                saveflag = "T";
                                break;

                            case "Zy2J27f2":

                                for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                {
                                    objimg.Add(new mImages()
                                    {

                                        accid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_ID"]),
                                        pictureimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["PICTURE_IMG"]),
                                        signatureimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["SIGNATURE_IMG"]),

                                    });
                                }
                                saveflag = "T";
                                break;

                            case "kyZyJfX3":


                                for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                {
                                    objempdetaillist.Add(new mEmployeeDetailslist()
                                    {
                                        acctypeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_TYPEID"]),
                                        acctype = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_TYPE"]),
                                        accid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_ID"]),
                                        accdtlid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_DTLID"]),
                                        accname = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_NAME"]),
                                        acccode = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_CODE"]),
                                        firstname = Convert.ToString(dsAccount.Tables[0].Rows[i]["FIRSTNAME"]),
                                        middlename = Convert.ToString(dsAccount.Tables[0].Rows[i]["MIDDLENAME"]),

                                        lastname = Convert.ToString(dsAccount.Tables[0].Rows[i]["LASTNAME"]),
                                        partytypeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["PARTYTYPEID"]),
                                        gradeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["GRADEID"]),
                                        password = Convert.ToString(dsAccount.Tables[0].Rows[i]["E_Password"]),
                                        partytype = Convert.ToString(dsAccount.Tables[0].Rows[i]["PARTYTYPE"]),
                                        grade = Convert.ToString(dsAccount.Tables[0].Rows[i]["GRADE"]),
                                        mobile = Convert.ToString(dsAccount.Tables[0].Rows[i]["MOBILE"]),
                                        phoneno = Convert.ToString(dsAccount.Tables[0].Rows[i]["PHONE"]),
                                        address = Convert.ToString(dsAccount.Tables[0].Rows[i]["ADDRESS"]),
                                        city = Convert.ToString(dsAccount.Tables[0].Rows[i]["CITY"]),

                                        state = Convert.ToString(dsAccount.Tables[0].Rows[i]["STATE"]),
                                        zip = Convert.ToString(dsAccount.Tables[0].Rows[i]["ZIP"]),
                                        sex = Convert.ToString(dsAccount.Tables[0].Rows[i]["SEX"]),
                                        email = Convert.ToString(dsAccount.Tables[0].Rows[i]["EMAIL"]),
                                        department = Convert.ToString(dsAccount.Tables[0].Rows[i]["DEPARTMENT"]),
                                        designation = Convert.ToString(dsAccount.Tables[0].Rows[i]["DESIGNATION"]),
                                        noticeperiod = Convert.ToString(dsAccount.Tables[0].Rows[i]["NOTICEPERIOD"]),
                                        reason = Convert.ToString(dsAccount.Tables[0].Rows[i]["REASON_LEAVING"]),
                                        adharno = Convert.ToString(dsAccount.Tables[0].Rows[i]["AADHAR"]),

                                        pan = Convert.ToString(dsAccount.Tables[0].Rows[i]["PAN"]),
                                        bloodgroup = Convert.ToString(dsAccount.Tables[0].Rows[i]["BLOOD_GROUP"]),
                                        reportto = Convert.ToString(dsAccount.Tables[0].Rows[i]["REPORT_TO_ID"]),
                                        reportingto = Convert.ToString(dsAccount.Tables[0].Rows[i]["REPORTING_TO"]),
                                        loginuserid = Convert.ToString(dsAccount.Tables[0].Rows[i]["LOGIN_USER_ID"]),
                                        loginuser = Convert.ToString(dsAccount.Tables[0].Rows[i]["LOGINUSER"]),
                                        isactive = Convert.ToString(dsAccount.Tables[0].Rows[i]["ISACTIVE"]),
                                        dob = Convert.ToString(dsAccount.Tables[0].Rows[i]["DOB"]),
                                        marrigeanvdt = Convert.ToString(dsAccount.Tables[0].Rows[i]["MARRIGE_ANV_DT"]),
                                        joiningdate = Convert.ToString(dsAccount.Tables[0].Rows[i]["JOINING_DT"]),
                                        resigndt = Convert.ToString(dsAccount.Tables[0].Rows[i]["RESIGNATION_DT"]),
                                        lastworkingdt = Convert.ToString(dsAccount.Tables[0].Rows[i]["LAST_WORKING_DT"]),
                                        pictureimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["PICTURE_IMG"]),
                                        signatureimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["SIGNATURE_IMG"]),
                                        registrationid = Convert.ToString(dsAccount.Tables[0].Rows[i]["REGISTRATION_ID"]),
                                        qualification = Convert.ToString(dsAccount.Tables[0].Rows[i]["QUALIFICATION"]),
                                        ccid = Convert.ToString(dsAccount.Tables[0].Rows[i]["CC_ID"]),
                                        countrycode = Convert.ToString(dsAccount.Tables[0].Rows[i]["COUNTRY_CODE"]),
                                        ispic = Convert.ToString(dsAccount.Tables[0].Rows[i]["IS_PIC"]),
                                        issign = Convert.ToString(dsAccount.Tables[0].Rows[i]["IS_SIGN"]),
                                    });
                                }
                                saveflag = "T";
                                break;


                            case "qwEuu5E4":

                            case "fSY9xuf5":
                                for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                {
                                    objreportlist.Add(new mreporttolist()
                                    {
                                        reportto = Convert.ToString(dsAccount.Tables[0].Rows[i]["Report_ToID"]),
                                        reportingto = Convert.ToString(dsAccount.Tables[0].Rows[i]["REPORTING_ToName"]),
                                    });
                                }
                                saveflag = "T";
                                break;
                        }
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Record Not Found");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Record Not Found");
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
                switch (_pAcc.querytype)
                {
                    case "fKjPYnY1":

                        response = new
                        {
                            Success = true,
                            Responsedata = objempdetail,
                        };
                        break;
                    case "Zy2J27f2":

                        response = new
                        {
                            Success = true,
                            Responsedata = objimg,
                        };
                        break;
                    case "kyZyJfX3":


                        response = new
                        {
                            Success = true,
                            Responsedata = objempdetaillist,
                        };
                        break;
                    case "qwEuu5E4":
                    case "fSY9xuf5":


                        response = new
                        {
                            Success = true,
                            Responsedata = objreportlist,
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
        [Route("SaveEmployeeDetails")]
        public async Task<IActionResult> SaveEmployeeDetails()
        {
            string _Return = "", saveflag = "";
            string _UploadFileID = "";
            string fileImage = "";
            string fileNamefile = "";
            string folderNameImg = "";
            string SuccessFlag = "F";
            string _dobdt;
            string _dchecklogusr;
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            checkduplicate.CheckDuplicate _cd;
            globalservices.CommanClass _cc = new CommanClass();
            string ACCID, ACCDTLID, ACCODTLID;

            try
            {
                var formCollection = await Request.ReadFormAsync();


                string _tokan = Convert.ToString(formCollection["tokan"]);
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
               
                string _accgroupid = Convert.ToString(formCollection["accgroupid"]);
                string _accccategoryid = Convert.ToString(formCollection["accccategoryid"]);
                string _acctypeid = Convert.ToString(formCollection["acctypeid"]);
                string _partytype = Convert.ToString(formCollection["partytype"]);
                string _gradeid = Convert.ToString(formCollection["gradeid"]);
                string _userid = Convert.ToString(formCollection["userid"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);
                string _firstname = Convert.ToString(formCollection["firstname"]);
                string _middlename = Convert.ToString(formCollection["middlename"]);
                string _lastname = Convert.ToString(formCollection["lastname"]);

                string _acccode = Convert.ToString(formCollection["memberid"]);
                string _accname = Convert.ToString(formCollection["accname"]);
                string _address = Convert.ToString(formCollection["address"]) == "null" ? "-" : Convert.ToString(formCollection["address"]);
                string _city = Convert.ToString(formCollection["city"]) == "null" ? "-" : Convert.ToString(formCollection["city"]);
                string _state = Convert.ToString(formCollection["state"]);
                string _zipCode = Convert.ToString(formCollection["zipcode"]) == "null" ? "-" : Convert.ToString(formCollection["zipcode"]);
                string _mobileno = Convert.ToString(formCollection["mobileno"]) == "null" ? "-" : Convert.ToString(formCollection["mobileno"]);
                string _email = Convert.ToString(formCollection["email"]) == "null" ? "-" : Convert.ToString(formCollection["email"]);
                string _registrationid = Convert.ToString(formCollection["registrationid"]) == "null" ? "null" : "'" + Convert.ToString(formCollection["registrationid"]) + "'";
                string _qualification = Convert.ToString(formCollection["qualification"]) == "null" ? "-" : Convert.ToString(formCollection["qualification"]);
                string _department = Convert.ToString(formCollection["department"]);
                string _designation = Convert.ToString(formCollection["designation"]);


                string _accid = Convert.ToString(formCollection["ACCID"]);
                string _accdtid = Convert.ToString(formCollection["ACCDTLID"]);
                string _accodtlid = Convert.ToString(formCollection["ACCODTLID"]);


                string _reporttoid = Convert.ToString(formCollection["reporttoid"]);
                string _loginuserid = Convert.ToString(formCollection["loginuserid"]);
                string _phoneno = Convert.ToString(formCollection["phoneno"]);



                string _dobdate = Convert.ToString(formCollection["dateofbirth"]);
                string _dtdob = Convert.ToString(_dobdate);
                if (_dtdob == "null" || _dtdob == "" || _dtdob == "undefined" || _dtdob == null)
                {
                    _dobdt = "null";
                }
                else
                {
                    _dtdob = Convert.ToString(_dobdate);
                    var datestrings = _dtdob;
                    var datedob = DateTime.Parse(new string(datestrings.Take(24).ToArray()));
                    _dobdt = "'" + datedob.ToString("dd-MMM-yyyy") + "'";
                }

                    string ContinueFlagcode = "N";
                    string _check = _cd.CheckDuplicateRecord("ACC_CODE", "ACCOUNT", _acccode.Trim());
                    if (_check == "NF")
                    {
                        ContinueFlagcode = "Y";
                    }
                    else
                    {
                        ContinueFlagcode = "N";
                    }
                    string ContinueFlagLocPrefix = "";
                    string _checkaccname = _cd.CheckDuplicateRecord("ACC_NAME", "ACCOUNT", _accname.ToUpper());
                    if (_checkaccname == "NF")
                    {
                        ContinueFlagLocPrefix = "Y";
                    }
                    else
                    {
                        ContinueFlagLocPrefix = "N";
                    }

                    if (ContinueFlagcode == "Y" && ContinueFlagLocPrefix == "Y")
                    {
                    DataSet _checkduploginusr = _cd.GetDuplicateRecord("FIRSTNAME", "LOGIN_USER_ID", "ACC_DTL", _loginuserid);

                    if (_checkduploginusr == null)
                    {
                        _dchecklogusr = "NF";
                    }
                    else
                    {
                        _dchecklogusr = Convert.ToString(_checkduploginusr.Tables[0].Rows[0]["FIRSTNAME"]);
                    }
                    if (_dchecklogusr == "NF")
                    {
                        _clib.Connect();
                        _clib.Begin();
                        DataSet dsAcct = new DataSet();
                        dsAcct = _clib.ExecuteProcedures("SeqVal", "ACC_SEQ");
                        ACCID = Convert.ToString(dsAcct.Tables[0].Rows[0][0]);
                        if (dsAcct != null && dsAcct.Tables[0].Rows.Count > 0)
                        {
                            String InsertAccount = "Insert Into ACCOUNT(ACC_ID,ACC_TYPEID,ACC_NAME,ACC_CODE,PARTYTYPEID,GRADEID,USERID,COMPANYID,COMPANY_ADDRESSID)" +
                                           " Values (" + Convert.ToInt32(ACCID) + ", " +
                                                    Convert.ToInt32(_acctypeid) + ", " +
                                            "'" + Convert.ToString(_accname).ToUpper() + "'" + "," +
                                            "'" + Convert.ToString(_acccode).ToUpper() + "'" + ", " +
                                                  Convert.ToInt32(_partytype) + ", " +
                                                  Convert.ToInt32(_gradeid) + ", " +
                                                  Convert.ToInt32(_userid) + "," +
                                                  Convert.ToInt32(_companyid) + "," +
                                                  Convert.ToInt32(1) + ")";
                            if (_clib.ExecuteTSQL(InsertAccount) == true)
                            {
                                DataSet ds2 = new DataSet();
                                ds2 = _clib.ExecuteProcedures("SeqVal", "ACC_DTL_SEQ");
                                if (ds2 != null)
                                {
                                    ACCDTLID = Convert.ToString(ds2.Tables[0].Rows[0][0]);
                                }
                                else
                                {
                                    ACCDTLID = "";
                                }
                                if (ACCDTLID != "")
                                {
                                    String InsertAccDtl = "Insert Into ACC_DTL(ACC_DTLID,ACC_ID," +
                                            "PHONE,MOBILE,ISACTIVE,ADDRESS,CITY,STATE,ZIP,EMAIL,DOB," +
                                           " DEPARTMENT,DESIGNATION," +
                                           "FIRSTNAME,MIDDLENAME,LASTNAME,LOGIN_USER_ID,REPORT_TO_ID)" +
                                                    " Values (" + Convert.ToInt32(ACCDTLID) + ", " +
                                                           Convert.ToInt32(ACCID) + ", " +
                                                                "'" + Convert.ToString(_phoneno) + "'" + "," +
                                                    "'" + Convert.ToString(_mobileno) + "'" + "," +
                                                           Convert.ToInt32(1) + ", " +
                                                     "'" + Convert.ToString(_address) + "'" + "," +
                                                     "'" + Convert.ToString(_city) + "'" + "," +
                                                     "'" + Convert.ToString(_state) + "'" + "," +
                                                     "'" + Convert.ToString(_zipCode) + "'" + "," +
                                                     "'" + Convert.ToString(_email) + "'" + "," +
                                                       _dobdt + ", " +
                                                     "'" + Convert.ToString(_department) + "'" + "," +
                                                     "'" + Convert.ToString(_designation) + "'" + "," +
                                                     "'" + Convert.ToString(_firstname) + "'" + "," +
                                                     "'" + Convert.ToString(_middlename) + "'" + "," +
                                                     "'" + Convert.ToString(_lastname) + "'" + "," +
                                                      Convert.ToInt32(_loginuserid) + ", " +
                                                           Convert.ToInt32(_reporttoid) + ")";
                                    if (_clib.ExecuteTSQL(InsertAccDtl) == true)
                                    {
                                        DateTime ldt, prdt;
                                        ldt = Convert.ToDateTime(DateTime.Now);
                                        prdt = Convert.ToDateTime(DateTime.Now);
                                        DataSet ds = new DataSet();
                                        ds = _clib.ExecuteProcedures("SeqVal", "ACC_OTH_DTL_SEQ");
                                        if (ds != null)
                                        {
                                            ACCODTLID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                                        }
                                        else
                                        {
                                            ACCODTLID = "";
                                        }

                                        String InsertAccOthDetail = "Insert Into ACC_OTH_DTL(ACC_OTH_DTLID,ACC_ID," +
                                            "REGISTRATION_ID, QUALIFICATION)Values (" +
                                         Convert.ToInt32(ACCODTLID) + ", " +
                                         Convert.ToInt32(ACCID) + ", " +
                                         _registrationid + "," +
                                          "'" + Convert.ToString(_qualification) + "'" + ")";
                                        if (_clib.ExecuteTSQL(InsertAccOthDetail) != true)
                                        {
                                            saveflag = "F";
                                            _Return = _cc.Message("e", "Error in Record Saving");
                                            //break;
                                        }
                                        else
                                        {
                                            saveflag = "T";
                                            _Return = _cc.Message("s", "Record Save Successfully");
                                        }

                                    }
                                    else
                                    {
                                        saveflag = "F";
                                        _Return = _cc.Message("e", "Error in Record Saving");
                                    }
                                    if (saveflag == "T")
                                    {
                                        _clib.Commit();
                                        _Return = _cc.Message("s", "Record Save Successfully");
                                    }
                                    else
                                    {
                                        _clib.RollBack();
                                    }

                                }
                            }
                        }
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Login User Assigned to " + _dchecklogusr);
                    }
                }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Account Not Created.\n Please Check Account Name/Account Code Should be unique");
                    }

                if (saveflag == "T")
                {
                    _clib.Commit();
                    _clib.DisposeResources();
                    _cd.Dispose();
                }
                else
                {
                    _clib.RollBack();
                    _clib.DisposeResources();
                    _cd.Dispose();
                }


            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("e", ex.Message.ToString());
              
            }
            finally
            {
                _dal.Dispose();
               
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
        [Route("UpdateEmployeeDetails")]
        public async Task<IActionResult> UpdateEmployeeDetails()
        {
            string _Return = "", saveflag = "";
            string _UploadFileID = "";
            string fileImage = "";
            string fileNamefile = "";
            string folderNameImg = "";
            string SuccessFlag = "F";
            string _dobdt;
          
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            checkduplicate.CheckDuplicate _cd;
            globalservices.CommanClass _cc = new CommanClass();
            string ACCID, ACCDTLID, ACCODTLID;

            try
            {
                var formCollection = await Request.ReadFormAsync();


                string _tokan = Convert.ToString(formCollection["tokan"]);
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));



             
                string _accgroupid = Convert.ToString(formCollection["accgroupid"]);
                string _accccategoryid = Convert.ToString(formCollection["accccategoryid"]);
                string _acctypeid = Convert.ToString(formCollection["acctypeid"]);
                string _partytype = Convert.ToString(formCollection["partytype"]);
                string _gradeid = Convert.ToString(formCollection["gradeid"]);
                string _userid = Convert.ToString(formCollection["userid"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);
                string _firstname = Convert.ToString(formCollection["firstname"]);
                string _middlename = Convert.ToString(formCollection["middlename"]);
                string _lastname = Convert.ToString(formCollection["lastname"]);

                string _acccode = Convert.ToString(formCollection["memberid"]);
                string _accname = Convert.ToString(formCollection["accname"]);
                string _address = Convert.ToString(formCollection["address"]) == "null" ? "-" : Convert.ToString(formCollection["address"]);
                string _city = Convert.ToString(formCollection["city"]) == "null" ? "-" : Convert.ToString(formCollection["city"]);
                string _state = Convert.ToString(formCollection["state"]);
                string _zipCode = Convert.ToString(formCollection["zipcode"]) == "null" ? "-" : Convert.ToString(formCollection["zipcode"]);
                string _mobileno = Convert.ToString(formCollection["mobileno"]) == "null" ? "-" : Convert.ToString(formCollection["mobileno"]);
                string _email = Convert.ToString(formCollection["email"]) == "null" ? "-" : Convert.ToString(formCollection["email"]);
                string _registrationid = Convert.ToString(formCollection["registrationid"]) == "null" ? "null" : "'" + Convert.ToString(formCollection["registrationid"]) + "'";
                string _qualification = Convert.ToString(formCollection["qualification"]) == "null" ? "-" : Convert.ToString(formCollection["qualification"]);
                string _department = Convert.ToString(formCollection["department"]);
                string _designation = Convert.ToString(formCollection["designation"]);


                string _accid = Convert.ToString(formCollection["ACCID"]);
                string _accdtid = Convert.ToString(formCollection["ACCDTLID"]);
                string _accodtlid = Convert.ToString(formCollection["ACCODTLID"]);


                string _reporttoid = Convert.ToString(formCollection["reporttoid"]);
                string _loginuserid = Convert.ToString(formCollection["loginuserid"]);
                string _phoneno = Convert.ToString(formCollection["phoneno"]);



                string _dobdate = Convert.ToString(formCollection["dateofbirth"]);
                string _dtdob = Convert.ToString(_dobdate);
                if (_dtdob == "null" || _dtdob == "" || _dtdob == "undefined" || _dtdob == null)
                {
                    _dobdt = "null";
                }
                else
                {
                    _dtdob = Convert.ToString(_dobdate);
                    var datestrings = _dtdob;
                    var datedob = DateTime.Parse(new string(datestrings.Take(24).ToArray()));
                    _dobdt = "'" + datedob.ToString("dd-MMM-yyyy") + "'";
                }

                string ContinueFlagcode = "N";
                //string _check = _cd.CheckDuplicateRecord("ACC_CODE", "ACCOUNT", _acccode.Trim());
                //if (_check == "NF")
                //{
                    ContinueFlagcode = "Y";
                //}
                //else
                //{
                //    ContinueFlagcode = "N";
                //}
                string ContinueFlagLocPrefix = "";
                //string _checkaccname = _cd.CheckDuplicateRecord("ACC_NAME", "ACCOUNT", _accname.ToUpper());
                //if (_checkaccname == "NF")
                //{
                   ContinueFlagLocPrefix = "Y";
                //}
                //else
                //{
                //    ContinueFlagLocPrefix = "N";
                //}

                if (ContinueFlagcode == "Y" && ContinueFlagLocPrefix == "Y")
                {
                    
                        _clib.Connect();
                    _clib.Begin();

                    string _UpdateAccount = " Update ACCOUNT SET " +
                         " ACC_NAME= " + "'" + Convert.ToString(_accname) + "'" + ", " +
                         " ACC_CODE= " + "'" + Convert.ToString(_acccode) + "'" + ", " +
                         " PARTYTYPEID= " + Convert.ToInt32(_partytype) + ", " +
                         " GRADEID= " + Convert.ToInt32(_gradeid) +

                         " WHERE ACC_ID = " + Convert.ToInt32(_accid);
                    if (_clib.ExecuteTSQL(_UpdateAccount) == true)
                    {
                        string _UpdateAccountDetail = " Update ACC_DTL SET " +
                       " MOBILE= " + "'" + Convert.ToString(_mobileno) + "'" + ", " +

                       " ADDRESS= " + "'" + Convert.ToString(_address) + "'" + ", " +
                       " CITY= " + "'" + Convert.ToString(_city) + "'" + ", " +
                       " STATE= " + "'" + Convert.ToString(_state) + "'" + ", " +
                       " ZIP= " + "'" + Convert.ToString(_zipCode) + "'" + ", " +
                       " EMAIL= " + "'" + Convert.ToString(_email) + "'" + ", " +
                       " DEPARTMENT= " + "'" + Convert.ToString(_department) + "'" + ", " +
                       " DESIGNATION= " + "'" + Convert.ToString(_designation) + "'" + ", " +

                       " FIRSTNAME= " + "'" + Convert.ToString(_firstname) + "'" + ", " +
                       " MIDDLENAME= " + "'" + Convert.ToString(_middlename) + "'" + ", " +
                       " LASTNAME= " + "'" + Convert.ToString(_lastname) + "'" + ", " +
                        //------------------
                        " PHONE= " + "'" + Convert.ToString(_phoneno) + "'" + ", " +
                        " DOB= " + _dobdt + ", " +
                         " REPORT_TO_ID= " + Convert.ToInt32(_reporttoid) + ", " +
                            " LOGIN_USER_ID= " + Convert.ToInt32(_loginuserid) +
                       " WHERE ACC_ID = " + Convert.ToInt32(_accid);

                        if (_clib.ExecuteTSQL(_UpdateAccountDetail) == true)
                        {
                            string _UpdateAccOtherDetail = " Update ACC_OTH_DTL SET " +
                                " REGISTRATION_ID= " + _registrationid + "," +
                                " SIGNATURE_IMG=" + "'" + Convert.ToString(_qualification) + "'" +
                                " WHERE ACC_ID = " + Convert.ToInt32(_accid);
                            if (_clib.ExecuteTSQL(_UpdateAccOtherDetail) == true)
                            {
                                saveflag = "T";
                                _Return = _cc.Message("s", "Record Update Successfully");
                            }
                            else
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "Error in Record Updating");
                            }

                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Error in Record Updating");
                        }
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Error in Record Updating");
                    }

                    

                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Account Not Created.\n Please Check Account Name/Account Code Should be unique");
                }

                if (saveflag == "T")
                {
                    _clib.Commit();
                    _clib.DisposeResources();
                    _cd.Dispose();
                }
                else
                {
                    _clib.RollBack();
                    _clib.DisposeResources();
                    _cd.Dispose();
                }


            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("e", ex.Message.ToString());

            }
            finally
            {
                _dal.Dispose();
                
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
        [Route("GetEmpDtlByUserID")]
        public IActionResult GetEmpDtlByUserID(pEmpDtlbyuserid _pedbu)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mEmpDtlbyuser> objEmpDtlbyuser = new List<mEmpDtlbyuser>();

            try
            {

                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.querytype);
                oDbUtil.AddParameters("@LocationID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.locationid);
                oDbUtil.AddParameters("@StatusID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.statusid);
                oDbUtil.AddParameters("@RecordID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.recordid);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.fromdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.todate);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.id2);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pedbu.isactive);


                DataSet dsAccount = new DataSet();
                dsAccount = oDbUtil.Execute_StoreProc_DataSet("Account_ByUSerID_Get", _dal.GetConnectionString(_pedbu.tokan));
                if (dsAccount != null)
                {
                    if (dsAccount.Tables[0].Rows.Count > 0)
                    {
                        switch (_pedbu.querytype)
                        {
                            case "kyRyJfX1":

                                for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                {
                                    objEmpDtlbyuser.Add(new mEmpDtlbyuser()
                                    {
                                        accname = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_NAME"]),
                                        address = Convert.ToString(dsAccount.Tables[0].Rows[i]["ADDRESS"]),
                                        city = Convert.ToString(dsAccount.Tables[0].Rows[i]["CITY"]),
                                        state = Convert.ToString(dsAccount.Tables[0].Rows[i]["STATE"]),
                                        zip = Convert.ToString(dsAccount.Tables[0].Rows[i]["ZIP"]),
                                        phone = Convert.ToString(dsAccount.Tables[0].Rows[i]["PHONE"]),
                                        mobile = Convert.ToString(dsAccount.Tables[0].Rows[i]["MOBILE"]),
                                        email = Convert.ToString(dsAccount.Tables[0].Rows[i]["EMAIL"]),
                                        department = Convert.ToString(dsAccount.Tables[0].Rows[i]["DEPARTMENT"]),
                                        designation = Convert.ToString(dsAccount.Tables[0].Rows[i]["DESIGNATION"]),
                                        firstname = Convert.ToString(dsAccount.Tables[0].Rows[i]["FIRSTNAME"]),
                                        middlename = Convert.ToString(dsAccount.Tables[0].Rows[i]["MIDDLENAME"]),
                                        lastname = Convert.ToString(dsAccount.Tables[0].Rows[i]["LASTNAME"]),
                                        reporttoid = Convert.ToString(dsAccount.Tables[0].Rows[i]["REPORT_TO_ID"]),
                                        reportingtoname = Convert.ToString(dsAccount.Tables[0].Rows[i]["REPORTING_ToName"]),
                                        reportname = Convert.ToString(dsAccount.Tables[0].Rows[i]["REPORT_NAME"]),
                                        loginuserid = Convert.ToString(dsAccount.Tables[0].Rows[i]["LOGIN_USER_ID"]),
                                        username = Convert.ToString(dsAccount.Tables[0].Rows[i]["USERNAME"]),
                                    });
                                }
                                saveflag = "T";
                                break;


                        }
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Record Not Found");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Record Not Found");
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
                switch (_pedbu.querytype)
                {
                    case "kyRyJfX1":

                        response = new
                        {
                            Success = true,
                            Responsedata = objEmpDtlbyuser,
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



    }
}

