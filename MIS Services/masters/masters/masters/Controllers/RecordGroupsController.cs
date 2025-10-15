using checkduplicate;
using clib;
using dataclass;
using globalservices;
using masters.Param;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Text.RegularExpressions;
using dataclass;

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecordGroupsController : Controller
    {

        [HttpPost]
        [Route("AddsinRecordGroup")]
        public IActionResult AddsinRecordGroup(Param.pRecordGroup _grd)
        {
            String saveflag = "F", _Return = "F";
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mRecordGroup> objrecordgroup = new List<Model.mRecordGroup>();
            List<Model.mRecordGroupParent> objrecordgroupparent = new List<Model.mRecordGroupParent>();
            List<Model.mSubRecordGroup> objsubrecordgroup = new List<Model.mSubRecordGroup>();

            try
            {
                DataClass oDbUtil = new DataClass();

                if (_grd.querytype.Length == 7)
                {
                    oDbUtil = new DataClass();
                    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 7, _grd.querytype);
                    oDbUtil.AddParameters("@Active", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _grd.isactive);
                    oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _grd.id);
                    oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _grd.search);
                    oDbUtil.AddParameters("@Search2", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _grd.search2);

                    DataSet dsCapType = new DataSet();
                    dsCapType = oDbUtil.Execute_StoreProc_DataSet("RecordsGroup_Get", _dal.GetConnectionString(_grd.tokan));
                    if (dsCapType != null)
                    {
                        if (dsCapType.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsCapType.Tables[0].Rows.Count; i++)
                            {
                                switch (_grd.querytype)
                                {
                                    case "yzTZvB1":
                                        objrecordgroup.Add(new Model.mRecordGroup()
                                        {
                                            groupid = Convert.ToString(dsCapType.Tables[0].Rows[i]["ADDINS_GROUPID"]),
                                            groupname = Convert.ToString(dsCapType.Tables[0].Rows[i]["ADDINS_NAME"]),
                                            childid = Convert.ToString(dsCapType.Tables[0].Rows[i]["S_ADDINSGRP_RECID"]),
                                            childname = Convert.ToString(dsCapType.Tables[0].Rows[i]["RECORD_NAME"]),
                                            isactive = Convert.ToString(dsCapType.Tables[0].Rows[i]["ACTIVERECORD"]),
                                            otherremark = Convert.ToString(dsCapType.Tables[0].Rows[i]["OTHERREMARK"]),
                                            series = Convert.ToString(dsCapType.Tables[0].Rows[i]["SERIES"]),
                                            printrecord = Convert.ToString(dsCapType.Tables[0].Rows[i]["PRINT_RECORD"]),

                                        });
                                        break;

                                    case "WxKNcP2":
                                        objrecordgroupparent.Add(new Model.mRecordGroupParent()
                                        {
                                            groupid = Convert.ToString(dsCapType.Tables[0].Rows[i]["ADDINS_GROUPID"]),
                                            groupname = Convert.ToString(dsCapType.Tables[0].Rows[i]["ADDINS_NAME"]),
                                            isactive = Convert.ToString(dsCapType.Tables[0].Rows[i]["ISACTIVE"]),

                                        });
                                        break;

                                    case "iAJIpi3":
                                        objsubrecordgroup.Add(new Model.mSubRecordGroup()
                                        {
                                            addinsgrpid = Convert.ToString(dsCapType.Tables[0].Rows[i]["ADDINS_GROUPID"]),
                                            addinsname = Convert.ToString(dsCapType.Tables[0].Rows[i]["ADDINS_NAME"]),
                                            addinsgrprecid = Convert.ToString(dsCapType.Tables[0].Rows[i]["S_ADDINSGRP_RECID"]),
                                            refer = Convert.ToString(dsCapType.Tables[0].Rows[i]["REFER"]),
                                            recordname = Convert.ToString(dsCapType.Tables[0].Rows[i]["RECORD_NAME"]),
                                            active = Convert.ToString(dsCapType.Tables[0].Rows[i]["ACTIVERECORD"]),
                                            otherremark = Convert.ToString(dsCapType.Tables[0].Rows[i]["OTHERREMARK"]),
                                            series = Convert.ToString(dsCapType.Tables[0].Rows[i]["SERIES"]),
                                            printrecord = Convert.ToString(dsCapType.Tables[0].Rows[i]["PRINT_RECORD"]),

                                        });
                                        break;
                                }
                            }

                            saveflag = "T";
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Record Not Fount");
                        }
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("i", "Record Not Found");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "QueryType Not Found");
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
                    case "yzTZvB1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objrecordgroup,
                        };
                        break;

                    case "WxKNcP2":

                        response = new
                        {
                            Success = true,
                            Responsedata = objrecordgroupparent,
                        };
                        break;

                    case "iAJIpi3":

                        response = new
                        {
                            Success = true,
                            Responsedata = objsubrecordgroup,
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


        [HttpPost("SaveRecordGroups"), DisableRequestSizeLimit]
        public async Task<IActionResult> SaveRecordGroups()
        {

            string _return = "";
            string saveflag = "";
            string AddInsGrpRecID = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();

            try
            {

                //string _recID = Convert.ToString(formCollection["s_addingrp_recID"]);
                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string record_name = Convert.ToString(formCollection["Record_Name"]);
                string groupid = Convert.ToString(formCollection["AddIns_GroupID"]);
                string active = Convert.ToString(formCollection["Active"]);
                string otherremark = Convert.ToString(formCollection["OtherRemark"]);
                string series = Convert.ToString(formCollection["Series"]);
                string _recid = Convert.ToString(formCollection["AddInsGrpRecID"]);

                string[] pushtype = _pushtype.Split("#");
                if (pushtype[0] == "S")
                {
                    string checkrecordname = "N";
                    string _chkdata = groupid + "#" + record_name;
                    string _check = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ADDINS_GROUPID)+" + "'#'" + "+CONVERT(VARCHAR, RECORD_NAME)",
                        "S_ADDINSGRP_RECORD", _chkdata);

                    if (_check == "NF")
                    {
                        checkrecordname = "Y";
                    }
                    else
                    {
                        checkrecordname = "N";
                    }
                    if (checkrecordname == "Y")
                    {

                        DataSet ds = new DataSet();
                        ds = _clib.ExecuteProcedures("SeqVal", "S_ADDINSGRP_RECORD_SEQ");
                        if (ds != null)
                        {
                            AddInsGrpRecID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                        }

                        if (ds != null && ds.Tables[0].Rows.Count > 0)
                        {
                            String InsertRecordGroup = "Insert Into S_ADDINSGRP_RECORD (S_ADDINSGRP_RECID," +
                            "RECORD_NAME,ADDINS_GROUPID,ACTIVERECORD,OTHERREMARK,SERIES)" +
                            "Values (" + Convert.ToInt32(AddInsGrpRecID) + "," +
                            "'" + Convert.ToString(record_name) + "'" + ", " +
                                  Convert.ToInt32(groupid) + ", " +
                                  Convert.ToInt32(active) + ", " +
                                    "'" + Convert.ToString(otherremark) + "'" + ", " +
                                   Convert.ToInt32(series) + ")";


                            if (_clib.ExecuteSQL(InsertRecordGroup) == true)
                            {
                                saveflag = "T";
                                _return = _cc.Message("s", "RecordGroups Saved Successfully.");
                            }
                            else
                            {
                                saveflag = "F";
                                _return = _cc.Message("e", "Error in Record Saving");
                            }
                        }
                        else
                        {
                            saveflag = "F";
                            _return = _cc.Message("e", "Sequence Not Found");
                        }

                    }
                    else
                    {
                        saveflag = "F";
                        _return = _cc.Message("i", "Already Exist.");
                    }
                }
                else if (pushtype[0] == "E")
                {

                    string UpdateRecord = "Update S_ADDINSGRP_RECORD Set " +
                          "RECORD_NAME =" + "'" + Convert.ToString(record_name) + "'" + "," +
                      "ADDINS_GROUPID =" + Convert.ToInt32(groupid) + "," +
                       "OTHERREMARK =" + "'" + Convert.ToString(otherremark) + "'" + ", " +
                       "SERIES = " + Convert.ToInt32(series) +
                       " WHERE S_ADDINSGRP_RECID =" + Convert.ToInt32(_recid);

                    if (_clib.ExecuteSQL(UpdateRecord) == true)
                    {
                        saveflag = "T";
                        _return = _cc.Message("s", "RecordGroups Update Successfully.");
                    }
                    else
                    {
                        saveflag = "F";
                        _return = _cc.Message("e", "Error In Record Updation");
                    }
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

        /*   [HttpPost]
           [Route("SaveRecordGroups")]
           public IActionResult SaveRecordGroups(Param.pRecordSave _grd)

           {
               Helper.Dal _dal = new Helper.Dal();
               clib.Clib _clib = new Clib(_dal.GetConnectionString(_grd.tokan));
               checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_grd.tokan));
               globalservices.CommanClass _cc = new CommanClass();
               string _Return = "";
               string saveflag = "";
               string gID = "";
               _cc = new CommanClass();
               _clib.Connect();
               _clib.Begin();
               try
               {
                   string _checkdata = _grd.groupid;
                   string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ADDINS_GROUPID)",
                    "S_ADDINSGRP_RECORD", _checkdata);
                   switch (_checkd)
                   {
                       case "NF":
                           {
                               DataSet dsrecordID = new DataSet();
                               dsrecordID = _clib.ExecuteProcedures("SeqVal", "S_ADDINSGRP_RECORD_SEQ");
                               gID = Convert.ToString(dsrecordID.Tables[0].Rows[0][0]);
                               if (dsrecordID != null && dsrecordID.Tables[0].Rows.Count > 0)
                               {
                                   gID = Convert.ToString(dsrecordID.Tables[0].Rows[0][0]);
                               }
                               else
                               {
                                   gID = "";
                               }
                               if (gID != "")
                               {

                                   String InsertRecordGroup = "Insert Into S_ADDINSGRP_RECORD (S_ADDINSGRP_RECID," +
                                   "RECORD_NAME,ADDINS_GROUPID,ACTIVERECORD,OTHERREMARK,SERIES)" +
                                   "Values (" + Convert.ToInt32(_grd.AddInsGrpRecID) + "," +
                                   "'" + Convert.ToString(_grd.recordname) + "'" + ", " +
                                         Convert.ToInt32(_grd.groupid) + ", " +
                                         Convert.ToInt32(_grd.active) + ", " +
                                           "'" + Convert.ToString(_grd.otherremark) + "'" + ", " +
                                          Convert.ToInt32(_grd.series) + ")";

                                   if (_clib.ExecuteTSQL(InsertRecordGroup) == true)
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
           [Route("UpdateRecordGroups")]
           public IActionResult UpdateRecordGroups(Param.pSubRecordUpadte _pls)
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
                   string _checkdata = _pls.groupid;
                   string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ADDINS_GROUPID)",
                    "S_ADDINSGRP_RECORD", _checkdata);

                   switch (_checkd)
                   {
                       case "NF":
                           {
                               string UpdateRecord = "Update S_ADDINSGRP_RECORD Set " +
                           "RECORD_NAME =" + "'" + Convert.ToString(_pls.recordname) + "'" + "," +
                       "ADDINS_GROUPID =" + Convert.ToInt32(_pls.groupid) + "," +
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


   */                               




    }
}
