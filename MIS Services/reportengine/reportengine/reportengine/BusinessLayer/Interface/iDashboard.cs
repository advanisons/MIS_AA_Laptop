using reportengine.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using reportengine.Param;
namespace reportengine.BusinessLayer.Interface
{
    interface iDashboard 
    {
        
        List<object> GetDashboardButton(pDashboard _pdb);
        List<object> GetDashboardChart(pDashboard _pdb);


    }
}
