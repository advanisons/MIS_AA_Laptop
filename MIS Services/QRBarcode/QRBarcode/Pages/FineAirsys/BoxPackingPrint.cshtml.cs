using clib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;
using System.Text;

namespace QRBarcode.Pages
{
    public class BoxPackingPrintModel : PageModel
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
        string querytype = "";
        //public string resethelper { get; set; }
        //public string qb { get; set; }
        //public string signature { get; set; }

        public BoxPackingPrintModel(IConfiguration configuration)
        {
            _configuration = configuration;

        }
        [BindProperty(SupportsGet = true)] public string RegistrationDetailId { get; set; }
        [BindProperty(SupportsGet = true)] public string Companyid { get; set; }
        [BindProperty(SupportsGet = true)]
        public string tdata { get; set; }

        [BindProperty(SupportsGet = true)]
        public string recordid { get; set; }

        [BindProperty(SupportsGet = true)]

        public string Querytype { get; set; }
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
            var resetParts = ResetHelper?.Split("o9hkkLM");
            var signatureParts = Signature?.Split("QBBx8tN");
            

            if (resetParts?.Length < 2 || signatureParts?.Length < 2)
                return false;

            Companyid = resetParts[0];
            RegistrationDetailId = resetParts[1];
            Querytype = signatureParts[0];
            tdata = signatureParts[1];
            recordid = signatureParts[2];

            var tas = new TokenAndSalt();
            Token = tas.TokenAndSaltdata(Companyid);
            return true;
        }



        private DataSet FetchDataFromReprint()
        {

            var ds = new DataSet();

            var connStr = _configuration.GetConnectionString(Token);




            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand("FA_GetBoxPacking", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
           
            cmd.Parameters.AddWithValue("@QueryType", "H8qzs3c5");
            cmd.Parameters.AddWithValue("@LocaionID", "");
            cmd.Parameters.AddWithValue("@FromDate", "");
            cmd.Parameters.AddWithValue("@ToDate", "");
            cmd.Parameters.AddWithValue("@Search", tdata);
            cmd.Parameters.AddWithValue("@Recordid", recordid);
            cmd.Parameters.AddWithValue("@Jobtypeid", "");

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
            cmdd.Parameters.AddWithValue("@Id", "3");
            cmdd.Parameters.AddWithValue("@Isactive", "");
            cmdd.Parameters.AddWithValue("@search", "");

            using var adapter = new SqlDataAdapter(cmdd);
            adapter.Fill(dtt);

            return dtt;


        }


    }
}
