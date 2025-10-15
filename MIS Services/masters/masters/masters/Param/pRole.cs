using System;
namespace applications.Param
{
	public class pRoleSave
	{
        public string tokan { get; set; }
        public string rolename { get; set; }
        public string roledescription { get; set; }
       
    }
    public class pRoleUpadte
    {
        public string tokan { get; set; }
        public string roleid{ get; set; }
        public string rolename { get; set; }
        public string roledescription { get; set; }

    }
    public class pGetRole
    {

        public string tokan { get; set; }
        public string querytype { get; set; }
        public string search { get; set; }
        public string id { get; set; }
        public string id1 { get; set; }
        public string id2 { get; set; }

    }
    public class pRoleDelete
    {
        public string tokan { get; set; }
        public string roleid { get; set; }

    }
    
}

