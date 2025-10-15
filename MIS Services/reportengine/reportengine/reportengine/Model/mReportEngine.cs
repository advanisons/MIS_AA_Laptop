using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace reportengine.Model
{
/*    public class mReportEnginedtl
    {
        public string locationname { get; set; }
        public string itemcode { get; set; }
        public string binlocation { get; set; }
        public string bal { get; set; }
    }*/
    public class mReportEngine
    {
        public string reportdisplay { get; set; }
        public string querytype { get; set; }
        public string reid { get; set; }
        public string pname { get; set; }
        public string api { get; set; }
        public string menufieldid { get; set; }
        public string pquerytype { get; set; }
        public string param { get; set; }
        public string fromdtapp { get; set; }
        public string todtapp { get; set; }
        public string excelex { get; set; }
        public string csvexp { get; set; }
        public string printapp { get; set; }
        public string viewimage { get; set; }
        public string gridwidth { get; set; }

    }


    public class mREDQ31501
    {
        public string locationname { get; set; }
        public string itemcode { get; set; }
        public string binlocation { get; set; }
        public string bal { get; set; }
    }
    public class mREDQ31504
    {
        public string locationname { get; set; }
        public string itemcode { get; set; }
        public string binlocation { get; set; }
        public string bal { get; set; }
    }
    public class mREDQ31505
    {
        public string locationname { get; set; }
        public string itemcode { get; set; }
        public string binlocation { get; set; }
        public string bal { get; set; }
    }
    public class mREDQ31502
    {
        public string locationname { get; set; }
        public string recordid { get; set; }
        public string recdt { get; set; }
        public string asnreceptdt { get; set; }
        public string partyname { get; set; }
        public string asnno { get; set; }
        public string invdt { get; set; }
        public string invno { get; set; }
        public string itemcode { get; set; }
        public string invqty { get; set; }
        public string transp { get; set; }
        public string awb { get; set; }
        public string vehicle { get; set; }
    }
    public class mREDQ31503
    {
        public string orderfid { get; set; }
        public string recordid { get; set; }
        public string recno { get; set; }
        public string recdt { get; set; }
        public string locationname { get; set; }
        public string partycode { get; set; }
        public string deliveryno { get; set; }
        public string invno { get; set; }
        public string invdt { get; set; }
        public string itemcode { get; set; }
        public string invqty { get; set; }
        public string channel { get; set; }
        public string status { get; set; }
    }

    public class mREDQ16001
    {
        public string Location { get; set; }
        public string InwardDate { get; set; }
        public string TransactionNo { get; set; }
        public string Party { get; set; }
        public string ChallanDate { get; set; }
        public string ChallanNo { get; set; }
        public string Qty { get; set; }
        public string BasicRate { get; set; }
        public string PurchasePrice { get; set; }
        public string PurchaseValue { get; set; }
        public string Disc { get; set; }
        public string TotalTax { get; set; }

    }
    public class mREDQ16002
    {
        public string Locationname { get; set; }
        public string recno { get; set; }
        public string stkdt { get; set; }
        public string accname { get; set; }
        public string challanDt { get; set; }
        public string challanNo { get; set; }
        public string Fullproductname { get; set; }
        public string prdcode { get; set; }
        public string batserno { get; set; }
        public string qty { get; set; }
        public string basicpurrate { get; set; }
        public string purprice { get; set; }
        public string purvalue { get; set; }
        public string discount { get; set; }
        public string taxc1 { get; set; }
        public string taxcv1 { get; set; }
        public string taxc2 { get; set; }
        public string taxcv2 { get; set; }

    }
    public class mREDQ16003
    {
        public string Locationname { get; set; }
        public string location { get; set; }
        public string locationID { get; set; }
        public string Category { get; set; }
        public string subcatgeory { get; set; }
        public string productID { get; set; }
        public string Fullproductname { get; set; }
        public string product { get; set; }
        public string prdcode { get; set; }
        public string bID { get; set; }
        public string sID { get; set; }
        public string recqty { get; set; }
        public string issqty { get; set; }
        public string bal { get; set; }
        public string uom { get; set; }

    }


    public class mREDQ16004
    {
        public string locationname { get; set; }
        public string fullproductname { get; set; }
        public string dt { get; set; }
        public string receiveqty { get; set; }
        public string recordid { get; set; }
        /*public string recno { get; set; }*/
        public string prdqtykg { get; set; }
        public string wastageqtykg { get; set; }
        public string qcqty { get; set; }
        public string qcwastageqty { get; set; }
        public string workername { get; set; }
        public string shift { get; set; }
        public string rectypeid { get; set; }
    }

    public class mREDQ16005
    {
        public string recno { get; set; }
        public string accname { get; set; }
        public string recordid { get; set; }
        public string sodt { get; set; }
        public string orderno { get; set; }
        public string locationid { get; set; }
        public string accid { get; set; }
        public string statusid { get; set; }
        public string sofid { get; set; }
        public string productid { get; set; }
        public string qty { get; set; }
        public string fullproductname { get; set; }
        public string dispqty { get; set; }
        public string baldisp { get; set; }
        public string stock { get; set; }

    }


}
