using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace rptech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YearsController : Controller
    {
        [HttpPost]
        [Route("GetMonthsList")]
        public IActionResult GetMonthsList(Param.pYears _ppa)
        {
            string saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mYears> objYears = new List<Model.mYears>();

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
                ds = oDbUtil.Execute_StoreProc_DataSet("Years_Get", _dal.GetConnectionString(_ppa.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_ppa.querytype)
                            {
                                case "Q1118Sp1":
                                    objYears.Add(new Model.mYears()
                                    {
                                        yearid = Convert.ToString(ds.Tables[0].Rows[i]["YEARID"]),
                                        yearname = Convert.ToString(ds.Tables[0].Rows[i]["YEARNAME"]),
                                        yearcode = Convert.ToString(ds.Tables[0].Rows[i]["YEARCODE"]),
                                        series = Convert.ToString(ds.Tables[0].Rows[i]["SERIES"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        fyyear = Convert.ToString(ds.Tables[0].Rows[i]["FY_YEAR"]),
                                        startdt = Convert.ToString(ds.Tables[0].Rows[i]["START_DT"]),
                                        enddt = Convert.ToString(ds.Tables[0].Rows[i]["END_DT"]),
                                        startdtn = Convert.ToString(ds.Tables[0].Rows[i]["START_DTN"]),
                                        enddtn = Convert.ToString(ds.Tables[0].Rows[i]["END_DTN"]),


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
                    case "Q1118Sp1":

                        response = new
                        {
                            Success = true,
                            Responsedata = objYears,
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
