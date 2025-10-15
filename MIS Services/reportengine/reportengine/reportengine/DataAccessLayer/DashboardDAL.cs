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

namespace reportengine.DataAccessLayer
{
    public class DashboardDAL : Dal, iDashboardDAL
    {
        
        public DataSet dlGetDashboardButton(pDashboard _pd)
        {
            Helper.Dal _dal = new Helper.Dal();
            DataSet returnds = null;
            try
            {
              
                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pd.querytype);
                oDbUtil.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pd.search);
                oDbUtil.AddParameters("@Isactive", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _pd.isactive);
                DataSet dsDashboardbutton = new DataSet();
                dsDashboardbutton = oDbUtil.Execute_StoreProc_DataSet("DashBoard", _dal.GetConnectionString(_pd.tokan));
                //if (dsDashboardbutton?.Tables.Count > 0)
                //    dt = dsDashboardbutton.Tables[0];
                if(dsDashboardbutton!=null)
                {
                    returnds = dsDashboardbutton;
                }
                else
                {
                    returnds = null;
                }
            }
            catch (Exception ex)
            {
                returnds = null;
            }

            return returnds;
        }       

        public DataSet dlGetDashboardButtonData(string tokan, string _procname, string querytype,string locationid,string id, string id2, string id3, string id4,string fromdt, string todt)
        {
            Helper.Dal _dal = new Helper.Dal();
            DataSet returnds = null;
            try
            {
                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, querytype);
                oDbUtil.AddParameters("@Locationid", DBUtilDBType.Varchar, DBUtilDirection.In, 200, locationid);
                oDbUtil.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 20, id);
                oDbUtil.AddParameters("@Id2", DBUtilDBType.Varchar, DBUtilDirection.In, 20, id2);
                oDbUtil.AddParameters("@Id3", DBUtilDBType.Varchar, DBUtilDirection.In, 20, id3);
                oDbUtil.AddParameters("@Id4", DBUtilDBType.Varchar, DBUtilDirection.In, 20, id4);                
                oDbUtil.AddParameters("@FromDate", DBUtilDBType.DateTime, DBUtilDirection.In, 20, fromdt);
                oDbUtil.AddParameters("@ToDate", DBUtilDBType.DateTime, DBUtilDirection.In, 20, todt);
                DataSet dsDashboardbutton = new DataSet();
                dsDashboardbutton = oDbUtil.Execute_StoreProc_DataSet(_procname, _dal.GetConnectionString(tokan));               
                if (dsDashboardbutton != null)
                {
                    returnds = dsDashboardbutton;
                }
                else
                {
                    returnds = null;
                }
            }
            catch (Exception ex)
            {
                returnds = null;
            }

            return returnds;
        }

        //public DataSet dlGetQueryData(string query, string _tokan)
        //{
        //    Clib CLIB;
        //    CLIB = new Clib(GetConnectionString(_tokan));
        //    DataSet _dsgetdata = new DataSet();
        //    _dsgetdata = CLIB.Select(query);
        //    return _dsgetdata;
        //}

        //public DataTable GetDashboardChart(Param.DashBoard.pDashboard _pdb)
        //{
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        DataClass oDbUtil = new DataClass();
        //        DataSet dataSet = new DataSet();
        //        dataSet = oDbUtil.Execute_StoreProc_DataSet("Get_Population", GetConnectionString("HKI36"));
        //        if (dataSet?.Tables.Count > 0)
        //            dt = dataSet.Tables[0];
        //    }
        //    catch (Exception ex)
        //    {
        //        dt = null;
        //    }

        //    return dt;
        //}
    }

}
