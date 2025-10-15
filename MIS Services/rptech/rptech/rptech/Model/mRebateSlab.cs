namespace rptech.Model
{
    public class mRebateSlab
    {
            public string programcode { get; set; }
            public string fromdt { get; set; }
            public string todt { get; set; }
            public string qty { get; set; }
            public string totalpercent { get; set; }
            public string incentive { get; set; }
            public string pgr { get; set; }
            public string totalvalue { get; set; }
            public string slabpercent { get; set; }
        

    }

    public class mslabgrid
    {
        public string branchcode { get; set; }
        public string branchname { get; set; }
        public string delearcode { get; set; }
        public string delearname { get; set; }
        public string revenue { get; set; }
        public string revenueb { get; set; }
        public string vkorg { get; set; }
        public string pgr { get; set; }
        public string programcode { get; set; }
        public string excofitemcode { get; set; }
        //public double slabdata { get; set; }
        public double gpercent { get; set; }
        public double total { get; set; }
    }

    public class mslabdetails
    {
        public string branchcode { get; set; }
        public string branchname { get; set; }
        public string delearcode { get; set; }
        public string delearname { get; set; }
        public string revenue { get; set; }
        public string revenueb { get; set; }
        public string vkorg { get; set; }
        public string vblen { get; set; }
        public string matnr { get; set; }
        public string pgr { get; set; }
        public string programcode { get; set; }
        public string excofitemcode { get; set; }
        //public double slabdata { get; set; }
        public double gpercent { get; set; }
        public double gpersum { get; set; }
        public double total { get; set; }
    }

}
