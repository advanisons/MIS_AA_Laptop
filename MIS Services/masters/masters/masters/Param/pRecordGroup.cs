namespace masters.Param
{
    public class pRecordGroup
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string isactive { get; set; }
        public string id { get; set; }
        public string search { get; set; }
        public string search2 { get; set; }
    }
    public class pRecordSave
    {
        public string tokan { get; set; }
      //  public string querytype { get; set; }
        public string recordname { get; set; }
        public string AddInsGrpRecID { get; set; }
        public string groupid { get; set; }
        public string active { get; set; }
        public string otherremark { get; set; }
        public string series { get; set; }
     
    }


    public class pSubRecordUpadte
    {
        public string tokan { get; set; }
        //  public string querytype { get; set; }
        public string recordname { get; set; }
        public string AddInsGrpRecID { get; set; }
        public string groupid { get; set; }
        public string active { get; set; }
        public string otherremark { get; set; }
        public string series { get; set; }
        public string recid { get; set; }

    }
        
}
