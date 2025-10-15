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
    public class RebSchemeMasterController : Controller
    {

        [HttpPost]
        [Route("SlabMasterSave")]
        public async Task<IActionResult> SlabMasterSave()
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
            string _smid = "";
            string _checkdupre;
            string _percent;
            string _rs;
            try
            {


               
                string _programcode = Convert.ToString(formCollection["programcode"]);
                string _from = Convert.ToString(formCollection["from"]);
                string _to = Convert.ToString(formCollection["to"]);
                string _value = Convert.ToString(formCollection["value"]);
                string _type = Convert.ToString(formCollection["type"]);
                string _isactive = Convert.ToString(formCollection["isActive"]);
                string _userid = Convert.ToString(formCollection["userid"]);
                string _smupid = Convert.ToString(formCollection["smupid"]);

                if (_type == "P")
                {
                    _percent = _value;
                    _rs = "0";

                }
                else
                {
                    _rs = _value;
                    _percent = "0";
                }


                _clib.Connect();
                _clib.Begin();

             /*   string _checkdupuser = _cd.CheckDuplicateRecord("CONVERT(VARCHAR,FROM_MT_VALUE)+" + "'#'" + "+CONVERT(VARCHAR,TO_MT_VALUE)",
                 "MAPPING_DATA", _frmmtid + "#" + tomtid[i]);
                if (_checkdupre == "NF")
                {*/
                    DataSet ds = new DataSet();
                    ds = _clib.ExecuteProcedures("SeqVal", "SlabMas_ID_SEQ");
                    _smid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                    _smid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                    _smid = "";
                    }
                    if (_smid != "")
                    {
                    string insert = "Insert Into Rebate_SLAB_MASTER (SLABMASTER_ID, PROGRAMCODE, R_FROM,R_TO,R_VALUE,R_TYPE,R_PERCENT)" +
                         "Values (" +
                         Convert.ToInt32(_smid) + "," +
                         "'" + Convert.ToString(_programcode) + "'" + "," +
                        Convert.ToInt32(_from) + "," +
                        Convert.ToInt32(_to) + "," +
                        Convert.ToDouble(_rs) + "," +
                         "'" + Convert.ToString(_type) + "'" + "," +
                            "'" + Convert.ToString(_percent) + "')";
                    if (_clib.ExecuteTSQL(insert) == true)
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
                /*}
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("i", "Duplicate Record Found= " + _checkdupre);
                }*/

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
        [Route("SlabMasterUpdate")]
        public async Task<IActionResult> SlabMasterUpdate()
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
            string _smid = "";
            string _checkdupre;
            string _percent;
            string _rs;
            try
            {



                string _programcode = Convert.ToString(formCollection["programcode"]);
                string _from = Convert.ToString(formCollection["from"]);
                string _to = Convert.ToString(formCollection["to"]);
                string _value = Convert.ToString(formCollection["value"]);
                string _type = Convert.ToString(formCollection["type"]);
                string _isactive = Convert.ToString(formCollection["isActive"]);
                string _userid = Convert.ToString(formCollection["userid"]);
                string _smupid = Convert.ToString(formCollection["smupid"]);

                if (_type == "P")
                {
                    _percent = _value;
                    _rs = "0";

                }
                else
                {
                    _rs = _value;
                    _percent = "0";
                }


                _clib.Connect();
                _clib.Begin();


                string Update = " Update Rebate_SLAB_MASTER Set " +
                 " PROGRAMCODE= " + "'" + Convert.ToString(_programcode) + "'" + ", " +
                                   " R_FROM= " + Convert.ToInt32(_from) + "," +
                                   " R_TO= " + Convert.ToInt32(_to) + "," +
                                   " R_PERCENT= " + "'" + Convert.ToString(_percent) + "'" + "," +
                                   "R_VALUE= " + Convert.ToDouble(_rs) + ", " +
                                   "R_TYPE= " + "'" + Convert.ToString(_type) + "'" +
                 " WHERE SLABMASTER_ID  =" + Convert.ToInt32(_smupid);

                if (_clib.ExecuteTSQL(Update) == true)
                {
                    saveflag = "T";
                    _Return = _cc.Message("s", "Updated Successfully");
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
        [Route("GetRebSchemeMaster")]
        public IActionResult GetRebSchemeMaster(Param.prebmaster _prsm)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mslabmaster> objslabmaster = new List<Model.mslabmaster>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id2);
                oDbUtil.AddParameters("@ID3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id3);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.frmdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.todate);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("RebateSlab_Get", _dal.GetConnectionString(_prsm.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_prsm.querytype)
                            {
                                case "5315wCm1":
                                    objslabmaster.Add(new Model.mslabmaster()
                                    {
                                        slabmastid = Convert.ToString(ds.Tables[0].Rows[i]["SLABMASTER_ID"]),
                                        programcode = Convert.ToString(ds.Tables[0].Rows[i]["PROGRAMCODE"]),
                                        rfrom = Convert.ToString(ds.Tables[0].Rows[i]["R_FROM"]),
                                        rto = Convert.ToString(ds.Tables[0].Rows[i]["R_TO"]),
                                        rvalue = Convert.ToString(ds.Tables[0].Rows[i]["R_VALUE"]),
                                        rtype = Convert.ToString(ds.Tables[0].Rows[i]["R_TYPE"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        percent = Convert.ToString(ds.Tables[0].Rows[i]["R_PERCENT"]),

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

            var response = (Object)null;
            if (saveflag == "T")
            {
                switch (_prsm.querytype)
                {
                    case "5315wCm1":

                        response = new
                        {
                            Success = true,
                            Responsedata = objslabmaster,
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

        /*        [HttpPost]
                [Route("GetRebSlabMaster")]
                public IActionResult GetRebSlabMaster(Param.prebschememaster _prsm)
                {
                    String saveflag = "F", _Return = "F";
                    string _valuedata = "False";
                    double totalpercent;
                    string slabvalue = string.Empty;
                    string slabpercent;
                    DataTable dtmm = new DataTable();
                    Helper.Dal _dal = new Helper.Dal();
                    globalservices.CommanClass _cc = new CommanClass();
                    List<Model.mslablist> objslabgrid = new List<Model.mslablist>();

                    try
                    {
                        DataClass oDbUtil = new DataClass();

                        oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.querytype);
                        oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.search);
                        oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.isactive);
                        oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id);
                        oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id2);
                        oDbUtil.AddParameters("@ID3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id3);
                        oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.frmdate);
                        oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.todate);

                        DataSet ds = new DataSet();
                        ds = oDbUtil.Execute_StoreProc_DataSet("RebateSlab_Get", _dal.GetConnectionString(_prsm.tokan));
                        if (ds != null)
                        {
                            DataClass oDbUtils = new DataClass();


                            oDbUtils.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "2");
                            oDbUtils.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.search);
                            oDbUtils.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.isactive);
                            oDbUtils.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id);
                            oDbUtils.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id2);
                            oDbUtils.AddParameters("@ID3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id3);
                            oDbUtils.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.frmdate);
                            oDbUtils.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.todate);

                            DataSet dss = new DataSet();
                            dss = oDbUtils.Execute_StoreProc_DataSet("pGetRebateSlabMaster", _dal.GetConnectionString(_prsm.tokan));
                            if (dss != null)
                            {
                                for (int i = 0; i < dss.Tables[0].Rows.Count; i++)
                                {
                                    int rfrom = Convert.ToInt32(dss.Tables[0].Rows[i]["R_FROM"]);
                                    int rto = Convert.ToInt32(dss.Tables[0].Rows[i]["R_TO"]);
                                    totalpercent = Convert.ToDouble(ds.Tables[0].Rows[0]["TOTAL_PERCENT"]);
                                    if (totalpercent >= rfrom && totalpercent <= rto)

                                    {
                                        slabvalue = Convert.ToString(dss.Tables[0].Rows[i]["R_PERCENT"]);
                                        _valuedata = "True";
                                        _Return = "T";
                                        break;

                                    }
                                    else
                                    {
                                        _valuedata = "False";
                                        //_Return = "T";
                                    }
                                }
                            }
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                switch (_prsm.querytype)
                                {

                                    case "1":
                                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                        {
                                            objslabgrid.Add(new Model.mslablist()
                                            {
                                                programcode = Convert.ToString(ds.Tables[0].Rows[i]["PROGRAMCODE"]),
                                                fromdt = Convert.ToString(ds.Tables[0].Rows[i]["R_FROMDT"]),
                                                todt = Convert.ToString(ds.Tables[0].Rows[i]["R_TODT"]),
                                                qty = Convert.ToString(ds.Tables[0].Rows[i]["QTY"]),
                                                totalpercent = Convert.ToString(ds.Tables[0].Rows[i]["TOTAL_PERCENT"]),
                                                incentive = Convert.ToString(ds.Tables[0].Rows[i]["INCENTIVE"]),
                                                pgr = Convert.ToString(ds.Tables[0].Rows[i]["PGR"]),
                                                totalvalue = Convert.ToString(ds.Tables[0].Rows[i]["TOTALVALUE"]),
                                                slabpercent = slabvalue,

                                            });
                                        }
                                        _Return = "T";
                                        break;


                                }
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

                    var response = (Object)null;
                    if (saveflag == "T")
                    {
                        switch (_prsm.querytype)
                        {
                            case "1":
                                response = new
                                {
                                    Success = true,
                                    Responsedata = objslabgrid,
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
        */
    }
}
