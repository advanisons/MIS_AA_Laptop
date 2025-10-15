using System;
namespace masters.Param
{
    public class pEmployeeDetails
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string accid { get; set; }
        public string acctypeid { get; set; }
        public string search { get; set; }
        public string isactive { get; set; }
    }
    public class pEmpDtlbyuserid
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string locationid { get; set; }
        public string statusid { get; set; }
        public string recordid { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }

        public string id { get; set; }
        public string id2 { get; set; }
        public string search { get; set; }
        public string isactive { get; set; }
    }
}

