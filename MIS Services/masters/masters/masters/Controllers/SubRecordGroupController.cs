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

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class SubRecordGroupController : Controller
    {

        [HttpPost]
        [Route("SubRecordGroupSave")]
        public IActionResult SubRecordGroupSave(Param.pSubRecordGroup _pls)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pls.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pls.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            string AddInsGrpRecID = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                string _checkdata = _pls.record_name;
                string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, RECORD_NAME)",
                 "S_ADDINSGRP_RECORD", _checkdata);
                switch (_checkd)
               
                {
                    case "NF":
                        {
                            DataSet ds = new DataSet();
                            ds = _clib.ExecuteProcedures("SeqVal", "S_ADDINSGRP_RECORD_SEQ");
                            AddInsGrpRecID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            if (ds != null && ds.Tables[0].Rows.Count > 0)
                            {
                                AddInsGrpRecID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                AddInsGrpRecID = "";
                            }
                            if (AddInsGrpRecID != "")
                            {
                                String InsertSubRecordGroup = "Insert Into S_ADDINSGRP_RECORD (S_ADDINSGRP_RECID," +
                        "RECORD_NAME,ADDINS_GROUPID,ACTIVERECORD,OTHERREMARK,SERIES)" +
                        "Values (" + Convert.ToInt32(AddInsGrpRecID) + "," +
                        "'" + Convert.ToString(_pls.record_name) + "'" + ", " +
                              Convert.ToInt32(_pls.groupid) + ", " +
                              Convert.ToInt32(_pls.active) + ", " +
                         "'" + Convert.ToString(_pls.otherremark) + "'" + ", " +
                               Convert.ToInt32(_pls.series) + ")";
                                if (_clib.ExecuteTSQL(InsertSubRecordGroup) == true)
                                {
                                    saveflag = "T";
                                    _Return = _cc.Message("s", "Record Saved Successfully");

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
        [Route("SubRecordGroupUpdate")]
        public IActionResult SubRecordGroupUpdate(Param.pSubRecordGroupUpdate _pls)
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
            
                            string UpdateRecord = "Update S_ADDINSGRP_RECORD Set " +
                          "RECORD_NAME =" + "'" + Convert.ToString(_pls.record_name) + "'" + "," +
                      "ADDINS_GROUPID =" + Convert.ToInt32(_pls.groupid) + "," +
                       /*"ACTIVERECORD =" + Convert.ToInt32(active) + "," +*/
                       "OTHERREMARK =" + "'" + Convert.ToString(_pls.otherremark) + "'" + ", " +
                       "SERIES = " + Convert.ToInt32(_pls.series) +
                       " WHERE S_ADDINSGRP_RECID =" + Convert.ToInt32(_pls.recid);

                            if (_clib.ExecuteTSQL(UpdateRecord) == true)
                            {
                                saveflag = "T";
                                _Return = _cc.Message("s", "Record Update Successfully");

                            }
                            else
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "Error in Record Updating");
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




    }
}
