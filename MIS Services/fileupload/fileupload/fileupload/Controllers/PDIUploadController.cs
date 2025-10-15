using checkduplicate;
using clib;
using fileupload.Helper;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Transactions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace fileupload.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PDIUploadController : ControllerBase
    {

        [HttpPost("PDIUploadPDI"), DisableRequestSizeLimit]
        public async Task<IActionResult> PDIUploadPDI()
        {
            string SuccessFlag = "F";
            string imgid = "";
            string _UploadFileID = "";
            string fileImage = "";
            string _return = "F";
            string fileNamefile = "";
            string fileNametc = "";
            string fileNametc1 = "";
            string fileNametc2 = "";
            string fileNametc3 = "";
            string fileNametc4 = "";
            string fileNametc5 = "";
            string fileNametc6 = "";
            string folderNameImg = "";
            string folderNameTC = "";
            string folderNameTC1 = "";
            string folderNameTC2 = "";
            string folderNameTC3 = "";
            string folderNameTC4 = "";
            string folderNameTC5 = "";
            string folderNameTC6 = "";
            string _dcheckNewsCategory;
            string _videourl = "";
            string _isiconimg;
            string _isvideoshow = "0";
            string[] oldimgpath;
            string concpath = "";
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan)); 
            globalservices.CommanClass _cc = new CommanClass();
            // Clib CLIB, _clib;

            try
            {
              
               // _clib = new Clib(_configuration.GetConnectionString(_tokan));
                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname = Convert.ToString(formCollection["fieldname"]);
                string _fieldvalue = Convert.ToString(formCollection["fieldvalue"]);


                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _path = Convert.ToString(formCollection["path"]);
                string _pushtype = Convert.ToString(formCollection["pushtype"]);

                if (_pushtype == "S")
                {
                    var fileImg = formCollection.Files["fileImage"];
                    var files = formCollection.Files;



                    //if (_fieldvalue == "Resources/Images/headerimages/noimageicon.png")
                    //{
                    //    concpath = _basepathfull + "/" + _path;
                    //    SuccessFlag = "T";
                    //}
                    //else
                    //{
                    //    if (_fieldvalue.Length > 0 && _fieldvalue != null)
                    //    {
                    //        oldimgpath = _fieldvalue.Split("/");
                    //        for (int i = 0; i < oldimgpath.Length - 1; i++)
                    //        {
                    //            if (i == 0)
                    //            {
                    //                concpath = oldimgpath[i];
                    //            }
                    //            else
                    //            {
                    //                concpath = concpath + "/" + oldimgpath[i];
                    //            }

                    //        }

                    //        SuccessFlag = "T";


                    //    }
                    //    else
                    //    {
                    //        SuccessFlag = "F";
                    //    }
                    //}
                    //if (SuccessFlag == "T")
                    //{

                        folderNameImg = Path.Combine("Resources/Images/do_images/5/PDI/");
                        var pathToSaveImg = Path.Combine(Directory.GetCurrentDirectory(), folderNameImg);
                        if (!Directory.Exists(pathToSaveImg))
                        {
                            Directory.CreateDirectory(pathToSaveImg);
                        }

                        var pdipath = "";
                        if (fileImg != null)
                        {
                            fileNamefile = ContentDispositionHeaderValue.Parse(fileImg.ContentDisposition).FileName.Trim('"');
                            pdipath = Path.Combine(folderNameImg, fileNamefile);
                            var dbPathfile = Path.Combine(pdipath);
                            using (var stream = new FileStream(pdipath, FileMode.Create))
                            {
                                fileImg.CopyTo(stream);

                            }
                        }
                        pdipath = pdipath.Replace("\\", "/");




                       // _clib = new Clib(_dal.GetConnectionString(_tokan));


                        List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                        for (int i = 0; i < whereValues.Count; i++)
                        {
                            string Insert = "UPDATE " + _tablename + " SET " +
                      _fieldname + " = '" + Convert.ToString(pdipath) + "'" +

                      " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                            if (_clib.ExecuteSQL(Insert) == true)
                            {
                                SuccessFlag = "T";
                                _return = _cc.Message("s", "Record Saved Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _return = _cc.Message("e", "Error In Record Saving.");
                            }

                        }
                   // }
                }

                else if (_pushtype == "R")
                {


                    List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                    for (int i = 0; i < whereValues.Count; i++)
                    {
                        string Insert = "UPDATE " + _tablename + " SET " +
                  _fieldname + " = null" +

                  " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                        if (_clib.ExecuteSQL(Insert) == true)
                        {
                            SuccessFlag = "T";
                            _return = _cc.Message("s", "Record Saved Successfully");
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("e", "Error In Record Saving.");
                        }

                    }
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

                _cc.Dispose();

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








        [HttpPost("PDIUpdateTC"), DisableRequestSizeLimit]
        public async Task<IActionResult> PDIUpdateTC()
        {
            string SuccessFlag = "F";
            string _return = "F";
            
            string fileNametc = "";
       
            string folderNameTC = "";
       
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            FileUploadCommanClass flucc = new FileUploadCommanClass();

            try
            {
               
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname1 = Convert.ToString(formCollection["fieldname1"]);
                string _fieldvalue1 = Convert.ToString(formCollection["fieldvalue1"]);
                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _path = Convert.ToString(formCollection["path"]);
                string _pushtype = Convert.ToString(formCollection["pushtype"]);

                if (_pushtype == "S")
                {

                    var tcImg = formCollection.Files["tcImage"];
                    var tcfiles = formCollection.Files;

                        folderNameTC = Path.Combine("Resources/Images/do_images/5/PDI/");
                        var pathToSaveImgtc = Path.Combine(Directory.GetCurrentDirectory(), folderNameTC);
                        if (!Directory.Exists(pathToSaveImgtc))
                        {
                            Directory.CreateDirectory(pathToSaveImgtc);
                        }

                        var tcpath = "";
                        if (tcImg != null)
                        {
                            fileNametc = ContentDispositionHeaderValue.Parse(tcImg.ContentDisposition).FileName.Trim('"');
                            tcpath = Path.Combine(folderNameTC, fileNametc);
                            var dbPathfile = Path.Combine(tcpath);
                            using (var stream = new FileStream(tcpath, FileMode.Create))
                            {
                                tcImg.CopyTo(stream);

                            }
                        }
                        tcpath = tcpath.Replace("\\", "/");




                        _clib = new Clib(_dal.GetConnectionString(_tokan));
                    List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                        for (int i = 0; i < whereValues.Count; i++)
                        {
                            string Insert = "UPDATE " + _tablename + " SET " +
                    _fieldname1 + " = '" + Convert.ToString(tcpath) + "' " +

                      " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                            if (_clib.ExecuteSQL(Insert) == true)
                            {
                                SuccessFlag = "T";
                                _return = _cc.Message("s", "Record Saved Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _return = _cc.Message("e", "Error In Record Saving.");
                            }

                        }

                }

                else if (_pushtype == "R")
                {

                    List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                    for (int i = 0; i < whereValues.Count; i++)
                    {
                        string Insert = "UPDATE " + _tablename + " SET " +
               _fieldname1 + " = null" +

                  " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                        if (_clib.ExecuteSQL(Insert) == true)
                        {
                            SuccessFlag = "T";
                            _return = _cc.Message("s", "Record Saved Successfully");
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("e", "Error In Record Saving.");
                        }

                    }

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
                
                _cc.Dispose();
              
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


        [HttpPost("PDIUpdateTC1"), DisableRequestSizeLimit]
        public async Task<IActionResult> PDIUpdateTC1()
        {
            string SuccessFlag = "F";

            string _return = "F";
            
            string fileNametc1 = "";
  
            string folderNameTC1 = "";
      
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
          
            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();



            try
            {
               
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname2 = Convert.ToString(formCollection["fieldname2"]);
                string _fieldvalue2 = Convert.ToString(formCollection["fieldvalue2"]);
                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _path = Convert.ToString(formCollection["path"]);


                string _pushtype = Convert.ToString(formCollection["pushtype"]);
                if (_pushtype == "S")
                {
                    var tcImg1 = formCollection.Files["tcImage1"];
                    var tcfiles1 = formCollection.Files;


                    //if (_fieldvalue2 == "Resources/Images/headerimages/noimageicon.png")
                    //{
                    //    concpath = _basepathfull + "/" + _path;
                    //    SuccessFlag = "T";
                    //}
                    //else
                    //{
                    //    if (_fieldvalue2.Length > 0 && _fieldvalue2 != null)
                    //    {
                    //        oldimgpath = _fieldvalue2.Split("/");
                    //        for (int i = 0; i < oldimgpath.Length - 1; i++)
                    //        {
                    //            if (i == 0)
                    //            {
                    //                concpath = oldimgpath[i];
                    //            }
                    //            else
                    //            {
                    //                concpath = concpath + "/" + oldimgpath[i];
                    //            }

                    //        }

                    //        SuccessFlag = "T";


                    //    }
                    //    else
                    //    {
                    //        SuccessFlag = "F";
                    //    }
                    //}
                    //if (SuccessFlag == "T")
                    //{




                        folderNameTC1 = Path.Combine("Resources/Images/do_images/5/PDI/");
                        var pathToSaveImgtc1 = Path.Combine(Directory.GetCurrentDirectory(), folderNameTC1);
                        if (!Directory.Exists(pathToSaveImgtc1))
                        {
                            Directory.CreateDirectory(pathToSaveImgtc1);
                        }

                        var tcpath1 = "";
                        if (tcImg1 != null)
                        {
                            fileNametc1 = ContentDispositionHeaderValue.Parse(tcImg1.ContentDisposition).FileName.Trim('"');
                            tcpath1 = Path.Combine(folderNameTC1, fileNametc1);
                            var dbPathfile = Path.Combine(tcpath1);
                            using (var stream = new FileStream(tcpath1, FileMode.Create))
                            {
                                tcImg1.CopyTo(stream);

                            }
                        }
                        tcpath1 = tcpath1.Replace("\\", "/");




                        _clib = new Clib(_dal.GetConnectionString(_tokan));

                        //        "'" + (fileImg != null ? Convert.ToString(imgpath) : "Resources/Images/headerimages/noimageicon.png") + "'" + "," +
                        List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                        for (int i = 0; i < whereValues.Count; i++)
                        {
                            string Insert = "UPDATE " + _tablename + " SET " +
                    _fieldname2 + " = '" + Convert.ToString(tcpath1) + "' " +

                      " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                            if (_clib.ExecuteSQL(Insert) == true)
                            {
                                SuccessFlag = "T";
                                _return = _cc.Message("s", "Record Saved Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _return = _cc.Message("e", "Error In Record Saving.");
                            }

                        }
                    }
               // }

                else if (_pushtype == "R")
                {


                    List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                    for (int i = 0; i < whereValues.Count; i++)
                    {
                        string Insert = "UPDATE " + _tablename + " SET " +
 _fieldname2 + " = null" +

                  " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                        if (_clib.ExecuteSQL(Insert) == true)
                        {
                            SuccessFlag = "T";
                            _return = _cc.Message("s", "Record Saved Successfully");
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("e", "Error In Record Saving.");
                        }

                    }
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
                _cd.Dispose();
                _cc.Dispose();
               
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


        [HttpPost("PDIUpdateTC2"), DisableRequestSizeLimit]
        public async Task<IActionResult> PDIUpdateTC2()
        {
            string SuccessFlag = "F";
         
            string _return = "F";
          
            string fileNametc1 = "";
         
         
            string folderNameTC1 = "";
            string folderNameTC2 = "";
          
            
            string[] oldimgpath;
            string concpath = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();


            try
            {
                //var formCollection = await Request.ReadFormAsync();
                //string _tokan = Convert.ToString(formCollection["tokan"]);
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname3 = Convert.ToString(formCollection["fieldname3"]);
                string _fieldvalue3 = Convert.ToString(formCollection["fieldvalue3"]);
                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _path = Convert.ToString(formCollection["path"]);
                string _pushtype = Convert.ToString(formCollection["pushtype"]);


                if (_pushtype == "S")
                {
                    var tcImg2 = formCollection.Files["tcImage2"];
                    var tcfiles = formCollection.Files;


                    //if (_fieldvalue3 == "Resources/Images/headerimages/noimageicon.png")
                    //{
                    //    concpath = _basepathfull + "/" + _path;
                    //    SuccessFlag = "T";
                    //}
                    //else
                    //{
                    //    if (_fieldvalue3.Length > 0 && _fieldvalue3 != null)
                    //    {
                    //        oldimgpath = _fieldvalue3.Split("/");
                    //        for (int i = 0; i < oldimgpath.Length - 1; i++)
                    //        {
                    //            if (i == 0)
                    //            {
                    //                concpath = oldimgpath[i];
                    //            }
                    //            else
                    //            {
                    //                concpath = concpath + "/" + oldimgpath[i];
                    //            }

                    //        }

                    //        SuccessFlag = "T";


                    //    }
                    //    else
                    //    {
                    //        SuccessFlag = "F";
                    //    }
                    //}
                    //if (SuccessFlag == "T")
                    //{




                        folderNameTC2 = Path.Combine("Resources/Images/do_images/5/PDI/");
                        var pathToSaveImgtc2 = Path.Combine(Directory.GetCurrentDirectory(), folderNameTC1);
                        if (!Directory.Exists(pathToSaveImgtc2))
                        {
                            Directory.CreateDirectory(pathToSaveImgtc2);
                        }

                        var tcpath2 = "";
                        if (tcImg2 != null)
                        {
                            fileNametc1 = ContentDispositionHeaderValue.Parse(tcImg2.ContentDisposition).FileName.Trim('"');
                            tcpath2 = Path.Combine(folderNameTC2, fileNametc1);
                            var dbPathfile = Path.Combine(tcpath2);
                            using (var stream = new FileStream(tcpath2, FileMode.Create))
                            {
                                tcImg2.CopyTo(stream);

                            }
                        }
                        tcpath2 = tcpath2.Replace("\\", "/");




                        _clib = new Clib(_dal.GetConnectionString(_tokan));

                        //        "'" + (fileImg != null ? Convert.ToString(imgpath) : "Resources/Images/headerimages/noimageicon.png") + "'" + "," +
                        List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                        for (int i = 0; i < whereValues.Count; i++)
                        {
                            string Insert = "UPDATE " + _tablename + " SET " +
                    _fieldname3 + " = '" + Convert.ToString(tcpath2) + "' " +

                      " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                            if (_clib.ExecuteSQL(Insert) == true)
                            {
                                SuccessFlag = "T";
                                _return = _cc.Message("s", "Record Saved Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _return = _cc.Message("e", "Error In Record Saving.");
                            }

                        }
                   // }
                }
                else if (_pushtype == "R")
                {

                    string _tcvalue = "'NULL'";
                    List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                    for (int i = 0; i < whereValues.Count; i++)
                    {
                        string Insert = "UPDATE " + _tablename + " SET " +
                _fieldname3 + " = null" +

                  " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                        if (_clib.ExecuteSQL(Insert) == true)
                        {
                            SuccessFlag = "T";
                            _return = _cc.Message("s", "Record Saved Successfully");
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("e", "Error In Record Saving.");
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                _return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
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

        [HttpPost("PDIUpdateTC3"), DisableRequestSizeLimit]
        public async Task<IActionResult> PDIUpdateTC3()
        {
            string SuccessFlag = "F";
          
            string _return = "F";
            
            string fileNametc = "";
            string fileNametc1 = "";
            string fileNametc2 = "";
            string fileNametc3 = "";
            string fileNametc4 = "";
            string fileNametc5 = "";
            string fileNametc6 = "";
            string folderNameImg = "";
            string folderNameTC = "";
            string folderNameTC1 = "";
            string folderNameTC2 = "";
            string folderNameTC3 = "";
            string folderNameTC4 = "";
            string folderNameTC5 = "";
            string folderNameTC6 = "";
            string _dcheckNewsCategory;
            string _videourl = "";
            string _isiconimg;
            string _isvideoshow = "0";
            string[] oldimgpath;
            string concpath = ""; Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();

            try
            {
                //var formCollection = await Request.ReadFormAsync();
                //string _tokan = Convert.ToString(formCollection["tokan"]);
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname4 = Convert.ToString(formCollection["fieldname4"]);
                string _fieldvalue4 = Convert.ToString(formCollection["fieldvalue4"]);
                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _path = Convert.ToString(formCollection["path"]);
                string _pushtype = Convert.ToString(formCollection["pushtype"]);

                if (_pushtype == "S")
                {
                    var tcImg3 = formCollection.Files["tcImage3"];
                    var tcfiles = formCollection.Files;


                    //if (_fieldvalue4 == "Resources/Images/headerimages/noimageicon.png")
                    //{
                    //    concpath = _basepathfull + "/" + _path;
                    //    SuccessFlag = "T";
                    //}
                    //else
                    //{
                    //    if (_fieldvalue4.Length > 0 && _fieldvalue4 != null)
                    //    {
                    //        oldimgpath = _fieldvalue4.Split("/");
                    //        for (int i = 0; i < oldimgpath.Length - 1; i++)
                    //        {
                    //            if (i == 0)
                    //            {
                    //                concpath = oldimgpath[i];
                    //            }
                    //            else
                    //            {
                    //                concpath = concpath + "/" + oldimgpath[i];
                    //            }

                    //        }

                    //        SuccessFlag = "T";


                    //    }
                    //    else
                    //    {
                    //        SuccessFlag = "F";
                    //    }
                    //}
                    //if (SuccessFlag == "T")
                    //{




                        folderNameTC3 = Path.Combine("Resources/Images/do_images/5/PDI/");
                        var pathToSaveImgtc3 = Path.Combine(Directory.GetCurrentDirectory(), folderNameTC3);
                        if (!Directory.Exists(pathToSaveImgtc3))
                        {
                            Directory.CreateDirectory(pathToSaveImgtc3);
                        }

                        var tcpath3 = "";
                        if (tcImg3 != null)
                        {
                            fileNametc = ContentDispositionHeaderValue.Parse(tcImg3.ContentDisposition).FileName.Trim('"');
                            tcpath3 = Path.Combine(folderNameTC3, fileNametc);
                            var dbPathfile = Path.Combine(tcpath3);
                            using (var stream = new FileStream(tcpath3, FileMode.Create))
                            {
                                tcImg3.CopyTo(stream);

                            }
                        }
                        tcpath3 = tcpath3.Replace("\\", "/");




                        _clib = new Clib(_dal.GetConnectionString(_tokan));

                        //        "'" + (fileImg != null ? Convert.ToString(imgpath) : "Resources/Images/headerimages/noimageicon.png") + "'" + "," +
                        List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                        for (int i = 0; i < whereValues.Count; i++)
                        {
                            string Insert = "UPDATE " + _tablename + " SET " +
                    _fieldname4 + " = '" + Convert.ToString(tcpath3) + "'" +

                      " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                            if (_clib.ExecuteSQL(Insert) == true)
                            {
                                SuccessFlag = "T";
                                _return = _cc.Message("s", "Record Saved Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _return = _cc.Message("e", "Error In Record Saving.");
                            }

                        }
                   // }
                }
                else if (_pushtype == "R")
                {


                    List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                    for (int i = 0; i < whereValues.Count; i++)
                    {
                        string Insert = "UPDATE " + _tablename + " SET " +
               _fieldname4 + " = null" +
                  " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                        if (_clib.ExecuteSQL(Insert) == true)
                        {
                            SuccessFlag = "T";
                            _return = _cc.Message("s", "Record Saved Successfully");
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("e", "Error In Record Saving.");
                        }

                    }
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
                _cd.Dispose();
                _cc.Dispose();
            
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

        [HttpPost("PDIUpdateTC4"), DisableRequestSizeLimit]
        public async Task<IActionResult> PDIUpdateTC4()
        {
            string SuccessFlag = "F";
            string imgid = "";
            string _UploadFileID = "";
            string fileImage = "";
            string _return = "F";
            string fileNamefile = "";
            string fileNametc = "";
            string fileNametc1 = "";
            string fileNametc2 = "";
            string fileNametc3 = "";
            string fileNametc4 = "";
            string fileNametc5 = "";
            string fileNametc6 = "";
            string folderNameImg = "";
            string folderNameTC = "";
            string folderNameTC1 = "";
            string folderNameTC2 = "";
            string folderNameTC3 = "";
            string folderNameTC4 = "";
            string folderNameTC5 = "";
            string folderNameTC6 = "";
            string _dcheckNewsCategory;
            string _videourl = "";
            string _isiconimg;
            string _isvideoshow = "0";
            string[] oldimgpath;
            string concpath = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();


            try
            {
                //var formCollection = await Request.ReadFormAsync();
                //string _tokan = Convert.ToString(formCollection["tokan"]);
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname5 = Convert.ToString(formCollection["fieldname5"]);
                string _fieldvalue5 = Convert.ToString(formCollection["fieldvalue5"]);
                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _path = Convert.ToString(formCollection["path"]);
                string _pushtype = Convert.ToString(formCollection["pushtype"]);


                if (_pushtype == "S")
                {
                    var tcImg4 = formCollection.Files["tcImage4"];
                    var tcfiles4 = formCollection.Files;


                    //if (_fieldvalue5 == "Resources/Images/headerimages/noimageicon.png")
                    //{
                    //    concpath = _basepathfull + "/" + _path;
                    //    SuccessFlag = "T";
                    //}
                    //else
                    //{
                    //    if (_fieldvalue5.Length > 0 && _fieldvalue5 != null)
                    //    {
                    //        oldimgpath = _fieldvalue5.Split("/");
                    //        for (int i = 0; i < oldimgpath.Length - 1; i++)
                    //        {
                    //            if (i == 0)
                    //            {
                    //                concpath = oldimgpath[i];
                    //            }
                    //            else
                    //            {
                    //                concpath = concpath + "/" + oldimgpath[i];
                    //            }

                    //        }

                    //        SuccessFlag = "T";


                    //    }
                    //    else
                    //    {
                    //        SuccessFlag = "F";
                    //    }
                    //}
                    //if (SuccessFlag == "T")
                    //{




                        folderNameTC4 = Path.Combine("Resources/Images/do_images/5/PDI/");
                        var pathToSaveImgtc4 = Path.Combine(Directory.GetCurrentDirectory(), folderNameTC4);
                        if (!Directory.Exists(pathToSaveImgtc4))
                        {
                            Directory.CreateDirectory(pathToSaveImgtc4);
                        }

                        var tcpath4 = "";
                        if (tcImg4 != null)
                        {
                            fileNametc4 = ContentDispositionHeaderValue.Parse(tcImg4.ContentDisposition).FileName.Trim('"');
                            tcpath4 = Path.Combine(folderNameTC4, fileNametc4);
                            var dbPathfile = Path.Combine(tcpath4);
                            using (var stream = new FileStream(tcpath4, FileMode.Create))
                            {
                                tcImg4.CopyTo(stream);

                            }
                        }
                        tcpath4 = tcpath4.Replace("\\", "/");




                        _clib = new Clib(_dal.GetConnectionString(_tokan));

                        //        "'" + (fileImg != null ? Convert.ToString(imgpath) : "Resources/Images/headerimages/noimageicon.png") + "'" + "," +
                        List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                        for (int i = 0; i < whereValues.Count; i++)
                        {
                            string Insert = "UPDATE " + _tablename + " SET " +
                    _fieldname5 + " = '" + Convert.ToString(tcpath4) + "'" +
                      " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                            if (_clib.ExecuteSQL(Insert) == true)
                            {
                                SuccessFlag = "T";
                                _return = _cc.Message("s", "Record Saved Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _return = _cc.Message("e", "Error In Record Saving.");
                            }

                        }
                   // }

                }
                else if (_pushtype == "R")
                {

                    string _tcvalue = "'NULL'";
                    List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                    for (int i = 0; i < whereValues.Count; i++)
                    {
                        string Insert = "UPDATE " + _tablename + " SET " +
                _fieldname5 + " = null" +

                  " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                        if (_clib.ExecuteSQL(Insert) == true)
                        {
                            SuccessFlag = "T";
                            _return = _cc.Message("s", "Record Saved Successfully");
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("e", "Error In Record Saving.");
                        }

                    }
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
                _cd.Dispose();
                _cc.Dispose();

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


        [HttpPost("PDIUpdateTC5"), DisableRequestSizeLimit]
        public async Task<IActionResult> PDIUpdateTC5()
        {
            string SuccessFlag = "F";
            string imgid = "";
            string _UploadFileID = "";
            string fileImage = "";
            string _return = "F";
            string fileNamefile = "";
            string fileNametc = "";
            string fileNametc1 = "";
            string fileNametc2 = "";
            string fileNametc3 = "";
            string fileNametc4 = "";
            string fileNametc5 = "";
            string fileNametc6 = "";
            string folderNameImg = "";
            string folderNameTC = "";
            string folderNameTC1 = "";
            string folderNameTC2 = "";
            string folderNameTC3 = "";
            string folderNameTC4 = "";
            string folderNameTC5 = "";
            string folderNameTC6 = "";
            string _dcheckNewsCategory;
            string _videourl = "";
            string _isiconimg;
            string _isvideoshow = "0";
            string[] oldimgpath;
            string concpath = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();

            try
            {
                //var formCollection = await Request.ReadFormAsync();
                //string _tokan = Convert.ToString(formCollection["tokan"]);
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname6 = Convert.ToString(formCollection["fieldname6"]);
                string _fieldvalue6 = Convert.ToString(formCollection["fieldvalue6"]);
                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _path = Convert.ToString(formCollection["path"]);
                string _pushtype = Convert.ToString(formCollection["pushtype"]);


                if (_pushtype == "S")
                {
                    var tcImg5 = formCollection.Files["tcImage5"];
                    var tcfiles = formCollection.Files;


                    //if (_fieldvalue6 == "Resources/Images/headerimages/noimageicon.png")
                    //{
                    //    concpath = _basepathfull + "/" + _path;
                    //    SuccessFlag = "T";
                    //}
                    //else
                    //{
                    //    if (_fieldvalue6.Length > 0 && _fieldvalue6 != null)
                    //    {
                    //        oldimgpath = _fieldvalue6.Split("/");
                    //        for (int i = 0; i < oldimgpath.Length - 1; i++)
                    //        {
                    //            if (i == 0)
                    //            {
                    //                concpath = oldimgpath[i];
                    //            }
                    //            else
                    //            {
                    //                concpath = concpath + "/" + oldimgpath[i];
                    //            }

                    //        }

                    //        SuccessFlag = "T";


                    //    }
                    //    else
                    //    {
                    //        SuccessFlag = "F";
                    //    }
                    //}
                    //if (SuccessFlag == "T")
                    //{




                        folderNameTC5 = Path.Combine("Resources/Images/do_images/5/PDI/");
                        var pathToSaveImgtc5 = Path.Combine(Directory.GetCurrentDirectory(), folderNameTC5);
                        if (!Directory.Exists(pathToSaveImgtc5))
                        {
                            Directory.CreateDirectory(pathToSaveImgtc5);
                        }

                        var tcpath5 = "";
                        if (tcImg5 != null)
                        {
                            fileNametc5 = ContentDispositionHeaderValue.Parse(tcImg5.ContentDisposition).FileName.Trim('"');
                            tcpath5 = Path.Combine(folderNameTC5, fileNametc5);
                            var dbPathfile = Path.Combine(tcpath5);
                            using (var stream = new FileStream(tcpath5, FileMode.Create))
                            {
                                tcImg5.CopyTo(stream);

                            }
                        }
                        tcpath5 = tcpath5.Replace("\\", "/");




                        _clib = new Clib(_dal.GetConnectionString(_tokan));

                        //        "'" + (fileImg != null ? Convert.ToString(imgpath) : "Resources/Images/headerimages/noimageicon.png") + "'" + "," +
                        List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                        for (int i = 0; i < whereValues.Count; i++)
                        {
                            string Insert = "UPDATE " + _tablename + " SET " +
                    _fieldname6 + " = '" + Convert.ToString(tcpath5) + "'" +

                      " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                            if (_clib.ExecuteSQL(Insert) == true)
                            {
                                SuccessFlag = "T";
                                _return = _cc.Message("s", "Record Saved Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _return = _cc.Message("e", "Error In Record Saving.");
                            }

                        }
                   // }
                }
                else if (_pushtype == "R")
                {


                    List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                    for (int i = 0; i < whereValues.Count; i++)
                    {
                        string Insert = "UPDATE " + _tablename + " SET " +
                 _fieldname6 + " = null" +
                  " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                        if (_clib.ExecuteSQL(Insert) == true)
                        {
                            SuccessFlag = "T";
                            _return = _cc.Message("s", "Record Saved Successfully");
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("e", "Error In Record Saving.");
                        }

                    }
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
                _cd.Dispose();
                _cc.Dispose();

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


        [HttpPost("PDIUpdateTC6"), DisableRequestSizeLimit]
        public async Task<IActionResult> PDIUpdateTC6()
        {
            string SuccessFlag = "F";
            string imgid = "";
            string _UploadFileID = "";
            string fileImage = "";
            string _return = "F";
            string fileNamefile = "";
            string fileNametc = "";
            string fileNametc1 = "";
            string fileNametc2 = "";
            string fileNametc3 = "";
            string fileNametc4 = "";
            string fileNametc5 = "";
            string fileNametc6 = "";
            string folderNameImg = "";
            string folderNameTC = "";
            string folderNameTC1 = "";
            string folderNameTC2 = "";
            string folderNameTC3 = "";
            string folderNameTC4 = "";
            string folderNameTC5 = "";
            string folderNameTC6 = "";
            string _dcheckNewsCategory;
            string _videourl = "";
            string _isiconimg;
            string _isvideoshow = "0";
            string[] oldimgpath;
            string concpath = "";
            Helper.Dal _dal = new Helper.Dal();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));

            checkduplicate.CheckDuplicate _cd = new CheckDuplicate(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();


            try
            {
                //var formCollection = await Request.ReadFormAsync();
                //string _tokan = Convert.ToString(formCollection["tokan"]);
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                string _tablename = Convert.ToString(formCollection["tablename"]);
                string _fieldname7 = Convert.ToString(formCollection["fieldname7"]);
                string _fieldvalue7 = Convert.ToString(formCollection["fieldvalue7"]);
                string _wherename = Convert.ToString(formCollection["wherename"]);
                string _wherevalue = Convert.ToString(formCollection["wherevalue"]);
                string _path = Convert.ToString(formCollection["path"]);
                string _pushtype = Convert.ToString(formCollection["pushtype"]);

                if (_pushtype == "S")
                {
                    var tcImg6 = formCollection.Files["tcImage6"];
                    var tcfiles = formCollection.Files;


                    //if (_fieldvalue7 == "Resources/Images/headerimages/noimageicon.png")
                    //{
                    //    concpath = _basepathfull + "/" + _path;
                    //    SuccessFlag = "T";
                    //}
                    //else
                    //{
                    //    if (_fieldvalue7.Length > 0 && _fieldvalue7 != null)
                    //    {
                    //        oldimgpath = _fieldvalue7.Split("/");
                    //        for (int i = 0; i < oldimgpath.Length - 1; i++)
                    //        {
                    //            if (i == 0)
                    //            {
                    //                concpath = oldimgpath[i];
                    //            }
                    //            else
                    //            {
                    //                concpath = concpath + "/" + oldimgpath[i];
                    //            }

                    //        }

                    //        SuccessFlag = "T";


                    //    }
                    //    else
                    //    {
                    //        SuccessFlag = "F";
                    //    }
                    //}
                    //if (SuccessFlag == "T")
                    //{




                        folderNameTC = Path.Combine("Resources/Images/do_images/5/PDI/");
                        var pathToSaveImgtc = Path.Combine(Directory.GetCurrentDirectory(), folderNameTC);
                        if (!Directory.Exists(pathToSaveImgtc))
                        {
                            Directory.CreateDirectory(pathToSaveImgtc);
                        }

                        var tcpath6 = "";
                        if (tcImg6 != null)
                        {
                            fileNametc = ContentDispositionHeaderValue.Parse(tcImg6.ContentDisposition).FileName.Trim('"');
                            tcpath6 = Path.Combine(folderNameTC, fileNametc);
                            var dbPathfile = Path.Combine(tcpath6);
                            using (var stream = new FileStream(tcpath6, FileMode.Create))
                            {
                                tcImg6.CopyTo(stream);

                            }
                        }
                        tcpath6 = tcpath6.Replace("\\", "/");




                        _clib = new Clib(_dal.GetConnectionString(_tokan));

                        //        "'" + (fileImg != null ? Convert.ToString(imgpath) : "Resources/Images/headerimages/noimageicon.png") + "'" + "," +
                        List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                        for (int i = 0; i < whereValues.Count; i++)
                        {
                            string Insert = "UPDATE " + _tablename + " SET " +
                    _fieldname7 + " = '" + Convert.ToString(tcpath6) + "' " +

                      " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                            if (_clib.ExecuteSQL(Insert) == true)
                            {
                                SuccessFlag = "T";
                                _return = _cc.Message("s", "Record Saved Successfully");
                            }
                            else
                            {
                                SuccessFlag = "F";
                                _return = _cc.Message("e", "Error In Record Saving.");
                            }

                        }
                   // }
                }
                else if (_pushtype == "R")
                {

                    string _tcvalue = "'NULL'";
                    List<long> whereValues = _wherevalue.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                    for (int i = 0; i < whereValues.Count; i++)
                    {
                        string Insert = "UPDATE " + _tablename + " SET " +
             _fieldname7 + " = null" +

                  " WHERE " + _wherename + " = " + Convert.ToInt64(whereValues[i]);


                        if (_clib.ExecuteSQL(Insert) == true)
                        {
                            SuccessFlag = "T";
                            _return = _cc.Message("s", "Record Saved Successfully");
                        }
                        else
                        {
                            SuccessFlag = "F";
                            _return = _cc.Message("e", "Error In Record Saving.");
                        }

                    }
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
                _cd.Dispose();
                _cc.Dispose();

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
