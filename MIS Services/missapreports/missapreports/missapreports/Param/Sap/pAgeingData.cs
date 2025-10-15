namespace missapreports.Param.Sap
{
    public class pAgeingData
    {
        public string token { get; set; }
        public string date { get; set; }
        public string brand { get; set; }
        public string material { get; set; }
        public string refcode { get; set; }
        public string inrma { get; set; }
        public string param { get; set; }
    }

    public class MaterialData
    {
        public string MANDT { get; set; }
        public string VKORG { get; set; }
        public string MATNR { get; set; }
        public string EKGRP { get; set; }
        public DateTime ASONDATE { get; set; }
        public string MATKL { get; set; }
        public string WRKST { get; set; }
        public double BT { get; set; }
        public double CURR_STK { get; set; }
        public double INR_VAL { get; set; }
        public double USD_VAL { get; set; }
        public double WKURS { get; set; }
        public DateTime? LAST_PURDAT { get; set; }
        public double THIRTY { get; set; }
        public double SIXTY { get; set; }
        public double NINTY { get; set; }
        public double ONE_TWENTY { get; set; }
        public double ONE_EIGHTY { get; set; }
        public double THREE_SIXTY { get; set; }
        public double ABOVE { get; set; }
        public double SALES1 { get; set; }
        public double SALES2 { get; set; }
        public double SALES3 { get; set; }
        public double SALES4 { get; set; }
        public double STKTO { get; set; }
        public double ARP { get; set; }
        public string CREATED_TIME { get; set; }
        public string ZUSER { get; set; }
        public DateTime ZDATE { get; set; }
        public string MVGR1 { get; set; }
        public string MAKTX { get; set; }
        public int AGING { get; set; } // New column for aging
    }

    public class MaterialDataBA
    {
        public string VKORG { get; set; }
        public string EKGRP { get; set; }
        public string BR_NAME { get; set; }
        public string LGORT { get; set; }
        public string MATNR { get; set; }
        public string MATKL { get; set; }
        public string MVGR1 { get; set; }
        public string BEZEI { get; set; }
        public string MAKTX { get; set; }
        public string WRKST { get; set; }
        public string BWTAR { get; set; }
        public string CHARG { get; set; }
        public string MBLNR { get; set; }
        public string BWART { get; set; }
        public string BUDAT { get; set; }
        public string UNBLK { get; set; }
        public string CSPEM { get; set; }
        public string LBKUM { get; set; }
        public string PDAYS { get; set; }
        public string BT { get; set; }
        public string BTVAL { get; set; }
        //public string ARP { get; set; }
        //public string WERKS { get; set; }
        //public string MRP { get; set; }
        public DateTime? LAST_PURDAT { get; set; }
        public int AGING { get; set; }
    }

    public class pTestMessagePrint
    {
        public string message { get; set; }
    }
}
