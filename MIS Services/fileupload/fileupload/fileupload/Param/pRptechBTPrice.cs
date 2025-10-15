using System;
namespace fileupload.Param
{
	public class pRptechBTPrice
	{
        public class pBTPrice
        {
            public string tokan { get; set; }
            public string querytype { get; set; }
            public string isactive { get; set; }
            public string fromdate { get; set; }
            public string todate { get; set; }
            public string id3 { get; set; }
            public string search { get; set; }
            public string id { get; set; }
            public string id2 { get; set; }

        }
        public class pDeleteBTPrice
        {
            public string tokan { get; set; }
            public string id { get; set; }

        }
        public class pupdatestatusBTPrice
        {
            public string tokan { get; set; }
            public string refdt { get; set; }

            public string id { get; set; }
            public string statusid { get; set; }
        }
    }
}

