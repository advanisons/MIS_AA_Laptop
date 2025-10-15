namespace masters.Param
{

    public class pState
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string search { get; set; }
        public string id { get; set; }

    }
    public class pUserLocationRights
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string search { get; set; }
        public string id { get; set; }
        public string id2 { get; set; }
        public string isactive { get; set; }
    }
    public class pUserLocationRightsSave
    {
        public string tokan { get; set; }
        public string userlocid { get; set; }
        public string userid { get; set; }
        public string locationname { get; set; }
        public string locationid { get; set; }
        public string isactive { get; set; }
    }
    public class pLoation
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string search { get; set; }
        public string isactive { get; set; }
        public string id { get; set; }
    }

    public class pLocationType
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string search { get; set; }
        public string isactive { get; set; }
    }
    public class pTransaction
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string search { get; set; }
        public string isactive { get; set; }
        public string id { get; set; }
    }
}
