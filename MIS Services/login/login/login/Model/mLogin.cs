using System;
namespace login.Model
{
	public class mLogin
	{
		public mLogin()
		{

		}
        public class mchecklogin
        {
            public string securitycode { get; set; }
            public string defaultpage { get; set; }
            public string registrationid { get; set; }
            public string imgpath { get; set; }
            public string dkimg { get; set; }
            public string regid { get; set; }
            public string companyname { get; set; }
            public string username { get; set; }
            public string companycode { get; set; }
            public string mainlogo { get; set; }
            public string companyid { get; set; }
            public string userlicence { get; set; }
            public string acyear { get; set; }
            public string fyear { get; set; }
            public string _continuelogin { get; set; }
            public string licencestaus { get; set; }
            public string useremail { get; set; }
            public string acdatefrom { get; set; }
            public string acdateto { get; set; }
            public string otpreq { get; set; }
            public string otpmobile { get; set; }
            public string userimage { get; set; }
            public string whitelabelname { get; set; }
            public string isadmin { get; set; }

            public string margintop { get; set; }
            public string marginright { get; set; }
            public string marginbottom { get; set; }
            public string marginleft { get; set; }
            public string width { get; set; }
            public string height { get; set; }
            public string logopath { get; set; }

            public string wlheight { get; set; }
            public string wlwidth { get; set; }
            public string wlmarginleft { get; set; }
            public string wlmargintop { get; set; }

            public string token { get; set; }
            



        }

        public class mMenu
        {
            public string menuid { get; set; }
            public string parentmenuid { get; set; }
            public string title { get; set; }
            public string description { get; set; }
            public string url { get; set; }
            public string iconimage { get; set; }
            public string menucode { get; set; }

            public string addrecord { get; set; }
            public string updrecord { get; set; }
            public string delrecord { get; set; }

            public string defaultcontrol { get; set; }
            public string defaultstatus { get; set; }
            public string imagepath { get; set; }

            public string project { get; set; }

            public List<mChildMenu> ChildMenu { get; set; }

        }
        public class mChildMenu
        {
            public string menuid { get; set; }
            public string parentmenuid { get; set; }
            public string title { get; set; }
            public string description { get; set; }
            public string url { get; set; }
            public string iconimage { get; set; }
            public string menucode { get; set; }

            public string addrecord { get; set; }
            public string updrecord { get; set; }
            public string delrecord { get; set; }

            public string defaultcontrol { get; set; }
            public string defaultstatus { get; set; }
            public string imagepath { get; set; }

            public string project { get; set; }
        }



        public class mAuthLogin
        {
            public string continuelogin { get; set; }
            public string licenceno { get; set; }
            public string token { get; set; }
         
        }
        public class mGetUserProfile
        {
            public string securitycode { get; set; }
            public string defaultpage { get; set; }
            public string registrationid { get; set; }
            public string imgpath { get; set; }
            public string dkimg { get; set; }
            public string regid { get; set; }
            public string companyname { get; set; }
            public string username { get; set; }
            public string companycode { get; set; }
            public string mainlogo { get; set; }
            public string companyid { get; set; }
            public string userlicence { get; set; }
            public string licencestaus { get; set; }
            public string acyear { get; set; }
            public string fyear { get; set; }
            public string useremail { get; set; }
            public string acdatefrom { get; set; }
            public string acdateto { get; set; }
            public string otpreq { get; set; }
            public string otpmobile { get; set; }
            public string userimage { get; set; }
            public string whitelabelname { get; set; }
            public string isadmin { get; set; }
            public string margintop { get; set; }
            public string marginright { get; set; }
            public string marginbottom { get; set; }
            public string marginleft { get; set; }
            public string width { get; set; }
            public string height { get; set; }
            public string logopath { get; set; }
            public string wlheight { get; set; }
            public string wlwidth { get; set; }
            public string wlmarginleft { get; set; }
            public string wlmargintop { get; set; }

        }
    }
}

