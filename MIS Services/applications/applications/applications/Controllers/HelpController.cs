using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using clib;
using dataclass;
using globalservices;
using applications.Model;
using applications.Param;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using checkduplicate;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace applications.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelpController : Controller
    {
        [HttpPost]
        [Route("GetMenuhelp")]
        public IActionResult GetGrade(Param.pMenuhelp _gmh)
        {


            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mMenuhelp> objgrade = new List<Model.mMenuhelp>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _gmh.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _gmh.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _gmh.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _gmh.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _gmh.id2);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("Help_Get", _dal.GetConnectionString(_gmh.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            objgrade.Add(new Model.mMenuhelp()
                            {
                                menuhelpid = Convert.ToString(ds.Tables[0].Rows[i]["MENUHELP_ID"]),
                                menuid = Convert.ToString(ds.Tables[0].Rows[i]["MENUID"]),
                                title = Convert.ToString(ds.Tables[0].Rows[i]["TITLE"]),
                                desc = Convert.ToString(ds.Tables[0].Rows[i]["DESCRIPTION"]),
                                isgrid = Convert.ToString(ds.Tables[0].Rows[i]["ISGRID"]),
                                isActive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),
                            });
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

            if (saveflag == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = objgrade,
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
        [Route("SaveMenuhelp")]
        public IActionResult SaveMenuhelp(Param.psavemenuhelp _psmh)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_psmh.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_psmh.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
         
          
            string HelpID = "";

            try
            {
                    DataSet dsSeqID = new DataSet();

                    dsSeqID = _clib.ExecuteProcedures("SeqVal", "HELP_ID_SEQ");
                    if (dsSeqID != null)
                    {


                        HelpID = Convert.ToString(dsSeqID.Tables[0].Rows[0][0]);
                        if (dsSeqID != null && dsSeqID.Tables[0].Rows.Count > 0)
                        {
                            HelpID = Convert.ToString(dsSeqID.Tables[0].Rows[0][0]);
                        }
                        else
                        {
                            HelpID = "";
                        }
                        if (HelpID != "")
                        {

                            String Insert = "Insert Into MENU_HELP (MENUHELP_ID,MENUID,TITLE,DESCRIPTION,ISGRID)" +
                                     "Values (" + Convert.ToInt32(HelpID) + "," +
                                     +Convert.ToInt16(_psmh.menuid) + ", " +
                                      "'" + Convert.ToString(_psmh.title) + "'" + ", " +
                                       "'" + Convert.ToString(_psmh.desc) + "'" + ", " +
                                  "'" + Convert.ToString(_psmh.typevalue) + "'" + ")";
                            if (_clib.ExecuteSQL(Insert) == true)
                            {
                                saveflag = "T";
                                _Return = _cc.Message("s", "Record Save Successfully.");

                            }
                            else
                            {
                                saveflag = "F";
                                _Return = _cc.Message("e", "Error in Saving");

                            }
                        }
                        else
                        {
                            saveflag = "F";
                            _Return = _cc.Message("e", "Sequence Not Found");
                        }



                    }
                if (saveflag == "T")
                {
                    _clib.Commit();
                    _Return = _cc.Message("s", "Record Updated Successfully");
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
                _clib.RollBack();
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
        [Route("UpdateMenuhelp")]
        public IActionResult UpdateMenuhelp(Param.psavemenuhelp _psmh)
        {
           
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_psmh.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_psmh.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string updateflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();

            try
            {

                    String UpdateRecord = "UPDATE MENU_HELP SET " +
                                            "MENUID =" + Convert.ToInt16(_psmh.menuid) + "," +
                   "TITLE =" + "'" + Convert.ToString(_psmh.title) + "'" + "," +
                   "DESCRIPTION =" + "'" + Convert.ToString(_psmh.desc) + "'" + "," +
                   "ISGRID =" + "'" + Convert.ToString(_psmh.typevalue) + "'" +
                                        " WHERE MENUHELP_ID=" + Convert.ToInt32(_psmh.editid);


                    if (_clib.ExecuteSQL(UpdateRecord) == true)
                    {

                        updateflag = "T";
                        _Return = _cc.Message("s", "Record Update Successfully.");

                    }
                    else
                    {
                        updateflag = "F";
                        _Return = _cc.Message("e", "Error in Updating");

                    }

                if (updateflag == "T")
                {
                    _clib.Commit();
                    _Return = _cc.Message("s", "Record Updated Successfully");
                }
                else
                {
                    _clib.RollBack();
                }

            }
            catch (Exception ex)
            {
                updateflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                _clib.RollBack();
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
                _cd.Dispose();
                _cc.Dispose();
            }
            if (updateflag == "T")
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

