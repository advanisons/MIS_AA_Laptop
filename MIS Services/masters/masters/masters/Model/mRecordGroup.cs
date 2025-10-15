namespace masters.Model
{
    public class mRecordGroup
    {
        public string groupid { get; set; }
        public string groupname { get; set; }
        public string childid { get; set; }
        public string childname { get; set; }
        public string isactive { get; set; }
        public string otherremark { get; set; }
        public string series { get; set; }
        public string printrecord { get; set; }


    }
    public class mRecordGroupParent

    {
        public string groupid { get; set; }
        public string groupname { get; set; }
        public string isactive { get; set; }



    }
    public class mSubRecordGroup

    {
        public string addinsgrpid { get; set; }
        public string addinsname { get; set; }
        public string addinsgrprecid { get; set; }
        public string recordname { get; set; }
        public string active { get; set; }

        public string refer { get; set; }
      
        public string otherremark { get; set; }
        public string series { get; set; }
        public string printrecord { get; set; }


    }


}
