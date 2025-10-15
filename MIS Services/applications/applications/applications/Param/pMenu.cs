using System;
namespace applications.Param
{
	public class pMenu
    {
        public class pGetLoginCredentials
        {
            public string tokan { get; set; }
            public string querytype { get; set; }
            public string search { get; set; }
            public string userid { get; set; }

        }

        public class pUserMenulistt
        {

            public string tokan { get; set; }
            public string querytype { get; set; }
            public string search { get; set; }
            /*public string userid { get; set; }*/

            public string id { get; set; }
            public string isactive { get; set; }


        }

        public class deleterow
        {

            public string tokan { get; set; }
            public string umid { get; set; }

            public string menuid { get; set; }

        }
    }
}

