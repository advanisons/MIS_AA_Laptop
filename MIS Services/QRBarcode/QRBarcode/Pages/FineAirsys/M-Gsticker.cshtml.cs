using clib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Data;


namespace QRBarcode.Pages
{
    public class M_GstickerModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private clib.Clib _clib;

        public string ResetHelper { get; set; }
        public string Qb { get; set; }
        public string Signature { get; set; }
        public string Token { get; set; }
        //string Type = "";
        //string Efficiency = "";

        //string tokandata;
        string prefix = "";
        string QrNos = "";
        int toNumber = 0;
        int fromNumber = 0;
        string Recordid = "";
        string Search = "";
        string Recordiddata ="";
        string querytype = "";
        //public string resethelper { get; set; }
        //public string qb { get; set; }
        //public string signature { get; set; }

        public M_GstickerModel(IConfiguration configuration)
        {
            _configuration = configuration;

        }
        [BindProperty(SupportsGet = true)] public string RegistrationDetailId { get; set; }
        [BindProperty(SupportsGet = true)] public string Companyid { get; set; }
        [BindProperty(SupportsGet = true)]
        public string tdata { get; set; }
        [BindProperty(SupportsGet = true)]
        public string qty { get; set; }

        [BindProperty(SupportsGet = true)]
        public string date { get; set; }

        [BindProperty(SupportsGet = true)]
        public string locationid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string id { get; set; }

        [BindProperty(SupportsGet = true)]
        public string printtype { get; set; }
        [BindProperty(SupportsGet = true)]
        public string header { get; set; }

        [BindProperty(SupportsGet = true)]
        public string tabid { get; set; }
        [BindProperty(SupportsGet = true)]
        public string from { get; set; }

        [BindProperty(SupportsGet = true)]

        public string jobledgerid { get; set; }

        [BindProperty(SupportsGet = true)]

        public string to { get; set; }

        [BindProperty(SupportsGet = true)]

        public string qrno { get; set; }

        public DataTable TableData { get; set; }

        public DataTable TableDatabrcode { get; set; }


        public void OnGet()
        {

            //ResetHelper = TempData["resethelper"] as string;
            //Qb = TempData["qb"] as string;
            //Signature = TempData["signature"] as string;

            ResetHelper = HttpContext.Session.GetString("resethelper");
            Qb = HttpContext.Session.GetString("qb");
            Signature = HttpContext.Session.GetString("signature");

            if (!TryParseResetData())
            {
                Response.Redirect("/Error");
                return;
            }
            var dtt = FetchDataFromBarCode();
            TableDatabrcode = dtt.Tables[0];
            // DataTable dtt = FetchDataFromBarCode();
            var ds = FetchDataFromReprint();
            TableData = ds.Tables[0];
        }



        private bool TryParseResetData()
        {
            var resetParts = ResetHelper?.Split("VaSWxOs");
            var signatureParts = Signature?.Split("MqI5li0");

            if (resetParts?.Length < 2 || signatureParts?.Length < 2)
                return false;

            Companyid = resetParts[0];
            RegistrationDetailId = resetParts[1];
            List<int> QrSeries = new List<int>();
            tdata = signatureParts[0];
            qty = signatureParts[1];
            date = signatureParts[2];
            id = (signatureParts[3]);
            locationid = (signatureParts[4]);
            printtype = signatureParts[5];
            header = signatureParts[6];
            tabid = signatureParts[7];
            jobledgerid = signatureParts[8];

            from = signatureParts[9];
            to = signatureParts[10];
            string _from = from;
            string _to = to;

            if (!string.IsNullOrWhiteSpace(_from) && !string.IsNullOrWhiteSpace(_to) &&
      _from.Contains("-") && _to.Contains("-") &&
      _from != "-" && _to != "-")
            {
                string[] fromParts = _from.Split('-');
                prefix = fromParts[0];
                fromNumber = int.Parse(fromParts[1]);

                string[] toParts = _to.Split('-');
                toNumber = int.Parse(toParts[1]);
                for (int i = fromNumber; i <= toNumber; i++)
                {
                    QrSeries.Add(i);
                }
                QrNos = string.Join(",", QrSeries);
            }
            else
            {
                from = "-";
                to = "-";
            }






            var tas = new TokenAndSalt();
            Token = tas.TokenAndSaltdata(Companyid);
            return true;



        }

      

        private DataSet FetchDataFromReprint()
        {

            var ds = new DataSet();
          
            var connStr = _configuration.GetConnectionString(Token);




            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand("FA_Stickers_Get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            if (tabid == "0")
            {
                querytype = "aCtQrlm6";
                Search = qty;
                Recordid = tdata;
            }
            else
            {
                querytype = "Z9Jz27h5";
                Search = prefix;
                Recordid = QrNos;
                Recordiddata = tdata;
            }
            cmd.Parameters.AddWithValue("@QueryType", querytype);
            cmd.Parameters.AddWithValue("@LocaionID", locationid);
            cmd.Parameters.AddWithValue("@FromDate", "");
            cmd.Parameters.AddWithValue("@ToDate", "");
            cmd.Parameters.AddWithValue("@Search", Search);
            cmd.Parameters.AddWithValue("@Recordid", Recordid);
            cmd.Parameters.AddWithValue("@Jobtypeid", Recordiddata);


            //    cmd.Parameters.AddWithValue("@QueryType", "aCtQrlm6");
            //cmd.Parameters.AddWithValue("@LocaionID", "");
            //cmd.Parameters.AddWithValue("@FromDate", "");
            //cmd.Parameters.AddWithValue("@ToDate", "");
            //cmd.Parameters.AddWithValue("@Search", qty);
            //cmd.Parameters.AddWithValue("@Recordid", tdata);
            //cmd.Parameters.AddWithValue("@Jobtypeid", "");

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(ds);

            return ds;


        }

        private DataSet FetchDataFromBarCode()
        {

            var dtt = new DataSet();
            var connStr = _configuration.GetConnectionString(Token);




            using var conn = new SqlConnection(connStr);
            using var cmdd = new SqlCommand("Barcodeprint_Get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };


            cmdd.CommandType = CommandType.StoredProcedure;
            cmdd.Parameters.AddWithValue("@QueryType", "1");
            cmdd.Parameters.AddWithValue("@Id", "1");
            cmdd.Parameters.AddWithValue("@Isactive", "");
            cmdd.Parameters.AddWithValue("@search", "");

            using var adapter = new SqlDataAdapter(cmdd);
            adapter.Fill(dtt);

            return dtt;


        }


    }
}