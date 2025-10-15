using System;
namespace fileupload.Model
{
    public class mGetActivity
    {
        public string reqid { get; set; }
        public string parentid { get; set; }
        public string task { get; set; }
        public string reqdate { get; set; }
        public string username { get; set; }
        public string activityid { get; set; }
        public string plantcode { get; set; }
        public string sloccode { get; set; }
        public string statusid { get; set; }
        public string statusupdatedt { get; set; }
        public string statusupdateuser { get; set; }
        public string remark { get; set; }
        public string isactive { get; set; }
        public string activitytype { get; set; }
        public string isrentattached { get; set; }
        public string isgstnoacttached { get; set; }
        public string preactivity { get; set; }
        public string duration { get; set; }
        public string slocplantid { get; set; }
        public string updateusername { get; set; }
        public string status { get; set; }
        public string regdt { get; set; }
        public string expdt { get; set; }
        public string gstcertipath { get; set; }
        public string rentagpath { get; set; }
        public string gstno { get; set; }
        public List<mGetActivity> children { get; set; }
    }


    public class mgetActivitydd
    {
        public string activityid { get; set; }
        public string pactivity { get; set; }
        public string task { get; set; }
        public string duration { get; set; }
        public string slocplantid { get; set; }
        public string isactive { get; set; }

    }
}

