using clib;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;

namespace fileupload.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageUploadController : Controller
    {
        //[HttpPost("UpdateImage"), DisableRequestSizeLimit]
        //public async Task<IActionResult> UpdateImage()
        //{
        //    string SuccessFlag = "F";
            
        //    string _return = "F";
        //    string fileNamefile = "";
        //    string folderNameImg = "";
        //    string[] oldimgpath;
        //    string concpath = "";

        //    var formCollection = await Request.ReadFormAsync();
        //    string _tokan = Convert.ToString(formCollection["tokan"]);

        //    Helper.Dal _dal = new Helper.Dal();
        //    clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

        //    globalservices.CommanClass _cc = new CommanClass();

        //    try
        //    {

        //        string _tablename = Convert.ToString(formCollection["tablename"]);
        //        string _fieldname = Convert.ToString(formCollection["fieldname"]);
        //        string _fieldvalue = Convert.ToString(formCollection["fieldvalue"]);
        //        string _wherename = Convert.ToString(formCollection["wherename"]);
        //        string _wherevalue = Convert.ToString(formCollection["wherevalue"]);

        //        var fileImg = formCollection.Files["fileImage"];
        //        var files = formCollection.Files;

        //        if (_fieldvalue.Length > 0 && _fieldvalue != null)
        //        {
        //            oldimgpath = _fieldvalue.Split("/");
        //            for (int i = 0; i < oldimgpath.Length - 1; i++)
        //            {
        //                if (i == 0)
        //                {
        //                    concpath = oldimgpath[i];
        //                }
        //                else
        //                {
        //                    concpath = concpath + "/" + oldimgpath[i];
        //                }

        //            }

        //            SuccessFlag = "T";


        //        }
        //        else
        //        {
        //            SuccessFlag = "F";
        //        }
        //        if (SuccessFlag == "T")
        //        {

        //            folderNameImg = Path.Combine(concpath);
        //            var pathToSaveImg = Path.Combine(Directory.GetCurrentDirectory(), folderNameImg);
        //            if (!Directory.Exists(pathToSaveImg))
        //            {
        //                Directory.CreateDirectory(pathToSaveImg);
        //            }

        //            var imgpath = "";
        //            if (fileImg != null)
        //            {
        //                fileNamefile = ContentDispositionHeaderValue.Parse(fileImg.ContentDisposition).FileName.Trim('"');


        //                imgpath = Path.Combine(folderNameImg, fileNamefile);
        //                var dbPathfile = Path.Combine(folderNameImg, imgpath);
        //                using (var stream = new FileStream(imgpath, FileMode.Create))
        //                {
        //                    fileImg.CopyTo(stream);

        //                }
        //            }
        //            imgpath = imgpath.Replace("\\", "/");

        //            _clib = new Clib(_dal.GetConnectionString(_tokan));
        //            string Insert = " UPDATE " + _tablename + " SET " +
        //       _fieldname + "='" + Convert.ToString(imgpath) + "' WHERE " +
        //       _wherename + "=" + Convert.ToInt64(_wherevalue);
        //            if (_clib.ExecuteSQL(Insert) == true)
        //            {
        //                SuccessFlag = "T";
        //                _return = _cc.Message("s", "Record Save Successfully");
        //            }
        //            else
        //            {
        //                SuccessFlag = "F";
        //                _return = _cc.Message("e", "Error In Record Saving.");
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
        //    }
        //    finally
        //    {
        //        _dal.Dispose();
        //        _clib.DisposeResources();
        //        _clib.DisposeResources();

        //    }
        //    if (SuccessFlag == "T")
        //    {
        //        var response = new
        //        {
        //            Success = true,
        //            Responsedata = _return,
        //        };
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        var response = new
        //        {
        //            Success = false,
        //            Responsedata = _return,
        //        };
        //        return Ok(response);
        //    }
        //}


        [HttpPost("UpdateImage"), DisableRequestSizeLimit]
        public async Task<IActionResult> UpdateImage()
        {
            string SuccessFlag = "F";

            string _return = "F";
            string fileNamefile = "";
            string folderNameImg = "";
            string[] oldimgpath;
            string concpath = "";


            string fileinsdate = DateTime.Now.ToString("dd-MMM-yyyy");

            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);

            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            globalservices.CommanClass _cc = new CommanClass();
            FileUploadCommanClass flucc = new FileUploadCommanClass();
    

            try
            {

                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname = Convert.ToString(formCollection["fieldname"]);
                string _fieldvalue = Convert.ToString(formCollection["fieldvalue"]);
                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _path = Convert.ToString(formCollection["path"]) ;

                var fileImg = formCollection.Files["fileImage"];
                var files = formCollection.Files;



                folderNameImg = Path.Combine(_path);
                var pathToSaveImgAadhar = Path.Combine(Directory.GetCurrentDirectory(), folderNameImg);
                if (!Directory.Exists(pathToSaveImgAadhar))
                {
                    Directory.CreateDirectory(pathToSaveImgAadhar);
                }
                var imgpathpic = "";
                if (fileImg != null)
                {
                    fileNamefile = ContentDispositionHeaderValue.Parse(fileImg.ContentDisposition).FileName.Trim('"');
                    string ext = Path.GetExtension(fileNamefile);
                    fileNamefile = _wherevalue + "_" + fileinsdate + "_" + flucc.GenerateRandomCode() + ext;
                    imgpathpic = Path.Combine(folderNameImg, fileNamefile);
                    var dbPathfileaadhar = Path.Combine(folderNameImg, imgpathpic);
                    using (var stream = new FileStream(imgpathpic, FileMode.Create))
                    {
                        fileImg.CopyTo(stream);

                    }
                }

                //folderNameImg = Path.Combine(_path);
                //var pathToSaveImgAadhar = Path.Combine(Directory.GetCurrentDirectory(), folderNameImg);

                //if (!Directory.Exists(pathToSaveImgAadhar))
                //{
                //    Directory.CreateDirectory(pathToSaveImgAadhar);
                //}

                //string imgpathpic = "";

                //if (fileImg != null && fileImg.Length > 0)
                //{
                //    fileNamefile = ContentDispositionHeaderValue.Parse(fileImg.ContentDisposition).FileName?.Trim('"') ?? "default.jpg";
                //    string ext = Path.GetExtension(fileNamefile);
                //    fileNamefile = _wherevalue + "_" + fileinsdate+"_"+ flucc.GenerateRandomCode() + ext;

                //    imgpathpic = Path.Combine(pathToSaveImgAadhar, fileNamefile);

                //    using (var stream = new FileStream(imgpathpic, FileMode.Create))
                //    {
                //        fileImg.CopyTo(stream);
                //    }

                //    Console.WriteLine("File uploaded successfully: " + imgpathpic);
                //}
                //else
                //{
                //    Console.WriteLine("File is empty or null.");
                //}

                imgpathpic = imgpathpic.Replace("\\", "/");


             

                    _clib = new Clib(_dal.GetConnectionString(_tokan));
                    string Insert = " UPDATE " + _tablename + " SET " +
               _fieldname + "='" + Convert.ToString(imgpathpic) + "' WHERE " +
               _wherename + "=" + Convert.ToInt64(_wherevalue);
                    if (_clib.ExecuteSQL(Insert) == true)
                    {
                        SuccessFlag = "T";
                        _return = _cc.Message("s", "Record Save Successfully");
                    }
                    else
                    {
                        SuccessFlag = "F";
                        _return = _cc.Message("e", "Error In Record Saving.");
                    }
                

            }
            catch (Exception ex)
            {
                _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();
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
