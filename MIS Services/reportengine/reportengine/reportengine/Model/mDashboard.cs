using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace reportengine.Model
{
    public class mDashboard
    {
        public string blockid { get; set; }
        public string blockname { get; set; }
        public string data1 { get; set; }
        public string data1color { get; set; }
        public string data1fontsize { get; set; }
        public string data2 { get; set; }
        public string data2color { get; set; }
        public string data2fontsize { get; set; }
        public string iconname { get; set; }
        public string iconcolor { get; set; }
        public string iconsize { get; set; }
        public string imagepath { get; set; }

        public string pquerytype { get; set; }
        public string param { get; set; }
        public string backgroundcolor { get; set; }
        public string eventapp { get; set; }
        public string eventicon { get; set; }
        public string eventiconcolor { get; set; }
        public string eventiconsize { get; set; }
        public string eventid { get; set; }

        public string eventproc { get; set; }
        public string eventprocquery { get; set; }
        public string eventprocparam { get; set; }
        public string eventmenufield { get; set; }
        public string ischard { get; set; }
        public string isgrid { get; set; }

        public string isactive { get; set; }
      
        public string cursortype { get; set; }
        public string series { get; set; }
        public string ddapp { get; set; }
        public string multiprocquery { get; set; }
        public string singleprocquery { get; set; }
        public string ddmenufieldid { get; set; }






    }

    public class mChart
    {
        public string chartid { get; set; }
        public string chartname { get; set; }
        public string charttype { get; set; }
        public string chrttitle { get; set; }
        public string eventproc { get; set; }
        public string eventprocquery { get; set; }
        public string eventprocparam { get; set; }
        public string eventmenufield { get; set; }
        public string isactive { get; set; }

    }

}
