using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Data;

namespace QRBarcode.Pages.Rptech
{
    public class RptPrintScanModel : PageModel
    {
        /* public string? PdfPath { get; set; }

         public void OnGet(string? pdf)
         {
             PdfPath = pdf;
         }
 */

        private readonly IConfiguration _configuration;
        private clib.Clib _clib;

        public string ResetHelper { get; set; }
        public string Qb { get; set; }
        public string Signature { get; set; }
        public string Token { get; set; }
       
        string prefix = "";
        string QrNos = "";
        int toNumber = 0;
        int fromNumber = 0;
        string Recordid = "";
        string Search = "";
        string querytype = "";
       
        public RptPrintScanModel(IConfiguration configuration)
        {
            _configuration = configuration;

        }
        [BindProperty(SupportsGet = true)] public string RegistrationDetailId { get; set; }
        [BindProperty(SupportsGet = true)] public string Companyid { get; set; }
        public string id { get; set; }
        public DataTable TableData { get; set; }

       


        public void OnGet()
        {
            ResetHelper = HttpContext.Session.GetString("resethelper");
            Qb = HttpContext.Session.GetString("qb");
            Signature = HttpContext.Session.GetString("signature");



            if (!TryParseResetData())
            {
                Response.Redirect("/Error");
                return;
            }
          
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
            id = signatureParts[0];
           

            var tas = new TokenAndSalt();
            Token = tas.TokenAndSaltdata(Companyid);
            return true;
        }



        private DataSet FetchDataFromReprint()
        {

            var ds = new DataSet();

            var connStr = _configuration.GetConnectionString(Token);




            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand("LabelTemplate_Get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@QueryType", "pEBG58u2");
            cmd.Parameters.AddWithValue("@Isactive", "");
            cmd.Parameters.AddWithValue("@Id", "");
            cmd.Parameters.AddWithValue("@ID2", "");
            cmd.Parameters.AddWithValue("@search", id);

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(ds);

            return ds;


        }

      
    }
}
