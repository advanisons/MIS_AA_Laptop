using System;
namespace masters.Model
{
    public class mProduct
    {
        public string product { get; set; }
        public string productalias { get; set; }
        public string fullproductname { get; set; }
        public string prdcode { get; set; }
        public string measure { get; set; }
        public string salesuom { get; set; }
        public string tokan { get; set; }
        public string purchaseuom { get; set; }
        public string shelflife { get; set; }
        public string segmentdescription { get; set; }
        public string branddescription { get; set; }
        public string model { get; set; }
        public string color { get; set; }
        public string type { get; set; }
        public string barcodeprdlavel { get; set; }
        public string articlecode { get; set; }
        public string productid { get; set; }
        public string segmentdetailid { get; set; }
        public string brandid { get; set; }
        public string description { get; set; }
        public string isactive { get; set; }
        public string printseries { get; set; }
        public string bomrequired { get; set; }
        public string height { get; set; }
        public string weight { get; set; }
        public string width { get; set; }
        public string breadth { get; set; }
        public string typegroup { get; set; }
        public string length { get; set; }
        public string minstockqty { get; set; }
        public string prdkeyword { get; set; }
        public string issalesproduct { get; set; }
        public string discountapp { get; set; }
        public string hsncode { get; set; }
        public string taxlegderid { get; set; }
        public string taxdetailid { get; set; }
        public string taxrate { get; set; }
        public string taxname { get; set; }
        public string accid { get; set; }
        public string isinventoryitem { get; set; }
        public string conversionfactor { get; set; }
        public string lastpurchaserate { get; set; }
        public string rate { get; set; }
        public string isqcrequired { get; set; }
        public string lastpurrate { get; set; }
        public string variance { get; set; }
        public string modelid { get; set; }
        public string colorid { get; set; }
        public string nature { get; set; }
        public string naturecode { get; set; }
        public string productnatureid { get; set; }
        public string iswipproduct { get; set; }
        public string attribute1 { get; set; }
        public string attribute2 { get; set; }
        public string attribute3 { get; set; }
        public string attribute4 { get; set; }
        public string attribute5 { get; set; }
        public string attr1id { get; set; }
        public string attr2id { get; set; }
        public string attr3id { get; set; }
        public string attr4id { get; set; }
        public string attr5id { get; set; }
        public string categoryid { get; set; }
        public string category { get; set; }
        public string fmprequired { get; set; }
        public string foodtype { get; set; }
        public string foodtime { get; set; }
        public string kottype { get; set; }
        public string isstockcheck { get; set; }
        public string isavailable { get; set; }
        public string publish_date { get; set; }
        public string productorigion { get; set; }


    }


    public class mCategory
    {
        public string categoryid { get; set; }
        public string category { get; set; }
        public string isactive { get; set; }

    }

    public class mBrand
    {
        public string brandid { get; set; }
        public string brandcode { get; set; }
        public string branddescription { get; set; }
        public string isactive { get; set; }

    }
    public class mColor
    {
        public string colorid { get; set; }
        public string color { get; set; }
        public string isactive { get; set; }
    }

    public class mModel
    {
        public string modelid { get; set; }
        public string model { get; set; }
        public string isactive { get; set; }
    }

    public class mSegment
    {
        public string segmentdetailid { get; set; }
        public string segmentdescription { get; set; }
        public string hsncode { get; set; }
        public string accname { get; set; }
        public string taxledgerid { get; set; }
        public string categoryid { get; set; }
        public string category { get; set; }
        public string isactive { get; set; }

    }

    public class mUom
    {
        public string puomid { get; set; }
        public string measure { get; set; }
        public string name { get; set; }
        public string isconversionapp { get; set; }
        public string defaultuom { get; set; }
        public string isactive { get; set; }
        public string product { get; set; }


    }
    public class mSegmentBrandMap
    {
        public string segmentbrandmapid { get; set; }
        public string brandid { get; set; }
        public string segmentid { get; set; }
        public string branddesc { get; set; }
        public string segmentdesc { get; set; }
        public string isactive { get; set; }
    }
    public class mQuotationproduct
    {
        public string productid { get; set; }
        public string fullproductname { get; set; }
        public string productdesc { get; set; }
        public string procode { get; set; }
        public string measure { get; set; }
        public string uppdate { get; set; }
        public string imageurl { get; set; }
        public string isactive { get; set; }
        public string taxname { get; set; }
        public string taxrate { get; set; }
        public string taxledgreid { get; set; }
        public string hsncode { get; set; }
    }
    public class mProductlist
    {
        public string prmid { get; set; }
        public string productid { get; set; }
        public string fullproductname { get; set; }
        //public string productdesc { get; set; }
        public string prdcode { get; set; }
        public string measure { get; set; }
        public string rate { get; set; }

        public string tilldt { get; set; }
        public string isactive { get; set; }
        public string taxname { get; set; }

        public string taxrate { get; set; }
        public string taxledgerid { get; set; }
        public string ccid { get; set; }

        public string currencyname { get; set; }
        public string currencyvalue { get; set; }


    }
    public class mProductname
    {
        public string productid { get; set; }
        public string fullproductname { get; set; }
        public string productdesc { get; set; }
        public string prdcode { get; set; }
        public string measure { get; set; }
        public string updatedt { get; set; }
        public string isactive { get; set; }
        public string taxname { get; set; }

        public string taxrate { get; set; }
        public string taxledgerid { get; set; }
        public string hsncode { get; set; }
        //public string taxname { get; set; }


    }

}

