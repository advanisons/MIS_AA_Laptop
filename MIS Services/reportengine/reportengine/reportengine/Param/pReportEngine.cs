using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace reportengine.Param
{
   
    public class pReportEngine
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string id { get; set; }
        public string isactive { get; set; }
        public string module { get; set; }
        public string parentmenuid { get; set; } = "";

    }

    public class pReportEnginedtl
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string locationid { get; set; }
        public string statusid { get; set; }
        public string recordid { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string search { get; set; }
        public string procedurename { get; set; }
        public string param { get; set; }
        public string projectid { get; set; }
        public string id { get; set; }
        public string id2 { get; set; }
        public string recordtype { get; set; }
        public string acyear { get; set; }
    }


}
