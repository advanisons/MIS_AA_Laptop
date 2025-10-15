using dataclass;
using globalservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace rptech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RebClaimQTYController : Controller
    {
        [HttpPost]
        [Route("GetRebClaimQtyList")]
        public IActionResult GetRebateList(Param.pRebateClaimQty _ppa)
        {
            string saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mRebateClaimQtySum> objRebateClaimQtySum = new List<Model.mRebateClaimQtySum>();
            List<Model.mRebateClaimQtyDtl> objRebateClaimQtyDtl = new List<Model.mRebateClaimQtyDtl>();

            try
            {
                string _fdt = _ppa.fromdate;
                var datestring = _fdt;
                var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                string _fdate = date.ToString("dd-MMM-yyyy");

                string _tdt = _ppa.todate;
                var tdatestring = _tdt;
                var tdate = DateTime.Parse(new string(tdatestring.Take(24).ToArray()));
                string _tdate = tdate.ToString("dd-MMM-yyyy");

                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.id2);
                oDbUtil.AddParameters("@ID3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.id3);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _fdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _tdate);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("RebateClaimQTY_Get", _dal.GetConnectionString(_ppa.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        switch (_ppa.querytype)
                        {
                            case "0kL5mCm1":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {

                                    objRebateClaimQtySum.Add(new Model.mRebateClaimQtySum()
                                    {
                                        shipcode = Convert.ToString(ds.Tables[0].Rows[i]["SHIPTOCODE"]),
                                        shipname = Convert.ToString(ds.Tables[0].Rows[i]["SHIPTONAME"]),
                                        matnr = Convert.ToString(ds.Tables[0].Rows[i]["MATNR"]),
                                        qty = Convert.ToString(ds.Tables[0].Rows[i]["Qty"]),
                                        claimvalue = Convert.ToString(ds.Tables[0].Rows[i]["ClaimValue"]),
                                        rebvalue = Convert.ToString(ds.Tables[0].Rows[i]["REBATE_VALUE"]),
                                    });
                                }

                                _Return = "T";
                                break;
                            case "kl89mCe2":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {

                                    objRebateClaimQtyDtl.Add(new Model.mRebateClaimQtyDtl()
                                    {
                                        shipcode = Convert.ToString(ds.Tables[0].Rows[i]["SHIPTOCODE"]),
                                        shipname = Convert.ToString(ds.Tables[0].Rows[i]["SHIPTONAME"]),
                                        matnr = Convert.ToString(ds.Tables[0].Rows[i]["MATNR"]),
                                        qty = Convert.ToString(ds.Tables[0].Rows[i]["Qty"]),
                                        claimvalue = Convert.ToString(ds.Tables[0].Rows[i]["ClaimValue"]),
                                        rebvalue = Convert.ToString(ds.Tables[0].Rows[i]["REBATE_VALUE"]),
                                        invoiceno = Convert.ToString(ds.Tables[0].Rows[i]["VBELN"]),
                                    });
                                }

                                _Return = "T";
                                break;


                        }

                        saveflag = "T";
                        /* }*/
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
                    case "0kL5mCm1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objRebateClaimQtySum,
                        };
                        break;
                    case "kl89mCe2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objRebateClaimQtyDtl,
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
