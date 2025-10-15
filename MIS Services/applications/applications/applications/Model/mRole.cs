using System;
namespace applications.Model
{
	
        public class mRole
        {
            public string isactive { get; set; }
            public string roleid { get; set; }
            public string rolename { get; set; }
            public string roledescription { get; set; }
        }

        public class mRoledtl
        {
            public string rolename { get; set; }
            public string roleid { get; set; }
            public string moduleid { get; set; }
            public string roledtlid { get; set; }
            public string addrecord { get; set; }
            public string updaterecord { get; set; }
            public string deleterecord { get; set; }
            public string others { get; set; }
            public string module { get; set; }
            public string cboselect { get; set; }
            public string menu { get; set; }
            public string menuid { get; set; }
        }

    public class mUsrrolerights
    {
        public string umid { get; set; }
        public string userid { get; set; }
        public string username { get; set; }
        public string title { get; set; }
        public string addrecord { get; set; }
        public string deleterecord { get; set; }
        public string updaterecord { get; set; }
        public string reoleid { get; set; }
        public string rolename { get; set; }

    }

}

