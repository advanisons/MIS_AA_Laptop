using reportengine.Model;
using reportengine.Param;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace reportengine.DataAccessLayer
{
    interface iDashboardDAL
    {
        
        DataSet dlGetDashboardButton(pDashboard _pdb);
        DataSet dlGetDashboardButtonData(string tokan, string _procname, string querytype, string locationid, string id, string id2, string id3, string id4, string fromdt, string todt);

        //DataSet dlGetQueryData(String query, String tokan);
        //DataTable GetDashboardChart(Param.DashBoard.pDashboard _pdb);


    }
}
