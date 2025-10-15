using checkduplicate;
using clib;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace masters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SAPMatController : Controller
    {
        [HttpPost]
        [Route("SaveSapMat")]
        public async Task<IActionResult> SaveSapMat()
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
            string sapmatid = "";
            string _checkdupre;
            string _newrecno = "";

            try
            {


                string _mgr1id = Convert.ToString(formCollection["mgr1id"]);
                string _pgrid = Convert.ToString(formCollection["pgrid"]);
                string _mgrid = Convert.ToString(formCollection["mgrid"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);



                _clib.Connect();
                _clib.Begin();

                   /* string _checkdupuser = _cd.CheckDuplicateRecord("CONVERT(VARCHAR,FROM_MT_VALUE)+" + "'#'" + "+CONVERT(VARCHAR,TO_MT_VALUE)",
                     "MAPPING_DATA", _frmmtid + "#" + tomtid[i]);*/
         /*       string _checkdupuser = _cd.CheckDuplicateRecord("MGR1_ID+'#'+PGR_ID+'#'+MGR_ID",
                         "SAP_MAT", _mgr1id + "#" + _pgrid + "#" + _mgrid);*/

                string _checkdupuser = _cd.CheckDuplicateRecord("CONVERT(VARCHAR,MGR1_ID)+" + "'#'" + "+CONVERT(VARCHAR,PGR_ID)+" + "'#'" + "+CONVERT(VARCHAR,MGR_ID)",
                    "SAP_MAT", _mgr1id + "#" + _pgrid + "#" + _mgrid);

                if (_checkdupuser == "NF")
                    {
                        _checkdupre = "NF";
                    }
                    else
                    {
                        
                        _checkdupre = _mgr1id + " " + _pgrid + " " + _mgrid;
                    }


                    if (_checkdupre == "NF")
                    {
                        DataSet ds = new DataSet();
                        ds = _clib.ExecuteProcedures("SeqVal", "SAP_ID_SEQ");
                        sapmatid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                        if (ds != null && ds.Tables[0].Rows.Count > 0)
                        {
                        sapmatid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                        }
                        else
                        {
                        sapmatid = "";
                        }
                        if (sapmatid != "")
                        {
                            String Insert = "Insert Into SAP_MAT (SAP_ID, COMPANY_ID, MGR1_ID, PGR_ID, MGR_ID) Values (" +
                                     Convert.ToInt32(sapmatid) + ", " +
                                           +Convert.ToInt32(_companyid) + ", " +
                                             +Convert.ToInt32(_mgr1id) + ", " +
                                               +Convert.ToInt32(_pgrid) + ", " +
                                                 +Convert.ToInt32(_mgrid) + ")";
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
                        _Return = _cc.Message("i", "Duplicate Record Found= " + _checkdupre);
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
        [Route("UpdateSapMat")]
        public async Task<IActionResult> UpdateSapMat()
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
            string _checkdupre;

            try
            {
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _mgr1id = Convert.ToString(formCollection["mgr1id"]);
                string _pgrid = Convert.ToString(formCollection["pgrid"]);
                string _mgrid = Convert.ToString(formCollection["mgrid"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);
                string _sapupdid = Convert.ToString(formCollection["sapupdid"]);
                string _checkdupuser = _cd.CheckDuplicateRecord("MGR1_ID+'#'+PGR_ID+'#'+MGR_ID",
           "SAP_MAT", _mgr1id + "#" + _pgrid + "#" + _mgrid);
                if (_checkdupuser == "NF")
                {
                    _checkdupre = "NF";
                }
                else
                {

                    _checkdupre = _mgr1id + " " + _pgrid + " " + _mgrid;
                }


                if (_checkdupre == "NF")
                {

                string Update = "Update SAP_MAT Set" +
                        " COMPANY_ID=" +Convert.ToInt32(_companyid) + ", " +
                        " MGR1_ID=" +Convert.ToInt32(_mgr1id) + ", " +
                         " PGR_ID=" +Convert.ToInt32(_pgrid) + ", " +
                          " MGR_ID=" + Convert.ToInt32(_mgrid) + 
                " WHERE SAP_ID ="  + Convert.ToInt32(_sapupdid);

                if (_clib.ExecuteSQL(Update) == true)
                        {
                            saveflag = "T";
                            _Return = _cc.Message("s", "Updated Successfully");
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
                    _Return = _cc.Message("i", "Duplicate Record Found= " + _checkdupre);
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
        [Route("SaveSapMatMap")]
        public async Task<IActionResult> SaveSapMatMap()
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
            string smmid = "";
            string _checkdupre;
            string _newrecno = "";

            try
            {


                /*string _mgr1id = Convert.ToString(formCollection["mgr1id"]);
                string _pgrid = Convert.ToString(formCollection["pgrid"]);
                string _mgrid = Convert.ToString(formCollection["mgrid"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);*/
                string _userId = Convert.ToString(formCollection["userid"]);
                string _pushtype = Convert.ToString(formCollection["pushtype"]);
                string _branchid = Convert.ToString(formCollection["branchid"]);
                string _productid = Convert.ToString(formCollection["productid"]);
                string _Isactive = Convert.ToString(formCollection["isActive"]);
                string _prdupdid = Convert.ToString(formCollection["prdupdid"]);
                string _BranchUserId = Convert.ToString(formCollection["BranchUserID"]);
                string _BranchUserEmail = Convert.ToString(formCollection["BranchUserEmail"]);
                string _BranchName = Convert.ToString(formCollection["BranchName"]);
                string _gridvalue = formCollection["GridValue"];



                _clib.Connect();
                _clib.Begin();
                string _checkdupuser = _cd.CheckDuplicateRecord("BRANCH_ID+'#'+SAP_ID+'#'+UserId",
                         "SAP_MAT", _branchid + "#" + _productid + "#" + _BranchUserId);
                if (_checkdupuser == "NF")
                {
                    _checkdupre = "NF";
                }
                else
                {

                    _checkdupre = _productid;
                }


                if (_checkdupre == "NF")
                {
                    DataSet ds = new DataSet();
                    ds = _clib.ExecuteProcedures("SeqVal", "BRANCH_ID_SEQ");
                    smmid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        smmid = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                        smmid = "";
                    }
                    if (smmid != "")
                    {
                        String Insert = "Insert Into SAPBRANCH ( SAPBRANCH_ID,BRANCH_ID,SAP_ID,ISACTIVE,UserId)" +
                                  "Values (" +
                                  Convert.ToInt32(smmid) + "," +
                                   Convert.ToInt32(_branchid) + "," +
                                  Convert.ToInt32(_productid) + "," +
                                   Convert.ToDouble(_Isactive) + "," +
                                   Convert.ToDouble(_BranchUserId) +
                                 ")";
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
                    _Return = _cc.Message("i", "Duplicate Record Found= " + _checkdupre);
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


    }
}
