using System;
namespace login.Model
{
    
        public class mservercompanylist
        {
            public string querytype { get; set; }
            public string tokan { get; set; }
            public string companyname { get; set; }
            public string companyid { get; set; }
            public string companycode { get; set; }

            public string dbname { get; set; }
            public string dbuser { get; set; }
            public string dbpassword { get; set; }
            public string securitycode { get; set; }
            public string acyear { get; set; }

            public string fyear { get; set; }
            public string logopath { get; set; }
            public string mail_userid { get; set; }
            public string mail_password { get; set; }
            public string mail_port { get; set; }
            public string mail_host { get; set; }
            public string from_email { get; set; }

            public string project_type { get; set; }
            public string business_nature { get; set; }


            public string project { get; set; }
            public string businessnature { get; set; }
            public string schedule_app { get; set; }
            public string main_logo { get; set; }


        }
        public class mregisterlist
        {
            public string querytype { get; set; }
            public string tokan { get; set; }
            public string companyname { get; set; }
            public string companyid { get; set; }
            public string regID { get; set; }

            public string registrationid { get; set; }
            public string username { get; set; }
            public string userpassword { get; set; }
            public string securitycode { get; set; }
            public string useremailid { get; set; }

            public string isactive { get; set; }
            public string isloggedin { get; set; }
            public string userlicenseno { get; set; }
            public string registrationdate { get; set; }
            public string applicexpdate { get; set; }
            public string applictype { get; set; }
            public string lastexpdate { get; set; }
        }

        public class mregdtl
        {
            public string querytype { get; set; }
            public string tokan { get; set; }
            public string companyname { get; set; }
            public string companyid { get; set; }
            public string regID { get; set; }

            public string registrationid { get; set; }
            public string username { get; set; }
            public string userpassword { get; set; }
            public string securitycode { get; set; }
            public string useremailid { get; set; }

            public string isactive { get; set; }
            public string isloggedin { get; set; }
            public string userlicenseno { get; set; }
            public string registrationdate { get; set; }
            public string applicexpdate { get; set; }
            public string applictype { get; set; }
            public string lastexpdate { get; set; }
            public string userimg { get; set; }
        }
    public class mregisterdatalist
    {
        public string querytype { get; set; }
        public string tokan { get; set; }
        public string companyname { get; set; }
        public string companyid { get; set; }

        public string username { get; set; }
        public string useremailid { get; set; }

        public string isactive { get; set; }
        public string isloggedin { get; set; }
        public string userlicenseno { get; set; }
        public string registrationdate { get; set; }
        public string applicexpdate { get; set; }
        public string applictype { get; set; }
        public string lastexpdate { get; set; }
    }

}
