using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace rptech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RebateSlabController : Controller
    {
        [HttpPost]
        [Route("GetRebSlabMaster")]
        public IActionResult GetRebSlabMaster(Param.pRebateSlab _prsm)
        {
            string _Return = "False";
            string _valuedata = "False";
            double totalpercent;
            string slabvalue = string.Empty;
            string slabpercent;
           
            string saveflag = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();

            List<Model.mRebateSlab> objslabgrid = new List<Model.mRebateSlab>();

            try
            {


                DataClass oDbUtil = new DataClass();
             /*   oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _prsm.querytype);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _prsm.fromdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _prsm.todate);
                oDbUtil.AddParameters("@Id1", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _prsm.id);
                oDbUtil.AddParameters("@Id2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _prsm.id2);
                oDbUtil.AddParameters("@Id3", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _prsm.id3);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _prsm.search);*/

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id2);
                oDbUtil.AddParameters("@ID3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id3);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.fromdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.todate);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("RebateSlab_Get", _dal.GetConnectionString(_prsm.tokan));
                if (ds != null)
                {

                    oDbUtil = new DataClass();
              /*      oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "2");
                    oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                    oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                    oDbUtil.AddParameters("@Id1", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                    oDbUtil.AddParameters("@Id2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _prsm.id2);
                    oDbUtil.AddParameters("@Id3", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                    oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");*/

                    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "Sad75op3");
                    oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                    oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20,"");
                    oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                    oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prsm.id2);
                    oDbUtil.AddParameters("@ID3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                    oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                    oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");

                    DataSet dss = new DataSet();
                    dss = oDbUtil.Execute_StoreProc_DataSet("RebateSlab_Get", _dal.GetConnectionString(_prsm.tokan));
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

                            case "XYY85Rp2":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    objslabgrid.Add(new Model.mRebateSlab()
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
                    else
                    {
                        _Return = _cc.Message("e", "Branch Not Mapped");
                    }
                }
                else
                {
                    _Return = _cc.Message("e", "Category Not Found");
                }

            }
            catch (Exception ex)
            {
                _Return = _cc.Message("ex", "Exception:-" + ex.Message);
            }

            var response = (Object)null;
            if (_Return == "T")
            {
                switch (_prsm.querytype)
                {

                    case "XYY85Rp2":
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


        [HttpPost]
        [Route("GetRebSlabList")]
        public IActionResult GetRebateList(Param.pRebateSlab _ppa)
        {
            string saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mslabgrid> objslabgrid = new List<Model.mslabgrid>();
            List<Model.mslabdetails> objslabdetails = new List<Model.mslabdetails>();

            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.id2);
                oDbUtil.AddParameters("@ID3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.id3);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.fromdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ppa.todate);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("RebateSlab_Get", _dal.GetConnectionString(_ppa.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                       /* for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {*/
                            switch (_ppa.querytype)
                            {
                                case "YLd65oh4":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {

                                    double revenuea = Convert.ToDouble(ds.Tables[0].Rows[i]["REVENUE_A"]);
                                        double revenueb = Convert.ToDouble(ds.Tables[0].Rows[i]["REVENUE_B"]);
                                        //decimal xvalue = Convert.ToDecimal(_prsm.id3);
                                        double total = revenuea - revenueb;
                                        double slabvalue = Convert.ToDouble(_ppa.isactive);


                                        // double _gpercent = Math.Round((total * slabvalue) / 100,0);
                                        double _gpercent = revenuea < 0 ? 0 : Math.Round((total * slabvalue) / 100, 0);

                                        objslabgrid.Add(new Model.mslabgrid()
                                        {
                                            branchcode = Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_CODE"]),
                                            branchname = Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]),
                                            delearcode = Convert.ToString(ds.Tables[0].Rows[i]["DELEAR_CODE"]),
                                            delearname = Convert.ToString(ds.Tables[0].Rows[i]["DELEAR_NAME"]),
                                            revenue = Convert.ToString(ds.Tables[0].Rows[i]["REVENUE_A"]),
                                            revenueb = Convert.ToString(ds.Tables[0].Rows[i]["REVENUE_B"]),
                                            vkorg = Convert.ToString(ds.Tables[0].Rows[i]["VKORG"]),
                                            pgr = Convert.ToString(ds.Tables[0].Rows[i]["EKGRP"]),
                                            programcode = Convert.ToString(ds.Tables[0].Rows[i]["PROGRAM_CODE"]),
                                            excofitemcode = Convert.ToString(ds.Tables[0].Rows[i]["EXCLUSION_OF_ITEM_CODE"]),
                                            //slabdata= slabvalue,
                                            gpercent = _gpercent,
                                            total = total

                                        });
                        }

                        _Return = "T";
                                    break;

                                case "XLd75ok5":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {

                                    double revenuea = Convert.ToDouble(ds.Tables[0].Rows[i]["REVENUE_A"]);
                                        double revenueb = Convert.ToDouble(ds.Tables[0].Rows[i]["REVENUE_B"]);
                                        //decimal xvalue = Convert.ToDecimal(_prsm.id3);
                                        double total = revenuea - revenueb;
                                        double slabvalue = Convert.ToDouble(_ppa.isactive);


                                        // double _gpercent = Math.Round((total * slabvalue) / 100,0);
                                        double _gpercent = revenuea < 0 ? 0 : Math.Round((total * slabvalue) / 100, 0);
                                        //double gpersum = _gpercent ;
                                        objslabdetails.Add(new Model.mslabdetails()
                                        {
                                            branchcode = Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_CODE"]),
                                            branchname = Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_NAME"]),
                                            delearcode = Convert.ToString(ds.Tables[0].Rows[i]["DELEAR_CODE"]),
                                            delearname = Convert.ToString(ds.Tables[0].Rows[i]["DELEAR_NAME"]),
                                            revenue = Convert.ToString(ds.Tables[0].Rows[i]["REVENUE_A"]),
                                            revenueb = Convert.ToString(ds.Tables[0].Rows[i]["REVENUE_B"]),
                                            vkorg = Convert.ToString(ds.Tables[0].Rows[i]["VKORG"]),
                                            vblen = Convert.ToString(ds.Tables[0].Rows[i]["VBELN"]),
                                            matnr = Convert.ToString(ds.Tables[0].Rows[i]["MATNR"]),
                                            pgr = Convert.ToString(ds.Tables[0].Rows[i]["EKGRP"]),
                                            programcode = Convert.ToString(ds.Tables[0].Rows[i]["PROGRAM_CODE"]),
                                            excofitemcode = Convert.ToString(ds.Tables[0].Rows[i]["EXCLUSION_OF_ITEM_CODE"]),
                                            //slabdata= slabvalue,
                                            gpercent = _gpercent,
                                            total = total,
                                            //gpersum = gpersum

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
                    case "YLd65oh4":
                        response = new
                        {
                            Success = true,
                            Responsedata = objslabgrid,
                        };
                        break;
                    case "XLd75ok5":
                        response = new
                        {
                            Success = true,
                            Responsedata = objslabdetails,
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
