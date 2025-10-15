using System;
namespace masters.Param
{
    public class pUserModuleMappingSave
    {

        public string tokan { get; set; }
        public string userid { get; set; }
        public string menuid { get; set; }
        public string save { get; set; }
        public string update { get; set; }
        public string delete { get; set; }
    }

    public class pUserMenuListUpdate
    {

        public string tokan { get; set; }
        public string umid { get; set; }
        public string save { get; set; }
        public string update { get; set; }
        public string delete { get; set; }
    }
    public class pDeleterow
    {
        public string tokan { get; set; }
        public string umid { get; set; }
        public string menuid { get; set; }
    }

    public class pAddUpDel
    {
        public string tokan { get; set; }
        public string tablename { get; set; }
        public string fieldname { get; set; }
        public string fieldname2 { get; set; }
        public string fieldname3 { get; set; }
        public string fieldvalue1 { get; set; }
        public string fieldvalue2 { get; set; }
        public string fieldvalue3 { get; set; }
        public string wherevalue { get; set; }
        public string wherename { get; set; }
    }
}

