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
using reportengine.DataAccessLayer;
using reportengine.BusinessLayer.Interface;

namespace reportengine.BusinessLayer
{
    public class DashboardBAL : iDashboard
    {
        DashboardDAL objDal = null;
        public DashboardBAL()
        {
            this.objDal = new DashboardDAL();
        }
        public List<object> GetDashboardButton(pDashboard _pdb)
        {           
            string getdate = "";
            string _query = "";
            String saveflag = "F", _Return = "F";

            List<object> objDashbordblock = new List<object>();
            List<object> objChartBlock = new List<object>();

            List<object> returnblock = new List<object>();

            DataSet dsButton = objDal.dlGetDashboardButton(_pdb);

            string _fdt = Convert.ToString(_pdb.fromdt);
            var datestring = _fdt;
            var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
            string fdt = date.ToString("dd-MMM-yyyy");

            string _tdt = Convert.ToString(_pdb.todt);
            var datestring2 = _tdt;
            var date2 = DateTime.Parse(new string(datestring2.Take(24).ToArray()));
            string tdt = date2.ToString("dd-MMM-yyyy");
            string _cursortype = "none";

            if (dsButton!=null)
            {
                switch (_pdb.querytype)
                {
                    case "1":
                        for (int i = 0; i < dsButton.Tables[0].Rows.Count; i++)
                        {

                            if(Convert.ToString(dsButton.Tables[0].Rows[i]["DATA_2"])==null || Convert.ToString(dsButton.Tables[0].Rows[i]["DATA_2"])=="")
                                {
                                getdate = " ";
                            }
                            else {
                                DataSet dsButtonData = objDal.dlGetDashboardButtonData(_pdb.tokan, Convert.ToString(dsButton.Tables[0].Rows[i]["DATA_2"]),
                                    Convert.ToString(dsButton.Tables[0].Rows[i]["PQUERTTYPE"]),
                                    _pdb.locationid,
                                    _pdb.id, _pdb.id2, _pdb.id3, _pdb.id4, fdt, tdt);

                                if (dsButtonData != null && dsButtonData.Tables[0].Rows.Count > 0)
                                {
                                    getdate = Convert.ToString(dsButtonData.Tables[0].Rows[0][0]) == null ? " " : Convert.ToString(dsButtonData.Tables[0].Rows[0][0]);
                                }
                                else
                                {
                                    getdate = " ";
                                }
                            }
                            if (Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_APP"]) == "True")
                            {
                                _cursortype = "pointer";
                            }
                            else
                            {
                                _cursortype = "no-drop";
                            }

                            objDashbordblock.Add(new mDashboard()
                            {
                                blockid = Convert.ToString(dsButton.Tables[0].Rows[i]["D_BLOCK_ID"]),
                                blockname = Convert.ToString(dsButton.Tables[0].Rows[i]["BLOCK_NAME"]),
                                data1 = Convert.ToString(dsButton.Tables[0].Rows[i]["DATA_1"]),
                                data1color = Convert.ToString(dsButton.Tables[0].Rows[i]["DATA_1_COLOUR"]),
                                data1fontsize = Convert.ToString(dsButton.Tables[0].Rows[i]["DATA_1_FONTSIZE"]),
                                data2 = getdate,
                                data2color = Convert.ToString(dsButton.Tables[0].Rows[i]["DATA_2_COLOUR"]),
                                data2fontsize = Convert.ToString(dsButton.Tables[0].Rows[i]["DATA_2_FONTSIZE"]),
                                iconname = Convert.ToString(dsButton.Tables[0].Rows[i]["ICON_NAME"]),
                                iconcolor = Convert.ToString(dsButton.Tables[0].Rows[i]["ICON_COLOUR"]),
                                iconsize = Convert.ToString(dsButton.Tables[0].Rows[i]["ICON_SIZE"]),
                                imagepath = Convert.ToString(dsButton.Tables[0].Rows[i]["IMAGE_PATH"]),
                                eventapp = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_APP"]),
                                eventicon = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_ICON"]),
                                eventiconcolor = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_ICON_COLOUR"]),
                                eventiconsize = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_ICON_SIZE"]),
                                eventid = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_ID"]),                                
                                isactive = Convert.ToString(dsButton.Tables[0].Rows[i]["ISACTIVE"]),
                                param = Convert.ToString(dsButton.Tables[0].Rows[i]["PARAM"]),
                                pquerytype = Convert.ToString(dsButton.Tables[0].Rows[i]["PQUERTTYPE"]),
                                backgroundcolor = Convert.ToString(dsButton.Tables[0].Rows[i]["BACKGROUD_COLOR"]),
                                eventproc = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_PROC"]),
                                eventprocquery = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_PROC_QUERY"]),
                                eventprocparam = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_PROC_PARAM"]),
                                eventmenufield = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_MENUFIELD_ID"]),
                                ischard = Convert.ToString(dsButton.Tables[0].Rows[i]["IS_CHART"]),
                                isgrid = Convert.ToString(dsButton.Tables[0].Rows[i]["IS_GRID"]),
                                series = Convert.ToString(dsButton.Tables[0].Rows[i]["SERIES"]),
                                ddapp = Convert.ToString(dsButton.Tables[0].Rows[i]["DD_APP"]),
                                multiprocquery = Convert.ToString(dsButton.Tables[0].Rows[i]["MULTI_PROC_QUERY"]),
                                singleprocquery = Convert.ToString(dsButton.Tables[0].Rows[i]["SINGLE_PROC_QUERY"]),
                                ddmenufieldid = Convert.ToString(dsButton.Tables[0].Rows[i]["DD_MENUFIELD_ID"]),
                                cursortype = _cursortype,
                            });
                        }
                        break;

                    case "2":
                        for (int i = 0; i < dsButton.Tables[0].Rows.Count; i++)
                        {                     
                               
                            

                            objChartBlock.Add(new mChart()
                            {
                                chartid = Convert.ToString(dsButton.Tables[0].Rows[i]["D_CHART_ID"]),
                                chartname = Convert.ToString(dsButton.Tables[0].Rows[i]["CHART_NAME"]),
                                charttype= Convert.ToString(dsButton.Tables[0].Rows[i]["CHART_TYPE"]),
                                chrttitle = Convert.ToString(dsButton.Tables[0].Rows[i]["CHART_TITLE"]),
                                eventproc = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_PROC"]),
                                eventprocquery = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_PROC_QUERY"]),
                                eventprocparam = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_PROC_PARAM"]),
                                eventmenufield = Convert.ToString(dsButton.Tables[0].Rows[i]["EVENT_MENUFIELD_ID"]),
                                isactive = Convert.ToString(dsButton.Tables[0].Rows[i]["ISACTIVE"]),

                            });
                        }
                        break;
                }
                
            }
            else
            {
                switch (_pdb.querytype)
                {
                    case "1":
                        objDashbordblock = null;
                        break;
                    case "2":
                        objChartBlock = null;
                        break;
                }
            }
            //string test = JsonConvert.SerializeObject(dashboard);
            switch (_pdb.querytype)
            {
                case "1":
                    returnblock= objDashbordblock;
                    break;
                case "2":
                    returnblock= objChartBlock;
                    break;
            }
            return returnblock;


        }



        public List<object> GetDashboardChart(pDashboard _pdb)
        {

            List<object> dashboard = new List<object>();

            string _fdt = Convert.ToString(_pdb.fromdt);
            var datestring = _fdt;
            var date = DateTime.Parse(new string(datestring.Take(24).ToArray()));
            string fdt = date.ToString("dd-MMM-yyyy");

            string _tdt = Convert.ToString(_pdb.todt);
            var datestring2 = _tdt;
            var date2 = DateTime.Parse(new string(datestring2.Take(24).ToArray()));
            string tdt = date2.ToString("dd-MMM-yyyy");

            DataSet dsButtonData = objDal.dlGetDashboardButtonData(_pdb.tokan,_pdb.procname, _pdb.querytype, _pdb.locationid, _pdb.id, _pdb.id2, _pdb.id2, _pdb.id4,fdt, tdt);
            
            DataTable dt = dsButtonData.Tables[0];


            //string[] filteredRows = dt.AsEnumerable()
            //                 .Select(row => row.Field<string>("LOCATIONID"))
            //                 .Distinct().ToArray();

            //for (int i = 0; i < filteredRows.Length; i++)
            //{
            //    mDashboardChart detail = new mDashboardChart();
            //    detail.name = filteredRows[i];
            //    List<DataRow> dataRows = dt.AsEnumerable()
            //                                        .Where(myrow => myrow.Field<string>("LOCATIONID") == filteredRows[i])
            //                                        .ToList();
            //    List<List<object>> lstDetail = new List<List<object>>();
            //    foreach (DataRow dataRow in dataRows)
            //    {
            //        List<object> rawDetail = new List<object>();
            //        rawDetail.Add(Convert.ToString(dataRow["ACYEAR"]));
            //        rawDetail.Add(Convert.ToInt32(dataRow["DATACOUNT"]));
            //        lstDetail.Add(rawDetail);
            //    }
            //    detail.data = lstDetail;
            //    dashboard.Add(detail);

            //}


            string[] filteredRows = dt.AsEnumerable()
                             .Select(row => row.Field<string>("ID"))
                             .Distinct().ToArray();

            for (int i = 0; i < filteredRows.Length; i++)
            {
                mDashboardChart detail = new mDashboardChart();
                detail.name = filteredRows[i];
                List<DataRow> dataRows = dt.AsEnumerable()
                                                    .Where(myrow => myrow.Field<string>("ID") == filteredRows[i])
                                                    .ToList();
                List<List<object>> lstDetail = new List<List<object>>();
                foreach (DataRow dataRow in dataRows)
                {
                    List<object> rawDetail = new List<object>();
                    rawDetail.Add(Convert.ToString(dataRow["VALUE1"]));
                    rawDetail.Add(Convert.ToInt32(dataRow["VALUE2"]));
                    lstDetail.Add(rawDetail);
                }
                detail.data = lstDetail;
                dashboard.Add(detail);
            }

            //string test = JsonConvert.SerializeObject(dashboard);
            return dashboard;
        }



        
        


    }


}
