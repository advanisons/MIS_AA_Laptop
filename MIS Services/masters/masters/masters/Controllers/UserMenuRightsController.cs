using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using checkduplicate;
using clib;
using globalservices;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserMenuRightsController : Controller
    {

        [HttpPost]
        [Route("GetUserMenuListSave")]
        //public async Task<IActionResult> GetUserMenuListSave()
        //{
        public IActionResult GetUserMenuListSave(Param.pUserModuleMappingSave _prums)
        {
            Helper.Dal _dal = new Helper.Dal();
            //var formCollection = await Request.ReadFormAsync();
            //string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_prums.tokan));

            _clib = new Clib(_dal.GetConnectionString(_prums.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_prums.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "", saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                string[] _getmenuid = _prums.menuid.Split(",");

                for (int i = 0; i < _getmenuid.Length; i++)
                {
                    //_clib = new Clib(_dal.GetConnectionString(_tokan));

                    //string _menuid = Convert.ToString(formCollection["menuid"]);
                    //string _moduleid = Convert.ToString(formCollection["moduleid"]);
                    //string _userid = Convert.ToString(formCollection["userid"]);
                    //string _favourite = Convert.ToString(formCollection["favourite"]);
                    //string _save = Convert.ToString(formCollection["save"]);
                    //string _update = Convert.ToString(formCollection["update"]);
                    //string _delete = Convert.ToString(formCollection["delete"]);
                    //string _umid = Convert.ToString(formCollection["umid"]);



                    String Insert = "INSERT INTO USER_MENU(USERID, MENUID, ADD_RECORD, UPDATE_RECORD, DELETE_RECORD) Values (" +
                                 //Convert.ToInt32(usermenuid) + "," +

                                 Convert.ToInt32(_prums.userid) + "," +
                                Convert.ToInt32(_getmenuid[i]) + "," +

                    //"'" + Convert.ToString(_prums.save) + "'" + ", " +
                    //"'" + Convert.ToString(_prums.update) + "'" + ", " +
                    //   "'" + Convert.ToString(_prums.delete) + "')";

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
        [Route("UserMenuRightsListUpdate")]
        public async Task<IActionResult> UserMenuRightsListUpdate()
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


            try
            {
                _clib = new Clib(_dal.GetConnectionString(_tokan));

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
        public IActionResult DeletDuplicate(Param.pDeleterow _ps)
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_ps.tokan));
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
        [Route("UserMenuUpdate")]
        public IActionResult UserMenuUpdate(Param.pAddUpDel _pua)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pua.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pua.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {



                string updStatus = " UPDATE " + _pua.tablename + " SET "
                    + _pua.fieldname + "=" + "'" + Convert.ToString(_pua.fieldvalue1) + "'" + "," +
                      _pua.fieldname2 + "=" + "'" + Convert.ToString(_pua.fieldvalue2) + "'" + "," +
                      _pua.fieldname3 + "=" + "'" + Convert.ToString(_pua.fieldvalue3) + "'" +
                     " WHERE " +
                     _pua.wherename + "=" + Convert.ToInt64(_pua.wherevalue);
                if (_clib.ExecuteTSQL(updStatus) == true)
                {
                    saveflag = "T";
                    _clib.Commit();
                    _Return = _cc.Message("s", "Record Update Successfully.");
                }
                else
                {
                    saveflag = "F";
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


    }
}

