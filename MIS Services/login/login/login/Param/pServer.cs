using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel.Design;
using System.Text.RegularExpressions;

namespace login.Param
{
	
        public class pLicence
        {

            public string tokan { get; set; }
            public string securitycode { get; set; }
            public string registrationid { get; set; }
            public string license { get; set; }
            public string lastdate { get; set; }

            public string nxtdate { get; set; }

        }
        public class pregisterlist
        {
            public string querytype { get; set; }
            public string tokan { get; set; }
            public string regid { get; set; }
            public string companyid { get; set; }
            public string search { get; set; }

        }
        public class pservercompanylist
        {
            public string querytype { get; set; }
            public string tokan { get; set; }

            public string companyid { get; set; }
            public string search { get; set; }
    }

    public class pServerUserActiveInactive
    {
        
        public string tokan { get; set; }
        public string companyid { get; set; }
        public string fieldvalue { get; set; }
        public string regid { get; set; }
    }




}

