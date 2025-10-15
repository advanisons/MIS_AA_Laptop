using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using clib;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using checkduplicate;
using dataclass;
using Microsoft.VisualBasic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace applications.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : Controller
    {

        [HttpPost]
        [Route("RoleSave")]
        public IActionResult RoleSave(Param.pRoleSave _pls)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pls.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pls.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            string roleID = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                string _checkdata = _pls.rolename;
                string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ROLENAME)",
                 "ROLE", _checkdata);
                switch (_checkd)
                {
                    case "NF":
                        {
                            DataSet dsrecordID = new DataSet();
                            dsrecordID = _clib.ExecuteProcedures("SeqVal", "Role_ID_SEQ");
                            roleID = Convert.ToString(dsrecordID.Tables[0].Rows[0][0]);
                            if (dsrecordID != null && dsrecordID.Tables[0].Rows.Count > 0)
                            {
                                roleID = Convert.ToString(dsrecordID.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                roleID = "";
                            }
                            if (roleID != "")
                            {
                                String Insertrole = "Insert Into ROLE (ROLEID," +
                            "ROLENAME,ROLEDESCRIPTION)" +
                            "Values (" + Convert.ToInt32(roleID) + "," +
                            "'" + Convert.ToString(_pls.rolename) + "'" + ", " +
                             "'" + Convert.ToString(_pls.roledescription) + "'" + ")";
                                if (_clib.ExecuteTSQL(Insertrole) == true)
                                {
                                    saveflag = "T";
                                    _Return = _cc.Message("s", "Role Saved Successfully");

                                }
                                else
                                {
                                    saveflag = "F";
                                    _Return = _cc.Message("e", "Error in Role Saving");
                                }
                            }
                            else
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "Sequence Not Found");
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
        [Route("RoleUpdate")]
        public IActionResult RoleUpadte(Param.pRoleUpadte _pls)
                {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pls.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pls.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                string _checkdata = _pls.rolename;
                string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ROLENAME)",
                 "ROLE", _checkdata);
                switch (_checkd)
                {
                    case "NF":
                        {

                            string UpdateRecord = "Update ROLE Set " +
                            "ROLENAME =" + "'" + Convert.ToString(_pls.rolename) + "'" + "," +
                             "ROLEDESCRIPTION =" + "'" + Convert.ToString(_pls.roledescription) + "'" +
                              " WHERE ROLEID =" + Convert.ToInt32(_pls.roleid);

                            if (_clib.ExecuteTSQL(UpdateRecord) == true)
                            {
                                saveflag = "T";
                                _Return = _cc.Message("s", "Role Update Successfully");

                            }
                            else
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "Error in Role Updating");
                            }
                           
                        }
                        break;
                    case "F":
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Record Can Not Edit As Already In System.");
                        }
                        break;
                    case "E":
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Exception");

                        }
                        break;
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
        [Route("GetRole")]
        public IActionResult GetRole(Param.pGetRole _grd)
        {
            String saveflag = "F", _Return = "F";
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mRole> objrole = new List<Model.mRole>();
            List<Model.mRoledtl> objroledtl = new List<Model.mRoledtl>();
            List<Model.mRoledtl> objroledtlsave = new List<Model.mRoledtl>();
            List<Model.mUsrrolerights> objusrrolerights = new List<Model.mUsrrolerights>();


            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In,int.MaxValue, _grd.search);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, _grd.id);
                oDbUtil.AddParameters("@ID1", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, _grd.id1);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, _grd.id2);

                DataSet dsRole = new DataSet();
                dsRole = oDbUtil.Execute_StoreProc_DataSet("Role_Get", _dal.GetConnectionString(_grd.tokan));
                if (dsRole != null)
                {
                    if (dsRole.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsRole.Tables[0].Rows.Count; i++)
                        {
                            switch (_grd.querytype)
                            {
                                case "1":
                                    objrole.Add(new Model.mRole()
                                    {
                                        roleid = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLEID"]),
                                        rolename = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLENAME"]),
                                        roledescription = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLEDESCRIPTION"]),
                                        isactive = Convert.ToString(dsRole.Tables[0].Rows[i]["ISACTIVE"]),

                                    });
                                    break;

                                case "2":
                                    objroledtl.Add(new Model.mRoledtl()
                                    {
                                        roledtlid = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLE_DTLID"]),
                                        roleid = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLEID"]),
                                        menuid = Convert.ToString(dsRole.Tables[0].Rows[i]["MENUID"]),
                                        addrecord = Convert.ToString(dsRole.Tables[0].Rows[i]["ADD_RECORD"]),
                                        moduleid = Convert.ToString(dsRole.Tables[0].Rows[i]["MODULEID"]),
                                        updaterecord = Convert.ToString(dsRole.Tables[0].Rows[i]["UPDATE_RECORD"]),
                                        deleterecord = Convert.ToString(dsRole.Tables[0].Rows[i]["DELETE_RECORD"]),
                                        rolename = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLENAME"]),
                                        others = Convert.ToString(dsRole.Tables[0].Rows[i]["OTHERS"]),
                                        module = Convert.ToString(dsRole.Tables[0].Rows[i]["MODULE"]),
                                        menu = Convert.ToString(dsRole.Tables[0].Rows[i]["MENU"]),


                                    });
                                    break;
                                case "3":

                                    objroledtlsave.Add(new Model.mRoledtl()
                                    {
                                        roledtlid = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLE_DTLID"]),
                                        roleid = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLEID"]),
                                        //menuid = Convert.ToString(dsRole.Tables[0].Rows[i]["MENUID"]),
                                        addrecord = Convert.ToString(dsRole.Tables[0].Rows[i]["ADD_RECORD"]),
                                        moduleid = Convert.ToString(dsRole.Tables[0].Rows[i]["MODULEID"]),
                                        updaterecord = Convert.ToString(dsRole.Tables[0].Rows[i]["UPDATE_RECORD"]),
                                        deleterecord = Convert.ToString(dsRole.Tables[0].Rows[i]["DELETE_RECORD"]),
                                        rolename = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLENAME"]),
                                        others = Convert.ToString(dsRole.Tables[0].Rows[i]["OTHERS"]),
                                        module = Convert.ToString(dsRole.Tables[0].Rows[i]["MODULE"]),
                                        // menu = Convert.ToString(dsRole.Tables[0].Rows[i]["MENU"]),


                                    });
                                    break;
                                case "5":

                                    objusrrolerights.Add(new Model.mUsrrolerights()
                                    {
                                        umid = Convert.ToString(dsRole.Tables[0].Rows[i]["UMID"]),
                                        userid = Convert.ToString(dsRole.Tables[0].Rows[i]["USERID"]),
                                        username = Convert.ToString(dsRole.Tables[0].Rows[i]["USERNAME"]),
                                        title = Convert.ToString(dsRole.Tables[0].Rows[i]["TITLE"]),
                                        addrecord = Convert.ToString(dsRole.Tables[0].Rows[i]["ADD_RECORD"]),
                                        deleterecord = Convert.ToString(dsRole.Tables[0].Rows[i]["DELETE_RECORD"]),
                                        updaterecord = Convert.ToString(dsRole.Tables[0].Rows[i]["UPDATE_RECORD"]),
                                        reoleid = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLEID"]),
                                        rolename = Convert.ToString(dsRole.Tables[0].Rows[i]["ROLENAME"]),


                                    });
                                    break;
                            }
                        }

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("i", "Grade Not Fount");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("i", "Grade Not Fount");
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
                switch (_grd.querytype)
                {
                    case "1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objrole,
                        };
                        break;

                    case "2":

                        response = new
                        {
                            Success = true,
                            Responsedata = objroledtl,
                        };
                        break;
                    case "3":
                        response = new
                        {
                            Success = true,
                            Responsedata = objroledtlsave,
                        };
                        break;
                    case "5":
                        response = new
                        {
                            Success = true,
                            Responsedata = objusrrolerights,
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
        [Route("DeleteRole")]
        public IActionResult DeleteRole(Param.pRoleDelete _pd)
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pd.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pd.tokan));

            string _checkdata = _pd.roleid;
            string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ROLEID)",
             "USER_MENU", _checkdata);
          

            _clib.Connect();
            _clib.Begin();
            try
            {
                if (_checkd == "NF")
                {
                    string deleteRec = "DELETE FROM  ROLE WHERE ROLEID = " + Convert.ToInt32(_pd.roleid);
                    if (_clib.ExecuteTSQL(deleteRec) == true)
                    {
                        SuccessFlag = "T";
                        _Return = _cc.Message("s", "Role Deleted Succesfully.");

                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = _cc.Message("e", "Error In Deleting Role.");
                    }
                    if (SuccessFlag == "T")
                    {
                        _clib.Commit();
                        SuccessFlag = "T";
                        _Return = _cc.Message("s", "Role Deleted Succesfully.");
                    }
                    else
                    {
                        _clib.RollBack();
                    }
                }
                else
                {
                    _Return = _cc.Message("i", "Can Not Delete as Role is already in used.");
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





        [HttpPost]
        [Route("RoleModuleMappingSave")]
        public IActionResult RoleModuleMappingSave(Param.pRoleModuleMappingSave _prums)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_prums.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_prums.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            string roledtlid = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                string[] _getmenuid = _prums.menuid.Split(",");

                for(int i=0;i< _getmenuid.Length;i++)
                {
                    string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ROLEID)+" + "'#'" + "+CONVERT(VARCHAR, MENUID)",
                    "ROLE_DTL", _prums.roleid + "#" + _getmenuid[i]);
                    switch (_checkd)
                    {
                        case "NF":
                            {
                                DataSet ds = new DataSet();
                                ds = _clib.ExecuteProcedures("SeqVal", "ROLEDTL_ID_SEQ");//-----------------------------
                                roledtlid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                                if (ds != null)
                                {
                                    roledtlid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                                }
                                else
                                {
                                    roledtlid = "";
                                }
                                if (roledtlid != "")
                                {
                                    String Insert = "INSERT INTO ROLE_DTL(ROLE_DTLID, ROLEID, MENUID, ADD_RECORD, UPDATE_RECORD,DELETE_RECORD) Values (" +
                                            Convert.ToInt32(roledtlid) + "," +
                                                Convert.ToInt32(_prums.roleid) + ", " +
                                            Convert.ToInt32(_getmenuid[i]) + "," +
                                            "'" + Convert.ToString("Y") + "'" + ", " +
                                            "'" + Convert.ToString("N") + "'" + ", " +
                                               "'" + Convert.ToString("N") + "')";

                                    if (_clib.ExecuteTSQL(Insert) == true)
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
                                else
                                {
                                    saveflag = "F";
                                    _Return = _cc.Message("e", "Sequence Not Found");
                                }
                            }
                            break;
                      
                        case "E":
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "Exception");

                            }
                            break;
                        case "F":
                            {
                                saveflag = "T";
                                _Return = _cc.Message("s", "Successfully Save");

                            }
                            break;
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
        [Route("RoleModuleMappingUpdate")]
        public IActionResult RoleModuleMappingUpdate(Param.pRoleModuleMappingUpdate _prums)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_prums.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_prums.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            string roledtlid = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                //string _checkdata = _pls.rolename;
                //string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ROLENAME)",
                // "ROLE", _checkdata);
                //switch (_checkd)
                //{
                //    case "NF":
                //        {
                string Upadte = " Update USER_MENU Set " +
                             //" USERID=" + Convert.ToInt32(_userid) + "," +
                             //"MENUID=" + Convert.ToInt32(_menuid) + "," +
                             " ADD_RECORD=" + "'" + Convert.ToString(_prums.save) + "'" + ", " +
                              "UPDATE_RECORD =" + "'" + Convert.ToString(_prums.update) + "'" + ", " +
                            "DELETE_RECORD=" + "'" + Convert.ToString(_prums.delete) + "'" +
                                 //"FAVOURITES="+ "'" + Convert.ToString(_favourite) + "'" +
                                 " WHERE UMID  =" + Convert.ToInt32(_prums.umid);

                if (_clib.ExecuteSQL(Upadte) == true)
                    {
                        saveflag = "T";
                        _Return = _cc.Message("s", "User Save Successfully");

                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Error in Record Saving");
                    }
                
                //    }
                //    break;
                //case "F":
                //    {
                //        saveflag = "F";
                //        _Return = _cc.Message("i", "Already Exist.");
                //    }
                //    break;
                //case "E":
                //    {
                //        saveflag = "F";
                //        _Return = _cc.Message("e", "Exception");

                //    }
                //    break;
                //}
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
        [Route("UserRoleMappingSave")]
        public IActionResult UserRoleMappingSave(Param.pUserRoleMappingSave _pmlrs)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pmlrs.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pmlrs.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            string usermenuid = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                //string _checkdata = _pls.rolename;
                //string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ROLENAME)",
                // "ROLE", _checkdata);
                //switch (_checkd)
                //{
                //    case "NF":
                //        {

                            DataSet ds = new DataSet();
                            ds = _clib.ExecuteProcedures("SeqVal", "USER_MENU_SEQ");//-----------------------------
                            usermenuid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            if (ds != null)
                            {
                                usermenuid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                usermenuid = "";
                            }
                            if (usermenuid != "")
                            {
                                String Insert = "INSERT INTO USER_MENU(UMID, USERID, MENUID, ADD_RECORD, UPDATE_RECORD,ROLEID, DELETE_RECORD) Values (" +
                                        Convert.ToInt32(usermenuid) + "," +

                                         Convert.ToInt32(_pmlrs.userid) + "," +
                                        Convert.ToInt32(_pmlrs.menuid) + "," +
                                        "'" + Convert.ToString(_pmlrs.save) + "'" + ", " +
                                        "'" + Convert.ToString(_pmlrs.update) + "'" + ", " +
                                          Convert.ToInt32(_pmlrs.roleid) + ", " +
                                           "'" + Convert.ToString(_pmlrs.delete) + "')";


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
                            else
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "Sequence Not Found");
                            }



                    //    }
                    //    break;
                    //case "F":
                    //    {
                    //        saveflag = "F";
                    //        _Return = _cc.Message("i", "Already Exist.");
                    //    }
                    //    break;
                    //case "E":
                    //    {
                    //        saveflag = "F";
                    //        _Return = _cc.Message("e", "Exception");

                    //    }
                    //    break;
                //}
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


        //---------------------------------User Role Rights ----------------------------------
        [HttpPost]
        [Route("Userrolerightsave")]
        public IActionResult Userrolerightsave(Param.pRolerightSave _pl)
        {
            string _Return = "F";
            string saveflag = "F";
            string scomid;
            string umid = "";
            string SuccessFlag = "F";
            string checkrecord = "N";

            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pl.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pl.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            _clib = new Clib(_dal.GetConnectionString(_pl.tokan));
            _cc = new CommanClass();

            _clib.Connect();
            _clib.Begin();
            try
            {



                string _checkdata = _pl.userid;
                string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, USERID)",
                    "USER_MENU", _checkdata);
                if (_checkd == "NF")
                {
                    checkrecord = "Y";
                }
                else
                {
                    checkrecord = "N";

                }

                if (checkrecord == "Y")
                {

                    DataClass oDbUtil = new DataClass();
                    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "3");
                    oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, "");
                    oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, _pl.roleid);
                    oDbUtil.AddParameters("@ID1", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, "");
                    oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, "");
                    DataSet ds = new DataSet();
                    ds = oDbUtil.Execute_StoreProc_DataSet("Role_Get", _dal.GetConnectionString(_pl.tokan));

                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
                            {

                                //string _menuid = Convert.ToString(ds.Tables[0].Rows[k]["MENUID"]);
                                string _moduleid = Convert.ToString(ds.Tables[0].Rows[k]["MODULEID"]);
                                string _addrecord = Convert.ToString(ds.Tables[0].Rows[k]["ADD_RECORD"]);
                                string _updaterecord = Convert.ToString(ds.Tables[0].Rows[k]["UPDATE_RECORD"]);
                                string _deleterecord = Convert.ToString(ds.Tables[0].Rows[k]["DELETE_RECORD"]);
                                string _rolename = Convert.ToString(ds.Tables[0].Rows[k]["ROLENAME"]);




                                /*
                                                                    DataSet dss = new DataSet();
                                                                    dss = _clib.ExecuteProcedures("SeqVal", "USER_MENU_SEQ");//-----------------------------
                                                                    umid = Convert.ToString(dss.Tables[0].Rows[0][0]);
                                                                    if (ds != null)
                                                                    {
                                                                        umid = Convert.ToString(dss.Tables[0].Rows[0][0]);
                                                                    }
                                                                    else
                                                                    {
                                                                        umid = "";
                                                                    }
                                                                    if (umid != "")     
                                                                    {
                                //UMID
                                 */
                                String Insert = "INSERT INTO USER_MENU(USERID, MENUID, ADD_RECORD, UPDATE_RECORD,ROLEID,DELETE_RECORD) Values (" +
                                                    /* Convert.ToInt32(umid) + "," +*/
                                                    Convert.ToInt32(_pl.userid) + ", " +
                                                Convert.ToInt32(_moduleid) + "," +
                                                "'" + Convert.ToString(_addrecord) + "'" + ", " +
                                                "'" + Convert.ToString(_updaterecord) + "'" + ", " +
                                                     Convert.ToInt32(_pl.roleid) + "," +
                                                   "'" + Convert.ToString(_deleterecord) + "')";
                                if (_clib.ExecuteTSQL(Insert) == true)
                                {
                                    saveflag = "T";
                                    _Return = _cc.Message("s", "User Save Successfully");

                                }
                                else
                                {
                                    saveflag = "F";
                                    _Return = _cc.Message("e", "Error in Record Saving");
                                    break;
                                }
                                /*}
                                else
                                {
                                    saveflag = "F";
                                    _Return = _cc.Message("e", "Sequence Not Found");
                                    break;
                                }*/

                            }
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
                        _Return = _cc.Message("e", "Error in Record Saving");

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
                    _Return = _cc.Message("e", "User Can not be assigned");
                }
            }

            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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

        //------------------------------------------------------------------------------------



    }
}

