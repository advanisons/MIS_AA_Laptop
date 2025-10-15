using checkduplicate;
using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Net;
using System.Reflection;
using System.Xml.Linq;

namespace barcodelabel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabelController : Controller
    {
        [HttpPost]
        [Route("GetLabelData")]
        public IActionResult GetBarcodePrint(Param.Label.pLabelData _pbar)
        {
            string SuccessFlag = "F";
            String _Return = "";
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            List<Model.Label.mLabelList> _objlabellist = new List<Model.Label.mLabelList>();
            List<Model.Label.mLabelData> _objlabeldata = new List<Model.Label.mLabelData>();
            try
            {
                DataClass oDbUtil = new DataClass();

                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pbar.querytype);
                oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pbar.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pbar.isactive);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pbar.id);

                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("Label_Get", _dal.GetConnectionString(_pbar.tokan));
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            switch (_pbar.querytype)
                            {
                                case "1":
                                    _objlabellist.Add(new Model.Label.mLabelList()
                                    {
                                        tid = Convert.ToString(ds.Tables[0].Rows[i]["BARCODE_TAMPLATE_ID"]),
                                        tname = Convert.ToString(ds.Tables[0].Rows[i]["TAMPLATE_NAME"]),

                                    });
                                    break;
                                case "2":
                                    _objlabeldata.Add(new Model.Label.mLabelData()
                                    {
                                        tid = Convert.ToString(ds.Tables[0].Rows[i]["BARCODE_TAMPLATE_ID"]),
                                        tname = Convert.ToString(ds.Tables[0].Rows[i]["TAMPLATE_NAME"]),
                                        labelcount = Convert.ToString(ds.Tables[0].Rows[i]["LABEL_COUNT"]),
                                        font_family = Convert.ToString(ds.Tables[0].Rows[i]["FONT_FAMILY"]),
                                        font_size1 = Convert.ToString(ds.Tables[0].Rows[i]["FONT_SIZE_1"]),
                                        font_weight1 = Convert.ToString(ds.Tables[0].Rows[i]["FONT_WEIGHT_1"]),
                                        font_size2 = Convert.ToString(ds.Tables[0].Rows[i]["FONT_SIZE_2"]),
                                        font_weight2 = Convert.ToString(ds.Tables[0].Rows[i]["FONT_WEIGHT_2"]),
                                        font_size3 = Convert.ToString(ds.Tables[0].Rows[i]["FONT_SIZE_3"]),
                                        font_weight3 = Convert.ToString(ds.Tables[0].Rows[i]["FONT_WEIGHT_3"]),
                                        line_height1 = Convert.ToString(ds.Tables[0].Rows[i]["LINE_HEIGHT_1"]),
                                        line_height2 = Convert.ToString(ds.Tables[0].Rows[i]["LINE_HEIGHT_2"]),
                                        line_height3 = Convert.ToString(ds.Tables[0].Rows[i]["LINE_HEIGHT_3"]),
                                        text_wrap = Convert.ToString(ds.Tables[0].Rows[i]["TEXT_WRAP"]),
                                        padding_top = Convert.ToString(ds.Tables[0].Rows[i]["PADDING_TOP"]),
                                        padding_bottom = Convert.ToString(ds.Tables[0].Rows[i]["PADDING_BOTTOM"]),
                                        padding_left = Convert.ToString(ds.Tables[0].Rows[i]["PADDING_LEFT"]),
                                        padding_right = Convert.ToString(ds.Tables[0].Rows[i]["PADDING_RIGHT"]),
                                        margin_left = Convert.ToString(ds.Tables[0].Rows[i]["MARGIN_LEFT"]),
                                        margin_right = Convert.ToString(ds.Tables[0].Rows[i]["MARGIN_RIGHT"]),
                                        margin_top = Convert.ToString(ds.Tables[0].Rows[i]["MARGIN_TOP"]),
                                        margin_bottom = Convert.ToString(ds.Tables[0].Rows[i]["MARGIN_BOTTOM"]),
                                        label_width_value = Convert.ToString(ds.Tables[0].Rows[i]["LABEL_HEIGHT_VALUE"]),
                                        label_height_value = Convert.ToString(ds.Tables[0].Rows[i]["LABEL_WIDTH_VALUE"]),
                                        page_height_value = Convert.ToString(ds.Tables[0].Rows[i]["PAGE_HEIGHT_VALUE"]),
                                        page_width_value = Convert.ToString(ds.Tables[0].Rows[i]["PAGE_WIDTH_VALUE"]),
                                        showicon = Convert.ToString(ds.Tables[0].Rows[i]["SHOW_IMG"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["ISACTIVE"]),

                                    });
                                    break;

                            }
                        }
                        SuccessFlag = "T";
                    }
                    else
                    {
                        SuccessFlag = "F";
                        _Return = "e~404~o-c-1~Record Not Found";
                    }
                }
                else
                {
                    SuccessFlag = "F";
                    _Return = "e~404~o-c-1~Record Not Found";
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
                switch (_pbar.querytype)
                {

                    case "1":
                        response = new
                        {
                            Success = true,
                            Responsedata = _objlabellist,
                        };
                        break;
                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = _objlabeldata,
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
