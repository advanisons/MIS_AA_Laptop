using dataclass;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using globalservices;
using reportengine.Param;
using reportengine.Model;
using reportengine.Helper;
using reportengine.BusinessLayer;
//using brick_api.BusinessLayer.Interface;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace brick_api.Controllers.DashBoard
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        /*        Clib CLIB;
                DataClass oDbUtil;
                CommanClass _cc;
                String _basepath = "";
                SPLINCENSE.CryptoGraphyExample _CheckLic;

                private readonly IConfiguration _configuration;


                DashboardBAL objBal = null;

                public DashboardController()
                {
                    this.objBal = new DashboardBAL();
                }*/
        DashboardBAL objBal = null;

        public DashboardController()
        {
            this.objBal = new DashboardBAL();
        }


        [HttpPost]
        [Route("Dashboard")]
        public IActionResult Dashboard(pDashboard _pdb)
        {            
            string SuccessFlag = "T", _Return="";
            //Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<object> objResponse = new List<object>();
            try
            {
                objResponse = objBal.GetDashboardButton(_pdb);
                if(objResponse!=null)
                {
                    if(objResponse.Count>0)
                    {
                        SuccessFlag = "T";
                    }
                    else
                    {
                        _Return = _cc.Message("e", "500~Record Not Found.");
                        SuccessFlag = "F";
                    }
                }
                else
                {
                    _Return = _cc.Message("e", "500~Record Not Found.");
                    SuccessFlag = "F";
                }

            }
            catch (Exception ex)
            {
                _Return = _cc.Message("e", "500~Record Not Found.");
                SuccessFlag = "F";
            }
            var response = (Object)null;

            if (SuccessFlag == "T")
            {
                response = new
                {
                    Success = true,
                    Responsedata = objResponse,
                };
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
        [Route("ChartDetail")]
        public IActionResult DashboardChart(pDashboard _pdb)
        {
            var response = (Object)null;
            List<object> objResponse = new List<object>();
            try
            {
                objResponse = objBal.GetDashboardChart(_pdb);
                response = new
                {
                    Success = true,
                    Responsedata = objResponse,
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                response = new
                {
                    Success = false,
                    Responsedata = objResponse,
                };
                return Ok(response);
            }
        }




    }
}
