using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using fileupload.Param;
using fileupload.Model;
using System.Diagnostics;
using System.Net.Http.Headers;
using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel.Design;
using System.Resources;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace fileupload.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RptechActivityController : Controller
    {
        [HttpPost]
        [Route("Activity")]
        public async Task<IActionResult> NewRequest()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();
            string nrID, ID = "";
            string activityidno, activityid0, preactivity, duration, duration1, Regdt, P1compdt, P2compdt, P1Add, P2Add, Pvalue, days;
            string folderNameImg, RentfolderNameImg = "";
            string fileNamefile, RentfileNamefile = "";
            int _id;
            string fileinsdate = DateTime.Now.ToString("dd-MMM-yyyy");
            string chkplantcode = "F", chksloccode = "F";
            string _expdt;
            string _fromdate = "", _todte = "";
            string _fdt = "", _tdt = "", fdt = "", tdt = "";
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            _clib = new Clib(_dal.GetConnectionString(_tokan));
            FileUploadCommanClass flucc = new FileUploadCommanClass();

            try
            {
               
                string _pushtype = Convert.ToString(formCollection["_pushtype"]);
                string _reqdate = Convert.ToString(formCollection["reqdate"]);
                string _userid = Convert.ToString(formCollection["userid"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);
                string _username = Convert.ToString(formCollection["username"]);
                string _plantcode = Convert.ToString(formCollection["plantcode"]);
                string _activitytypeid = Convert.ToString(formCollection["activitytypeid"]);
                string _sloccode = Convert.ToString(formCollection["sloccode"]);
                string _activityid = Convert.ToString(formCollection["activityid"]);
                string _statusid = Convert.ToString(formCollection["statusid"]);
                string _statusupdateuser = Convert.ToString(formCollection["statusupdateuser"]);
                string _remark = Convert.ToString(formCollection["remark"]);
                string _parentid = Convert.ToString(formCollection["parentid"]);
                string _ereqid = Convert.ToString(formCollection["ereqid"]);

                //----------------attachment

                string _RentfileImage = Convert.ToString(formCollection["RentfileImage"]);
                string _contactperson = Convert.ToString(formCollection["contactperson"]);
                string _contactno = Convert.ToString(formCollection["contactno"]);
                string _gstno = Convert.ToString(formCollection["gstno"]);
                string _mailid = Convert.ToString(formCollection["mailid"]);
                string _shortaddr = Convert.ToString(formCollection["shortaddr"]);
                /* string _fromdt = Convert.ToString(formCollection["fromdt"]);
                 string _todate = Convert.ToString(formCollection["todt"]);*/
                string _creditlimit = Convert.ToString(formCollection["creditlimit"]);


                string _reqdt = _reqdate;
                var datestring = _reqdt;
                var dater = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                string _requestdt = dater.ToString("dd-MMM-yyyy");

                var fileImg = formCollection.Files["fileImage"];
                var fileRentImage = formCollection.Files["RentfileImage"];
                var files = formCollection.Files;


                int numericvalue;
                bool isNumber = int.TryParse(_plantcode, out numericvalue);
                //if (int.TryParse(_plantcode, out numericvalue) && _plantcode.Length != 4)
                if (isNumber != true)
                {
                    chkplantcode = "F";
                    _Return = _cc.Message("e", "Plant Code should be in Numberic ");
                }
                else
                {

                    if (_plantcode.Length != 4)
                    {
                        chkplantcode = "F";
                        _Return = _cc.Message("e", "Plant Code length should be 4 digit");
                    }
                    else
                    {
                        chkplantcode = "T";
                    }
                }

                // string _plantcode = "ABC123"; // Example input

                bool isAlphanumeric = _sloccode.All(char.IsLetterOrDigit); // Checks if all characters are alphanumeric

                if (!isAlphanumeric)
                {
                    chksloccode = "F";
                    _Return = _cc.Message("e", "SLOC Code should be alphanumeric.");
                }
                else
                {
                    if (_sloccode.Length != 4)                  
                    {
                        chksloccode = "F";
                        _Return = _cc.Message("e", "SLOC Code length should be 4 characters.");
                    }
                    else
                        {
                        chksloccode = "T";
                    }
                }


                if (chkplantcode == "T" && chksloccode == "T")
                {
                    saveflag = "T";
                }
                else
                {
                    saveflag = "F";
                }

                //switch (chksloccode)
                //{
                //    // plant code
                //    case "739":



                //        break;
                //    //sloc code
                //    case "741":
                //        if (chkplantcode == "T")
                //        {
                //            saveflag = "T";
                //        }
                //        else
                //        {
                //            saveflag = "F";
                //        }
                //        break;
                //    //change address
                //    case "742":
                        
                //        break;

                //}


               






                if (saveflag == "T")
                {

                    string _fromdt = "";//Convert.ToString(_pml.mfgdate);
                    if (_fromdt == "null" || _fromdt == "" || _fromdt == "undefined" || _fromdt == null)
                    {
                        _fromdate = "null";
                    }
                    else
                    {
                        _fromdt = "";//Convert.ToString(_pml.mfgdate);
                        var fdatestring = _fromdt;
                        var fdate = DateTime.Parse(new string(fdatestring.Take(24).ToArray()));
                        _fromdate = "'" + fdate.ToString("dd-MMM-yyyy") + "'";
                    }


                    string _todate = "";//Convert.ToString(_pml.mfgdate);
                    if (_todate == "null" || _todate == "" || _todate == "undefined" || _todate == null)
                    {
                        _todte = "null";
                    }
                    else
                    {
                        _todate = "";//Convert.ToString(_pml.mfgdate);
                        var datestrings = _todate;
                        var datee = DateTime.Parse(new string(datestrings.Take(24).ToArray()));
                        _todte = "'" + datee.ToString("dd-MMM-yyyy") + "'";
                    }

                    //----------------------------------------------------------------
                    if (Convert.ToInt32(_activitytypeid) == 739)

                    {
                        _id = 1;
                    }
                    else if (Convert.ToInt32(_activitytypeid) == 740 || Convert.ToInt32(_activitytypeid) == 741)
                    {
                        _id = 2;
                    }
                    else
                    {
                        _id = 4;

                    }

                    DataClass oDbUtil = new DataClass();
                    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "5");
                    oDbUtil.AddParameters("@LocationID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                    oDbUtil.AddParameters("@StatusID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                    oDbUtil.AddParameters("@RecordID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                    oDbUtil.AddParameters("@FromDate", DBUtilDBType.DateTime, DBUtilDirection.In, 100, "01-JAN-2024");
                    oDbUtil.AddParameters("@ToDate", DBUtilDBType.DateTime, DBUtilDirection.In, 100, "01-JAN-2025");
                    oDbUtil.AddParameters("@SEARCH", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                    oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _id);
                    oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                    oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");




                    DataSet dswms = new DataSet();
                    dswms = oDbUtil.Execute_StoreProc_DataSet("Rptech_Activity_Get", _dal.GetConnectionString(_tokan));
                    if (dswms != null)
                    {
                        if (dswms.Tables[0].Rows.Count > 0)
                        {
                            activityid0 = Convert.ToString(dswms.Tables[1].Rows[0]["ACTIVITY_ID"]);
                            duration = Convert.ToString(dswms.Tables[1].Rows[0]["DURATION"]);
                            duration1 = Convert.ToString(dswms.Tables[0].Rows[0]["DURATION"]);

                            Regdt = _requestdt;

                            string[] noofdayss = duration.Split(" ");
                            int daysToAdds = int.Parse(noofdayss[0]);
                            DateTime newDates = dater.AddDays(daysToAdds);
                            string newDateStrings = newDates.ToString("dd-MMM-yyyy");
                            P1compdt = newDateStrings;  // Assign value to P1 here



                            string[] noofdays1 = duration1.Split(" ");
                            int daysToAdd1 = int.Parse(noofdays1[0]);
                            DateTime p2Date = DateTime.ParseExact(P1compdt, "dd-MMM-yyyy", null);
                            DateTime newDate1 = p2Date.AddDays(daysToAdd1);
                            string newDateString1 = newDate1.ToString("dd-MMM-yyyy");
                            P2compdt = newDateString1;  // Assign value to P2 here





                            //-----------------------------------------------------------------





                            string[] pushtype = _pushtype.Split("#");
                            if (pushtype[0] == "S")
                            {



                                DataSet ds = new DataSet();
                                ds = _clib.ExecuteProcedures("SeqVal", "Request_ID_SEQ");//-----------------------------
                                nrID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                                if (ds != null)
                                {
                                    nrID = Convert.ToString(ds.Tables[0].Rows[0][0]);
                                }
                                else
                                {
                                    nrID = "";
                                }
                                
                                //folderNameImg = Path.Combine("Resources/Images" + "/" + _companyid + "/" + nrID + "/" + "AttachmentFile" + "/" + "GSTCertificate");
                                folderNameImg = Path.Combine("Resources/Images/attachmentdata" + "/" + _companyid + "/" + "GSTCertificate");
                                var pathToSaveImg = Path.Combine(Directory.GetCurrentDirectory(), folderNameImg);
                                if (!Directory.Exists(pathToSaveImg))
                                {
                                    Directory.CreateDirectory(pathToSaveImg);
                                }

                                var imgpath = "";
                                if (fileImg != null)
                                {
                                    fileNamefile = ContentDispositionHeaderValue.Parse(fileImg.ContentDisposition).FileName.Trim('"');
                                    //fileNamefile = _UploadFileID + "_" + fileNamefile;
                                    //fileNamefile = ContentDispositionHeaderValue.Parse(fileImg.ContentDisposition).FileName?.Trim('"') ?? "default.jpg";
                                    string ext = Path.GetExtension(fileNamefile);
                                    fileNamefile = nrID + "_" + fileinsdate + "_" + flucc.GenerateRandomCode() + ext;

                                    imgpath = Path.Combine(folderNameImg, fileNamefile);
                                    var dbPathfile = Path.Combine(folderNameImg, imgpath);
                                    using (var stream = new FileStream(imgpath, FileMode.Create))
                                    {
                                        fileImg.CopyTo(stream);

                                    }
                                }
                                //----------------rent agreement
                                //RentfolderNameImg = Path.Combine("Resources/Images" + "/" + _companyid + "/" + nrID + "/" + "AttachmentFile" + "/" + "RentAgreement");
                                RentfolderNameImg = Path.Combine("Resources/Images/attachmentdata" + "/" + _companyid + "/" + "RentAgreement");
                                var RentpathToSaveImg = Path.Combine(Directory.GetCurrentDirectory(), RentfolderNameImg);
                                if (!Directory.Exists(RentpathToSaveImg))
                                {
                                    Directory.CreateDirectory(RentpathToSaveImg);
                                }

                                var rentimgpath = "";
                                if (fileRentImage != null)
                                {
                                    RentfileNamefile = ContentDispositionHeaderValue.Parse(fileRentImage.ContentDisposition).FileName.Trim('"');
                                    //fileNamefile = _UploadFileID + "_" + fileNamefile;

                                    string ext = Path.GetExtension(RentfileNamefile);
                                    RentfileNamefile = nrID + "_" + fileinsdate + "_" + flucc.GenerateRandomCode() + ext;
                                    rentimgpath = Path.Combine(RentfolderNameImg, RentfileNamefile);
                                    var dbRentPathfile = Path.Combine(RentfolderNameImg, rentimgpath);
                                    using (var stream = new FileStream(rentimgpath, FileMode.Create))
                                    {
                                        fileRentImage.CopyTo(stream);

                                    }
                                }
                                rentimgpath = rentimgpath.Replace("\\", "/");
                                imgpath = imgpath.Replace("\\", "/");

                                if (nrID != "")
                                {

                                    string insert = "INSERT INTO ACTIVITY_PROCESS( REQ_ID, PARENT_ID, REQ_DATE,EXPECTED_DT, USER_ID, ACTIVITY_TYPEID, PLANT_CODE,SLOC_CODE,ACTIVITY_ID,STATUS_UPDATEUSER," +
                                        "CONTACT_PERSON, CONTACT_NO, GST_NO, MAIL_ID, SHORT_ADDRESS, FROM_DT, TO_DT, CREDIT_LIMIT, GSTCERTIFECATE_PATH, RENTAGREEMENT_PATH,REMARK)VALUES("
                               + Convert.ToInt32(nrID) + "," +
                                +Convert.ToInt32(_parentid) + "," +
                                 "'" + _requestdt + "'" + ", " +
                                 "'" + P1compdt + "'" + ", " +
                               +Convert.ToInt32(_userid) + "," +
                               +Convert.ToInt32(_activitytypeid) + "," +
                                 "'" + Convert.ToString(_plantcode) + "'" + "," +
                                 "'" + Convert.ToString(_sloccode) + "'" + "," +
                                       +Convert.ToInt32(1) + "," +
                                   +Convert.ToInt32(_statusupdateuser) + "," +
                             //-----------------rent
                             "'" + Convert.ToString(_contactperson) + "'" + "," +
                                            "'" + Convert.ToString(_contactno) + "'" + "," +
                                            "'" + Convert.ToString(_gstno) + "'" + "," +
                                            "'" + Convert.ToString(_mailid) + "'" + "," +
                                            "'" + Convert.ToString(_shortaddr) + "'" + "," +
                                                  _fromdate + ", " +
                                                   _todte + ", " +
                                            "'" + Convert.ToString(_creditlimit) + "'" + "," +
                                                   "'" + (fileImg != null ? Convert.ToString(imgpath) : "Resources/Images/headerimages/noimageicon.png") + "'" + "," +
                                                    "'" + (fileRentImage != null ? Convert.ToString(rentimgpath) : "Resources/Images/headerimages/noimageicon.png") + "'" + "," +
                               "'" + Convert.ToString(_remark) + "'" + ")";
                                    if (_clib.ExecuteSQL(insert) == true)
                                    {
                                        saveflag = "T";
                                        _Return = _cc.Message("s", "Record Save successfully");

                                    }
                                    else
                                    {
                                        saveflag = "F";
                                        _Return = _cc.Message("e", "Error in Record Saving");
                                    }


                                }


                            }
                            else if (pushtype[0] == "E")
                            {


                                string UPDATE = "UPDATE ACTIVITY_PROCESS SET " +

                                       "PLANT_CODE=" + "'" + Convert.ToString(_plantcode) + "'" + "," +
                                        "SLOC_CODE=" + "'" + Convert.ToString(_sloccode) + "'" +
                              " WHERE REQ_ID =" + Convert.ToInt32(_ereqid) + "";
                                if (_clib.ExecuteSQL(UPDATE) == true)
                                {
                                    saveflag = "T";
                                    _Return = _cc.Message("s", "Record Updated successfully");
                                }
                                else
                                {
                                    saveflag = "F";
                                    _Return = _cc.Message("e", "Error in Record Saving");
                                }

                            }



                        }
                        else
                        {
                            saveflag = "F";
                            _Return = "e~404~o-c-1~Record Not Found";
                        }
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
        [Route("GetActivity")]
        public IActionResult GetRequestTrack(pActvity _pr)
        {
            string SuccessFlag = "F";
            String _Return = "";
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mGetActivity> _objreqQ1 = new List<mGetActivity>();
            List<mgetActivitydd> _objreqQ4 = new List<mgetActivitydd>();



            try
            {
                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pr.querytype);
                oDbUtil.AddParameters("@LocationID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pr.locationid);
                oDbUtil.AddParameters("@StatusID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pr.statusid);
                oDbUtil.AddParameters("@RecordID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pr.recordid);
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.DateTime, DBUtilDirection.In, 100, _pr.fromdate);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.DateTime, DBUtilDirection.In, 100, _pr.todate);
                oDbUtil.AddParameters("@SEARCH", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pr.search);
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pr.id);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pr.id2);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _pr.isactive);




                DataSet dswms = new DataSet();
                dswms = oDbUtil.Execute_StoreProc_DataSet("Rptech_Activity_Get", _dal.GetConnectionString(_pr.tokan));
                if (dswms != null)
                {
                    if (dswms.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dswms.Tables[0].Rows.Count; i++)
                        {
                            switch (_pr.querytype)
                            {
                                case "1":

                                    _objreqQ1.Add(new mGetActivity()
                                    {
                                        reqid = Convert.ToString(dswms.Tables[0].Rows[i]["REQ_ID"]),
                                        reqdate = Convert.ToString(dswms.Tables[0].Rows[i]["REQ_DATE"]),
                                        username = Convert.ToString(dswms.Tables[0].Rows[i]["USERNAME"]),
                                        activityid = Convert.ToString(dswms.Tables[0].Rows[i]["ACTIVITY_TYPEID"]),
                                        plantcode = Convert.ToString(dswms.Tables[0].Rows[i]["PLANT_CODE"]),
                                        remark = Convert.ToString(dswms.Tables[0].Rows[i]["REMARK"]),
                                        isactive = Convert.ToString(dswms.Tables[0].Rows[i]["ISACTIVE"]),
                                        activitytype = Convert.ToString(dswms.Tables[0].Rows[i]["ACTIVITY_TYPE"]),
                                        isrentattached = Convert.ToString(dswms.Tables[0].Rows[i]["ISRENTATTACHED"]),
                                        isgstnoacttached = Convert.ToString(dswms.Tables[0].Rows[i]["ISGSTNOATTACHED"]),
                                        statusid = Convert.ToString(dswms.Tables[0].Rows[i]["STATUS_ID"]),
                                        statusupdatedt = Convert.ToString(dswms.Tables[0].Rows[i]["STATUS_UPDATEUSER"]),
                                        statusupdateuser = Convert.ToString(dswms.Tables[0].Rows[i]["STATUS_UPDATEDT"]),
                                        sloccode = Convert.ToString(dswms.Tables[0].Rows[i]["SLOC_CODE"]),
                                        updateusername = Convert.ToString(dswms.Tables[0].Rows[i]["UPADTEUSERNAME"]),
                                        status = Convert.ToString(dswms.Tables[0].Rows[i]["STATUS"]),
                                        gstno = Convert.ToString(dswms.Tables[0].Rows[i]["GST_NO"]),

                                    });
                                    break;

                                //case "2":

                                //    _objreqQ2.Add(new Model.Request.mrentaggrementattach()
                                //    {
                                //        reqattachid = Convert.ToString(dswms.Tables[0].Rows[i]["REQ_ATTACH_ID"]),
                                //        contactperson = Convert.ToString(dswms.Tables[0].Rows[i]["CONTACT_PERSON"]),
                                //        contactno = Convert.ToString(dswms.Tables[0].Rows[i]["CONTACT_NO"]),
                                //        mailid = Convert.ToString(dswms.Tables[0].Rows[i]["MAIL_ID"]),
                                //        shortaddr = Convert.ToString(dswms.Tables[0].Rows[i]["SHORT_ADDRESS"]),
                                //        fromdt = Convert.ToString(dswms.Tables[0].Rows[i]["FROM_DT"]),
                                //        todt = Convert.ToString(dswms.Tables[0].Rows[i]["TO_DT"]),
                                //        creditlimit = Convert.ToString(dswms.Tables[0].Rows[i]["CREDIT_LIMIT"]),
                                //        imgfilepath = Convert.ToString(dswms.Tables[0].Rows[i]["IMG_PATH"]),
                                //        reqid = Convert.ToString(dswms.Tables[0].Rows[i]["REQ_ID"]),
                                //        isactive = Convert.ToString(dswms.Tables[0].Rows[i]["ISACTIVE"]),

                                //    });
                                //    break;

                                //case "3":

                                //    _objreqQ3.Add(new Model.Request.mgstcertifitattach()
                                //    {
                                //        reqattachid = Convert.ToString(dswms.Tables[0].Rows[i]["REQ_ATTACH_ID"]),
                                //        gstno = Convert.ToString(dswms.Tables[0].Rows[i]["GST_NO"]),
                                //        imgfilepath = Convert.ToString(dswms.Tables[0].Rows[i]["IMG_PATH"]),
                                //        reqid = Convert.ToString(dswms.Tables[0].Rows[i]["REQ_ID"]),
                                //        isactive = Convert.ToString(dswms.Tables[0].Rows[i]["ISACTIVE"]),

                                //    });
                                //    break;
                                case "4":

                                    _objreqQ4.Add(new mgetActivitydd()
                                    {
                                        activityid = Convert.ToString(dswms.Tables[0].Rows[i]["ACTIVITY_ID"]),
                                        pactivity = Convert.ToString(dswms.Tables[0].Rows[i]["PRECEEDING_ACTIVITY"]),
                                        task = Convert.ToString(dswms.Tables[0].Rows[i]["TASK"]),
                                        duration = Convert.ToString(dswms.Tables[0].Rows[i]["DURATION"]),
                                        slocplantid = Convert.ToString(dswms.Tables[0].Rows[i]["SLOC_PLANT_ID"]),
                                        isactive = Convert.ToString(dswms.Tables[0].Rows[i]["ISACTIVE"]),
                                    });
                                    break;
                            }
                            SuccessFlag = "T";
                        }

                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = "e~404~o-c-1~Record Not Found";
                    }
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

            var response = (Object)null;
            if (SuccessFlag == "T")
            {
                switch (_pr.querytype)
                {
                    case "1":

                        response = new
                        {
                            Success = true,
                            Responsedata = _objreqQ1,
                        };
                        break;
                    //case "2":

                    //    response = new
                    //    {
                    //        Success = true,
                    //        Responsedata = _objreqQ2,
                    //    };
                    //    break;
                    //case "3":

                    //    response = new
                    //    {
                    //        Success = true,
                    //        Responsedata = _objreqQ3,
                    //    };
                    //    break;
                    case "4":

                        response = new
                        {
                            Success = true,
                            Responsedata = _objreqQ4,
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
        [Route("ActivityTree")]
        public IActionResult GetNodes(pActvity _pbc)
        {
            bool _Return;
            DataTable dtpm = new DataTable();
            DataTable dtmm = new DataTable();
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<mGetActivity> parentnode = new List<mGetActivity>();
            SqlConnection con = new SqlConnection(_dal.GetConnectionString(_pbc.tokan));
            try
            {
                con.Open();

                SqlDataAdapter sqlda = new SqlDataAdapter("Rptech_Activity_Get", con);
                sqlda.SelectCommand.CommandType = CommandType.StoredProcedure;
                sqlda.SelectCommand.Parameters.AddWithValue("@QueryType", _pbc.querytype);
                sqlda.SelectCommand.Parameters.AddWithValue("@LocationID", _pbc.locationid);
                sqlda.SelectCommand.Parameters.AddWithValue("@StatusID", _pbc.statusid);
                sqlda.SelectCommand.Parameters.AddWithValue("@RecordID", _pbc.recordid);
                sqlda.SelectCommand.Parameters.AddWithValue("@FromDate", _pbc.fromdate);
                sqlda.SelectCommand.Parameters.AddWithValue("@ToDate", _pbc.todate);
                sqlda.SelectCommand.Parameters.AddWithValue("@SEARCH", _pbc.search);
                sqlda.SelectCommand.Parameters.AddWithValue("@ID", _pbc.id);
                sqlda.SelectCommand.Parameters.AddWithValue("@ID2", _pbc.id2);
                sqlda.SelectCommand.Parameters.AddWithValue("@Isactive", _pbc.isactive);




                sqlda.Fill(dtmm);
                dtpm = dtmm;
                DataRow[] resultpaentmenu = dtpm.Select("PARENT_ID=0");

                if (resultpaentmenu.Length > 0)
                {
                    for (int i = 0; i < resultpaentmenu.Length; i++)
                    {
                        parentnode.Add(new mGetActivity()
                        {

                            reqid = Convert.ToString(resultpaentmenu[i]["REQ_ID"]),
                            parentid = Convert.ToString(resultpaentmenu[i]["PARENT_ID"]),
                            task = Convert.ToString(resultpaentmenu[i]["TASK"]),
                            reqdate = Convert.ToString(resultpaentmenu[i]["REQ_DATE"]),
                            username = Convert.ToString(resultpaentmenu[i]["USERNAME"]),
                            activityid = Convert.ToString(resultpaentmenu[i]["ACTIVITY_TYPEID"]),
                            plantcode = Convert.ToString(resultpaentmenu[i]["PLANT_CODE"]),
                            remark = Convert.ToString(resultpaentmenu[i]["REMARK"]),
                            isactive = Convert.ToString(resultpaentmenu[i]["ISACTIVE"]),
                            activitytype = Convert.ToString(resultpaentmenu[i]["ACTIVITY_TYPE"]),
                            isrentattached = Convert.ToString(resultpaentmenu[i]["ISRENTATTACHED"]),
                            isgstnoacttached = Convert.ToString(resultpaentmenu[i]["ISGSTNOATTACHED"]),
                            statusid = Convert.ToString(resultpaentmenu[i]["STATUS_ID"]),
                            statusupdatedt = Convert.ToString(resultpaentmenu[i]["STATUS_UPDATEUSER"]),
                            statusupdateuser = Convert.ToString(resultpaentmenu[i]["STATUS_UPDATEDT"]),
                            sloccode = Convert.ToString(resultpaentmenu[i]["SLOC_CODE"]),
                            preactivity = Convert.ToString(resultpaentmenu[i]["PRECEEDING_ACTIVITY"]),
                            duration = Convert.ToString(resultpaentmenu[i]["DURATION"]),
                            slocplantid = Convert.ToString(resultpaentmenu[i]["SLOC_PLANT_ID"]),
                            updateusername = Convert.ToString(resultpaentmenu[i]["UPADTEUSERNAME"]),
                            status = Convert.ToString(resultpaentmenu[i]["STATUS"]),
                            regdt = Convert.ToString(resultpaentmenu[i]["REQ_DATE"]),
                            expdt = Convert.ToString(resultpaentmenu[i]["EXPECTED_DT"]),
                            gstcertipath = Convert.ToString(resultpaentmenu[i]["GSTCERTIFECATE_PATH"]),
                            rentagpath = Convert.ToString(resultpaentmenu[i]["RENTAGREEMENT_PATH"]),
                            gstno = Convert.ToString(resultpaentmenu[i]["GST_NO"]),

                            children = GetChild(Convert.ToString(resultpaentmenu[i]["REQ_ID"]), dtmm)

                        });
                    }
                    return Ok(parentnode);
                }
                else
                {
                    _Return = false;
                }
                if (_Return == true)
                {
                    return Ok(parentnode);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return Ok(ex);
                //throw;
            }
            finally
            {
                con.Close();
                _dal.Dispose();
                _cc.Dispose();
            }
        }
        [NonAction]
        public List<mGetActivity> GetChild(string meniid, DataTable _dtFull)
        {
            List<mGetActivity> _ChildNode = new List<mGetActivity>();
            DataRow[] resultssubmenu = _dtFull.Select("PARENT_ID=" + meniid);
            for (int sm = 0; sm < resultssubmenu.Length; sm++)
            {
                _ChildNode.Add(new mGetActivity()
                {

                    reqid = Convert.ToString(resultssubmenu[sm]["REQ_ID"]),
                    parentid = Convert.ToString(resultssubmenu[sm]["PARENT_ID"]),
                    task = Convert.ToString(resultssubmenu[sm]["TASK"]),
                    reqdate = Convert.ToString(resultssubmenu[sm]["REQ_DATE"]),
                    username = Convert.ToString(resultssubmenu[sm]["USERNAME"]),
                    activityid = Convert.ToString(resultssubmenu[sm]["ACTIVITY_TYPEID"]),
                    plantcode = Convert.ToString(resultssubmenu[sm]["PLANT_CODE"]),
                    remark = Convert.ToString(resultssubmenu[sm]["REMARK"]),
                    isactive = Convert.ToString(resultssubmenu[sm]["ISACTIVE"]),
                    activitytype = Convert.ToString(resultssubmenu[sm]["ACTIVITY_TYPE"]),
                    isrentattached = Convert.ToString(resultssubmenu[sm]["ISRENTATTACHED"]),
                    isgstnoacttached = Convert.ToString(resultssubmenu[sm]["ISGSTNOATTACHED"]),
                    statusid = Convert.ToString(resultssubmenu[sm]["STATUS_ID"]),
                    statusupdatedt = Convert.ToString(resultssubmenu[sm]["STATUS_UPDATEUSER"]),
                    statusupdateuser = Convert.ToString(resultssubmenu[sm]["STATUS_UPDATEDT"]),
                    sloccode = Convert.ToString(resultssubmenu[sm]["SLOC_CODE"]),
                    preactivity = Convert.ToString(resultssubmenu[sm]["PRECEEDING_ACTIVITY"]),
                    duration = Convert.ToString(resultssubmenu[sm]["DURATION"]),
                    slocplantid = Convert.ToString(resultssubmenu[sm]["SLOC_PLANT_ID"]),
                    updateusername = Convert.ToString(resultssubmenu[sm]["UPADTEUSERNAME"]),
                    status = Convert.ToString(resultssubmenu[sm]["STATUS"]),
                    regdt = Convert.ToString(resultssubmenu[sm]["REQ_DATE"]),
                    expdt = Convert.ToString(resultssubmenu[sm]["EXPECTED_DT"]),
                    gstcertipath = Convert.ToString(resultssubmenu[sm]["GSTCERTIFECATE_PATH"]),
                    rentagpath = Convert.ToString(resultssubmenu[sm]["RENTAGREEMENT_PATH"]),
                    gstno = Convert.ToString(resultssubmenu[sm]["GST_NO"]),

                    children = GetChild(Convert.ToString(resultssubmenu[sm]["REQ_ID"]), _dtFull)
                });
            }
            return _ChildNode;
        }


        [HttpPost]
        [Route("ActivityUpadtestaus")]
        public IActionResult ActivityUpadtestaus(pActvityStatus _pIN)
        {
            string _Return = "F";
            string saveflag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();


            _clib = new Clib(_dal.GetConnectionString(_pIN.tokan));
            try
            {

                string UPDATE = "UPDATE ACTIVITY_PROCESS SET " +
                    "STATUS_UPDATEUSER=" + Convert.ToInt32(_pIN.statususerid) + "," +
                           "STATUS_ID=" + Convert.ToInt32(_pIN.statusid) +
                  " WHERE REQ_ID =" + Convert.ToInt32(_pIN.reqid) + "";
                if (_clib.ExecuteSQL(UPDATE) == true)
                {
                    saveflag = "T";
                    _Return = _cc.Message("s", "Record Updated successfully");
                }
                else
                {
                    saveflag = "F";
                    _Return = _cc.Message("e", "Error in Record Saving");
                }


            }
            catch (Exception ex)
            {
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

        [HttpPost]
        [Route("ActivityDelete")]
        public IActionResult ActivityDelete(pDeleteActivity _pIN)
        {
            string _Return = "F";
            string SuccessFlag = "F";

            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();


            _clib = new Clib(_dal.GetConnectionString(_pIN.tokan));
            try
            {
                _clib.Connect();
                _clib.Begin();




                string deleteRec = "DELETE FROM  ACTIVITY_PROCESS WHERE REQ_ID = " + Convert.ToInt32(_pIN.reqid);
                if (_clib.ExecuteTSQL(deleteRec) == true)
                {
                    string deletechildRec = "DELETE FROM  ACTIVITY_PROCESS WHERE PARENT_ID = " + Convert.ToInt32(_pIN.reqid);
                    if (_clib.ExecuteTSQL(deletechildRec) == true)
                    {

                        SuccessFlag = "T";
                        _Return = _cc.Message("s", "Record Deleted Successfully");
                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = _cc.Message("e", "500~ Error In Deleting Record.");
                    }
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "500~ Error In Deleting Record.");
                }
                if (SuccessFlag == "T")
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
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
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
        [Route("NewchildRequest")]
        public async Task<IActionResult> NewchildRequest()
        {
            string _Return = "", saveflag = "";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            _clib = new Clib(_dal.GetConnectionString(_tokan));
            string nrID, ID = "";
            string activityidno, activityid0, preactivity, duration, duration1, Regdt, P1compdt, P2compdt, P1Add, P2Add, Pvalue, days;
            string folderNameImg, RentfolderNameImg = "";
            string fileNamefile, RentfileNamefile = "";
            int _id;
            string _expdt;
            string _fromdate = "", _todte = "";
            string _fdt = "", _tdt = "", fdt = "", tdt = "";

            try
            {
                // var formCollection = await Request.ReadFormAsync();
                //string _tokan = Convert.ToString(formCollection["tokan"]);
                //_clib = new Clib(_configuration.GetConnectionString(_tokan));
                string _parentid = Convert.ToString(formCollection["parentid"]);
                string _userid = Convert.ToString(formCollection["userid"]);


                string _fromdt = "";//Convert.ToString(_pml.mfgdate);
                if (_fromdt == "null" || _fromdt == "" || _fromdt == "undefined" || _fromdt == null)
                {
                    _fromdate = "null";
                }
                else
                {
                    _fromdt = "";//Convert.ToString(_pml.mfgdate);
                    var fdatestring = _fromdt;
                    var fdate = DateTime.Parse(new string(fdatestring.Take(24).ToArray()));
                    _fromdate = "'" + fdate.ToString("dd-MMM-yyyy") + "'";
                }


                string _todate = "";//Convert.ToString(_pml.mfgdate);
                if (_todate == "null" || _todate == "" || _todate == "undefined" || _todate == null)
                {
                    _todte = "null";
                }
                else
                {
                    _todate = "";//Convert.ToString(_pml.mfgdate);
                    var datestrings = _todate;
                    var datee = DateTime.Parse(new string(datestrings.Take(24).ToArray()));
                    _todte = "'" + datee.ToString("dd-MMM-yyyy") + "'";
                }



                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "6");
                oDbUtil.AddParameters("@LocationID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                oDbUtil.AddParameters("@StatusID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                oDbUtil.AddParameters("@RecordID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.DateTime, DBUtilDirection.In, 100, "01-JAN-2024");
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.DateTime, DBUtilDirection.In, 100, "01-JAN-2025");
                oDbUtil.AddParameters("@SEARCH", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                oDbUtil.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _parentid);
                oDbUtil.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");




                DataSet dswms = new DataSet();
                dswms = oDbUtil.Execute_StoreProc_DataSet("Rptech_Activity_Get", _dal.GetConnectionString(_tokan));
                if (dswms != null)
                {
                    if (dswms.Tables[2].Rows.Count > 0)
                    {
                        string _activityid = Convert.ToString(dswms.Tables[2].Rows[0]["ACTIVITY_ID"]);


                        DataClass oDbUtil1 = new DataClass();
                        oDbUtil1.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "6");
                        oDbUtil1.AddParameters("@LocationID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                        oDbUtil1.AddParameters("@StatusID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                        oDbUtil1.AddParameters("@RecordID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                        oDbUtil1.AddParameters("@FromDate", DBUtilDBType.DateTime, DBUtilDirection.In, 100, "01-JAN-2024");
                        oDbUtil1.AddParameters("@ToDate", DBUtilDBType.DateTime, DBUtilDirection.In, 100, "01-JAN-2025");
                        oDbUtil1.AddParameters("@SEARCH", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                        oDbUtil1.AddParameters("@ID", DBUtilDBType.Varchar, DBUtilDirection.In, 100, _activityid);
                        oDbUtil1.AddParameters("@ID2", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");
                        oDbUtil1.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 100, "");




                        DataSet ds = new DataSet();
                        ds = oDbUtil1.Execute_StoreProc_DataSet("Rptech_Activity_Get", _dal.GetConnectionString(_tokan));
                        if (ds != null)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {


                                string _reqdt = Convert.ToString(dswms.Tables[2].Rows[0]["REQ_DATE"]);
                                var datestring = _reqdt;
                                var dater = DateTime.Parse(new string(datestring.Take(24).ToArray()));
                                string _requestdt = dater.ToString("dd-MMM-yyyy");

                                activityid0 = Convert.ToString(ds.Tables[1].Rows[0]["ACTIVITY_ID"]);
                                duration = Convert.ToString(ds.Tables[1].Rows[0]["DURATION"]);
                                duration1 = Convert.ToString(ds.Tables[0].Rows[0]["DURATION"]);

                                Regdt = _requestdt;

                                string[] noofdayss = duration.Split(" ");
                                int daysToAdds = int.Parse(noofdayss[0]);
                                DateTime newDates = dater.AddDays(daysToAdds);
                                string newDateStrings = newDates.ToString("dd-MMM-yyyy");
                                P1compdt = newDateStrings;  // Assign value to P1 here



                                string[] noofdays1 = duration1.Split(" ");
                                int daysToAdd1 = int.Parse(noofdays1[0]);
                                DateTime p2Date = DateTime.ParseExact(P1compdt, "dd-MMM-yyyy", null);
                                DateTime newDate1 = p2Date.AddDays(daysToAdd1);
                                string newDateString1 = newDate1.ToString("dd-MMM-yyyy");
                                P2compdt = newDateString1;

                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {



                                    activityidno = Convert.ToString(ds.Tables[0].Rows[i]["ACTIVITY_ID"]);
                                    preactivity = Convert.ToString(ds.Tables[0].Rows[i]["PRECEEDING_ACTIVITY"]);
                                    duration = Convert.ToString(ds.Tables[0].Rows[i]["DURATION"]);



                                    string[] noofdays = duration.Split(" ");
                                    if (noofdays.Length > 0 && int.TryParse(noofdays[0], out int daysToAdd))
                                    {
                                        P1Add = P1compdt; // 28-Nov-2024
                                        P2Add = P2compdt; // 1-dec-2024

                                        if (preactivity == "P2")
                                        {


                                            DateTime pDate = DateTime.ParseExact(P2Add, "dd-MMM-yyyy", null);
                                            DateTime newDate = pDate.AddDays(daysToAdd);
                                            string newDateString = newDate.ToString("dd-MMM-yyyy");
                                            Pvalue = newDateString;  // Assign value to P2 here

                                        }
                                        else
                                        {

                                            DateTime p1Date = DateTime.ParseExact(P1Add, "dd-MMM-yyyy", null);
                                            DateTime newDatess = p1Date.AddDays(daysToAdd);
                                            string newDateStringss = newDatess.ToString("dd-MMM-yyyy");
                                            Pvalue = newDateStringss;  // Assign value to P2 here
                                        }


                                        DataSet ds3 = new DataSet();
                                        ds3 = _clib.ExecuteProcedures("SeqVal", "Request_ID_SEQ");//-----------------------------
                                        ID = Convert.ToString(ds3.Tables[0].Rows[0][0]);
                                        if (ds3 != null)
                                        {
                                            ID = Convert.ToString(ds3.Tables[0].Rows[0][0]);
                                        }
                                        else
                                        {
                                            ID = "";
                                        }

                                        if (ID != "")
                                        {

                                            string insertdata = "INSERT INTO ACTIVITY_PROCESS( REQ_ID, PARENT_ID, REQ_DATE,EXPECTED_DT,USER_ID, ACTIVITY_TYPEID, PLANT_CODE,SLOC_CODE,ACTIVITY_ID,STATUS_UPDATEUSER," +
                                            "CONTACT_PERSON, CONTACT_NO, GST_NO, MAIL_ID, SHORT_ADDRESS, FROM_DT, TO_DT, CREDIT_LIMIT, REMARK)VALUES("
                                    + Convert.ToInt32(ID) + "," +
                                    +Convert.ToInt32(_parentid) + "," +
                                     "'" + _requestdt + "'" + ", " +
                                      "'" + Pvalue + "'" + ", " +
                                    +Convert.ToInt32(_userid) + "," +
                                        +Convert.ToInt16(dswms.Tables[2].Rows[0]["ACTIVITY_TYPEID"]) + "," +
                                          "'" + Convert.ToString(dswms.Tables[2].Rows[0]["PLANT_CODE"]) + "'" + "," +
                                          "'" + Convert.ToString(dswms.Tables[2].Rows[0]["SLOC_CODE"]) + "'" + "," +
                                                +Convert.ToInt32(activityidno) + "," +
                                            +Convert.ToInt16(dswms.Tables[2].Rows[0]["STATUS_UPDATEUSER"]) + "," +
                                          //-----------------rent
                                          "'" + Convert.ToString(dswms.Tables[2].Rows[0]["CONTACT_PERSON"]) + "'" + "," +
                                                         "'" + Convert.ToString(dswms.Tables[2].Rows[0]["CONTACT_NO"]) + "'" + "," +
                                     "'" + Convert.ToString(dswms.Tables[2].Rows[0]["GST_NO"]) + "'" + "," +
                                     "'" + Convert.ToString(dswms.Tables[2].Rows[0]["MAIL_ID"]) + "'" + "," +
                                     "'" + Convert.ToString(dswms.Tables[2].Rows[0]["SHORT_ADDRESS"]) + "'" + "," +
                                           _fromdate + ", " +
                                             _todte + ", " +
                                     "'" + Convert.ToString(dswms.Tables[2].Rows[0]["CREDIT_LIMIT"]) + "'" + "," +
                                 "'" + Convert.ToString(dswms.Tables[2].Rows[0]["REMARK"]) + "'" + ")";
                                            if (_clib.ExecuteSQL(insertdata) == true)
                                            {
                                                saveflag = "T";
                                                _Return = _cc.Message("s", "Record save successfully");


                                            }
                                            else
                                            {
                                                saveflag = "F";
                                                _Return = _cc.Message("e", "Error in Record Saving");
                                            }


                                        }
                                    }
                                    else
                                    {
                                        saveflag = "F";
                                        _Return = _cc.Message("e", "Sequence Not Found");
                                    }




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
                            _Return = _cc.Message("e", "Error in Record Saving");
                        }

                    }
                    else
                    {
                        saveflag = "F";
                        _Return = _cc.Message("e", "Error in Record Saving");
                    }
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

