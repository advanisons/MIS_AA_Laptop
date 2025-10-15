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
    public class PartyTypeController : Controller
    {
        [HttpPost]
        [Route("GetPartyType")]
        public IActionResult GetPartyType(Param.pPartyType _pt)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mPartyType> objpartytpe = new List<Model.mPartyType>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pt.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pt.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pt.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pt.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pt.id2);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("PartyType_Get", _dal.GetConnectionString(_pt.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            objpartytpe.Add(new Model.mPartyType()
                            {

                                partytypeid = Convert.ToString(ds.Tables[0].Rows[i]["PARTYTYPEID"]),
                                partytype = Convert.ToString(ds.Tables[0].Rows[i]["PARTYTYPE"]),
                                partycode = Convert.ToString(ds.Tables[0].Rows[i]["PARTYCODE"]),
                                isActive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                            });
                        }

                        saveflag = "T";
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

            if (saveflag == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = objpartytpe,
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
        [Route("SavePartyType")]
        public async Task<IActionResult> SavePartyType()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string CID = "";

            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string _desc = Convert.ToString(formCollection["Description"]);
                string _partycode = Convert.ToString(formCollection["PartyCode"]);
                string _isactive = Convert.ToString(formCollection["IsActive"]);
                string _CID = Convert.ToString(formCollection["CID"]);

                DataSet ds = new DataSet();
                ds = _clib.ExecuteProcedures("SeqVal", "PARTYTYPE_SEQ");
                CID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                if (ds != null)
                {
                    CID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                }
                else
                {
                    CID = "";
                }
                if (CID != "")
                {
                    String Insert = "Insert Into PARTYTYPE (PARTYTYPEID,PARTYTYPE,PARTYCODE,ISACTIVE) Values (" +
                            Convert.ToInt32(CID) + ", " +
                             "'" + Convert.ToString(_desc).ToUpper() + "'" + "," +
                                     "'" + Convert.ToString(_partycode).ToUpper() + "'" + "," +
                                      Convert.ToInt32(_isactive) + ")";
                    if (_clib.ExecuteSQL(Insert) == true)
                    {
                        saveflag = "T";
                        _Return = _cc.Message("s", "Saved Successfully");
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

            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);

            }
            finally
            {
                _dal.Dispose();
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
        [Route("UpdatePartyType")]
        public async Task<IActionResult> UpdatePartyType()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string CID = "";

            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string _desc = Convert.ToString(formCollection["Description"]);
                string _partycode = Convert.ToString(formCollection["PartyCode"]);
                string _isactive = Convert.ToString(formCollection["IsActive"]);
                string _CID = Convert.ToString(formCollection["CID"]);


                string Upadte = " Update PARTYTYPE Set " +
              " PARTYTYPE= " + "'" + Convert.ToString(_desc).ToUpper() + "'" + "," +
              " PARTYCODE= " + "'" + Convert.ToString(_partycode).ToUpper() + "'" + "," +
              " ISACTIVE= " + Convert.ToInt32(_isactive) +
              " WHERE PARTYTYPEID  =" + Convert.ToInt32(_CID);

                if (_clib.ExecuteSQL(Upadte) == true)
                {
                    saveflag = "T";
                    _Return = _cc.Message("s", "Updated Successfully");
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
