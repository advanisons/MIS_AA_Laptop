using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

using applications.Model;
using applications.Param;
using clib;
using globalservices;
using dataclass;
using System.Data.SqlClient;
using static applications.Model.mMenuField;
//using static System.Runtime.InteropServices.JavaScript.JSType;
using static applications.Model.mMenu;
using System.Text.Json.Nodes;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace applications.DefaultSettingControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DefaultSettingController : Controller
    {

        //[HttpPost]
        //[Route("MenuField")]
        //public IActionResult MenuFields(Param.pDefaultSetting.pMenuFieldParam _pmf)
        //{
        //    Helper.Dal _dal = new Helper.Dal();
        //    globalservices.CommanClass _cc = new CommanClass();
        //    dataclass.DataClass oDbUtil;
        //    string SuccessFlag = "F";
        //    String _Return = "";
        //    List<mMenuField> _menufield = new List<mMenuField>();
        //    try
        //    {
        //        oDbUtil = new DataClass();
        //        oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pmf.querytype);
        //        oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pmf.menuid);
        //        DataSet dsCompanyList = new DataSet();
        //        dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField_Get", _dal.GetConnectionString(_pmf.tokan));
        //        if (dsCompanyList != null)
        //        {
        //            if (dsCompanyList.Tables[0].Rows.Count > 0)
        //            {
        //                for (int i = 0; i < dsCompanyList.Tables[0].Rows.Count; i++)
        //                {
        //                    _menufield.Add(new mMenuField()
        //                    {
        //                        menufielid = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["MENU_FIELD_ID"]),
        //                        menuid = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["MENUID"]),
        //                        columnname = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COLOUMN_NAME"]),
        //                        modelname = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["MODEL_NAME"]),
        //                        displayname = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["DISPLAY_NAME"]),
        //                        isactive = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["ISACTIVE"]),
        //                        colorder = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_ORDER"]),
        //                        colwidth = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["WIDTH"]),
        //                        dispcol = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["DISPLAYCOL"]),
        //                        colalign = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_ALIGEMENT"]),
        //                        col1 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_1"]),
        //                        col2 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_2"]),
        //                        col3 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_3"]),
        //                        col4 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_4"]),

        //                    }); ;
        //                }
        //                SuccessFlag = "T";
        //            }
        //            else
        //            {
        //                SuccessFlag = "F";
        //                _Return = _cc.Message("e", "Menu Header Not Found");

        //            }
        //        }
        //        else
        //        {
        //            SuccessFlag = "F";
        //            _Return = _cc.Message("e", "Menu Header Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        SuccessFlag = "F";
        //        _Return = _cc.Message("e", "Exception:" + ex.Message);
        //    }
        //    finally
        //    {
        //        _dal.Dispose();
        //        _cc.Dispose();
        //    }
        //    if (SuccessFlag == "T")
        //    {
        //        var response = new
        //        {
        //            Success = true,
        //            Responsedata = _menufield,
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

        //[HttpPost]
        //[Route("ServerMenuField")]
        //public IActionResult ServerMenuField(Param.pDefaultSetting.pServerMenuFieldParam _pmf)
        //{
        //    Helper.Dal _dal = new Helper.Dal();
        //    globalservices.CommanClass _cc = new CommanClass();
        //    dataclass.DataClass oDbUtil;
        //    string SuccessFlag = "F";
        //    String _Return = "";
        //    List<mMenuField> _menufield = new List<mMenuField>();
        //    try
        //    {
        //        oDbUtil = new DataClass();
        //        oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pmf.querytype);
        //        oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pmf.menuid);
        //        DataSet dsCompanyList = new DataSet();
        //        dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _dal.GetConnectionString("serverConnection"));
        //        if (dsCompanyList != null)
        //        {
        //            if (dsCompanyList.Tables[0].Rows.Count > 0)
        //            {
        //                for (int i = 0; i < dsCompanyList.Tables[0].Rows.Count; i++)
        //                {
        //                    _menufield.Add(new mMenuField()
        //                    {
        //                        menufielid = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["MENU_FIELD_ID"]),
        //                        menuid = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["MENUID"]),
        //                        columnname = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COLOUMN_NAME"]),
        //                        modelname = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["MODEL_NAME"]),
        //                        displayname = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["DISPLAY_NAME"]),
        //                        isactive = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["ISACTIVE"]),
        //                        colorder = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_ORDER"]),
        //                        colwidth = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["WIDTH"]),
        //                        dispcol = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["DISPLAYCOL"]),
        //                        colalign = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_ALIGEMENT"]),
        //                        col1 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_1"]),
        //                        col2 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_2"]),
        //                        col3 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_3"]),
        //                        col4 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_4"]),

        //                    }); ;
        //                }
        //                SuccessFlag = "T";
        //            }
        //            else
        //            {
        //                SuccessFlag = "F";
        //                _Return = _cc.Message("e", "Menu Header Not Found");
        //            }
        //        }
        //        else
        //        {
        //            SuccessFlag = "F";
        //            _Return = _cc.Message("e", "Menu Header Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        SuccessFlag = "F";
        //        _Return = "ex~700~o-c-1~" + ex.Message;
        //    }
        //    finally
        //    {
        //        _dal.Dispose();
        //        _cc.Dispose();
        //    }
        //    if (SuccessFlag == "T")
        //    {
        //        var response = new
        //        {
        //            Success = true,
        //            Responsedata = _menufield,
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



        //[HttpPost]
        //[Route("DefaultControls")]
        //public IActionResult DefaultControls(Param.pDefaultSetting.pDefaultctl _pdcp)
        //{
        //    Helper.Dal _dal = new Helper.Dal();
        //    globalservices.CommanClass _cc = new CommanClass();
        //    dataclass.DataClass oDbUtil;
        //    string SuccessFlag = "F";
        //    String _Return = "";

        //    List<mDefaultctl> _menufield = new List<mDefaultctl>();
        //    try
        //    {
        //        oDbUtil = new DataClass();
        //        oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pdcp.querytype);
        //        oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pdcp.search);
        //        oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pdcp.id);
        //        oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pdcp.isactive);
        //        DataSet ds = new DataSet();
        //        ds = oDbUtil.Execute_StoreProc_DataSet("DefaultControl_Get", _dal.GetConnectionString(_pdcp.tokan));
        //        if (ds != null)
        //        {
        //            if (ds.Tables[0].Rows.Count > 0)
        //            {
        //                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        //                {
        //                    _menufield.Add(new mDefaultctl()
        //                    {
        //                        defaultctlid = Convert.ToString(ds.Tables[0].Rows[i]["DEFAULT_CTL_ID"]),
        //                        menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
        //                        menutitle = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),
        //                        fieldname = Convert.ToString(ds.Tables[0].Rows[i]["FIELD_NAME"]),
        //                        fieldvalue = Convert.ToString(ds.Tables[0].Rows[i]["FIELD_VALUE"]),
        //                        defaultvalue = Convert.ToString(ds.Tables[0].Rows[i]["DEFAULT_VALUE"]),
        //                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),


        //                    }); ;
        //                }
        //                SuccessFlag = "T";
        //            }
        //            else
        //            {
        //                SuccessFlag = "F";
        //                _Return = _cc.Message("e", "Record Not Found");
        //            }
        //        }
        //        else
        //        {
        //            SuccessFlag = "F";
        //            _Return = _cc.Message("e", "Record Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        SuccessFlag = "F";
        //        _Return = "ex~700~o-c-1~" + ex.Message;
        //    }
        //    finally
        //    {
        //        _dal.Dispose();
        //        _cc.Dispose();
        //    }
        //    if (SuccessFlag == "T")
        //    {
        //        var response = new
        //        {
        //            Success = true,
        //            Responsedata = _menufield,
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


        //[HttpPost]
        //[Route("DefaultControls")]
        //public IActionResult DefaultControls(Param.pDefaultSetting.pDefaultctl _ps)
        //{
        //    String saveflag = "F", _Return = "F";
        //    DataTable dtmm = new DataTable();
        //    _cc = new CommanClass();
        //    List<mDefaultctl> objum = new List<mDefaultctl>();
        //    List<mDeafaultgrid> objparent = new List<mDeafaultgrid>();
        //    //List<Model.TEST.mMenuFeildGrid> objmenugrid = new List<Model.TEST.mMenuFeildGrid>();
        //    try
        //    {
        //        DataClass oDbUtil = new DataClass();

        //        oDbUtil.AddParameters("@QueryType ", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.querytype);
        //        oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.search);
        //        oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.id);
        //        oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.id2);
        //        oDbUtil.AddParameters("@ID3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.id3);
        //        oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.isactive);

        //        DataSet ds = new DataSet();
        //        ds = oDbUtil.Execute_StoreProc_DataSet("DefaultControl_Get", _configuration.GetConnectionString(_ps.tokan));

        //        if (ds != null)
        //        {
        //            if (ds.Tables[0].Rows.Count > 0)
        //            {
        //                switch (_ps.querytype)
        //                {
        //                    case "1":
        //                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        //                        {
        //                            objum.Add(new mDefaultctl()
        //                            {
        //                                menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
        //                                title = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),


        //                            });
        //                        }

        //                        break;
        //                    case "2":
        //                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        //                        {
        //                            objparent.Add(new mDeafaultgrid()
        //                            {
        //                                // menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
        //                                defaultctlid = Convert.ToString(ds.Tables[0].Rows[i]["DEFAULT_CTL_ID"]),
        //                                menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
        //                                menutitle = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),
        //                                fieldname = Convert.ToString(ds.Tables[0].Rows[i]["FIELD_NAME"]),
        //                                fieldvalue = Convert.ToString(ds.Tables[0].Rows[i]["FIELD_VALUE"]),
        //                                defaultvalue = Convert.ToString(ds.Tables[0].Rows[i]["DEFAULT_VALUE"]),
        //                                isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),



        //                            });
        //                        }

        //                        break;




        //                }

        //                saveflag = "T";
        //            }
        //            else
        //            {
        //                saveflag = "F";
        //                _Return = _cc.Message("e", "Record Not Found");
        //            }
        //        }
        //        else
        //        {
        //            saveflag = "F";
        //            _Return = _cc.Message("e", "Record Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        saveflag = "F";
        //        _Return = _cc.Message("e", ex.Message);
        //    }

        //    var response = (Object)null;
        //    if (saveflag == "T")
        //    {
        //        switch (_ps.querytype)
        //        {
        //            case "1":
        //                response = new
        //                {
        //                    Success = true,
        //                    Responsedata = objum,
        //                };
        //                break;

        //            case "2":
        //                response = new
        //                {
        //                    Success = true,
        //                    Responsedata = objparent,
        //                };
        //                break;

        //        }
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        response = new
        //        {
        //            Success = false,
        //            Responsedata = _Return,
        //        };
        //        return Ok(response);
        //    }
        //}


        //[HttpPost]
        //[Route("UpdateDefaultControl")]
        //public IActionResult UpdateDefaultControl(brick_api.Param.TEST.pUpdateRequestDetail.pdefaultsetting request)
        //{

        //    CommanClass _cc;
        //    DataTable datatb = new DataTable();
        //    string _Return = "", saveflag = "";
        //    _cc = new CommanClass();


        //    //  string isactive = "";   
        //    // string _activevalue = "0";

        //    try
        //    {
        //        _clib = new Clib(_configuration.GetConnectionString(request.tokan));
        //        _clib.Connect();
        //        _clib.Begin();
        //        string _footerdata = request.sofdata;


        //        JArray values = JArray.Parse(_footerdata);


        //        for (int i = 0; i < values.Count; i++)
        //        {



        //            string _activevalue = "0";
        //            string activevalueStr = values[i]["activevalue"]?.ToString() ?? string.Empty;
        //            if (string.IsNullOrEmpty(activevalueStr) || activevalueStr.ToLower() == "null")
        //            {

        //                string activeStr = values[i]["isactive"]?.ToString() ?? string.Empty;


        //                if (!string.IsNullOrEmpty(activeStr) &&
        //                    (activeStr == "True" || activeStr == "true" || activeStr == "T" || activeStr == "t" || activeStr == "1"))
        //                {
        //                    _activevalue = "1";
        //                }
        //                else
        //                {
        //                    _activevalue = "0";
        //                }
        //            }
        //            else
        //            {

        //                if (activevalueStr == "True" || activevalueStr == "true" || activevalueStr == "T" || activevalueStr == "t" || activevalueStr == "1")
        //                {
        //                    _activevalue = "1";
        //                }

        //                else if (activevalueStr == "False" || activevalueStr == "false" || activevalueStr == "F" || activevalueStr == "f" || activevalueStr == "0")
        //                {
        //                    _activevalue = "0";
        //                }
        //                else
        //                {
        //                    _activevalue = "0";
        //                }
        //            }


        //            Console.WriteLine($"Row {i} - Final activevalue: '{_activevalue}'");





        //            string _fieldval = "";


        //            string fieldvalStr = Convert.ToString(values[i]["fieldval"]);


        //            if (string.IsNullOrEmpty(fieldvalStr) || fieldvalStr.ToLower() == "null")
        //            {

        //                string fieldStr = Convert.ToString(values[i]["fieldvalue"]);


        //                if (!string.IsNullOrEmpty(fieldStr) && fieldStr.ToLower() != "null")
        //                {
        //                    _fieldval = fieldStr;
        //                }
        //            }
        //            else
        //            {

        //                _fieldval = fieldvalStr;
        //            }

        //            Console.WriteLine($"Row {i} - Final fieldval: '{_fieldval}'");





        //            string _defaultv = "0";
        //            string defaultvStr = Convert.ToString(values[i]["defaultvalue"]);

        //            if (string.IsNullOrEmpty(defaultvStr) || defaultvStr.ToLower() == "null")
        //            {
        //                _defaultv = "";
        //            }
        //            else
        //            {

        //                _defaultv = defaultvStr;
        //            }

        //            Console.WriteLine($"Row {i} - Final _defaultv: '{_defaultv}'");


        //            string _defaultctlid = values[i]["defaultctlid"].ToString();

        //            string UpdateRecord = "Update DEFAULT_CONTROL Set " +
        //                 "FIELD_VALUE =" + "'" + Convert.ToString(_fieldval) + "'" + "," +
        //                 "ISACTIVE =" + Convert.ToInt32(_activevalue) + "," +
        //                 "DEFAULT_VALUE =" + "'" + Convert.ToString(_defaultv) + "'" +
        //                 " WHERE DEFAULT_CTL_ID =" + Convert.ToInt32(_defaultctlid);

        //            if (_clib.ExecuteTSQL(UpdateRecord) == true)
        //            {
        //                saveflag = "T";
        //                _Return = _cc.Message("s", " Update Successfully");

        //            }
        //            else
        //            {
        //                saveflag = "F";
        //                _Return = _cc.Message("e", "Error in  Updating");
        //            }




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
        //        var i = 1;
        //        saveflag = "F";
        //        _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
        //        _clib.RollBack();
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

        [HttpPost]
        [Route("MenuField")]
        public IActionResult MenuFields(Param.pDefaultSetting.pMenuFieldParam _pmf)
        {
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            dataclass.DataClass oDbUtil;
            string saveflag = "F";
            string _Return = "";
            List<mMenuField> _menufield = new List<mMenuField>();
            List<mMenuFeilddata> objum = new List<mMenuFeilddata>();
            List<mParentMenuList> objparent = new List<mParentMenuList>();
            List<mMenuFeildGrid> objmenugrid = new List<mMenuFeildGrid>();
            try
            {
                oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pmf.querytype);
                oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pmf.menuid);
                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("MenuField_Get", _dal.GetConnectionString(_pmf.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_pmf.querytype)
                            {
                                case "1":

                                    _menufield.Add(new mMenuField()
                                    {
                                        menufielid = Convert.ToString(ds.Tables[0].Rows[i]["MENU_FIELD_ID"]),
                                        menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                        columnname = Convert.ToString(ds.Tables[0].Rows[i]["COLOUMN_NAME"]),
                                        modelname = Convert.ToString(ds.Tables[0].Rows[i]["MODEL_NAME"]),
                                        displayname = Convert.ToString(ds.Tables[0].Rows[i]["DISPLAY_NAME"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        colorder = Convert.ToString(ds.Tables[0].Rows[i]["COL_ORDER"]),
                                        colwidth = Convert.ToString(ds.Tables[0].Rows[i]["WIDTH"]),
                                        dispcol = Convert.ToString(ds.Tables[0].Rows[i]["DISPLAYCOL"]),
                                        colalign = Convert.ToString(ds.Tables[0].Rows[i]["COL_ALIGEMENT"]),
                                        col1 = Convert.ToString(ds.Tables[0].Rows[i]["COL_1"]),
                                        col2 = Convert.ToString(ds.Tables[0].Rows[i]["COL_2"]),
                                        col3 = Convert.ToString(ds.Tables[0].Rows[i]["COL_3"]),
                                        col4 = Convert.ToString(ds.Tables[0].Rows[i]["COL_4"]),


                                    });


                                    break;

                                case "2":

                                    objparent.Add(new mParentMenuList()
                                    {
                                        // menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                        menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                        title = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),


                                    });


                                    break;
                                case "3":

                                    objmenugrid.Add(new mMenuFeildGrid()
                                    {
                                        menufielid = Convert.ToString(ds.Tables[0].Rows[i]["MENU_FIELD_ID"]),
                                        menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                        columnname = Convert.ToString(ds.Tables[0].Rows[i]["COLOUMN_NAME"]),
                                        modelname = Convert.ToString(ds.Tables[0].Rows[i]["MODEL_NAME"]),
                                        displayname = Convert.ToString(ds.Tables[0].Rows[i]["DISPLAY_NAME"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                                        colorder = Convert.ToString(ds.Tables[0].Rows[i]["COL_ORDER"]),
                                        colwidth = Convert.ToString(ds.Tables[0].Rows[i]["WIDTH"]),
                                        dispcol = Convert.ToString(ds.Tables[0].Rows[i]["DISPLAYCOL"]),
                                        colalign = Convert.ToString(ds.Tables[0].Rows[i]["COL_ALIGEMENT"]),
                                        col1 = Convert.ToString(ds.Tables[0].Rows[i]["COL_1"]),
                                        col2 = Convert.ToString(ds.Tables[0].Rows[i]["COL_2"]),
                                        col3 = Convert.ToString(ds.Tables[0].Rows[i]["COL_3"]),
                                        col4 = Convert.ToString(ds.Tables[0].Rows[i]["COL_4"]),
                                        title = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),
                                        parentmenuid = Convert.ToString(ds.Tables[0].Rows[i]["PARENTMENUID"]),

                                    });


                                    break;
                                case "4":

                                    objum.Add(new mMenuFeilddata()
                                    {
                                        // menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                        parentmenuid = Convert.ToString(ds.Tables[0].Rows[i]["PARENTMENUID"]),
                                        title = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),


                                    });


                                    break;


                            }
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
                switch (_pmf.querytype)
                {
                    case "1":
                        response = new
                        {
                            Success = true,
                            Responsedata = _menufield,
                        };
                        break;

                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objparent,
                        };
                        break;
                    case "3":
                        response = new
                        {
                            Success = true,
                            Responsedata = objmenugrid,
                        };
                        break;
                    case "4":
                        response = new
                        {
                            Success = true,
                            Responsedata = objum,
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
        [Route("UpdateMenufield")]
        public IActionResult UpdateMenufieldp(Param.pDefaultSetting.pmenusetting request)
        {


            DataTable datatb = new DataTable();
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(request.tokan));
            // checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(request.tokan));
            globalservices.CommanClass _cc = new CommanClass();

            try
            {
                _clib = new Clib(_dal.GetConnectionString(request.tokan));
                _clib.Connect();
                _clib.Begin();


                string _footerdata = request.sofdata;
                JsonNode prescription = JsonNode.Parse(_footerdata);
                JsonArray values = prescription.AsArray();

                // JArray values = JArray.Parse(_footerdata);

                foreach (var value in values)
                {


                    string _activevalue = "0";
                    //string activevalueStr = values[i]["activevalue"]?.ToString() ?? string.Empty; 
                    string activevalueStr = value["activevalue"]?.ToString();


                    if (string.IsNullOrEmpty(activevalueStr) || activevalueStr.ToLower() == "null")
                    {

                        //string activeStr = values[i]["isactive"]?.ToString() ?? string.Empty;
                        string activeStr = value["isactive"]?.ToString();

                        if (!string.IsNullOrEmpty(activeStr) &&
                            (activeStr == "True" || activeStr == "true" || activeStr == "T" || activeStr == "t" || activeStr == "1"))
                        {
                            _activevalue = "1";
                        }
                        else
                        {
                            _activevalue = "0";
                        }
                    }
                    else
                    {

                        if (activevalueStr == "True" || activevalueStr == "true" || activevalueStr == "T" || activevalueStr == "t" || activevalueStr == "1")
                        {
                            _activevalue = "1";
                        }

                        else if (activevalueStr == "False" || activevalueStr == "false" || activevalueStr == "F" || activevalueStr == "f" || activevalueStr == "0")
                        {
                            _activevalue = "0";
                        }
                        else
                        {
                            _activevalue = "0";
                        }
                    }


                    // Console.WriteLine($"Row {i} - Final activevalue: '{_activevalue}'");



                    int _colordervalue = 0;
                    // string colordervalueStr = values[i]?["colordervalue"]?.ToString(); // Null-safe access
                    // string originalColordervalueStr = values[i]?["colordervalue"]?.ToString(); // Null-safe access

                    string colordervalueStr = value["colordervalue"]?.ToString();
                    string originalColordervalueStr = value["colordervalue"]?.ToString();


                    if (string.IsNullOrEmpty(colordervalueStr) || colordervalueStr.ToLower() == "null")
                    {
                        // Safely access colorder value
                        // string colorderStr = values[i]?["colorder"]?.ToString(); // Null-safe access
                        string colorderStr = value["colorder"]?.ToString();

                        if (string.IsNullOrEmpty(colorderStr) || !int.TryParse(colorderStr, out int colorder))
                        {
                            _colordervalue = 1; // Default value if colorder is null, empty, or parsing fails
                        }
                        else
                        {
                            _colordervalue = colorder; // Use parsed colorder value
                        }
                    }
                    else
                    {
                        // Try parsing colordervalueStr if it's not null or empty
                        if (int.TryParse(colordervalueStr, out int colordervalue))
                        {
                            _colordervalue = colordervalue; // Use parsed colordervalue
                        }
                        else
                        {
                            _colordervalue = 1; // Default value if parsing fails
                        }
                    }

                    /*
                                        if (values[i] == null)
                                        {

                                        }*/

                    if (_colordervalue == 1 && originalColordervalueStr != "null")
                    {
                        _colordervalue = int.TryParse(originalColordervalueStr, out int dbColordervalue) ? dbColordervalue : 1;
                    }


                    string _colwidthvalue = "";
                    //string originalColwidthvalueStr = Convert.ToString(values[i]["colwidthvalue"]);  // Original value from the database
                    string originalColwidthvalueStr = value["colwidthvalue"]?.ToString();

                    // Check if colwidthvalue is null, empty, or "null"
                    if (string.IsNullOrEmpty(originalColwidthvalueStr) || originalColwidthvalueStr.ToLower() == "null")
                    {
                        //string colwidthStr = values[i]["colwidth"].ToString();
                        string colwidthStr = value["colwidth"]?.ToString();

                        if (string.IsNullOrEmpty(colwidthStr) || colwidthStr.ToLower() == "null")
                        {
                            _colwidthvalue = "5%";  // Default value if colwidth is null or empty
                        }
                        else
                        {
                            _colwidthvalue = colwidthStr;  // Use parsed colwidth value
                        }
                    }
                    else
                    {
                        // If colwidthvalue is valid (not empty or "null")
                        _colwidthvalue = originalColwidthvalueStr;  // Use the value from the database


                    }


                    if (string.IsNullOrEmpty(_colwidthvalue) || _colwidthvalue.ToLower() == "null")
                    {
                        _colwidthvalue = originalColwidthvalueStr != "null" ? originalColwidthvalueStr : "True";
                    }

                    string _displaynamevalue = "";

                    // string displaynamevalueStr = Convert.ToString(values[i]["displaynamevalue"]);
                    string displaynamevalueStr = value["displaynamevalue"]?.ToString();

                    if (string.IsNullOrEmpty(displaynamevalueStr) || displaynamevalueStr.ToLower() == "null")
                    {
                        // Retrieve the "displayname" from the database for that row
                        // string displaynameStr = Convert.ToString(values[i]["displayname"]);
                        string displaynameStr = value["displayname"]?.ToString();

                        // If displayname is valid (not null or empty), use the database value
                        if (!string.IsNullOrEmpty(displaynameStr) && displaynameStr.ToLower() != "null")
                        {
                            _displaynamevalue = displaynameStr; // Use the valid displayname from the database
                        }
                    }
                    else
                    {

                        _displaynamevalue = displaynamevalueStr;
                    }

                    // Console.WriteLine($"Row {i} - Final displaynamevalue: '{_displaynamevalue}'");



                    // string _menufielid = values[i]["menufielid"].ToString();
                    string _menufielid = value["menufielid"]?.ToString();



                    string UpdateRecord = "Update MENU_FIELD Set " +
                         "DISPLAY_NAME =" + "'" + Convert.ToString(_displaynamevalue) + "'" + "," +
                         "ISACTIVE =" + Convert.ToInt32(_activevalue) + "," +
                         "COL_ORDER =" + Convert.ToInt32(_colordervalue) + "," +
                         "WIDTH =" + "'" + Convert.ToString(_colwidthvalue) + "'" +
                         " WHERE MENU_FIELD_ID =" + Convert.ToInt32(_menufielid);

                    if (_clib.ExecuteTSQL(UpdateRecord) == true)
                    {
                        saveflag = "T";
                        _Return = _cc.Message("s", "Menu Update Successfully");

                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Error in Menu Updating");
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
                var i = 1;
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                _clib.RollBack();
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
















        [HttpPost]
        [Route("ServerMenuField")]
        public IActionResult ServerMenuField(Param.pDefaultSetting.pServerMenuFieldParam _pmf)
        {
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            dataclass.DataClass oDbUtil;
            string SuccessFlag = "F";
            string _Return = "";
            List<mMenuField> _menufield = new List<mMenuField>();
            try
            {
                oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pmf.querytype);
                oDbUtil.AddParameters("@Menuid", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pmf.menuid);
                DataSet dsCompanyList = new DataSet();
                dsCompanyList = oDbUtil.Execute_StoreProc_DataSet("MenuField", _dal.GetConnectionString("serverConnection"));
                if (dsCompanyList != null)
                {
                    if (dsCompanyList.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsCompanyList.Tables[0].Rows.Count; i++)
                        {
                            _menufield.Add(new mMenuField()
                            {
                                menufielid = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["MENU_FIELD_ID"]),
                                menuid = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["MENUID"]),
                                columnname = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COLOUMN_NAME"]),
                                modelname = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["MODEL_NAME"]),
                                displayname = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["DISPLAY_NAME"]),
                                isactive = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["ISACTIVE"]),
                                colorder = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_ORDER"]),
                                colwidth = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["WIDTH"]),
                                dispcol = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["DISPLAYCOL"]),
                                colalign = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_ALIGEMENT"]),
                                col1 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_1"]),
                                col2 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_2"]),
                                col3 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_3"]),
                                col4 = Convert.ToString(dsCompanyList.Tables[0].Rows[i]["COL_4"]),

                            }); ;
                        }
                        SuccessFlag = "T";
                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = _cc.Message("e", "Menu Header Not Found");
                    }
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "Menu Header Not Found");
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
            if (SuccessFlag == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = _menufield,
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



        /*    [HttpPost]
            [Route("DefaultControls")]
            public IActionResult DefaultControls(Param.pDefaultSetting.pDefaultctl _pdcp)
            {
                Helper.Dal _dal = new Helper.Dal();
                globalservices.CommanClass _cc = new CommanClass();
                dataclass.DataClass oDbUtil;
                string SuccessFlag = "F";
                string _Return = "";

                List<mDefaultctl> _menufield = new List<mDefaultctl>();
                try
                {
                    oDbUtil = new DataClass();
                    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pdcp.querytype);
                    oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pdcp.search);
                    oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pdcp.id);
                    oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pdcp.isactive);
                    DataSet ds = new DataSet();
                    ds = oDbUtil.Execute_StoreProc_DataSet("DefaultControl_Get", _dal.GetConnectionString(_pdcp.tokan));
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                _menufield.Add(new mDefaultctl()
                                {
                                    defaultctlid = Convert.ToString(ds.Tables[0].Rows[i]["DEFAULT_CTL_ID"]),
                                    menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                    menutitle = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),
                                    fieldname = Convert.ToString(ds.Tables[0].Rows[i]["FIELD_NAME"]),
                                    fieldvalue = Convert.ToString(ds.Tables[0].Rows[i]["FIELD_VALUE"]),
                                    defaultvalue = Convert.ToString(ds.Tables[0].Rows[i]["DEFAULT_VALUE"]),
                                    isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),


                                }); ;
                            }
                            SuccessFlag = "T";
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _Return = _cc.Message("e", "Record Not Found");
                        }
                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = _cc.Message("e", "Record Not Found");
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
                if (SuccessFlag == "T")
                {
                    var response = new
                    {
                        Success = true,
                        Responsedata = _menufield,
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
    */

        [HttpPost]
        [Route("DefaultControls")]
        public IActionResult DefaultControls(Param.pDefaultSetting.pDefaultctl _ps)
        {
            string saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mDefaultctl> objum = new List<mDefaultctl>();

            List<mDeafaultgrid> objparent = new List<mDeafaultgrid>();
            //List<Model.TEST.mMenuFeildGrid> objmenugrid = new List<Model.TEST.mMenuFeildGrid>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType ", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.search);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.id);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _ps.isactive);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("DefaultControl_Get", _dal.GetConnectionString(_ps.tokan));

                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        switch (_ps.querytype)
                        {

                            case "3":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    objum.Add(new mDefaultctl()
                                    {
                                        menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                        title = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),


                                    });
                                }

                                break;



                            case "1":
                            case "2":
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    objparent.Add(new mDeafaultgrid()
                                    {
                                        // menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                        defaultctlid = Convert.ToString(ds.Tables[0].Rows[i]["DEFAULT_CTL_ID"]),
                                        menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                        menutitle = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),
                                        fieldname = Convert.ToString(ds.Tables[0].Rows[i]["FIELD_NAME"]),
                                        fieldvalue = Convert.ToString(ds.Tables[0].Rows[i]["FIELD_VALUE"]),
                                        defaultvalue = Convert.ToString(ds.Tables[0].Rows[i]["DEFAULT_VALUE"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),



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
                switch (_ps.querytype)
                {

                    case "3":
                        response = new
                        {
                            Success = true,
                            Responsedata = objum,
                        };
                        break;
                    case "1":
                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objparent,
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
        [Route("UpdateDefaultControl")]
        public IActionResult UpdateDefaultControl(Param.pDefaultSetting.pdefaultsetting request)
        {


            DataTable datatb = new DataTable();
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(request.tokan));
            //checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(request.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            _cc = new CommanClass();

            try
            {
                _clib = new Clib(_dal.GetConnectionString(request.tokan));
                _clib.Connect();
                _clib.Begin();
                string _footerdata = request.sofdata;


                //JArray values = JArray.Parse(_footerdata);

                JsonNode prescription = JsonNode.Parse(_footerdata);
                JsonArray values = prescription.AsArray();


                /* for (int i = 0; i < values.Count; i++)
                 {*/
                foreach (var value in values)
                {



                    string _activevalue = "0";
                    // string activevalueStr = values[i]["activevalue"]?.ToString() ?? string.Empty;
                    string activevalueStr = value["activevalue"]?.ToString();
                    if (string.IsNullOrEmpty(activevalueStr) || activevalueStr.ToLower() == "null")
                    {

                        // string activeStr = values[i]["isactive"]?.ToString() ?? string.Empty;
                        string activeStr = value["isactive"]?.ToString();

                        if (!string.IsNullOrEmpty(activeStr) &&
                            (activeStr == "True" || activeStr == "true" || activeStr == "T" || activeStr == "t" || activeStr == "1"))
                        {
                            _activevalue = "1";
                        }
                        else
                        {
                            _activevalue = "0";
                        }
                    }
                    else
                    {

                        if (activevalueStr == "True" || activevalueStr == "true" || activevalueStr == "T" || activevalueStr == "t" || activevalueStr == "1")
                        {
                            _activevalue = "1";
                        }

                        else if (activevalueStr == "False" || activevalueStr == "false" || activevalueStr == "F" || activevalueStr == "f" || activevalueStr == "0")
                        {
                            _activevalue = "0";
                        }
                        else
                        {
                            _activevalue = "0";
                        }
                    }


                    // Console.WriteLine($"Row {i} - Final activevalue: '{_activevalue}'");





                    string _fieldval = "";


                    // string fieldvalStr = Convert.ToString(values[i]["fieldval"]);
                    string fieldvalStr = value["fieldval"]?.ToString();


                    if (string.IsNullOrEmpty(fieldvalStr) || fieldvalStr.ToLower() == "null")
                    {

                        // string fieldStr = Convert.ToString(values[i]["fieldvalue"]);
                        string fieldStr = value["fieldvalue"]?.ToString();

                        if (!string.IsNullOrEmpty(fieldStr) && fieldStr.ToLower() != "null")
                        {
                            _fieldval = fieldStr;
                        }
                    }
                    else
                    {

                        _fieldval = fieldvalStr;
                    }

                    //Console.WriteLine($"Row {i} - Final fieldval: '{_fieldval}'");





                    /*     string _defaultv = "0";
                         //string defaultvStr = Convert.ToString(values[i]["defaultvalue"]);
                         string defaultvStr = value["defaultvalue"]?.ToString();

                         if (string.IsNullOrEmpty(defaultvStr) || defaultvStr.ToLower() == "null")
                         {
                             _defaultv = "";
                         }
                         else
                         {

                             _defaultv = defaultvStr;
                         }
     */




                    string _defaultv = "0";


                    // string fieldvalStr = Convert.ToString(values[i]["fieldval"]);
                    string defaultvStr = value["defaultv"]?.ToString();


                    if (string.IsNullOrEmpty(defaultvStr) || defaultvStr == "null")
                    {

                        // string fieldStr = Convert.ToString(values[i]["fieldvalue"]);
                        string defvalStr = value["defaultvalue"]?.ToString();

                        if (!string.IsNullOrEmpty(defvalStr) && defvalStr != "null")
                        {
                            _defaultv = defvalStr;
                        }
                    }
                    else
                    {

                        _defaultv = defaultvStr;
                    }

                    //Console.WriteLine($"Row {i} - Final _defaultv: '{_defaultv}'");


                    //string _defaultctlid = values[i]["defaultctlid"].ToString();
                    string _defaultctlid = value["defaultctlid"]?.ToString();

                    string UpdateRecord = "Update DEFAULT_CONTROL Set " +
                         "FIELD_VALUE =" + "'" + Convert.ToString(_fieldval) + "'" + "," +
                         "ISACTIVE =" + Convert.ToInt32(_activevalue) + "," +
                         "DEFAULT_VALUE =" + "'" + Convert.ToString(_defaultv) + "'" +
                         " WHERE DEFAULT_CTL_ID =" + Convert.ToInt32(_defaultctlid);

                    if (_clib.ExecuteTSQL(UpdateRecord) == true)
                    {
                        saveflag = "T";
                        _Return = _cc.Message("s", " Update Successfully");

                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Error in  Updating");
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
                var i = 1;
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                _clib.RollBack();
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

