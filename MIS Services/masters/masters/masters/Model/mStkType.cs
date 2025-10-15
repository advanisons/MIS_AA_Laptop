using System;
namespace masters.Model
{
    public class mStkType
    {
        public string stktypeid { get; set; }
        public string stktype { get; set; }
        public string stktypeactive { get; set; }

    }
    public class mStkType2
    {
        public string stksubtypeid { get; set; }
        public string stktypeid { get; set; }
        public string stksubtype { get; set; }
        public string stksubtypeactive { get; set; }

    }
    public class mStkType3
    {
        public string stkremarkid { get; set; }
        public string stkremark { get; set; }
        public string stksubtypeid { get; set; }
        public string stkremarkactive { get; set; }
    }
}

