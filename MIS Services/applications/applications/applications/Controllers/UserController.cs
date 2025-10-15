using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace applications.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        [HttpPost]
        [Route("GetUser")]
        public IActionResult GetUser(Param.pUser _pU)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            ApplicationCommanClass _ac = new ApplicationCommanClass();
            List<Model.mUser> objUser = new List<Model.mUser>();
            List<Model.mUsermap> objumap = new List<Model.mUsermap>();
            List<Model.mUserdata> objUserdata = new List<Model.mUserdata>();
            try
            {
                DataClass oDbUtil = new DataClass();
                DataClass oDbUtils = new DataClass();


                DataSet ds = new DataSet();
                DataSet dsr = new DataSet();
                if (_pU.querytype == "fLkdJkC4")
                {

                    oDbUtils.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "5");
                    oDbUtils.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.search);
                    oDbUtils.AddParameters("@CompanyID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                    oDbUtils.AddParameters("@RegID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                    dsr = oDbUtils.Execute_StoreProc_DataSet("GetRegister", _dal.GetConnectionString("serverConnection"));

                    if (dsr != null)
                    {
                        _cc = new CommanClass();
                        string sr = _ac.GenerateServerRegView(dsr, _dal.GetConnectionString(_pU.tokan));

                        oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.querytype);
                        oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.search);
                        oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.isactive);
                        ds = oDbUtil.Execute_StoreProc_DataSet("Users_Get", _dal.GetConnectionString(_pU.tokan));
                    }



                }
                else
                {

                    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.querytype);
                    oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.search);
                    oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pU.isactive);
                    ds = oDbUtil.Execute_StoreProc_DataSet("Users_Get", _dal.GetConnectionString(_pU.tokan));
                }
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        switch (_pU.querytype)
                        {
                            case "BtkvPL1":
                            case "or2RhYE6":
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


                            case "fLkdJkC4":



                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    objUserdata.Add(new Model.mUserdata()
                                    {



                                        accid = Convert.ToString(ds.Tables[0].Rows[i]["ACC_ID"]),
                                        accname = Convert.ToString(ds.Tables[0].Rows[i]["ACC_NAME"]),
                                        firstname = Convert.ToString(ds.Tables[0].Rows[i]["FIRSTNAME"]),
                                        middlename = Convert.ToString(ds.Tables[0].Rows[i]["MIDDLENAME"]),
                                        lastname = Convert.ToString(ds.Tables[0].Rows[i]["LASTNAME"]),
                                        email = Convert.ToString(ds.Tables[0].Rows[i]["EMAIL"]),
                                        mobile = Convert.ToString(ds.Tables[0].Rows[i]["MOBILE"]),
                                        phone = Convert.ToString(ds.Tables[0].Rows[i]["PHONE"]),
                                        dob = Convert.ToString(ds.Tables[0].Rows[i]["DOB"]),
                                        department = Convert.ToString(ds.Tables[0].Rows[i]["DEPARTMENT"]),
                                        designation = Convert.ToString(ds.Tables[0].Rows[i]["DESIGNATION"]),
                                        acccode = Convert.ToString(ds.Tables[0].Rows[i]["ACC_CODE"]),
                                        reporttoid = Convert.ToString(ds.Tables[0].Rows[i]["REPORT_TO_ID"]),
                                        reportto = Convert.ToString(ds.Tables[0].Rows[i]["REPORTING_TO"]),
                                        userimg = Convert.ToString(ds.Tables[0].Rows[i]["USER_IMG"]),
                                    });
                                }
                                break;
                        }

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "User Not Found");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "User Not Found");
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
                switch (_pU.querytype)
                {
                    case "BtkvPL1":
                    case "or2RhYE6":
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
                    case "fLkdJkC4":
                        response = new
                        {
                            Success = true,
                            Responsedata = objUserdata,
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

