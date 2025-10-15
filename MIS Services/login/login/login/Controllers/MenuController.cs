using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

using login.Model;
using login.Param;
using SPLINCENSE;
using clib;
using globalservices;
using dataclass;
using System.Data.SqlClient;
using static login.Model.mLogin;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace login.MenuControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : Controller
    {

        [HttpPost]
        [Route("Menu")]
        public IActionResult GetMenu(pLogin.pGetLoginCredentials _lcm)
        {
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib cl = new Clib(_dal.GetConnectionString(_lcm.tokan));
            DataTable dtpm = new DataTable();
            DataTable dtmm = new DataTable();
            globalservices.CommanClass _cc = new CommanClass();
           
            string _Return="";
            List<mLogin.mMenu> objmMenu = new List<mLogin.mMenu>();
            SqlConnection con = new SqlConnection(_dal.GetConnectionString(_lcm.tokan));
            try
            {
                con.Open();
                SqlDataAdapter sqlda = new SqlDataAdapter("GetMenu", con);
                sqlda.SelectCommand.CommandType = CommandType.StoredProcedure;
                sqlda.SelectCommand.Parameters.AddWithValue("QueryType", _lcm.querytype);
                sqlda.SelectCommand.Parameters.AddWithValue("Search", _lcm.search);
                sqlda.SelectCommand.Parameters.AddWithValue("Userid", _lcm.userid);
                sqlda.Fill(dtmm);
                dtpm = dtmm;
                DataRow[] resultpaentmenu = dtpm.Select("PARENTMENUID=0");
                if (resultpaentmenu.Length > 0)
                {
                    for (int i = 0; i < resultpaentmenu.Length; i++)
                    {
                        objmMenu.Add(new mLogin.mMenu()
                        {
                            menuid = Convert.ToString(resultpaentmenu[i]["MENUID"]),
                            parentmenuid = Convert.ToString(resultpaentmenu[i]["PARENTMENUID"]),
                            title = Convert.ToString(resultpaentmenu[i]["TITLE"]),
                            description = Convert.ToString(resultpaentmenu[i]["DESCRIPTION"]),
                            url = Convert.ToString(resultpaentmenu[i]["URL"]),
                            iconimage = Convert.ToString(resultpaentmenu[i]["ICONIMAGE"]),
                            menucode = Convert.ToString(resultpaentmenu[i]["MENUCODE"]),
                            addrecord = Convert.ToString(resultpaentmenu[i]["ADD_RECORD"]),
                            updrecord = Convert.ToString(resultpaentmenu[i]["UPDATE_RECORD"]),
                            delrecord = Convert.ToString(resultpaentmenu[i]["DELETE_RECORD"]),
                            defaultcontrol = Convert.ToString(resultpaentmenu[i]["DEFAULT_CONTROL"]),
                            defaultstatus = Convert.ToString(resultpaentmenu[i]["DEFAULT_STATUS"]),
                            imagepath = Convert.ToString(resultpaentmenu[i]["IMAGEPATH"]),
                            project = Convert.ToString(resultpaentmenu[i]["PROJECT"]),

                            ChildMenu = GetChild(Convert.ToString(resultpaentmenu[i]["MENUID"]), dtmm),
                        });
                    }
                    _Return = "true";
                }
                else
                {
                    _Return = _cc.Message("e", "Record Not Found");
                }
            }
            catch (Exception ex)
            {
                _Return = _cc.Message("e", "Exception:" + ex.Message);
            }
            finally
            {
                _dal.Dispose();
                cl.DisposeResources();
                _cc.Dispose();
                con.Close();

            }
            if (_Return == "true")
            {
                return Ok(objmMenu);
            }
            else
            {
                return Ok(_Return);
            }
            
        }

        [NonAction]
        public List<mChildMenu> GetChild(string meniid, DataTable _dtFull)
        {
            List<mChildMenu> objmChildMenu = new List<mChildMenu>();
            DataRow[] resultssubmenu = _dtFull.Select("parentmenuid=" + meniid);
            for (int sm = 0; sm < resultssubmenu.Length; sm++)
            {
                objmChildMenu.Add(new mChildMenu()
                {
                    menuid = Convert.ToString(resultssubmenu[sm]["MENUID"]),
                    parentmenuid = Convert.ToString(resultssubmenu[sm]["PARENTMENUID"]),
                    title = Convert.ToString(resultssubmenu[sm]["TITLE"]),
                    description = Convert.ToString(resultssubmenu[sm]["DESCRIPTION"]),
                    url = Convert.ToString(resultssubmenu[sm]["URL"]),
                    iconimage = Convert.ToString(resultssubmenu[sm]["ICONIMAGE"]),
                    menucode = Convert.ToString(resultssubmenu[sm]["MENUCODE"]),
                    addrecord = Convert.ToString(resultssubmenu[sm]["ADD_RECORD"]),
                    updrecord = Convert.ToString(resultssubmenu[sm]["UPDATE_RECORD"]),
                    delrecord = Convert.ToString(resultssubmenu[sm]["DELETE_RECORD"]),
                    defaultcontrol = Convert.ToString(resultssubmenu[sm]["DEFAULT_CONTROL"]),
                    defaultstatus = Convert.ToString(resultssubmenu[sm]["DEFAULT_STATUS"]),
                    imagepath = Convert.ToString(resultssubmenu[sm]["IMAGEPATH"]),
                    project = Convert.ToString(resultssubmenu[sm]["PROJECT"]),
                });
            }
            return objmChildMenu;
        }

    }
}

