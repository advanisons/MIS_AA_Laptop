using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using checkduplicate;
using clib;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using masters.Param;
using Microsoft.Extensions.Configuration;
using dataclass;
using System.Reflection;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : Controller
    {

        [HttpPost]
        [Route("GetAccount")]
        public IActionResult GetAccount(Param.pAccount _pAcc)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();

            List<Model.mAccount> objAccount = new List<Model.mAccount>();
            List<Model.mAccountLedger> objgetledger = new List<Model.mAccountLedger>();
            List<Model.mKYCimgview> objkycimg = new List<Model.mKYCimgview>();

            List<Model.mUserAccRights> objUseraccRights = new List<Model.mUserAccRights>();
            List<Model.mViewAccountRights> objviewUseraccRights = new List<Model.mViewAccountRights>();

            try
            {

                if (_pAcc.querytype.Length == 7)
                {
                    DataClass oDbUtil = new DataClass();
                    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 7, _pAcc.querytype);
                    oDbUtil.AddParameters("@AccountID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pAcc.accountid);
                    oDbUtil.AddParameters("@AccTypeId", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pAcc.accounttypeid);
                    oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pAcc.search);
                    oDbUtil.AddParameters("@IsActive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pAcc.isactive);

                    DataSet dsAccount = new DataSet();
                    dsAccount = oDbUtil.Execute_StoreProc_DataSet("Account_ByType", _dal.GetConnectionString(_pAcc.tokan));
                    if (dsAccount != null)
                    {
                        if (dsAccount.Tables[0].Rows.Count > 0)
                        {
                            switch (_pAcc.querytype)
                            {
                                case "V141$R1":
                                case "ks#m+D4":
                                case "7ATN$C5":
                                case "ZCb_cs6":
                                // case "9B0qD3j7":
                                case "5sUXF11":

                                    for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                    {
                                        objAccount.Add(new Model.mAccount()
                                        {
                                            surname = Convert.ToString(dsAccount.Tables[0].Rows[i]["SURNAME"]),
                                            firstname = Convert.ToString(dsAccount.Tables[0].Rows[i]["FIRSTNAME"]),
                                            fhname = Convert.ToString(dsAccount.Tables[0].Rows[i]["F_HNAME"]),
                                            accname = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_NAME"]),
                                            acccode = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_CODE"]),
                                            contactperson = Convert.ToString(dsAccount.Tables[0].Rows[i]["CONTACT_PERSON"]),
                                            address = Convert.ToString(dsAccount.Tables[0].Rows[i]["ADDRESS"]),
                                            city = Convert.ToString(dsAccount.Tables[0].Rows[i]["CITY"]),
                                            state = Convert.ToString(dsAccount.Tables[0].Rows[i]["STATE"]),
                                            zip = Convert.ToString(dsAccount.Tables[0].Rows[i]["ZIP"]),
                                            phone = Convert.ToString(dsAccount.Tables[0].Rows[i]["PHONE"]),
                                            mobile = Convert.ToString(dsAccount.Tables[0].Rows[i]["MOBILE"]),
                                            fax = Convert.ToString(dsAccount.Tables[0].Rows[i]["FAX"]),
                                            email = Convert.ToString(dsAccount.Tables[0].Rows[i]["EMAIL"]),
                                            paddress = Convert.ToString(dsAccount.Tables[0].Rows[i]["P_ADDRESS"]),
                                            pcity = Convert.ToString(dsAccount.Tables[0].Rows[i]["P_CITY"]),
                                            pstate = Convert.ToString(dsAccount.Tables[0].Rows[i]["P_STATE"]),
                                            pzip = Convert.ToString(dsAccount.Tables[0].Rows[i]["P_ZIP"]),
                                            pphone = Convert.ToString(dsAccount.Tables[0].Rows[i]["P_PHONE"]),
                                            pmobile = Convert.ToString(dsAccount.Tables[0].Rows[i]["P_MOBILE"]),
                                            pfax = Convert.ToString(dsAccount.Tables[0].Rows[i]["P_FAX"]),
                                            pemail = Convert.ToString(dsAccount.Tables[0].Rows[i]["P_EMAIL"]),
                                            religion = Convert.ToString(dsAccount.Tables[0].Rows[i]["RELIGION"]),
                                            cast = Convert.ToString(dsAccount.Tables[0].Rows[i]["CAST"]),
                                            sex = Convert.ToString(dsAccount.Tables[0].Rows[i]["SEX"]),
                                            bankaccno = Convert.ToString(dsAccount.Tables[0].Rows[i]["BankAccNo"]),
                                            bankifsccode = Convert.ToString(dsAccount.Tables[0].Rows[i]["BankIfscCode"]),
                                            dob = Convert.ToString(dsAccount.Tables[0].Rows[i]["DOB"]),
                                            marrigeanvdt = Convert.ToString(dsAccount.Tables[0].Rows[i]["MarrigeAnvDT"]),
                                            acctype = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_TYPE"]),
                                            accid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_ID"]),
                                            accgroupid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_GRPID"]),
                                            accdtlid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_DTLID"]),
                                            acctypeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_TYPEID"]),
                                            expr1 = Convert.ToString(dsAccount.Tables[0].Rows[i]["Expr1"]),
                                            partytypeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["PARTYTYPEID"]),
                                            gradeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["GRADEID"]),
                                            grade = Convert.ToString(dsAccount.Tables[0].Rows[i]["GRADE"]),
                                            partytype = Convert.ToString(dsAccount.Tables[0].Rows[i]["PARTYTYPE"]),
                                            discper = Convert.ToString(dsAccount.Tables[0].Rows[i]["DISC_PER"]),
                                            discrate = Convert.ToString(dsAccount.Tables[0].Rows[i]["DISC_RATE"]),
                                            commper = Convert.ToString(dsAccount.Tables[0].Rows[i]["COMM_PER"]),
                                            commrate = Convert.ToString(dsAccount.Tables[0].Rows[i]["COMM_RATE"]),
                                            cst = Convert.ToString(dsAccount.Tables[0].Rows[i]["CST"]),
                                            pan = Convert.ToString(dsAccount.Tables[0].Rows[i]["PAN"]),
                                            st = Convert.ToString(dsAccount.Tables[0].Rows[i]["ST"]),
                                            tin = Convert.ToString(dsAccount.Tables[0].Rows[i]["TIN"]),
                                            vat = Convert.ToString(dsAccount.Tables[0].Rows[i]["VAT"]),
                                            cform = Convert.ToString(dsAccount.Tables[0].Rows[i]["CFORM"]),
                                            documents = Convert.ToString(dsAccount.Tables[0].Rows[i]["DOCUMENTS"]),
                                            booking = Convert.ToString(dsAccount.Tables[0].Rows[i]["BOOKING"]),
                                            paymentterm = Convert.ToString(dsAccount.Tables[0].Rows[i]["PAYMENTTERM"]),
                                            isactive = Convert.ToString(dsAccount.Tables[0].Rows[i]["ISACTIVE"]),
                                            documentsdtl = Convert.ToString(dsAccount.Tables[0].Rows[i]["DOCUMENTS_DTL"]),
                                            pfrtransportor = Convert.ToString(dsAccount.Tables[0].Rows[i]["PFR_TRANSPORTOR"]),
                                            contactphone1 = Convert.ToString(dsAccount.Tables[0].Rows[i]["CONTACT_PHONE1"]),
                                            contactperson2 = Convert.ToString(dsAccount.Tables[0].Rows[i]["CONTACT_PERSON2"]),
                                            contactphone2 = Convert.ToString(dsAccount.Tables[0].Rows[i]["CONTACT_PHONE2"]),
                                            contactperson3 = Convert.ToString(dsAccount.Tables[0].Rows[i]["CONTACT_PERSON3"]),
                                            contactphone3 = Convert.ToString(dsAccount.Tables[0].Rows[i]["CONTACT_PHONE3"]),
                                            excise = Convert.ToString(dsAccount.Tables[0].Rows[i]["EXCISE"]),
                                            exciseaddress = Convert.ToString(dsAccount.Tables[0].Rows[i]["EXCISE_ADDRESS"]),
                                            exrange = Convert.ToString(dsAccount.Tables[0].Rows[i]["EXRANGE"]),
                                            exdivision = Convert.ToString(dsAccount.Tables[0].Rows[i]["EXDIVISION"]),
                                            collectorate = Convert.ToString(dsAccount.Tables[0].Rows[i]["COLLECTORATE"]),
                                            commissionerate = Convert.ToString(dsAccount.Tables[0].Rows[i]["COMMISSIONERATE"]),
                                            licence = Convert.ToString(dsAccount.Tables[0].Rows[i]["LICENCE"]),
                                            licdt = Convert.ToString(dsAccount.Tables[0].Rows[i]["LIC_DT"]),
                                            permitno = Convert.ToString(dsAccount.Tables[0].Rows[i]["PERMITNO"]),
                                            permitrenewdt = Convert.ToString(dsAccount.Tables[0].Rows[i]["PERMITRENEW_DT"]),
                                            accothdtlid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_OTH_DTLID"]),
                                            gst = Convert.ToString(dsAccount.Tables[0].Rows[i]["GST"]),
                                            companywebsite = Convert.ToString(dsAccount.Tables[0].Rows[i]["COMPANY_WEBSITE"]),
                                            languagepreferred = Convert.ToString(dsAccount.Tables[0].Rows[i]["LANGUAGE_PREFERRED"]),
                                            remark = Convert.ToString(dsAccount.Tables[0].Rows[i]["REMARK"]),
                                            shipstate = Convert.ToString(dsAccount.Tables[0].Rows[i]["SHIP_STATE"]),
                                            loyalityno = Convert.ToString(dsAccount.Tables[0].Rows[i]["LOYALITY_NO"]),
                                            loayissuedate = Convert.ToString(dsAccount.Tables[0].Rows[i]["LOAY_ISSUE_DATE"]),
                                            loyalityactive = Convert.ToString(dsAccount.Tables[0].Rows[i]["LOYALITY_ACTIVE"]),
                                            license2 = Convert.ToString(dsAccount.Tables[0].Rows[i]["LICENSE2"]),
                                            license3 = Convert.ToString(dsAccount.Tables[0].Rows[i]["LICENSE3"]),
                                            calcint = Convert.ToString(dsAccount.Tables[0].Rows[i]["CALC_INT"]),
                                            calcintper = Convert.ToString(dsAccount.Tables[0].Rows[i]["CALC_INTPER"]),
                                            bookingname = Convert.ToString(dsAccount.Tables[0].Rows[i]["BookingName"]),
                                            preftransfer = Convert.ToString(dsAccount.Tables[0].Rows[i]["PREFTRANSFER"]),
                                            partycode = Convert.ToString(dsAccount.Tables[0].Rows[i]["PARTYCODE"]),
                                            bankaccountname = Convert.ToString(dsAccount.Tables[0].Rows[i]["BANK_ACCOUNT_NAME"]),
                                            aadharno = Convert.ToString(dsAccount.Tables[0].Rows[i]["AADHARCARD_NO"]),
                                            bimg1 = Convert.ToString(dsAccount.Tables[0].Rows[i]["B_IMAGE_1"]),
                                            bimg2 = Convert.ToString(dsAccount.Tables[0].Rows[i]["B_IMAGE_2"]),
                                            adharimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["AADHAR_IMG"]),
                                            panimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["PAN_IMG"]),
                                            profileimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["PROFILE_IMG"]),
                                            contactemail1 = Convert.ToString(dsAccount.Tables[0].Rows[i]["CONTATC_EMAIL1"]),
                                            contactemail2 = Convert.ToString(dsAccount.Tables[0].Rows[i]["CONTATC_EMAIL2"]),
                                            contactemail3 = Convert.ToString(dsAccount.Tables[0].Rows[i]["CONTATC_EMAIL3"]),
                                            ecode = Convert.ToString(dsAccount.Tables[0].Rows[i]["E_PASSWORD"]),
                                            profileid = Convert.ToString(dsAccount.Tables[0].Rows[i]["PROFILE_ID"]),
                                            mrpplanid = Convert.ToString(dsAccount.Tables[0].Rows[i]["MRP_PLAN_ID"]),
                                            bankbranch = Convert.ToString(dsAccount.Tables[0].Rows[i]["BANK_BANCH"]),
                                            bankname = Convert.ToString(dsAccount.Tables[0].Rows[i]["BANK_NAME"]),
                                        });
                                    }
                                    saveflag = "T";
                                    break;

                                case "rBJ7LM3":
                                    for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                    {
                                        objgetledger.Add(new Model.mAccountLedger()
                                        {
                                            accountname = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_NAME"]),
                                            accountid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_ID"]),
                                            accountcatid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_CATID"]),
                                            acctypeid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_TYPEID"]),

                                        });
                                    }
                                    saveflag = "T";
                                    break;

                                //8
                                case "Kz98BZ8":
                                    for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                    {
                                        objkycimg.Add(new Model.mKYCimgview()
                                        {
                                            accothdtlid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_OTH_DTLID"]),
                                            accountid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_ID"]),
                                            pan = Convert.ToString(dsAccount.Tables[0].Rows[i]["PAN"]),
                                            panimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["PAN_IMG"]),
                                            aadharno = Convert.ToString(dsAccount.Tables[0].Rows[i]["AADHARCARD_NO"]),
                                            aadharimg = Convert.ToString(dsAccount.Tables[0].Rows[i]["AADHAR_IMG"]),

                                        });
                                    }
                                    saveflag = "T";
                                    break;
                                //9
                                case "CRPSlc9":
                                    for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                    {
                                        objUseraccRights.Add(new Model.mUserAccRights()
                                        {
                                            accname = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_NAME"]),
                                            accid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_ID"]),
                                            isactive = Convert.ToString(dsAccount.Tables[0].Rows[i]["ISACTIVE"]),
                                        });
                                    }
                                    saveflag = "T";
                                    break;
                                //10
                                case "rx4lA10":
                                    for (int i = 0; i < dsAccount.Tables[0].Rows.Count; i++)
                                    {
                                        objviewUseraccRights.Add(new Model.mViewAccountRights()
                                        {
                                            useraccmapid = Convert.ToString(dsAccount.Tables[0].Rows[i]["USERACCOUNTMAPID"]),
                                            userid = Convert.ToString(dsAccount.Tables[0].Rows[i]["USERID"]),
                                            accid = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_ID"]),
                                            isactive = Convert.ToString(dsAccount.Tables[0].Rows[i]["ISACTIVE"]),
                                            isreportviewer = Convert.ToString(dsAccount.Tables[0].Rows[i]["ISREPORTVIEWER"]),
                                            accname = Convert.ToString(dsAccount.Tables[0].Rows[i]["ACC_NAME"]),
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
                    case "V141$R1":
                    case "ks#m+D4":
                    case "7ATN$C5":
                    case "ZCb_cs6":
                   // case "9B0qD3j7":
                    case "5sUXF11":
                        response = new
                        {
                            Success = true,
                            Responsedata = objAccount,
                        };
                        break;
                    case "rBJ7LM3":
                        response = new
                        {
                            Success = true,
                            Responsedata = objgetledger,
                        };
                        break;
                    case "Kz98BZ8":
                        response = new
                        {
                            Success = true,
                            Responsedata = objkycimg,
                        };
                        break;
                        //9
                    case "CRPSlc9":
                        response = new
                        {
                            Success = true,
                            Responsedata = objUseraccRights,
                        };
                        break;
                        //10
                    case "rx4lA10":
                        response = new
                        {
                            Success = true,
                            Responsedata = objviewUseraccRights,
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
        [Route("SaveAccount")]
        public IActionResult SaveAccount(Param.pAccountsave _pas)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pas.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pas.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            string _accnamecode = "";
            string _citycode = "";
            string _statecode = "";
            string _splitacccode = "";
            string ACCID, _acccodevalue;
            string ACCDTLID, ACCODTLID;

            try
            {

                string _accgroupid = _pas.accgroupid;
                string _profileid = _pas.profileid;
                string _accccategoryid = _pas.accccategoryid;
                string _acctypeid = _pas.acctypeid;
                string _partytype = _pas.partytype;
                string _accname = _pas.accname;

                string _gradeid = _pas.gradeid;
                string _isactive = _pas.isactive;
                string _userid = _pas.userid;
                string _companyid = _pas.companyid;


                string _address = string.IsNullOrEmpty(_pas.address)? "-" : _pas.address;

                string _city = string.IsNullOrEmpty(_pas.city) ? "-" : _pas.city;


              

                string _state = _pas.state;
                string _zipCode = string.IsNullOrEmpty(_pas.zipCode) ? "-" : _pas.zipCode;
                string _email = string.IsNullOrEmpty(_pas.email) ? "-" : _pas.email;
                string _contactperson = string.IsNullOrEmpty(_pas.contactperson) ? "-" : _pas.contactperson;
                string _phone = string.IsNullOrEmpty(_pas.phone) ? "-" : _pas.phone;
                string _mobileno = string.IsNullOrEmpty(_pas.mobileno) ? "-" : _pas.mobileno;
                string _webite = string.IsNullOrEmpty(_pas.website) ? "-" : _pas.website;

                string _bankname = string.IsNullOrEmpty(_pas.bankname) ? "-" : _pas.bankname;
                string _bankaccountno = string.IsNullOrEmpty(_pas.bankaccountno) ? "-" : _pas.bankaccountno;
                string _bankaccountname = string.IsNullOrEmpty(_pas.bankaccountname) ? "-" : _pas.bankaccountname;
                string _ifsc = string.IsNullOrEmpty(_pas.ifsc) ? "-" : _pas.ifsc;
                string _branch = string.IsNullOrEmpty(_pas.branch) ? "-" : _pas.branch;
               


                string _aadhar = string.IsNullOrEmpty(_pas.aadharno) ? "-" : _pas.aadharno;

                string _contactemail1 = string.IsNullOrEmpty(_pas.contactemail1) ? "-" : _pas.contactemail1;
                string _contactphone1 = string.IsNullOrEmpty(_pas.contactphone1) ? "-" : _pas.contactphone1;


                string _dsicper = string.IsNullOrEmpty(_pas.discper) ? "0" : _pas.discper;
                string _dsicrate = string.IsNullOrEmpty(_pas.discrate) ? "0" : _pas.discrate;
                string _commper = string.IsNullOrEmpty(_pas.commper) ? "0" : _pas.commper;
                string _commrate = string.IsNullOrEmpty(_pas.commrate) ? "0" : _pas.commrate;
                string _payterms = string.IsNullOrEmpty(_pas.payterms) ? "0" : _pas.payterms;
                string _ecode = string.IsNullOrEmpty(_pas.ecode) ? "-" : _pas.ecode;
                string _postaladdr = string.IsNullOrEmpty(_pas.postaladdr) ?"-" : _pas.postaladdr;
                string _acccode = _pas.acccode;



                if (_city == "null" || _city == "-" || _city == null)
                {
                    _city = "mumbai";

                }
              
                
                if (_state == "null" || _state == "-" || _state == null)
                {
                    _state = "MAHARASHTRA";

                }
           
               



                string _checkdata = _accname;
                string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ACC_NAME)",
                 "ACCOUNT", _checkdata);
                switch (_checkd)
                {
                    case "NF":
                        {

                            DataSet dsAcct = new DataSet();
                            dsAcct = _clib.ExecuteProcedures("SeqVal", "ACC_SEQ");
                            ACCID = Convert.ToString(dsAcct.Tables[0].Rows[0][0]);


                            string[] splitaccname = _accname.Split();
                            // Get the first 3 letters of splitaccname[0]
                            splitaccname[0] = splitaccname[0].Substring(0, Math.Min(3, splitaccname[0].Length));
                            _accnamecode = splitaccname[0];

                            string[] splitcity = _city.Split();
                            // Get the first 3 letters of splitaccname[0]
                            splitcity[0] = splitcity[0].Substring(0, Math.Min(3, splitcity[0].Length));
                            _citycode = splitcity[0];

                            string[] splitstate = _state.Split();
                            // Get the first 3 letters of splitaccname[0]
                            splitstate[0] = splitstate[0].Substring(0, Math.Min(3, splitstate[0].Length));
                            _statecode = splitstate[0];

                            // _splitacccode = _accnamecode + _citycode + _statecode + ACCID;
                            _splitacccode = _accnamecode + _statecode + ACCID;

                            if (_acccode == "null" || _acccode == null)
                            {
                                _acccodevalue = _splitacccode;
                            }
                            else
                            {

                                _acccodevalue = _acccode;
                            }

                            if (dsAcct != null && dsAcct.Tables[0].Rows.Count > 0)
                            {
                                String InsertAccount = "Insert Into ACCOUNT(ACC_ID,ACC_NAME,ACC_CODE," +
                                               " ACC_GRPID,ACC_CATID,ACC_TYPEID,PARTYTYPEID,GRADEID,USERID,COMPANYID," +
                                               " COMPANY_ADDRESSID,ISACTIVE,E_PASSWORD,PROFILE_ID,FIRSTNAME)" +
                                               " Values (" + Convert.ToInt32(ACCID) + ", " +
                                                "'" + Convert.ToString(_accname).ToUpper() + "'" + "," +
                                                 "'" + Convert.ToString(_acccodevalue).ToUpper() + "'" + ", " +
                                                Convert.ToInt32(_accgroupid) + "," +
                                                Convert.ToInt32(_accccategoryid) + "," +
                                                Convert.ToInt32(_acctypeid) + "," +
                                                Convert.ToInt32(_partytype) + "," +
                                                Convert.ToInt32(_gradeid) + "," +
                                                Convert.ToInt32(_userid) + "," +
                                                Convert.ToInt32(_companyid) + "," +
                                               Convert.ToInt32("1") + ", " +
                                                Convert.ToInt32(_isactive) + "," +
                                                "'" + _ecode + "'" + "," +
                                                Convert.ToInt32(_profileid) + "," +
                                                "'" + _accname + "'" + ")";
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
                                        String InsertAccDtl = "Insert Into ACC_DTL(ACC_DTLID,ACC_ID,CONTACT_PERSON," +
                                                        " PHONE,MOBILE,ADDRESS,CITY,STATE,ZIP,EMAIL,DISC_PER,DISC_RATE,COMM_PER," +
                                                        " COMM_RATE, CFORM, PAYMENTTERM,CONTACT_PHONE1,P_ADDRESS,CONTATC_EMAIL1)" +
                                                        " Values (" + Convert.ToInt32(ACCDTLID) + ", " +
                                                        Convert.ToInt32(ACCID) + ", " +
                                                        "'" + Convert.ToString(_contactperson) + "'" + "," +
                                                        "'" + Convert.ToString(_phone) + "'" + "," +
                                                        "'" + Convert.ToString(_mobileno) + "'" + "," +
                                                        "'" + Convert.ToString(_address) + "'" + "," +
                                                         "'" + Convert.ToString(_city) + "'" + "," +
                                                         "'" + Convert.ToString(_state) + "'" + "," +
                                                         "'" + Convert.ToString(_zipCode) + "'" + "," +
                                                         "'" + Convert.ToString(_email) + "'" + "," +
                                                         Convert.ToDouble(_dsicper) + ", " +
                                                        Convert.ToDouble(_dsicrate) + ", " +
                                                        Convert.ToDouble(_commper) + ", " +
                                                        Convert.ToDouble(_commrate) + ", " +
                                                        "'N'" + ", " +
                                                         Convert.ToInt32(_payterms) + "," +
                                                         "'" + Convert.ToString(_contactphone1) + "'" + "," +
                                                             "'" + Convert.ToString(_postaladdr) + "'" + "," +
                                                         "'" + Convert.ToString(_contactemail1) + "'" + ")";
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
                                            String InsertAccOthDetail = "Insert Into ACC_OTH_DTL(ACC_OTH_DTLID,ACC_ID,COMPANY_WEBSITE)Values (" +
                                             Convert.ToInt32(ACCODTLID) + ", " +
                                             Convert.ToInt32(ACCID) + ", " +
                                              "'" + Convert.ToString(_webite) + "'" + ")";
                                            if (_clib.ExecuteTSQL(InsertAccOthDetail) != true)
                                            {
                                                saveflag = "F";
                                                _Return = _cc.Message("e", "Error in Record Saving");
                                                //break;
                                            }
                                            else
                                            {
                                                saveflag = "T";
                                            }

                                        }
                                        else
                                        {
                                            saveflag = "F";
                                            _Return = _cc.Message("e", "Sequence Not Found");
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
                        break;

                    case "F":
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Already Exist.");
                        }
                        break;
                    case "E":
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Exception");

                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("e", ex.Message.ToString());
                _clib.RollBack();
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


        [HttpPost]
        [Route("UpdateAccount")]
        public IActionResult UpdateAccount(Param.pAccountsave _pas)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pas.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pas.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string _updateflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            string _accnamecode = "";
            string _citycode = "";
            string _statecode = "";
            string _splitacccode = "";
            string ACCID, _acccodevalue;
            string ACCDTLID, ACCODTLID;

            try
            {



                string _accgroupid = _pas.accgroupid;
                string _profileid = _pas.profileid;
                string _accccategoryid = _pas.accccategoryid;
                string _acctypeid = _pas.acctypeid;
                string _partytype = _pas.partytype;
                string _accname = _pas.accname;
                string _acccode = _pas.acccode;
                string _gradeid = _pas.gradeid;
                string _isactive = _pas.isactive;
                string _userid = _pas.userid;
                string _companyid = _pas.companyid;



                string _state = _pas.state;
                string _zipCode = string.IsNullOrEmpty(_pas.zipCode) ? "-" : _pas.zipCode;
                string _email = string.IsNullOrEmpty(_pas.email) ? "-" : _pas.email;
                string _contactperson = string.IsNullOrEmpty(_pas.contactperson) ? "-" : _pas.contactperson;
                string _phone = string.IsNullOrEmpty(_pas.phone) ? "-" : _pas.phone;
                string _mobileno = string.IsNullOrEmpty(_pas.mobileno) ? "-" : _pas.mobileno;
                string _webite = string.IsNullOrEmpty(_pas.website) ? "-" : _pas.website;

                string _bankname = string.IsNullOrEmpty(_pas.bankname) ? "-" : _pas.bankname;
                string _bankaccountno = string.IsNullOrEmpty(_pas.bankaccountno) ? "-" : _pas.bankaccountno;
                string _bankaccountname = string.IsNullOrEmpty(_pas.bankaccountname) ? "-" : _pas.bankaccountname;
                string _ifsc = string.IsNullOrEmpty(_pas.mobileno) ? "-" : _pas.ifsc;
                string _branch = string.IsNullOrEmpty(_pas.mobileno) ? "-" : _pas.branch;


                string _aadhar = string.IsNullOrEmpty(_pas.aadharno) ? "-" : _pas.aadharno;

                string _contactemail1 = string.IsNullOrEmpty(_pas.contactemail1) ? "-" : _pas.contactemail1;
                string _contactphone1 = string.IsNullOrEmpty(_pas.contactphone1) ? "-" : _pas.contactphone1;


                string _dsicper = string.IsNullOrEmpty(_pas.discper) ? "0" : _pas.discper;
                string _dsicrate = string.IsNullOrEmpty(_pas.discrate) ? "0" : _pas.discrate;
                string _commper = string.IsNullOrEmpty(_pas.commper) ? "0" : _pas.commper;
                string _commrate = string.IsNullOrEmpty(_pas.commrate) ? "0" : _pas.commrate;
                string _payterms = string.IsNullOrEmpty(_pas.payterms) ? "0" : _pas.payterms;
                string _ecode = string.IsNullOrEmpty(_pas.ecode) ? "-" : _pas.ecode;
                string _postaladdr = string.IsNullOrEmpty(_pas.postaladdr) ? "-" : _pas.postaladdr;
                string _address = _pas.address == "null" ? "-" : _pas.address;
                string _city = _pas.city == "null" ? "-" : _pas.city;

                if (_city == "null" || _city == "-" || _city == null)
                {
                    _city = "MUMBAI";

                }
               
                if (_state == "null" || _state == "-" || _state == null)
                {
                    _state = "MAHARASHTRA";

                }
               

                string _checkdata = _accname;
                string _checkd;

                if (_pas.accname_old == _pas.accname.ToUpper())
                {
                    _checkd = "NF";
                }
                else
                {
                    _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ACC_NAME)",
                "ACCOUNT", _checkdata);
                }

                switch (_checkd)
                {
                    case "NF":
                        {

                            string[] splitaccname = _accname.Split();
                            // Get the first 3 letters of splitaccname[0]
                            splitaccname[0] = splitaccname[0].Substring(0, Math.Min(3, splitaccname[0].Length));
                            _accnamecode = splitaccname[0];

                            string[] splitcity = _city.Split();
                            // Get the first 3 letters of splitaccname[0]
                            splitcity[0] = splitcity[0].Substring(0, Math.Min(3, splitcity[0].Length));
                            _citycode = splitcity[0];

                            string[] splitstate = _state.Split();
                            // Get the first 3 letters of splitaccname[0]
                            splitstate[0] = splitstate[0].Substring(0, Math.Min(3, splitstate[0].Length));
                            _statecode = splitstate[0];

                            // _splitacccode = _accnamecode + _citycode + _statecode + ACCID;
                            _splitacccode = _accnamecode + _statecode + _pas.accountid;

                            if (_acccode == "null" || _acccode == null)
                            {
                                _acccodevalue = _splitacccode;
                            }
                            else
                            {

                                _acccodevalue = _acccode;
                            }

                            string _UpdateAccount = " Update ACCOUNT SET " +
                                    " ACC_NAME =" + "'" + _accname.ToUpper() + "'" + ", " +
                                    " FIRSTNAME =" + "'" + _accname.ToUpper() + "'" + ", " +
                                    " ACC_CODE =" + "'" + _acccodevalue.ToUpper() + "'" + ", " +
                                    " GRADEID =" + Convert.ToInt32(_gradeid) + ", " +
                                    " PARTYTYPEID =" + Convert.ToInt32(_partytype) + ", " +
                                     "PROFILE_ID =" + Convert.ToInt32(_profileid) + ", " +
                                    " ISACTIVE =" + _isactive +
                                    " WHERE ACC_ID = " + Convert.ToInt32(_pas.accountid);
                            if (_clib.ExecuteTSQL(_UpdateAccount) == true)
                            {
                                string _UpdateAccountDetail = " Update ACC_DTL SET " +
                               " CONTACT_PERSON ='" + _contactperson.ToUpper() + "'" + ", " +
                               " ADDRESS=" + "'" + _address + "'" + ", " +
                               " CITY=" + "'" + _city + "'" + ", " +
                               " STATE=" + "'" + _state + "'" + ", " +
                               " ZIP=" + "'" + _zipCode + "'" + ", " +
                               " PHONE=" + "'" + _phone + "'" + ", " +
                               " MOBILE=" + "'" + _mobileno + "'" + ", " +
                               " PAYMENTTERM=" + Convert.ToInt32(_payterms) + ", " +
                               " EMAIL=" + "'" + _email + "', " +
                               " DISC_PER =" + Convert.ToDouble(_dsicper) + ", " +
                               " DISC_RATE =" + Convert.ToDouble(_dsicrate) + ", " +
                               " COMM_PER =" + Convert.ToDouble(_commper) + ", " +
                               " P_ADDRESS =" + "'" + Convert.ToString(_postaladdr) + "'" + "," +
                               " COMM_RATE =" + Convert.ToDouble(_commrate) +
                               " WHERE ACC_ID = " + Convert.ToInt32(_pas.accountid);
                                if (_clib.ExecuteTSQL(_UpdateAccountDetail) == true)
                                {
                                    string _UpdateAccOtherDetail = " Update ACC_OTH_DTL SET " +
                                        " COMPANY_WEBSITE=" + "'" + _webite + "'" +
                                        " WHERE ACC_ID = " + Convert.ToInt32(_pas.accountid);
                                    if (_clib.ExecuteTSQL(_UpdateAccOtherDetail) == true)
                                    {
                                        _updateflag = "T";
                                        _Return = _cc.Message("e", "Record Update Successfully");
                                    }
                                    else
                                    {
                                        _updateflag = "F";
                                        _Return = _cc.Message("e", "Error in Record Updating");
                                    }

                                }
                                else
                                {
                                    _updateflag = "F";
                                    _Return = _cc.Message("e", "Error in Record Updating");
                                }
                            }
                            else
                            {
                                _updateflag = "F";
                                _Return = _cc.Message("e", "Error in Record Updating");
                            }

                            if (_updateflag == "T")
                            {
                                _clib.Commit();
                                _Return = _cc.Message("s", "Record Updated Successfully");
                            }
                            else
                            {
                                _clib.RollBack();
                            }
                        }
                        break;
                    case "F":
                        {
                            _updateflag = "F";
                            _Return = _cc.Message("i", "Record Can Not Edit As Already In System.");
                        }
                        break;
                    case "E":
                        {
                            _updateflag = "F";
                            _Return = _cc.Message("e", "Exception");

                        }
                        break;
                }



            }
            catch (Exception ex)
            {
                _updateflag = "F";
                _Return = _cc.Message("e", ex.Message.ToString());
                _clib.RollBack();
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
                _cd.Dispose();
                _cc.Dispose();
            }
            if (_updateflag == "T")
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
        [Route("ChangePassword")]
        public IActionResult ChangePassword(Param.pAccChangePassword _pacp)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pacp.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pacp.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {

                string updStatus = " UPDATE " + _pacp.tablename + " SET " +
                     _pacp.fieldname + "=" + Convert.ToInt32(_pacp.fieldvalue) + " WHERE " +
                     _pacp.wherename + "=" + Convert.ToInt64(_pacp.wherevalue);
                if (_clib.ExecuteTSQL(updStatus) == true)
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

        [HttpPost]
        [Route("DeleteAccID")]
        public IActionResult DeleteAccID(Param.pDeleteAccid _pU)
        {
            string _Status;
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pU.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            DataSet _returnds;
            DataTable dtmm = new DataTable();
          
            List<Model.mDeleteAccid> objaccid = new List<Model.mDeleteAccid>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.querytype);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.id);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.search);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("pAccountCloseByID", _dal.GetConnectionString(_pU.tokan));
                if (ds != null)
                {
                    string data = Convert.ToString(ds.Tables[0].Rows[0]["Column1"]);
                    if (data == "F")
                    {
                        saveflag = "F";
                        _returnds = null;
                        _Return = _cc.Message("e", "Account Not Deleted");
                    }
                    else
                    {
                        saveflag = "T";
                        _returnds = ds;
                        _Return = _cc.Message("s", "Account Delete Successfully");
                    }

                    if (saveflag == "T")
                    {
                        _clib.Commit();
                        _Return = _cc.Message("s", "Account Delete Successfully");
                    }
                    else
                    {
                        _clib.RollBack();
                    }

                }
                else
                {
                    _returnds = null;
                }
            }

            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("e", ex.Message.ToString());
                _clib.RollBack();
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
                    Success = false,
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
        [Route("Discount")]
        public IActionResult Discount(Param.pDiscount _pas)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pas.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pas.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            string _dcheck;
            string _accdiseid = "";
            try
            {

                string _accid = _pas.accid;
                string _refno = _pas.refno;


               
                string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ACC_ID)+" + "'#'" + "+CONVERT(VARCHAR, REF_NO)",
                 "ACCOUNT_DISC", _accid + "#" + _refno);
                switch (_checkd)
                {
                    case "NF":
                        {
                            for (int i = 0; i < _pas.modellist.Count; i++)
                            {
                                DataSet dsAcct = new DataSet();
                                dsAcct = _clib.ExecuteProcedures("SeqVal", "ACC_DISE_SEQ");
                                _accdiseid = Convert.ToString(dsAcct.Tables[0].Rows[0][0]);

                                if (dsAcct != null && dsAcct.Tables[0].Rows.Count > 0)
                                {
                                    String InsertAccount = "Insert Into ACCOUNT_DISC(ACC_DISC_ID, ACC_ID, REF_NO, DISC_PER, DISC_RATE)" +
                                                   " Values (" +
                                                   Convert.ToInt64(_accdiseid) + ", " +
                                                   Convert.ToInt32(_accid) + "," +
                                                    Convert.ToInt32(_pas.modellist[i].modelid) + "," +
                                                    Convert.ToDouble(0) + "," +
                                                    Convert.ToDouble(_pas.modellist[i].fieldvalue) + ")";
                                    if (_clib.ExecuteTSQL(InsertAccount) != true)
                                    {
                                        saveflag = "F";
                                        _Return = _cc.Message("e", "500~ Error In Record.");
                                        break;

                                    }
                                    else
                                    {
                                        saveflag = "T";
                                        _Return = _cc.Message("s", "Record Save Successfully");
                                    }
                                    if (saveflag == "T")
                                    {
                                        _clib.Commit();
                                        _Return = _cc.Message("s", "Record Updated Successfully");
                                    }
                                    else
                                    {
                                        _clib.RollBack();
                                    }
                                }
                            }
                        }
                        break;
                    case "F":
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Already Exist.");
                        }
                        break;
                    case "E":
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Exception");

                        }
                        break;
                }
                
            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("e", ex.Message.ToString());
                _clib.RollBack();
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



        [HttpPost]
        [Route("GetAcctype")]
        public IActionResult GetAcctype(pAcctype _pac)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mAcctype> objacctype = new List<Model.mAcctype>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pac.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pac.search);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pac.id);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pac.isactive);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("pKycbank", _dal.GetConnectionString(_pac.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_pac.querytype)
                            {
                                case "1":
                                    objacctype.Add(new Model.mAcctype()
                                    {
                                        acctypeid = Convert.ToString(ds.Tables[0].Rows[i]["ACC_TYPEID"]),
                                        acctype = Convert.ToString(ds.Tables[0].Rows[i]["ACC_TYPE"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                    break;
                            }
                        }

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Status Not Found");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Status Not Found");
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
                switch (_pac.querytype)
                {
                    case "1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objacctype,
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
        [Route("SaveUserAccountMap")]
        public async Task<IActionResult> SaveUserAccountMap()
        {
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "", saveflag = "";
            _cc = new CommanClass();
            string useraccmapid = "";
            string _checkdupre;
            string _newrecno = "";

            try
            {

                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string _cbouserid = Convert.ToString(formCollection["cbouserid"]);
                string _accname = Convert.ToString(formCollection["accname"]);
                string _accid = Convert.ToString(formCollection["accid"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);

                string[] pushtype = _pushtype.Split("#");
                if (pushtype[0] == "S")
                {
                    _clib.Connect();
                    _clib.Begin();

                    string[] accname = _accname.Split(",");
                    string[] accid = _accid.Split(",");
                    for (int i = 0; i < accid.Count(); i++)
                    {
                        string _checkdupuser = _cd.CheckDuplicateRecord("CONVERT(VARCHAR,USERID)+" + "'#'" + "+CONVERT(VARCHAR,ACC_ID)",
                         "USER_ACCOUNT_MAP", _cbouserid + "#" + accid[i]);
                        if (_checkdupuser == "NF")
                        {
                            _checkdupre = "NF";
                        }
                        else
                        {
                            if (i == 0)
                            {
                                _newrecno = accid[i];
                            }
                            else
                            {
                                _newrecno = _newrecno + "," + accid[i];
                            }
                            _checkdupre = accid[i];
                        }


                        if (_checkdupre == "NF")
                        {
                            DataSet ds = new DataSet();
                            ds = _clib.ExecuteProcedures("SeqVal", "USER_ACCOUNT_RIGHTS_SEQ");
                            useraccmapid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            if (ds != null && ds.Tables[0].Rows.Count > 0)
                            {
                                useraccmapid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                useraccmapid = "";
                            }
                            if (useraccmapid != "")
                            {
                                String Insert = "Insert Into USER_ACCOUNT_MAP (USERACCOUNTMAPID, USERID, ACC_ID, ISACTIVE) Values (" +
                                         Convert.ToInt32(useraccmapid) + ", " +
                                               +Convert.ToInt32(_cbouserid) + ", " +
                                         +Convert.ToInt32(accid[i]) + ", " +
                                        "'" + Convert.ToString(_isactive) + "')";
                                if (_clib.ExecuteTSQL(Insert) == true)
                                {
                                    saveflag = "T";
                                    _Return = _cc.Message("s", "Record Save Successfully");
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
                                _Return = _cc.Message("e", "Sequence Not Found");
                            }
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Duplicate Record Found= " + _accname);
                        }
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
            }

            catch (Exception ex)
            {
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



        [HttpPost]
        [Route("UserAccMapDelete")]
        public IActionResult UserAccMapDelete(Param.pUserAccMapDelete _pd)
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pd.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                string deleteRec = "DELETE FROM  USER_ACCOUNT_MAP WHERE USERACCOUNTMAPID = " + Convert.ToInt32(_pd.useraccmapid);
                if (_clib.ExecuteTSQL(deleteRec) == true)
                {
                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "Record Deleted Succesfully.");

                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "Error In Deleting Record.");
                }
                if (SuccessFlag == "T")
                {
                    _clib.Commit();
                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "Record Deleted Succesfully.");
                }
                else
                {
                    _clib.RollBack();
                }

            }
            catch (Exception ex)
            {
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
                _cc.Dispose();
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

