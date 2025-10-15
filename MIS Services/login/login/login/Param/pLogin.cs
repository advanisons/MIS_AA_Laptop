using System;
namespace login.Param
{
	public class pLogin
	{
		public pLogin()
		{
		}
        public class pCheckLogin
        {
            public string username { get; set; }
            public string password { get; set; }
        }
        public class pGetLoginCredentials
        {
            public string tokan { get; set; }
            public string querytype { get; set; }
            public string search { get; set; }
            public string userid { get; set; }

        }

        public class pGetUserProfile        {
            public string licenceno { get; set; }
        }
    }
}

