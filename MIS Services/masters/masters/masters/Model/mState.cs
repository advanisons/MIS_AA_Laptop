namespace masters.Model
{
    public class mState
    {
        public string stateid { get; set; }
        public string statename { get; set; }
        public string statecode { get; set; }
        public string defaultstate { get; set; }

    }
    public class mcountry
    {
        public string countryid { get; set; }
        public string currencyname { get; set; }
        public string currencycode { get; set; }
        public string countryname { get; set; }
        public string countrycode { get; set; }
        public string isdcode { get; set; }
        public string isactive { get; set; }

    }
    public class mStatedub
    {
        public string stateid { get; set; }
        public string statename { get; set; }
        public string statecode { get; set; }
        public string defaultstate { get; set; }
        public string countrycode { get; set; }
        public string countryid { get; set; }

    }

    public class mUser
    {
        public string userid { get; set; }
        public string username { get; set; }
        public string isactive { get; set; }

    }
    public class mUsermap
    {
        public string userlocationid { get; set; }
        public string userid { get; set; }
        public string locationid { get; set; }
        public string username { get; set; }
        public string locationname { get; set; }
        public string IsActive { get; set; }
    }

    public class mUserDataDetail
    {
        public string useremailpassword { get; set; }
        public string userid { get; set; }
        public string activeuser { get; set; }
        public string username { get; set; }
        public string companyid { get; set; }
        public string IsActive { get; set; }
        public string useremailid { get; set; }
        public string userpassword { get; set; }
        public string securitycode { get; set; }
        public string istaskmanager { get; set; }
        public string usrimg { get; set; }


    }

    public class mLocation
    {
        public string locationid { get; set; }
        public string locationname { get; set; }
        public string prefix { get; set; }
        public string loccode { get; set; }
        public string contact { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string zip { get; set; }
        public string phone { get; set; }
        public string fax { get; set; }
        public string email { get; set; }
        public string pan { get; set; }
        public string gst { get; set; }
        public string licence { get; set; }
        public string licence2 { get; set; }
        public string website { get; set; }
        public string userid { get; set; }
        public string companyid { get; set; }
        public string companyaddress { get; set; }
        public string isactive { get; set; }
        public string locationtypeid { get; set; }
        public string locationtype { get; set; }
        public string currid { get; set; }
        public string parentlocid { get; set; }
        public string countryid { get; set; }
        public string licence3 { get; set; }
        public string licence4 { get; set; }
        public string licence5 { get; set; }
        public string mailsendapp { get; set; }
        public string mailhost { get; set; }
        public string mailusername { get; set; }
        public string mailpassword { get; set; }
        public string mailport { get; set; }
        public string mailssl { get; set; }
        public string smsapp { get; set; }
        public string contryname { get; set; }
        public string statename { get; set; }
        public string stateid { get; set; }
        public string locationsubtype { get; set; }
        public string locationsubtypeid { get; set; }
        public string collectorate { get; set; }

    }

    public class mLocationType
    {
        public string locationtypeid { get; set; }
        public string locationtype { get; set; }
        public string isactive { get; set; }

    }
    public class msubtype
    {
        public string locationsubtypeid { get; set; }
        public string locationtypeid { get; set; }
        public string locationsubtype { get; set; }
        public string isactive { get; set; }
        public string subtypecode { get; set; }

    }
    public class mTransaction
    {
        public string locationid { get; set; }
        public string acyear { get; set; }
        public string recordtypeid { get; set; }

        public string name { get; set; }
        public string shortname { get; set; }
        public string lastno { get; set; }

        public string suffix { get; set; }
        public string userid { get; set; }
        public string updatedt { get; set; }

        public string companyid { get; set; }
        public string companyaddid { get; set; }
        public string locationname { get; set; }

    }
}
