using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Data;

namespace QRBarcode.Pages.Rptech
{
  
    public class AVControlBigModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private clib.Clib _clib;

        public string ResetHelper { get; set; }
        public string Qb { get; set; }
        public string Signature { get; set; }
        public string Token { get; set; }
       
        
        public AVControlBigModel(IConfiguration configuration)
        {
            _configuration = configuration;

        }
        [BindProperty(SupportsGet = true)] public string RegistrationDetailId { get; set; }
        [BindProperty(SupportsGet = true)] public string Companyid { get; set; }
        [BindProperty(SupportsGet = true)] public string id { get; set; }
        [BindProperty(SupportsGet = true)] 
        public string printtypeid { get; set; }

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
            DataSet dtt = FetchDataFromBarCode();
            TableDatabrcode = dtt.Tables[0];
            // DataTable dtt = FetchDataFromBarCode();
            var ds = FetchDataFromReprint();
            TableData = ds.Tables[0];
        }



        private bool TryParseResetData()
        {
            var resetParts = ResetHelper?.Split("VaSWxOs");
            var signatureParts = Signature?.Split("MlI5luA");

            if (resetParts?.Length < 2 || signatureParts?.Length < 2)
                return false;

            Companyid = resetParts[0];
            RegistrationDetailId = resetParts[1];
            id = signatureParts[0];
            printtypeid = signatureParts[1];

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
            
            cmd.Parameters.AddWithValue("@QueryType", "LA0iXgF2");
            cmd.Parameters.AddWithValue("@search", "");
            cmd.Parameters.AddWithValue("@Isactive", "");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@ID2", "");

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(ds);

            return ds;


        }

        private DataSet FetchDataFromBarCode()
        {

            DataSet dtt = new DataSet();
            var connStr = _configuration.GetConnectionString(Token);




            using var conn = new SqlConnection(connStr);
            using var cmdd = new SqlCommand("Label_Get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

           
            cmdd.CommandType = CommandType.StoredProcedure;
            cmdd.Parameters.AddWithValue("@QueryType", "2");
            cmdd.Parameters.AddWithValue("@Id", printtypeid);
            cmdd.Parameters.AddWithValue("@Isactive", "");
            cmdd.Parameters.AddWithValue("@search", "");


            using var adapter = new SqlDataAdapter(cmdd);
            adapter.Fill(dtt);

            return dtt;


        }


    }
}
