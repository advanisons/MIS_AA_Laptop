using System;
namespace applications.Model
{
    public class mUser
    {
        public string userid { get; set; }
        public string username { get; set; }
        public string isactive { get; set; }

    }
    public class mUsermap
    {
        public string userlocationid { get; set; }
        public string userid { get; set; }
        public string locationid { get; set; }
        public string username { get; set; }
        public string locationname { get; set; }
        public string IsActive { get; set; }
    }

    public class mUserdata
    {
        public string accid { get; set; }
        public string accname { get; set; }
        public string firstname { get; set; }
        public string middlename { get; set; }
        public string lastname { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string phone { get; set; }
        public string dob { get; set; }
        public string department { get; set; }
        public string designation { get; set; }
        public string acccode { get; set; }
        public string reporttoid { get; set; }
        public string reportto { get; set; }
        public string userimg { get; set; }

    }
}

