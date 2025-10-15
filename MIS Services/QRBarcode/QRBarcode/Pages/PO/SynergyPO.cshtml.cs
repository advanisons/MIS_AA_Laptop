using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;

namespace QRBarcode.Pages.PO
{
	public class SynergyPOModel : PageModel
    {
        public readonly IConfiguration _configuration;
        public SynergyPOModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string ResetHelper { get; set; }
        public string Qb { get; set; }
        public string Signature { get; set; }

        public string tokandata;
        public string msg = "";
        private clib.Clib _clib;
        private string _tokenData;
        private string _saltValue;


        [BindProperty(SupportsGet = true)] public string RegistrationDetailId { get; set; }
        [BindProperty(SupportsGet = true)] public string Companyid { get; set; }
        [BindProperty(SupportsGet = true)] public string QueryTypeId { get; set; }
        [BindProperty(SupportsGet = true)] public string PROJECTID { get; set; }
        [BindProperty(SupportsGet = true)] public string StatusID { get; set; }
        [BindProperty(SupportsGet = true)] public int LocationID { get; set; }
        [BindProperty(SupportsGet = true)] public string Recordid { get; set; }

        public List<POF1Row> POFRows { get; set; } = new();
        public List<POH1Row> POHRows { get; set; } = new();


        [BindProperty(SupportsGet = true)] public string registrationid { get; set; }
        [BindProperty(SupportsGet = true)] public string Querytype { get; set; }
        [BindProperty(SupportsGet = true)] public string companyid { get; set; }
        [BindProperty(SupportsGet = true)] public string RecordID { get; set; }
        [BindProperty(SupportsGet = true)] public string tdata { get; set; }
        [BindProperty(SupportsGet = true)] public string qty { get; set; }
        [BindProperty(SupportsGet = true)] public string prodid { get; set; }
        [BindProperty(SupportsGet = true)] public string prdamtper { get; set; }
        [BindProperty(SupportsGet = true)] public string taxtype { get; set; }
        [BindProperty(SupportsGet = true)] public string discamt { get; set; }
        [BindProperty(SupportsGet = true)] public string puom { get; set; }
        [BindProperty(SupportsGet = true)] public string cc_total { get; set; }
        [BindProperty(SupportsGet = true)] public string prodname { get; set; }
        [BindProperty(SupportsGet = true)] public string paytm { get; set; }
        [BindProperty(SupportsGet = true)] public string status { get; set; }
        [BindProperty(SupportsGet = true)] public string username { get; set; }
        [BindProperty(SupportsGet = true)] public string date { get; set; }
        [BindProperty(SupportsGet = true)] public string locationid { get; set; }
        [BindProperty(SupportsGet = true)] public string podt { get; set; }
        [BindProperty(SupportsGet = true)] public string potype { get; set; }
        [BindProperty(SupportsGet = true)] public string id { get; set; }
        [BindProperty(SupportsGet = true)] public string printtype { get; set; }
        [BindProperty(SupportsGet = true)] public string recordid { get; set; }
        [BindProperty(SupportsGet = true)] public string accid { get; set; }
        [BindProperty(SupportsGet = true)] public string isheader { get; set; }
        [BindProperty(SupportsGet = true)] public string recno { get; set; }
        [BindProperty(SupportsGet = true)] public string account { get; set; }
        [BindProperty(SupportsGet = true)] public string depttype { get; set; }
        [BindProperty(SupportsGet = true)] public string delplace { get; set; }
        [BindProperty(SupportsGet = true)] public string Aut_User { get; set; }
        [BindProperty(SupportsGet = true)] public string terms { get; set; }
        public DataTable TableData { get; set; }
        public DataTable HDsData { get; set; }
        public DataTable glbtransdata { get; set; }
        public DataTable GlbtabelData { get; set; }

        public class POF1Row
        {

            public string prodid { get; set; }
            public string qty { get; set; }
            public string prdamtper { get; set; }
            public string prodname { get; set; }
            public string paytm { get; set; }
            public string taxtype { get; set; }
            public string discamt { get; set; }
            public string puom { get; set; }
            public string prdamt { get; set; }
            public string purprice { get; set; }
            public string del_date { get; set; }
            public string cc_total { get; set; }

        }
        public class POH1Row
        {
            public string msg;
            public string Aut_User { get; set; }
            public string delplace { get; set; }
            public string terms { get; set; }
            public string paytm { get; set; }
            public string status { get; set; }
            public string username { get; set; }
            public string remark { get; set; }
        }


        private DataSet POH()
        {
            var ds = new DataSet();
            //DataTable dtt1 = new DataTable();


            var connStr = _configuration.GetConnectionString(tokandata);
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("POH", conn)) // Replace with your stored procedure name
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QueryType", "p1J6Rv4");
                cmd.Parameters.AddWithValue("@LocationID", "1");
                cmd.Parameters.AddWithValue("@StatusID", "1,0");
                cmd.Parameters.AddWithValue("@FromDate", "01-01-2020");
                cmd.Parameters.AddWithValue("@ToDate", "07-08-2025");
                cmd.Parameters.AddWithValue("@Search", tdata);
                cmd.Parameters.AddWithValue("@RecordID", Recordid);
                cmd.Parameters.AddWithValue("@PROJECTID", "");
                cmd.Parameters.AddWithValue("@ID2", "");
                cmd.Parameters.AddWithValue("@ID", "");


                using var adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds);

               

                return ds;
            }
            //return dtt1;
        }

        private DataTable POF()
        {
            DataTable dtt = new DataTable();
            string connectionString = _configuration.GetConnectionString(tokandata);

            using (SqlConnection connn = new SqlConnection(connectionString))
            using (SqlCommand cmdd = new SqlCommand("POF", connn)) // Replace with your stored procedure name
            {

                cmdd.CommandType = CommandType.StoredProcedure;
                cmdd.Parameters.AddWithValue("@QueryType", "G199Rv1");
                cmdd.Parameters.AddWithValue("@ID", "");
                cmdd.Parameters.AddWithValue("@RecordID", Recordid);
                cmdd.Parameters.AddWithValue("@FromDate", "");
                cmdd.Parameters.AddWithValue("@ToDate", "");
                //cmdd.Parameters.AddWithValue("@Isactive", "");
                cmdd.Parameters.AddWithValue("@Search", "");
                cmdd.Parameters.AddWithValue("@ID2", "");
                cmdd.Parameters.AddWithValue("@PROJECTID", "");
                cmdd.Parameters.AddWithValue("@LocationID", "1");
                cmdd.Parameters.AddWithValue("@StatusID", "0");

                using (SqlDataAdapter daa = new SqlDataAdapter(cmdd))
                {
                    daa.Fill(dtt);
                }
            }

            foreach (DataRow rows in dtt.Rows)
            {

                prodid = Convert.ToString(rows["PRODUCTID"]);
                qty = Convert.ToString(rows["QTY"]);
                prdamtper = Convert.ToString(rows["PRODUCT_AMOUNT_PER"]);
                taxtype = Convert.ToString(rows["TAX_TYPE"]);
                discamt = Convert.ToString(rows["DISCAMT"]);
                puom = Convert.ToString(rows["PUOM"]);
                cc_total = Convert.ToString(rows["CC_TOTAL"]);
                prodname = Convert.ToString(rows["FULLPRODUCTNAME"]);
            }
            return dtt;

        }

        public void OnGet()
        {
            string svalue = "";
            string prefix = "";
            string QrNos = "";
            int toNumber = 0;
            int fromNumber = 0;

            //ResetHelper = TempData["resethelper"] as string;
            //Qb = TempData["qb"] as string;
            //Signature = TempData["signature"] as string;


            ResetHelper = HttpContext.Session.GetString("resethelper");
            Qb = HttpContext.Session.GetString("qb");
            Signature = HttpContext.Session.GetString("signature");

            var resetParts = ResetHelper?.Split("FN3i6IK");
            var signatureParts = Signature?.Split("MqI5li0");

            _clib = new Clib(_configuration.GetConnectionString("serverConnection"));
            companyid = resetParts[0];
            registrationid = resetParts[1];
            Recordid = signatureParts[0];
            //Querytype = signatureParts[3];
            tdata = signatureParts[1];


            string query = "SELECT R.USER_EMAILID, R.REGISTRATION_ID,R.SECURITY_CODE, C.SALTVALUE " +
                          "FROM REGISTRATION R " +
                          "JOIN COMPANY C ON C.COMPANYID = R.COMPANYID " +
                          "WHERE R.REGISTRATION_ID =" + registrationid;

            DataSet ds = _clib.Select(query);
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                Console.WriteLine("?? No data found for registration ID. Redirecting to Index.");
                Response.Redirect("/Error");
            }

            svalue = Convert.ToString(ds.Tables[0].Rows[0]["SALTVALUE"]);
            tokandata = Convert.ToString(ds.Tables[0].Rows[0]["SECURITY_CODE"]);

            var requestDataa = new
            {
                tokan = tokandata,
                querytype = "G199Rv1",
                id = "",
                isactive = "",
                search = "",
                recordid = Recordid,

            };
            var jsonDataa = JsonConvert.SerializeObject(requestDataa);

            var glbtrnsac = new GlobalTransaction();
            DataSet dsdata = glbtrnsac.GlobalTransactions(tokandata, "1", "01-Jan-2024", "07-08-2025", "", "", Recordid, "");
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

            var contentt = new StringContent(jsonDataa, Encoding.UTF8, "application/json");
            DataTable dtt = POF();


            var requestDatta = new
            {
                tokan = tokandata,
                querytype = "",
                locationid = "",
                fromdt = "",
                todt = "",
                search = tdata,
                recordid = "",
                jobetypeid = "",

            };
            var jsonDatta = JsonConvert.SerializeObject(requestDatta);

            var contennt = new StringContent(jsonDatta, Encoding.UTF8, "application/json");

            var dat = POH();


            //if (dat.Rows.Count == 0)
            //{
            //    Response.Redirect("/Error");
            //    return;
            //}

            //POFRows = ds.Tables[0].AsEnumerable().Select(row => new POF1Row
            POFRows = dtt.AsEnumerable().Select(row => new POF1Row
            {
                prodid = row["PRODUCTID"].ToString(),
                qty = row["QTY"].ToString(),
                prodname = row["FULLPRODUCTNAME"].ToString(),
                prdamtper = row["PRODUCT_AMOUNT_PER"].ToString(),
                taxtype = row["TAX_TYPE"].ToString(),
                discamt = row["DISCAMT"].ToString(),
                puom = row["PUOM"].ToString(),
                cc_total = row["CC_TOTAL"].ToString(),
                prdamt = row["PRODUCT_AMOUNT"].ToString(),
                purprice = row["PURPRICE"].ToString(),
                del_date = row["DELIVERY_DT"].ToString()

            }).ToList();

            POHRows = dat.Tables[0].AsEnumerable().Select(row => new POH1Row
            {
                delplace = row["DELIVERY_PLACE"].ToString(),
                Aut_User = row["Aut_User"].ToString(),
                terms = row["TERMS"].ToString(),
                paytm = row["PAYMENTTERMSDATA"].ToString(),
                status = row["Staus"].ToString(),
                username = row["Aut_User"].ToString(),
                msg = "This is draft Purchase order. Please don't send material against this Purchase Order.",
                remark = row["REMARK"].ToString()
            }).ToList();

            if (dtt.Rows.Count == 0)
            {
                Response.Redirect("/Error");
                return;
            }

        }
    }
}
