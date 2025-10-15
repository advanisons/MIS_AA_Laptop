using checkduplicate;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using rptech.Model;
using rptech.Param;
using System;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace rptech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TargetAchController : Controller
    {

        [HttpPost("TargetledgerSave"), DisableRequestSizeLimit]
        public async Task<IActionResult> targetUpload()
        {
            string SuccessFlag = "F";
            string _TLID;
            string _UploadFileID = "";
            string _return = "F";
            string _dcheckproduct;
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            checkduplicate.CheckDuplicate _cd;
            globalservices.CommanClass _cc = new CommanClass();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["Tokan"]);
            _clib = new Clib(_dal.GetConnectionString(_tokan));

            try
            {

                string _userId = Convert.ToString(formCollection["userid"]);
                string _pushtype = Convert.ToString(formCollection["pushtype"]);
                string _branchid = Convert.ToString(formCollection["branchid"]);
                string _year = Convert.ToString(formCollection["year"]);
                string _month = Convert.ToString(formCollection["month"]);
                string _ledgertype = Convert.ToString(formCollection["ledgertype"]);
                string _value = Convert.ToString(formCollection["value"]);
                string _Isactive = Convert.ToString(formCollection["isActive"]);
                string _productid = Convert.ToString(formCollection["productid"]);
                string _company = Convert.ToString(formCollection["company"]);
                string _mgr1 = Convert.ToString(formCollection["mgr1code"]);
                string _pgr = Convert.ToString(formCollection["pgrcode"]);
                string _mgr = Convert.ToString(formCollection["mgrcode"]);

                string _footerdata = formCollection["FileDesc"];
                var jsonArrayString = _footerdata;
                JArray jsonArray = JArray.Parse(jsonArrayString);


                string[] pushtype = _pushtype.Split("#");
                if (pushtype[0] == "S")
                {

                    for (int i = 0; i < jsonArray.Count; i++)
                    {

                        if (jsonArray[i].ToString().Contains("sapid") == true)
                        {
                            _productid = jsonArray[i]["sapid"].ToString() == "null" ? "" : jsonArray[i]["sapid"].ToString().Replace(",", "");
                        }
                        else
                        {
                            _productid = "";
                        }
                        if (jsonArray[i].ToString().Contains("value") == true)
                        {
                            _value = jsonArray[i]["value"].ToString() == "null" ? "" : jsonArray[i]["value"].ToString().Replace(",", "");
                        }
                        else
                        {
                            _value = "";
                        }
                        if (jsonArray[i].ToString().Contains("company") == true)
                        {
                            _company = jsonArray[i]["company"].ToString() == "null" ? "" : jsonArray[i]["company"].ToString().Replace(",", "");
                        }
                        else
                        {
                            _company = "";
                        }
                        if (jsonArray[i].ToString().Contains("mgr1code") == true)
                        {
                            _mgr1 = jsonArray[i]["mgr1code"].ToString() == "null" ? "" : jsonArray[i]["mgr1code"].ToString().Replace(",", "");
                        }
                        else
                        {
                            _mgr1 = "";
                        }
                        if (jsonArray[i].ToString().Contains("pgrcode") == true)
                        {
                            _pgr = jsonArray[i]["pgrcode"].ToString() == "null" ? "" : jsonArray[i]["pgrcode"].ToString().Replace(",", "");
                        }
                        else
                        {
                            _pgr = "";
                        }
                        if (jsonArray[i].ToString().Contains("mgrcode") == true)
                        {
                            _mgr = jsonArray[i]["mgrcode"].ToString() == "null" ? "" : jsonArray[i]["mgrcode"].ToString().Replace(",", "");
                        }
                        else
                        {
                            _mgr = "";
                        }


                        //string _checkdupmgr1pgr = _cc.CheckDuplicateRecord("CONVERT(VARCHAR, BRANCH_ID)+" + "'#'" + "+CONVERT(VARCHAR, SAP_ID)",
                        //      "SAPBRANCH", _branchid + "#" + _productid, _configuration.GetConnectionString(_tokan));
                        //if (_checkdupmgr1pgr == "NF")
                        //{
                        //    _dcheckproduct = "NF";
                        //}
                        //else
                        //{
                        //    _dcheckproduct = _productid;
                        //}
                        //if (_dcheckproduct == "NF")
                        //{
                        DataSet dsSeqID = new DataSet();
                        _clib = new Clib(_dal.GetConnectionString(_tokan));
                        dsSeqID = _clib.ExecuteProcedures("SeqVal", "TARGET_ID_SEQ");
                        if (dsSeqID != null)
                        {
                            _TLID = Convert.ToString(dsSeqID.Tables[0].Rows[0][0]);
                            _UploadFileID = _TLID;
                            string InsBRANCH = "Insert Into TARGET_LEDGER (TARGET_ID, BRANCH_ID, SAP_ID, COMPANY, MGR1_ID, PGR_ID, MGR_ID, VALUE, YEAR, MONTH, USERID, LEDGERTYPEID, ISACTIVE)" +
                                  "Values (" +
                                  Convert.ToInt32(_TLID) + "," +
                                   Convert.ToInt32(_branchid) + "," +
                                   Convert.ToInt32(_productid) + "," +
                                     "N'" + Convert.ToString(_company) + "'" + "," +
                                       "N'" + Convert.ToString(_mgr1) + "'" + "," +
                                         "N'" + Convert.ToString(_pgr) + "'" + "," +
                                         "N'" + Convert.ToString(_mgr) + "'" + "," +
                                   Convert.ToInt64(_value) + "," +
                                  Convert.ToInt32(_year) + "," +
                                   "N'" + Convert.ToString(_month) + "'" + "," +
                                   Convert.ToInt32(_userId) + "," +
                                    Convert.ToInt32(_ledgertype) + "," +
                            Convert.ToDouble(_Isactive) +
                                 ")";
                            if (_clib.ExecuteSQL(InsBRANCH) == true)
                            {

                                SuccessFlag = "T";
                                _return = _cc.Message("s", "Record Save Successfully");
                                //_Return = _cc.Message("s", "Record Save Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _return = _cc.Message("s", "Error In Record Saving.");
                            }

                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("s", "Error In Record Saving");
                        }


                        //}

                        //else
                        //{
                        //    SuccessFlag = "F";
                        //    _return = _cc.Message("i", "Duplicate Record Found= " + _dcheckproduct);
                        //}
                    }
                    /*else
                    {
                        CLIB = new Clib(_configuration.GetConnectionString(_tokan));
                        string UpdateRecords = "Update SAPBRANCH Set" +
                          " BRANCH_ID= " + "'" + Convert.ToString(_branchid) + "'" + ", " +
                      " SAP_ID= " + "'" + Convert.ToString(_productid) + "'" +
                      " WHERE SAPBRANCH_ID  =" + Convert.ToInt32(_prdupdid);

                        if (CLIB.ExecuteSQL(UpdateRecords) == true)
                        {
                            SuccessFlag = "T";
                            _return = _cc.Message("s", "Record Update Successfully");
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("s", "Error In Record Updation");
                        }
                    }*/

                }
            }
            catch (Exception ex)
            {
                _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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
        [Route("GetTarVsAch")]
        public IActionResult GetTarVsAch(pTarVsAch _ptva)
        {
            string saveflag = "F", _Return = "F";
            string _fromdate, _todate = "";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mTarVsAch> objTarVsAch = new List<mTarVsAch>();
            try
            {



                if (_ptva.fromdate == null || _ptva.fromdate == "")
                {
                    _fromdate = "01-JAN-1900";
                }
                else
                {
                    string _fdt = _ptva.fromdate;

                    var datestring = _fdt;
                    var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                    _fromdate = date.ToString("dd-MMM-yyyy");
                }

                if (_ptva.Todate == null || _ptva.Todate == "")
                {
                    _todate = "01-JAN-1900";
                }
                else
                {
                    string _tdt = _ptva.Todate;
                    var tdatestring = _tdt;
                    var tdate = DateTime.Parse(new string(tdatestring.Take(24).ToArray()));
                    _todate = tdate.ToString("dd-MMM-yyyy");
                }


                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.querytype);
                oDbUtil.AddParameters("@LocationID", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.locationid);
                oDbUtil.AddParameters("@StatusID", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.StatusID);
                oDbUtil.AddParameters("@RecordID", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.Recordid);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.fromdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.Todate);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.search);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.id2);
                oDbUtil.AddParameters("@PROJECTID", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.projectid);

                DataSet dsRole = new DataSet();
                dsRole = oDbUtil.Execute_StoreProc_DataSet("TarVsAch", _dal.GetConnectionString(_ptva.tokan));
                if (dsRole != null)
                {
                    if (dsRole.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsRole.Tables[0].Rows.Count; i++)
                        {
                            switch (_ptva.querytype)
                            {

                                case "UT79no1":
                                    objTarVsAch.Add(new mTarVsAch()
                                    {
                                        branchid = Convert.ToString(dsRole.Tables[0].Rows[i]["BRANCH_ID"]),
                                        branchname = Convert.ToString(dsRole.Tables[0].Rows[i]["LOCATIONNAME"]),
                                        branchcode = Convert.ToString(dsRole.Tables[0].Rows[i]["LOCCODE"]),
                                        company = Convert.ToString(dsRole.Tables[0].Rows[i]["COMPANY"]),
                                        year = Convert.ToString(dsRole.Tables[0].Rows[i]["YEAR"]),
                                        january = Convert.ToString(dsRole.Tables[0].Rows[i]["Jan"]),
                                        february = Convert.ToString(dsRole.Tables[0].Rows[i]["Feb"]),
                                        march = Convert.ToString(dsRole.Tables[0].Rows[i]["Mar"]),
                                        april = Convert.ToString(dsRole.Tables[0].Rows[i]["Apr"]),
                                        may = Convert.ToString(dsRole.Tables[0].Rows[i]["May"]),
                                        june = Convert.ToString(dsRole.Tables[0].Rows[i]["Jun"]),
                                        july = Convert.ToString(dsRole.Tables[0].Rows[i]["Jul"]),
                                        august = Convert.ToString(dsRole.Tables[0].Rows[i]["Aug"]),
                                        september = Convert.ToString(dsRole.Tables[0].Rows[i]["Sep"]),
                                        october = Convert.ToString(dsRole.Tables[0].Rows[i]["Oct"]),
                                        november = Convert.ToString(dsRole.Tables[0].Rows[i]["Nov"]),
                                        december = Convert.ToString(dsRole.Tables[0].Rows[i]["Dec"]),
                                        totalvalue = Convert.ToString(dsRole.Tables[0].Rows[i]["TotalValue"]),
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
                    _Return = _cc.Message("e", " Record Not Found");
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
            var response = (object)null;
            if (saveflag == "T")
            {
                switch (_ptva.querytype)
                {

                    case "UT79no1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objTarVsAch,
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
        [Route("TargetReports")]
        public IActionResult GetTarVsAch(pTargetreport _ptva)
        {
            string saveflag = "F", _Return = "F";
            string _fromdate, _todate = "";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mcomptar> objcomptar = new List<mcomptar>();
            List<mtar> objtar = new List<mtar>();
            List<mache> objache = new List<mache>();

            try
            {
                string _jan = "", _feb = "", _mar = "", _apr = "", _may = "", _jun = "", _jul = "", _aug = "", _sep = "", _oct = "", _nov = "", _dec = "", _q1 = "", _q2 = "", _q3 = "", _q4 = "";
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.querytype);
                oDbUtil.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.UserId);


                DataSet ds1 = new DataSet();
                ds1 = oDbUtil.Execute_StoreProc_DataSet("TargetAchiveReport", _dal.GetConnectionString(_ptva.tokan));
                string BRANCHID = "";
                string SAPID = "";
                string cror = _ptva.CRORE.ToString();
                for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                {
                    BRANCHID += ds1.Tables[0].Rows[i]["BRANCH_ID"] + ",";
                    SAPID += ds1.Tables[0].Rows[i]["SAP_ID"] + ",";
                }
                BRANCHID = BRANCHID.Substring(0, BRANCHID.Length - 1);
                SAPID = SAPID.Substring(0, SAPID.Length - 1);




                DataClass oDbUtils = new DataClass();
                oDbUtils.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
                oDbUtils.AddParameters("@COMPANY", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.company);
                oDbUtils.AddParameters("@MGR1_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.mgr1);
                oDbUtils.AddParameters("@MGR_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.mgr);
                oDbUtils.AddParameters("@PGR_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.pgr);
                oDbUtils.AddParameters("@YEAR", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.year);
                oDbUtils.AddParameters("@Month", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.month);
                oDbUtils.AddParameters("@BranchId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, BRANCHID);
                oDbUtils.AddParameters("@Sapid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, SAPID);
                oDbUtils.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.UserId);
                oDbUtils.AddParameters("@CRORE", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "false");
                oDbUtils.AddParameters("@Quarter", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.quarter);
                oDbUtils.AddParameters("@FilterType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.filtertype);
                DataSet ds = new DataSet();
                ds = oDbUtils.Execute_StoreProc_DataSet("TargetAchiveReport", _dal.GetConnectionString(_ptva.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_ptva.querytype)
                            {

                                case "2":
                                    objtar = new List<mtar>();
                                    objache = new List<mache>();
                                    string _janA, _febA, _marA, _aprA, _mayA, _junA, _julA, _augA, _sepA, _octA, _novA, _decA, _q1A, _q2A,
                                        _q3A, _q4A;
                                    string checkflag, slabmonth, inslabgrp, inslabgrpdec, targetvalue, achivementvalue, addflag = "F";
                                    string[] achevementarray = {"_janA",
                                                "_febA",
                                                "_marA",
                                                "_aprA",
                                                "_mayA",
                                                "_junA",
                                                "_julA",
                                                "_augA",
                                                "_sepA",
                                                "_octA",
                                                "_novA",
                                                "_decA",
                                                "_q1A",
                                        "_q2A","_q3A","_q4A"};

                                    checkflag = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "";


                                    inslabgrpdec = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "";

                                    switch (checkflag)
                                    {
                                        case "1":
                                            if (_ptva.CRORE == true)
                                            {
                                                _jan = ds.Tables[0].Columns.Contains("JAN") && ds.Tables[0].Rows[i]["JAN"] != DBNull.Value ?
                                                    Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JAN"]) / 10000000) : "";
                                                _feb = ds.Tables[0].Columns.Contains("FEB") && ds.Tables[0].Rows[i]["FEB"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["FEB"]) / 10000000) : "";
                                                _mar = ds.Tables[0].Columns.Contains("MAR") && ds.Tables[0].Rows[i]["MAR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAR"]) / 10000000) : "";
                                                _apr = ds.Tables[0].Columns.Contains("APR") && ds.Tables[0].Rows[i]["APR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["APR"]) / 10000000) : "";
                                                _may = ds.Tables[0].Columns.Contains("MAY") && ds.Tables[0].Rows[i]["MAY"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAY"]) / 10000000) : "";
                                                _jun = ds.Tables[0].Columns.Contains("JUN") && ds.Tables[0].Rows[i]["JUN"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUN"]) / 10000000) : "";
                                                _jul = ds.Tables[0].Columns.Contains("JUL") && ds.Tables[0].Rows[i]["JUL"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUL"]) / 10000000) : "";
                                                _aug = ds.Tables[0].Columns.Contains("AUG") && ds.Tables[0].Rows[i]["AUG"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["AUG"]) / 10000000) : "";
                                                _sep = ds.Tables[0].Columns.Contains("SEP") && ds.Tables[0].Rows[i]["SEP"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["SEP"]) / 10000000) : "";
                                                _oct = ds.Tables[0].Columns.Contains("OCT") && ds.Tables[0].Rows[i]["OCT"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["OCT"]) / 10000000) : "";
                                                _nov = ds.Tables[0].Columns.Contains("NOV") && ds.Tables[0].Rows[i]["NOV"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["NOV"]) / 10000000) : "";
                                                _dec = ds.Tables[0].Columns.Contains("DEC") && ds.Tables[0].Rows[i]["DEC"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["DEC"]) / 10000000) : "";
                                                _q1 = ds.Tables[0].Columns.Contains("Q1") && ds.Tables[0].Rows[i]["Q1"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q1"]) / 10000000) : "";
                                                _q2 = ds.Tables[0].Columns.Contains("Q2") && ds.Tables[0].Rows[i]["Q2"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q2"]) / 10000000) : "";
                                                _q3 = ds.Tables[0].Columns.Contains("Q3") && ds.Tables[0].Rows[i]["Q3"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q3"]) / 10000000) : "";
                                                _q4 = ds.Tables[0].Columns.Contains("Q4") && ds.Tables[0].Rows[i]["Q4"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q4"]) / 10000000) : "";


                                            }
                                            else
                                            {
                                                _jan = ds.Tables[0].Columns.Contains("JAN") ? Convert.ToString(ds.Tables[0].Rows[i]["JAN"]) : "";
                                                _feb = ds.Tables[0].Columns.Contains("FEB") ? Convert.ToString(ds.Tables[0].Rows[i]["FEB"]) : "";
                                                _mar = ds.Tables[0].Columns.Contains("MAR") ? Convert.ToString(ds.Tables[0].Rows[i]["MAR"]) : "";
                                                _apr = ds.Tables[0].Columns.Contains("APR") ? Convert.ToString(ds.Tables[0].Rows[i]["APR"]) : "";
                                                _may = ds.Tables[0].Columns.Contains("MAY") ? Convert.ToString(ds.Tables[0].Rows[i]["MAY"]) : "";
                                                _jun = ds.Tables[0].Columns.Contains("JUN") ? Convert.ToString(ds.Tables[0].Rows[i]["JUN"]) : "";
                                                _jul = ds.Tables[0].Columns.Contains("JUL") ? Convert.ToString(ds.Tables[0].Rows[i]["JUL"]) : "";
                                                _aug = ds.Tables[0].Columns.Contains("AUG") ? Convert.ToString(ds.Tables[0].Rows[i]["AUG"]) : "";
                                                _sep = ds.Tables[0].Columns.Contains("SEP") ? Convert.ToString(ds.Tables[0].Rows[i]["SEP"]) : "";
                                                _oct = ds.Tables[0].Columns.Contains("OCT") ? Convert.ToString(ds.Tables[0].Rows[i]["OCT"]) : "";
                                                _nov = ds.Tables[0].Columns.Contains("NOV") ? Convert.ToString(ds.Tables[0].Rows[i]["NOV"]) : "";
                                                _dec = ds.Tables[0].Columns.Contains("DEC") ? Convert.ToString(ds.Tables[0].Rows[i]["DEC"]) : "";
                                                _q1 = ds.Tables[0].Columns.Contains("Q1") ? Convert.ToString(ds.Tables[0].Rows[i]["Q1"]) : "";
                                                _q2 = ds.Tables[0].Columns.Contains("Q2") ? Convert.ToString(ds.Tables[0].Rows[i]["Q2"]) : "";
                                                _q3 = ds.Tables[0].Columns.Contains("Q3") ? Convert.ToString(ds.Tables[0].Rows[i]["Q3"]) : "";
                                                _q4 = ds.Tables[0].Columns.Contains("Q4") ? Convert.ToString(ds.Tables[0].Rows[i]["Q4"]) : "";


                                            }


                                            objcomptar.Add(new mcomptar()
                                            {
                                                company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "",
                                                branchname = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "",
                                                mgr1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "",
                                                mgr = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "",
                                                pgr = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "",
                                                year = ds.Tables[0].Columns.Contains("YEAR") ? Convert.ToString(ds.Tables[0].Rows[i]["YEAR"]) : "",
                                                ledgertypeid = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "",
                                                type = ds.Tables[0].Columns.Contains("TYPE") ? Convert.ToString(ds.Tables[0].Rows[i]["TYPE"]) : "",
                                                jan = _jan,
                                                feb = _feb,
                                                mar = _mar,
                                                apr = _apr,
                                                may = _may,
                                                jun = _jun,
                                                jul = _jul,
                                                aug = _aug,
                                                sep = _sep,
                                                oct = _oct,
                                                nov = _nov,
                                                dec = _dec,
                                                q1 = _q1,
                                                q2 = _q2,
                                                q3 = _q3,
                                                q4 = _q4,

                                            });





                                            break;
                                        case "2":
                                            if (_ptva.CRORE == true)
                                            {
                                                _janA = ds.Tables[0].Columns.Contains("JAN") && ds.Tables[0].Rows[i]["JAN"] != DBNull.Value ?
                                                    Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JAN"]) / 10000000) : "";
                                                _febA = ds.Tables[0].Columns.Contains("FEB") && ds.Tables[0].Rows[i]["FEB"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["FEB"]) / 10000000) : "";
                                                _marA = ds.Tables[0].Columns.Contains("MAR") && ds.Tables[0].Rows[i]["MAR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAR"]) / 10000000) : "";
                                                _aprA = ds.Tables[0].Columns.Contains("APR") && ds.Tables[0].Rows[i]["APR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["APR"]) / 10000000) : "";
                                                _mayA = ds.Tables[0].Columns.Contains("MAY") && ds.Tables[0].Rows[i]["MAY"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAY"]) / 10000000) : "";
                                                _junA = ds.Tables[0].Columns.Contains("JUN") && ds.Tables[0].Rows[i]["JUN"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUN"]) / 10000000) : "";
                                                _julA = ds.Tables[0].Columns.Contains("JUL") && ds.Tables[0].Rows[i]["JUL"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUL"]) / 10000000) : "";
                                                _augA = ds.Tables[0].Columns.Contains("AUG") && ds.Tables[0].Rows[i]["AUG"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["AUG"]) / 10000000) : "";
                                                _sepA = ds.Tables[0].Columns.Contains("SEP") && ds.Tables[0].Rows[i]["SEP"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["SEP"]) / 10000000) : "";
                                                _octA = ds.Tables[0].Columns.Contains("OCT") && ds.Tables[0].Rows[i]["OCT"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["OCT"]) / 10000000) : "";
                                                _novA = ds.Tables[0].Columns.Contains("NOV") && ds.Tables[0].Rows[i]["NOV"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["NOV"]) / 10000000) : "";
                                                _decA = ds.Tables[0].Columns.Contains("DEC") && ds.Tables[0].Rows[i]["DEC"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["DEC"]) / 10000000) : "";
                                                _q1A = ds.Tables[0].Columns.Contains("Q1") && ds.Tables[0].Rows[i]["Q1"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q1"]) / 10000000) : "";
                                                _q2A = ds.Tables[0].Columns.Contains("Q2") && ds.Tables[0].Rows[i]["Q2"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q2"]) / 10000000) : "";
                                                _q3A = ds.Tables[0].Columns.Contains("Q3") && ds.Tables[0].Rows[i]["Q3"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q3"]) / 10000000) : "";
                                                _q4A = ds.Tables[0].Columns.Contains("Q4") && ds.Tables[0].Rows[i]["Q4"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q4"]) / 10000000) : "";


                                            }
                                            else
                                            {
                                                _janA = ds.Tables[0].Columns.Contains("JAN") ? Convert.ToString(ds.Tables[0].Rows[i]["JAN"]) : "";
                                                _febA = ds.Tables[0].Columns.Contains("FEB") ? Convert.ToString(ds.Tables[0].Rows[i]["FEB"]) : "";
                                                _marA = ds.Tables[0].Columns.Contains("MAR") ? Convert.ToString(ds.Tables[0].Rows[i]["MAR"]) : "";
                                                _aprA = ds.Tables[0].Columns.Contains("APR") ? Convert.ToString(ds.Tables[0].Rows[i]["APR"]) : "";
                                                _mayA = ds.Tables[0].Columns.Contains("MAY") ? Convert.ToString(ds.Tables[0].Rows[i]["MAY"]) : "";
                                                _junA = ds.Tables[0].Columns.Contains("JUN") ? Convert.ToString(ds.Tables[0].Rows[i]["JUN"]) : "";
                                                _julA = ds.Tables[0].Columns.Contains("JUL") ? Convert.ToString(ds.Tables[0].Rows[i]["JUL"]) : "";
                                                _augA = ds.Tables[0].Columns.Contains("AUG") ? Convert.ToString(ds.Tables[0].Rows[i]["AUG"]) : "";
                                                _sepA = ds.Tables[0].Columns.Contains("SEP") ? Convert.ToString(ds.Tables[0].Rows[i]["SEP"]) : "";
                                                _octA = ds.Tables[0].Columns.Contains("OCT") ? Convert.ToString(ds.Tables[0].Rows[i]["OCT"]) : "";
                                                _novA = ds.Tables[0].Columns.Contains("NOV") ? Convert.ToString(ds.Tables[0].Rows[i]["NOV"]) : "";
                                                _decA = ds.Tables[0].Columns.Contains("DEC") ? Convert.ToString(ds.Tables[0].Rows[i]["DEC"]) : "";
                                                _q1A = ds.Tables[0].Columns.Contains("Q1") ? Convert.ToString(ds.Tables[0].Rows[i]["Q1"]) : "";
                                                _q2A = ds.Tables[0].Columns.Contains("Q2") ? Convert.ToString(ds.Tables[0].Rows[i]["Q2"]) : "";
                                                _q3A = ds.Tables[0].Columns.Contains("Q3") ? Convert.ToString(ds.Tables[0].Rows[i]["Q3"]) : "";
                                                _q4A = ds.Tables[0].Columns.Contains("Q4") ? Convert.ToString(ds.Tables[0].Rows[i]["Q4"]) : "";
                                            }


                                            objcomptar.Add(new mcomptar()
                                            {
                                                company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "",
                                                branchname = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "",
                                                mgr1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "",
                                                mgr = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "",
                                                pgr = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "",
                                                year = ds.Tables[0].Columns.Contains("YEAR") ? Convert.ToString(ds.Tables[0].Rows[i]["YEAR"]) : "",
                                                ledgertypeid = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "",
                                                type = ds.Tables[0].Columns.Contains("TYPE") ? Convert.ToString(ds.Tables[0].Rows[i]["TYPE"]) : "",
                                                jan = _janA,
                                                feb = _febA,
                                                mar = _marA,
                                                apr = _aprA,
                                                may = _mayA,
                                                jun = _junA,
                                                jul = _julA,
                                                aug = _augA,
                                                sep = _sepA,
                                                oct = _octA,
                                                nov = _novA,
                                                dec = _decA,
                                                q1 = _q1A,
                                                q2 = _q2A,
                                                q3 = _q3A,
                                                q4 = _q4A,

                                            });



                                            if (_ptva.id == true)
                                            {
                                                objtar.Add(new mtar()
                                                {
                                                    month = "jan",
                                                    type = "T",
                                                    value = _jan,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "feb",
                                                    type = "T",
                                                    value = _feb,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "mar",
                                                    type = "T",
                                                    value = _mar,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "apr",
                                                    type = "T",
                                                    value = _apr,

                                                });

                                                objtar.Add(new mtar()
                                                {
                                                    month = "may",
                                                    type = "T",
                                                    value = _may,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "jun",
                                                    type = "T",
                                                    value = _jun,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "jul",
                                                    type = "T",
                                                    value = _jul,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "aug",
                                                    type = "T",
                                                    value = _aug,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "sep",
                                                    type = "T",
                                                    value = _sep,

                                                });

                                                objtar.Add(new mtar()
                                                {
                                                    month = "oct",
                                                    type = "T",
                                                    value = _oct,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "nov",
                                                    type = "T",
                                                    value = _nov,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "dec",
                                                    type = "T",
                                                    value = _dec,

                                                });
                                            }
                                            else
                                            {
                                                switch (_ptva.quarter)
                                                {
                                                    case "1":

                                                        objtar.Add(new mtar()
                                                        {
                                                            month = "q1",
                                                            type = "T",
                                                            value = _q1,

                                                        });
                                                        break;
                                                    case "2":
                                                        objtar.Add(new mtar()
                                                        {
                                                            month = "q2",
                                                            type = "T",
                                                            value = _q2,

                                                        });
                                                        break;
                                                    case "3":
                                                        objtar.Add(new mtar()
                                                        {
                                                            month = "q3",
                                                            type = "T",
                                                            value = _q3,

                                                        });
                                                        break;
                                                    case "4":
                                                        objtar.Add(new mtar()
                                                        {
                                                            month = "q4",
                                                            type = "T",
                                                            value = _q4,

                                                        });
                                                        break;
                                                }



                                                
                                               

                                                

                                            }

                                            if (_ptva.id == true)
                                            {
                                                //----------------------------
                                                objache.Add(new mache()
                                                {
                                                    month = "jan",
                                                    type = "A",
                                                    value = _janA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "feb",
                                                    type = "A",
                                                    value = _febA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "mar",
                                                    type = "A",
                                                    value = _marA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "apr",
                                                    type = "A",
                                                    value = _aprA,

                                                });

                                                objache.Add(new mache()
                                                {
                                                    month = "may",
                                                    type = "A",
                                                    value = _mayA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "jun",
                                                    type = "A",
                                                    value = _junA,

                                                });

                                                objache.Add(new mache()
                                                {
                                                    month = "jul",
                                                    type = "A",
                                                    value = _julA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "aug",
                                                    type = "A",
                                                    value = _augA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "sep",
                                                    type = "A",
                                                    value = _sepA,

                                                });

                                                objache.Add(new mache()
                                                {
                                                    month = "oct",
                                                    type = "A",
                                                    value = _octA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "nov",
                                                    type = "A",
                                                    value = _novA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "dec",
                                                    type = "A",
                                                    value = _decA,

                                                });

                                            }
                                            else
                                            {
                                                switch (_ptva.quarter)
                                                {

                                                    case "1":
                                                        objache.Add(new mache()
                                                        {
                                                            month = "q1",
                                                            type = "A",
                                                            value = _q1A,

                                                        });
                                                        break;
                                                    case "2":
                                                        objache.Add(new mache()
                                                        {
                                                            month = "q2",
                                                            type = "A",
                                                            value = _q2A,

                                                        });
                                                        break;
                                                    case "3":
                                                        objache.Add(new mache()
                                                        {
                                                            month = "q3",
                                                            type = "A",
                                                            value = _q3A,

                                                        });
                                                        break;
                                                    case "4":
                                                        objache.Add(new mache()
                                                        {
                                                            month = "q4",
                                                            type = "A",
                                                            value = _q4A,

                                                        });
                                                        break;
                                                }
                                                      
                                               
                                               
                                                

                                            }


                                            for (int k = 0; k < objtar.Count; k++)
                                            {
                                                if (objtar[k].value == null || objtar[k].value == "")
                                                {

                                                }
                                                else
                                                {
                                                    for (int l = 0; l < objache.Count; l++)
                                                    {
                                                        if (objtar[k].month == objache[l].month)
                                                        {

                                                            if (objache[l].value == null || objache[l].value == "")
                                                            {

                                                            }
                                                            else
                                                            {


                                                                DataClass oDbUtils1 = new DataClass();
                                                                oDbUtils1.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
                                                                oDbUtils1.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.useremail);//"ashok.advani@rptechindia.com");
                                                                oDbUtils1.AddParameters("@YEAR", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.year);
                                                                oDbUtils1.AddParameters("@Month", DBUtilDBType.Varchar, DBUtilDirection.In, 100,
                                                               objache[l].month.ToUpper());
                                                                oDbUtils1.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.typedata);
                                                                oDbUtils1.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, inslabgrpdec);

                                                                oDbUtils1.AddParameters("@TargetValue", DBUtilDBType.Varchar, DBUtilDirection.In, 100, objtar[k].value);
                                                                oDbUtils1.AddParameters("@achivementvalue", DBUtilDBType.Varchar, DBUtilDirection.In, 100, objache[l].value);
                                                                DataSet dsinc = new DataSet();
                                                                dsinc = oDbUtils1.Execute_StoreProc_DataSet("TargetIncentiveReport", _dal.GetConnectionString(_ptva.tokan));
                                                                if (dsinc != null) 
                                                                {
                                                                    if (dsinc.Tables[0].Rows.Count > 0)
                                                                    {

                                                                        for (int j = 0; j < dsinc.Tables[0].Rows.Count; j++)
                                                                        {
                                                                            string trmpmonth = objache[l].month.ToString().ToUpper();
                                                                            string _datamonth = Convert.ToString(dsinc.Tables[0].Rows[j]["SLAB_MONTH"]).ToUpper();
                                                                            string _incvalue = "0";

                                                                            if (trmpmonth == _datamonth)
                                                                            {
                                                                                _incvalue = Convert.ToString(dsinc.Tables[0].Rows[0]["IN_SLAB_VALUE_PER_DISPLAY"]);
                                                                            }

                                                                            // build object with values set month-wise

                                                                            if (trmpmonth == _datamonth)
                                                                            {
                                                                                if (!string.IsNullOrEmpty(_incvalue) && _incvalue != "0")
                                                                                {

                                                                                    objcomptar.Add(new mcomptar()
                                                                                    {
                                                                                        company = "RPPL",
                                                                                        branchname = "",
                                                                                        mgr1 = inslabgrpdec,
                                                                                        mgr = "",
                                                                                        pgr = "",
                                                                                        year = _ptva.year,
                                                                                        ledgertypeid = "3",
                                                                                        type = "I",

                                                                                        jan = (trmpmonth == "JAN") ? _incvalue : "",
                                                                                        feb = (trmpmonth == "FEB") ? _incvalue : "",
                                                                                        mar = (trmpmonth == "MAR") ? _incvalue : "",
                                                                                        apr = (trmpmonth == "APR") ? _incvalue : "",
                                                                                        may = (trmpmonth == "MAY") ? _incvalue : "",
                                                                                        jun = (trmpmonth == "JUN") ? _incvalue : "",
                                                                                        jul = (trmpmonth == "JUL") ? _incvalue : "",
                                                                                        aug = (trmpmonth == "AUG") ? _incvalue : "",
                                                                                        sep = (trmpmonth == "SEP") ? _incvalue : "",
                                                                                        oct = (trmpmonth == "OCT") ? _incvalue : "",
                                                                                        nov = (trmpmonth == "NOV") ? _incvalue : "",
                                                                                        dec = (trmpmonth == "DEC") ? _incvalue : "",

                                                                                        q1 = (trmpmonth == "Q1") ? _incvalue : "",
                                                                                        q2 = (trmpmonth == "Q2") ? _incvalue : "",
                                                                                        q3 = (trmpmonth == "Q3") ? _incvalue : "",
                                                                                        q4 = (trmpmonth == "Q4") ? _incvalue : "",


                                                                                    });
                                                                                }

                                                                            }
                                                                        }

                                                                     
                                                                    }
                                                                }








                                                            }
                                                        }

                                                    }





                                                }
                                            }


                                            break;



                                    }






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
                    _Return = _cc.Message("e", " Record Not Found");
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
            var response = (object)null;
            if (saveflag == "T")
            {
                switch (_ptva.querytype)
                {

                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objcomptar,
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
        [Route("GetTarget")]
        public IActionResult GetTarget(ptarget _gt)
        {
            string _dcheckproduct;
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib, _clib1;
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_gt.tokan));
            globalservices.CommanClass _cc = new CommanClass();

            string SuccessFlag = "F", continueflag = "F", finalflag = "F";
            string _Return = "";
            //string _return = "F";
            string json = "";
            string _TLID;
            string _todate = _gt.todate;
            string _frmdate = _gt.frmdate;
            string _year = _gt.year;
            string _month = _gt.month;
            //string targeturl = _configuration.GetSection("TargetURL").Value;
            string targeturl = _dal.GetSection("SapURL").Value;
            string apivalues = "";
            string _dcheck;
            string _checkdupmonth;
            string branchid;
            string sapid;
            DataSet dsdel = new DataSet();
            DataSet ds = new DataSet();

            _clib = new Clib(_dal.GetConnectionString(_gt.tokan));

            try
            {

                _cc = new CommanClass();
                string _checkdupp = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, USERID)+" + "'#'" + "+CONVERT(VARCHAR, YEAR)",
                 "TARGET_ACHEVE", "1" + "#" + _gt.year);
                if (_checkdupp == "NF")
                {
                    _dcheck = "NF";
                }
                else
                {
                    _dcheck = _gt.year;
                }
                string _checkdup = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, YEAR)+" + "'#'" + "+CONVERT(VARCHAR, MONTH)",
                 "TARGET_ACHEVE", _gt.year + "#" + _gt.month);
                if (_checkdup == "NF")
                {
                    _checkdupmonth = "NF";
                }
                else
                {
                    _checkdupmonth = _gt.month;
                }

                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "17");
                oDbUtil.AddParameters("@Id1", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _gt.id1);
                oDbUtil.AddParameters("@Id2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _gt.month);
                oDbUtil.AddParameters("@Id3", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _gt.year);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _gt.search);
                dsdel = oDbUtil.Execute_StoreProc_DataSet("TargetAcheve", _dal.GetConnectionString(_gt.tokan));

                DataClass oDbUtils = new DataClass();
                oDbUtils.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _gt.querytype);
                oDbUtils.AddParameters("@Id1", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _gt.id1);
                oDbUtils.AddParameters("@Id2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _gt.id2);
                oDbUtils.AddParameters("@Id3", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _gt.id3);
                oDbUtils.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _gt.search);
                ds = oDbUtils.Execute_StoreProc_DataSet("TargetAcheve", _dal.GetConnectionString(_gt.tokan));

                _clib = new Clib(_dal.GetConnectionString(_gt.tokan));
                _clib.Connect();
                _clib.Begin();

                string _branch;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string[] fromdate = _frmdate.Split("-");
                    string fdt = fromdate[2] + fromdate[1] + fromdate[0];

                    string[] todate = _todate.Split("-");
                    string tdt = todate[2] + todate[1] + todate[0];

                    string bran = ds.Tables[0].Rows[i]["BRANCHCODE"].ToString();
                    if (bran == "2000")
                    {
                        _branch = "";
                    }
                    else
                    {
                        _branch = ds.Tables[0].Rows[i]["BRANCHCODE"].ToString();
                    }

                    apivalues = "&company=" + "[{\"company\":" + "\"" + ds.Tables[0].Rows[i]["COMPANY_ID"] + "\"" + "}]" +
                    "&plant=" + "[{\"plant\":" + "\"" + _branch + "\"" + "}]" +
                    "&date=" + "[{\"date\":" + "\"" + fdt + "\"" + "," + "\"" + tdt + "\"" + "}]" +
                    "&businessline=" + "[{\"businessline\":" + "\"" + ds.Tables[0].Rows[i]["MGR1"] + "\"}]" +
                    "&brand=" + "[{\"brand\":" + "\"" + ds.Tables[0].Rows[i]["PGR"] + "\"}]" +
                    "&materialgrp=" + "[{\"materialgrp\":" + "\"" + ds.Tables[0].Rows[i]["MGR"] + "\"}]";

                    var url = targeturl + "reporting/achievement?" + apivalues;
                    WebRequest req = WebRequest.Create(url);
                    req.Method = "GET";

                    req.ContentType = "application/json; charset=utf-8";
                    req.Timeout = Timeout.Infinite;
                    WebResponse resp = req.GetResponse();
                    Stream stream = resp.GetResponseStream();

                    StreamReader re = new StreamReader(stream);

                    string _temp = "";


                    json = re.ReadToEnd();

                    var name = json.ToString().Replace("[{", "");
                    var name1 = name.ToString().Replace("}]", "");

                    if (name1.Contains("No Data found"))
                    {
                        SuccessFlag = "T";
                    }
                    else
                    {
                        branchid = Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_ID"]);
                        sapid = Convert.ToString(ds.Tables[0].Rows[i]["SAP_ID"]);
                        string[] spd = name1.Split(",");
                        string[] _newdata0 = spd[0].ToString().Split(":");
                        string _data0 = _newdata0[1].Replace("\"", "").Trim();

                        string[] _newdata1 = spd[1].ToString().Split(":");
                        string _data1 = _newdata1[1].Replace("\"", "").Trim();


                        string[] _newdata2 = spd[2].ToString().Split(":");
                        string _data2 = _newdata2[1].Replace("\"", "").Trim();

                        string[] _newdata3 = spd[3].ToString().Split(":");
                        string _data3 = _newdata3[1].Replace("\"", "").Trim();

                        string[] _newdata4 = spd[4].ToString().Split(":");
                        string _data4 = _newdata4[1].Replace("\"", "").Trim();

                        string[] _newdata6 = spd[2].ToString().Split(":");
                        string _data6 = _newdata6[1].Replace("\"", "").Trim();

                        string[] _newdata7 = spd[7].ToString().Split(":");
                        string _data7 = _newdata7[1].Replace("\"", "").Trim();

                        _clib1 = new Clib(_dal.GetConnectionString(_gt.tokan));
                        DataSet ds1 = _clib1.ExecuteProcedures("SeqVal", "TARGET_ACHEVE_ID_SEQ");
                        if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
                        {

                            _TLID = Convert.ToString(ds1.Tables[0].Rows[0][0]);
                            string Insert = "Insert Into TARGET_ACHEVE (TARGET_AID, BRANCH_ID, SAP_ID, COMPANY,PGR_ID,MGR1_ID, VALUE, YEAR, MONTH, USERID, LEDGERTYPEID, ISACTIVE,DELETE_FLAG,MGR_ID)" +
                                     "Values (" +
                                     Convert.ToInt32(_TLID) + "," +
                                     "" + Convert.ToInt32(branchid) + "" + "," +
                                      // Convert.ToInt32(_data1) + "," +
                                      Convert.ToInt32(sapid) + "," +
                                        "'" + Convert.ToString(_data0) + "'" + "," +
                                        // "'" + Convert.ToString(_data2) + "'" + "," +
                                        "'" + Convert.ToString(_data3) + "'" + "," +
                                        "'" + Convert.ToString(_data6) + "'" + "," +
                                      Convert.ToDouble(_data7) + "," +
                                     Convert.ToInt32(_year) + "," +
                                      "'" + Convert.ToString(_month) + "'" + "," +
                                      Convert.ToInt32(_gt.id3) + "," +
                                      Convert.ToInt32(2) + "," +
                                      Convert.ToDouble(1) + "," +
                                      Convert.ToDouble(0) + "," +
                                      "'" + _data4 + "'" +
                                    ")";
                            if (_clib.ExecuteTSQL(Insert) == true)
                            {

                                SuccessFlag = "T";
                                _Return = _cc.Message("s", "Record Save Successfully");

                                //_Return = _cc.Message("s", "Record Save Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _Return = _cc.Message("s", "Error In Record Saving.");
                                break;
                            }
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _Return = _cc.Message("e", "Sequence Not Found");
                            break;
                        }
                    }
                }

                if (SuccessFlag == "T")
                {
                    if (dsdel != null && dsdel.Tables[0].Rows.Count > 0)
                    {
                        for (int j = 0; j < dsdel.Tables[0].Rows.Count; j++)
                        {
                            string UpdateRecords = "Update TARGET_ACHEVE Set" +
                                " DELETE_FLAG=" + Convert.ToDouble(1) +
                                " WHERE TARGET_AID  =" + Convert.ToInt32(dsdel.Tables[0].Rows[j]["TARGET_AID"]);
                            if (_clib.ExecuteTSQL(UpdateRecords) == true)
                            {
                                finalflag = "T";
                            }
                            else
                            {
                                finalflag = "F";
                            }
                        }
                        if (finalflag == "T")
                        {
                            _clib.Commit();
                            _Return = _cc.Message("s", "Record Updated");
                        }
                        else
                        {
                            _clib.RollBack();
                        }

                    }
                    else
                    {
                        finalflag = "T";
                        _clib.Commit();
                        _Return = _cc.Message("s", "Record Updated");
                    }

                }
                else
                {
                    _Return = _cc.Message("e", "Record Not Found");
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
        [Route("TargetMonthReports")]
        public IActionResult TargetMonthReports(pTargetreport _ptva)
        {
            string saveflag = "F", _Return = "F";
            string _fromdate, _todate = "";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mcomptar> objcomptar = new List<mcomptar>();
            List<mtar> objtar = new List<mtar>();
            List<mache> objache = new List<mache>();

            try
            {
                string _jan = "", _feb = "", _mar = "", _apr = "", _may = "", _jun = "", _jul = "", _aug = "", _sep = "", _oct = "", _nov = "", _dec = "", _Company = "", _Branch = "", _MGR1 = "", _MGR = "", _PGR = "", inslabgrpdec = "";
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.querytype);
                oDbUtil.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.UserId);


                DataSet ds1 = new DataSet();
                ds1 = oDbUtil.Execute_StoreProc_DataSet("TargetAchiveReport", _dal.GetConnectionString(_ptva.tokan));
                string BRANCHID = "";
                string SAPID = "";
                string cror = _ptva.CRORE.ToString();
                for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                {
                    BRANCHID += ds1.Tables[0].Rows[i]["BRANCH_ID"] + ",";
                    SAPID += ds1.Tables[0].Rows[i]["SAP_ID"] + ",";
                }
                BRANCHID = BRANCHID.Substring(0, BRANCHID.Length - 1);
                SAPID = SAPID.Substring(0, SAPID.Length - 1);




                DataClass oDbUtils = new DataClass();
                oDbUtils.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
                oDbUtils.AddParameters("@COMPANY", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.company);
                oDbUtils.AddParameters("@MGR1_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.mgr1);
                oDbUtils.AddParameters("@MGR_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.mgr);
                oDbUtils.AddParameters("@PGR_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.pgr);
                oDbUtils.AddParameters("@YEAR", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.year);
                oDbUtils.AddParameters("@Month", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.month);
                oDbUtils.AddParameters("@BranchId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, BRANCHID);
                oDbUtils.AddParameters("@Sapid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, SAPID);
                oDbUtils.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.UserId);
                oDbUtils.AddParameters("@CRORE", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "false");
                oDbUtils.AddParameters("@Quarter", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.quarter);
                oDbUtils.AddParameters("@FilterType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.filtertype);
                DataSet ds = new DataSet();
                ds = oDbUtils.Execute_StoreProc_DataSet("TargetAchiveReport", _dal.GetConnectionString(_ptva.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_ptva.querytype)
                            {

                                case "2":
                                    objtar = new List<mtar>();
                                    objache = new List<mache>();
                                    string _janA, _febA, _marA, _aprA, _mayA, _junA, _julA, _augA, _sepA, _octA, _novA, _decA; /*, _q1A, _q2A,
                                             _q3A, _q4A;*/
                                    string checkflag, slabmonth, inslabgrp, targetvalue, achivementvalue, addflag = "F";
                                    string[] achevementarray = {"_janA",
                                                     "_febA",
                                                     "_marA",
                                                     "_aprA",
                                                     "_mayA",
                                                     "_junA",
                                                     "_julA",
                                                     "_augA",
                                                     "_sepA",
                                                     "_octA",
                                                     "_novA",
                                                     "_decA"
                                                     /*"_q1A",
                                             "_q2A","_q3A","_q4A"*/
                                         };

                                    checkflag = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "";


                                    inslabgrpdec = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "";


                                    switch (_ptva.typedata)
                                    {
                                        case "Company":
                                            _Company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "";
                                            inslabgrpdec = _Company;
                                            _Branch = "";
                                            _MGR1 = "";
                                            _MGR = "";
                                            _PGR = "";
                                            break;
                                        case "Branch":
                                            _Branch = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "";
                                            inslabgrpdec = _Branch;
                                            _Company = "";
                                            _MGR1 = "";
                                            _MGR = "";
                                            _PGR = "";
                                            break;
                                        case "Mgr1":
                                            _MGR1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "";
                                            inslabgrpdec = _MGR1;
                                            _Branch = "";
                                            _Company = "";
                                            _MGR = "";
                                            _PGR = "";
                                            break;
                                        case "Mgr":
                                            _MGR = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "";
                                            inslabgrpdec = _MGR;
                                            _Branch = "";
                                            _MGR1 = "";
                                            _Company = "";
                                            _PGR = "";
                                            break;
                                        case "Pgr":
                                            _PGR = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "";
                                            inslabgrpdec = _PGR;
                                            _Branch = "";
                                            _MGR1 = "";
                                            _MGR = "";
                                            _Company = "";
                                            break;
                                    }

                                    switch (checkflag)
                                    {
                                        case "1":
                                            if (_ptva.CRORE == true)
                                            {
                                                _jan = ds.Tables[0].Columns.Contains("JAN") && ds.Tables[0].Rows[i]["JAN"] != DBNull.Value ?
                                                    Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JAN"]) / 10000000) : "";
                                                _feb = ds.Tables[0].Columns.Contains("FEB") && ds.Tables[0].Rows[i]["FEB"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["FEB"]) / 10000000) : "";
                                                _mar = ds.Tables[0].Columns.Contains("MAR") && ds.Tables[0].Rows[i]["MAR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAR"]) / 10000000) : "";
                                                _apr = ds.Tables[0].Columns.Contains("APR") && ds.Tables[0].Rows[i]["APR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["APR"]) / 10000000) : "";
                                                _may = ds.Tables[0].Columns.Contains("MAY") && ds.Tables[0].Rows[i]["MAY"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAY"]) / 10000000) : "";
                                                _jun = ds.Tables[0].Columns.Contains("JUN") && ds.Tables[0].Rows[i]["JUN"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUN"]) / 10000000) : "";
                                                _jul = ds.Tables[0].Columns.Contains("JUL") && ds.Tables[0].Rows[i]["JUL"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUL"]) / 10000000) : "";
                                                _aug = ds.Tables[0].Columns.Contains("AUG") && ds.Tables[0].Rows[i]["AUG"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["AUG"]) / 10000000) : "";
                                                _sep = ds.Tables[0].Columns.Contains("SEP") && ds.Tables[0].Rows[i]["SEP"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["SEP"]) / 10000000) : "";
                                                _oct = ds.Tables[0].Columns.Contains("OCT") && ds.Tables[0].Rows[i]["OCT"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["OCT"]) / 10000000) : "";
                                                _nov = ds.Tables[0].Columns.Contains("NOV") && ds.Tables[0].Rows[i]["NOV"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["NOV"]) / 10000000) : "";
                                                _dec = ds.Tables[0].Columns.Contains("DEC") && ds.Tables[0].Rows[i]["DEC"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["DEC"]) / 10000000) : "";
                                               /* _q1 = ds.Tables[0].Columns.Contains("Q1") && ds.Tables[0].Rows[i]["Q1"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q1"]) / 10000000) : "";
                                                _q2 = ds.Tables[0].Columns.Contains("Q2") && ds.Tables[0].Rows[i]["Q2"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q2"]) / 10000000) : "";
                                                _q3 = ds.Tables[0].Columns.Contains("Q3") && ds.Tables[0].Rows[i]["Q3"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q3"]) / 10000000) : "";
                                                _q4 = ds.Tables[0].Columns.Contains("Q4") && ds.Tables[0].Rows[i]["Q4"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q4"]) / 10000000) : "";*/


                                            }
                                            else
                                            {
                                                _jan = ds.Tables[0].Columns.Contains("JAN") ? Convert.ToString(ds.Tables[0].Rows[i]["JAN"]) : "";
                                                _feb = ds.Tables[0].Columns.Contains("FEB") ? Convert.ToString(ds.Tables[0].Rows[i]["FEB"]) : "";
                                                _mar = ds.Tables[0].Columns.Contains("MAR") ? Convert.ToString(ds.Tables[0].Rows[i]["MAR"]) : "";
                                                _apr = ds.Tables[0].Columns.Contains("APR") ? Convert.ToString(ds.Tables[0].Rows[i]["APR"]) : "";
                                                _may = ds.Tables[0].Columns.Contains("MAY") ? Convert.ToString(ds.Tables[0].Rows[i]["MAY"]) : "";
                                                _jun = ds.Tables[0].Columns.Contains("JUN") ? Convert.ToString(ds.Tables[0].Rows[i]["JUN"]) : "";
                                                _jul = ds.Tables[0].Columns.Contains("JUL") ? Convert.ToString(ds.Tables[0].Rows[i]["JUL"]) : "";
                                                _aug = ds.Tables[0].Columns.Contains("AUG") ? Convert.ToString(ds.Tables[0].Rows[i]["AUG"]) : "";
                                                _sep = ds.Tables[0].Columns.Contains("SEP") ? Convert.ToString(ds.Tables[0].Rows[i]["SEP"]) : "";
                                                _oct = ds.Tables[0].Columns.Contains("OCT") ? Convert.ToString(ds.Tables[0].Rows[i]["OCT"]) : "";
                                                _nov = ds.Tables[0].Columns.Contains("NOV") ? Convert.ToString(ds.Tables[0].Rows[i]["NOV"]) : "";
                                                _dec = ds.Tables[0].Columns.Contains("DEC") ? Convert.ToString(ds.Tables[0].Rows[i]["DEC"]) : "";
                                             /*   _q1 = ds.Tables[0].Columns.Contains("Q1") ? Convert.ToString(ds.Tables[0].Rows[i]["Q1"]) : "";
                                                _q2 = ds.Tables[0].Columns.Contains("Q2") ? Convert.ToString(ds.Tables[0].Rows[i]["Q2"]) : "";
                                                _q3 = ds.Tables[0].Columns.Contains("Q3") ? Convert.ToString(ds.Tables[0].Rows[i]["Q3"]) : "";
                                                _q4 = ds.Tables[0].Columns.Contains("Q4") ? Convert.ToString(ds.Tables[0].Rows[i]["Q4"]) : "";*/


                                            }


                                            objcomptar.Add(new mcomptar()
                                            {
                                                company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "",
                                                branchname = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "",
                                                mgr1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "",
                                                mgr = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "",
                                                pgr = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "",
                                                year = ds.Tables[0].Columns.Contains("YEAR") ? Convert.ToString(ds.Tables[0].Rows[i]["YEAR"]) : "",
                                                ledgertypeid = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "",
                                                type = ds.Tables[0].Columns.Contains("TYPE") ? Convert.ToString(ds.Tables[0].Rows[i]["TYPE"]) : "",
                                                jan = _jan,
                                                feb = _feb,
                                                mar = _mar,
                                                apr = _apr,
                                                may = _may,
                                                jun = _jun,
                                                jul = _jul,
                                                aug = _aug,
                                                sep = _sep,
                                                oct = _oct,
                                                nov = _nov,
                                                dec = _dec,
                                               /* q1 = _q1,
                                                q2 = _q2,
                                                q3 = _q3,
                                                q4 = _q4,*/

                                            });





                                            break;
                                        case "2":
                                            if (_ptva.CRORE == true)
                                            {
                                                _janA = ds.Tables[0].Columns.Contains("JAN") && ds.Tables[0].Rows[i]["JAN"] != DBNull.Value ?
                                                    Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JAN"]) / 10000000) : "";
                                                _febA = ds.Tables[0].Columns.Contains("FEB") && ds.Tables[0].Rows[i]["FEB"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["FEB"]) / 10000000) : "";
                                                _marA = ds.Tables[0].Columns.Contains("MAR") && ds.Tables[0].Rows[i]["MAR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAR"]) / 10000000) : "";
                                                _aprA = ds.Tables[0].Columns.Contains("APR") && ds.Tables[0].Rows[i]["APR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["APR"]) / 10000000) : "";
                                                _mayA = ds.Tables[0].Columns.Contains("MAY") && ds.Tables[0].Rows[i]["MAY"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAY"]) / 10000000) : "";
                                                _junA = ds.Tables[0].Columns.Contains("JUN") && ds.Tables[0].Rows[i]["JUN"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUN"]) / 10000000) : "";
                                                _julA = ds.Tables[0].Columns.Contains("JUL") && ds.Tables[0].Rows[i]["JUL"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUL"]) / 10000000) : "";
                                                _augA = ds.Tables[0].Columns.Contains("AUG") && ds.Tables[0].Rows[i]["AUG"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["AUG"]) / 10000000) : "";
                                                _sepA = ds.Tables[0].Columns.Contains("SEP") && ds.Tables[0].Rows[i]["SEP"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["SEP"]) / 10000000) : "";
                                                _octA = ds.Tables[0].Columns.Contains("OCT") && ds.Tables[0].Rows[i]["OCT"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["OCT"]) / 10000000) : "";
                                                _novA = ds.Tables[0].Columns.Contains("NOV") && ds.Tables[0].Rows[i]["NOV"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["NOV"]) / 10000000) : "";
                                                _decA = ds.Tables[0].Columns.Contains("DEC") && ds.Tables[0].Rows[i]["DEC"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["DEC"]) / 10000000) : "";
                                                /*_q1A = ds.Tables[0].Columns.Contains("Q1") && ds.Tables[0].Rows[i]["Q1"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q1"]) / 10000000) : "";
                                                _q2A = ds.Tables[0].Columns.Contains("Q2") && ds.Tables[0].Rows[i]["Q2"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q2"]) / 10000000) : "";
                                                _q3A = ds.Tables[0].Columns.Contains("Q3") && ds.Tables[0].Rows[i]["Q3"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q3"]) / 10000000) : "";
                                                _q4A = ds.Tables[0].Columns.Contains("Q4") && ds.Tables[0].Rows[i]["Q4"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q4"]) / 10000000) : "";*/


                                            }
                                            else
                                            {
                                                _janA = ds.Tables[0].Columns.Contains("JAN") ? Convert.ToString(ds.Tables[0].Rows[i]["JAN"]) : "";
                                                _febA = ds.Tables[0].Columns.Contains("FEB") ? Convert.ToString(ds.Tables[0].Rows[i]["FEB"]) : "";
                                                _marA = ds.Tables[0].Columns.Contains("MAR") ? Convert.ToString(ds.Tables[0].Rows[i]["MAR"]) : "";
                                                _aprA = ds.Tables[0].Columns.Contains("APR") ? Convert.ToString(ds.Tables[0].Rows[i]["APR"]) : "";
                                                _mayA = ds.Tables[0].Columns.Contains("MAY") ? Convert.ToString(ds.Tables[0].Rows[i]["MAY"]) : "";
                                                _junA = ds.Tables[0].Columns.Contains("JUN") ? Convert.ToString(ds.Tables[0].Rows[i]["JUN"]) : "";
                                                _julA = ds.Tables[0].Columns.Contains("JUL") ? Convert.ToString(ds.Tables[0].Rows[i]["JUL"]) : "";
                                                _augA = ds.Tables[0].Columns.Contains("AUG") ? Convert.ToString(ds.Tables[0].Rows[i]["AUG"]) : "";
                                                _sepA = ds.Tables[0].Columns.Contains("SEP") ? Convert.ToString(ds.Tables[0].Rows[i]["SEP"]) : "";
                                                _octA = ds.Tables[0].Columns.Contains("OCT") ? Convert.ToString(ds.Tables[0].Rows[i]["OCT"]) : "";
                                                _novA = ds.Tables[0].Columns.Contains("NOV") ? Convert.ToString(ds.Tables[0].Rows[i]["NOV"]) : "";
                                                _decA = ds.Tables[0].Columns.Contains("DEC") ? Convert.ToString(ds.Tables[0].Rows[i]["DEC"]) : "";
                                                /*_q1A = ds.Tables[0].Columns.Contains("Q1") ? Convert.ToString(ds.Tables[0].Rows[i]["Q1"]) : "";
                                                _q2A = ds.Tables[0].Columns.Contains("Q2") ? Convert.ToString(ds.Tables[0].Rows[i]["Q2"]) : "";
                                                _q3A = ds.Tables[0].Columns.Contains("Q3") ? Convert.ToString(ds.Tables[0].Rows[i]["Q3"]) : "";
                                                _q4A = ds.Tables[0].Columns.Contains("Q4") ? Convert.ToString(ds.Tables[0].Rows[i]["Q4"]) : "";*/
                                            }


                                            objcomptar.Add(new mcomptar()
                                            {
                                                company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "",
                                                branchname = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "",
                                                mgr1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "",
                                                mgr = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "",
                                                pgr = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "",
                                                year = ds.Tables[0].Columns.Contains("YEAR") ? Convert.ToString(ds.Tables[0].Rows[i]["YEAR"]) : "",
                                                ledgertypeid = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "",
                                                type = ds.Tables[0].Columns.Contains("TYPE") ? Convert.ToString(ds.Tables[0].Rows[i]["TYPE"]) : "",
                                                jan = _janA,
                                                feb = _febA,
                                                mar = _marA,
                                                apr = _aprA,
                                                may = _mayA,
                                                jun = _junA,
                                                jul = _julA,
                                                aug = _augA,
                                                sep = _sepA,
                                                oct = _octA,
                                                nov = _novA,
                                                dec = _decA,
                                                /*q1 = _q1A,
                                                q2 = _q2A,
                                                q3 = _q3A,
                                                q4 = _q4A,*/

                                            });



                                           /* if (_ptva.id == true)
                                            {*/
                                                objtar.Add(new mtar()
                                                {
                                                    month = "jan",
                                                    type = "T",
                                                    value = _jan,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "feb",
                                                    type = "T",
                                                    value = _feb,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "mar",
                                                    type = "T",
                                                    value = _mar,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "apr",
                                                    type = "T",
                                                    value = _apr,

                                                });

                                                objtar.Add(new mtar()
                                                {
                                                    month = "may",
                                                    type = "T",
                                                    value = _may,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "jun",
                                                    type = "T",
                                                    value = _jun,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "jul",
                                                    type = "T",
                                                    value = _jul,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "aug",
                                                    type = "T",
                                                    value = _aug,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "sep",
                                                    type = "T",
                                                    value = _sep,

                                                });

                                                objtar.Add(new mtar()
                                                {
                                                    month = "oct",
                                                    type = "T",
                                                    value = _oct,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "nov",
                                                    type = "T",
                                                    value = _nov,

                                                });
                                                objtar.Add(new mtar()
                                                {
                                                    month = "dec",
                                                    type = "T",
                                                    value = _dec,

                                                });
                                            /*}
                                            else
                                            {
                                                switch (_ptva.quarter)
                                                {
                                                    case "1":

                                                        objtar.Add(new mtar()
                                                        {
                                                            month = "q1",
                                                            type = "T",
                                                            value = _q1,

                                                        });
                                                        break;
                                                    case "2":
                                                        objtar.Add(new mtar()
                                                        {
                                                            month = "q2",
                                                            type = "T",
                                                            value = _q2,

                                                        });
                                                        break;
                                                    case "3":
                                                        objtar.Add(new mtar()
                                                        {
                                                            month = "q3",
                                                            type = "T",
                                                            value = _q3,

                                                        });
                                                        break;
                                                    case "4":
                                                        objtar.Add(new mtar()
                                                        {
                                                            month = "q4",
                                                            type = "T",
                                                            value = _q4,

                                                        });
                                                        break;
                                                }








                                            }*/

                                         /*   if (_ptva.id == true)
                                            {*/
                                                //----------------------------
                                                objache.Add(new mache()
                                                {
                                                    month = "jan",
                                                    type = "A",
                                                    value = _janA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "feb",
                                                    type = "A",
                                                    value = _febA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "mar",
                                                    type = "A",
                                                    value = _marA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "apr",
                                                    type = "A",
                                                    value = _aprA,

                                                });

                                                objache.Add(new mache()
                                                {
                                                    month = "may",
                                                    type = "A",
                                                    value = _mayA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "jun",
                                                    type = "A",
                                                    value = _junA,

                                                });

                                                objache.Add(new mache()
                                                {
                                                    month = "jul",
                                                    type = "A",
                                                    value = _julA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "aug",
                                                    type = "A",
                                                    value = _augA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "sep",
                                                    type = "A",
                                                    value = _sepA,

                                                });

                                                objache.Add(new mache()
                                                {
                                                    month = "oct",
                                                    type = "A",
                                                    value = _octA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "nov",
                                                    type = "A",
                                                    value = _novA,

                                                });
                                                objache.Add(new mache()
                                                {
                                                    month = "dec",
                                                    type = "A",
                                                    value = _decA,

                                                });

                                           /* }
                                            else
                                            {
                                                switch (_ptva.quarter)
                                                {

                                                    case "1":
                                                        objache.Add(new mache()
                                                        {
                                                            month = "q1",
                                                            type = "A",
                                                            value = _q1A,

                                                        });
                                                        break;
                                                    case "2":
                                                        objache.Add(new mache()
                                                        {
                                                            month = "q2",
                                                            type = "A",
                                                            value = _q2A,

                                                        });
                                                        break;
                                                    case "3":
                                                        objache.Add(new mache()
                                                        {
                                                            month = "q3",
                                                            type = "A",
                                                            value = _q3A,

                                                        });
                                                        break;
                                                    case "4":
                                                        objache.Add(new mache()
                                                        {
                                                            month = "q4",
                                                            type = "A",
                                                            value = _q4A,

                                                        });
                                                        break;
                                                }





                                            }
*/

                                            for (int k = 0; k < objtar.Count; k++)
                                            {
                                                if (objtar[k].value == null || objtar[k].value == "")
                                                {

                                                }
                                                else
                                                {
                                                    for (int l = 0; l < objache.Count; l++)
                                                    {
                                                        if (objtar[k].month == objache[l].month)
                                                        {

                                                            if (objache[l].value == null || objache[l].value == "")
                                                            {

                                                            }
                                                            else
                                                            {


                                                                DataClass oDbUtils1 = new DataClass();
                                                                oDbUtils1.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
                                                                oDbUtils1.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.useremail);//"ashok.advani@rptechindia.com");
                                                                oDbUtils1.AddParameters("@YEAR", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.year);
                                                                oDbUtils1.AddParameters("@Month", DBUtilDBType.Varchar, DBUtilDirection.In, 100,
                                                               objache[l].month.ToUpper());
                                                                oDbUtils1.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.typedata);
                                                                oDbUtils1.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, inslabgrpdec);

                                                                oDbUtils1.AddParameters("@TargetValue", DBUtilDBType.Numeric, DBUtilDirection.In, 100, Convert.ToDouble(objtar[k].value));
                                                                oDbUtils1.AddParameters("@achivementvalue", DBUtilDBType.Numeric, DBUtilDirection.In, 100, Convert.ToDouble(objache[l].value));
                                                                DataSet dsinc = new DataSet();
                                                                dsinc = oDbUtils1.Execute_StoreProc_DataSet("TargetIncentiveReport", _dal.GetConnectionString(_ptva.tokan));
                                                                if (dsinc != null)
                                                                {
                                                                    if (dsinc.Tables[0].Rows.Count > 0)
                                                                    {

                                                                        for (int j = 0; j < dsinc.Tables[0].Rows.Count; j++)
                                                                        {
                                                                            string trmpmonth = objache[l].month.ToString().ToUpper();
                                                                            string _datamonth = Convert.ToString(dsinc.Tables[0].Rows[j]["SLAB_MONTH"]).ToUpper();
                                                                            string _incvalue = "0";

                                                                            if (trmpmonth == _datamonth)
                                                                            {
                                                                                _incvalue = Convert.ToString(dsinc.Tables[0].Rows[0]["IN_SLAB_VALUE_PER_DISPLAY"]);
                                                                            }

                                                                            // build object with values set month-wise

                                                                            if (trmpmonth == _datamonth)
                                                                            {
                                                                                if (!string.IsNullOrEmpty(_incvalue) && _incvalue != "0")
                                                                                {

                                                                                    objcomptar.Add(new mcomptar()
                                                                                    {
                                                                                        company = _Company,
                                                                                        branchname = _Branch,
                                                                                        mgr1 = _MGR1,
                                                                                        mgr = _MGR,
                                                                                        pgr = _PGR,
                                                                                        year = _ptva.year,
                                                                                        ledgertypeid = "3",
                                                                                        type = "I",

                                                                                        jan = (trmpmonth == "JAN") ? _incvalue : "",
                                                                                        feb = (trmpmonth == "FEB") ? _incvalue : "",
                                                                                        mar = (trmpmonth == "MAR") ? _incvalue : "",
                                                                                        apr = (trmpmonth == "APR") ? _incvalue : "",
                                                                                        may = (trmpmonth == "MAY") ? _incvalue : "",
                                                                                        jun = (trmpmonth == "JUN") ? _incvalue : "",
                                                                                        jul = (trmpmonth == "JUL") ? _incvalue : "",
                                                                                        aug = (trmpmonth == "AUG") ? _incvalue : "",
                                                                                        sep = (trmpmonth == "SEP") ? _incvalue : "",
                                                                                        oct = (trmpmonth == "OCT") ? _incvalue : "",
                                                                                        nov = (trmpmonth == "NOV") ? _incvalue : "",
                                                                                        dec = (trmpmonth == "DEC") ? _incvalue : "",

                                                                                        /*q1 = (trmpmonth == "Q1") ? _incvalue : "",
                                                                                        q2 = (trmpmonth == "Q2") ? _incvalue : "",
                                                                                        q3 = (trmpmonth == "Q3") ? _incvalue : "",
                                                                                        q4 = (trmpmonth == "Q4") ? _incvalue : "",*/


                                                                                    });
                                                                                }

                                                                            }
                                                                        }


                                                                    }
                                                                }








                                                            }
                                                        }

                                                    }





                                                }
                                            }


                                            break;



                                    }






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
                    _Return = _cc.Message("e", " Record Not Found");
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
            var response = (object)null;
            if (saveflag == "T")
            {
                switch (_ptva.querytype)
                {

                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objcomptar,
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



        #region
        /* [HttpPost]
         [Route("TargetQuarterReports")]
         public IActionResult TargetQuarterReports(pTargetreport _ptva)
         {
             string saveflag = "F", _Return = "F";
             string _fromdate, _todate = "";
             DataTable dtmm = new DataTable();
             Helper.Dal _dal = new Helper.Dal();
             globalservices.CommanClass _cc = new CommanClass();
             List<mcomptar> objcomptar = new List<mcomptar>();
             List<mtar> objtar = new List<mtar>();
             List<mache> objache = new List<mache>();

             try
             {
                 string _q1 = "", _q2 = "", _q3 = "", _q4 = "", _Company = "", _Branch = "", _MGR1 = "", _MGR = "", _PGR = "", inslabgrpdec = "";
                 DataClass oDbUtil = new DataClass();

                 oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.querytype);
                 oDbUtil.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.UserId);


                 DataSet ds1 = new DataSet();
                 ds1 = oDbUtil.Execute_StoreProc_DataSet("TargetAchiveReport", _dal.GetConnectionString(_ptva.tokan));
                 string BRANCHID = "";
                 string SAPID = "";
                 string cror = _ptva.CRORE.ToString();
                 for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                 {
                     BRANCHID += ds1.Tables[0].Rows[i]["BRANCH_ID"] + ",";
                     SAPID += ds1.Tables[0].Rows[i]["SAP_ID"] + ",";
                 }
                 BRANCHID = BRANCHID.Substring(0, BRANCHID.Length - 1);
                 SAPID = SAPID.Substring(0, SAPID.Length - 1);




                 DataClass oDbUtils = new DataClass();
                 oDbUtils.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
                 oDbUtils.AddParameters("@COMPANY", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.company);
                 oDbUtils.AddParameters("@MGR1_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.mgr1);
                 oDbUtils.AddParameters("@MGR_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.mgr);
                 oDbUtils.AddParameters("@PGR_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.pgr);
                 oDbUtils.AddParameters("@YEAR", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.year);
                 oDbUtils.AddParameters("@Month", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.month);
                 oDbUtils.AddParameters("@BranchId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, BRANCHID);
                 oDbUtils.AddParameters("@Sapid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, SAPID);
                 oDbUtils.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.UserId);
                 oDbUtils.AddParameters("@CRORE", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "false");
                 oDbUtils.AddParameters("@Quarter", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.quarter);
                 oDbUtils.AddParameters("@FilterType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.filtertype);
                 DataSet ds = new DataSet();
                 ds = oDbUtils.Execute_StoreProc_DataSet("TargetAchiveReport", _dal.GetConnectionString(_ptva.tokan));
                 if (ds != null)
                 {
                     if (ds.Tables[0].Rows.Count > 0)
                     {
                         for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                         {
                             switch (_ptva.querytype)
                             {

                                 case "2":
                                     objtar = new List<mtar>();
                                     objache = new List<mache>();
                                     string  _q1A, _q2A,_q3A, _q4A;
                                     string checkflag, slabmonth, inslabgrp, targetvalue, achivementvalue, addflag = "F";
                                     string[] achevementarray = {"_q1A", "_q2A","_q3A","_q4A" };
                                     checkflag = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "";
                                     switch (_ptva.typedata)
                                     {
                                         case "Company":
                                             _Company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "";
                                             inslabgrpdec = _Company;
                                             _Branch = "";
                                             _MGR1 = "";
                                             _MGR = "";
                                             _PGR = "";
                                             break;
                                         case "Branch":
                                             _Branch = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "";
                                             inslabgrpdec = _Branch;
                                             _Company = "";
                                             _MGR1 = "";
                                             _MGR = "";
                                             _PGR = "";
                                             break;
                                         case "Mgr1":
                                             _MGR1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "";
                                             inslabgrpdec = _MGR1;
                                             _Branch = "";
                                             _Company = "";
                                             _MGR = "";
                                             _PGR = "";
                                             break;
                                         case "Mgr":
                                             _MGR = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "";
                                             inslabgrpdec = _MGR;
                                             _Branch = "";
                                             _MGR1 = "";
                                             _Company = "";
                                             _PGR = "";
                                             break;
                                         case "Pgr":
                                             _PGR = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "";
                                             inslabgrpdec = _PGR;
                                             _Branch = "";
                                             _MGR1 = "";
                                             _MGR = "";
                                             _Company = "";
                                             break;
                                     }

                                     switch (checkflag)
                                     {
                                         case "1":
                                             if (_ptva.CRORE == true)
                                             {

                                                 _q1 = ds.Tables[0].Columns.Contains("Q1") && ds.Tables[0].Rows[i]["Q1"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q1"]) / 10000000) : "";
                                                 _q2 = ds.Tables[0].Columns.Contains("Q2") && ds.Tables[0].Rows[i]["Q2"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q2"]) / 10000000) : "";
                                                 _q3 = ds.Tables[0].Columns.Contains("Q3") && ds.Tables[0].Rows[i]["Q3"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q3"]) / 10000000) : "";
                                                 _q4 = ds.Tables[0].Columns.Contains("Q4") && ds.Tables[0].Rows[i]["Q4"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q4"]) / 10000000) : "";


                                             }
                                             else
                                             {

                                                 _q1 = ds.Tables[0].Columns.Contains("Q1") ? Convert.ToString(ds.Tables[0].Rows[i]["Q1"]) : "";
                                                 _q2 = ds.Tables[0].Columns.Contains("Q2") ? Convert.ToString(ds.Tables[0].Rows[i]["Q2"]) : "";
                                                 _q3 = ds.Tables[0].Columns.Contains("Q3") ? Convert.ToString(ds.Tables[0].Rows[i]["Q3"]) : "";
                                                 _q4 = ds.Tables[0].Columns.Contains("Q4") ? Convert.ToString(ds.Tables[0].Rows[i]["Q4"]) : "";


                                             }


                                             objcomptar.Add(new mcomptar()
                                             {
                                                 company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "",
                                                 branchname = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "",
                                                 mgr1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "",
                                                 mgr = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "",
                                                 pgr = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "",
                                                 year = ds.Tables[0].Columns.Contains("YEAR") ? Convert.ToString(ds.Tables[0].Rows[i]["YEAR"]) : "",
                                                 ledgertypeid = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "",
                                                 type = ds.Tables[0].Columns.Contains("TYPE") ? Convert.ToString(ds.Tables[0].Rows[i]["TYPE"]) : "",

                                                 q1 = _q1,
                                                 q2 = _q2,
                                                 q3 = _q3,
                                                 q4 = _q4,

                                             });





                                             break;
                                         case "2":
                                             if (_ptva.CRORE == true)
                                             {

                                                 _q1A = ds.Tables[0].Columns.Contains("Q1") && ds.Tables[0].Rows[i]["Q1"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q1"]) / 10000000) : "";
                                                 _q2A = ds.Tables[0].Columns.Contains("Q2") && ds.Tables[0].Rows[i]["Q2"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q2"]) / 10000000) : "";
                                                 _q3A = ds.Tables[0].Columns.Contains("Q3") && ds.Tables[0].Rows[i]["Q3"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q3"]) / 10000000) : "";
                                                 _q4A = ds.Tables[0].Columns.Contains("Q4") && ds.Tables[0].Rows[i]["Q4"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q4"]) / 10000000) : "";


                                             }
                                             else
                                             {

                                                 _q1A = ds.Tables[0].Columns.Contains("Q1") ? Convert.ToString(ds.Tables[0].Rows[i]["Q1"]) : "";
                                                 _q2A = ds.Tables[0].Columns.Contains("Q2") ? Convert.ToString(ds.Tables[0].Rows[i]["Q2"]) : "";
                                                 _q3A = ds.Tables[0].Columns.Contains("Q3") ? Convert.ToString(ds.Tables[0].Rows[i]["Q3"]) : "";
                                                 _q4A = ds.Tables[0].Columns.Contains("Q4") ? Convert.ToString(ds.Tables[0].Rows[i]["Q4"]) : "";
                                             }


                                             objcomptar.Add(new mcomptar()
                                             {
                                                 company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "",
                                                 branchname = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "",
                                                 mgr1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "",
                                                 mgr = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "",
                                                 pgr = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "",
                                                 year = ds.Tables[0].Columns.Contains("YEAR") ? Convert.ToString(ds.Tables[0].Rows[i]["YEAR"]) : "",
                                                 ledgertypeid = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "",
                                                 type = ds.Tables[0].Columns.Contains("TYPE") ? Convert.ToString(ds.Tables[0].Rows[i]["TYPE"]) : "",

                                                 q1 = _q1A,
                                                 q2 = _q2A,
                                                 q3 = _q3A,
                                                 q4 = _q4A,

                                             });




                                                         objtar.Add(new mtar()
                                                         {
                                                             month = "q1",
                                                             type = "T",
                                                             value = _q1,

                                                         });

                                                         objtar.Add(new mtar()
                                                         {
                                                             month = "q2",
                                                             type = "T",
                                                             value = _q2,

                                                         });

                                                         objtar.Add(new mtar()
                                                         {
                                                             month = "q3",
                                                             type = "T",
                                                             value = _q3,

                                                         });

                                                         objtar.Add(new mtar()
                                                         {
                                                             month = "q4",
                                                             type = "T",
                                                             value = _q4,

                                                         });




                                             //----------------------------




                                                          objache.Add(new mache()
                                                          {
                                                              month = "q1",
                                                              type = "A",
                                                              value = _q1A,

                                                          });

                                                          objache.Add(new mache()
                                                          {
                                                              month = "q2",
                                                              type = "A",
                                                              value = _q2A,

                                                          });

                                                          objache.Add(new mache()
                                                          {
                                                              month = "q3",
                                                              type = "A",
                                                              value = _q3A,

                                                          });

                                                          objache.Add(new mache()
                                                          {
                                                              month = "q4",
                                                              type = "A",
                                                              value = _q4A,

                                                          });




                                             for (int k = 0; k < objtar.Count; k++)
                                             {
                                                 if (objtar[k].value == null || objtar[k].value == "")
                                                 {

                                                 }
                                                 else
                                                 {
                                                     for (int l = 0; l < objache.Count; l++)
                                                     {
                                                         if (objtar[k].month == objache[l].month)
                                                         {

                                                             if (objache[l].value == null || objache[l].value == "")
                                                             {

                                                             }
                                                             else
                                                             {


                                                                 DataClass oDbUtils1 = new DataClass();
                                                                 oDbUtils1.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
                                                                 oDbUtils1.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.useremail);//"ashok.advani@rptechindia.com");
                                                                 oDbUtils1.AddParameters("@YEAR", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.year);
                                                                 oDbUtils1.AddParameters("@Month", DBUtilDBType.Varchar, DBUtilDirection.In, 100,
                                                                objache[l].month.ToUpper());
                                                                 oDbUtils1.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.typedata);
                                                                 oDbUtils1.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, inslabgrpdec);

                                                                 oDbUtils1.AddParameters("@TargetValue", DBUtilDBType.Varchar, DBUtilDirection.In, 100, objtar[k].value);
                                                                 oDbUtils1.AddParameters("@achivementvalue", DBUtilDBType.Varchar, DBUtilDirection.In, 100, objache[l].value);
                                                                 DataSet dsinc = new DataSet();
                                                                 dsinc = oDbUtils1.Execute_StoreProc_DataSet("TargetIncentiveReport", _dal.GetConnectionString(_ptva.tokan));
                                                                 if (dsinc != null)
                                                                 {
                                                                     if (dsinc.Tables[0].Rows.Count > 0)
                                                                     {

                                                                         for (int j = 0; j < dsinc.Tables[0].Rows.Count; j++)
                                                                         {
                                                                             string trmpmonth = objache[l].month.ToString().ToUpper();
                                                                             string _datamonth = Convert.ToString(dsinc.Tables[0].Rows[j]["SLAB_MONTH"]).ToUpper();
                                                                             string _incvalue = "0";

                                                                             if (trmpmonth == _datamonth)
                                                                             {
                                                                                 _incvalue = Convert.ToString(dsinc.Tables[0].Rows[0]["IN_SLAB_VALUE_PER_DISPLAY"]);
                                                                             }

                                                                             // build object with values set month-wise

                                                                             if (trmpmonth == _datamonth)
                                                                             {
                                                                                 if (!string.IsNullOrEmpty(_incvalue) && _incvalue != "0")
                                                                                 {

                                                                                     objcomptar.Add(new mcomptar()
                                                                                     {
                                                                                         company = _Company,
                                                                                         branchname = _Branch,
                                                                                         mgr1 = _MGR1,
                                                                                         mgr = _MGR,
                                                                                         pgr = _PGR,
                                                                                         year = _ptva.year,
                                                                                         ledgertypeid = "3",
                                                                                         type = "I",



                                                                                         q1 = (trmpmonth == "Q1") ? _incvalue : "",
                                                                                         q2 = (trmpmonth == "Q2") ? _incvalue : "",
                                                                                         q3 = (trmpmonth == "Q3") ? _incvalue : "",
                                                                                         q4 = (trmpmonth == "Q4") ? _incvalue : "",


                                                                                     });
                                                                                 }

                                                                             }
                                                                         }


                                                                     }
                                                                 }








                                                             }
                                                         }

                                                     }





                                                 }
                                             }


                                             break;



                                     }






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
                     _Return = _cc.Message("e", " Record Not Found");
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
             var response = (object)null;
             if (saveflag == "T")
             {
                 switch (_ptva.querytype)
                 {

                     case "2":
                         response = new
                         {
                             Success = true,
                             Responsedata = objcomptar,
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
         }*/
        #endregion

        [HttpPost]
        [Route("TargetQuarterReports")]
        public IActionResult TargetQuarterReports(pTargetreport _ptva)
        {
            string saveflag = "F", _Return = "F";
            string _fromdate, _todate = "";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mcomptar> objcomptar = new List<mcomptar>();
            List<mtar> objtar = new List<mtar>();
            List<mache> objache = new List<mache>();

            try
            {
                string /*_jan = "", _feb = "", _mar = "", _apr = "", _may = "", _jun = "", _jul = "", _aug = "", _sep = "", _oct = "", _nov = "", _dec = "",*/ _Company = "", _Branch = "", _MGR1 = "", _MGR = "", _PGR = "", inslabgrpdec = "", _q1 = "", _q2 = "", _q3 = "", _q4 = "";
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.querytype);
                oDbUtil.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _ptva.UserId);


                DataSet ds1 = new DataSet();
                ds1 = oDbUtil.Execute_StoreProc_DataSet("TargetAchiveReport", _dal.GetConnectionString(_ptva.tokan));
                string BRANCHID = "";
                string SAPID = "";
                string cror = _ptva.CRORE.ToString();
                for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                {
                    BRANCHID += ds1.Tables[0].Rows[i]["BRANCH_ID"] + ",";
                    SAPID += ds1.Tables[0].Rows[i]["SAP_ID"] + ",";
                }
                BRANCHID = BRANCHID.Substring(0, BRANCHID.Length - 1);
                SAPID = SAPID.Substring(0, SAPID.Length - 1);




                DataClass oDbUtils = new DataClass();
                oDbUtils.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
                oDbUtils.AddParameters("@COMPANY", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.company);
                oDbUtils.AddParameters("@MGR1_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.mgr1);
                oDbUtils.AddParameters("@MGR_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.mgr);
                oDbUtils.AddParameters("@PGR_ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.pgr);
                oDbUtils.AddParameters("@YEAR", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.year);
                oDbUtils.AddParameters("@Month", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.month);
                oDbUtils.AddParameters("@BranchId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, BRANCHID);
                oDbUtils.AddParameters("@Sapid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, SAPID);
                oDbUtils.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.UserId);
                oDbUtils.AddParameters("@CRORE", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "false");
                oDbUtils.AddParameters("@Quarter", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.quarter);
                oDbUtils.AddParameters("@FilterType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.filtertype);
                DataSet ds = new DataSet();
                ds = oDbUtils.Execute_StoreProc_DataSet("TargetAchiveReport", _dal.GetConnectionString(_ptva.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_ptva.querytype)
                            {

                                case "2":
                                    objtar = new List<mtar>();
                                    objache = new List<mache>();
                                    string  _q1A, _q2A,
                                             _q3A, _q4A;
                                    string checkflag, slabmonth, inslabgrp, targetvalue, achivementvalue, addflag = "F";
                                    string[] achevementarray = {
                                                     "_q1A",
                                             "_q2A","_q3A","_q4A"
                                         };

                                    checkflag = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "";


                                    inslabgrpdec = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "";


                                    switch (_ptva.typedata)
                                    {
                                        case "Company":
                                            _Company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "";
                                            inslabgrpdec = _Company;
                                            _Branch = "";
                                            _MGR1 = "";
                                            _MGR = "";
                                            _PGR = "";
                                            break;
                                        case "Branch":
                                            _Branch = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "";
                                            inslabgrpdec = _Branch;
                                            _Company = "";
                                            _MGR1 = "";
                                            _MGR = "";
                                            _PGR = "";
                                            break;
                                        case "Mgr1":
                                            _MGR1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "";
                                            inslabgrpdec = _MGR1;
                                            _Branch = "";
                                            _Company = "";
                                            _MGR = "";
                                            _PGR = "";
                                            break;
                                        case "Mgr":
                                            _MGR = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "";
                                            inslabgrpdec = _MGR;
                                            _Branch = "";
                                            _MGR1 = "";
                                            _Company = "";
                                            _PGR = "";
                                            break;
                                        case "Pgr":
                                            _PGR = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "";
                                            inslabgrpdec = _PGR;
                                            _Branch = "";
                                            _MGR1 = "";
                                            _MGR = "";
                                            _Company = "";
                                            break;
                                    }

                                    switch (checkflag)
                                    {
                                        case "1":
                                            if (_ptva.CRORE == true)
                                            {
                                                /* _jan = ds.Tables[0].Columns.Contains("JAN") && ds.Tables[0].Rows[i]["JAN"] != DBNull.Value ?
                                                     Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JAN"]) / 10000000) : "";
                                                 _feb = ds.Tables[0].Columns.Contains("FEB") && ds.Tables[0].Rows[i]["FEB"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["FEB"]) / 10000000) : "";
                                                 _mar = ds.Tables[0].Columns.Contains("MAR") && ds.Tables[0].Rows[i]["MAR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAR"]) / 10000000) : "";
                                                 _apr = ds.Tables[0].Columns.Contains("APR") && ds.Tables[0].Rows[i]["APR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["APR"]) / 10000000) : "";
                                                 _may = ds.Tables[0].Columns.Contains("MAY") && ds.Tables[0].Rows[i]["MAY"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAY"]) / 10000000) : "";
                                                 _jun = ds.Tables[0].Columns.Contains("JUN") && ds.Tables[0].Rows[i]["JUN"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUN"]) / 10000000) : "";
                                                 _jul = ds.Tables[0].Columns.Contains("JUL") && ds.Tables[0].Rows[i]["JUL"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUL"]) / 10000000) : "";
                                                 _aug = ds.Tables[0].Columns.Contains("AUG") && ds.Tables[0].Rows[i]["AUG"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["AUG"]) / 10000000) : "";
                                                 _sep = ds.Tables[0].Columns.Contains("SEP") && ds.Tables[0].Rows[i]["SEP"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["SEP"]) / 10000000) : "";
                                                 _oct = ds.Tables[0].Columns.Contains("OCT") && ds.Tables[0].Rows[i]["OCT"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["OCT"]) / 10000000) : "";
                                                 _nov = ds.Tables[0].Columns.Contains("NOV") && ds.Tables[0].Rows[i]["NOV"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["NOV"]) / 10000000) : "";
                                                 _dec = ds.Tables[0].Columns.Contains("DEC") && ds.Tables[0].Rows[i]["DEC"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["DEC"]) / 10000000) : "";*/
                                                _q1 = ds.Tables[0].Columns.Contains("Q1") && ds.Tables[0].Rows[i]["Q1"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q1"]) / 10000000) : "";
                                                _q2 = ds.Tables[0].Columns.Contains("Q2") && ds.Tables[0].Rows[i]["Q2"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q2"]) / 10000000) : "";
                                                _q3 = ds.Tables[0].Columns.Contains("Q3") && ds.Tables[0].Rows[i]["Q3"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q3"]) / 10000000) : "";
                                                _q4 = ds.Tables[0].Columns.Contains("Q4") && ds.Tables[0].Rows[i]["Q4"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q4"]) / 10000000) : "";


                                            }
                                            else
                                            {
                                           /*     _jan = ds.Tables[0].Columns.Contains("JAN") ? Convert.ToString(ds.Tables[0].Rows[i]["JAN"]) : "";
                                                _feb = ds.Tables[0].Columns.Contains("FEB") ? Convert.ToString(ds.Tables[0].Rows[i]["FEB"]) : "";
                                                _mar = ds.Tables[0].Columns.Contains("MAR") ? Convert.ToString(ds.Tables[0].Rows[i]["MAR"]) : "";
                                                _apr = ds.Tables[0].Columns.Contains("APR") ? Convert.ToString(ds.Tables[0].Rows[i]["APR"]) : "";
                                                _may = ds.Tables[0].Columns.Contains("MAY") ? Convert.ToString(ds.Tables[0].Rows[i]["MAY"]) : "";
                                                _jun = ds.Tables[0].Columns.Contains("JUN") ? Convert.ToString(ds.Tables[0].Rows[i]["JUN"]) : "";
                                                _jul = ds.Tables[0].Columns.Contains("JUL") ? Convert.ToString(ds.Tables[0].Rows[i]["JUL"]) : "";
                                                _aug = ds.Tables[0].Columns.Contains("AUG") ? Convert.ToString(ds.Tables[0].Rows[i]["AUG"]) : "";
                                                _sep = ds.Tables[0].Columns.Contains("SEP") ? Convert.ToString(ds.Tables[0].Rows[i]["SEP"]) : "";
                                                _oct = ds.Tables[0].Columns.Contains("OCT") ? Convert.ToString(ds.Tables[0].Rows[i]["OCT"]) : "";
                                                _nov = ds.Tables[0].Columns.Contains("NOV") ? Convert.ToString(ds.Tables[0].Rows[i]["NOV"]) : "";
                                                _dec = ds.Tables[0].Columns.Contains("DEC") ? Convert.ToString(ds.Tables[0].Rows[i]["DEC"]) : "";*/
                                                _q1 = ds.Tables[0].Columns.Contains("Q1") ? Convert.ToString(ds.Tables[0].Rows[i]["Q1"]) : "";
                                                _q2 = ds.Tables[0].Columns.Contains("Q2") ? Convert.ToString(ds.Tables[0].Rows[i]["Q2"]) : "";
                                                _q3 = ds.Tables[0].Columns.Contains("Q3") ? Convert.ToString(ds.Tables[0].Rows[i]["Q3"]) : "";
                                                _q4 = ds.Tables[0].Columns.Contains("Q4") ? Convert.ToString(ds.Tables[0].Rows[i]["Q4"]) : "";


                                            }


                                            objcomptar.Add(new mcomptar()
                                            {
                                                company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "",
                                                branchname = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "",
                                                mgr1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "",
                                                mgr = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "",
                                                pgr = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "",
                                                year = ds.Tables[0].Columns.Contains("YEAR") ? Convert.ToString(ds.Tables[0].Rows[i]["YEAR"]) : "",
                                                ledgertypeid = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "",
                                                type = ds.Tables[0].Columns.Contains("TYPE") ? Convert.ToString(ds.Tables[0].Rows[i]["TYPE"]) : "",
                                                /*jan = _jan,
                                                feb = _feb,
                                                mar = _mar,
                                                apr = _apr,
                                                may = _may,
                                                jun = _jun,
                                                jul = _jul,
                                                aug = _aug,
                                                sep = _sep,
                                                oct = _oct,
                                                nov = _nov,
                                                dec = _dec,*/
                                                q1 = _q1,
                                                q2 = _q2,
                                                q3 = _q3,
                                                q4 = _q4,

                                            });





                                            break;
                                        case "2":
                                            if (_ptva.CRORE == true)
                                            {
                                                /*_janA = ds.Tables[0].Columns.Contains("JAN") && ds.Tables[0].Rows[i]["JAN"] != DBNull.Value ?
                                                    Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JAN"]) / 10000000) : "";
                                                _febA = ds.Tables[0].Columns.Contains("FEB") && ds.Tables[0].Rows[i]["FEB"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["FEB"]) / 10000000) : "";
                                                _marA = ds.Tables[0].Columns.Contains("MAR") && ds.Tables[0].Rows[i]["MAR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAR"]) / 10000000) : "";
                                                _aprA = ds.Tables[0].Columns.Contains("APR") && ds.Tables[0].Rows[i]["APR"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["APR"]) / 10000000) : "";
                                                _mayA = ds.Tables[0].Columns.Contains("MAY") && ds.Tables[0].Rows[i]["MAY"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["MAY"]) / 10000000) : "";
                                                _junA = ds.Tables[0].Columns.Contains("JUN") && ds.Tables[0].Rows[i]["JUN"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUN"]) / 10000000) : "";
                                                _julA = ds.Tables[0].Columns.Contains("JUL") && ds.Tables[0].Rows[i]["JUL"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["JUL"]) / 10000000) : "";
                                                _augA = ds.Tables[0].Columns.Contains("AUG") && ds.Tables[0].Rows[i]["AUG"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["AUG"]) / 10000000) : "";
                                                _sepA = ds.Tables[0].Columns.Contains("SEP") && ds.Tables[0].Rows[i]["SEP"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["SEP"]) / 10000000) : "";
                                                _octA = ds.Tables[0].Columns.Contains("OCT") && ds.Tables[0].Rows[i]["OCT"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["OCT"]) / 10000000) : "";
                                                _novA = ds.Tables[0].Columns.Contains("NOV") && ds.Tables[0].Rows[i]["NOV"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["NOV"]) / 10000000) : "";
                                                _decA = ds.Tables[0].Columns.Contains("DEC") && ds.Tables[0].Rows[i]["DEC"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["DEC"]) / 10000000) : "";*/
                                                _q1A = ds.Tables[0].Columns.Contains("Q1") && ds.Tables[0].Rows[i]["Q1"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q1"]) / 10000000) : "";
                                                _q2A = ds.Tables[0].Columns.Contains("Q2") && ds.Tables[0].Rows[i]["Q2"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q2"]) / 10000000) : "";
                                                _q3A = ds.Tables[0].Columns.Contains("Q3") && ds.Tables[0].Rows[i]["Q3"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q3"]) / 10000000) : "";
                                                _q4A = ds.Tables[0].Columns.Contains("Q4") && ds.Tables[0].Rows[i]["Q4"] != DBNull.Value ? Convert.ToString(Convert.ToDouble(ds.Tables[0].Rows[i]["Q4"]) / 10000000) : "";


                                            }
                                            else
                                            {
                                                /*  _janA = ds.Tables[0].Columns.Contains("JAN") ? Convert.ToString(ds.Tables[0].Rows[i]["JAN"]) : "";
                                                  _febA = ds.Tables[0].Columns.Contains("FEB") ? Convert.ToString(ds.Tables[0].Rows[i]["FEB"]) : "";
                                                  _marA = ds.Tables[0].Columns.Contains("MAR") ? Convert.ToString(ds.Tables[0].Rows[i]["MAR"]) : "";
                                                  _aprA = ds.Tables[0].Columns.Contains("APR") ? Convert.ToString(ds.Tables[0].Rows[i]["APR"]) : "";
                                                  _mayA = ds.Tables[0].Columns.Contains("MAY") ? Convert.ToString(ds.Tables[0].Rows[i]["MAY"]) : "";
                                                  _junA = ds.Tables[0].Columns.Contains("JUN") ? Convert.ToString(ds.Tables[0].Rows[i]["JUN"]) : "";
                                                  _julA = ds.Tables[0].Columns.Contains("JUL") ? Convert.ToString(ds.Tables[0].Rows[i]["JUL"]) : "";
                                                  _augA = ds.Tables[0].Columns.Contains("AUG") ? Convert.ToString(ds.Tables[0].Rows[i]["AUG"]) : "";
                                                  _sepA = ds.Tables[0].Columns.Contains("SEP") ? Convert.ToString(ds.Tables[0].Rows[i]["SEP"]) : "";
                                                  _octA = ds.Tables[0].Columns.Contains("OCT") ? Convert.ToString(ds.Tables[0].Rows[i]["OCT"]) : "";
                                                  _novA = ds.Tables[0].Columns.Contains("NOV") ? Convert.ToString(ds.Tables[0].Rows[i]["NOV"]) : "";
                                                  _decA = ds.Tables[0].Columns.Contains("DEC") ? Convert.ToString(ds.Tables[0].Rows[i]["DEC"]) : "";*/
                                                _q1A = ds.Tables[0].Columns.Contains("Q1") ? Convert.ToString(ds.Tables[0].Rows[i]["Q1"]) : "";
                                                _q2A = ds.Tables[0].Columns.Contains("Q2") ? Convert.ToString(ds.Tables[0].Rows[i]["Q2"]) : "";
                                                _q3A = ds.Tables[0].Columns.Contains("Q3") ? Convert.ToString(ds.Tables[0].Rows[i]["Q3"]) : "";
                                                _q4A = ds.Tables[0].Columns.Contains("Q4") ? Convert.ToString(ds.Tables[0].Rows[i]["Q4"]) : "";
                                            }


                                            objcomptar.Add(new mcomptar()
                                            {
                                                company = ds.Tables[0].Columns.Contains("COMPANY") ? Convert.ToString(ds.Tables[0].Rows[i]["COMPANY"]) : "",
                                                branchname = ds.Tables[0].Columns.Contains("BRANCH_NAME") ? Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]) : "",
                                                mgr1 = ds.Tables[0].Columns.Contains("MGR1_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]) : "",
                                                mgr = ds.Tables[0].Columns.Contains("MGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]) : "",
                                                pgr = ds.Tables[0].Columns.Contains("PGR_ID") ? Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]) : "",
                                                year = ds.Tables[0].Columns.Contains("YEAR") ? Convert.ToString(ds.Tables[0].Rows[i]["YEAR"]) : "",
                                                ledgertypeid = ds.Tables[0].Columns.Contains("LEDGERTYPEID") ? Convert.ToString(ds.Tables[0].Rows[i]["LEDGERTYPEID"]) : "",
                                                type = ds.Tables[0].Columns.Contains("TYPE") ? Convert.ToString(ds.Tables[0].Rows[i]["TYPE"]) : "",
                                              /*  jan = _janA,
                                                feb = _febA,
                                                mar = _marA,
                                                apr = _aprA,
                                                may = _mayA,
                                                jun = _junA,
                                                jul = _julA,
                                                aug = _augA,
                                                sep = _sepA,
                                                oct = _octA,
                                                nov = _novA,
                                                dec = _decA,*/
                                                q1 = _q1A,
                                                q2 = _q2A,
                                                q3 = _q3A,
                                                q4 = _q4A,

                                            });



                                            /* if (_ptva.id == true)
                                             {*/
                                          /*  objtar.Add(new mtar()
                                            {
                                                month = "jan",
                                                type = "T",
                                                value = _jan,

                                            });
                                            objtar.Add(new mtar()
                                            {
                                                month = "feb",
                                                type = "T",
                                                value = _feb,

                                            });
                                            objtar.Add(new mtar()
                                            {
                                                month = "mar",
                                                type = "T",
                                                value = _mar,

                                            });
                                            objtar.Add(new mtar()
                                            {
                                                month = "apr",
                                                type = "T",
                                                value = _apr,

                                            });

                                            objtar.Add(new mtar()
                                            {
                                                month = "may",
                                                type = "T",
                                                value = _may,

                                            });
                                            objtar.Add(new mtar()
                                            {
                                                month = "jun",
                                                type = "T",
                                                value = _jun,

                                            });
                                            objtar.Add(new mtar()
                                            {
                                                month = "jul",
                                                type = "T",
                                                value = _jul,

                                            });
                                            objtar.Add(new mtar()
                                            {
                                                month = "aug",
                                                type = "T",
                                                value = _aug,

                                            });
                                            objtar.Add(new mtar()
                                            {
                                                month = "sep",
                                                type = "T",
                                                value = _sep,

                                            });

                                            objtar.Add(new mtar()
                                            {
                                                month = "oct",
                                                type = "T",
                                                value = _oct,

                                            });
                                            objtar.Add(new mtar()
                                            {
                                                month = "nov",
                                                type = "T",
                                                value = _nov,

                                            });
                                            objtar.Add(new mtar()
                                            {
                                                month = "dec",
                                                type = "T",
                                                value = _dec,

                                            });
                                    }
                                            else
                                    {*/
                                        switch (_ptva.quarter)
                                        {
                                            case "1":

                                                objtar.Add(new mtar()
                                                {
                                                    month = "q1",
                                                    type = "T",
                                                    value = _q1,

                                                });
                                                break;
                                            case "2":
                                                objtar.Add(new mtar()
                                                {
                                                    month = "q2",
                                                    type = "T",
                                                    value = _q2,

                                                });
                                                break;
                                            case "3":
                                                objtar.Add(new mtar()
                                                {
                                                    month = "q3",
                                                    type = "T",
                                                    value = _q3,

                                                });
                                                break;
                                            case "4":
                                                objtar.Add(new mtar()
                                                {
                                                    month = "q4",
                                                    type = "T",
                                                    value = _q4,

                                                });
                                                break;
                                        }








                                            /* }*/

                                            /*   if (_ptva.id == true)
                                               {*/
                                            //----------------------------
                                            /* objache.Add(new mache()
                                                     {
                                                         month = "jan",
                                                         type = "A",
                                                         value = _janA,

                                                     });
                                                     objache.Add(new mache()
                                                     {
                                                         month = "feb",
                                                         type = "A",
                                                         value = _febA,

                                                     });
                                                     objache.Add(new mache()
                                                     {
                                                         month = "mar",
                                                         type = "A",
                                                         value = _marA,

                                                     });
                                                     objache.Add(new mache()
                                                     {
                                                         month = "apr",
                                                         type = "A",
                                                         value = _aprA,

                                                     });

                                                     objache.Add(new mache()
                                                     {
                                                         month = "may",
                                                         type = "A",
                                                         value = _mayA,

                                                     });
                                                     objache.Add(new mache()
                                                     {
                                                         month = "jun",
                                                         type = "A",
                                                         value = _junA,

                                                     });

                                                     objache.Add(new mache()
                                                     {
                                                         month = "jul",
                                                         type = "A",
                                                         value = _julA,

                                                     });
                                                     objache.Add(new mache()
                                                     {
                                                         month = "aug",
                                                         type = "A",
                                                         value = _augA,

                                                     });
                                                     objache.Add(new mache()
                                                     {
                                                         month = "sep",
                                                         type = "A",
                                                         value = _sepA,

                                                     });

                                                     objache.Add(new mache()
                                                     {
                                                         month = "oct",
                                                         type = "A",
                                                         value = _octA,

                                                     });
                                                     objache.Add(new mache()
                                                     {
                                                         month = "nov",
                                                         type = "A",
                                                         value = _novA,

                                                     });
                                                     objache.Add(new mache()
                                                     {
                                                         month = "dec",
                                                         type = "A",
                                                         value = _decA,

                                                     });

                                    }
                                             else
                                    {*/
                                            switch (_ptva.quarter)
                                        {

                                            case "1":
                                                objache.Add(new mache()
                                                {
                                                    month = "q1",
                                                    type = "A",
                                                    value = _q1A,

                                                });
                                                break;
                                            case "2":
                                                objache.Add(new mache()
                                                {
                                                    month = "q2",
                                                    type = "A",
                                                    value = _q2A,

                                                });
                                                break;
                                            case "3":
                                                objache.Add(new mache()
                                                {
                                                    month = "q3",
                                                    type = "A",
                                                    value = _q3A,

                                                });
                                                break;
                                            case "4":
                                                objache.Add(new mache()
                                                {
                                                    month = "q4",
                                                    type = "A",
                                                    value = _q4A,

                                                });
                                                break;
                                        }





                                   /* }*/


                                    for (int k = 0; k < objtar.Count; k++)
                                            {
                                                if (objtar[k].value == null || objtar[k].value == "")
                                                {

                                                }
                                                else
                                                {
                                                    for (int l = 0; l < objache.Count; l++)
                                                    {
                                                        if (objtar[k].month == objache[l].month)
                                                        {

                                                            if (objache[l].value == null || objache[l].value == "")
                                                            {

                                                            }
                                                            else
                                                            {


                                                                DataClass oDbUtils1 = new DataClass();
                                                                oDbUtils1.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "1");
                                                                oDbUtils1.AddParameters("@UserId", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.useremail);//"ashok.advani@rptechindia.com");
                                                                oDbUtils1.AddParameters("@YEAR", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.year);
                                                                oDbUtils1.AddParameters("@Month", DBUtilDBType.Varchar, DBUtilDirection.In, 100,
                                                               objache[l].month.ToUpper());
                                                                oDbUtils1.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _ptva.typedata);
                                                                oDbUtils1.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, inslabgrpdec);

                                                                oDbUtils1.AddParameters("@TargetValue", DBUtilDBType.Numeric, DBUtilDirection.In, 100, Convert.ToDouble(objtar[k].value));
                                                                oDbUtils1.AddParameters("@achivementvalue", DBUtilDBType.Numeric, DBUtilDirection.In, 100, Convert.ToDouble(objache[l].value));
                                                                DataSet dsinc = new DataSet();
                                                                dsinc = oDbUtils1.Execute_StoreProc_DataSet("TargetIncentiveReport", _dal.GetConnectionString(_ptva.tokan));
                                                                if (dsinc != null)
                                                                {
                                                                    if (dsinc.Tables[0].Rows.Count > 0)
                                                                    {

                                                                        for (int j = 0; j < dsinc.Tables[0].Rows.Count; j++)
                                                                        {
                                                                            string trmpmonth = objache[l].month.ToString().ToUpper();
                                                                            string _datamonth = Convert.ToString(dsinc.Tables[0].Rows[j]["SLAB_MONTH"]).ToUpper();
                                                                            string _incvalue = "0";

                                                                            if (trmpmonth == _datamonth)
                                                                            {
                                                                                _incvalue = Convert.ToString(dsinc.Tables[0].Rows[0]["IN_SLAB_VALUE_PER_DISPLAY"]);
                                                                            }

                                                                            // build object with values set month-wise

                                                                            if (trmpmonth == _datamonth)
                                                                            {
                                                                                if (!string.IsNullOrEmpty(_incvalue) && _incvalue != "0")
                                                                                {

                                                                                    objcomptar.Add(new mcomptar()
                                                                                    {
                                                                                        company = _Company,
                                                                                        branchname = _Branch,
                                                                                        mgr1 = _MGR1,
                                                                                        mgr = _MGR,
                                                                                        pgr = _PGR,
                                                                                        year = _ptva.year,
                                                                                        ledgertypeid = "3",
                                                                                        type = "I",

                                                                                        /* jan = (trmpmonth == "JAN") ? _incvalue : "",
                                                                                         feb = (trmpmonth == "FEB") ? _incvalue : "",
                                                                                         mar = (trmpmonth == "MAR") ? _incvalue : "",
                                                                                         apr = (trmpmonth == "APR") ? _incvalue : "",
                                                                                         may = (trmpmonth == "MAY") ? _incvalue : "",
                                                                                         jun = (trmpmonth == "JUN") ? _incvalue : "",
                                                                                         jul = (trmpmonth == "JUL") ? _incvalue : "",
                                                                                         aug = (trmpmonth == "AUG") ? _incvalue : "",
                                                                                         sep = (trmpmonth == "SEP") ? _incvalue : "",
                                                                                         oct = (trmpmonth == "OCT") ? _incvalue : "",
                                                                                         nov = (trmpmonth == "NOV") ? _incvalue : "",
                                                                                         dec = (trmpmonth == "DEC") ? _incvalue : "",*/

                                                                                        q1 = (trmpmonth == "Q1") ? _incvalue : "",
                                                                                        q2 = (trmpmonth == "Q2") ? _incvalue : "",
                                                                                        q3 = (trmpmonth == "Q3") ? _incvalue : "",
                                                                                        q4 = (trmpmonth == "Q4") ? _incvalue : "",


                                                                                    });
                                                                                }

                                                                            }
                                                                        }


                                                                    }
                                                                }








                                                            }
                                                        }

                                                    }





                                                }
                                            }


                                            break;



                                    }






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
                    _Return = _cc.Message("e", " Record Not Found");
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
            var response = (object)null;
            if (saveflag == "T")
            {
                switch (_ptva.querytype)
                {

                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objcomptar,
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
        [Route("INCUpload")]
        public async Task<IActionResult> INCUpload()
        {
            string _Return = "", saveflag = "";
            string binuploaddate;
            string saveproduct = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {


                string _footerdata = formCollection["FileDesc"];
                var jsonArrayString = _footerdata;
                JArray jsonArray = JArray.Parse(jsonArrayString);

                string inslabid = "";

                _clib.Connect();
                _clib.Begin();
                for (int i = 0; i < jsonArray.Count; i++)
                {
                    /*  IN_SLAB_ID, COMPANYCODE, IN_SLAB_CODE, SLAB_MONTH, SLAB_ACYEAR, IN_SLAB_GROUP, IN_SLAB_GROUP_DESC, IN_SLAB_FROM, IN_SLAB_TO, IN_SLAB_IS_PERCENT, IN_SLAB_VALUE_PER, 
                        USER_EMAILID, ISACTIVE
FROM            TARGET_INCENTIVE_MASTER*/
                    /*  inslabid, companycode, inslabcode, slabmonth, slabacyear, inslabgroup, inslabgroupdesc, inslabfrom, inslabto, inslabispercent, inslabvalueper, 
               useremailid, isactive
from            targetincentivemaster*/
                    string companycode = "";
                    if (jsonArray[i].ToString().Contains("COMPANYCODE") == true)
                    {
                        companycode = jsonArray[i]["COMPANYCODE"].ToString() == "null" ? "" : jsonArray[i]["COMPANYCODE"].ToString().Replace(",", "");
                    }
                    else
                    {
                        companycode = "";
                    }
                    string inslabcode = "";
                    if (jsonArray[i].ToString().Contains("IN_SLAB_CODE") == true)
                    {
                        inslabcode = jsonArray[i]["IN_SLAB_CODE"].ToString() == "null" ? "" : jsonArray[i]["IN_SLAB_CODE"].ToString().Replace(",", "");
                    }
                    else
                    {
                        inslabcode = "";
                    }

                    string slabmonth = "";
                    if (jsonArray[i].ToString().Contains("SLAB_MONTH") == true)
                    {
                        slabmonth = jsonArray[i]["SLAB_MONTH"].ToString() == "null" ? "" : jsonArray[i]["SLAB_MONTH"].ToString().Replace(",", "");
                    }
                    else
                    {
                        slabmonth = "";
                    }

                    string slabacyear = "";
                    if (jsonArray[i].ToString().Contains("SLAB_ACYEAR") == true)
                    {
                        slabacyear = jsonArray[i]["SLAB_ACYEAR"].ToString() == "null" ? "" : jsonArray[i]["SLAB_ACYEAR"].ToString().Replace(",", "");
                    }
                    else
                    {
                        slabacyear = "";
                    }

                    string inslabgroup = "";
                    if (jsonArray[i].ToString().Contains("IN_SLAB_GROUP") == true)
                    {
                        inslabgroup = jsonArray[i]["IN_SLAB_GROUP"].ToString() == "null" ? "" : jsonArray[i]["IN_SLAB_GROUP"].ToString().Replace(",", "");
                    }
                    else
                    {
                        inslabgroup = "";
                    }

                    string inslabgroupdesc = "";
                    if (jsonArray[i].ToString().Contains("IN_SLAB_GROUP_DESC") == true)
                    {
                        inslabgroupdesc = jsonArray[i]["IN_SLAB_GROUP_DESC"].ToString() == "null" ? "" : jsonArray[i]["IN_SLAB_GROUP_DESC"].ToString().Replace(",", "");
                    }
                    else
                    {
                        inslabgroupdesc = "";
                    }

                    string inslabfrom = "";
                    if (jsonArray[i].ToString().Contains("IN_SLAB_FROM") == true)
                    {
                        inslabfrom = jsonArray[i]["IN_SLAB_FROM"].ToString() == "null" ? "" : jsonArray[i]["IN_SLAB_FROM"].ToString().Replace(",", "");
                    }
                    else
                    {
                        inslabfrom = "";
                    }

                    string inslabto = "";
                    if (jsonArray[i].ToString().Contains("IN_SLAB_TO") == true)
                    {
                        inslabto = jsonArray[i]["IN_SLAB_TO"].ToString() == "null" ? "" : jsonArray[i]["IN_SLAB_TO"].ToString().Replace(",", "");
                    }
                    else
                    {
                        inslabto = "";
                    }

                    string inslabispercent = "";
                    if (jsonArray[i].ToString().Contains("IN_SLAB_IS_PERCENT") == true)
                    {
                        inslabispercent = jsonArray[i]["IN_SLAB_IS_PERCENT"].ToString() == "null" ? "" : jsonArray[i]["IN_SLAB_IS_PERCENT"].ToString().Replace(",", "");
                    }
                    else
                    {
                        inslabispercent = "";
                    }


                    string inslabvalueper = "";
                    if (jsonArray[i].ToString().Contains("IN_SLAB_VALUE_PER") == true)
                    {
                        inslabvalueper = jsonArray[i]["IN_SLAB_VALUE_PER"].ToString() == "null" ? "" : jsonArray[i]["IN_SLAB_VALUE_PER"].ToString().Replace(",", "");
                    }
                    else
                    {
                        inslabvalueper = "";
                    }

                    string useremailid = "";
                    if (jsonArray[i].ToString().Contains("USER_EMAILID") == true)
                    {
                        useremailid = jsonArray[i]["USER_EMAILID"].ToString() == "null" ? "" : jsonArray[i]["USER_EMAILID"].ToString().Replace(",", "");
                    }
                    else
                    {
                        useremailid = "";
                    }

                    

                    DataSet dsBinID = new DataSet();
                    dsBinID = _clib.ExecuteProcedures("SeqVal", "UPLOADINC_SEQ");

                    if (dsBinID != null)
                    {


                        inslabid = Convert.ToString(dsBinID.Tables[0].Rows[0][0]);
                        saveproduct = "INSERT INTO TARGET_INCENTIVE_MASTER (IN_SLAB_ID, COMPANYCODE, IN_SLAB_CODE, SLAB_MONTH, SLAB_ACYEAR, IN_SLAB_GROUP, IN_SLAB_GROUP_DESC, IN_SLAB_FROM, IN_SLAB_TO, IN_SLAB_IS_PERCENT, IN_SLAB_VALUE_PER, USER_EMAILID) Values (" +
                        Convert.ToInt32(inslabid) + "," +
                        "'" + Convert.ToString(companycode) + "'," +
                        "'" + Convert.ToString(inslabcode) + "'," +
                        "'" + Convert.ToString(slabmonth) + "'," +
                        "'" + Convert.ToString(slabacyear) + "'," +
                        "'" + Convert.ToString(inslabgroup) + "'," +
                        "'" + Convert.ToString(inslabgroupdesc) + "'," +
                        "'" + Convert.ToString(inslabfrom) + "'," +
                        "'" + Convert.ToString(inslabto) + "'," +
                        "'" + Convert.ToString(inslabispercent) + "'," +
                        "'" + Convert.ToString(inslabvalueper) + "'," +
                        "'" + Convert.ToString(useremailid) + "')";
                        if (_clib.ExecuteTSQL(saveproduct) != true)
                        {
                            saveflag = "F";
                            _Return = "e~500~o-c-1~Data Not Saved.";
                            break;
                        }
                        else
                        {
                            saveflag = "T";
                            _Return = "s~200~o-c-1~Data Saved Successfully";
                        }
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = "e~500~o-c-1~Data Not Saved";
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
                string _dedata = saveproduct;
                _clib.RollBack();
                _Return = "ex~700~o-c-1~ex_Error..." + ex.Message.ToString();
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
