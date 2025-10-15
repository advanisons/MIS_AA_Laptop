using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;
using System.Xml.Linq;
using clib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace QRBarcode.Pages.FineAirsys
{
    public class TestCertificatePrintModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private Clib _clib;
        private string _tokenData;
        private string _saltValue;
        public string fdt, todt;


        public TestCertificatePrintModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [BindProperty(SupportsGet = true)] public string RegistrationDetailId { get; set; }
        [BindProperty(SupportsGet = true)] public string Companyid { get; set; }
        [BindProperty(SupportsGet = true)] public string id { get; set; }
        [BindProperty(SupportsGet = true)] public string FromSeries { get; set; }
        [BindProperty(SupportsGet = true)] public string toSeries { get; set; }
        [BindProperty(SupportsGet = true)] public string printtypeid { get; set; }
        [BindProperty(SupportsGet = true)] public string RecordID { get; set; }
        [BindProperty(SupportsGet = true)] public string isheader { get; set; }
        [BindProperty(SupportsGet = true)] public string menufieldid { get; set; }
        [BindProperty(SupportsGet = true)] public string querytype { get; set; }
        public string ResetHelper { get; set; }
        public string Qb { get; set; }
        public string Signature { get; set; }
        public string Token { get; set; }
        public DataTable TableData { get; set; }
        public DataTable HDsData { get; set; }
        public DataTable GrpCountData { get; set; }
        public DataTable glbtransdata { get; set; }
        public DataTable GlbtabelData { get; set; }
        
        public string refdate { get; set; }
 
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
            var ds = FetchTCData();

            
                TableData = ds.Tables[0];
                HDsData = ds.Tables[1];

            //if (id == "1")
            //{
            //    GrpCountData = ds.Tables[2];

            //}





            if (ds.Tables[0].Rows.Count == 0)
            {
                Response.Redirect("/Error");
                return;
            }

            
                var glbtrnsac = new GlobalTransaction();
                DataSet dsdata = glbtrnsac.GlobalTransactions(Token, "1", "01-Jun-2025", "30-Jun-2025", "", "", RecordID, "");
                    GlbtabelData = dsdata.Tables[0];
            if (dsdata != null && dsdata.Tables.Count > 0)
                {
               // refdate = Convert.ToString(dsdata.Tables[0].Rows[0]["RecordDate"]);
                if (isheader != "0")
                    {
                        glbtransdata = dsdata.Tables[0]; // or whichever table you want to bind to the view
                    }
                    else
                    {
                    glbtransdata = null;
                     }
                  

            }
           


        }
        private bool TryParseResetData()
        {
            var resetParts = ResetHelper?.Split("FN3i6IK");
            var signatureParts = Signature?.Split("MqI5li0");

            if (resetParts?.Length < 2 || signatureParts?.Length < 2)
                return false;

            Companyid = resetParts[0];
            RegistrationDetailId = resetParts[1];

            id = signatureParts[3];
            RecordID = signatureParts[0];
            FromSeries = signatureParts[9];
            toSeries = signatureParts[10];
            printtypeid = signatureParts[5];
            isheader = signatureParts[6];
            menufieldid = signatureParts[11];
            querytype = signatureParts[12];

            var tas = new TokenAndSalt();
            Token = tas.TokenAndSaltdata(Companyid);

            return true;
        }

        private DataSet FetchTCData()
        {

            var ds = new DataSet();
            var connStr = _configuration.GetConnectionString(Token);




            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand("TestCertificate_Print", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@QueryType", querytype);
            cmd.Parameters.AddWithValue("@LocationID", "");
            cmd.Parameters.AddWithValue("@StatusID", "");
            cmd.Parameters.AddWithValue("@RecordID", RecordID);
            cmd.Parameters.AddWithValue("@FromDate", "");
            cmd.Parameters.AddWithValue("@ToDate", "");
            cmd.Parameters.AddWithValue("@Search", FromSeries);
            cmd.Parameters.AddWithValue("@ID", id);
            cmd.Parameters.AddWithValue("@ID2", menufieldid);
            cmd.Parameters.AddWithValue("@PROJECTID", toSeries);


            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(ds);

            return ds;


        }







    }
}
