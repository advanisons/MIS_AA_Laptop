using checkduplicate;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : Controller
    {

        [HttpPost]
        [Route("GetState")]
        public IActionResult GetState(Param.pState _ps)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mState> objstate = new List<Model.mState>();
            List<Model.mcountry> obJcountry = new List<Model.mcountry>();
            List<Model.mStatedub> objstatedub = new List<Model.mStatedub>();
            try
            {
                if (_ps.querytype.Length == 7)
                {
                    DataClass oDbUtil = new DataClass();

                    oDbUtil.AddParameters("@QueryType ", DBUtilDBType.Varchar, DBUtilDirection.In, 7, _ps.querytype);
                    oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.search);
                    oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.id);

                    DataSet dsState = new DataSet();
                    dsState = oDbUtil.Execute_StoreProc_DataSet("State_Get", _dal.GetConnectionString(_ps.tokan));
                    if (dsState != null)
                    {
                        if (dsState.Tables[0].Rows.Count > 0)
                        {
                            switch (_ps.querytype)
                            {
                                case "f8MP0b1":
                                    for (int i = 0; i < dsState.Tables[0].Rows.Count; i++)
                                    {
                                        objstate.Add(new Model.mState()
                                        {
                                            stateid = Convert.ToString(dsState.Tables[0].Rows[i]["STATE_ID"]),
                                            statename = Convert.ToString(dsState.Tables[0].Rows[i]["STATE_NAME"]),
                                            statecode = Convert.ToString(dsState.Tables[0].Rows[i]["STATE_CODE"]),
                                            defaultstate = Convert.ToString(dsState.Tables[0].Rows[i]["DEFAULT_STATE"]),

                                        });
                                    }
                                    break;
                                case "4SqUiu2":
                                    for (int i = 0; i < dsState.Tables[0].Rows.Count; i++)
                                    {
                                        objstatedub.Add(new Model.mStatedub()
                                        {
                                            stateid = Convert.ToString(dsState.Tables[0].Rows[i]["STATE_ID"]),
                                            statename = Convert.ToString(dsState.Tables[0].Rows[i]["STATE_NAME"]),
                                            statecode = Convert.ToString(dsState.Tables[0].Rows[i]["STATE_CODE"]),
                                            defaultstate = Convert.ToString(dsState.Tables[0].Rows[i]["DEFAULT_STATE"]),
                                            countryid = Convert.ToString(dsState.Tables[0].Rows[i]["CC_ID"]),
                                            countrycode = Convert.ToString(dsState.Tables[0].Rows[i]["COUNTRY_CODE"]),

                                        });
                                    }
                                    break;
                                case "b240vm3":
                                    for (int i = 0; i < dsState.Tables[0].Rows.Count; i++)
                                    {
                                        obJcountry.Add(new Model.mcountry()
                                        {
                                            countryid = Convert.ToString(dsState.Tables[0].Rows[i]["CC_ID"]),
                                            countryname = Convert.ToString(dsState.Tables[0].Rows[i]["COUNTRY_NAME"]),
                                            countrycode = Convert.ToString(dsState.Tables[0].Rows[i]["COUNTRY_CODE"]),
                                            currencyname = Convert.ToString(dsState.Tables[0].Rows[i]["CURRENCY_NAME"]),
                                            currencycode = Convert.ToString(dsState.Tables[0].Rows[i]["CURRENCY_CODE"]),
                                            isdcode = Convert.ToString(dsState.Tables[0].Rows[i]["ISDCODE"]),
                                            isactive = Convert.ToString(dsState.Tables[0].Rows[i]["ISACTIVE"]),

                                        });
                                    }
                                    break;





                            }

                            saveflag = "T";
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
                switch (_ps.querytype)
                {
                    case "f8MP0b1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objstate,
                        };
                        break;
                    case "4SqUiu2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objstatedub,
                        };
                        break;
                    case "b240vm3":
                        response = new
                        {
                            Success = true,
                            Responsedata = obJcountry,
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
        [Route("GetUserLocationRights")]
        public IActionResult GetUserLocationRights(Param.pUserLocationRights _pulr)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mCategory> objcategory = new List<Model.mCategory>();


            List<Model.mUser> objUser = new List<Model.mUser>();
            List<Model.mUsermap> objumap = new List<Model.mUsermap>();
            List<Model.mUserDataDetail> objdetail = new List<Model.mUserDataDetail>();

            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 7, _pulr.querytype);
                oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _pulr.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pulr.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _pulr.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _pulr.id2);
                DataSet ds = new DataSet();
                if (_pulr.querytype.Length == 7)
                {
                    ds = oDbUtil.Execute_StoreProc_DataSet("Users_Get", _dal.GetConnectionString(_pulr.tokan));
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            switch (_pulr.querytype)
                            {
                                case "BtkvPL1":
                                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                    {
                                        objUser.Add(new Model.mUser()
                                        {
                                            userid = Convert.ToString(ds.Tables[0].Rows[i]["USERID"]),
                                            username = Convert.ToString(ds.Tables[0].Rows[i]["USERNAME"]),
                                            isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                        });
                                    }
                                    break;
                                case "v28z3D2":
                                case "fZfb1p3":
                                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                    {
                                        objumap.Add(new Model.mUsermap()
                                        {
                                            userlocationid = Convert.ToString(ds.Tables[0].Rows[i]["USER_LOCATIONID"]),
                                            userid = Convert.ToString(ds.Tables[0].Rows[i]["USERID"]),
                                            locationid = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONID"]),
                                            username = Convert.ToString(ds.Tables[0].Rows[i]["USERNAME"]),
                                            locationname = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),
                                            IsActive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        });
                                    }
                                    break;




                                case "QJ5d9E7":
                                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                    {
                                        objdetail.Add(new Model.mUserDataDetail()
                                        {
                                            userid = Convert.ToString(ds.Tables[0].Rows[i]["USERID"]),
                                            username = Convert.ToString(ds.Tables[0].Rows[i]["USERNAME"]),
                                            userpassword = Convert.ToString(ds.Tables[0].Rows[i]["USER_PASSWORD"]),
                                            companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYID"]),
                                            activeuser = Convert.ToString(ds.Tables[0].Rows[i]["ACTIVEUSER"]),
                                            IsActive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                            useremailid = Convert.ToString(ds.Tables[0].Rows[i]["USER_EMAILID"]),
                                            securitycode = Convert.ToString(ds.Tables[0].Rows[i]["SECURITY_CODE"]),
                                            useremailpassword = Convert.ToString(ds.Tables[0].Rows[i]["USR_EMAIL_PASSWORD"]),
                                            istaskmanager = Convert.ToString(ds.Tables[0].Rows[i]["ISTASKMANAGER"]),
                                            usrimg = Convert.ToString(ds.Tables[0].Rows[i]["USER_IMG"]),
                                        });
                                    }
                                    break;



                            }

                            saveflag = "T";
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
                _cc.Dispose();
                _dal.Dispose();
            }

            var response = (Object)null;
            if (saveflag == "T")
            {
                switch (_pulr.querytype)
                {
                    case "BtkvPL1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objUser,
                        };
                        break;
                    case "v28z3D2":
                    case "fZfb1p3":
                        response = new
                        {
                            Success = true,
                            Responsedata = objumap,
                        };
                        break;
                    case "QJ5d9E7":
                        response = new
                        {
                            Success = true,
                            Responsedata = objdetail,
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
        [Route("UserLocationRightsSAVE")]
        public async Task<IActionResult> UserLocationRights()
        {
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);

            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _userlocid;
            //string bsubcatdescid = "";
            string _dcheck;
            string _newrecno = "";

            try
            {

                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string _locationid = Convert.ToString(formCollection["locationid"]);
                string locationname = Convert.ToString(formCollection["locationname"]);
                string _userid = Convert.ToString(formCollection["userid"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);

                string[] pushtype = _pushtype.Split("#");
                if (pushtype[0] == "S")
                {
                    string[] locname = locationname.Split(",");
                    string[] locid = _locationid.Split(",");

                    /*  for (int i = 0; i < locname.Length; i++)
                      {*/

                    for (int i = 0; i < locid.Length; i++)
                    {
                        string _checkduploc = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, USERID)+" + "'#'" + "+CONVERT(VARCHAR, LOCATIONID)",
                        "USER_LOCATION", _userid + "#" + locid[i]);
                        if (_checkduploc == "NF")
                        {
                            _dcheck = "NF";
                        }
                        else
                        {
                            if (i == 0)
                            {
                                _newrecno = locname[i];
                            }
                            else
                            {
                                _newrecno = _newrecno + "," + locname[i];
                            }
                            _dcheck = locname[i];
                        }
                        if (_dcheck == "NF")
                        {
                            DataSet ds = new DataSet();
                            ds = _clib.ExecuteProcedures("SeqVal", "USER_LOCATIONID_SEQ");
                            _userlocid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            if (ds != null)
                            {
                                _userlocid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                _userlocid = " ";
                            }
                            if (_userlocid != " ")
                            {
                                String Insert = "Insert  Into USER_LOCATION (USER_LOCATIONID, USERID, LOCATIONID, ISACTIVE) Values (" +
                                        Convert.ToInt32(_userlocid) + ", " +
                                        Convert.ToInt32(_userid) + ", " +
                                        Convert.ToInt32(locid[i]) + ", " +
                                         Convert.ToInt32(_isactive) + ")";
                                /* "'" + Convert.ToString(_b).ToUpper() + "'" + ", " +
                                 Convert.ToInt32(_isactive) + ")";*/
                                if (_clib.ExecuteSQL(Insert) == true)
                                {
                                    saveflag = "T";
                                    _Return = _cc.Message("s", "User Location save successfully");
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
                            _Return = _cc.Message("i", "Duplicate Record Found= " + _newrecno);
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



        //[HttpPost]
        //[Route("UserLocationRightsSave")]
        //public IActionResult UserLocationRightsSave(Param.pUserLocationRightsSave _pulrs)
        //{
        //    Helper.Dal _dal = new Helper.Dal();
        //    clib.Clib _clib = new Clib(_dal.GetConnectionString(_pulrs.tokan));
        //    checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pulrs.tokan));
        //    globalservices.CommanClass _cc = new CommanClass();
        //    string _Return = "";
        //    string saveflag = "";
        //    string _userlocid = "";
        //    string _newrecno = "";
        //    _cc = new CommanClass();
        //    string _checkdup="";
        //    _clib.Connect();
        //    _clib.Begin();
        //    try
        //    {
        //        string[] locname = _pulrs.locationname.Split(",");
        //        string[] locid = _pulrs.locationid.Split(",");

        //        for (int i = 0; i < locid.Length; i++)
        //        {
        //            string _checkdata = _pulrs.userid + "#" + locid[i];
        //            string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, USERID)+" + "'#'" + "+CONVERT(VARCHAR, LOCATIONID)",
        //             "USER_LOCATION", _checkdata);
        //            if (_checkd == "NF")
        //            {
        //                _checkdup = "NF";
        //            }
        //            else
        //            {
        //                if (i == 0)
        //                {
        //                    _newrecno = locname[i];
        //                }
        //                else
        //                {
        //                    _newrecno = _newrecno + "," + locname[i];
        //                }
        //                _Return = locname[i];
        //                _checkdup = "F";
        //                break;
        //            }

        //        }


        //        switch (_checkdup)
        //        {
        //            case "NF":
        //                {
        //                    for (int j = 0; j < locid.Length; j++)
        //                    {
        //                        DataSet ds = new DataSet();
        //                        ds = _clib.ExecuteProcedures("SeqVal", "USER_LOCATIONID_SEQ");
        //                        _userlocid = Convert.ToString(ds.Tables[0].Rows[0][0]);
        //                        if (ds != null)
        //                        {
        //                            _userlocid = Convert.ToString(ds.Tables[0].Rows[0][0]);
        //                        }
        //                        else
        //                        {
        //                            _userlocid = " ";
        //                        }
        //                        if (_userlocid != " ")
        //                        {
        //                            String Insert = "Insert  Into USER_LOCATION (USER_LOCATIONID, USERID, LOCATIONID, ISACTIVE) Values (" +
        //                                    Convert.ToInt32(_pulrs.userlocid) + ", " +
        //                                    Convert.ToInt32(_pulrs.userid) + ", " +
        //                                    Convert.ToInt32(locid[j]) + ", " +
        //                                     Convert.ToInt32(_pulrs.isactive) + ")";
        //                            /* "'" + Convert.ToString(_b).ToUpper() + "'" + ", " +
        //                             Convert.ToInt32(_isactive) + ")";*/
        //                            if (_clib.ExecuteSQL(Insert) == true)
        //                            {
        //                                saveflag = "T";
        //                                _Return = _cc.Message("s", "User Location save successfully");
        //                            }
        //                            else
        //                            {
        //                                saveflag = "F";
        //                                _Return = _cc.Message("e", "Error in Record Saving");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            saveflag = "F";
        //                            _Return = _cc.Message("e", "Sequence Not Found");
        //                        }
        //                    }

        //                }
        //                break;
        //            case "F":
        //                {
        //                    saveflag = "F";
        //                    _Return = _cc.Message("i", "Already Exist.");
        //                }
        //                break;
        //            case "E":
        //                {
        //                    saveflag = "F";
        //                    _Return = _cc.Message("e", "Exception");

        //                }
        //                break;
        //        }

        //        if (saveflag == "T")
        //        {
        //            _clib.Commit();
        //        }
        //        else
        //        {
        //            _clib.RollBack();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        saveflag = "F";
        //        _clib.RollBack();
        //        _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
        //    }
        //    finally
        //    {
        //        _dal.Dispose();
        //        _clib.DisposeResources();
        //        _cd.Dispose();
        //        _cc.Dispose();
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


        [HttpPost]
        [Route("SaveLocation")]
        public async Task<IActionResult> SaveLocation()
        {
            string _Return = "", saveflag = ""; string _locid = "";

            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);

            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            //string Locid = "";
            try
            {
               
              
              
                string _locationname = Convert.ToString(formCollection["locationname"]).ToUpper();
                string _prefix = Convert.ToString(formCollection["prefix"]).ToUpper();
                string _locationcode = Convert.ToString(formCollection["locationcode"]).ToUpper();
                string _contact = Convert.ToString(formCollection["contact"]);
                string _address = Convert.ToString(formCollection["address"]);
                string _city = Convert.ToString(formCollection["city"]);
                string _state = Convert.ToString(formCollection["state"]);
                string _stateid = Convert.ToString(formCollection["stateid"]);
                string _zip = Convert.ToString(formCollection["zip"]);
                string _phone = Convert.ToString(formCollection["phone"]);
                string _fax = Convert.ToString(formCollection["fax"]);
                string _email = Convert.ToString(formCollection["email"]);
                string _pan = Convert.ToString(formCollection["pan"]) == "null" ? "-" : Convert.ToString(formCollection["pan"]);
                string _gst = Convert.ToString(formCollection["gst"]) == "null" ? "-" : Convert.ToString(formCollection["gst"]);
                string _lic1 = Convert.ToString(formCollection["lic1"]) == "null" ? "-" : Convert.ToString(formCollection["lic1"]);
                string _lic2 = Convert.ToString(formCollection["lic2"]) == "null" ? "-" : Convert.ToString(formCollection["lic2"]);
                string _website = Convert.ToString(formCollection["website"]) == "null" ? "-" : Convert.ToString(formCollection["website"]);
                int _userid = Convert.ToInt32(formCollection["userid"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);
                string _company_addressid = Convert.ToString(formCollection["company_addressid"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);
                string _locationtype_id = Convert.ToString(formCollection["locationtype_id"]);
                string _locationsubtype_id = Convert.ToString(formCollection["locationsubtype_id"]);
                string _parentlocationid = Convert.ToString(formCollection["parentlocationid"]);
                string _countryid = Convert.ToString(formCollection["countryid"]);
                string _lic3 = Convert.ToString(formCollection["lic3"]) == "null" ? "-" : Convert.ToString(formCollection["lic3"]);
                string _lic4 = Convert.ToString(formCollection["lic4"]) == "null" ? "-" : Convert.ToString(formCollection["lic4"]);
                string _lic5 = Convert.ToString(formCollection["lic5"]) == "null" ? "-" : Convert.ToString(formCollection["lic5"]);

             

                    string ContinueFlagLoccode = "N";
                    string _check = _cd.CheckDuplicateRecord("LOCCODE", "LOCATION", _locationcode.Trim());
                    if (_check == "NF")
                    {
                        ContinueFlagLoccode = "Y";
                    }
                    else
                    {
                        ContinueFlagLoccode = "N";
                    }
                    string ContinueFlagLocPrefix = "";
                    string _checkPrefix = _cd.CheckDuplicateRecord("PREFIX", "LOCATION", _prefix.Trim());
                    if (_checkPrefix == "NF")
                    {
                        ContinueFlagLocPrefix = "Y";
                    }
                    else
                    {
                        ContinueFlagLocPrefix = "N";
                    }

                    if (ContinueFlagLoccode == "Y" && ContinueFlagLocPrefix == "Y")
                    {

                        //   _clib = new Clib(_configuration.GetConnectionString(_tokan));
                        _clib.Connect();
                        _clib.Begin();
                        DataSet ds = new DataSet();
                        ds = _clib.ExecuteProcedures("SeqVal", "LOCATION_SEQ");
                        _locid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                        if (ds != null)
                        {
                            _locid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                        }
                        else
                        {
                            _locid = "";
                        }
                        if (_locid != "")
                        {
                            string Insert = "Insert into LOCATION (LOCATIONID,LOCATIONNAME,PREFIX,LOCCODE,CONTACT," +
                                       " ADDRESS,CITY,STATE,ZIP,PHONE,FAX,EMAIL," +
                                       " PAN,GST,LICENCE,Licence2,WEBSITE,USERID,CompanyID,COMPANY_ADDRESSID,ISACTIVE,LOCATIONTYPE_ID,LOCATION_SUBTYPE_ID,CURRID,PARENTLOCID,COUNTRYID," +
                                       " LICENCE3,LICENCE4,LICENCE5,STATE_ID ) Values (" +
                                                    Convert.ToInt32(_locid) + ", " +
                                                     "'" + Convert.ToString(_locationname) + "'" + "," +
                                                     "'" + Convert.ToString(_prefix) + "'" + "," +
                                                     "'" + Convert.ToString(_locationcode) + "'" + "," +
                                                     "'" + Convert.ToString(_contact) + "'" + "," +
                                                     "'" + Convert.ToString(_address) + "'" + "," +
                                                     "'" + Convert.ToString(_city) + "'" + "," +
                                                     "'" + Convert.ToString(_state) + "'" + "," +
                                                     "'" + Convert.ToString(_zip) + "'" + "," +
                                                     "'" + Convert.ToString(_phone) + "'" + "," +
                                                     "'" + Convert.ToString(_fax) + "'" + "," +
                                                     "'" + Convert.ToString(_email) + "'" + "," +
                                                     "'" + Convert.ToString(_pan) + "'" + "," +
                                                     "'" + Convert.ToString(_gst) + "'" + "," +
                                                     "'" + Convert.ToString(_lic1) + "'" + "," +
                                                     "'" + Convert.ToString(_lic2) + "'" + "," +
                                                     "'" + Convert.ToString(_website) + "'" + ","
                                                     + Convert.ToInt32(_userid) + "," +
                                                     +Convert.ToInt32(_companyid) + "," +
                                                     +Convert.ToInt32(_company_addressid) + "," +
                                                     +Convert.ToInt32(1) + "," +
                                                     +Convert.ToInt32(_locationtype_id) + "," +
                                                            +Convert.ToInt32(_locationsubtype_id) + "," +
                                                     +Convert.ToInt32(_countryid) + "," +
                                                     +Convert.ToInt32(_parentlocationid) + "," +
                                                     +Convert.ToInt32(_countryid) + "," +
                                                     "'" + Convert.ToString(_lic3) + "'" + "," +
                                                     "'" + Convert.ToString(_lic4) + "'" + "," +
                                                     "'" + Convert.ToString(_lic5) + "'" + ", " +
                                                     Convert.ToInt32(_stateid) + ")";

                            if (_clib.ExecuteTSQL(Insert) == true)
                            {
                                saveflag = "T";
                                _Return = _cc.Message("s", "Location save successfully");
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
                        if (saveflag == "T")
                        {
                            _clib.Commit();
                        }
                        else
                        {
                            _clib.RollBack();
                        }
                    }

                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Location Not Created.\n Please Check LocCode/Prefix Should be unique");
                    }
            

            }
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
        [Route("UpdateLocation")]
        public async Task<IActionResult> UpdateLocation()
        {
            string _Return = "", saveflag = "";
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);

            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            //string Locid = "";
            try
            {
     
                string _locationname = Convert.ToString(formCollection["locationname"]).ToUpper();
                string _prefix = Convert.ToString(formCollection["prefix"]).ToUpper();
                string _locationcode = Convert.ToString(formCollection["locationcode"]).ToUpper();
                string _contact = Convert.ToString(formCollection["contact"]);
                string _address = Convert.ToString(formCollection["address"]);
                string _city = Convert.ToString(formCollection["city"]);
                string _state = Convert.ToString(formCollection["state"]);
                string _stateid = Convert.ToString(formCollection["stateid"]);
                string _zip = Convert.ToString(formCollection["zip"]);
                string _phone = Convert.ToString(formCollection["phone"]);
                string _fax = Convert.ToString(formCollection["fax"]);
                string _email = Convert.ToString(formCollection["email"]);
                string _pan = Convert.ToString(formCollection["pan"]) == "null" ? "-" : Convert.ToString(formCollection["pan"]);
                string _gst = Convert.ToString(formCollection["gst"]) == "null" ? "-" : Convert.ToString(formCollection["gst"]);
                string _lic1 = Convert.ToString(formCollection["lic1"]) == "null" ? "-" : Convert.ToString(formCollection["lic1"]);
                string _lic2 = Convert.ToString(formCollection["lic2"]) == "null" ? "-" : Convert.ToString(formCollection["lic2"]);
                string _website = Convert.ToString(formCollection["website"]) == "null" ? "-" : Convert.ToString(formCollection["website"]);
                int _userid = Convert.ToInt32(formCollection["userid"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);
                string _company_addressid = Convert.ToString(formCollection["company_addressid"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);
                string _locationtype_id = Convert.ToString(formCollection["locationtype_id"]);
                string _locationsubtype_id = Convert.ToString(formCollection["locationsubtype_id"]);
                string _parentlocationid = Convert.ToString(formCollection["parentlocationid"]);
                string _countryid = Convert.ToString(formCollection["countryid"]);
                string _locid = Convert.ToString(formCollection["locid"]);
                string _lic3 = Convert.ToString(formCollection["lic3"]) == "null" ? "-" : Convert.ToString(formCollection["lic3"]);
                string _lic4 = Convert.ToString(formCollection["lic4"]) == "null" ? "-" : Convert.ToString(formCollection["lic4"]);
                string _lic5 = Convert.ToString(formCollection["lic5"]) == "null" ? "-" : Convert.ToString(formCollection["lic5"]);

             
                  
                
                    string Upadte = " Update LOCATION Set " +
                                      " ADDRESS= " + "'" + Convert.ToString(_address).ToUpper() + "'" + "," +
                                      "CITY=" + "'" + Convert.ToString(_city) + "'" + "," +
                                       "STATE=" + "'" + Convert.ToString(_state) + "'" + "," +
                                          "STATE_ID=" + Convert.ToInt32(_stateid) + "," +
                                       "CONTACT=" + "'" + Convert.ToString(_contact) + "'" + "," +
                                       "ZIP=" + "'" + Convert.ToString(_zip) + "'" + "," +
                                       "PHONE=" + "'" + Convert.ToString(_phone) + "'" + "," +
                                       "FAX=" + "'" + Convert.ToString(_fax) + "'" + "," +
                                       "EMAIL=" + "'" + Convert.ToString(_email) + "'" + "," +
                                       "PAN=" + "'" + Convert.ToString(_pan) + "'" + "," +
                                        "GST=" + "'" + Convert.ToString(_gst) + "'" + "," +
                                         "LICENCE=" + "'" + Convert.ToString(_lic1) + "'" + "," +
                                          "LICENCE2=" + "'" + Convert.ToString(_lic2) + "'" + "," +
                                          "LICENCE3=" + "'" + Convert.ToString(_lic3) + "'" + "," +
                                          "LICENCE4=" + "'" + Convert.ToString(_lic4) + "'" + "," +
                                          "LICENCE5=" + "'" + Convert.ToString(_lic5) + "'" + "," +
                                          "WEBSITE=" + "'" + Convert.ToString(_website) + "'" + "," +
                                      " LOCATIONTYPE_ID=" + Convert.ToInt32(_locationtype_id) + "," +
                                         " LOCATION_SUBTYPE_ID=" + Convert.ToInt32(_locationsubtype_id) + "," +
                                      " CURRID=" + Convert.ToInt32(_countryid) + "," +
                                      " COUNTRYID=" + Convert.ToInt32(_countryid) +
                                       " WHERE LOCATIONID  =" + Convert.ToInt32(_locid);

                    if (_clib.ExecuteSQL(Upadte) == true)
                    {
                        saveflag = "T";
                        _Return = _cc.Message("s", "Location update successfully");
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Error in Record Saving");
                    }
                    /* if (saveflag == "T")
                     {
                         _clib.Commit();
                     }
                     else
                     {
                         _clib.RollBack();
                     }*/
                



            }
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
        [Route("LocationList")]
        public IActionResult GetLocationList(Param.pLoation _ploc)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mLocation> objloc = new List<Model.mLocation>();
            List<Model.msubtype> objsubtype = new List<Model.msubtype>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ploc.querytype);
                oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ploc.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ploc.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ploc.id);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("Location_Get", _dal.GetConnectionString(_ploc.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_ploc.querytype)
                            {
                                case "pCClBx1":
                                case "krTVgA2":
                                case "TlKRzm3":
                                    objloc.Add(new Model.mLocation()
                                    {

                                        locationid = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONID"]),
                                        locationname = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),
                                        prefix = Convert.ToString(ds.Tables[0].Rows[i]["PREFIX"]),
                                        loccode = Convert.ToString(ds.Tables[0].Rows[i]["LOCCODE"]),
                                        contact = Convert.ToString(ds.Tables[0].Rows[i]["CONTACT"]),
                                        address = Convert.ToString(ds.Tables[0].Rows[i]["ADDRESS"]),
                                        city = Convert.ToString(ds.Tables[0].Rows[i]["CITY"]),
                                        state = Convert.ToString(ds.Tables[0].Rows[i]["STATE"]),
                                        zip = Convert.ToString(ds.Tables[0].Rows[i]["ZIP"]),
                                        phone = Convert.ToString(ds.Tables[0].Rows[i]["PHONE"]),
                                        fax = Convert.ToString(ds.Tables[0].Rows[i]["FAX"]),
                                        email = Convert.ToString(ds.Tables[0].Rows[i]["EMAIL"]),
                                        pan = Convert.ToString(ds.Tables[0].Rows[i]["PAN"]),
                                        gst = Convert.ToString(ds.Tables[0].Rows[i]["GST"]),
                                        licence = Convert.ToString(ds.Tables[0].Rows[i]["LICENCE"]),
                                        licence2 = Convert.ToString(ds.Tables[0].Rows[i]["Licence2"]),
                                        website = Convert.ToString(ds.Tables[0].Rows[i]["WEBSITE"]),
                                        userid = Convert.ToString(ds.Tables[0].Rows[i]["USERID"]),
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYID"]),
                                        companyaddress = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_ADDRESSID"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        locationtypeid = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONTYPE_ID"]),
                                        locationtype = Convert.ToString(ds.Tables[0].Rows[i]["LOCATION_TYPE"]),
                                        currid = Convert.ToString(ds.Tables[0].Rows[i]["CURRID"]),
                                        parentlocid = Convert.ToString(ds.Tables[0].Rows[i]["PARENTLOCID"]),
                                        countryid = Convert.ToString(ds.Tables[0].Rows[i]["COUNTRYID"]),
                                        licence3 = Convert.ToString(ds.Tables[0].Rows[i]["LICENCE3"]),
                                        licence4 = Convert.ToString(ds.Tables[0].Rows[i]["LICENCE4"]),
                                        licence5 = Convert.ToString(ds.Tables[0].Rows[i]["LICENCE5"]),

                                        mailsendapp = Convert.ToString(ds.Tables[0].Rows[i]["MAILSENDAPP"]),
                                        mailhost = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_HOST"]),
                                        mailusername = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_USERNAME"]),
                                        mailpassword = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_PASSWORD"]),
                                        mailport = Convert.ToString(ds.Tables[0].Rows[i]["MAIL_PORT"]),
                                        mailssl = Convert.ToString(ds.Tables[0].Rows[i]["MAILSSL"]),
                                        smsapp = Convert.ToString(ds.Tables[0].Rows[i]["T_SMS"]),
                                        locationsubtype = Convert.ToString(ds.Tables[0].Rows[i]["LOCATION_SUBTYPE"]),
                                        locationsubtypeid = Convert.ToString(ds.Tables[0].Rows[i]["LOCATION_SUBTYPE_ID"]),
                                        contryname = Convert.ToString(ds.Tables[0].Rows[i]["COUNTRY_NAME"]),
                                        statename = Convert.ToString(ds.Tables[0].Rows[i]["STATE_NAME"]),
                                        stateid = Convert.ToString(ds.Tables[0].Rows[i]["STATE_ID"]),
                                        collectorate = Convert.ToString(ds.Tables[0].Rows[i]["COLLECTORATE"]),

                                    });
                                    break;


                                case "IoDYoR6":
                                    /*LOCATION_SUB_TYPE_ID, LOCATIONTYPE_ID, LOCATION_SUBTYPE, SUBTYPE_CODE, ISACTIVE*/
                                    objsubtype.Add(new Model.msubtype()
                                    {
                                        locationsubtypeid = Convert.ToString(ds.Tables[0].Rows[i]["LOCATION_SUB_TYPE_ID"]),
                                        locationtypeid = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONTYPE_ID"]),
                                        locationsubtype = Convert.ToString(ds.Tables[0].Rows[i]["LOCATION_SUBTYPE"]),
                                        subtypecode = Convert.ToString(ds.Tables[0].Rows[i]["SUBTYPE_CODE"]),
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
                switch (_ploc.querytype)
                {
                    case "pCClBx1":
                    case "krTVgA2":
                    case "TlKRzm3":
                        response = new
                        {
                            Success = true,
                            Responsedata = objloc,
                        };
                        break;
                    case "IoDYoR6":
                        response = new
                        {
                            Success = true,
                            Responsedata = objsubtype,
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
        [Route("LocationType")]
        public IActionResult GetLocationType(Param.pLocationType _ploctype)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mLocationType> objloctype = new List<Model.mLocationType>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ploctype.querytype);
                oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ploctype.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ploctype.isactive);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("LocationType_Get", _dal.GetConnectionString(_ploctype.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            objloctype.Add(new Model.mLocationType()
                            {

                                locationtypeid = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONTYPE_ID"]),
                                locationtype = Convert.ToString(ds.Tables[0].Rows[i]["LOCATION_TYPE"]),
                                isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                            });
                        }

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "LocationType Not Fount");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "LocationType Not Fount");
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
            if (saveflag == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = objloctype,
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

        [HttpPost("GenerateTrancation"), DisableRequestSizeLimit]
        public async Task<IActionResult> GenerateTrancation()
        {

            string _return = "";
            string saveflag = "";
            string _dcheckAcyear, _dcheckSuffix;

            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);

            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {

               
                string _locationid = Convert.ToString(formCollection["locationid"]);
                string _acyear = Convert.ToString(formCollection["acyear"]);
                string _recordtypeid = Convert.ToString(formCollection["recordtypeid"]) == "null" ? "-" : Convert.ToString(formCollection["_recordtypeid"]);
                string _name = Convert.ToString(formCollection["name"]) == "null" ? "-" : Convert.ToString(formCollection["_name"]);
                string _shortname = Convert.ToString(formCollection["shortname"]) == "null" ? "-" : Convert.ToString(formCollection["_shortname"]);
                string _lastno = Convert.ToString(formCollection["lastno"]);
                string _suffix = Convert.ToString(formCollection["suffix"]);
                int _userid = Convert.ToInt32(formCollection["regid"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);
                string _company_addressid = Convert.ToString(formCollection["company_addressid"]);

                string _checkdupAcYear = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ACYEAR)+" + "'#'" + "+CONVERT(VARCHAR, LOCATIONID)",
                    "LAST_TRN_NO", _acyear + "#" + _locationid);
                if (_checkdupAcYear == "NF")
                {
                    _dcheckAcyear = "NF";
                }
                else
                {
                    _dcheckAcyear = _acyear;
                }

                if (_dcheckAcyear == "NF")
                {

                    _cc = new CommanClass();
                    DataSet _ds = new DataSet();
                    _ds = _cd.GetRecordType("1", "", _dal.GetConnectionString(_tokan));

                    if (_ds != null)
                    {
                        if (_ds.Tables[0].Rows.Count > 0)
                        {
                            _clib.Connect();
                            _clib.Begin();

                            for (int i = 0; i < _ds.Tables[0].Rows.Count; i++)
                            {
                                String InsertLASTNO = " Insert Into LAST_TRN_NO(LOCATIONID,ACYEAR,RECORDTYPEID,NAME," +
                                " SHORTNAME,LASTNO,SUFFIX,USERID,COMPANYID,COMPANY_ADDRESSID)" +
                                " Values (" + Convert.ToInt32(_locationid) + "," +
                                Convert.ToInt32(_acyear) + "," +
                                Convert.ToInt32(_ds.Tables[0].Rows[i]["RECORD_TYPEID"]) + "," +
                                "'" + Convert.ToString(_ds.Tables[0].Rows[i]["NAME"]) + "'" + "," +
                                "'" + Convert.ToString(_ds.Tables[0].Rows[i]["SHORTNAME"]) + "'" + "," +
                                Convert.ToInt32(0) + "," +
                                "'" + Convert.ToString(_suffix) + "'" + "," +
                                Convert.ToInt32(_userid) + "," +
                                Convert.ToInt32(_companyid) + "," +
                                Convert.ToInt32(1) + ")";
                                if (_clib.ExecuteTSQL(InsertLASTNO) == true)
                                {
                                    saveflag = "T";
                                    _return = _cc.Message("s", "Transaction save successfully");
                                }
                                else
                                {
                                    saveflag = "F";
                                    _return = _cc.Message("e", "Error in Record Saving");
                                    break;
                                }
                            }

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
                else
                {
                    saveflag = "F";
                    _return = _cc.Message("i", "Duplicate Record Found = " + _dcheckAcyear);
                }

            }

            catch (Exception ex)
            {
                saveflag = "F";
                _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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
                    Responsedata = _return,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _return,
                };
                return Ok(response);
            }
        }




        [HttpPost]
        [Route("GetTransaction")]
        public IActionResult GetTransaction(Param.pTransaction _pT)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mTransaction> objTransactyion = new List<Model.mTransaction>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pT.querytype);
                oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pT.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pT.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pT.id);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("Location_Get", _dal.GetConnectionString(_pT.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        switch (_pT.querytype)
                        {
                            case "JRr4aEf5":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    objTransactyion.Add(new Model.mTransaction()
                                    {
                                        locationid = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONID"]),
                                        acyear = Convert.ToString(ds.Tables[0].Rows[i]["ACYEAR"]),
                                        recordtypeid = Convert.ToString(ds.Tables[0].Rows[i]["RECORDTYPEID"]),
                                        name = Convert.ToString(ds.Tables[0].Rows[i]["NAME"]),

                                        shortname = Convert.ToString(ds.Tables[0].Rows[i]["SHORTNAME"]),
                                        lastno = Convert.ToString(ds.Tables[0].Rows[i]["LASTNO"]),
                                        suffix = Convert.ToString(ds.Tables[0].Rows[i]["SUFFIX"]),
                                        userid = Convert.ToString(ds.Tables[0].Rows[i]["USERID"]),

                                        updatedt = Convert.ToString(ds.Tables[0].Rows[i]["UPDATEDT"]),
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYID"]),
                                        companyaddid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_ADDRESSID"]),

                                        locationname = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),

                                    });
                                }
                                break;

                        }

                        saveflag = "T";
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
                switch (_pT.querytype)
                {
                    case "JRr4aEf5":
                        response = new
                        {
                            Success = true,
                            Responsedata = objTransactyion,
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
