using System;
namespace applications.Model
{
	public class mMenu
    {
		

        public class mParentMenu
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

        public class mUserMenulistt
        {
            public string prmenuid { get; set; }
            public string desp { get; set; }
            public string url { get; set; }
            public string defstatus { get; set; }
            public string menucode { get; set; }
            public string project { get; set; }
            public string iconimg { get; set; }
            public string defcont { get; set; }
            public string imgpath { get; set; }
            public string menuid { get; set; }
            public string title { get; set; }

        }

   
        public class mUserMlists
        {
            public string umid { get; set; }
            public string userid { get; set; }
            public string menuid { get; set; }

            public string addrecord { get; set; }
            public string updaterecord { get; set; }

            public string deleterecord { get; set; }
            public string favourite { get; set; }

            public string username { get; set; }
            public string title { get; set; }
            public string menu { get; set; }
            //public string usermenuid { get; set; }

            public string module { get; set; }
            public string moduleid { get; set; }
            // public string isactive { get; set; }

        }

        public class mUsermenugrid
        {
            public string menufielid { get; set; }
            public string menuid { get; set; }
            public string columnname { get; set; }
            public string modelname { get; set; }
            public string displayname { get; set; }
            public string isactive { get; set; }
            public string colorder { get; set; }
            public string colwidth { get; set; }
            public string dispcol { get; set; }
            public string colalign { get; set; }
            public string col1 { get; set; }
            public string col2 { get; set; }
            public string col3 { get; set; }
            public string col4 { get; set; }

            public string id { get; set; }
            public string headerid { get; set; }
            public string displaytype { get; set; }

        }

        public class mUserMenuRightss
        {
            public string prmenuid { get; set; }
            public string desp { get; set; }
            public string url { get; set; }
            public string isactive { get; set; }
            public string terms { get; set; }
            public string menuorder { get; set; }
            public string defstatus { get; set; }
            public string menucode { get; set; }
            public string iscomreq { get; set; }
            public string project { get; set; }
            public string iconimg { get; set; }
            public string defcont { get; set; }
            public string imgpath { get; set; }
            public string menuid { get; set; }
            public string title { get; set; }


        }
    }
}

