using checkduplicate;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Net;
using System.Xml.Linq;

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabelTemplateController : Controller
    {
        //SavePrinting
        [HttpPost]
        [Route("SavelabelPrinting")]
        public IActionResult SavelabelPrinting(Param.pLabelTemplate _plps)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_plps.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            string printingid = "", qrcode = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                
                DataSet ds = new DataSet();
                ds = _clib.ExecuteProcedures("SeqVal", "LABEL_PRINTING_ID_SEQ");//-----------------------------
                printingid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                if (ds != null)
                {
                    printingid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                }
                else
                {
                    printingid = "";
                }

                if (printingid != "")
                {
                    DataClass oDbUtil = new DataClass();

             /*       oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                    oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, "");
                    oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, "");
                    oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, "");
                    oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue,"");*/

                    DataSet dsqr = new DataSet();
                    dsqr = oDbUtil.Execute_StoreProc_DataSet("RandomAndActivate", _dal.GetConnectionString(_plps.tokan));
                    if (dsqr != null)
                    {
                        if (dsqr.Tables[0].Rows.Count > 0)
                        {
                            qrcode = Convert.ToString(dsqr.Tables[0].Rows[0][0]);

                            String Insert = "INSERT INTO LABEL_PRINT_QR (LABELPRINT_ID, TEMPLATE_NAME, MFGBY, COUNTRYOFORIGIN, MFG_MONTH_YEAR, QTY, IMPBY," +
                                           " MRP, FILE_PATH,EMAIL,MOBILE,QR_CODE,SKU, USER_ID) Values (" +
                    Convert.ToInt32(printingid) + "," +
                    "'" + Convert.ToString(_plps.templatename) + "'" + "," +
                    "'" + Convert.ToString(_plps.mfgby) + "'" + "," +
                    "'" + Convert.ToString(_plps.countryoforigin) + "'" + "," +
                    "'" + Convert.ToString(_plps.mfgmonthyear) + "'" + "," +
                    "'" + Convert.ToString(_plps.qty) + "'" + "," +
                    "'" + Convert.ToString(_plps.impby) + "'" + "," +
                    "'" + Convert.ToString(_plps.mrp) + "'" + "," +
                    "'" + Convert.ToString(_plps.filepath) + "'" + "," +
                    "'" + Convert.ToString(_plps.email) + "'" + "," +
                    "'" + Convert.ToString(_plps.mobile) + "'" + "," +
                    "'" + Convert.ToString(qrcode) + "'" + "," +
                    "'" + Convert.ToString(_plps.sku) + "'" + "," +
                    Convert.ToInt32(_plps.userid) + ")";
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
                            _Return = _cc.Message("e", "QR Not Found");
                        }
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "QR Not Found");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Sequence Not Found");
                }

                /* }
                 break;
             case "F":
                 {
                     saveflag = "F";
                     _Return = _cc.Message("i", "Already Exist.");
                 }
                 break;
             case "E":
                 {
                     saveflag = "F";
                     _Return = _cc.Message("e", "Exception");

                 }
                 break;
         }*/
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
                _clib.RollBack();
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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

        //SavePrinting
        [HttpPost]
        [Route("UpdatelabelPrinting")]
        public IActionResult UpdatelabelPrinting(Param.pLabelPrintingUpdate _plpu)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_plpu.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_plpu.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            string printingid = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
                /*            string _checkdata = _pls.rolename;
                            string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, ROLENAME)",
                             "ROLE", _checkdata);
                            switch (_checkd)
                            {
                                case "NF":
                                    {*/
                string Upadte = " Update LABEL_PRINT_QR Set " +

                    "MFGBY = " + "'" + Convert.ToString(_plpu.mfgby) + "'" + "," +
                    "QTY = " + "'" + Convert.ToString(_plpu.qty) + "'" + "," +
                    "IMPBY= " + "'" + Convert.ToString(_plpu.impby) + "'" + "," +
                    "COUNTRYOFORIGIN = " + "'" + Convert.ToString(_plpu.countryoforigin) + "'" + "," +
                    "MRP = " + "'" + Convert.ToString(_plpu.mrp) + "'" + "," +
                     "MFG_MONTH_YEAR = " + "'" + Convert.ToString(_plpu.mfgmonthyear) + "'" + "," +
                    "EMAIL = " + "'" + Convert.ToString(_plpu.email) + "'" + "," +
                    "MOBILE = " + "'" + Convert.ToString(_plpu.mobile) + "'" + "," +
                    "SKU = " + "'" + Convert.ToString(_plpu.sku) + "'" + "," +
                     "FILE_PATH = " + "'" + Convert.ToString(_plpu.filepath) + "'" + 
                  " WHERE LABELPRINT_ID  =" + Convert.ToInt32(_plpu.labelprintid);

                if (_clib.ExecuteTSQL(Upadte) == true)
                {
                    saveflag = "T";
                    _Return = _cc.Message("s", "Record Update successfully");
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Error in Record Updating");
                }

                /* }
                 break;
             case "F":
                 {
                     saveflag = "F";
                     _Return = _cc.Message("i", "Already Exist.");
                 }
                 break;
             case "E":
                 {
                     saveflag = "F";
                     _Return = _cc.Message("e", "Exception");

                 }
                 break;
         }*/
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
                _clib.RollBack();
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
        [Route("GetLabelTemplate")]
        public IActionResult GetRole(Param.pGetLabelTemplate _grd)
        {
            String saveflag = "F", _Return = "F";
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mLabelTemplate> objLabeltemp = new List<Model.mLabelTemplate>();
            List<Model.mLabelTemplatelist> objLabeltemplist = new List<Model.mLabelTemplatelist>();

            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, _grd.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, _grd.isactive);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, _grd.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, int.MaxValue, _grd.id2);

                DataSet dsRole = new DataSet();
                dsRole = oDbUtil.Execute_StoreProc_DataSet("LabelTemplate_Get", _dal.GetConnectionString(_grd.tokan));
                if (dsRole != null)
                {
                    if (dsRole.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsRole.Tables[0].Rows.Count; i++)
                        {
                            switch (_grd.querytype)
                            {//LABELPRINT_ID,	TEMPLATE_NAME,	MFGBY,	COUNTRYOFORIGIN,	MFG_MONTH_YEAR,	QTY,	IMPBY,	MRP FILE_PATH, ISACTIVE
                                case "qEBb53u1":

                                    objLabeltemp.Add(new Model.mLabelTemplate()
                                    {
                                        labelprintid = Convert.ToString(dsRole.Tables[0].Rows[i]["LABELPRINT_ID"]),
                                        templatename = Convert.ToString(dsRole.Tables[0].Rows[i]["TEMPLATE_NAME"]),
                                        mfgby = Convert.ToString(dsRole.Tables[0].Rows[i]["MFGBY"]),
                                        countryforeign = Convert.ToString(dsRole.Tables[0].Rows[i]["COUNTRYOFORIGIN"]),
                                        mfgmonthyear = Convert.ToString(dsRole.Tables[0].Rows[i]["MFG_MONTH_YEAR"]),
                                        qty = Convert.ToString(dsRole.Tables[0].Rows[i]["QTY"]),
                                        impby = Convert.ToString(dsRole.Tables[0].Rows[i]["IMPBY"]),
                                        mrp = Convert.ToString(dsRole.Tables[0].Rows[i]["MRP"]),
                                        filepath = Convert.ToString(dsRole.Tables[0].Rows[i]["FILE_PATH"]),
                                        sku = Convert.ToString(dsRole.Tables[0].Rows[i]["SKU"]),
                                        email = Convert.ToString(dsRole.Tables[0].Rows[i]["EMAIL"]),
                                        mobile = Convert.ToString(dsRole.Tables[0].Rows[i]["MOBILE"]),
                                        isactive = Convert.ToString(dsRole.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                    break;

                                case "LA0iXgF2":
                                    objLabeltemplist.Add(new Model.mLabelTemplatelist()
                                    {
                                        labelprintid = Convert.ToString(dsRole.Tables[0].Rows[i]["LABELPRINT_ID"]),
                                        loactionid = Convert.ToString(dsRole.Tables[0].Rows[i]["LOCATION_ID"]),
                                        locationname = Convert.ToString(dsRole.Tables[0].Rows[i]["LOCATIONNAME"]),
                                        vname = Convert.ToString(dsRole.Tables[0].Rows[i]["VNAME"]),
                                        vendorname = Convert.ToString(dsRole.Tables[0].Rows[i]["VENDORNAME"]),
                                        vaddress = Convert.ToString(dsRole.Tables[0].Rows[i]["VADDRESS"]),
                                        mfgmonth = Convert.ToString(dsRole.Tables[0].Rows[i]["MFG_MONTH"]),
                                        qty = Convert.ToString(dsRole.Tables[0].Rows[i]["QTY"]),
                                        impname = Convert.ToString(dsRole.Tables[0].Rows[i]["IMPNAME"]),
                                        importotname = Convert.ToString(dsRole.Tables[0].Rows[i]["IMPORTORNAME"]),
                                        impaddress = Convert.ToString(dsRole.Tables[0].Rows[i]["IMPADDRESS"]),
                                        prdcode = Convert.ToString(dsRole.Tables[0].Rows[i]["PRDCODE"]),
                                        prddesc = Convert.ToString(dsRole.Tables[0].Rows[i]["PRD_DESCRIPTION"]),
                                        mrp = Convert.ToString(dsRole.Tables[0].Rows[i]["MRP"]),
                                        packagecontains = Convert.ToString(dsRole.Tables[0].Rows[i]["PACKAGE_CONTAINS"]),
                                        country = Convert.ToString(dsRole.Tables[0].Rows[i]["COUNTRY"]),
                                        isactive = Convert.ToString(dsRole.Tables[0].Rows[i]["ISACTIVE"]),
                                        regaddr = Convert.ToString(dsRole.Tables[0].Rows[i]["REGISTERED_ADDRESS"]),
                                        postaladdr = Convert.ToString(dsRole.Tables[0].Rows[i]["POSTAL_ADDRESS"]),
                                        printingdtlid = Convert.ToString(dsRole.Tables[0].Rows[i]["PRINTING_DTL_ID"]),
                                        printingtype = Convert.ToString(dsRole.Tables[0].Rows[i]["RECORD_NAME"]),
                                        recordsgrpremark = Convert.ToString(dsRole.Tables[0].Rows[i]["OTHERREMARK"]),
                                        vemail = Convert.ToString(dsRole.Tables[0].Rows[i]["VEMAIL"]),
                                        vmobile = Convert.ToString(dsRole.Tables[0].Rows[i]["VMOBILE"]),
                                        vphone = Convert.ToString(dsRole.Tables[0].Rows[i]["VPHONE"]),
                                        vwebsite = Convert.ToString(dsRole.Tables[0].Rows[i]["VCOMPANY_WEBSITE"]),
                                        iemail = Convert.ToString(dsRole.Tables[0].Rows[i]["IEMAIL"]),
                                        imobile = Convert.ToString(dsRole.Tables[0].Rows[i]["IMOBILE"]),
                                        iphone = Convert.ToString(dsRole.Tables[0].Rows[i]["IPHONE"]),
                                        iwebsite = Convert.ToString(dsRole.Tables[0].Rows[i]["ICOMPANY_WEBSITE"]),
                                        isregaddr = Convert.ToString(dsRole.Tables[0].Rows[i]["ISREG_SHOW"]),
                                        ispostaladdr = Convert.ToString(dsRole.Tables[0].Rows[i]["ISPOSTAL_SHOW"]),
                                        collectorate = Convert.ToString(dsRole.Tables[0].Rows[i]["COLLECTORATE"]),
                                    });
                                    break;
                            }
                        }

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("i", "Record Not Found");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("i", "Record Not Found");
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
                    case "qEBb53u1":

                        response = new
                        {
                            Success = true,
                            Responsedata = objLabeltemp,
                        };
                        break;
                    case "LA0iXgF2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objLabeltemplist,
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
