using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace masters.Param
{
    public class pSubRecordGroup
    {
        public string tokan { get; set; }
     
        public string record_name { get; set; }
        public string groupid { get; set; }
        public string active { get; set; }
        public string otherremark { get; set; }

        public string series { get; set; }
        public string recid { get; set; }

    }
    public class pSubRecordGroupUpdate
    {
        public string tokan { get; set; }
       
        public string record_name { get; set; }
        public string groupid { get; set; }
        public string otherremark { get; set; }
      
        public string series { get; set; }
        public string recid { get; set; }

    }
}
