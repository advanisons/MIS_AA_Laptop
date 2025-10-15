using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using checkduplicate;
using clib;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace applications.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommonController : Controller
    {
        [HttpPost]
        [Route("ActiveUpdate")]
        public IActionResult ActiveUpdate(Param.pCommon.pActive _pua)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_pua.tokan));
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_pua.tokan));
            globalservices.CommanClass _cc = new CommanClass();
            string _Return = "";
            string saveflag = "";
            _cc = new CommanClass();
            _clib.Connect();
            _clib.Begin();
            try
            {
              
                string updStatus = " UPDATE " + _pua.tablename + " SET " +
                     _pua.fieldname + "=" + Convert.ToInt32(_pua.fieldvalue) + " WHERE " +
                     _pua.wherename + "=" + Convert.ToInt64(_pua.wherevalue);
                if (_clib.ExecuteTSQL(updStatus) == true)
                {
                    saveflag = "T";
                    _clib.Commit();
                    _Return = _cc.Message("s", "Record Update Successfully.");
                }
                else
                {
                    if (saveflag == "F")
                    {
                        
                        saveflag = "F";
                        _clib.RollBack();
                        _Return = _cc.Message("e", "Error in Updating");
                    }
                }
            }
            catch (Exception ex)
            {
                _clib.RollBack();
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

