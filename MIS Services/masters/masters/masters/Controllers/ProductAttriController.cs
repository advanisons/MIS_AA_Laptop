using checkduplicate;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using static applications.Param.pCommon;

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAttriController : Controller
    {


        [HttpPost]
        [Route("GetPrdAttribute")]
        public IActionResult GetPrdAttribute(Param.pPrdAttri _ppa)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mPrdAttri1> objPrdAttri1 = new List<Model.mPrdAttri1>();
            List<Model.mPrdAttri2> objPrdAttri2 = new List<Model.mPrdAttri2>();
            List<Model.mPrdAttri3> objPrdAttri3 = new List<Model.mPrdAttri3>();
            List<Model.mMapMat> objMapMat = new List<Model.mMapMat>();
            List<Model.mMapMatData> objMapMatData = new List<Model.mMapMatData>();
            List<Model.mMgrGrp> objMgrGrp = new List<Model.mMgrGrp>();
            List<Model.mCompanymapmgr> objCompanymapmgr = new List<Model.mCompanymapmgr>();
            List<Model.mMgrmapcomp> objMgrmapcomp = new List<Model.mMgrmapcomp>();
            List<Model.mSapMat> objSapMat = new List<Model.mSapMat>();
            List<Model.mSapMatMap> objSapMatMap = new List<Model.mSapMatMap>();
            List<Model.mBranSapMatMap> objBranSapMatMap = new List<Model.mBranSapMatMap>();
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
                ds = oDbUtil.Execute_StoreProc_DataSet("ProductAttribute_Get", _dal.GetConnectionString(_ppa.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_ppa.querytype)
                            {
                                case "4315wBm1":
                                    objPrdAttri1.Add(new Model.mPrdAttri1()
                                    {
                                        attr1id = Convert.ToString(ds.Tables[0].Rows[i]["ATTR1ID"]),
                                        attr1 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                        code = Convert.ToString(ds.Tables[0].Rows[i]["CODE"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                    });
                                    break;
                                case "HX678Wy2":
                                    objPrdAttri2.Add(new Model.mPrdAttri2()
                                    {
                                        attr2id = Convert.ToString(ds.Tables[0].Rows[i]["ATTR2ID"]),
                                        attr2 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE2"]),
                                        code = Convert.ToString(ds.Tables[0].Rows[i]["CODE"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                    });
                                    break;
                                case "Z1j64Lf3":
                                    objPrdAttri3.Add(new Model.mPrdAttri3()
                                    {
                                        attr3id = Convert.ToString(ds.Tables[0].Rows[i]["ATTR3ID"]),
                                        attr3 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                        code3 = Convert.ToString(ds.Tables[0].Rows[i]["CODE3"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                    });
                                    break;
                                case "Y1K68Lf6":
                                    objMapMat.Add(new Model.mMapMat()
                                    {
                                        mmid = Convert.ToString(ds.Tables[0].Rows[i]["MM_ID"]),
                                        mmname = Convert.ToString(ds.Tables[0].Rows[i]["MM_NAME"]),
                                        frommtid = Convert.ToString(ds.Tables[0].Rows[i]["FROM_MT_ID"]),
                                        tomtid = Convert.ToString(ds.Tables[0].Rows[i]["TO_MT_ID"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        mtname = Convert.ToString(ds.Tables[0].Rows[i]["NAME"]),
                                        pname = Convert.ToString(ds.Tables[0].Rows[i]["P_NAME"]),
                                        qname = Convert.ToString(ds.Tables[0].Rows[i]["Q_NAME"]),

                                    });
                                    break;
                                case "Vs466Un7":
                                    objMapMatData.Add(new Model.mMapMatData()
                                    {
                                        mdid = Convert.ToString(ds.Tables[0].Rows[i]["MAPPING_DATA_ID"]),
                                        mmid = Convert.ToString(ds.Tables[0].Rows[i]["MM_ID"]),
                                        mmname = Convert.ToString(ds.Tables[0].Rows[i]["MM_NAME"]),
                                        frmmtvalue = Convert.ToString(ds.Tables[0].Rows[i]["FROM_MT_VALUE"]),
                                        companycode = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_CODE"]),
                                        tomtvalue = Convert.ToString(ds.Tables[0].Rows[i]["TO_MT_VALUE"]),
                                        attr3 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        userid = Convert.ToString(ds.Tables[0].Rows[i]["USER_ID"]),
                                        username = Convert.ToString(ds.Tables[0].Rows[i]["USERNAME"]),
                                        crddt = Convert.ToString(ds.Tables[0].Rows[i]["CREATED_DT"]),

                                    });
                                    break;
                                case "Ss766Un8":
                                    objMgrGrp.Add(new Model.mMgrGrp()
                                    {
                                        pamg_id = Convert.ToString(ds.Tables[0].Rows[i]["PAMG_ID"]),
                                        grpnameid = Convert.ToString(ds.Tables[0].Rows[i]["GROUP_NAME"]),
                                        grpname = Convert.ToString(ds.Tables[0].Rows[i]["RECORD_NAME"]),
                                        mgrid = Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]),
                                        mgr = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        islock = Convert.ToString(ds.Tables[0].Rows[i]["ISLOCK"]),

                                    });
                                    break;
                                case "53TM9oA9":
                                    objCompanymapmgr.Add(new Model.mCompanymapmgr()
                                    {
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["FROM_MT_VALUE"]),
                                        companyname = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                    });
                                    break;
                                case "W1w12R10":
                                    objMgrmapcomp.Add(new Model.mMgrmapcomp()
                                    {
                                        mgr1id = Convert.ToString(ds.Tables[0].Rows[i]["TO_MT_VALUE"]),
                                        mgr1 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["FROM_MT_VALUE"]),

                                    });
                                    break;

                                case "z1X18R11":
                                    objSapMat.Add(new Model.mSapMat()
                                    {
                                        sapid = Convert.ToString(ds.Tables[0].Rows[i]["SAP_ID"]),
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_ID"]),
                                        mgr1id = Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]),
                                        mgr1 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                        pgrid = Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]),
                                        pgr = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE2"]),
                                        mgrid = Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]),
                                        mgr = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        product = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCT"]),
                                        company = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYNAME"]),
                                        companycode = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_CODE"]),

                                    });
                                    break;
                                case "VUT12Y12":
                                    objSapMatMap.Add(new Model.mSapMatMap()
                                    {
                                        sbrhid = Convert.ToString(ds.Tables[0].Rows[i]["SAPBRANCH_ID"]),
                                        branchid = Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_ID"]),
                                        sapid = Convert.ToString(ds.Tables[0].Rows[i]["SAP_ID"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        product = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCT"]),
                                        mgr1id = Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]),
                                        mgr1code = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                        pgrid = Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]),
                                        pgrcode = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE2"]),
                                        mgrid = Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]),
                                        mgrcode = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_ID"]),
                                        branchname = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),
                                        company = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_CODE"]),
                                        loccode = Convert.ToString(ds.Tables[0].Rows[i]["LOCCODE"]),

                                    });
                                    break;
                                case "PUT13Y13":
                                    objBranSapMatMap.Add(new Model.mBranSapMatMap()
                                    {
                                        sbrhid = Convert.ToString(ds.Tables[0].Rows[i]["SAPBRANCH_ID"]),
                                        branchid = Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_ID"]),
                                        sapid = Convert.ToString(ds.Tables[0].Rows[i]["SAP_ID"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        userid = Convert.ToString(ds.Tables[0].Rows[i]["UserId"]),
                                        username = Convert.ToString(ds.Tables[0].Rows[i]["USERNAME"]),
                                        product = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCT"]),
                                        mgr1id = Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]),
                                        mgr1code = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                        pgrid = Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]),
                                        pgrcode = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE2"]),
                                        mgrid = Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]),
                                        mgrcode = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                        companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_ID"]),
                                        branch = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),
                                        loccode = Convert.ToString(ds.Tables[0].Rows[i]["LOCCODE"]),
                                        company = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYNAME"]),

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
                switch (_ppa.querytype)
                {
                    case "4315wBm1":

                        response = new
                        {
                            Success = true,
                            Responsedata = objPrdAttri1,
                        };
                        break;
                    case "HX678Wy2":

                        response = new
                        {
                            Success = true,
                            Responsedata = objPrdAttri2,
                        };
                        break;
                    case "Z1j64Lf3":

                        response = new
                        {
                            Success = true,
                            Responsedata = objPrdAttri3,
                        };
                        break;
                    case "Y1K68Lf6":

                        response = new
                        {
                            Success = true,
                            Responsedata = objMapMat,
                        };
                        break;
                    case "Vs466Un7":
                        response = new
                        {
                            Success = true,
                            Responsedata = objMapMatData,
                        };
                        break;
                    case "Ss766Un8":

                        response = new
                        {
                            Success = true,
                            Responsedata = objMgrGrp,
                        };
                        break;
                    case "53TM9oA9":

                        response = new
                        {
                            Success = true,
                            Responsedata = objCompanymapmgr,
                        };
                        break;
                    case "W1w12R10":

                        response = new
                        {
                            Success = true,
                            Responsedata = objMgrmapcomp,
                        };
                        break;
                    case "z1X18R11":

                        response = new
                        {
                            Success = true,
                            Responsedata = objSapMat,
                        };
                        break;
                    case "VUT12Y12":
                        response = new
                        {
                            Success = true,
                            Responsedata = objSapMatMap,
                        };
                        break;
                    case "PUT13Y13":
                        response = new
                        {
                            Success = true,
                            Responsedata = objBranSapMatMap,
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

        /*   [HttpPost]
           [Route("GetPrdAttribute")]
           public IActionResult GetPrdAttribute(Param.pPrdAttri _ppa)
           {
               String saveflag = "F", _Return = "F";
               DataTable dtmm = new DataTable();
               Helper.Dal _dal = new Helper.Dal();
               globalservices.CommanClass _cc = new CommanClass();
               List<Model.mPrdAttri1> objPrdAttri1 = new List<Model.mPrdAttri1>();
               List<Model.mPrdAttri2> objPrdAttri2 = new List<Model.mPrdAttri2>();
               List<Model.mPrdAttri3> objPrdAttri3 = new List<Model.mPrdAttri3>();
               List<Model.mMapMat> objMapMat = new List<Model.mMapMat>();
               List<Model.mMapMatData> objMapMatData = new List<Model.mMapMatData>();
               List<Model.mMgrGrp> objMgrGrp = new List<Model.mMgrGrp>();
               List<Model.mCompanymapmgr> objCompanymapmgr = new List<Model.mCompanymapmgr>();
               List<Model.mMgrmapcomp> objMgrmapcomp = new List<Model.mMgrmapcomp>();
               List<Model.mSapMat> objSapMat = new List<Model.mSapMat>();
               List<Model.mSapMatMap> objSapMatMap = new List<Model.mSapMatMap>();
               List<Model.mBranSapMatMap> objBranSapMatMap = new List<Model.mBranSapMatMap>();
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
                   ds = oDbUtil.Execute_StoreProc_DataSet("ProductAttribute_Get", _dal.GetConnectionString(_ppa.tokan));
                   if (ds != null)
                   {
                       if (ds.Tables[0].Rows.Count > 0)
                       {
                           for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                           {
                               switch (_ppa.querytype)
                               {
                                   case "4315wBm1":
                                       objPrdAttri1.Add(new Model.mPrdAttri1()
                                       {
                                           attr1id = Convert.ToString(ds.Tables[0].Rows[i]["ATTR1ID"]),
                                           attr1 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                           code = Convert.ToString(ds.Tables[0].Rows[i]["CODE"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                       });
                                       break;
                                   case "HX678Wy2":
                                       objPrdAttri2.Add(new Model.mPrdAttri2()
                                       {
                                           attr2id = Convert.ToString(ds.Tables[0].Rows[i]["ATTR2ID"]),
                                           attr2 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE2"]),
                                           code = Convert.ToString(ds.Tables[0].Rows[i]["CODE"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                       });
                                       break;
                                   case "Z1j64Lf3":
                                       objPrdAttri3.Add(new Model.mPrdAttri3()
                                       {
                                           attr3id = Convert.ToString(ds.Tables[0].Rows[i]["ATTR3ID"]),
                                           attr3 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                           code3 = Convert.ToString(ds.Tables[0].Rows[i]["CODE3"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                       });
                                       break;
                                   case "Y1K68Lf6":
                                       objMapMat.Add(new Model.mMapMat()
                                       {
                                           mmid = Convert.ToString(ds.Tables[0].Rows[i]["MM_ID"]),
                                           mmname = Convert.ToString(ds.Tables[0].Rows[i]["MM_NAME"]),
                                           frommtid = Convert.ToString(ds.Tables[0].Rows[i]["FROM_MT_ID"]),
                                           tomtid = Convert.ToString(ds.Tables[0].Rows[i]["TO_MT_ID"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                           mtname = Convert.ToString(ds.Tables[0].Rows[i]["NAME"]),
                                           pname = Convert.ToString(ds.Tables[0].Rows[i]["P_NAME"]),
                                           qname = Convert.ToString(ds.Tables[0].Rows[i]["Q_NAME"]),

                                       });
                                       break;
                                   case "Vs466Un7":
                                       objMapMatData.Add(new Model.mMapMatData()
                                       {
                                           mdid = Convert.ToString(ds.Tables[0].Rows[i]["MAPPING_DATA_ID"]),
                                           mmid = Convert.ToString(ds.Tables[0].Rows[i]["MM_ID"]),
                                           mmname = Convert.ToString(ds.Tables[0].Rows[i]["MM_NAME"]),
                                           frmmtvalue = Convert.ToString(ds.Tables[0].Rows[i]["FROM_MT_VALUE"]),
                                           locationname = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),
                                           tomtvalue = Convert.ToString(ds.Tables[0].Rows[i]["TO_MT_VALUE"]),
                                           attr3 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                           userid = Convert.ToString(ds.Tables[0].Rows[i]["USER_ID"]),
                                           username = Convert.ToString(ds.Tables[0].Rows[i]["USERNAME"]),
                                           crddt = Convert.ToString(ds.Tables[0].Rows[i]["CREATED_DT"]),

                                       });
                                       break;
                                   case "Ss766Un8":
                                       objMgrGrp.Add(new Model.mMgrGrp()
                                       {
                                           pamg_id = Convert.ToString(ds.Tables[0].Rows[i]["PAMG_ID"]),
                                           grpnameid = Convert.ToString(ds.Tables[0].Rows[i]["GROUP_NAME"]),
                                           grpname = Convert.ToString(ds.Tables[0].Rows[i]["RECORD_NAME"]),
                                           mgrid = Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]),
                                           mgr = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                           islock = Convert.ToString(ds.Tables[0].Rows[i]["ISLOCK"]),

                                       });
                                       break;
                                   case "53TM9oA9":
                                       objCompanymapmgr.Add(new Model.mCompanymapmgr()
                                       {
                                           companyid = Convert.ToString(ds.Tables[0].Rows[i]["FROM_MT_VALUE"]),
                                           companyname = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                       });
                                       break;
                                   case "W1w12R10":
                                       objMgrmapcomp.Add(new Model.mMgrmapcomp()
                                       {
                                           mgr1id = Convert.ToString(ds.Tables[0].Rows[i]["TO_MT_VALUE"]),
                                           mgr1 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                           companyid = Convert.ToString(ds.Tables[0].Rows[i]["FROM_MT_VALUE"]),

                                       });
                                       break;

                                   case "z1X18R11":
                                       objSapMat.Add(new Model.mSapMat()
                                       {
                                           sapid = Convert.ToString(ds.Tables[0].Rows[i]["SAP_ID"]),
                                           companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_ID"]),
                                           companyname = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYNAME"]),
                                           mgr1id = Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]),
                                           mgr1 = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                           pgrid = Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]),
                                           pgr = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE2"]),
                                           mgrid = Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]),
                                           mgr = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                       });
                                       break;
                                   case "VUT12Y12":
                                       objSapMatMap.Add(new Model.mSapMatMap()
                                       {
                                           sbrhid = Convert.ToString(ds.Tables[0].Rows[i]["SAPBRANCH_ID"]),
                                           branchid = Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_ID"]),
                                           sapid = Convert.ToString(ds.Tables[0].Rows[i]["SAP_ID"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                           product = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCT"]),
                                           mgr1id = Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]),
                                           mgr1code = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                           pgrid = Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]),
                                           pgrcode = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE2"]),
                                           mgrid = Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]),
                                           mgrcode = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                           companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_ID"]),
                                           company = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),
                                           loccode = Convert.ToString(ds.Tables[0].Rows[i]["LOCCODE"]),

                                       });
                                       break;
                                   case "PUT13Y13":
                                       objBranSapMatMap.Add(new Model.mBranSapMatMap()
                                       {
                                           sbrhid = Convert.ToString(ds.Tables[0].Rows[i]["SAPBRANCH_ID"]),
                                           branchid = Convert.ToString(ds.Tables[0].Rows[i]["BRANCH_ID"]),
                                           sapid = Convert.ToString(ds.Tables[0].Rows[i]["SAP_ID"]),
                                           isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                           userid = Convert.ToString(ds.Tables[0].Rows[i]["UserId"]),
                                           username = Convert.ToString(ds.Tables[0].Rows[i]["USERNAME"]),
                                           product = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCT"]),
                                           mgr1id = Convert.ToString(ds.Tables[0].Rows[i]["MGR1_ID"]),
                                           mgr1code = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                           pgrid = Convert.ToString(ds.Tables[0].Rows[i]["PGR_ID"]),
                                           pgrcode = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE2"]),
                                           mgrid = Convert.ToString(ds.Tables[0].Rows[i]["MGR_ID"]),
                                           mgrcode = Convert.ToString(ds.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                           companyid = Convert.ToString(ds.Tables[0].Rows[i]["COMPANY_ID"]),
                                           branch = Convert.ToString(ds.Tables[0].Rows[i]["LOCATIONNAME"]),
                                           loccode = Convert.ToString(ds.Tables[0].Rows[i]["LOCCODE"]),
                                           company = Convert.ToString(ds.Tables[0].Rows[i]["COMPANYNAME"]),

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
                   switch (_ppa.querytype)
                   {
                       case "4315wBm1":

                           response = new
                           {
                               Success = true,
                               Responsedata = objPrdAttri1,
                           };
                           break;
                       case "HX678Wy2":

                           response = new
                           {
                               Success = true,
                               Responsedata = objPrdAttri2,
                           };
                           break;
                       case "Z1j64Lf3":

                           response = new
                           {
                               Success = true,
                               Responsedata = objPrdAttri3,
                           };
                           break;
                       case "Y1K68Lf6":

                           response = new
                           {
                               Success = true,
                               Responsedata = objMapMat,
                           };
                           break;
                       case "Vs466Un7":

                           response = new
                           {
                               Success = true,
                               Responsedata = objMapMatData,
                           };
                           break;
                       case "Ss766Un8":

                           response = new
                           {
                               Success = true,
                               Responsedata = objMgrGrp,
                           };
                           break;
                       case "53TM9oA9":

                           response = new
                           {
                               Success = true,
                               Responsedata = objCompanymapmgr,
                           };
                           break;
                       case "W1w12R10":

                           response = new
                           {
                               Success = true,
                               Responsedata = objMgrmapcomp,
                           };
                           break;
                       case "z1X18R11":

                           response = new
                           {
                               Success = true,
                               Responsedata = objSapMat,
                           };
                           break;
                       case "PUT13Y13":

                           response = new
                           {
                               Success = true,
                               Responsedata = objBranSapMatMap,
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

        [HttpPost]
        [Route("SavePrdAttribute")]
        public async Task<IActionResult> SavePrdAttribute()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string PAID = "";
            string _dcheckCode, _dcheckDesc;
            try
            {
               

                    _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _desc = Convert.ToString(formCollection["Description"]);
                string _code = Convert.ToString(formCollection["Code"]);
                string _attritable = Convert.ToString(formCollection["Attritable"]);

               
                    switch (_attritable)
                    {
                        case "1": //mgr
                        string _checkdupCode = _cd.CheckDuplicateRecord("CODE", "PRODUCT_ATTRIBUTE1", _code);
                        if (_checkdupCode == "NF")
                        {
                            _dcheckCode = "NF";
                        }
                        else
                        {
                            _dcheckCode = _code;
                        }
                        string _checkdupDesc = _cd.CheckDuplicateRecord("ATTRIBUTE1", "PRODUCT_ATTRIBUTE1", _desc);
                        if (_checkdupDesc == "NF")
                        {
                            _dcheckDesc = "NF";
                        }
                        else
                        {
                            _dcheckDesc = _desc;
                        }

                        
                        if (_dcheckCode == "NF" && _dcheckDesc == "NF")
                        {
                            DataSet ds1 = new DataSet();
                            ds1 = _clib.ExecuteProcedures("SeqVal", "PRDATTRI1_SEQ");
                            PAID = Convert.ToString(ds1.Tables[0].Rows[0][0]);
                            if (ds1 != null)
                            {
                                PAID = Convert.ToString(ds1.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                PAID = "";
                            }
                            if (PAID != "")
                            {
                                String Insert = "Insert Into PRODUCT_ATTRIBUTE1 (ATTR1ID,ATTRIBUTE1,CODE) Values (" +
                               Convert.ToInt32(PAID) + ", " +
                                "'" + Convert.ToString(_desc) + "'" + "," +
                                        "'" + Convert.ToString(_code) + "')";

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
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Duplicate Record Found = " + _dcheckCode + " " + _dcheckDesc);
                        }
                        break;
                        case "2"://pgr
                        string _checkdupCode2 = _cd.CheckDuplicateRecord("CODE", "PRODUCT_ATTRIBUTE2", _code);
                        if (_checkdupCode2 == "NF")
                        {
                            _dcheckCode = "NF";
                        }
                        else
                        {
                            _dcheckCode = _code;
                        }
                        string _checkdupDesc2 = _cd.CheckDuplicateRecord("ATTRIBUTE2", "PRODUCT_ATTRIBUTE2", _desc);
                        if (_checkdupDesc2 == "NF")
                        {
                            _dcheckDesc = "NF";
                        }
                        else
                        {
                            _dcheckDesc = _desc;
                        }


                        if (_dcheckCode == "NF" && _dcheckDesc == "NF")
                        {
                            DataSet ds2 = new DataSet();
                            ds2 = _clib.ExecuteProcedures("SeqVal", "PRDATTRI2_SEQ");
                            PAID = Convert.ToString(ds2.Tables[0].Rows[0][0]);
                            if (ds2 != null)
                            {
                                PAID = Convert.ToString(ds2.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                PAID = "";
                            }
                            if (PAID != "")
                            {
                                String Insert = "Insert Into PRODUCT_ATTRIBUTE2 (ATTR2ID,ATTRIBUTE2,CODE) Values (" +
                                                      Convert.ToInt32(PAID) + ", " +
                                                       "'" + Convert.ToString(_desc)+ "'" + "," +
                                                               "'" + Convert.ToString(_code) + "')";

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
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Duplicate Record Found = " + _dcheckCode + " " + _dcheckDesc);
                        }
                        break; 
                        case "3"://mgr1
                        string _checkdupCode3 = _cd.CheckDuplicateRecord("CODE", "PRODUCT_ATTRIBUTE3", _code);
                        if (_checkdupCode3 == "NF")
                        {
                            _dcheckCode = "NF";
                        }
                        else
                        {
                            _dcheckCode = _code;
                        }
                        string _checkdupDesc3 = _cd.CheckDuplicateRecord("ATTRIBUTE3", "PRODUCT_ATTRIBUTE3", _desc);
                        if (_checkdupDesc3 == "NF")
                        {
                            _dcheckDesc = "NF";
                        }
                        else
                        {
                            _dcheckDesc = _desc;
                        }


                        if (_dcheckCode == "NF" && _dcheckDesc == "NF")
                        {
                            DataSet ds3 = new DataSet();
                            ds3 = _clib.ExecuteProcedures("SeqVal", "PRDATTRI3_SEQ");
                            PAID = Convert.ToString(ds3.Tables[0].Rows[0][0]);
                            if (ds3 != null)
                            {
                                PAID = Convert.ToString(ds3.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                PAID = "";
                            }
                            if (PAID != "")
                            {
                                String Insert = "Insert Into PRODUCT_ATTRIBUTE3 (ATTR3ID,ATTRIBUTE3,CODE3) Values (" +
                                                      Convert.ToInt32(PAID) + ", " +
                                                       "'" + Convert.ToString(_desc) + "'" + "," +
                                                               "'" + Convert.ToString(_code) + "')";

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
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Duplicate Record Found = " + _dcheckCode + " " + _dcheckDesc);
                        }
                        break; 
                        case "4":
                        string _checkdupCode4 = _cd.CheckDuplicateRecord("CODE", "PRODUCT_ATTRIBUTE4", _code);
                        if (_checkdupCode4 == "NF")
                        {
                            _dcheckCode = "NF";
                        }
                        else
                        {
                            _dcheckCode = _code;
                        }
                        string _checkdupDesc4 = _cd.CheckDuplicateRecord("ATTRIBUTE4", "PRODUCT_ATTRIBUTE4", _desc);
                        if (_checkdupDesc4 == "NF")
                        {
                            _dcheckDesc = "NF";
                        }
                        else
                        {
                            _dcheckDesc = _desc;
                        }


                        if (_dcheckCode == "NF" && _dcheckDesc == "NF")
                        {
                            DataSet ds4 = new DataSet();
                            ds4 = _clib.ExecuteProcedures("SeqVal", "PRDATTRI4_SEQ");
                            PAID = Convert.ToString(ds4.Tables[0].Rows[0][0]);
                            if (ds4 != null)
                            {
                                PAID = Convert.ToString(ds4.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                PAID = "";
                            }
                            if (PAID != "")
                            {
                                String Insert = "Insert Into PRODUCT_ATTRIBUTE4 (ATTR4ID,ATTRIBUTE4,CODE4) Values (" +
                                                      Convert.ToInt32(PAID) + ", " +
                                                       "'" + Convert.ToString(_desc).ToUpper() + "'" + "," +
                                                               "'" + Convert.ToString(_code).ToUpper() + "')";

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
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Duplicate Record Found = " + _dcheckCode + " " + _dcheckDesc);
                        }
                        break; 
                        case "5":
                        string _checkdupCode5 = _cd.CheckDuplicateRecord("CODE", "PRODUCT_ATTRIBUTE5", _code);
                        if (_checkdupCode5 == "NF")
                        {
                            _dcheckCode = "NF";
                        }
                        else
                        {
                            _dcheckCode = _code;
                        }
                        string _checkdupDesc5 = _cd.CheckDuplicateRecord("ATTRIBUTE1", "PRODUCT_ATTRIBUTE5", _desc);
                        if (_checkdupDesc5 == "NF")
                        {
                            _dcheckDesc = "NF";
                        }
                        else
                        {
                            _dcheckDesc = _desc;
                        }


                        if (_dcheckCode == "NF" && _dcheckDesc == "NF")
                        {
                            DataSet ds5 = new DataSet();
                            ds5 = _clib.ExecuteProcedures("SeqVal", "PRDATTRI5_SEQ");
                            PAID = Convert.ToString(ds5.Tables[0].Rows[0][0]);
                            if (ds5 != null)
                            {
                                PAID = Convert.ToString(ds5.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                PAID = "";
                            }
                            if (PAID != "")
                            {
                                String Insert = "Insert Into PRODUCT_ATTRIBUTE5 (ATTR5ID,ATTRIBUTE5,CODE5) Values (" +
                                                      Convert.ToInt32(PAID) + ", " +
                                                       "'" + Convert.ToString(_desc).ToUpper() + "'" + "," +
                                                               "'" + Convert.ToString(_code).ToUpper() + "')";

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
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Duplicate Record Found = " + _dcheckCode + " " + _dcheckDesc);
                        }
                        break;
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
                _cd.Dispose();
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
        [Route("UpdatePrdAttribute")]
        public async Task<IActionResult> UpdatePrdAttribute()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string PAID = "";

            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _desc = Convert.ToString(formCollection["Description"]);
                string _code = Convert.ToString(formCollection["Code"]);
                string _attritable = Convert.ToString(formCollection["Attritable"]);
                string _upid = Convert.ToString(formCollection["Upid"]);


                switch (_attritable)
                {
                    case "1":
                        string Upadte1 = " Update   PRODUCT_ATTRIBUTE1 Set " +
              " ATTRIBUTE1= " + "'" + Convert.ToString(_desc) + "'" + "," +
              " CODE= " + "'" + Convert.ToString(_code) + "'" +
              " WHERE ATTR1ID  =" + Convert.ToInt32(_upid);

                        if (_clib.ExecuteSQL(Upadte1) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Updated Successfully");
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Error in Record Saving");
                        }
                        break;
                    case "2":
                        string Upadte2 = " Update   PRODUCT_ATTRIBUTE2 Set " +
           " ATTRIBUTE2= " + "'" + Convert.ToString(_desc) + "'" + "," +
           " CODE= " + "'" + Convert.ToString(_code) + "'" +
           " WHERE ATTR2ID  =" + Convert.ToInt32(_upid);

                        if (_clib.ExecuteSQL(Upadte2) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Updated Successfully");
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Error in Record Saving");
                        }
                        break;
                    case "3":
                        string Upadte3 = " Update   PRODUCT_ATTRIBUTE3 Set " +
           " ATTRIBUTE3= " + "'" + Convert.ToString(_desc) + "'" + "," +
           " CODE3= " + "'" + Convert.ToString(_code) + "'" +
           " WHERE ATTR3ID  =" + Convert.ToInt32(_upid);

                        if (_clib.ExecuteSQL(Upadte3) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Updated Successfully");
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Error in Record Saving");
                        }
                        break;
                    case "4":
                        string Upadte4 = " Update   PRODUCT_ATTRIBUTE4 Set " +
            " ATTRIBUTE4= " + "'" + Convert.ToString(_desc) + "'" + "," +
            " CODE= " + "'" + Convert.ToString(_code) + "'" +
            " WHERE ATTR4ID  =" + Convert.ToInt32(_upid);

                        if (_clib.ExecuteSQL(Upadte4) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Updated Successfully");
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Error in Record Saving");
                        }
                        break;
                    case "5":
                        string Upadte5 = " Update   PRODUCT_ATTRIBUTE5 Set " +
             " ATTRIBUTE5= " + "'" + Convert.ToString(_desc) + "'" + "," +
             " CODE= " + "'" + Convert.ToString(_code) + "'" +
             " WHERE ATTR5ID  =" + Convert.ToInt32(_upid);

                        if (_clib.ExecuteSQL(Upadte5) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Updated Successfully");
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Error in Record Saving");
                        }
                        break;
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
        [Route("MappingMatrixSave")]
        public async Task<IActionResult> MappingMatrixSave()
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
            string mapmatid = "";
            string _checkdupre;
            string _newrecno = "";

            try
            {

            
                string _frmmtid = Convert.ToString(formCollection["frmmtid"]);
                string _mmid = Convert.ToString(formCollection["mmid"]);
                string _tomtid = Convert.ToString(formCollection["tomtid"]);
                string _userid = Convert.ToString(formCollection["userid"]);

               
              
                    _clib.Connect();
                    _clib.Begin();

                   
                    string[] tomtid = _tomtid.Split(",");
                    for (int i = 0; i < tomtid.Count(); i++)
                    {
                        string _checkdupuser = _cd.CheckDuplicateRecord("CONVERT(VARCHAR,FROM_MT_VALUE)+" + "'#'" + "+CONVERT(VARCHAR,TO_MT_VALUE)",
                         "MAPPING_DATA", _frmmtid + "#" + tomtid[i]);
                        if (_checkdupuser == "NF")
                        {
                            _checkdupre = "NF";
                        }
                        else
                        {
                            if (i == 0)
                            {
                                _newrecno = tomtid[i];
                            }
                            else
                            {
                                _newrecno = _newrecno + "," + tomtid[i];
                            }
                            _checkdupre = tomtid[i];
                        }


                        if (_checkdupre == "NF")
                        {
                            DataSet ds = new DataSet();
                            ds = _clib.ExecuteProcedures("SeqVal", "MapMatData_ID_SEQ");
                            mapmatid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            if (ds != null && ds.Tables[0].Rows.Count > 0)
                            {
                            mapmatid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                            mapmatid = "";
                            }
                            if (mapmatid != "")
                            {
                                String Insert = "Insert Into MAPPING_DATA (MAPPING_DATA_ID, MM_ID, FROM_MT_VALUE, TO_MT_VALUE,USER_ID) Values (" +
                                         Convert.ToInt32(mapmatid) + ", " +
                                               +Convert.ToInt32(_mmid) + ", " +
                                               "'" + Convert.ToString(_frmmtid) + "'"+ ", " +
                                         + Convert.ToInt32(tomtid[i]) + ", " +
                                      + Convert.ToInt32(_userid) + ")";
                                if (_clib.ExecuteTSQL(Insert) == true)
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
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("i", "Duplicate Record Found= " + _checkdupuser);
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
        [Route("MgrGroupingSave")]
        public async Task<IActionResult> MgrGroupingSave()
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
            string mgid = "";
            string _checkdupre;
            string _newrecno = "";

            try
            {
                string _mgrid = Convert.ToString(formCollection["mgrid"]);
                string _grpnameid = Convert.ToString(formCollection["grpnameid"]);
                _clib.Connect();
                _clib.Begin();


                string[] mgrid = _mgrid.Split(",");
                for (int i = 0; i < mgrid.Count(); i++)
                {
                    string _checkdupuser = _cd.CheckDuplicateRecord("CONVERT(VARCHAR,GROUP_NAME)+" + "'#'" + "+CONVERT(VARCHAR,MGR_ID)",
                     "PRODUCT_ATTR_MGR_GRP", _grpnameid + "#" + mgrid[i]);
                    if (_checkdupuser == "NF")
                    {
                        _checkdupre = "NF";
                    }
                    else
                    {
                        if (i == 0)
                        {
                            _newrecno = mgrid[i];
                        }
                        else
                        {
                            _newrecno = _newrecno + "," + mgrid[i];
                        }
                        _checkdupre = mgrid[i];
                    }


                    if (_checkdupre == "NF")
                    {
                        DataSet ds = new DataSet();
                        ds = _clib.ExecuteProcedures("SeqVal", "MGRGRP_ID_SEQ");
                        mgid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                        if (ds != null && ds.Tables[0].Rows.Count > 0)
                        {
                            mgid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                        }
                        else
                        {
                            mgid = "";
                        }
                        if (mgid != "")
                        {
                            String Insert = "Insert Into PRODUCT_ATTR_MGR_GRP (PAMG_ID,GROUP_NAME,MGR_ID) Values (" +
                                     Convert.ToInt32(mgid) + ", " +
                                      Convert.ToInt32(_grpnameid) + ", " +
                                     +Convert.ToInt32(mgrid[i]) +")";
                            if (_clib.ExecuteTSQL(Insert) == true)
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
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("i", "Duplicate Record Found= " + _checkdupuser);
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
        [Route("MGRGrpislock")]
        public IActionResult MGRGrpislock(Param.pmgrgrplock _pd)
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pd.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pd.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {
                _clib.Connect();
                _clib.Begin();
               
                string Upadte = "Update " + _pd.tablename + " Set " +
                _pd.fieldname1 +"= " + Convert.ToInt32(_pd.id1) +  
                " WHERE " + _pd.fieldname + " = " + Convert.ToInt32(_pd.id);
                if (_clib.ExecuteTSQL(Upadte) == true)
                    {
                        SuccessFlag = "T";
                    }
                    else
                    {
                        SuccessFlag = "F";
                        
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
                    _Return = _cc.Message("e", "Error In Deleting Record.");
                }
                /*}*/

            }
            catch (Exception ex)
            {
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
                _cd.Dispose();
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
