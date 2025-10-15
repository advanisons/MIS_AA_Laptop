using System;
namespace masters.Model
{
	

        public class mAccount
        {
            public string surname { get; set; }
            public string firstname { get; set; }
            public string fhname { get; set; }
            public string accname { get; set; }
            public string acccode { get; set; }
            public string contactperson { get; set; }
            public string address { get; set; }
            public string city { get; set; }
            public string state { get; set; }
            public string zip { get; set; }
            public string phone { get; set; }
            public string mobile { get; set; }
            public string fax { get; set; }
            public string email { get; set; }
            public string paddress { get; set; }
            public string pcity { get; set; }
            public string pstate { get; set; }
            public string pzip { get; set; }
            public string pphone { get; set; }
            public string pmobile { get; set; }
            public string pfax { get; set; }
            public string pemail { get; set; }
            public string religion { get; set; }
            public string cast { get; set; }
            public string sex { get; set; }
            public string bankaccno { get; set; }
            public string bankifsccode { get; set; }
            public string dob { get; set; }
            public string marrigeanvdt { get; set; }
            public string acctype { get; set; }
            public string accid { get; set; }
            public string accgroupid { get; set; }
            public string accdtlid { get; set; }
            public string acctypeid { get; set; }
            public string expr1 { get; set; }
            public string partytypeid { get; set; }
            public string gradeid { get; set; }
            public string grade { get; set; }
            public string partytype { get; set; }
            public string discper { get; set; }
            public string discrate { get; set; }
            public string commper { get; set; }
            public string commrate { get; set; }
            public string cst { get; set; }
            public string pan { get; set; }
            public string st { get; set; }
            public string tin { get; set; }
            public string vat { get; set; }
            public string cform { get; set; }
            public string documents { get; set; }
            public string booking { get; set; }
            public string paymentterm { get; set; }
            public string isactive { get; set; }
            public string documentsdtl { get; set; }
            public string pfrtransportor { get; set; }
            public string contactphone1 { get; set; }
            public string contactperson2 { get; set; }
            public string contactphone2 { get; set; }
            public string contactperson3 { get; set; }
            public string contactphone3 { get; set; }
            public string excise { get; set; }
            public string exciseaddress { get; set; }
            public string exrange { get; set; }
            public string exdivision { get; set; }
            public string collectorate { get; set; }
            public string commissionerate { get; set; }
            public string licence { get; set; }
            public string licdt { get; set; }
            public string permitno { get; set; }
            public string permitrenewdt { get; set; }
            public string accothdtlid { get; set; }
            public string gst { get; set; }
            public string companywebsite { get; set; }
            public string languagepreferred { get; set; }
            public string remark { get; set; }
            public string shipstate { get; set; }
            public string loyalityno { get; set; }
            public string loayissuedate { get; set; }
            public string loyalityactive { get; set; }
            public string license2 { get; set; }
            public string license3 { get; set; }
            public string calcint { get; set; }
            public string calcintper { get; set; }
            public string bookingname { get; set; }
            public string preftransfer { get; set; }
            public string partycode { get; set; }

            public string bankaccountname { get; set; }
            public string aadharno { get; set; }


            public string bimg1 { get; set; }
            public string bimg2 { get; set; }
            public string panimg { get; set; }
            public string adharimg { get; set; }
            public string profileimg { get; set; }

            public string contactemail1 { get; set; }
            public string contactemail2 { get; set; }
            public string contactemail3 { get; set; }
            public string ecode { get; set; }
            public string profileid { get; set; }
            public string mrpplanid { get; set; }

        public string bankbranch { get; set; }
        public string bankname { get; set; }

        


    }

    public class mKYCimgview
    {
        public string accothdtlid { get; set; }
        public string accountid { get; set; }
        public string pan { get; set; }
        public string panimg { get; set; }
        public string aadharno { get; set; }
        public string aadharimg { get; set; }
    }

    public class mAccountLedger
    {
        public string accountname { get; set; }
        public string accountid { get; set; }
        public string accountcatid { get; set; }
        public string acctypeid { get; set; }
    }

    public class mUserAccRights
    {
        public string accname { get; set; }
        public string accid { get; set; }
        public string isactive { get; set; }

    }
    public class mViewAccountRights
    {
        public string useraccmapid { get; set; }
        public string userid { get; set; }
        public string accid { get; set; }
        public string isactive { get; set; }
        public string isreportviewer { get; set; }
        public string accname { get; set; }
        public string username { get; set; }

    }

    public class mDeleteAccid
    {
        public string accid { get; set; }
    }

    public class mAcctype
    {
        public string acctypeid { get; set; }
        public string acctype { get; set; }
        public string isactive { get; set; }

    }

}

