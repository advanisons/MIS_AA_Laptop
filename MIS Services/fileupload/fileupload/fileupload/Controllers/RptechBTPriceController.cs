using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
//using static System.Runtime.InteropServices.JavaScript.JSType;
using fileupload.Model;
using fileupload.Param;
using System.Text.Json.Nodes;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace fileupload.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RptechBTPriceController : Controller
    {
        [HttpPost]
        [Route("BTPriceUpload")]
        public async Task<IActionResult> BTPriceUpload()
        {

            string _Return = "", saveflag = "";
            string _btpriceid = "";
            string saveproduct = "";
           
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            _clib = new Clib(_dal.GetConnectionString(_tokan));
            try
            {

               
                string _userid = Convert.ToString(formCollection["userid"]);
                string _importno = Convert.ToString(formCollection["importno"]);

                string _dt = Convert.ToString(formCollection["dt"]);
                var datestring = _dt;
                var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                string _date = date.ToString("dd-MMM-yyyy");

                string _bptdt = Convert.ToString(formCollection["btpdt"]);
                var bptdatestring = _bptdt;
                var bptdate = DateTime.Parse(new string(bptdatestring.Take(24).ToArray()));
                string _bptdate = bptdate.ToString("dd-MMM-yyyy");

                string _footerdata = formCollection["FileDesc"];


                _clib.Connect();
                _clib.Begin();


                DataSet importds = new DataSet();
                importds = _clib.ExecuteProcedures("SeqVal", "IMPORT_NO_ID");
                if (importds != null)
                {
                    _importno = Convert.ToString(importds.Tables[0].Rows[0][0]);


                    JsonNode prescription = JsonNode.Parse(_footerdata);
                    JsonArray values = prescription.AsArray();

                    foreach (var value in values)
                    {
                        string _partcode = value["Partcode"]?.ToString();
                        string _mrp = value["MRP"]?.ToString();
                        string _rsi = value["RSI"]?.ToString();
                        string _arp = value["Arp"]?.ToString();
                        string _bt = value["BT"]?.ToString();
                        string _wefdate = value["W.E.F"]?.ToString();
                        string _ppdays = value["PP Days"]?.ToString();


                        //if (jsonArray[i].ToString().Contains("Partcode") == true)
                        //{
                        //    _partcode = jsonArray[i]["Partcode"].ToString() == "null" ? "" : jsonArray[i]["Partcode"].ToString().Replace(",", "");
                        //}
                        //else
                        //{
                        //    _partcode = "";
                        //}




                  
                        //if (jsonArray[i].ToString().Contains("MRP") == true)
                        //{
                        //    _mrp = jsonArray[i]["MRP"].ToString() == "null" ? "" : jsonArray[i]["MRP"].ToString().Replace(",", "");
                        //}
                        //else
                        //{
                        //    _mrp = "";
                        //}

                        
                        //if (jsonArray[i].ToString().Contains("RSI") == true)
                        //{
                        //    _rsi = jsonArray[i]["RSI"].ToString() == "null" ? "" : jsonArray[i]["RSI"].ToString().Replace(",", "");
                        //}
                        //else
                        //{
                        //    _rsi = "";
                        //}

                        
                        //if (jsonArray[i].ToString().Contains("Arp") == true)
                        //{
                        //    _arp = jsonArray[i]["Arp"].ToString() == "null" ? "" : jsonArray[i]["Arp"].ToString().Replace(",", "");
                        //}
                        //else
                        //{
                        //    _arp = "";
                        //}

                        
                        //if (jsonArray[i].ToString().Contains("BT") == true)
                        //{
                        //    _bt = jsonArray[i]["BT"].ToString() == "null" ? "" : jsonArray[i]["BT"].ToString().Replace(",", "");
                        //}
                        //else
                        //{
                        //    _bt = "";
                        //}

                        string _wef = "";
                        
                        //if (jsonArray[i].ToString().Contains("W.E.F") == true)
                        //{
                        //    _wef = jsonArray[i]["W.E.F"].ToString() == "null" ? "" : jsonArray[i]["W.E.F"].ToString().Replace(",", "");
                        //    string _wefdt = _wef;
                        //    var wefdatestring = _wefdt;
                        //    var wefdt = DateTime.Parse(new string(wefdatestring.Take(24).ToArray()));
                        //    _wefdate = wefdt.ToString("dd-MMM-yyyy");

                        //}
                        //else
                        //{
                        //    _wefdate = "";
                        //}

                        
                        //if (jsonArray[i].ToString().Contains("PP Days") == true)
                        //{
                        //    _ppdays = jsonArray[i]["PP Days"].ToString() == "null" ? "" : jsonArray[i]["PP Days"].ToString().Replace(",", "");
                        //}
                        //else
                        //{
                        //    _ppdays = "";
                        //}


                        DataSet ds = new DataSet();
                        ds = _clib.ExecuteProcedures("SeqVal", "BT_PRICE_SEQ_ID");
                        if (ds != null)
                        {
                            _btpriceid = Convert.ToString(ds.Tables[0].Rows[0][0]);

                            string _inscrarecord = "INSERT INTO RP_BTPRICE_UPLOAD (BT_PRICEID, IMPORT_NO, DT, PARTCODE, MRP, RSI, ARP, BT, WEF, PP_DAYS, REF_DATE, USERID)" +
                                "Values(" +
                           Convert.ToInt64(_btpriceid) + "," +
                           "'" + Convert.ToString(_importno).Trim() + "'," +
                           "'" + _date + "'" + "," +
                        "'" + Convert.ToString(_partcode) + "'," +
                           "'" + Convert.ToString(_mrp).Trim() + "'," +
                           "'" + Convert.ToString(_rsi).Trim() + "'," +
                           "'" + Convert.ToString(_arp).Trim() + "'," +
                           "'" + Convert.ToString(_bt).Trim() + "'," +
                           "'" + _wefdate + "'" + "," +
                            "'" + Convert.ToString(_ppdays).Trim() + "'," +
                             "'" + _bptdate + "'" + "," +
                                 Convert.ToInt64(_userid) + ")";
                            if (_clib.ExecuteTSQL(_inscrarecord) != true)
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "All Fields Required");
                                break;
                            }
                            else
                            {
                                saveflag = "T";
                                _Return = _cc.Message("s", "Data Saved Successfully");

                            }
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Error in Record Saving.");
                            break;
                        }


                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Sequence not found.");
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




        [HttpPost]
        [Route("GetBTPrice")]
        public IActionResult GetBTPrice(pRptechBTPrice.pBTPrice _grd)
        {
            string saveflag = "F", _Return = "F";
            string _fromdate, _todate = "";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mRptechBTPrice.mBTPrice> objbtp = new List<mRptechBTPrice.mBTPrice>();
            List<mRptechBTPrice.mgetdate> objbtpdate = new List<mRptechBTPrice.mgetdate>();

            try
            {



                if (_grd.fromdate == null || _grd.fromdate == "")
                {
                    _fromdate = "01-JAN-1900";
                }
                else
                {
                    string _fdt = _grd.fromdate;

                    var datestring = _fdt;
                    var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                    _fromdate = date.ToString("dd-MMM-yyyy");
                }

                if (_grd.todate == null || _grd.todate == "")
                {
                    _todate = "01-JAN-1900";
                }
                else
                {
                    string _tdt = _grd.todate;
                    var tdatestring = _tdt;
                    var tdate = DateTime.Parse(new string(tdatestring.Take(24).ToArray()));
                    _todate = tdate.ToString("dd-MMM-yyyy");
                }


                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.search);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.id);
                oDbUtil.AddParameters("@Id2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.id2);
                oDbUtil.AddParameters("@Id3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.id3);
                oDbUtil.AddParameters("@ISACTIVE", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.isactive);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _fromdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _todate);

                DataSet dsRole = new DataSet();
                dsRole = oDbUtil.Execute_StoreProc_DataSet("RP_BTPRICE_Get", _dal.GetConnectionString(_grd.tokan));
                if (dsRole != null)
                {
                    if (dsRole.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsRole.Tables[0].Rows.Count; i++)
                        {
                            switch (_grd.querytype)
                            {
                                case "oIshigN1":
                                case "CleCKeR3":
                                case "HtfUlAT5":
                                    
                                    objbtp.Add(new mRptechBTPrice.mBTPrice()
                                    {
                                        btpriceid = Convert.ToString(dsRole.Tables[0].Rows[i]["BT_PRICEID"]),
                                        importno = Convert.ToString(dsRole.Tables[0].Rows[i]["IMPORT_NO"]),
                                        dt = Convert.ToString(dsRole.Tables[0].Rows[i]["DT"]),
                                        partcode = Convert.ToString(dsRole.Tables[0].Rows[i]["PARTCODE"]),
                                        mrp = Convert.ToString(dsRole.Tables[0].Rows[i]["MRP"]),
                                        rsi = Convert.ToString(dsRole.Tables[0].Rows[i]["RSI"]),
                                        arp = Convert.ToString(dsRole.Tables[0].Rows[i]["ARP"]),
                                        bt = Convert.ToString(dsRole.Tables[0].Rows[i]["BT"]),
                                        wef = Convert.ToString(dsRole.Tables[0].Rows[i]["WEF"]),
                                        ppdays = Convert.ToString(dsRole.Tables[0].Rows[i]["PP_DAYS"]),
                                        refdt = Convert.ToString(dsRole.Tables[0].Rows[i]["REF_DATE"]),
                                        reftime = Convert.ToString(dsRole.Tables[0].Rows[i]["REF_TIME"]),
                                        userid = Convert.ToString(dsRole.Tables[0].Rows[i]["USERID"]),
                                        username = Convert.ToString(dsRole.Tables[0].Rows[i]["USERNAME"]),
                                        isdelete = Convert.ToString(dsRole.Tables[0].Rows[i]["ISDELETE"]),
                                    });
                                    break;
                                case "HySaspI2":

                                    objbtpdate.Add(new mRptechBTPrice
                                        .mgetdate()
                                    {
                                        // btpriceid = Convert.ToString(dsRole.Tables[0].Rows[i]["BT_PRICEID"]),
                                        refdt = Convert.ToString(dsRole.Tables[0].Rows[i]["REF_DATE"]),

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
            var response = (Object)null;
            if (saveflag == "T")
            {
                switch (_grd.querytype)
                {
                    case "oIshigN1":
                    case "CleCKeR3":
                    case "HtfUlAT5":
                        
                        response = new
                        {
                            Success = true,
                            Responsedata = objbtp,
                        };
                        break;
                    case "HySaspI2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objbtpdate,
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
        [Route("DeleteBTPrice")]
        public IActionResult DeleteBTPrice(pRptechBTPrice.pDeleteBTPrice _ps)
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();
            _clib = new Clib(_dal.GetConnectionString(_ps.tokan));
            try
            {
                _clib.Connect();
                _clib.Begin();
                // string deleteRec = "DELETE FROM  RP_BTPRICE_UPLOAD WHERE BT_PRICEID = " + Convert.ToInt32(_ps.id);

                string deleteRec = "Update RP_BTPRICE_UPLOAD Set " +
               "ISDELETE =" + Convert.ToInt32(1) +
                 " WHERE BT_PRICEID =" + Convert.ToInt32(_ps.id);
                if (_clib.ExecuteTSQL(deleteRec) == true)
                {

                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "BT PRICE Deleted Succesfully.");

                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "Error In Deleting.");
                }
                if (SuccessFlag == "T")
                {
                    _clib.Commit();
                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "Record Updated Succesfully.");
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
        [Route("UpdateStatusBTPrice")]
        public IActionResult UpdateStatusBTPrice(pRptechBTPrice.pupdatestatusBTPrice _ps)
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();
            _clib = new Clib(_dal.GetConnectionString(_ps.tokan));
            try
            {
                _clib.Connect();
                _clib.Begin();

                string Upadte = " Update RP_BTPRICE_UPLOAD Set " +
                               "STATUS_ID= " + Convert.ToInt32(_ps.statusid) +
                                 " WHERE REF_DATE=" + "'" + Convert.ToString(_ps.refdt) + "'";


                if (_clib.ExecuteTSQL(Upadte) == true)
                {

                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "BT PRICE Updated Succesfully.");

                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "Error In Updating.");
                }
                if (SuccessFlag == "T")
                {
                    _clib.Commit();
                    SuccessFlag = "T";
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

