using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using dataclass;
using Microsoft.AspNetCore.Mvc;
using masters.Param;
using masters.Model;
using checkduplicate;
using clib;
using globalservices;
using Microsoft.Extensions.Configuration;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrintTypeController : ControllerBase
    {

        [HttpPost]
        [Route("GetPrintType")]
        public IActionResult GetPrintType(pPrintType _ppt)
        {
            string SuccessFlag = "F";
            string _Return = "";
            Helper.Dal _dal = new Helper.Dal();
            List<Model.mPrintType> objprinttype = new List<Model.mPrintType>();

            try
            {



                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppt.querytype);
                oDbUtil.AddParameters("@StatusID ", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppt.statusid);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppt.search);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppt.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppt.id2);


                DataSet dswms = new DataSet();
                dswms = oDbUtil.Execute_StoreProc_DataSet("PrintType_Get", _dal.GetConnectionString(_ppt.tokan));

                if (dswms != null)
                {
                    if (dswms.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dswms.Tables[0].Rows.Count; i++)
                        {
                            switch (_ppt.querytype)
                            {
                                case "1":
                                    objprinttype.Add(new mPrintType()
                                    {
                                        printtypeid = Convert.ToString(dswms.Tables[0].Rows[i]["PRINT_TYPEID"]),
                                        printype = Convert.ToString(dswms.Tables[0].Rows[i]["PRINT_TYPE"]),
                                        moduleid = Convert.ToString(dswms.Tables[0].Rows[i]["MODULEID"]),
                                        value = Convert.ToString(dswms.Tables[0].Rows[i]["VALUE"]),
                                        printmodule = Convert.ToString(dswms.Tables[0].Rows[i]["PRINT_MODULE"]),
                                        isactive = Convert.ToString(dswms.Tables[0].Rows[i]["ISACTIVE"]),
                                        remark = Convert.ToString(dswms.Tables[0].Rows[i]["REMARK"]),
                                    });
                                    break;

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
            catch (Exception)
            {
                SuccessFlag = "F";
                _Return = "Exception Occured";
            }
            var response = (Object)null;
            if (SuccessFlag == "T")
            {
                response = new
                {
                    Success = true,
                    Responsedata = objprinttype,


                };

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
