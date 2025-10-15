using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System;
using Microsoft.AspNetCore.Mvc;
using clib;
using System.Data;
using Microsoft.SqlServer.Server;
using System.Data.SqlClient;
using Net.ConnectCode.Barcode;

namespace QRBarcode.Pages
{
    public class LRLabelModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private clib.Clib _clib;

        string svalue = "";
        string tokandata;

        public string resethelper { get; set; }
        public string qb { get; set; }
        public string signature { get; set; }

        public LRLabelModel(IConfiguration configuration)
        {
            _configuration = configuration;

        }
        [BindProperty(SupportsGet = true)]
        public string registrationdetailid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string querytypeid { get; set; }
        [BindProperty(SupportsGet = true)]
        public string fromdate { get; set; }
        [BindProperty(SupportsGet = true)]
        public string todate { get; set; }

        [BindProperty(SupportsGet = true)]
        public string lrno { get; set; }

        [BindProperty(SupportsGet = true)]
        public string statusid { get; set; }
/**/
        [BindProperty(SupportsGet = true)]
        public string crano { get; set; }

        [BindProperty(SupportsGet = true)]
        public string customer  { get; set; }

        [BindProperty(SupportsGet = true)]
        public int boxno { get; set; }

        [BindProperty(SupportsGet = true)]
        public string shiptodesc { get; set; }

        [BindProperty(SupportsGet = true)]
        public string lrdt { get; set; }

        [BindProperty(SupportsGet = true)]
        public string barcodedata { get; set; }
        [BindProperty(SupportsGet = true)]
        public int count { get; set; }





        public void OnGet()
        {
            //resethelper = TempData["resethelper"] as string;
            //qb = TempData["qb"] as string;
            //signature = TempData["signature"] as string;
            resethelper = HttpContext.Session.GetString("resethelper");
            qb = HttpContext.Session.GetString("qb");
            signature = HttpContext.Session.GetString("signature");

            // Split the resetHelperdata
            string[] resetHelperdataArray = resethelper.Split("aB3dE9xYz");
            string[] signaturedataArray = signature.Split("iqlk45");
            if (resetHelperdataArray.Length < 2)
            {
                Console.WriteLine("?? Invalid resetHelperdata format. Redirecting to Index.");
                Response.Redirect("/Error");
            }

            registrationdetailid = resetHelperdataArray[1];

            querytypeid = signaturedataArray[0];
            fromdate = signaturedataArray[1];
            todate = signaturedataArray[2];
            lrno = signaturedataArray[3];
            statusid = signaturedataArray[4];




            _clib = new Clib(_configuration.GetConnectionString("serverConnection"));


            string query = "SELECT R.USER_EMAILID, R.REGISTRATION_ID,R.SECURITY_CODE, C.SALTVALUE " +
                          "FROM REGISTRATION R " +
                          "JOIN COMPANY C ON C.COMPANYID = R.COMPANYID " +
                          "WHERE R.REGISTRATION_ID =" + registrationdetailid;

            DataSet ds = _clib.Select(query);
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                Console.WriteLine("?? No data found for registration ID. Redirecting to Index.");
                Response.Redirect("/Error");
            }

            svalue = Convert.ToString(ds.Tables[0].Rows[0]["SALTVALUE"]);
            tokandata = Convert.ToString(ds.Tables[0].Rows[0]["SECURITY_CODE"]);



            var requestData = new
            {
                tokan = tokandata,
                querytype = querytypeid,
                location = "",
                fromdt = fromdate,
                todt = todate,
                search = "",
                id = lrno,
                id2 = statusid,

            };
            var jsonData = JsonConvert.SerializeObject(requestData);

            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            DataTable dt = FetchDataFromProcedure();
            if (dt.Rows.Count == 0)
            {
                Response.Redirect("/Error");
                return;
            }



        }

        private DataTable FetchDataFromProcedure()
        {
            DataTable dt = new DataTable();
            string connectionString = _configuration.GetConnectionString(tokandata);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("pCraData_Get", conn)) // Replace with your stored procedure name
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QueryType", querytypeid);
                cmd.Parameters.AddWithValue("@LocationID", fromdate);
                cmd.Parameters.AddWithValue("@FromDate", todate);
                cmd.Parameters.AddWithValue("@ToDate", "");
                cmd.Parameters.AddWithValue("@SEARCH", "");
                cmd.Parameters.AddWithValue("@ID", lrno);
                cmd.Parameters.AddWithValue("@ID2", statusid);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                   

                }
            }
            // Assuming you need to process the data here
           foreach (DataRow row in dt.Rows)
            {
                /* int newQtyBox = Convert.ToInt32(row["NEW_QTY_BOX"]); // Ensure it's an integer
                for (int j = 1; j <= newQtyBox; j++)
                {*/
                // Log or process the data you need
                //count = j;
                lrno = Convert.ToString(row["LRNO"]);
                    crano = Convert.ToString(row["CRA_NUMBER"]);
                    shiptodesc = Convert.ToString(row["SHIP_TO_DESCRIPTION"]);
                    boxno = Convert.ToInt16(row["NEW_QTY_BOX"]);
                    lrdt = Convert.ToString(row["LRDT"]);
                   // barcodedata = Convert.ToString(row["CRA_NUMBER"]) + " " + j;

                    Console.WriteLine($"LRNO: {lrno}");
                //}
            }
            return dt;
        }


      

    }

}






