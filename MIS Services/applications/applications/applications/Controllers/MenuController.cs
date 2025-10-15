using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

using applications.Model;
using applications.Param;
using clib;
using globalservices;
using dataclass;
using System.Data.SqlClient;
using static applications.Model.mMenu;
using checkduplicate;
using applications.Helper;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace applications.MenuControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : Controller
    {

        [HttpPost]
        [Route("Menu")]
        public IActionResult GetMenu(pMenu.pGetLoginCredentials _lcm)
        {
            Helper.Dal _dal = new Helper.Dal();
            DataTable dtpm = new DataTable();
            DataTable dtmm = new DataTable();
            globalservices.CommanClass _cc = new CommanClass();
           
            string _Return="";
            List<mMenu.mParentMenu> objmMenu = new List<mMenu.mParentMenu>();
            SqlConnection con = new SqlConnection(_dal.GetConnectionString(_lcm.tokan));
            try
            {
                con.Open();
                SqlDataAdapter sqlda = new SqlDataAdapter("GetMenu", con);
                sqlda.SelectCommand.CommandType = CommandType.StoredProcedure;
                sqlda.SelectCommand.Parameters.AddWithValue("QueryType", _lcm.querytype);
                sqlda.SelectCommand.Parameters.AddWithValue("Search", _lcm.search);
                sqlda.SelectCommand.Parameters.AddWithValue("Userid", _lcm.userid);
                sqlda.Fill(dtmm);
                dtpm = dtmm;
                DataRow[] resultpaentmenu = dtpm.Select("PARENTMENUID=0");
                if (resultpaentmenu.Length > 0)
                {
                    for (int i = 0; i < resultpaentmenu.Length; i++)
                    {
                        objmMenu.Add(new mMenu.mParentMenu()
                        {
                            menuid = Convert.ToString(resultpaentmenu[i]["MENUID"]),
                            parentmenuid = Convert.ToString(resultpaentmenu[i]["PARENTMENUID"]),
                            title = Convert.ToString(resultpaentmenu[i]["TITLE"]),
                            description = Convert.ToString(resultpaentmenu[i]["DESCRIPTION"]),
                            url = Convert.ToString(resultpaentmenu[i]["URL"]),
                            iconimage = Convert.ToString(resultpaentmenu[i]["ICONIMAGE"]),
                            menucode = Convert.ToString(resultpaentmenu[i]["MENUCODE"]),
                            addrecord = Convert.ToString(resultpaentmenu[i]["ADD_RECORD"]),
                            updrecord = Convert.ToString(resultpaentmenu[i]["UPDATE_RECORD"]),
                            delrecord = Convert.ToString(resultpaentmenu[i]["DELETE_RECORD"]),
                            defaultcontrol = Convert.ToString(resultpaentmenu[i]["DEFAULT_CONTROL"]),
                            defaultstatus = Convert.ToString(resultpaentmenu[i]["DEFAULT_STATUS"]),
                            imagepath = Convert.ToString(resultpaentmenu[i]["IMAGEPATH"]),
                            project = Convert.ToString(resultpaentmenu[i]["PROJECT"]),

                            ChildMenu = GetChild(Convert.ToString(resultpaentmenu[i]["MENUID"]), dtmm),
                        });
                    }
                    _Return = "true";
                }
                else
                {
                    _Return = _cc.Message("e", "Record Not Found");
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
                con.Close();

            }
            if (_Return == "true")
            {
                return Ok(objmMenu);
            }
            else
            {
                return Ok(_Return);
            }
            
        }

        [NonAction]
        public List<mChildMenu> GetChild(string meniid, DataTable _dtFull)
        {
            List<mChildMenu> objmChildMenu = new List<mChildMenu>();
            DataRow[] resultssubmenu = _dtFull.Select("parentmenuid=" + meniid);
            for (int sm = 0; sm < resultssubmenu.Length; sm++)
            {
                objmChildMenu.Add(new mChildMenu()
                {
                    menuid = Convert.ToString(resultssubmenu[sm]["MENUID"]),
                    parentmenuid = Convert.ToString(resultssubmenu[sm]["PARENTMENUID"]),
                    title = Convert.ToString(resultssubmenu[sm]["TITLE"]),
                    description = Convert.ToString(resultssubmenu[sm]["DESCRIPTION"]),
                    url = Convert.ToString(resultssubmenu[sm]["URL"]),
                    iconimage = Convert.ToString(resultssubmenu[sm]["ICONIMAGE"]),
                    menucode = Convert.ToString(resultssubmenu[sm]["MENUCODE"]),
                    addrecord = Convert.ToString(resultssubmenu[sm]["ADD_RECORD"]),
                    updrecord = Convert.ToString(resultssubmenu[sm]["UPDATE_RECORD"]),
                    delrecord = Convert.ToString(resultssubmenu[sm]["DELETE_RECORD"]),
                    defaultcontrol = Convert.ToString(resultssubmenu[sm]["DEFAULT_CONTROL"]),
                    defaultstatus = Convert.ToString(resultssubmenu[sm]["DEFAULT_STATUS"]),
                    imagepath = Convert.ToString(resultssubmenu[sm]["IMAGEPATH"]),
                    project = Convert.ToString(resultssubmenu[sm]["PROJECT"]),
                });
            }
            return objmChildMenu;
        }


   
        [HttpPost]
        [Route("GetUserMenu")]
        public IActionResult GetUserMenu(pMenu.pUserMenulistt _ps)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mMenu.mUserMenulistt> objuml = new List<mMenu.mUserMenulistt>();
            List<mMenu.mUserMenuRightss> objum = new List<mMenu.mUserMenuRightss>();
            List<mMenu.mUserMlists> obju = new List<mMenu.mUserMlists>();
      

            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType ", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.search);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.id);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.isactive);

                DataSet dsUser = new DataSet();
                dsUser = oDbUtil.Execute_StoreProc_DataSet("UserMenuRights_Get", _dal.GetConnectionString(_ps.tokan));
                if (dsUser != null)
                {
                    if (dsUser.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsUser.Tables[0].Rows.Count; i++)
                        {
                            switch (_ps.querytype)
                            {
                                case "BC8s4q1":
                                case "IINTsx3":

                                    objum.Add(new mMenu.mUserMenuRightss()
                                    {
                                        menuid = Convert.ToString(dsUser.Tables[0].Rows[i]["MENUID"]),
                                        title = Convert.ToString(dsUser.Tables[0].Rows[i]["TITLE"]),
                                        prmenuid = Convert.ToString(dsUser.Tables[0].Rows[i]["PARENTMENUID"]),
                                        desp = Convert.ToString(dsUser.Tables[0].Rows[i]["DESCRIPTION"]),
                                        url = Convert.ToString(dsUser.Tables[0].Rows[i]["URL"]),
                                        isactive = Convert.ToString(dsUser.Tables[0].Rows[i]["ISACTIVE"]),
                                        menuorder = Convert.ToString(dsUser.Tables[0].Rows[i]["MENUORDER"]),
                                        terms = Convert.ToString(dsUser.Tables[0].Rows[i]["TERMS"]),
                                        defstatus = Convert.ToString(dsUser.Tables[0].Rows[i]["DEFAULT_STATUS"]),
                                        menucode = Convert.ToString(dsUser.Tables[0].Rows[i]["MENUCODE"]),
                                        iscomreq = Convert.ToString(dsUser.Tables[0].Rows[i]["ISCOMMREQ"]),
                                        project = Convert.ToString(dsUser.Tables[0].Rows[i]["PROJECT"]),
                                        iconimg = Convert.ToString(dsUser.Tables[0].Rows[i]["ICONIMAGE"]),
                                        imgpath = Convert.ToString(dsUser.Tables[0].Rows[i]["IMAGEPATH"]),
                                        defcont = Convert.ToString(dsUser.Tables[0].Rows[i]["DEFAULT_CONTROL"]),



                                    });

                                    break;
                                case "2":

                                    objuml.Add(new mMenu.mUserMenulistt()
                                        {
                                            menuid = Convert.ToString(dsUser.Tables[0].Rows[i]["MENUID"]),
                                            prmenuid = Convert.ToString(dsUser.Tables[0].Rows[i]["PARENTMENUID"]),
                                            title = Convert.ToString(dsUser.Tables[0].Rows[i]["TITLE"]),
                                            desp = Convert.ToString(dsUser.Tables[0].Rows[i]["DESCRIPTION"]),
                                            url = Convert.ToString(dsUser.Tables[0].Rows[i]["URL"]),
                                            iconimg = Convert.ToString(dsUser.Tables[0].Rows[i]["ICONIMAGE"]),
                                            menucode = Convert.ToString(dsUser.Tables[0].Rows[i]["MENUCODE"]),
                                            defcont = Convert.ToString(dsUser.Tables[0].Rows[i]["DEFAULT_CONTROL"]),
                                            defstatus = Convert.ToString(dsUser.Tables[0].Rows[i]["DEFAULT_STATUS"]),
                                            imgpath = Convert.ToString(dsUser.Tables[0].Rows[i]["IMAGEPATH"]),
                                            project = Convert.ToString(dsUser.Tables[0].Rows[i]["PROJECT"]),

                                        });
                                    

                                    break;

                                case "baQzvv4":

                                    obju.Add(new mMenu.mUserMlists()
                                    {
                                        umid = Convert.ToString(dsUser.Tables[0].Rows[i]["UMID"]),
                                        userid = Convert.ToString(dsUser.Tables[0].Rows[i]["USERID"]),
                                        menuid = Convert.ToString(dsUser.Tables[0].Rows[i]["MENUID"]),
                                        addrecord = Convert.ToString(dsUser.Tables[0].Rows[i]["ADD_RECORD"]),
                                        updaterecord = Convert.ToString(dsUser.Tables[0].Rows[i]["UPDATE_RECORD"]),
                                        deleterecord = Convert.ToString(dsUser.Tables[0].Rows[i]["DELETE_RECORD"]),
                                        favourite = Convert.ToString(dsUser.Tables[0].Rows[i]["OTHERS"]),
                                        username = Convert.ToString(dsUser.Tables[0].Rows[i]["USERNAME"]),
                                        menu = Convert.ToString(dsUser.Tables[0].Rows[i]["MENU"]),
                                        // usermenuid = Convert.ToString(dsUser.Tables[0].Rows[i]["USERMENUID"]),
                                        // isactive = Convert.ToString(dsUser.Tables[0].Rows[i]["ISACTIVE"]),
                                        moduleid = Convert.ToString(dsUser.Tables[0].Rows[i]["MODULEID"]),
                                        module = Convert.ToString(dsUser.Tables[0].Rows[i]["MODULE"]),

                                    });

                                    break;

                            }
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
                switch (_ps.querytype)
                {
                    case "BC8s4q1":
                    case "IINTsx3":
                        response = new
                        {
                            Success = true,
                            Responsedata = objum,
                        };
                        break;
                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objuml,
                        };
                        break;
                    case "baQzvv4":
                        response = new
                        {
                            Success = true,
                            Responsedata = obju,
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
        [Route("GetUserMenuGrid")]
        public IActionResult GetUserMenuGrid(pMenu.pUserMenulistt _ps)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
        
            List<mMenu.mUsermenugrid> objmenugrid = new List<mMenu.mUsermenugrid>();

            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType ", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.search);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.id);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.isactive);

                DataSet dsUser = new DataSet();
                dsUser = oDbUtil.Execute_StoreProc_DataSet("UserMenuRights_Get", _dal.GetConnectionString(_ps.tokan));
                if (dsUser != null)
                {
                    if (dsUser.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsUser.Tables[0].Rows.Count; i++)
                        {
                            switch (_ps.querytype)
                            {
                               
                                case "R4IBFa5":

                                    objmenugrid.Add(new mMenu.mUsermenugrid()
                                    {

                                        menufielid = Convert.ToString(dsUser.Tables[0].Rows[i]["MENU_FIELD_GID"]),
                                        menuid = Convert.ToString(dsUser.Tables[0].Rows[i]["MENUID"]),
                                        columnname = Convert.ToString(dsUser.Tables[0].Rows[i]["COLOUMN_NAME"]),
                                        modelname = Convert.ToString(dsUser.Tables[0].Rows[i]["MODEL_NAME"]),
                                        displayname = Convert.ToString(dsUser.Tables[0].Rows[i]["DISPLAY_NAME"]),
                                        isactive = Convert.ToString(dsUser.Tables[0].Rows[i]["ISACTIVE"]),
                                        colorder = Convert.ToString(dsUser.Tables[0].Rows[i]["COL_ORDER"]),
                                        colwidth = Convert.ToString(dsUser.Tables[0].Rows[i]["WIDTH"]),
                                        dispcol = Convert.ToString(dsUser.Tables[0].Rows[i]["DISPLAYCOL"]),
                                        colalign = Convert.ToString(dsUser.Tables[0].Rows[i]["COL_ALIGEMENT"]),
                                        col1 = Convert.ToString(dsUser.Tables[0].Rows[i]["COL_1"]),
                                        col2 = Convert.ToString(dsUser.Tables[0].Rows[i]["COL_2"]),
                                        col3 = Convert.ToString(dsUser.Tables[0].Rows[i]["COL_3"]),
                                        col4 = Convert.ToString(dsUser.Tables[0].Rows[i]["COL_4"]),
                                        id = Convert.ToString(dsUser.Tables[0].Rows[i]["ID"]),
                                        headerid = Convert.ToString(dsUser.Tables[0].Rows[i]["HEADERID"]),
                                        displaytype = Convert.ToString(dsUser.Tables[0].Rows[i]["DISPLAYTYPE"]),

                                    });

                                    break;
                            }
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
                switch (_ps.querytype)
                {
                   
                    case "R4IBFa5":
                        response = new
                        {
                            Success = true,
                            Responsedata = objmenugrid,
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
        [Route("GetUserMenuSave")]
        public async Task<IActionResult> GetUserMenuSave()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
          
            try
            {
               
                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string _menuid = Convert.ToString(formCollection["menuid"]);
                string _moduleid = Convert.ToString(formCollection["moduleid"]);
                string _userid = Convert.ToString(formCollection["userid"]);
                string _favourite = Convert.ToString(formCollection["favourite"]);
                string _save = Convert.ToString(formCollection["save"]);
                string _update = Convert.ToString(formCollection["update"]);
                string _delete = Convert.ToString(formCollection["delete"]);
                

                        String Insert = "INSERT INTO USER_MENU(USERID, MENUID, ADD_RECORD, UPDATE_RECORD, DELETE_RECORD) Values (" +
                                 Convert.ToInt32(_userid) + "," +
                                Convert.ToInt32(_menuid) + "," +
                                "'" + Convert.ToString(_save) + "'" + ", " +
                                "'" + Convert.ToString(_update) + "'" + ", " +
                                   "'" + Convert.ToString(_delete) + "')";

                        if (_clib.ExecuteSQL(Insert) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "User Save Successfully");

                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Error in Record Saving");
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
        [Route("GetUserMenuUpdate")]
        public async Task<IActionResult> GetUserMenuUpdate()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string usermenuid = "";
           
            try
            {
          
                string _menuid = Convert.ToString(formCollection["menuid"]);
                string _moduleid = Convert.ToString(formCollection["moduleid"]);
                string _userid = Convert.ToString(formCollection["userid"]);
                string _favourite = Convert.ToString(formCollection["favourite"]);
                string _save = Convert.ToString(formCollection["save"]);
                string _update = Convert.ToString(formCollection["update"]);
                string _delete = Convert.ToString(formCollection["delete"]);
                string _umid = Convert.ToString(formCollection["umid"]);



                    string Upadte = " Update USER_MENU Set " +
                                " ADD_RECORD=" + "'" + Convert.ToString(_save) + "'" + ", " +
                                 "UPDATE_RECORD =" + "'" + Convert.ToString(_update) + "'" + ", " +
                               "DELETE_RECORD=" + "'" + Convert.ToString(_delete) + "'" +
                                    " WHERE UMID  =" + Convert.ToInt32(_umid);

                    if (_clib.ExecuteSQL(Upadte) == true)
                    {
                        saveflag = "T";
                        _Return = _cc.Message("s", "User Menu updated successfully");
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Error in Record Saving");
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
        [Route("DeletDuplicate")]
        public IActionResult DeletDuplicate(pMenu.deleterow _ps)
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_ps.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_ps.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {
                _clib.Connect();
                _clib.Begin();
                string deleteRec = "DELETE FROM  USER_MENU WHERE UMID = " + Convert.ToInt32(_ps.umid);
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
                _cd.Dispose();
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

