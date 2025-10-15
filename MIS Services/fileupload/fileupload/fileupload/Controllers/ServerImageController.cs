using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace fileupload.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServerImageController : Controller
    {


        [HttpPost("ServerImageUpdate"), DisableRequestSizeLimit]
        public async Task<IActionResult> UpdateImage()
        {
            string SuccessFlag = "F";
            string imgid = "";
            string _UploadFileID = "";
            string fileImage = "";
            string _return = "F";
            string fileNamefile = "";
            string folderNameImg = "";
            string _dcheckNewsCategory;
          
            string _isiconimg;
           
            string[] oldimgpath;
            string concpath = "";


            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);

            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            clib.Clib _clib1 = new Clib(_dal.GetConnectionString("serverConnection"));
            globalservices.CommanClass _cc = new CommanClass();
            fileupload.FileUploadCommanClass fucc = new FileUploadCommanClass();

            try
            {
              
                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname = Convert.ToString(formCollection["fieldname"]);
                string _fieldvalue = Convert.ToString(formCollection["fieldvalue"]);
                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _companyid = Convert.ToString(formCollection["companyid"]);

                var fileImg = formCollection.Files["fileImage"];
                var files = formCollection.Files;

                folderNameImg = Path.Combine("Resources/Images/userimages" + "/" + _companyid);
                var pathToSaveImgAadhar = Path.Combine(Directory.GetCurrentDirectory(), folderNameImg);
                if (!Directory.Exists(pathToSaveImgAadhar))
                {
                    Directory.CreateDirectory(pathToSaveImgAadhar);
                }
                var imgpathpic = "";
                if (fileImg != null)
                {
                    fileNamefile = ContentDispositionHeaderValue.Parse(fileImg.ContentDisposition).FileName.Trim('"');

                    imgpathpic = Path.Combine(folderNameImg, fileNamefile);
                    var dbPathfileaadhar = Path.Combine(folderNameImg, imgpathpic);
                    using (var stream = new FileStream(imgpathpic, FileMode.Create))
                    {
                        fileImg.CopyTo(stream);

                    }
                }
                imgpathpic = imgpathpic.Replace("\\", "/");

                // Database operations to update the image path in the database

                _clib1.Connect();
                _clib1.Begin();

                string Insert = " UPDATE " + _tablename + " SET " +
               _fieldname + "='" + Convert.ToString(imgpathpic) + "' WHERE " +
               _wherename + "=" + Convert.ToInt64(_wherevalue);

                if (_clib1.ExecuteTSQL(Insert) == true)
                {


                    _clib1.Commit();

                    // Perform additional operations like fetching data
                   
                    _clib.Connect();
                    _clib.Begin();
                   
                    DataClass oDbUtils = new DataClass();
                    DataSet dsr = new DataSet();
                    oDbUtils.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "5");
                    oDbUtils.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _companyid);
                    oDbUtils.AddParameters("@CompanyID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                    oDbUtils.AddParameters("@RegID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "");
                    dsr = oDbUtils.Execute_StoreProc_DataSet("GetRegister", _dal.GetConnectionString("serverConnection"));

                    if (dsr != null)
                    {
                      
                        string sr = fucc.GenerateServerRegView(dsr, _tokan);
                        _clib.Commit();
                        SuccessFlag = "T";
                        _return = _cc.Message("s", "Record Save Successfully");
                    }
                    else
                    {
                        SuccessFlag = "F";
                        _return = _cc.Message("e", "Error In Record Saving.");
                    }
                }
                else
                {
                    SuccessFlag = "F";
                    _return = _cc.Message("e", "Error In Record Saving.");
                }
                //}
            }
            catch (Exception ex)
            {
                _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
            }
            finally
            {
                _dal.Dispose();
                _clib1.DisposeResources();
                _clib.DisposeResources();
                
            }
            if (SuccessFlag == "T")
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

    }
}

