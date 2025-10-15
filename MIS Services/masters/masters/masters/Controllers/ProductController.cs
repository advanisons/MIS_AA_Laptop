using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using checkduplicate;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class ProductController : Controller
    {

        [HttpPost]
        [Route("ProductElement")]
        public IActionResult GetProductElement(Param.pProductElement _prd)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mCategory> objcategory = new List<Model.mCategory>();


            List<Model.mSegment> objseg = new List<Model.mSegment>();
            List<Model.mBrand> objbrand = new List<Model.mBrand>();
            List<Model.mModel> objmodel = new List<Model.mModel>();
            List<Model.mColor> objcolor = new List<Model.mColor>();
            List<Model.mUom> objuom = new List<Model.mUom>();
            List<Model.mSegmentBrandMap> objmSegmentBrandMap = new List<Model.mSegmentBrandMap>();

            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 8, _prd.querytype);
                oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _prd.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _prd.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _prd.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 50, _prd.id2);
                DataSet dsPrd = new DataSet();

                dsPrd = oDbUtil.Execute_StoreProc_DataSet("ProductElement_Get", _dal.GetConnectionString(_prd.tokan));
                if (dsPrd != null)
                {
                    if (dsPrd.Tables[0].Rows.Count > 0)
                    {
                        switch (_prd.querytype)
                        {
                            case "It3iYX1":
                                for (int i = 0; i < dsPrd.Tables[0].Rows.Count; i++)
                                {
                                    objcategory.Add(new Model.mCategory()
                                    {
                                        //category
                                        categoryid = Convert.ToString(dsPrd.Tables[0].Rows[i]["CATEGORYID"]),
                                        category = Convert.ToString(dsPrd.Tables[0].Rows[i]["CATEGORY"]),
                                        isactive = Convert.ToString(dsPrd.Tables[0].Rows[i]["ISACTIVE"]),

                                    });
                                }
                                break;
                            case "c8G0KI2":
                                for (int i = 0; i < dsPrd.Tables[0].Rows.Count; i++)
                                {
                                    objseg.Add(new Model.mSegment()
                                    {
                                        segmentdetailid = Convert.ToString(dsPrd.Tables[0].Rows[i]["SEGMENTDETAILID"]),
                                        segmentdescription = Convert.ToString(dsPrd.Tables[0].Rows[i]["SEGMENTDESCRIPTION"]),
                                        hsncode = Convert.ToString(dsPrd.Tables[0].Rows[i]["HSNCODE"]),
                                        accname = Convert.ToString(dsPrd.Tables[0].Rows[i]["ACC_NAME"]),
                                        taxledgerid = Convert.ToString(dsPrd.Tables[0].Rows[i]["TAX_LEDGERID"]),
                                        categoryid = Convert.ToString(dsPrd.Tables[0].Rows[i]["CATEGORYID"]),
                                        category = Convert.ToString(dsPrd.Tables[0].Rows[i]["CATEGORY"]),
                                        isactive = Convert.ToString(dsPrd.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                }
                                break;
                            case "tYehyk3":
                                for (int i = 0; i < dsPrd.Tables[0].Rows.Count; i++)
                                {
                                    objbrand.Add(new Model.mBrand()
                                    {
                                        brandid = Convert.ToString(dsPrd.Tables[0].Rows[i]["BRANDID"]),
                                        brandcode = Convert.ToString(dsPrd.Tables[0].Rows[i]["BRANDCODE"]),
                                        branddescription = Convert.ToString(dsPrd.Tables[0].Rows[i]["BRANDDESCRIPTION"]),
                                        isactive = Convert.ToString(dsPrd.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                }
                                break;
                            case "w4CM3K4":
                                for (int i = 0; i < dsPrd.Tables[0].Rows.Count; i++)
                                {
                                    objmodel.Add(new Model.mModel()
                                    {
                                        modelid = Convert.ToString(dsPrd.Tables[0].Rows[i]["MODELID"]),
                                        model = Convert.ToString(dsPrd.Tables[0].Rows[i]["MODEL"]),
                                        isactive = Convert.ToString(dsPrd.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                }
                                break;
                            case "QJ11xE5":
                                for (int i = 0; i < dsPrd.Tables[0].Rows.Count; i++)
                                {
                                    objcolor.Add(new Model.mColor()
                                    {

                                        colorid = Convert.ToString(dsPrd.Tables[0].Rows[i]["COLORID"]),
                                        color = Convert.ToString(dsPrd.Tables[0].Rows[i]["COLOR"]),
                                        isactive = Convert.ToString(dsPrd.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                }
                                break;
                            case "Sd3uDj6":
                                for (int i = 0; i < dsPrd.Tables[0].Rows.Count; i++)
                                {
                                    objuom.Add(new Model.mUom()
                                    {
                                        puomid = Convert.ToString(dsPrd.Tables[0].Rows[i]["PUOM_ID"]),
                                        measure = Convert.ToString(dsPrd.Tables[0].Rows[i]["MEASURE"]),
                                        name = Convert.ToString(dsPrd.Tables[0].Rows[i]["NAME"]),
                                        isconversionapp = Convert.ToString(dsPrd.Tables[0].Rows[i]["ISCONVERSIONAPPLICABLE"]),
                                        defaultuom = Convert.ToString(dsPrd.Tables[0].Rows[i]["DEFAULT_UOM"]),
                                        isactive = Convert.ToString(dsPrd.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                }
                                break;
                            case "QQcf7u7":
                                for (int i = 0; i < dsPrd.Tables[0].Rows.Count; i++)
                                {
                                    objmSegmentBrandMap.Add(new Model.mSegmentBrandMap()
                                    {
                                        segmentbrandmapid = Convert.ToString(dsPrd.Tables[0].Rows[i]["SEGMENT_BRAND_MAPID"]),
                                        segmentdesc = Convert.ToString(dsPrd.Tables[0].Rows[i]["SEGMENTDESCRIPTION"]),
                                        segmentid = Convert.ToString(dsPrd.Tables[0].Rows[i]["SEGMENTDETAIL_ID"]),
                                        branddesc = Convert.ToString(dsPrd.Tables[0].Rows[i]["BRANDDESCRIPTION"]),
                                        brandid = Convert.ToString(dsPrd.Tables[0].Rows[i]["BRAND_ID"]),
                                        isactive = Convert.ToString(dsPrd.Tables[0].Rows[i]["ISACTIVE"]),

                                    });
                                }
                                saveflag = "T";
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
            finally
            {
                _dal.Dispose();
                _cc.Dispose();
            }
            var response = (Object)null;
            if (saveflag == "T")
            {
                switch (_prd.querytype)
                {
                    case "It3iYX1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objcategory,
                        };
                        break;
                    case "c8G0KI2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objseg,
                        };
                        break;
                    case "tYehyk3":
                        response = new
                        {
                            Success = true,
                            Responsedata = objbrand,
                        };
                        break;
                    case "w4CM3K4":
                        response = new
                        {
                            Success = true,
                            Responsedata = objmodel,
                        };
                        break;
                    case "QJ11xE5":
                        response = new
                        {
                            Success = true,
                            Responsedata = objcolor,
                        };
                        break;
                    case "Sd3uDj6":
                        response = new
                        {
                            Success = true,
                            Responsedata = objuom,
                        };
                        break;
                    case "QQcf7u7":
                        response = new
                        {
                            Success = true,
                            Responsedata = objmSegmentBrandMap,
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
        [Route("SaveSegment")]
        public async Task<IActionResult> SaveSegment()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string segmentid = "";
            string _dcheckSegmentCode, _dcheckSegmentDesc, _dcheckSegHSN;

            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));

                string _segdesc = Convert.ToString(formCollection["Segdesc"]);
                string _categoryid = Convert.ToString(formCollection["categoryid"]);
                string _taxledger = Convert.ToString(formCollection["taxledger"]);
                string _segcode = Convert.ToString(formCollection["segcode"]);
                string _hsncode = Convert.ToString(formCollection["hsncode"]);
                string _segdtlid = Convert.ToString(formCollection["segmentid"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);


                string _checkdupSegmentDesc = _cd.CheckDuplicateRecord("SEGMENTDESCRIPTION", "SEGMENTDETAIL", _segdesc
            );
                if (_checkdupSegmentDesc == "NF")
                {
                    _dcheckSegmentDesc = "NF";
                }
                else
                {
                    _dcheckSegmentDesc = _segdesc;
                }

                if (_dcheckSegmentDesc == "NF")
                {
                    _clib.Connect();
                    _clib.Begin();
                    DataSet ds = new DataSet();
                    ds = _clib.ExecuteProcedures("SeqVal", "SEGMENTDETAIL_SEQ");
                    segmentid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    if (ds != null)
                    {
                        segmentid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                        segmentid = "";
                    }
                    if (segmentid != "")
                    {

                        String Insert = "Insert Into SEGMENTDETAIL (SEGMENTDETAILID, SEGMENTCODE, SEGMENTDESCRIPTION," +
                    " CATEGORYID, TAX_LEDGERID, HSNCODE, ISACTIVE) Values (" +
                                Convert.ToInt32(segmentid) + ", " +
                                 "'" + Convert.ToString(_segcode) + "'" + ", " +
                                "'" + Convert.ToString(_segdesc) + "'" + ", " +
                                 Convert.ToInt32(_categoryid) + ", " +
                                  Convert.ToInt32(_taxledger) + ", " +
                                  "'" + Convert.ToString(_hsncode) + "'" + ", " +
                                 Convert.ToInt32(_isactive) + ")";
                        if (_clib.ExecuteTSQL(Insert) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Segment save successfully");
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

                    if (saveflag == "T")
                    {
                        _clib.Commit();
                    }
                    else
                    {
                        _clib.RollBack();
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("i", "Duplicate Record Found = " + _dcheckSegmentDesc);
                }



            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                // _clib.RollBack();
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
        [Route("SegmentUpdate")]
        public async Task<IActionResult> SegmentUpdate()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string segmentid = "";
            string _dcheckSegmentCode, _dcheckSegmentDesc, _dcheckSegHSN;

            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));

                string _segdesc = Convert.ToString(formCollection["Segdesc"]);
                string _categoryid = Convert.ToString(formCollection["categoryid"]);
                string _taxledger = Convert.ToString(formCollection["taxledger"]);
                string _segcode = Convert.ToString(formCollection["segcode"]);
                string _hsncode = Convert.ToString(formCollection["hsncode"]);
                string _segdtlid = Convert.ToString(formCollection["segmentid"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);

                string _checkdupSegmentDesc = _cd.CheckDuplicateRecord("SEGMENTDESCRIPTION", "SEGMENTDETAIL", _segdesc);
                if (_checkdupSegmentDesc == "NF")
                {
                    _dcheckSegmentDesc = "NF";
                }
                else
                {
                    _dcheckSegmentDesc = _segdesc;
                }

                if (_dcheckSegmentDesc == "NF")
                {
                    _clib.Connect();
                    _clib.Begin();
                    DataSet ds = new DataSet();
                    ds = _clib.ExecuteProcedures("SeqVal", "SEGMENTDETAIL_SEQ");
                    segmentid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    if (ds != null)
                    {
                        segmentid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                        segmentid = "";
                    }
                    if (segmentid != "")
                    {
                        string Upadte = " Update SEGMENTDETAIL Set " +
                    " SEGMENTDESCRIPTION = " + "'" + Convert.ToString(_segdesc) + "'" + ", " +
                                 " HSNCODE = " + "'" + Convert.ToString(_hsncode) + "'" + ", " +
                                 " TAX_LEDGERID = " + Convert.ToInt32(_taxledger) + ", " +
                                 "CATEGORYID= " + Convert.ToInt32(_categoryid) + ", " +
                                " ISACTIVE= " + Convert.ToInt32(_isactive) +
                                //" WHERE SEGMENTDETAILID = + Convert.ToInt32(segmentid) ;
                                " WHERE SEGMENTDETAILID  =" + Convert.ToInt32(_segdtlid);


                        if (_clib.ExecuteSQL(Upadte) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Segment update successfully");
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

                    if (saveflag == "T")
                    {
                        _clib.Commit();
                    }
                    else
                    {
                        _clib.RollBack();
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("i", "Duplicate Record Found = " + _dcheckSegmentDesc);
                }



            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                // _clib.RollBack();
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
        [Route("BrandSave")]
        public async Task<IActionResult> SubCategorySave()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string bsubcatdescid = "";
            string _dcheckBrandCode, _dcheckBrandDesc;

            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));

                string _bsubcatcode = Convert.ToString(formCollection["bsubcatcode"]);
                string _bsubcatdesc = Convert.ToString(formCollection["bsubcatdesc"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);
                string _brandid = Convert.ToString(formCollection["brandid"]);

                //string[] pushtype = _pushtype.Split("#");
                //if (pushtype[0] == "S")
                //{
                string _checkdupBrandCode = _cd.CheckDuplicateRecord("BRANDCODE", "BRAND", _bsubcatcode);
                if (_checkdupBrandCode == "NF")
                {
                    _dcheckBrandCode = "NF";
                }
                else
                {
                    _dcheckBrandCode = _bsubcatcode;
                }
                string _checkdupBrandDesc = _cd.CheckDuplicateRecord("BRANDDESCRIPTION", "BRAND", _bsubcatdesc);
                if (_checkdupBrandDesc == "NF")
                {
                    _dcheckBrandDesc = "NF";
                }
                else
                {
                    _dcheckBrandDesc = _bsubcatdesc;
                }

                //_clib = new Clib(_configuration.GetConnectionString(_tokan));
                if (_dcheckBrandCode == "NF" && _dcheckBrandDesc == "NF")
                {
                    _clib.Connect();
                    _clib.Begin();
                    DataSet ds = new DataSet();
                    ds = _clib.ExecuteProcedures("SeqVal", "BRAND_SEQ");
                    bsubcatdescid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    if (ds != null)
                    {
                        bsubcatdescid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                        bsubcatdescid = "";
                    }
                    if (bsubcatdescid != "")
                    {
                        String Insert = "Insert  Into BRAND (BRANDID,BRANDCODE,BRANDDESCRIPTION,ISACTIVE) Values (" +
                                Convert.ToInt32(bsubcatdescid) + ", " +
                                "'" + Convert.ToString(_bsubcatcode) + "'" + ", " +
                                "'" + Convert.ToString(_bsubcatdesc).ToUpper() + "'" + ", " +
                                 Convert.ToInt32(_isactive) + ")";
                        if (_clib.ExecuteTSQL(Insert) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Brand save successfully");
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

                    if (saveflag == "T")
                    {
                        _clib.Commit();
                    }
                    else
                    {
                        _clib.RollBack();
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("i", "Duplicate Record Found = " + _dcheckBrandCode + " " + _dcheckBrandDesc);
                }



            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                // _clib.RollBack();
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
        [Route("BrandUpdate")]
        public async Task<IActionResult> BrandUpdate()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string bsubcatdescid = "";
            string _dcheckBrandCode, _dcheckBrandDesc;

            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _bsubcatcode = Convert.ToString(formCollection["bsubcatcode"]);
                string _bsubcatdesc = Convert.ToString(formCollection["bsubcatdesc"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);
                string _brandid = Convert.ToString(formCollection["brandid"]);

                //string[] pushtype = _pushtype.Split("#");
                //if (pushtype[0] == "S")
                //{
                string _checkdupBrandCode = _cd.CheckDuplicateRecord("BRANDCODE", "BRAND", _bsubcatcode);
                if (_checkdupBrandCode == "NF")
                {
                    _dcheckBrandCode = "NF";
                }
                else
                {
                    _dcheckBrandCode = _bsubcatcode;
                }
                string _checkdupBrandDesc = _cd.CheckDuplicateRecord("BRANDDESCRIPTION", "BRAND", _bsubcatdesc);
                if (_checkdupBrandDesc == "NF")
                {
                    _dcheckBrandDesc = "NF";
                }
                else
                {
                    _dcheckBrandDesc = _bsubcatdesc;
                }

                //_clib = new Clib(_configuration.GetConnectionString(_tokan));
                if (_dcheckBrandCode == "NF" && _dcheckBrandDesc == "NF")
                {
                    _clib.Connect();
                    _clib.Begin();
                    DataSet ds = new DataSet();
                    ds = _clib.ExecuteProcedures("SeqVal", "BRAND_SEQ");
                    bsubcatdescid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    if (ds != null)
                    {
                        bsubcatdescid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                        bsubcatdescid = "";
                    }
                    if (bsubcatdescid != "")
                    {
                        string Upadte = " Update BRAND Set " +
             " BRANDCODE= " + "'" + Convert.ToString(_bsubcatcode) + "'" + ", " +
            " BRANDDESCRIPTION= " + "'" + Convert.ToString(_bsubcatdesc).ToUpper() + "'" + ", " +
              " ISACTIVE= " + Convert.ToInt32(_isactive) +
           " WHERE BRANDID  =" + Convert.ToInt32(_brandid);


                        if (_clib.ExecuteSQL(Upadte) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Brand update successfully");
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

                    if (saveflag == "T")
                    {
                        _clib.Commit();
                    }
                    else
                    {
                        _clib.RollBack();
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("i", "Duplicate Record Found = " + _dcheckBrandCode + " " + _dcheckBrandDesc);
                }

                //}
                //else if (pushtype[0] == "E")
                //{
                //    _cc = new CommanClass();
                //    _clib = new Clib(_configuration.GetConnectionString(_tokan));

                //    string Upadte = " Update BRAND Set " +
                //  " BRANDCODE= " + "'" + Convert.ToString(_bsubcatcode) + "'" + ", " +
                //  " BRANDDESCRIPTION= " + "'" + Convert.ToString(_bsubcatdesc).ToUpper() + "'" + ", " +
                //   " ISACTIVE= " + Convert.ToInt32(_isactive) +
                //  " WHERE BRANDID  =" + Convert.ToInt32(_brandid);


                //    if (_clib.ExecuteSQL(Upadte) == true)
                //    {
                //        saveflag = "T";
                //        _Return = _cc.Message("s", "Brand update successfully");
                //    }
                //    else
                //    {
                //        saveflag = "F";
                //        _Return = _cc.Message("e", "Error in Record Saving");
                //    }
                //    /* if (saveflag == "T")
                //     {
                //         _clib.Commit();
                //     }
                //     else
                //     {
                //         _clib.RollBack();
                //     }*/
                //}

            }
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                // _clib.RollBack();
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




        [HttpPost("ModelSave"), DisableRequestSizeLimit]
        public async Task<IActionResult> ModelSave()
        {

            string _return = "";
            string saveflag = "";
            string _dcheckModel;
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));

                string MID = Convert.ToString(formCollection["Modelid"]);
                string Modeldescription = Convert.ToString(formCollection["Model"]);
                string isactive = Convert.ToString(formCollection["Isactive"]);

                //string[] pushtype = _pushtype.Split("#");
                //if (pushtype[0] == "S")
                //{

                string _checkdupModel = _cd.CheckDuplicateRecord("MODEL", "MODEL", Modeldescription);
                if (_checkdupModel == "NF")
                {
                    _dcheckModel = "NF";
                }
                else
                {
                    _dcheckModel = Modeldescription;
                }

                //_clib = new Clib(_configuration.GetConnectionString(_tokan));
                if (_dcheckModel == "NF")
                {
                    _clib.Connect();
                    _clib.Begin();
                    DataSet ds = new DataSet();
                    ds = _clib.ExecuteProcedures("SeqVal", "MODELID_SEQ");
                    if (ds != null)
                    {
                        MID = Convert.ToString(ds.Tables[0].Rows[0][0]);

                        if (ds != null && ds.Tables[0].Rows.Count > 0)
                        {
                            String InsertModel = "Insert Into MODEL (MODELID,MODEL,ISACTIVE) Values (" +
                                 Convert.ToInt32(MID) + ", " +
                                 "'" + Convert.ToString(Modeldescription) + "'" + ", " +
                                 Convert.ToInt32(isactive) + ")";


                            if (_clib.ExecuteTSQL(InsertModel) == true)
                            {
                                saveflag = "T";
                                _return = _cc.Message("s", "Modal save successfully");
                            }
                            else
                            {
                                saveflag = "F";
                                _return = _cc.Message("e", "Error in Record Saving");
                            }
                        }
                        else
                        {
                            saveflag = "F";
                            _return = _cc.Message("e", "Sequence Not Found");
                        }

                        if (saveflag == "T")
                        {
                            _clib.Commit();
                        }
                    }
                    else
                    {
                        _clib.RollBack();
                    }
                }

                else
                {
                    saveflag = "F";
                    _return = _cc.Message("i", "Duplicate Record Found = " + _dcheckModel);
                }
                //  }

                /* else if (pushtype[0] == "E")
                 {
                     _cc = new CommanClass();
                     _clib = new Clib(_configuration.GetConnectionString(_tokan));
                     string UpdateModel = "UPDATE MODEL SET" +
                                " MODEL =" + "'" + Convert.ToString(Modeldescription) + "'" + "," +
                                " ISACTIVE =" + Convert.ToInt32(isactive) +
                                " WHERE MODELID =" + Convert.ToInt32(MID);

                     if (_clib.ExecuteSQL(UpdateModel) == true)
                     {
                         saveflag = "T";
                         _return = _cc.Message("s", "Modal update successfully");
                     }
                     else
                     {
                         saveflag = "F";
                         _return = _cc.Message("e", "Error In Record Updation");
                     }
                 }*/

            }
            catch (Exception ex)
            {
                saveflag = "F";
                _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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
                    Responsedata = _return,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _return,
                };
                return Ok(response);
            }
        }



        [HttpPost("ModelUpdate"), DisableRequestSizeLimit]
        public async Task<IActionResult> ModelUpdate()
        {

            string _return = "";
            string saveflag = "";
            string _dcheckModel;
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));

                string MID = Convert.ToString(formCollection["Modelid"]);
                string Modeldescription = Convert.ToString(formCollection["Model"]);
                string isactive = Convert.ToString(formCollection["Isactive"]);

                //string[] pushtype = _pushtype.Split("#");
                //if (pushtype[0] == "S")
                //{

                string _checkdupModel = _cd.CheckDuplicateRecord("MODEL", "MODEL", Modeldescription);
                if (_checkdupModel == "NF")
                {
                    _dcheckModel = "NF";
                }
                else
                {
                    _dcheckModel = Modeldescription;
                }

                //_clib = new Clib(_configuration.GetConnectionString(_tokan));
                if (_dcheckModel == "NF")
                {
                    _clib.Connect();
                    _clib.Begin();



                    string UpdateModel = "UPDATE MODEL SET" +
                     " MODEL =" + "'" + Convert.ToString(Modeldescription) + "'" + "," +
                     " ISACTIVE =" + Convert.ToInt32(isactive) +
                     " WHERE MODELID =" + Convert.ToInt32(MID);

                    if (_clib.ExecuteTSQL(UpdateModel) == true)
                    {
                        saveflag = "T";
                        _return = _cc.Message("s", "Modal update successfully");
                    }
                    else
                    {
                        saveflag = "F";
                        _return = _cc.Message("e", "Error In Record Updation");
                    }


                    if (saveflag == "T")
                    {
                        _clib.Commit();
                    }

                }

                else
                {
                    saveflag = "F";
                    _return = _cc.Message("i", "Duplicate Record Found = " + _dcheckModel);
                }
                // }

                /* else if (pushtype[0] == "E")
                 {
                     _cc = new CommanClass();
                     _clib = new Clib(_configuration.GetConnectionString(_tokan));
                     string UpdateModel = "UPDATE MODEL SET" +
                                " MODEL =" + "'" + Convert.ToString(Modeldescription) + "'" + "," +
                                " ISACTIVE =" + Convert.ToInt32(isactive) +
                                " WHERE MODELID =" + Convert.ToInt32(MID);

                     if (_clib.ExecuteSQL(UpdateModel) == true)
                     {
                         saveflag = "T";
                         _return = _cc.Message("s", "Modal update successfully");
                     }
                     else
                     {
                         saveflag = "F";
                         _return = _cc.Message("e", "Error In Record Updation");
                     }
                 }*/

            }
            catch (Exception ex)
            {
                saveflag = "F";
                _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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
                    Responsedata = _return,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _return,
                };
                return Ok(response);
            }
        }




        [HttpPost("ColorSave"), DisableRequestSizeLimit]
        public async Task<IActionResult> ColorSave()
        {

            string _return = "";
            string saveflag = "";
            string _dcheckColor;

            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string CID = Convert.ToString(formCollection["colorid"]);
                string colordescription = Convert.ToString(formCollection["color"]);
                string isactive = Convert.ToString(formCollection["Isactive"]);

                string[] pushtype = _pushtype.Split("#");
                if (pushtype[0] == "S")
                {
                    string _checkdupColor = _cd.CheckDuplicateRecord("COLOR", "COLOR", colordescription);
                    if (_checkdupColor == "NF")
                    {
                        _dcheckColor = "NF";
                    }
                    else
                    {
                        _dcheckColor = colordescription;
                    }

                    //_clib = new Clib(_configuration.GetConnectionString(_tokan));
                    if (_dcheckColor == "NF")
                    {
                        _clib.Connect();
                        _clib.Begin();
                        DataSet ds = new DataSet();
                        ds = _clib.ExecuteProcedures("SeqVal", "COLORID_SEQ");
                        if (ds != null)
                        {
                            CID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                        }

                        if (ds != null && ds.Tables[0].Rows.Count > 0)
                        {
                            String InsertColor = "Insert Into COLOR (COLORID,COLOR,ISACTIVE) Values (" +
                                 Convert.ToInt32(CID) + ", " +
                                 "'" + Convert.ToString(colordescription) + "'" + ", " +
                                 Convert.ToInt32(isactive) + ")";


                            if (_clib.ExecuteTSQL(InsertColor) == true)
                            {
                                saveflag = "T";
                                _return = _cc.Message("s", "Color save successfully");
                            }
                            else
                            {
                                saveflag = "F";
                                _return = _cc.Message("e", "Error in Record Saving");
                            }
                        }
                        else
                        {
                            saveflag = "F";
                            _return = _cc.Message("e", "Sequence Not Found");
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
                    else
                    {
                        saveflag = "F";
                        _return = _cc.Message("i", "Duplicate Record Found = " + _dcheckColor);
                    }


                }
                /* else if (pushtype[0] == "E")
                 {
                     _cc = new CommanClass();
                     _clib = new Clib(_configuration.GetConnectionString(_tokan));

                     string UpdateColor = "UPDATE COLOR SET" +
                                " COLOR =" + "'" + Convert.ToString(colordescription) + "'" + "," +
                                " ISACTIVE =" + Convert.ToInt32(isactive) +
                                " WHERE COLORID =" + Convert.ToInt32(CID);

                     if (_clib.ExecuteSQL(UpdateColor) == true)
                     {
                         saveflag = "T";
                         _return = _cc.Message("s", "Color update successfully");
                     }
                     else
                     {
                         saveflag = "F";
                         _return = _cc.Message("e", "Error In Record Updation");
                     }
                 }*/

            }

            catch (Exception ex)
            {
                saveflag = "F";
                _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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
                    Responsedata = _return,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _return,
                };
                return Ok(response);
            }
        }



        [HttpPost("ColorUpdate"), DisableRequestSizeLimit]
        public async Task<IActionResult> ColorUpdate()
        {

            string _return = "";
            string saveflag = "";
            string _dcheckColor;

            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));

                string CID = Convert.ToString(formCollection["colorid"]);
                string colordescription = Convert.ToString(formCollection["color"]);
                string isactive = Convert.ToString(formCollection["Isactive"]);


                string _checkdupColor = _cd.CheckDuplicateRecord("COLOR", "COLOR", colordescription);
                if (_checkdupColor == "NF")
                {
                    _dcheckColor = "NF";
                }
                else
                {
                    _dcheckColor = colordescription;
                }

                //_clib = new Clib(_configuration.GetConnectionString(_tokan));
                if (_dcheckColor == "NF")
                {
                    _clib.Connect();
                    _clib.Begin();

                    string UpdateColor = "UPDATE COLOR SET" +
                        " COLOR =" + "'" + Convert.ToString(colordescription) + "'" + "," +
                        " ISACTIVE =" + Convert.ToInt32(isactive) +
                        " WHERE COLORID =" + Convert.ToInt32(CID);

                    if (_clib.ExecuteTSQL(UpdateColor) == true)
                    {
                        saveflag = "T";
                        _return = _cc.Message("s", "Color update successfully");
                    }
                    else
                    {
                        saveflag = "F";
                        _return = _cc.Message("e", "Error In Record Updation");
                    }


                    if (saveflag == "T")
                    {
                        _clib.Commit();
                    }

                }
                else
                {
                    saveflag = "F";
                    _return = _cc.Message("i", "Duplicate Record Found = " + _dcheckColor);
                }


                //}
                /* else if (pushtype[0] == "E")
                 {
                     _cc = new CommanClass();
                     _clib = new Clib(_configuration.GetConnectionString(_tokan));

                     string UpdateColor = "UPDATE COLOR SET" +
                                " COLOR =" + "'" + Convert.ToString(colordescription) + "'" + "," +
                                " ISACTIVE =" + Convert.ToInt32(isactive) +
                                " WHERE COLORID =" + Convert.ToInt32(CID);

                     if (_clib.ExecuteSQL(UpdateColor) == true)
                     {
                         saveflag = "T";
                         _return = _cc.Message("s", "Color update successfully");
                     }
                     else
                     {
                         saveflag = "F";
                         _return = _cc.Message("e", "Error In Record Updation");
                     }
                 }*/

            }

            catch (Exception ex)
            {
                saveflag = "F";
                _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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
                    Responsedata = _return,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _return,
                };
                return Ok(response);
            }
        }



        [HttpPost]
        [Route("Product")]
        public IActionResult GetProduct(Param.pProduct _p)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mProduct> objProduct = new List<Model.mProduct>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _p.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _p.search);
                oDbUtil.AddParameters("@ISACTIVE", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _p.isactive);
                oDbUtil.AddParameters("@ISSALESPRODUCT", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _p.issalesproduct);
                oDbUtil.AddParameters("@ISINVENTORYITEM", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _p.isinventoryitem);
                oDbUtil.AddParameters("@productid", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _p.productid);
                oDbUtil.AddParameters("@ISWIPPRODUCT", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _p.iswipproduct);
                oDbUtil.AddParameters("@PRODUCT_NATUREID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _p.productnatureid);

                DataSet dsProduct = new DataSet();
                dsProduct = oDbUtil.Execute_StoreProc_DataSet("Product_Get", _dal.GetConnectionString(_p.tokan));
                if (dsProduct != null)
                {
                    if (dsProduct.Tables[0].Rows.Count > 0)
                    {
                        switch (_p.querytype)
                        {
                            case "G3vBtVf1":

                                for (int i = 0; i < dsProduct.Tables[0].Rows.Count; i++)
                                {
                                    objProduct.Add(new Model.mProduct()
                                    {

                                        product = Convert.ToString(dsProduct.Tables[0].Rows[i]["PRODUCT"]),
                                        productalias = Convert.ToString(dsProduct.Tables[0].Rows[i]["PRODUCT_ALIAS"]),
                                        fullproductname = Convert.ToString(dsProduct.Tables[0].Rows[i]["FULLPRODUCTNAME"]),
                                        prdcode = Convert.ToString(dsProduct.Tables[0].Rows[i]["PRDCODE"]),
                                        measure = Convert.ToString(dsProduct.Tables[0].Rows[i]["MEASURE"]),
                                        salesuom = Convert.ToString(dsProduct.Tables[0].Rows[i]["SALES_UOM"]),
                                        purchaseuom = Convert.ToString(dsProduct.Tables[0].Rows[i]["PURCHASE_UOM"]),
                                        segmentdescription = Convert.ToString(dsProduct.Tables[0].Rows[i]["SEGMENTDESCRIPTION"]),
                                        branddescription = Convert.ToString(dsProduct.Tables[0].Rows[i]["BRANDDESCRIPTION"]),
                                        model = Convert.ToString(dsProduct.Tables[0].Rows[i]["MODEL"]),
                                        color = Convert.ToString(dsProduct.Tables[0].Rows[i]["COLOR"]),
                                        type = Convert.ToString(dsProduct.Tables[0].Rows[i]["TYPE"]),
                                        barcodeprdlavel = Convert.ToString(dsProduct.Tables[0].Rows[i]["BARCODE_PRDLAVEL"]),
                                        articlecode = Convert.ToString(dsProduct.Tables[0].Rows[i]["ARTICLE_CODE"]),
                                        productid = Convert.ToString(dsProduct.Tables[0].Rows[i]["PRODUCTID"]),
                                        segmentdetailid = Convert.ToString(dsProduct.Tables[0].Rows[i]["SEGMENTDETAILID"]),
                                        brandid = Convert.ToString(dsProduct.Tables[0].Rows[i]["BRANDID"]),
                                        isactive = Convert.ToString(dsProduct.Tables[0].Rows[i]["ISACTIVE"]),
                                        printseries = Convert.ToString(dsProduct.Tables[0].Rows[i]["PRINTSERIES"]),
                                        bomrequired = Convert.ToString(dsProduct.Tables[0].Rows[i]["BOMREQUIRED"]),
                                        height = Convert.ToString(dsProduct.Tables[0].Rows[i]["HEIGHT"]),
                                        weight = Convert.ToString(dsProduct.Tables[0].Rows[i]["WEIGHT"]),
                                        width = Convert.ToString(dsProduct.Tables[0].Rows[i]["WIDTH"]),
                                        breadth = Convert.ToString(dsProduct.Tables[0].Rows[i]["BREADTH"]),
                                        typegroup = Convert.ToString(dsProduct.Tables[0].Rows[i]["TYPEGROUP"]),
                                        length = Convert.ToString(dsProduct.Tables[0].Rows[i]["LENGTH"]),
                                        minstockqty = Convert.ToString(dsProduct.Tables[0].Rows[i]["MIN_STOCK_QTY"]),
                                        prdkeyword = Convert.ToString(dsProduct.Tables[0].Rows[i]["PRD_KEYWORD"]),
                                        issalesproduct = Convert.ToString(dsProduct.Tables[0].Rows[i]["ISSALESPRODUCT"]),
                                        discountapp = Convert.ToString(dsProduct.Tables[0].Rows[i]["DiscountApp"]),
                                        hsncode = Convert.ToString(dsProduct.Tables[0].Rows[i]["HSNCODE"]),
                                        taxlegderid = Convert.ToString(dsProduct.Tables[0].Rows[i]["TAXLEGDERID"]),
                                        taxdetailid = Convert.ToString(dsProduct.Tables[0].Rows[i]["TAXDETAILID"]),
                                        taxrate = Convert.ToString(dsProduct.Tables[0].Rows[i]["TAXRATE"]),
                                        taxname = Convert.ToString(dsProduct.Tables[0].Rows[i]["TAXNAME"]),
                                        accid = Convert.ToString(dsProduct.Tables[0].Rows[i]["ACC_ID"]),
                                        isinventoryitem = Convert.ToString(dsProduct.Tables[0].Rows[i]["ISINVENTORYITEM"]),
                                        conversionfactor = Convert.ToString(dsProduct.Tables[0].Rows[i]["CONVERSION_FACTOR"]),
                                        rate = Convert.ToString(dsProduct.Tables[0].Rows[i]["RATE"]),
                                        lastpurchaserate = Convert.ToString(dsProduct.Tables[0].Rows[i]["LAST_PURCHASERATE"]),
                                        isqcrequired = Convert.ToString(dsProduct.Tables[0].Rows[i]["ISQCREQUIRED"]),
                                        lastpurrate = Convert.ToString(dsProduct.Tables[0].Rows[i]["LAST_PUR_RATE"]),
                                        variance = Convert.ToString(dsProduct.Tables[0].Rows[i]["VARIANCE"]),
                                        modelid = Convert.ToString(dsProduct.Tables[0].Rows[i]["MODELID"]),
                                        colorid = Convert.ToString(dsProduct.Tables[0].Rows[i]["COLORID"]),
                                        nature = Convert.ToString(dsProduct.Tables[0].Rows[i]["NATURE"]),
                                        naturecode = Convert.ToString(dsProduct.Tables[0].Rows[i]["NATURE_CODE"]),
                                        productnatureid = Convert.ToString(dsProduct.Tables[0].Rows[i]["PRODUCT_NATUREID"]),
                                        iswipproduct = Convert.ToString(dsProduct.Tables[0].Rows[i]["ISWIPPRODUCT"]),
                                        attribute1 = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTRIBUTE1"]),
                                        attribute2 = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTRIBUTE2"]),
                                        attribute3 = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTRIBUTE3"]),
                                        attribute4 = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTRIBUTE4"]),
                                        attribute5 = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTRIBUTE5"]),
                                        attr1id = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTR1ID"]),
                                        attr2id = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTR2ID"]),
                                        attr3id = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTR3ID"]),
                                        attr4id = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTR4ID"]),
                                        attr5id = Convert.ToString(dsProduct.Tables[0].Rows[i]["ATTR5ID"]),
                                        categoryid = Convert.ToString(dsProduct.Tables[0].Rows[i]["CATEGORYID"]),
                                        category = Convert.ToString(dsProduct.Tables[0].Rows[i]["CATEGORY"]),
                                        fmprequired = Convert.ToString(dsProduct.Tables[0].Rows[i]["FMPREQUIRED"]),
                                        foodtype = Convert.ToString(dsProduct.Tables[0].Rows[i]["FOODTYPE"]),
                                        description = Convert.ToString(dsProduct.Tables[0].Rows[i]["DESCRIPTION"]),
                                        foodtime = Convert.ToString(dsProduct.Tables[0].Rows[i]["FOODTIME"]),
                                        kottype = Convert.ToString(dsProduct.Tables[0].Rows[i]["KOTTYPE"]),
                                        isstockcheck = Convert.ToString(dsProduct.Tables[0].Rows[i]["ISSTOCKCHECK"]),
                                        isavailable = Convert.ToString(dsProduct.Tables[0].Rows[i]["ISAVAILABLE"]),
                                        publish_date = Convert.ToString(dsProduct.Tables[0].Rows[i]["PUBLISH_DATE"]),
                                    });
                                }
                                break;
                        }
                     

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Record Not Fount");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Record Not Fount");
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
                switch (_p.querytype)
                {
                    case "G3vBtVf1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objProduct,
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

        //[HttpPost]
        //[Route("ProductSave")]
        //public IActionResult ProductSave(Param.pProductSave _pps)
        //{
        //    Helper.Dal _dal = new Helper.Dal();
        //    clib.Clib _clib = new Clib(_dal.GetConnectionString(_pps.tokan));
        //    checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pps.tokan));
        //    globalservices.CommanClass _cc = new CommanClass();
        //    string _return = "";
        //    string saveflag = "";
        //    string PrdID = "";
        //    _cc = new CommanClass();
        //    _clib.Connect();
        //    _clib.Begin();
        //    try
        //    {
        //        string _checkdata = _pps.fullname;
        //        string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, FULLPRODUCTNAME)",
        //         "PRODUCT", _checkdata);

        //        string _checkdata1 = _pps.productcode;
        //        string _checkd1 = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, PRDCODE)",
        //         "PRODUCT", _checkdata1);

        //        string caseKey = _checkd + "," + _checkd1;

        //        switch (caseKey)
        //        {
        //            case "NF":
        //                {
        //                    if (_pps.prdlvlbarcode == "null" || _pps.prdlvlbarcode == "")
        //                    {
        //                        DataSet _dsplbarcode = new DataSet();
        //                        _dsplbarcode = _clib.ExecuteProcedures("SeqVal", "PL_BARCODE_SEQ");
        //                        if (_dsplbarcode != null)
        //                        {
        //                            _pps.prdlvlbarcode = Convert.ToString(_dsplbarcode.Tables[0].Rows[0][0]);
        //                        }
        //                        else
        //                        {
        //                            _pps.prdlvlbarcode = "0";
        //                        }
        //                    }

        //                    DataSet ds = new DataSet();
        //                    ds = _clib.ExecuteProcedures("SeqVal", "PRODUCT_SEQ");
        //                    if (ds != null)
        //                    {

        //                        PrdID = Convert.ToString(ds.Tables[0].Rows[0][0]);

        //                    }

        //                    if (ds != null && ds.Tables[0].Rows.Count > 0)
        //                    {
        //                        String InsertProduct = "Insert Into PRODUCT (PRODUCTID,PRODUCT,MEASURE," +
        //                                     " USERID,SEGMENTDETAILID,BRANDID,FULLPRODUCTNAME,PRINTSERIES,GROUPID," +
        //                                     " HEIGHT,WEIGHT,WIDTH,BREADTH,LENGTH,MIN_STOCK_QTY,PRODUCT_ALIAS," +
        //                                     " ISSALESPRODUCT,PURCHASE_UOM,SALES_UOM,SHELFLIFE,HSNCODE,TAXLEGDERID,ISINVENTORYITEM,DESCRIPTION,PRDCODE," +
        //                                     " CONVERSION_FACTOR,ISQCREQUIRED,MODELID,COLORID,PRODUCT_NATUREID,BOMREQUIRED,BARCODE_PRDLAVEL,ISACTIVE" +
        //                                     ")" +
        //                                     " Values (" + Convert.ToInt32(PrdID) + "," +
        //                       "'" + Convert.ToString(_pps.productname) + "'" + "," +
        //                        "'" + Convert.ToString(_pps.consumptionuom) + "'" + "," +
        //                      Convert.ToInt32(_pps.userid) + "," +
        //                   Convert.ToInt32(_pps.category) + "," +
        //                   Convert.ToInt32(_pps.subcategory) + "," +
        //                   "'" + Convert.ToString(_pps.fullname).ToUpper() + "'" + "," +
        //                        Convert.ToInt32(0) + "," +
        //                        Convert.ToInt32(0) + "," +
        //                        "'" + Convert.ToString(_pps.height) + "'" + "," +
        //                        "'" + Convert.ToString(_pps.weight) + "'" + "," +
        //                        "'" + Convert.ToString(_pps.width) + "'" + "," +
        //                         "'" + Convert.ToString(_pps.breadth) + "'" + "," +
        //                        "'" + Convert.ToString(_pps.length) + "'" + "," +
        //                        Convert.ToInt32(_pps.minstockqty) + "," +
        //                        "'" + Convert.ToString(_pps.prdaliasname) + "'" + "," +
        //                        "'" + Convert.ToString(_pps.issalesprdreq) + "'" + "," +
        //                        "'" + Convert.ToString(_pps.purchaseuom) + "'" + "," +
        //                        "'" + Convert.ToString(_pps.consumptionuom) + "'" + "," +
        //                        Convert.ToInt32(_pps.shelflife) + "," +
        //                        "'" + Convert.ToString(_pps.hsncode) + "'" + "," +
        //                              Convert.ToInt32(_pps.tax) + "," +
        //                        "'" + Convert.ToString(_pps.inventoryit) + "'" + "," +
        //                        "'" + Convert.ToString(_pps.productdescription) + "'" + "," +
        //                        "'" + Convert.ToString(_pps.productcode) + "'" + "," +
        //                        Convert.ToDouble(_pps.conversion) + "," +
        //                        "'" + Convert.ToString(_pps.isqcrequired) + "'" + "," +
        //                        Convert.ToInt32(_pps.modelid) + "," +
        //                        Convert.ToInt32(_pps.colorid) + "," +
        //                        Convert.ToInt32(_pps.productname) + "," +
        //                        "'" + Convert.ToString(_pps.bomrequired) + "'" + "," +
        //                        "'" + _pps.prdlvlbarcode + "'" + "," +
        //                          Convert.ToInt32(_pps.isactive) + ")";


        //                        if (_clib.ExecuteTSQL(InsertProduct) == true)
        //                        {
        //                            saveflag = "T";
        //                            _return = _cc.Message("s", "Product Saved Successfully");

        //                        }
        //                        else
        //                        {
        //                            saveflag = "F";
        //                            _return = _cc.Message("s", "500~ Error In Record Saving.");
        //                        }
        //                    }
        //                    else
        //                    {
        //                        saveflag = "F";
        //                        _return = _cc.Message("s", "Sequence not found");
        //                    }
        //                }
        //                break;
        //            case "F":
        //                {
        //                    saveflag = "F";
        //                    _return = _cc.Message("i", "Already Exist.");
        //                }
        //                break;
        //            case "E":
        //                {
        //                    saveflag = "F";
        //                    _return = _cc.Message("e", "Exception");

        //                }
        //                break;
        //        }
        //        if (saveflag == "T")
        //        {
        //            _clib.Commit();
        //        }
        //        else
        //        {
        //            _clib.RollBack();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        saveflag = "F";
        //        _clib.RollBack();
        //        _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
        //    }
        //    finally
        //    {
        //        _dal.Dispose();
        //        _clib.DisposeResources();
        //        _cd.Dispose();
        //        _cc.Dispose();
        //    }
        //    if (saveflag == "T")
        //    {
        //        var response = new
        //        {
        //            Success = true,
        //            Responsedata = _return,
        //        };
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        var response = new
        //        {
        //            Success = false,
        //            Responsedata = _return,
        //        };
        //        return Ok(response);
        //    }
        //}





        //[HttpPost]
        //[Route("ProductUpdate")]
        //public IActionResult ProductUpdate(Param.pProdutUpadte _pls)
        //{
        //    Helper.Dal _dal = new Helper.Dal();
        //    clib.Clib _clib = new Clib(_dal.GetConnectionString(_pls.tokan));
        //    checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pls.tokan));
        //    globalservices.CommanClass _cc = new CommanClass();
        //    string _Return = "";
        //    string saveflag = "";
        //    _cc = new CommanClass();
        //    _clib.Connect();
        //    _clib.Begin();
        //    try
        //    {
        //        string _checkdata = _pls.fullname;
        //        string _checkd = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, FULLPRODUCTNAME)",
        //         "PRODUCT", _checkdata);

        //        string _checkdata1 = _pls.productcode;
        //        string _checkd1 = _cd.CheckDuplicateRecord("CONVERT(VARCHAR, PRDCODE)",
        //         "PRODUCT", _checkdata1);

        //        string caseKey = _checkd + "," + _checkd1;

        //        switch (caseKey)
        //        {
        //            case "NF":
        //                {

        //                    String UpdateProduct = "UPDATE PRODUCT SET " +
        //                        " PRODUCT = '" + Convert.ToString(_pls.productname) + "', " +
        //                        " PRDCODE = '" + Convert.ToString(_pls.productcode) + "', " +
        //                        " SEGMENTDETAILID =" + Convert.ToInt32(_pls.category) + ", " +
        //                        " BRANDID =" + Convert.ToInt32(_pls.subcategory) + ", " +
        //                        " MODELID =" + Convert.ToInt32(_pls.modelid) + ", " +
        //                        " COLORID =" + Convert.ToInt32(_pls.colorid) + ", " +
        //                        " FULLPRODUCTNAME =" + "'" + _pls.fullname + "'" + ", " +
        //                        " PRINTSERIES =" + Convert.ToInt32(0) + "," +
        //                        " BOMREQUIRED=" + "'" + _pls.bomrequired + "'," +
        //                        " HEIGHT=" + "'" + Convert.ToString(_pls.height) + "'," +
        //                        " WEIGHT=" + "'" + Convert.ToString(_pls.weight) + "'," +
        //                        " TAXLEGDERID = " + Convert.ToInt32(_pls.tax) + ", " +
        //                        " WIDTH=" + "'" + Convert.ToString(_pls.width) + "'," +
        //                        " BREADTH=" + "'" + Convert.ToString(_pls.breadth) + "'," +
        //                        " LENGTH=" + "'" + Convert.ToString(_pls.length) + "'," +
        //                        " MIN_STOCK_QTY=" + Convert.ToInt32(_pls.minstockqty) + ", " +
        //                        " PRODUCT_ALIAS='" + Convert.ToString(_pls.prdaliasname) + "'," +
        //                        " ISSALESPRODUCT ='" + Convert.ToString(_pls.issalesprdreq) + "'" + ", " +
        //                        " MEASURE ='" + Convert.ToString(_pls.consumptionuom) + "'" + ", " +
        //                        " PURCHASE_UOM='" + Convert.ToString(_pls.purchaseuom) + "'" + ", " +
        //                        " SALES_UOM ='" + Convert.ToString(_pls.consumptionuom) + "'" + ", " +
        //                        " SHELFLIFE ='" + Convert.ToString(_pls.shelflife) + "'," +
        //                        " HSNCODE ='" + Convert.ToString(_pls.hsncode) + "'," +
        //                        " DESCRIPTION =" + "'" + Convert.ToString(_pls.productdescription) + "', " +
        //                        " ISINVENTORYITEM ='" + Convert.ToString(_pls.inventoryit) + "'" + ", " +
        //                        " CONVERSION_FACTOR =" + Convert.ToDouble(_pls.conversion) + "," +
        //                        " ISQCREQUIRED = " + "'" + Convert.ToString(_pls.isqcrequired) + "'" + "," +
        //                        " BARCODE_PRDLAVEL='" + _pls.prdlvlbarcode + "'" +
        //                        " WHERE PRODUCTID=" + Convert.ToInt64(_pls.prdid);
        //                    if (_clib.ExecuteTSQL(UpdateProduct) == true)
        //                    {
        //                        saveflag = "T";
        //                        _Return = _cc.Message("s", "Product Update Successfully");

        //                    }
        //                    else
        //                    {
        //                        saveflag = "F";
        //                        _Return = _cc.Message("e", "Error in Product Updating");
        //                    }

        //                }
        //                break;
        //            case "F":
        //                {
        //                    saveflag = "F";
        //                    _Return = _cc.Message("i", "Record Can Not Edit As Already In System.");
        //                }
        //                break;
        //            case "E":
        //                {
        //                    saveflag = "F";
        //                    _Return = _cc.Message("e", "Exception");

        //                }
        //                break;
        //        }
        //        if (saveflag == "T")
        //        {
        //            _clib.Commit();
        //        }
        //        else
        //        {
        //            _clib.RollBack();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        saveflag = "F";
        //        _clib.RollBack();
        //        _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
        //    }
        //    finally
        //    {
        //        _dal.Dispose();
        //        _clib.DisposeResources();
        //        _cd.Dispose();
        //        _cc.Dispose();
        //    }
        //    if (saveflag == "T")
        //    {
        //        var response = new
        //        {
        //            Success = true,
        //            Responsedata = _Return,
        //        };
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        var response = new
        //        {
        //            Success = false,
        //            Responsedata = _Return,
        //        };
        //        return Ok(response);
        //    }
        //}




        [HttpPost("ProductSave"), DisableRequestSizeLimit]
        public async Task<IActionResult> ProductSave()
        {

            string _return = "";
            string _flagRefImage = "F";
            string fileName = "";
            string PrdID = "";
            string saveflag = "";
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["Tokan"]);
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {
                //var formCollection = await Request.ReadFormAsync();
                //string _tokan = Convert.ToString(formCollection["Tokan"]);
                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string segment = Convert.ToString(formCollection["segment"]);
                string productname = Convert.ToString(formCollection["productname"]);
                string cboConsumptionUOM = Convert.ToString(formCollection["cboConsumptionUOM"]);
                string userid = Convert.ToString(formCollection["regid"]);
                string cboCategory = Convert.ToString(formCollection["cboCategory"]);
                string cboSubCategory = Convert.ToString(formCollection["cboSubCategory"]);
                string fullname = Convert.ToString(formCollection["fullname"]);
                //string chkSizelistArray = Convert.ToString(formCollection["chkSizelistArray"]);
                //string _bobFlag = Convert.ToString(formCollection["_bobFlag"]);
                string groudid = Convert.ToString(formCollection["groupid"]);
                string Height = Convert.ToString(formCollection["Height"]) == "null" ? "0" : Convert.ToString(formCollection["Height"]);
                string Weight = Convert.ToString(formCollection["Weight"]) == "null" ? "0" : Convert.ToString(formCollection["Weight"]);
                string Width = Convert.ToString(formCollection["Width"]) == "null" ? "0" : Convert.ToString(formCollection["Width"]);
                string Breadth = Convert.ToString(formCollection["Breadth"]) == "null" ? "0" : Convert.ToString(formCollection["Breadth"]);
                string Length = Convert.ToString(formCollection["Length"]) == "null" ? "0" : Convert.ToString(formCollection["Length"]);
                string MinStockQty = Convert.ToString(formCollection["MinStockQty"]) == "null" ? "0" : Convert.ToString(formCollection["MinStockQty"]);
                string PrdAliasName = Convert.ToString(formCollection["PrdAliasName"]) == "null" ? "-" : Convert.ToString(formCollection["PrdAliasName"]);
                string prdlvlbarcode = Convert.ToString(formCollection["prdlvlbarcode"]);
                string _IsSalesPrdReq = Convert.ToString(formCollection["_IsSalesPrdReq"]);
                string purchaseUOM = Convert.ToString(formCollection["purchaseUOM"]);

                string shelflife = Convert.ToString(formCollection["shelflife"]) == "null" ? "0" : Convert.ToString(formCollection["shelflife"]);
                string HSNCode = Convert.ToString(formCollection["HSNCode"]);
                string tax = Convert.ToString(formCollection["tax"]);
                string inventoryit = Convert.ToString(formCollection["inventoryit"]);
                string ProductDescription = Convert.ToString(formCollection["ProductDescription"]) == "null" ? "-" : Convert.ToString(formCollection["ProductDescription"]);
                string productCode = Convert.ToString(formCollection["productCode"]);
                // string typegroup = Convert.ToString(formCollection["typegroup"]);
                string conversion = Convert.ToString(formCollection["conversion"]) == "null" ? "1" : Convert.ToString(formCollection["conversion"]);
                // int Rate = Convert.ToInt32(formCollection["Rate"]);
                //  int LastPurrate = Convert.ToInt32(formCollection["LastPurrate"]);
                string _IsQCrequired = Convert.ToString(formCollection["_IsQCrequired"]) == "null" ? "N" : Convert.ToString(formCollection["_IsQCrequired"]);
                //  int Variance = Convert.ToInt32(formCollection["Variance"]);
                string modelid = Convert.ToString(formCollection["MODELID"]);
                string colorid = Convert.ToString(formCollection["COLORID"]);
                string cboProductNature = Convert.ToString(formCollection["cboProductNature"]);
                // string iswprd = Convert.ToString(formCollection["iswprd"]);
                //   int ATT1 = Convert.ToInt32(formCollection["ATT1"]);
                //   int ATT2 = Convert.ToInt32(formCollection["ATT2"]);
                //  int ATT3 = Convert.ToInt32(formCollection["ATT3"]);
                //   int ATT4 = Convert.ToInt32(formCollection["ATT4"]);
                //   int ATT5 = Convert.ToInt32(formCollection["ATT5"]);
                //   string ArticleCode = Convert.ToString(formCollection["ArticleCode"]);
                //   string cboFmpRequired = Convert.ToString(formCollection["cboFmpRequired"]);
                //  string cboFoodType = Convert.ToString(formCollection["cboFoodType"]);
                //  int FoodTime = Convert.ToInt32(formCollection["FoodTime"]);
                //   int cboKOTType = Convert.ToInt32(formCollection["cboKOTType"]);
                //   string _isStockChk = Convert.ToString(formCollection["isStockChk"]);
                //   string _isAvailable = Convert.ToString(formCollection["_isAvailable"]);
                //  string dtpDt = Convert.ToString(formCollection["dtpDt"]);

                string bomrequired = Convert.ToString(formCollection["bomrequired"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);
                string _variance = Convert.ToString(formCollection["Variance"]);


                if (cboCategory == "" || cboCategory == null || cboSubCategory == "" || cboSubCategory == null ||
                    Convert.ToDouble(conversion) <= 0 ||
                 HSNCode == "" || tax == "--Select--" || tax == "" || tax == null || fullname == "" || productCode == "")
                {

                    saveflag = "F";
                    _return = _cc.Message("s", "500~ Error In Record Saving.");
                }
                else
                {
                    string _checkFullproductname = _cd.CheckDuplicateRecord("FULLPRODUCTNAME", "PRODUCT", fullname);
                    if (_checkFullproductname == "NF")
                    {
                        _checkFullproductname = "NF";
                    }
                    else
                    {
                        _checkFullproductname = fullname;
                    }

                    string _checkprdcode = _cd.CheckDuplicateRecord("PRDCODE", "PRODUCT", productCode);
                    if (_checkprdcode == "NF")
                    {
                        _checkprdcode = "NF";
                    }
                    else
                    {
                        _checkprdcode = productCode;
                    }

                    if (_checkFullproductname == "NF" && _checkprdcode == "NF")
                    {

                        _clib = new Clib(_dal.GetConnectionString(_tokan));
                        _clib.Connect();
                        _clib.Begin();

                        if (prdlvlbarcode == "null" || prdlvlbarcode == "")
                        {
                            DataSet _dsplbarcode = new DataSet();
                            _dsplbarcode = _clib.ExecuteProcedures("SeqVal", "PL_BARCODE_SEQ");
                            if (_dsplbarcode != null)
                            {
                                prdlvlbarcode = Convert.ToString(_dsplbarcode.Tables[0].Rows[0][0]);
                            }
                            else
                            {
                                prdlvlbarcode = "0";
                            }
                        }


                        DataSet dsProductID = new DataSet();
                        dsProductID = _clib.ExecuteProcedures("SeqVal", "PRODUCT_SEQ");
                        if (dsProductID != null)
                        {

                            PrdID = Convert.ToString(dsProductID.Tables[0].Rows[0][0]);

                        }
                        if (productCode == "" || productCode == null || productCode == "null")
                        {
                            productCode = PrdID;
                        }

                        if (dsProductID != null && dsProductID.Tables[0].Rows.Count > 0)
                        {
                            String InsertProduct = "Insert Into PRODUCT (PRODUCTID,PRODUCT,MEASURE," +
                                         " USERID,SEGMENTDETAILID,BRANDID,FULLPRODUCTNAME,PRINTSERIES,GROUPID," +
                                         " HEIGHT,WEIGHT,WIDTH,BREADTH,LENGTH,MIN_STOCK_QTY,PRODUCT_ALIAS," +
                                         " ISSALESPRODUCT,PURCHASE_UOM,SALES_UOM,SHELFLIFE,HSNCODE,TAXLEGDERID,ISINVENTORYITEM,DESCRIPTION,PRDCODE," +
                                         " CONVERSION_FACTOR,ISQCREQUIRED,MODELID,COLORID,PRODUCT_NATUREID,BOMREQUIRED,BARCODE_PRDLAVEL,VARIANCE,ISACTIVE" +
                                         ")" +
                                         " Values (" + Convert.ToInt32(PrdID) + "," +
                           "'" + Convert.ToString(productname) + "'" + "," +
                            "'" + Convert.ToString(cboConsumptionUOM) + "'" + "," +
                          Convert.ToInt32(userid) + "," +
                       Convert.ToInt32(cboCategory) + "," +
                       Convert.ToInt32(cboSubCategory) + "," +
                       "'" + Convert.ToString(fullname).ToUpper() + "'" + "," +
                            Convert.ToInt32(0) + "," +
                            Convert.ToInt32(0) + "," +
                            "'" + Convert.ToString(Height) + "'" + "," +
                            "'" + Convert.ToString(Weight) + "'" + "," +
                            "'" + Convert.ToString(Width) + "'" + "," +
                             "'" + Convert.ToString(Breadth) + "'" + "," +
                            "'" + Convert.ToString(Length) + "'" + "," +
                            Convert.ToInt32(MinStockQty) + "," +
                            "'" + Convert.ToString(PrdAliasName) + "'" + "," +
                            "'" + Convert.ToString(_IsSalesPrdReq) + "'" + "," +
                            "'" + Convert.ToString(purchaseUOM) + "'" + "," +
                            "'" + Convert.ToString(cboConsumptionUOM) + "'" + "," +
                            Convert.ToInt32(shelflife) + "," +
                            "'" + Convert.ToString(HSNCode) + "'" + "," +
                                  Convert.ToInt32(tax) + "," +
                            "'" + Convert.ToString(inventoryit) + "'" + "," +
                            "'" + Convert.ToString(ProductDescription) + "'" + "," +
                            "'" + Convert.ToString(productCode) + "'" + "," +
                            Convert.ToDouble(conversion) + "," +
                            "'" + Convert.ToString(_IsQCrequired) + "'" + "," +
                            Convert.ToInt32(modelid) + "," +
                            Convert.ToInt32(colorid) + "," +
                            Convert.ToInt32(cboProductNature) + "," +
                            "'" + Convert.ToString(bomrequired) + "'" + "," +
                            "'" + prdlvlbarcode + "'" + "," +
                                         Convert.ToDouble(_variance) + "," +
                              Convert.ToInt32(_isactive) + ")";


                            if (_clib.ExecuteTSQL(InsertProduct) == true)
                            {
                                saveflag = "T";
                                _return = _cc.Message("s", "Product Saved Successfully");

                            }
                            else
                            {
                                saveflag = "F";
                                _return = _cc.Message("s", "500~ Error In Record Saving.");
                            }
                        }
                        else
                        {
                            saveflag = "F";
                            _return = _cc.Message("s", "Sequence not found");
                        }
                        if (saveflag == "T")
                        {
                            //_cc = new CommanClass();

                            //_cc.NotifyAddData(_pfus._Tno, _pfus.menuids, _pfus.userid, _configuration.GetConnectionString(_pfus.tokan));

                            _clib.Commit();
                        }
                        else
                        {
                            _clib.RollBack();
                        }
                    }
                    else
                    {
                        saveflag = "F";
                        _return = _cc.Message("e", "ProductName/Code already exists.");
                    }





                    if (saveflag == "T")
                    {
                        _flagRefImage = "T";
                        _clib.Commit();
                    }
                    else
                    {
                        _flagRefImage = "F";
                        _clib.RollBack();
                    }
                }


            
        }
            catch (Exception ex)
            {
                _flagRefImage = "F";
                _return = _cc.Message("ex", "Exception Occur");
            }

            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
                _cd.Dispose();
                _cc.Dispose();
            }
            if (_flagRefImage == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = _return,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _return,
                };
                return Ok(response);
            }
        }



        [HttpPost("ProductUpdate"), DisableRequestSizeLimit]
        public async Task<IActionResult> ProductUpdate()
            {

            string _return = "";
            string _flagRefImage = "F";
            string fileName = "";
            string PrdID = "";
            string saveflag = "";
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["Tokan"]);
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {

           
                     string productidUp = Convert.ToString(formCollection["productidUp"]);
                string segment = Convert.ToString(formCollection["segment"]);
                string productname = Convert.ToString(formCollection["productname"]);
                string cboConsumptionUOM = Convert.ToString(formCollection["cboConsumptionUOM"]);
                string userid = Convert.ToString(formCollection["regid"]);
                string cboCategory = Convert.ToString(formCollection["cboCategory"]);
                string cboSubCategory = Convert.ToString(formCollection["cboSubCategory"]);
                string fullname = Convert.ToString(formCollection["fullname"]);
                //string chkSizelistArray = Convert.ToString(formCollection["chkSizelistArray"]);
                //string _bobFlag = Convert.ToString(formCollection["_bobFlag"]);
                string groudid = Convert.ToString(formCollection["groupid"]);
                string Height = Convert.ToString(formCollection["Height"]) == "null" ? "0" : Convert.ToString(formCollection["Height"]);
                string Weight = Convert.ToString(formCollection["Weight"]) == "null" ? "0" : Convert.ToString(formCollection["Weight"]);
                string Width = Convert.ToString(formCollection["Width"]) == "null" ? "0" : Convert.ToString(formCollection["Width"]);
                string Breadth = Convert.ToString(formCollection["Breadth"]) == "null" ? "0" : Convert.ToString(formCollection["Breadth"]);
                string Length = Convert.ToString(formCollection["Length"]) == "null" ? "0" : Convert.ToString(formCollection["Length"]);
                string MinStockQty = Convert.ToString(formCollection["MinStockQty"]) == "null" ? "0" : Convert.ToString(formCollection["MinStockQty"]);
                string PrdAliasName = Convert.ToString(formCollection["PrdAliasName"]) == "null" ? "-" : Convert.ToString(formCollection["PrdAliasName"]);
                string prdlvlbarcode = Convert.ToString(formCollection["prdlvlbarcode"]);
                string _IsSalesPrdReq = Convert.ToString(formCollection["_IsSalesPrdReq"]);
                string purchaseUOM = Convert.ToString(formCollection["purchaseUOM"]);

                string shelflife = Convert.ToString(formCollection["shelflife"]) == "null" ? "0" : Convert.ToString(formCollection["shelflife"]);
                string HSNCode = Convert.ToString(formCollection["HSNCode"]);
                string tax = Convert.ToString(formCollection["tax"]);
                string inventoryit = Convert.ToString(formCollection["inventoryit"]);
                string ProductDescription = Convert.ToString(formCollection["ProductDescription"]) == "null" ? "-" : Convert.ToString(formCollection["ProductDescription"]);
                string productCode = Convert.ToString(formCollection["productCode"]);
                // string typegroup = Convert.ToString(formCollection["typegroup"]);
                string conversion = Convert.ToString(formCollection["conversion"]) == "null" ? "1" : Convert.ToString(formCollection["conversion"]);
                // int Rate = Convert.ToInt32(formCollection["Rate"]);
                //  int LastPurrate = Convert.ToInt32(formCollection["LastPurrate"]);
                string _IsQCrequired = Convert.ToString(formCollection["_IsQCrequired"]) == "null" ? "N" : Convert.ToString(formCollection["_IsQCrequired"]);
                //  int Variance = Convert.ToInt32(formCollection["Variance"]);
                string modelid = Convert.ToString(formCollection["MODELID"]);
                string colorid = Convert.ToString(formCollection["COLORID"]);
                string cboProductNature = Convert.ToString(formCollection["cboProductNature"]);
                // string iswprd = Convert.ToString(formCollection["iswprd"]);
                //   int ATT1 = Convert.ToInt32(formCollection["ATT1"]);
                //   int ATT2 = Convert.ToInt32(formCollection["ATT2"]);
                //  int ATT3 = Convert.ToInt32(formCollection["ATT3"]);
                //   int ATT4 = Convert.ToInt32(formCollection["ATT4"]);
                //   int ATT5 = Convert.ToInt32(formCollection["ATT5"]);
                //   string ArticleCode = Convert.ToString(formCollection["ArticleCode"]);
                //   string cboFmpRequired = Convert.ToString(formCollection["cboFmpRequired"]);
                //  string cboFoodType = Convert.ToString(formCollection["cboFoodType"]);
                //  int FoodTime = Convert.ToInt32(formCollection["FoodTime"]);
                //   int cboKOTType = Convert.ToInt32(formCollection["cboKOTType"]);
                //   string _isStockChk = Convert.ToString(formCollection["isStockChk"]);
                //   string _isAvailable = Convert.ToString(formCollection["_isAvailable"]);
                //  string dtpDt = Convert.ToString(formCollection["dtpDt"]);

                string bomrequired = Convert.ToString(formCollection["bomrequired"]);
                string _variance = Convert.ToString(formCollection["Variance"]);
                string _isactive = Convert.ToString(formCollection["isactive"]);


                    _clib = new Clib(_dal.GetConnectionString(_tokan));
                    _clib.Connect();
                    _clib.Begin();

                    if (prdlvlbarcode == "" || prdlvlbarcode == "null" || prdlvlbarcode == "NA")
                    {
                        DataSet _dsplbarcode = new DataSet();
                        _dsplbarcode = _clib.ExecuteProcedures("SeqVal", "PL_BARCODE_SEQ");
                        if (_dsplbarcode != null)
                        {
                            prdlvlbarcode = Convert.ToString(_dsplbarcode.Tables[0].Rows[0][0]);
                        }
                    }
                if (productCode == "" || productCode == null || productCode == "null")
                {
                    productCode = PrdID;
                }

                String UpdateProduct = "UPDATE PRODUCT SET " +
                                 " PRODUCT = '" + Convert.ToString(productname) + "', " +
                                 " PRDCODE = '" + Convert.ToString(productCode) + "', " +
                                 " SEGMENTDETAILID =" + Convert.ToInt32(cboCategory) + ", " +
                                 " BRANDID =" + Convert.ToInt32(cboSubCategory) + ", " +
                                 " MODELID =" + Convert.ToInt32(modelid) + ", " +
                                 " COLORID =" + Convert.ToInt32(colorid) + ", " +
                                 " FULLPRODUCTNAME =" + "'" + fullname + "'" + ", " +
                                 " PRINTSERIES =" + Convert.ToInt32(0) + "," +
                                 " BOMREQUIRED=" + "'" + bomrequired + "'," +
                                 " HEIGHT=" + "'" + Convert.ToString(Height) + "'," +
                                 " WEIGHT=" + "'" + Convert.ToString(Weight) + "'," +
                                 " TAXLEGDERID = " + Convert.ToInt32(tax) + ", " +
                                 " WIDTH=" + "'" + Convert.ToString(Width) + "'," +
                                 " BREADTH=" + "'" + Convert.ToString(Breadth) + "'," +
                                 " LENGTH=" + "'" + Convert.ToString(Length) + "'," +
                                 " MIN_STOCK_QTY=" + Convert.ToInt32(MinStockQty) + ", " +
                                 " PRODUCT_ALIAS='" + Convert.ToString(PrdAliasName) + "'," +
                                 " ISSALESPRODUCT ='" + Convert.ToString(_IsSalesPrdReq) + "'" + ", " +
                                 " MEASURE ='" + Convert.ToString(cboConsumptionUOM) + "'" + ", " +
                                 " PURCHASE_UOM='" + Convert.ToString(purchaseUOM) + "'" + ", " +
                                 " SALES_UOM ='" + Convert.ToString(cboConsumptionUOM) + "'" + ", " +
                                 " SHELFLIFE ='" + Convert.ToString(shelflife) + "'," +
                                 " HSNCODE ='" + Convert.ToString(HSNCode) + "'," +
                                 " DESCRIPTION =" + "'" + Convert.ToString(ProductDescription) + "', " +
                                 " ISINVENTORYITEM ='" + Convert.ToString(inventoryit) + "'" + ", " +
                                 " CONVERSION_FACTOR =" + Convert.ToDouble(conversion) + "," +
                                 " ISQCREQUIRED = " + "'" + Convert.ToString(_IsQCrequired) + "'" + "," +
                                  " VARIANCE = " + Convert.ToDouble(_variance) + ", " +
                                 " BARCODE_PRDLAVEL='" + prdlvlbarcode + "'" +
                                 " WHERE PRODUCTID=" + Convert.ToInt64(productidUp);
                    if (_clib.ExecuteTSQL(UpdateProduct) == true)
                    {
                        saveflag = "T";
                        _return = _cc.Message("s", "Product update successfully");

                    }
                    else
                    {
                        saveflag = "F";
                        _return = _cc.Message("e", "500~ Error In product Updation.");
                    }
                

                if (saveflag == "T")
                {
                    _flagRefImage = "T";
                    _clib.Commit();
                }
                else
                {
                    _flagRefImage = "F";
                    _clib.RollBack();
                }
            }

            catch (Exception ex)
            {
                _flagRefImage = "F";
                _return = _cc.Message("ex", "Exception Occur");
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
                _cd.Dispose();
                _cc.Dispose();
            }
            if (_flagRefImage == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = _return,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _return,
                };
                return Ok(response);
            }
        }


        [HttpPost]
        [Route("ProductDataDelete")]
        public IActionResult DeletDuplicate(Param.pProductDataDel _pd)
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pd.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pd.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {


                string _checkdup = _cd.CheckDuplicateRecord( _pd.fieldname, "PRODUCT", _pd.id);
                if (_checkdup == "F")
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("i", _pd.tablename + " Can't Delete As It Is Linked With Product");

                }
                else
                {
                    _clib.Connect();
                    _clib.Begin();


                    string deleteRec = "DELETE FROM " + _pd.tablename + " WHERE " + _pd.fieldname + " = " + Convert.ToInt32(_pd.id);
                    if (_clib.ExecuteTSQL(deleteRec) == true)
                    {

                        SuccessFlag = "T";
                        _Return = _cc.Message("s", "Record Deleted Succesfully.");

                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = _cc.Message("e", "Error In Deleting Record.");
                    }
                    if (SuccessFlag == "T")
                    {
                        _clib.Commit();
                        SuccessFlag = "T";
                        _Return = _cc.Message("s", "Record Deleted Succesfully.");
                    }
                    else
                    {
                        _clib.RollBack();
                    }
                }

            }
            catch (Exception)
            {
                SuccessFlag = "F";
                _Return = _cc.Message("ex", "Exception Occur:");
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

        [HttpPost]
        [Route("GetQuotationProduct")]
        public IActionResult GetQuotationProduct(Param.pQuotationproduct _proq)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_proq.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_proq.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mQuotationproduct> objquopro = new List<Model.mQuotationproduct>();

            List<Model.mProductlist> objprolist = new List<Model.mProductlist>();
            List<Model.mProductname> objproname = new List<Model.mProductname>();

            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _proq.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _proq.search);
                oDbUtil.AddParameters("@ISACTIVE", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _proq.isactive);
                oDbUtil.AddParameters("@productid", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _proq.productid);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("QuotationProduct_Get", _dal.GetConnectionString(_proq.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_proq.querytype)
                            {
                                case "4":
                                    objquopro.Add(new Model.mQuotationproduct()
                                    {
                                        productid = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCTID"]),
                                        fullproductname = Convert.ToString(ds.Tables[0].Rows[i]["FULLPRODUCTNAME"]),
                                        productdesc = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCTDESC"]),
                                        procode = Convert.ToString(ds.Tables[0].Rows[i]["PRDCODE"]),
                                        measure = Convert.ToString(ds.Tables[0].Rows[i]["MEASURE"]),
                                        uppdate = Convert.ToString(ds.Tables[0].Rows[i]["UPDATEDT"]),
                                        imageurl = Convert.ToString(ds.Tables[0].Rows[i]["IMAGEURL"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        taxname = Convert.ToString(ds.Tables[0].Rows[i]["TAXNAME"]),
                                        taxrate = Convert.ToString(ds.Tables[0].Rows[i]["TAXRATE"]),
                                        taxledgreid = Convert.ToString(ds.Tables[0].Rows[i]["TAXLEDGERID"]),
                                        hsncode = Convert.ToString(ds.Tables[0].Rows[i]["HSNCODE"]),
                                    });
                                    break;
                                case "6":

                                    objprolist.Add(new Model.mProductlist()
                                    {
                                        prmid = Convert.ToString(ds.Tables[0].Rows[i]["PRMID"]),
                                        productid = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCTID"]),
                                        fullproductname = Convert.ToString(ds.Tables[0].Rows[i]["FULLPRODUCTNAME"]),
                                        prdcode = Convert.ToString(ds.Tables[0].Rows[i]["PRDCODE"]),
                                        measure = Convert.ToString(ds.Tables[0].Rows[i]["MEASURE"]),
                                        rate = Convert.ToString(ds.Tables[0].Rows[i]["RATE"]),
                                        tilldt = Convert.ToString(ds.Tables[0].Rows[i]["TILLDT"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        taxname = Convert.ToString(ds.Tables[0].Rows[i]["TAXNAME"]),
                                        taxrate = Convert.ToString(ds.Tables[0].Rows[i]["TAXRATE"]),
                                        taxledgerid = Convert.ToString(ds.Tables[0].Rows[i]["TAXLEDGERID"]),
                                        ccid = Convert.ToString(ds.Tables[0].Rows[i]["CC_ID"]),
                                        currencyname = Convert.ToString(ds.Tables[0].Rows[i]["CURRENCY_NAME"]),
                                        currencyvalue = Convert.ToString(ds.Tables[0].Rows[i]["CURRENCY_VALUE"]),

                                    });


                                    break;
                                case "5":
                                case "7":

                                    objproname.Add(new Model.mProductname()
                                    {
                                        productid = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCTID"]),
                                        fullproductname = Convert.ToString(ds.Tables[0].Rows[i]["FULLPRODUCTNAME"]),
                                        productdesc = Convert.ToString(ds.Tables[0].Rows[i]["PRODUCTDESC"]),
                                        prdcode = Convert.ToString(ds.Tables[0].Rows[i]["PRDCODE"]),
                                        measure = Convert.ToString(ds.Tables[0].Rows[i]["MEASURE"]),
                                        updatedt = Convert.ToString(ds.Tables[0].Rows[i]["UPDATEDT"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        taxname = Convert.ToString(ds.Tables[0].Rows[i]["TAXNAME"]),
                                        taxrate = Convert.ToString(ds.Tables[0].Rows[i]["TAXRATE"]),
                                        taxledgerid = Convert.ToString(ds.Tables[0].Rows[i]["TAXLEDGERID"]),
                                        hsncode = Convert.ToString(ds.Tables[0].Rows[i]["HSNCODE"]),

                                    });

                                    saveflag = "T";
                                    break;
                            }
                        }

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Status Not Found");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Status Not Found");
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
                switch (_proq.querytype)
                {
                    case "4":
                        response = new
                        {
                            Success = true,
                            Responsedata = objquopro,
                        };
                        break;
                    case "6":
                        response = new
                        {
                            Success = true,
                            Responsedata = objprolist,
                        };
                        break;
                    case "5":
                    case "7":
                        response = new
                        {
                            Success = true,
                            Responsedata = objproname,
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

