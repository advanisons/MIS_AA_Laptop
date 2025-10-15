using System;
namespace applications.Param
{
	public class pDefaultSetting
    {
        public class pGetLoginCredentials
        {
            public string tokan { get; set; }
            public string querytype { get; set; }
            public string search { get; set; }
            public string userid { get; set; }

        }
        public class pMenuFieldParam
        {
            public string tokan { get; set; }
            public string querytype { get; set; }
            public string menuid { get; set; }
            public string userid { get; set; }

        }
        public class pServerMenuFieldParam
        {
            public string querytype { get; set; }
            public string menuid { get; set; }

        }
        public class pDefaultctl
        {
            public string tokan { get; set; }
            public string querytype { get; set; }
            public string search { get; set; }
            public string id { get; set; }
            public string isactive { get; set; }

        }


        public class pdefaultsetting
        {
            public string sofdata { get; set; }
            public string tokan { get; set; }
        }
        public class pmenusetting
        {
            public string sofdata { get; set; }
            public string tokan { get; set; }
        }

    }
}

