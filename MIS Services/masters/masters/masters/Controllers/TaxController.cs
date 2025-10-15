using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using masters.Param;
using masters.Model;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxController : Controller
    {

        [HttpPost]
        [Route("TaxDetails")]
        public IActionResult GetTaxDetails(pTax.pTaxDetails _TD)
        {
            String saveflag = "F", _Return = "F";
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();

            List<mTax.mTaxDetails> objtaxdetail = new List<mTax.mTaxDetails>();

            List<mTax.mTaxCompStateWise> objtaxCompStateWise = new List<mTax.mTaxCompStateWise>();
            List<mTax.mTaxStateWise> objtaxStateWise = new List<mTax.mTaxStateWise>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _TD.querytype);
                oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _TD.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _TD.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _TD.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _TD.id2);

                DataSet dsTax = new DataSet();
                dsTax = oDbUtil.Execute_StoreProc_DataSet("TaxDetail_Get", _dal.GetConnectionString(_TD.tokan));
                if (dsTax != null)
                {
                    if (dsTax.Tables[0].Rows.Count > 0)
                    {
                        switch (_TD.querytype)
                        {
                            case "1":
                                for (int i = 0; i < dsTax.Tables[0].Rows.Count; i++)
                                {
                                    objtaxdetail.Add(new mTax.mTaxDetails()
                                    {
                                        accname = Convert.ToString(dsTax.Tables[0].Rows[i]["ACC_NAME"]),
                                        taxdetailid = Convert.ToString(dsTax.Tables[0].Rows[i]["TAXDETAILID"]),
                                        taxname = Convert.ToString(dsTax.Tables[0].Rows[i]["TAXNAME"]),
                                        taxrate = Convert.ToString(dsTax.Tables[0].Rows[i]["TAXRATE"]),
                                        accid = Convert.ToString(dsTax.Tables[0].Rows[i]["ACC_ID"]),
                                        stateid = Convert.ToString(dsTax.Tables[0].Rows[i]["STATE_ID"]),
                                        statename = Convert.ToString(dsTax.Tables[0].Rows[i]["STATE_NAME"]),
                                        statecode = Convert.ToString(dsTax.Tables[0].Rows[i]["STATE_CODE"]),
                                        isactive = Convert.ToString(dsTax.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                }
                                break;
                            case "2":
                                for (int i = 0; i < dsTax.Tables[0].Rows.Count; i++)
                                {
                                    
                                    objtaxStateWise.Add(new mTax.mTaxStateWise()
                                    {
                                        accname = Convert.ToString(dsTax.Tables[0].Rows[i]["ACC_NAME"]),
                                        taxdetailid = Convert.ToString(dsTax.Tables[0].Rows[i]["TAXDETAILID"]),
                                        taxname = Convert.ToString(dsTax.Tables[0].Rows[i]["TAXNAME"]),
                                        taxrate = Convert.ToString(dsTax.Tables[0].Rows[i]["TAXRATE"]),
                                        accid = Convert.ToString(dsTax.Tables[0].Rows[i]["ACC_ID"]),
                                        stateid = Convert.ToString(dsTax.Tables[0].Rows[i]["STATE_ID"]),
                                        statename = Convert.ToString(dsTax.Tables[0].Rows[i]["STATE_NAME"]),
                                        statecode = Convert.ToString(dsTax.Tables[0].Rows[i]["STATE_CODE"]),
                                        isactive = Convert.ToString(dsTax.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                }
                                for (int i = 0; i < dsTax.Tables[1].Rows.Count; i++)
                                {
                                   
                                    objtaxCompStateWise.Add(new mTax.mTaxCompStateWise()
                                    {
                                        accname = Convert.ToString(dsTax.Tables[1].Rows[i]["ACC_NAME"]),
                                        taxcopmledgid = Convert.ToString(dsTax.Tables[1].Rows[i]["TAX_COMPONENT_LEDGERID"]),
                                        taxcompper = Convert.ToString(dsTax.Tables[1].Rows[i]["TAX_COMPONENT_PER"]),
                                        taxcompseries = Convert.ToString(dsTax.Tables[1].Rows[i]["TAX_COM_SERIES"]),
                                        taxcompid = Convert.ToString(dsTax.Tables[1].Rows[i]["TAXCOMPONENTID"]),
                                        taxdtlid = Convert.ToString(dsTax.Tables[1].Rows[i]["TAXDETAILID"]),
                                    });
                                }
                                break;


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
                    _Return = _cc.Message("e", "Record Not Found");
                }
            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("e", ex.Message);
            }

            var response = (Object)null;
            if (saveflag == "T")
            {
                switch (_TD.querytype)
                {
                    case "1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objtaxdetail,

                        };
                        break;
                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objtaxStateWise,
                            Responsedata1 = objtaxCompStateWise,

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

