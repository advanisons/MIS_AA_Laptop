using dataclass;
using globalservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using applications.Model;
using applications.Param;

namespace applications.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationCredentialsController : Controller
    {
        [HttpPost]
        [Route("GetLocationCredentials")]
        public IActionResult GetRole(Param.pGetLocationCredentials _plocc)
        {
            String saveflag = "F", _Return = "F";
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mUserLocation> objuserlocation = new List<mUserLocation>();

            try
            {
                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _plocc.querytype);
                oDbUtil.AddParameters("@UserID", DBUtilDBType.Varchar, DBUtilDirection.In, 10, _plocc.userid);
                oDbUtil.AddParameters("@IsActive", DBUtilDBType.Varchar, DBUtilDirection.In, 5, _plocc.isactive);
                oDbUtil.AddParameters("@LocationID", DBUtilDBType.Varchar, DBUtilDirection.In, 5, _plocc.locationid);

                DataSet dsLocationCredentials = new DataSet();
                dsLocationCredentials = oDbUtil.Execute_StoreProc_DataSet("UserLocationCredentials_Get", _dal.GetConnectionString(_plocc.tokan));
                if (dsLocationCredentials != null)
                {
                    if (dsLocationCredentials.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsLocationCredentials.Tables[0].Rows.Count; i++)
                        {
                            switch (_plocc.querytype)
                            {
                                case "lMqVmtq1":
                                case "k6cPD7e2":
                                case "39vuyIs3":
                                case "5aWnWXi4":
                                case "345fBdP5":

                                    objuserlocation.Add(new mUserLocation()
                                        {
                                            ulocationid = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["USER_LOCATIONID"]),
                                            userid = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["USERID"]),
                                            locationid = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LOCATIONID"]),
                                            username = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["USERNAME"]),
                                            isactive = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["ISACTIVE"]),
                                            exciseaddr = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["EXCISE_ADDRESS"]),
                                            loccode = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LOCCODE"]),
                                            locationname = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LOCATIONNAME"]),
                                            prefix = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["PREFIX"]),
                                            contact = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["CONTACT"]),
                                            locaddr = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["ADDRESS"]),
                                            city = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["CITY"]),
                                            state = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["STATE"]),
                                            zip = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["ZIP"]),
                                            phone = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["PHONE"]),
                                            fax = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["FAX"]),
                                            email = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["EMAIL"]),
                                            pan = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["PAN"]),
                                            vat = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["VAT"]),
                                            tin = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["TIN"]),
                                            excise = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["EXCISE"]),
                                            cst = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["CST"]),
                                            st = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["ST"]),
                                            exrange = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["EXRANGE"]),
                                            exdiv = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["EXDIVISION"]),
                                            collectorate = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["COLLECTORATE"]),
                                            commissionnerate = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["COMMISSIONERATE"]),
                                            license = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LICENCE"]),
                                            juridiction = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["JURISDICTION"]),
                                            companyddr = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["COMPANY_ADDRESSID"]),
                                            day = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["DAY"]),
                                            status = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["STATUS"]),
                                            cbal = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["CBAL"]),
                                            lbt = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LBT"]),
                                            synchronize = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["SYNCHRONIZE"]),
                                            statussms = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["STATUS_SMS"]),
                                            tsms = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["T_SMS"]),
                                            invprintrpt = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["INV_PRINT_RPT"]),
                                            lastsyncdate = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LASTSYNCDATE"]),
                                            defaultloc = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["DEFAULT_LOCATION"]),
                                            deafultaxdetailed = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["DEAFULT_TAXDETAILID"]),
                                            taxinclusive = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["TAX_INCLUSIVE"]),
                                            printname = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["PRINT_NAME"]),
                                            poweredby = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["POWEREDBY"]),
                                            gst = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["GST"]),
                                            deafultstateid = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["DEFAULT_STATEID"]),
                                            lic2 = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["Licence2"]),
                                            website = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["WEBSITE"]),
                                            loctypeid = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LOCATIONTYPE_ID"]),
                                            locsubtypeid = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LOCATION_SUBTYPE_ID"]),
                                            currid = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["CURRID"]),
                                            parentlocid = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["PARENTLOCID"]),
                                            countryid = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["COUNTRYID"]),
                                            lic3 = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LICENCE3"]),
                                            lic4 = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LICENCE4"]),
                                            lic5 = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["LICENCE5"]),
                                            area = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["AREA"]),
                                            capacity = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["CAPACITY"]),
                                            isacpacityapp = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["ISCAPACITY_APP"]),
                                            isfixedapp = Convert.ToString(dsLocationCredentials.Tables[0].Rows[i]["ISFIXED_APP"]),
                                        });
                                    
                                    break;
                                
                                
                               
                                
                            }
                        }

                        saveflag = "T";
                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("i", "Grade Not Fount");
                    }
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("i", "Grade Not Fount");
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
                switch (_plocc.querytype)
                {
                    case "lMqVmtq1":
                    case "k6cPD7e2":
                    case "39vuyIs3":
                    case "5aWnWXi4":
                    case "345fBdP5":
                        response = new
                        {
                            Success = true,
                            Responsedata = objuserlocation,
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
