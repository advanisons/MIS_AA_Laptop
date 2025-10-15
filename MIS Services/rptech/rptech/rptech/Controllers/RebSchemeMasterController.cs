using checkduplicate;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using rptech.Param;
using System.Data;


namespace rptech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RebSchemeMasterController : Controller
    {

        [HttpPost]
        [Route("RebSchemeMasterSave")]
        public async Task<IActionResult> RebSchemeMasterSave()
        {
            string _qty;
            string _value;
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string segmentid = "";
            string _checkcode, _rsmid;

            try
            {

             
                
                string _programcode = Convert.ToString(formCollection["programcode"]);
                string _fromdt = Convert.ToString(formCollection["fromdt"]);
                string _todt = Convert.ToString(formCollection["todt"]);
                string _type = Convert.ToString(formCollection["type"]);
                string _isactive = Convert.ToString(formCollection["isActive"]);
                string _data = Convert.ToString(formCollection["data"]);
                string _incentive = Convert.ToString(formCollection["incentive"]);
                string _pgr = Convert.ToString(formCollection["pgr"]);
                string _mgrgrp = Convert.ToString(formCollection["mgrgrp"]);
                string _rsmupid = Convert.ToString(formCollection["rsmupid"]);
                string _userid = Convert.ToString(formCollection["userid"]);


                string _modulename = "Reb_Partner Upload";
                string _logtype = "Reb_Partner Upload";

                string _fdt = _fromdt;
                var datestring = _fdt;
                var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                string _fdate = date.ToString("dd-MMM-yyyy");

                string _tdt = _todt;
                var tdatestring = _tdt;
                var tdate = DateTime.Parse(new string(tdatestring.Take(24).ToArray()));
                string _tdate = tdate.ToString("dd-MMM-yyyy");


                if (_type == "Q")
                {
                    _qty = _data;
                    _value = "0";

                }
                else
                {
                    _value = _data;
                    _qty = "0";
                }


                string _checkdup = _cd.CheckDuplicateRecord("PROGRAMCODE", "REBATE_SCHEME_MASTER", _programcode
            );
                if (_checkdup == "NF")
                {
                    _checkcode = "NF";
                }
                else
                {
                    _checkcode = _checkdup;
                }

                if (_checkcode == "NF")
                {
                    _clib.Connect();
                    _clib.Begin();
                    DataSet ds = new DataSet();
                    ds = _clib.ExecuteProcedures("SeqVal", "RebSchemeMas_ID_SEQ");
                    _rsmid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    if (ds != null)
                    {
                        _rsmid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                        _rsmid = "";
                    }
                    if (_rsmid != "")
                    {

                        string insert = "Insert Into REBATE_SCHEME_MASTER (REBSCHEMEMASTER_ID, PROGRAMCODE, R_FROMDT, R_TODT, QTY, VALUE, INCENTIVE,TYPE,PGR,GRP_NAME)" +
                                 "Values (" +
                                 Convert.ToInt32(_rsmid) + "," +
                                 "'" + Convert.ToString(_programcode) + "'" + "," +
                                  "'" + _fdate + "'" + ", " +
                                    "'" + _tdate + "'" + ", " +
                                      Convert.ToInt32(_qty) + "," +
                                Convert.ToInt32(_value) + "," +
                                 "'" + Convert.ToString(_incentive) + "'" + "," +
                                 "'" + Convert.ToString(_type) + "'" + "," +
                                  "'" + Convert.ToString(_pgr) + "'" + "," +
                                    "'" + Convert.ToString(_mgrgrp) + "')";
                        if (_clib.ExecuteSQL(insert) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Record save successfully");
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
                    _Return = _cc.Message("i", "Duplicate Record Found = " + _programcode);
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
        [Route("GetRebateList")]
        public IActionResult GetRebateList(Param.pRebList _ppa)
        {
            string saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mRebList1> objRebList1 = new List<Model.mRebList1>();
           
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.id2);
                oDbUtil.AddParameters("@ID3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.id3);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.frmdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.todate);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("Rebate_Get", _dal.GetConnectionString(_ppa.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_ppa.querytype)
                            {
                                case "u1Y15Rp1":
                                    objRebList1.Add(new Model.mRebList1()
                                    {
                                        rebschememastid = Convert.ToString(ds.Tables[0].Rows[i]["REBSCHEMEMASTER_ID"]),
                                        programcode = Convert.ToString(ds.Tables[0].Rows[i]["PROGRAMCODE"]),
                                        fromdt = Convert.ToString(ds.Tables[0].Rows[i]["R_FROMDT"]),
                                        todt = Convert.ToString(ds.Tables[0].Rows[i]["R_TODT"]),
                                        qty = Convert.ToString(ds.Tables[0].Rows[i]["QTY"]),
                                        value = Convert.ToString(ds.Tables[0].Rows[i]["VALUE"]),
                                        incentive = Convert.ToString(ds.Tables[0].Rows[i]["INCENTIVE"]),
                                        type = Convert.ToString(ds.Tables[0].Rows[i]["TYPE"]),
                                        pgr = Convert.ToString(ds.Tables[0].Rows[i]["PGR"]),
                                        mgrgrp = Convert.ToString(ds.Tables[0].Rows[i]["GRP_NAME"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                    });
                                    break;
                               
                            }

                            saveflag = "T";
                        }
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "partytype Not Fount");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "partytype Not Fount");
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
                switch (_ppa.querytype)
                {
                    case "u1Y15Rp1":

                        response = new
                        {
                            Success = true,
                            Responsedata = objRebList1,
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
        [Route("RebSchemeMasterUpdate")]
        public async Task<IActionResult> RebSchemeMasterUpdate()
        {
            string _qty;
            string _value;
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string segmentid = "";
            string _checkcode, _rsmid;
            try
            {
                _clib.Connect();
                _clib.Begin();

                string _programcode = Convert.ToString(formCollection["programcode"]);
                string _fromdt = Convert.ToString(formCollection["fromdt"]);
                string _todt = Convert.ToString(formCollection["todt"]);
                string _type = Convert.ToString(formCollection["type"]);
                string _isactive = Convert.ToString(formCollection["isActive"]);
                string _data = Convert.ToString(formCollection["data"]);
                string _incentive = Convert.ToString(formCollection["incentive"]);
                string _pgr = Convert.ToString(formCollection["pgr"]);
                string _mgrgrp = Convert.ToString(formCollection["mgrgrp"]);
                string _rsmupid = Convert.ToString(formCollection["rsmupid"]);
                string _userid = Convert.ToString(formCollection["userid"]);

                string _fdt = _fromdt;
                var datestring = _fdt;
                var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                string _fdate = date.ToString("dd-MMM-yyyy");

                string _tdt = _todt;
                var tdatestring = _tdt;
                var tdate = DateTime.Parse(new string(tdatestring.Take(24).ToArray()));
                string _tdate = tdate.ToString("dd-MMM-yyyy");



                if (_type == "Q")
                {
                    _qty = _data;
                    _value = "0";

                }
                else
                {
                    _value = _data;
                    _qty = "0";
                }

                string Upadte = " Update REBATE_SCHEME_MASTER Set " +
                 " PROGRAMCODE= " + "'" + Convert.ToString(_programcode) + "'" + ", " +
                 " R_FROMDT= " + "'" + _fdate + "'" + ", " +
                 " R_TODT= " + "'" + _tdate + "'" + ", " +
                 " QTY= " + Convert.ToInt32(_qty) + ", " +
                 " VALUE= " + Convert.ToInt32(_value) + ", " +
                 " INCENTIVE= " + "'" + Convert.ToString(_incentive) + "'" + ", " +
                 " TYPE= " + "'" + Convert.ToString(_type) + "'" + ", " +
                 " PGR= " + "'" + Convert.ToString(_pgr) + "'" + ", " +
                  " GRP_NAME= " + "'" + Convert.ToString(_mgrgrp) + "'" + 
                 " WHERE REBSCHEMEMASTER_ID  =" + Convert.ToInt32(_rsmupid);


                if (_clib.ExecuteTSQL(Upadte) == true)
                {

                    saveflag = "T";
                    _Return = _cc.Message("s", "Record Updated Succesfully.");

                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Error In Updating.");
                }
                if (saveflag == "T")
                {
                    _clib.Commit();
                    saveflag = "T";
                    //_Return = _cc.Message("s", "Record Updated Succesfully.");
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

