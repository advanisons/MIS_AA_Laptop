namespace masters.Param
{
    public class pLabelTemplate
    {
        public string tokan { get; set; }
        public string userid { get; set; }
        public string templatename { get; set; }
        public string mfgby { get; set; }
        public string countryoforigin { get; set; }
        public string mfgmonthyear { get; set; }
        public string qty { get; set; }
        public string impby { get; set; }
        public string mrp { get; set; }
        public string filepath { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string sku { get; set; }
    }
    public class pLabelPrintingUpdate
    {
        public string tokan { get; set; }
        public string userid { get; set; }
        public string templatename { get; set; }
        public string mfgby { get; set; }
        public string countryoforigin { get; set; }
        public string mfgmonthyear { get; set; }
        public string qty { get; set; }
        public string impby { get; set; }
        public string mrp { get; set; }
        public string filepath { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string sku { get; set; }

        public string labelprintid { get; set; }
    }
    public class pGetLabelTemplate
    {
        public string tokan { get; set; }
        public string querytype { get; set; }
        public string isactive { get; set; }
        public string id { get; set; }
        public string id2 { get; set; }
        public string search { get; set; }

    }

}
