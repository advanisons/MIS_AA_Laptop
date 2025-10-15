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
    

          public class pRoleModuleMappingSave
    {
        public string tokan { get; set; }
        public string _pushtype { get; set; }
        public string parentmenuid { get; set; }
        public string childmenuid { get; set; }
        public string menuid { get; set; }
        public string moduleid { get; set; }
        public string userid { get; set; }
        public string favourite { get; set; }
        public string usermenuid { get; set; }
        public string save { get; set; }

        public string update { get; set; }
        public string delete { get; set; }
        public string umid { get; set; }
        public string roleid { get; set; }

    }
    public class pRoleModuleMappingUpdate
    {
        public string tokan { get; set; }
        public string _pushtype { get; set; }
        public string parentmenuid { get; set; }
        public string childmenuid { get; set; }
        public string menuid { get; set; }
        public string moduleid { get; set; }
        public string userid { get; set; }
        public string favourite { get; set; }
        public string usermenuid { get; set; }
        public string save { get; set; }

        public string update { get; set; }
        public string delete { get; set; }
        public string umid { get; set; }
        public string roleid { get; set; }

    }

    
        public class pUserRoleMappingSave
    {
        public string tokan { get; set; }
        public string parentmenuid { get; set; }
        public string childmenuid { get; set; }
        public string menuid { get; set; }
        public string moduleid { get; set; }
        public string userid { get; set; }
        public string favourite { get; set; }
        public string usermenuid { get; set; }
        public string save { get; set; }

        public string update { get; set; }
        public string delete { get; set; }
        public string umid { get; set; }
        public string roleid { get; set; }

    }

    public class pUserRoleMappingUpdate
    {
        public string tokan { get; set; }
        public string _pushtype { get; set; }
        public string parentmenuid { get; set; }
        public string childmenuid { get; set; }
        public string menuid { get; set; }
        public string moduleid { get; set; }
        public string userid { get; set; }
        public string favourite { get; set; }
        public string usermenuid { get; set; }
        public string save { get; set; }

        public string update { get; set; }
        public string delete { get; set; }
        public string umid { get; set; }
        public string roleid { get; set; }

    }

    public class pRolerightSave
    {


        public string tokan { get; set; }
        public string roleid { get; set; }
        public string pushtype { get; set; }

        public string userid { get; set; }
    }
}

