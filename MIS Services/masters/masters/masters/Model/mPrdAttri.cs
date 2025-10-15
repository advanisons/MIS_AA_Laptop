namespace masters.Model
{
    public class mPrdAttri1
    {
        public string attr1id { get; set; }
        public string attr1 { get; set; }
        public string code { get; set; }
        public string isactive { get; set; }
    }
    public class mPrdAttri2
    {
        public string attr2id { get; set; }
        public string attr2 { get; set; }
        public string code { get; set; }
        public string isactive { get; set; }
    }
    public class mPrdAttri3
    {
        public string attr3id { get; set; }
        public string attr3 { get; set; }
        public string code3 { get; set; }
        public string isactive { get; set; }
    }
    public class mMapMat
    {
        public string mmid { get; set; }
        public string mmname { get; set; }
        public string frommtid { get; set; }
        public string tomtid { get; set; }
        public string isactive { get; set; }
        public string mtname { get; set; }
        public string pname { get; set; }
        public string qname { get; set; }
    }
    public class mMapMatData
    {
        public string mdid { get; set; }
        public string mmid { get; set; }
        public string mmname { get; set; }
        public string frmmtvalue { get; set; }
        public string companycode { get; set; }
        public string tomtvalue { get; set; }
        public string attr3 { get; set; }
        public string isactive { get; set; }
        public string userid { get; set; }
        public string username { get; set; }
        public string crddt { get; set; }
    }
    public class mMgrGrp
    {
        public string pamg_id { get; set; }
        public string grpnameid { get; set; }
        public string grpname { get; set; }
        public string mgrid { get; set; }
        public string mgr { get; set; }
        public string isactive { get; set; }
        public string islock { get; set; }
    }
    public class mCompanymapmgr
    {
        public string companyid { get; set; }
        public string companyname { get; set; }
        public string isactive { get; set; }
    }
    public class mMgrmapcomp
    {
        public string mgr1id { get; set; }
        public string mgr1 { get; set; }
        public string isactive { get; set; }
        public string companyid { get; set; }
    }
    public class mSapMat
    {
        public string sapid { get; set; }
        public string companyid { get; set; }
        public string companyname { get; set; }
        public string mgr1id { get; set; }
        public string mgr1 { get; set; }
        public string pgrid { get; set; }
        public string pgr { get; set; }
        public string mgrid { get; set; }
        public string mgr { get; set; }
        public string isactive { get; set; }
        public string companycode { get; set; }
        public string company { get; set; }
        public string product { get; set; }
    }
    public class mSapMatMap
    {
        public string sbrhid { get; set; }
        public string branchid { get; set; }
        public string sapid { get; set; }
        public string isactive { get; set; }
        public string product { get; set; }
        public string mgr1id { get; set; }
        public string mgr1code { get; set; }
        public string pgrid { get; set; }
        public string pgrcode { get; set; }
        public string mgrid { get; set; }
        public string mgrcode { get; set; }
        public string companyid { get; set; }
        public string company { get; set; }
        public string loccode { get; set; }
        public string branchname { get; set; }
    }
    public class mBranSapMatMap
    {
        public string sbrhid { get; set; }
        public string branchid { get; set; }
        public string sapid { get; set; }
        public string isactive { get; set; }
        public string userid { get; set; }
        public string username { get; set; }
        public string product { get; set; }
        public string mgr1id { get; set; }
        public string mgr1code { get; set; }
        public string pgrid { get; set; }
        public string pgrcode { get; set; }
        public string mgrid { get; set; }
        public string mgrcode { get; set; }
        public string companyid { get; set; }
        public string company { get; set; }
        public string loccode { get; set; }
        public string branch { get; set; }
    }
}
