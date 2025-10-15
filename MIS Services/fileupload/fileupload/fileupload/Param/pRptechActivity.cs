using System;
namespace fileupload.Param
{
    public class pActvity
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string locationid { get; set; }
        public string statusid { get; set; }
        public string recordid { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string search { get; set; }
        public string id { get; set; }
        public string id2 { get; set; }
        public string isactive { get; set; }
    }

    public class pActvityStatus
    {
        public string tokan { get; set; }
        public string statusid { get; set; }
        public string reqid { get; set; }
        public string statususerid { get; set; }

    }

    public class pDeleteActivity
    {
        public string tokan { get; set; }
        public string reqid { get; set; }

    }
}

