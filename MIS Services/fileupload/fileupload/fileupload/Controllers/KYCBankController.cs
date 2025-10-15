using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using clib;
using dataclass;
using fileupload.Helper;
using fileupload.Param;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace fileupload.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KYCBankController : Controller
    {


        [HttpPost]
        [Route("AadharImgUpdate")]
        public async Task<IActionResult> AadharImgUpdate()
        {
            string _Return = "F";
            string _UploadFileID = "";
            string fileImage = "";
            string fileNamefile = "";
            string folderNameImg = "";
            string SuccessFlag = "F";
            string _companyid = "1";//-----------------------------------
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);

            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            FileUploadCommanClass flucc = new FileUploadCommanClass();

            try
            {
              
                string _accid = Convert.ToString(formCollection["accid"]);
               
               


                //-----------Aadhar Image upload
                var fileImgAadhar = formCollection.Files["fileImageAadhar"];
                var filesAadhar = formCollection.Files;

                folderNameImg = Path.Combine("Resources/Images/kyc/aadhar" + "/" + _companyid);
                var pathToSaveImgAadhar = Path.Combine(Directory.GetCurrentDirectory(), folderNameImg);
                if (!Directory.Exists(pathToSaveImgAadhar))
                {
                    Directory.CreateDirectory(pathToSaveImgAadhar);
                }
                var imgpathaadhar = "";
                if (fileImgAadhar != null)
                {
                    fileNamefile = ContentDispositionHeaderValue.Parse(fileImgAadhar.ContentDisposition).FileName.Trim('"');
                    string ext = Path.GetExtension(fileNamefile);
                    fileNamefile = _accid + "_" + flucc.GenerateRandomCode() + ext;
                    imgpathaadhar = Path.Combine(folderNameImg, fileNamefile);
                    var dbPathfileaadhar = Path.Combine(folderNameImg, imgpathaadhar);
                    using (var stream = new FileStream(imgpathaadhar, FileMode.Create))
                    {
                        fileImgAadhar.CopyTo(stream);

                    }
                }
                imgpathaadhar = imgpathaadhar.Replace("\\", "/");

             

                _clib.Connect();
                _clib.Begin();
                string Updatekyc = " UPDATE ACC_OTH_DTL SET " +
                 " AADHAR_IMG=" + "'" + (fileImgAadhar != null ? Convert.ToString(imgpathaadhar) : "Resources/Images/default/noimageicon.png") + "'" + 
                  " WHERE ACC_ID=" + Convert.ToInt32(_accid);
                if (_clib.ExecuteTSQL(Updatekyc) == true)
                {
                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "Addhar Update Successfully");
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "Error In Aadhar Updation.");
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
                SuccessFlag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                //_clib.RollBack();
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();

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
        [Route("PanImgUpdate")]
        public async Task<IActionResult> PanImgUpdate()
        {
            string _Return = "F";
            string _UploadFileID = "";
            string fileImage = "";
            string fileNamefile = "";
            string folderNameImg = "";
            string SuccessFlag = "F";
            string _companyid = "1";//-----------------------------------
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);

            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
            globalservices.CommanClass _cc = new CommanClass();
            FileUploadCommanClass flucc = new FileUploadCommanClass();
            try
            {

                string _accid = Convert.ToString(formCollection["accid"]);
            
               



                //----------Pan Img Upload
                var fileImgPan = formCollection.Files["fileImagePan"];
                var filesPan = formCollection.Files;

                folderNameImg = Path.Combine("Resources/Images/kyc/pan" + "/" + _companyid);
                var pathToSaveImgpan = Path.Combine(Directory.GetCurrentDirectory(), folderNameImg);
                if (!Directory.Exists(pathToSaveImgpan))
                {
                    Directory.CreateDirectory(pathToSaveImgpan);
                }
                var imgpathpan = "";
                if (fileImgPan != null)
                {
                    fileNamefile = ContentDispositionHeaderValue.Parse(fileImgPan.ContentDisposition).FileName.Trim('"');
                    string ext = Path.GetExtension(fileNamefile);
                    fileNamefile = _accid + "_" + flucc.GenerateRandomCode() + ext;


                    imgpathpan = Path.Combine(folderNameImg, fileNamefile);
                    var dbPathfilepan = Path.Combine(folderNameImg, imgpathpan);
                    using (var stream = new FileStream(imgpathpan, FileMode.Create))
                    {
                        fileImgPan.CopyTo(stream);

                    }
                }
                imgpathpan = imgpathpan.Replace("\\", "/");

                _clib.Connect();
                _clib.Begin();
                string Updatekyc = " UPDATE ACC_OTH_DTL SET " +
                  " PAN_IMG=" + "'" + (fileImgPan != null ? Convert.ToString(imgpathpan) : "Resources/Images/default/noimageicon.png") + "'" +
                  " WHERE ACC_ID=" + Convert.ToInt32(_accid);
                if (_clib.ExecuteTSQL(Updatekyc) == true)
                {
                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "PAN Update Successfully");
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "Error In PAN Updation.");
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
                SuccessFlag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                //_clib.RollBack();
            }
            finally
            {
                _dal.Dispose();
                _clib.DisposeResources();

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
        [Route("Aadharupdate")]
        public async Task<IActionResult> Aadharupdate()
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            _clib = new Clib(_dal.GetConnectionString(_tokan));
            try
            {
               
                string _accid = Convert.ToString(formCollection["accid"]);
                string _aadharno = Convert.ToString(formCollection["aadharno"]);

                _clib.Connect();
                _clib.Begin();
                string Updatekyc = " UPDATE ACC_OTH_DTL SET " +
                 " AADHARCARD_NO=" + "'" + Convert.ToString(_aadharno) + "'" +
                  " WHERE ACC_ID=" + Convert.ToInt32(_accid);
                if (_clib.ExecuteTSQL(Updatekyc) == true)
                {
                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "Aadhar No. Update Successfully");
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "Error In Aadhar Updation.");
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
                SuccessFlag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                //_clib.RollBack();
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
        [Route("PanNoupdate")]
        public async Task<IActionResult> PanNoupdate()
        {
            string _Return = "F";
            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();
            var formCollection = await Request.ReadFormAsync();
            string _tokan = Convert.ToString(formCollection["tokan"]);
            _clib = new Clib(_dal.GetConnectionString(_tokan));
            try
            {
              
                string _accid = Convert.ToString(formCollection["accid"]);
                string _pan = Convert.ToString(formCollection["pan"]);
                _clib.Connect();
                _clib.Begin();
                string Updatekyc = " UPDATE ACC_OTH_DTL SET " +
                 " PAN=" + "'" + Convert.ToString(_pan) + "'" +
                  " WHERE ACC_ID=" + Convert.ToInt32(_accid);
                if (_clib.ExecuteTSQL(Updatekyc) == true)
                {
                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "Pan No. Update Successfully");
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "Error In PAN Updation.");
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
                SuccessFlag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                //_clib.RollBack();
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
        [Route("BankDetailUpdate")]
        public IActionResult BankDetailUpdate(pKYCBank.pBankDetail _pbk)
                {
            string _Return = "F";

            string SuccessFlag = "F";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib;
            globalservices.CommanClass _cc = new CommanClass();
            _clib = new Clib(_dal.GetConnectionString(_pbk.tokan));
            try
            {

               
                _clib.Connect();
                _clib.Begin();
                string Update = " UPDATE ACC_OTH_DTL SET " +
                 " BankIfscCode=" + "'" + Convert.ToString(_pbk.ifsccode) + "'" + "," +
                 " BANK_NAME=" + "'" + Convert.ToString(_pbk.bankname) + "'" + "," +
                 " BANK_BANCH=" + "'" + Convert.ToString(_pbk.branch) + "'" + "," +
                 " BANK_ACCOUNT_NAME=" + "'" + Convert.ToString(_pbk.bankacctname) + "'" + "," +
                 " BankAccNo=" + Convert.ToString(_pbk.accno) +
                 " WHERE ACC_ID=" + Convert.ToInt32(_pbk.accid);
                if (_clib.ExecuteTSQL(Update) == true)
                {
                    SuccessFlag = "T";
                    _Return = _cc.Message("s", "Bank Detail Update Successfully");
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = _cc.Message("e", "Error In Bank Detail Updation");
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
                SuccessFlag = "F";
                _Return = _cc.Message("ex", "Exception Occur:-" + ex.Message);
                //_clib.RollBack();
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


    }
}

