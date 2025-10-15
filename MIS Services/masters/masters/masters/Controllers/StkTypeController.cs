using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using masters.Model;
using masters.Param;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StkTypeController : Controller
    {
        [HttpPost]
        [Route("GetStkType")]
        public IActionResult GetStkType(pStktype _pstktype)
        {
            string SuccessFlag = "F";
            String _Return = "";
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();

            List<mStkType> _objzone = new List<mStkType>();
            //List<mStkSubType> _osubsubtype = new List<mStkSubType>();
            List<mStkType2> _osubsubtype2 = new List<mStkType2>();
            List<mStkType3> _osubsubtype3 = new List<mStkType3>();

            try
            {

                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pstktype.querytype);
                oDbUtil.AddParameters("@SEARCH", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pstktype.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pstktype.isactive);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pstktype.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pstktype.id2);
                DataSet dswms = new DataSet();
                dswms = oDbUtil.Execute_StoreProc_DataSet("StockType_Get", _dal.GetConnectionString(_pstktype.tokan));
                if (dswms != null)
                {
                    if (dswms.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dswms.Tables[0].Rows.Count; i++)
                        {
                            switch (_pstktype.querytype)
                            {
                                case "1":
                                    _objzone.Add(new mStkType()
                                    {
                                        stktypeid = Convert.ToString(dswms.Tables[0].Rows[i]["STK_TYPE_ID"]),
                                        stktype = Convert.ToString(dswms.Tables[0].Rows[i]["STK_TYPE"]),
                                        stktypeactive = Convert.ToString(dswms.Tables[0].Rows[i]["STK_TYPE_ACTIVE"]),

                                    });
                                    break;
                                case "2":
                                    _osubsubtype2.Add(new mStkType2()
                                    {
                                        stksubtypeid = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE_ID"]),
                                        stktypeid = Convert.ToString(dswms.Tables[0].Rows[i]["STK_TYPE_ID"]),
                                        stksubtype = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE"]),
                                        stksubtypeactive = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE_ACTIVE"]),

                                    });
                                    break;
                                case "3":
                                    _osubsubtype3.Add(new mStkType3()
                                    {
                                        stkremarkid = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE_REMARK_ID"]),
                                        stksubtypeid = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE_ID"]),
                                        stkremark = Convert.ToString(dswms.Tables[0].Rows[i]["STK_REMARK"]),
                                        stkremarkactive = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPERMK_ACTIVE"]),
                                    });
                                    break;
                                    //case "2":
                                    //    _osubsubtype.Add(new mStkSubType()
                                    //    {
                                    //        stktypeid = Convert.ToString(dswms.Tables[0].Rows[i]["STK_TYPE_ID"]),
                                    //        stktype = Convert.ToString(dswms.Tables[0].Rows[i]["STK_TYPE"]),
                                    //        stktypeactive = Convert.ToString(dswms.Tables[0].Rows[i]["STK_TYPE_ACTIVE"]),

                                    //        stksubtypeid = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE_ID"]),
                                    //        stktype1 = Convert.ToString(dswms.Tables[0].Rows[i]["STK_TYPE_ID1"]),
                                    //        stksubtype = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE"]),
                                    //        stksubtypeactive = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE_ACTIVE"]),

                                    //        stkremarkid = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE_REMARK_ID"]),
                                    //        stksubtypeid1 = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPE_ID1"]),
                                    //        stkremark = Convert.ToString(dswms.Tables[0].Rows[i]["STK_REMARK"]),
                                    //        stkremarkactive = Convert.ToString(dswms.Tables[0].Rows[i]["STK_SUBTYPERMK_ACTIVE"]),
                                    //    });
                                    //    break;

                            }
                        }
                        SuccessFlag = "T";
                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = "e~404~o-c-1~Record Not Found";
                    }
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = "e~404~o-c-1~Record Not Found";
                }
            }
            catch (Exception ex)
            {
                SuccessFlag = "F";
                _Return = "ex~700~o-c-1~" + ex.Message;
            }
            finally
            {
                _dal.Dispose();
                _cc.Dispose();
            }
            var response = (Object)null;
            if (SuccessFlag == "T")
            {
                switch (_pstktype.querytype)
                {

                    case "1":
                        response = new
                        {
                            Success = true,
                            Responsedata = _objzone,
                        };
                        break;
                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = _osubsubtype2,
                        };
                        break;
                    case "3":
                        response = new
                        {
                            Success = true,
                            Responsedata = _osubsubtype3,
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

