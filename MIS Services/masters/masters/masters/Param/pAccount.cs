using System;
namespace masters.Param
{
    public class pAccount
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string accountid { get; set; }
        public string accounttypeid { get; set; }
        public string search { get; set; }
        public string isactive { get; set; }
    }

    public class pAccountsave
        {
            public string tokan { get; set; }
            public string pushtype { get; set; }
            public string accgroupid { get; set; }

            public string profileid { get; set; }
            public string accccategoryid { get; set; }
            public string acctypeid { get; set; }
            public string partytype { get; set; }

            public string accname_old { get; set; }
            public string accname { get; set; }
            public string acccode { get; set; }
            public string gradeid { get; set; }
            public string isactive { get; set; }

            public string userid { get; set; }
            public string companyid { get; set; }
            public string address { get; set; }
            public string city { get; set; }
            public string state { get; set; }
            public string zipCode { get; set; }
            public string email { get; set; }
            public string phone { get; set; }
            public string mobileno { get; set; }
            public string contactperson { get; set; }
            public string bankname { get; set; }
            public string bankaccountno { get; set; }
            public string bankaccountname { get; set; }
            public string ifsc { get; set; }
            public string branch { get; set; }
            public string aadharno { get; set; }

            public string contactemail1 { get; set; }
            public string contactphone1 { get; set; }
            public string ecode { get; set; }
            public string website { get; set; }
            public string discper { get; set; }
            public string discrate { get; set; }
            public string commper { get; set; }
            public string commrate { get; set; }
            public string payterms { get; set; }
        public string accountid { get; set; }
        public string postaladdr { get; set; }
    }


    public class pAccChangePassword
    {
        public string tokan { get; set; }
        public string tablename { get; set; }
        public string fieldname { get; set; }
        public string fieldvalue { get; set; }
        public string wherename { get; set; }
        public string wherevalue { get; set; }

    }

    public class pDeleteAccid
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string id { get; set; }
        public string search { get; set; }

    }

    public class pDiscount
    {
        public List<pModelRequestDetailBody> modellist { get; set; }
        public pDiscount()
        {
            this.modellist = new List<pModelRequestDetailBody>();
        }
        public string tokan { get; set; }
        public string accid { get; set; }
        public string refno { get; set; }

    }
    public class pModelRequestDetailBody
    {
        public pModelRequestDetailBody()
        {
            this.fieldvalue = string.Empty;

        }
        public string modelid { get; set; }
        public string fieldvalue { get; set; }

    }

    public class pAcctype
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string search { get; set; }
        public string id { get; set; }
        public string isactive { get; set; }
    }

    public class pUserAccMapDelete
    {
        public string tokan { get; set; }
        public string useraccmapid { get; set; }

    }
}

