using checkduplicate;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeController : Controller
    {
        [HttpPost]
        [Route("GetGrade")]
        public IActionResult GetGrade(Param.pGrade _grd)
        {
            String saveflag = "F", _Return = "F";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.mGrade> objgrade = new List<Model.mGrade>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _grd.id2);

                DataSet dsGrade = new DataSet();
                dsGrade = oDbUtil.Execute_StoreProc_DataSet("Grade_Get", _dal.GetConnectionString(_grd.tokan));
                if (dsGrade != null)
                {
                    if (dsGrade.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsGrade.Tables[0].Rows.Count; i++)
                        {
                            objgrade.Add(new Model.mGrade()
                            {
                                gradeid = Convert.ToString(dsGrade.Tables[0].Rows[i]["GRADEID"]),
                                grade = Convert.ToString(dsGrade.Tables[0].Rows[i]["GRADE"]),
                                isActive = Convert.ToString(dsGrade.Tables[0].Rows[i]["ISACTIVE"]),
                            });
                        }

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Grade Not Fount");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Grade Not Fount");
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
        [Route("GradeSave")]
        public async Task<IActionResult> GradeSave()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string gID = "";

            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string _grade = Convert.ToString(formCollection["Grade"]);
                string _isactive = Convert.ToString(formCollection["IsActive"]);
                string _gID = Convert.ToString(formCollection["gID"]);



                DataSet ds = new DataSet();
                ds = _clib.ExecuteProcedures("SeqVal", "GRADE_SEQ");
                gID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                if (ds != null)
                {
                    gID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                }
                else
                {
                    gID = "";
                }
                if (gID != "")
                {
                    String Insert = "Insert Into GRADE (GRADEID,GRADE,ISACTIVE) Values (" +
                                Convert.ToInt32(gID) + ", " +
                                "'" + Convert.ToString(_grade).ToUpper() + "'" + ", " +
                                 Convert.ToInt32(_isactive) + ")";
                    if (_clib.ExecuteSQL(Insert) == true)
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
            catch (Exception ex)
            {
                saveflag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                // _clib.RollBack();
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
        [Route("GradeUpdate")]
        public async Task<IActionResult> GradeUpdate()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            _clib = new Clib(_dal.GetConnectionString(_tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string gID = "";

            try
            {

                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string _grade = Convert.ToString(formCollection["Grade"]);
                string _isactive = Convert.ToString(formCollection["IsActive"]);
                string _gID = Convert.ToString(formCollection["gID"]);


                string Upadte = " Update GRADE Set " +
              " GRADE= " + "'" + Convert.ToString(_grade).ToUpper() + "'" + ", " +
               " ISACTIVE= " + Convert.ToInt32(_isactive) +
            " WHERE GRADEID  =" + Convert.ToInt32(_gID);

                if (_clib.ExecuteSQL(Upadte) == true)
                {
                    saveflag = "T";
                    _Return = _cc.Message("s", "Record Updated Successfully");
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Error in Record Saving");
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



    }
}
