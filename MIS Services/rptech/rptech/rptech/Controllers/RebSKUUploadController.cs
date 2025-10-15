using checkduplicate;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;

namespace rptech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RebSKUUploadController : Controller
    {
/*        [HttpPost]
        [Route("RebSKUUpload")]
        public async Task<IActionResult> RebSKUUpload()
        {

            string _Return = "", saveflag = "";
            string rpartid = "";
            string saveproduct = "";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            checkduplicate.CheckDuplicate _cd;
            globalservices.CommanClass _cc = new CommanClass();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            _clib = new Clib(_dal.GetConnectionString(_tokan));
            try
            {

                string _footerdata = formCollection["FileDesc"];
                var jsonArrayString = _footerdata;
                JArray jsonArray = JArray.Parse(jsonArrayString);


                _clib.Connect();
                _clib.Begin();
                for (int i = 0; i < jsonArray.Count; i++)
                {

                    string _programcode = "";
                    if (jsonArray[i].ToString().Contains("Program_Code") == true)
                    {
                        _programcode = jsonArray[i]["Program_Code"].ToString() == "null" ? "" : jsonArray[i]["Program_Code"].ToString().Replace(",", "");
                    }
                    else
                    {
                        _programcode = "";
                    }

                    string _itemcode = "";
                    if (jsonArray[i].ToString().Contains("Item_Code") == true)
                    {
                        _itemcode = jsonArray[i]["Item_Code"].ToString() == "null" ? "" : jsonArray[i]["Item_Code"].ToString().Replace(",", "");
                    }
                    else
                    {
                        _itemcode = "";
                    }



                    string _excofitemcode = "";
                    if (jsonArray[i].ToString().Contains("Exclusion_of_Item_Code") == true)
                    {
                        _excofitemcode = jsonArray[i]["Exclusion_of_Item_Code"].ToString() == "null" ? "" : jsonArray[i]["Exclusion_of_Item_Code"].ToString().Replace(",", "");
                    }
                    else
                    {
                        _excofitemcode = "";
                    }

                    string _minqty = "";
                    if (jsonArray[i].ToString().Contains("Min_Qty") == true)
                    {
                        _minqty = jsonArray[i]["Min_Qty"].ToString() == "null" ? "" : jsonArray[i]["Min_Qty"].ToString().Replace(",", "");
                    }
                    else
                    {
                        _minqty = "";
                    }
                    string _maxqty = "";
                    if (jsonArray[i].ToString().Contains("Max_Qty") == true)
                    {
                        _maxqty = jsonArray[i]["Max_Qty"].ToString() == "null" ? "" : jsonArray[i]["Max_Qty"].ToString().Replace(",", "");
                    }
                    else
                    {
                        _maxqty = "";
                    }

                    string _rebvalue = "";
                    if (jsonArray[i].ToString().Contains("REBATE_VALUE") == true)
                    {
                        _rebvalue = jsonArray[i]["REBATE_VALUE"].ToString() == "null" ? "" : jsonArray[i]["REBATE_VALUE"].ToString().Replace(",", "");
                    }
                    else
                    {
                        _rebvalue = "";
                    }



                    DataSet ds = new DataSet();
                    ds = _clib.ExecuteProcedures("SeqVal", "REB_SKU_SEQ");
                    if (ds != null)
                    {
                        rpartid = Convert.ToString(ds.Tables[0].Rows[0][0]);

                        string insert = "INSERT INTO REBATE_SKU (REB_SKU_ID, PROGRAM_CODE, ITEM_CODE,EXCLUSION_OF_ITEM_CODE) Values (" +
                    Convert.ToInt32(rpartid) + "," +
                    "'" + Convert.ToString(_programcode) + "'," +
                     "'" + Convert.ToString(_itemcode) + "'," +
                    "'" + Convert.ToString(_excofitemcode) + "')";
                        if (_clib.ExecuteTSQL(insert) != true)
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
*/


        [HttpPost]
        [Route("RebSKUUpload")]
        public async Task<IActionResult> RebSKUUpload()
        {
            string _Return = "", saveflag = "", insrecordflag = "", continueflag = "F";
            string duplicatedata = "", validationflag = "F";
            string rpartid = "";
            string _comparrecra = "";
            string _whlocation = "";
            string _crarecid = "", _crarecordid = "", _craid = "";
            string saveproduct = "";
            DataClass oDbUtil = null;
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            clib.Clib _clib1 = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _getlocid = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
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
        [Route("GetRebateSKUList")]
        public IActionResult GetRebateList(Param.pRebSKU _ppa)
        {
            string saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mRebSKU> objRebSKU = new List<Model.mRebSKU>();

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
                ds = oDbUtil.Execute_StoreProc_DataSet("RebateSKU_Get", _dal.GetConnectionString(_ppa.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_ppa.querytype)
                            {
                                case "8OY15RI1":
                                    objRebSKU.Add(new Model.mRebSKU()
                                    {
                                        rebskuid = Convert.ToString(ds.Tables[0].Rows[i]["REB_SKU_ID"]),
                                        programcode = Convert.ToString(ds.Tables[0].Rows[i]["PROGRAM_CODE"]),
                                        itemcode = Convert.ToString(ds.Tables[0].Rows[i]["ITEM_CODE"]),
                                        exofitemcode = Convert.ToString(ds.Tables[0].Rows[i]["EXCLUSION_OF_ITEM_CODE"]),
                                        minqty = Convert.ToString(ds.Tables[0].Rows[i]["MIN_QTY"]),
                                        maxqty = Convert.ToString(ds.Tables[0].Rows[i]["MAX_QTY"]),
                                        rebvalue = Convert.ToString(ds.Tables[0].Rows[i]["REBATE_VALUE"]),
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

            var response = (object)null;
            if (saveflag == "T")
            {
                switch (_ppa.querytype)
                {
                    case "8OY15RI1":

                        response = new
                        {
                            Success = true,
                            Responsedata = objRebSKU,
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
