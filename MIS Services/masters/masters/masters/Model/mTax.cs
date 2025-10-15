using System;
namespace masters.Model
{
    public class mTax
    {
        public class mTaxDetails
        {
            public string accname { get; set; }
            public string taxdetailid { get; set; }
            public string taxname { get; set; }
            public string taxrate { get; set; }
            public string accid { get; set; }
            public string stateid { get; set; }
            public string statename { get; set; }
            public string statecode { get; set; }
            public string isactive { get; set; }
        }
        public class mTaxStateWise
        {
            public string accname { get; set; }
            public string taxdetailid { get; set; }
            public string taxname { get; set; }
            public string taxrate { get; set; }
            public string accid { get; set; }
            public string stateid { get; set; }
            public string statename { get; set; }
            public string statecode { get; set; }
            public string isactive { get; set; }
        }
        public class mTaxCompStateWise
        {
            public string accname { get; set; }
        public string taxcopmledgid { get; set; }
        public string taxcompper { get; set; }
        public string taxcompseries { get; set; }
        public string taxcompid { get; set; }
        public string taxdtlid { get; set; }
    }
    }
}

