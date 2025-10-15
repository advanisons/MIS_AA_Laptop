using clib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Data;
using System.Reflection;

namespace QRBarcode.Pages
{
    public class JobCartPrintModel : PageModel
    {

        private readonly IConfiguration _configuration;
        private Clib _clib;
        private string _tokenData;
        private string _saltValue;

        public JobCartPrintModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

             [BindProperty(SupportsGet = true)] public string RegistrationDetailId { get; set; }
        [BindProperty(SupportsGet = true)] public string Companyid { get; set; }
        [BindProperty(SupportsGet = true)] public string QueryTypeId { get; set; }
        [BindProperty(SupportsGet = true)] public string PROJECTID { get; set; }
        [BindProperty(SupportsGet = true)] public string StatusID { get; set; }
        [BindProperty(SupportsGet = true)] public int LocationID { get; set; }
        [BindProperty(SupportsGet = true)] public string RecordID { get; set; }
        //[BindProperty(SupportsGet = true)] public int LocationId { get; set; }
        //[BindProperty(SupportsGet = true)] public string RecordId { get; set; }
        //[BindProperty(SupportsGet = true)] public int LocationId { get; set; }
        //[BindProperty(SupportsGet = true)] public string RecordId { get; set; }


        public List<JobCardRow> JobCardRows { get; set; } = new();
        public List<JCHeaderRow> JobCardHeaderRows { get; set; } = new();
        //public int TotalQty => JobCardRows.Sum(x => x.UsedQty);

        public string ResetHelper { get; set; }
        public string Qb { get; set; }
        public string Signature { get; set; }





        public void OnGet()
        {
            //ResetHelper = TempData["resethelper"] as string;
            //Qb = TempData["qb"] as string;
            //Signature = TempData["signature"] as string;

            ResetHelper = HttpContext.Session.GetString("resethelper");
            Qb = HttpContext.Session.GetString("qb");
            Signature = HttpContext.Session.GetString("signature");
            if (!TryParseResetData() || !TryGetTokenAndSalt())
            {
                Response.Redirect("/Error");
                return;
            }

            var ds = FetchPicklistData();

            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
            {
                Response.Redirect("/Error");
                return;
            }

            // Detail rows
            JobCardRows = ds.Tables[1].AsEnumerable().Select(row => new JobCardRow
            {
                col_4 = row["COL_4"].ToString(),
                col_1 = row["COL_1"].ToString(),
                col_19 = row["COL_19"].ToString(),
                col_2 = row["COL_2"].ToString(),
                moc = row["MOC"].ToString(),

                type = row["TYPE"].ToString(),
                opt = row["OPT"].ToString(),
                col_3 = row["COL_3"].ToString(),
                col_20 = row["COL_20"].ToString(),
                grade = row["GRADE"].ToString(),
                qty = Convert.ToInt32(row["QTY"]),
                qrno = row["QR_NO"].ToString(),
                prddesp = row["PRDDESC"].ToString()

            }).ToList();

            JobCardHeaderRows = ds.Tables[0].AsEnumerable().Select(row => new JCHeaderRow
            {
                JobNo = row["REC_NO"].ToString(),
                PoNo = row["REF_NO"].ToString(),
                Party = row["Account"].ToString(),
                DrawingNo = row["DRAWING_NO"].ToString(),
                DeliveryDate = row["DELIVERY_DT"].ToString(),
                Date = row["Date"].ToString(),
                PoDate = row["REF_DT"].ToString(),
                Vendor = row["VENDOR"].ToString(),
                DrawingApprovalDate = row["DRAWING_DT"].ToString(),
                Status = row["STATUS"].ToString(),
                Locationname = row["LOCATIONNAME"].ToString(),
                PaymentReceived = row["STATUS_REMARK"].ToString()
            }).ToList();
        }

   

        private bool TryParseResetData()
        {
            var resetParts = ResetHelper?.Split("FN3i6IK");
            var signatureParts = Signature?.Split("gmifRw");

            if (resetParts?.Length < 2 || signatureParts?.Length < 2)
                return false;

            Companyid = resetParts[0];
            RegistrationDetailId = resetParts[1];
            //QueryTypeId = signatureParts[0];
            QueryTypeId = signatureParts[0];
            RecordID = signatureParts[1];
            //LocationId = int.Parse(signatureParts[3]);
            //RecordId = signatureParts[4];

            return true;
        }

        private bool TryGetTokenAndSalt()
        {
            _clib = new Clib(_configuration.GetConnectionString("serverConnection"));

            string query = $@"
                        SELECT R.SECURITY_CODE, C.SALTVALUE
                        FROM REGISTRATION R
                        JOIN COMPANY C ON C.COMPANYID = R.COMPANYID
                        WHERE R.REGISTRATION_ID = {RegistrationDetailId}";

            var ds = _clib.Select(query);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return false;

            var row = ds.Tables[0].Rows[0];
            _tokenData = row["SECURITY_CODE"].ToString();
            _saltValue = row["SALTVALUE"].ToString();
            return true;
        }

        private DataSet FetchPicklistData()
        {
            var ds = new DataSet();
            var connStr = _configuration.GetConnectionString(_tokenData);

            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand("JobCartPrint_Get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@QueryType", QueryTypeId);
            cmd.Parameters.AddWithValue("@LocationID", "");
            cmd.Parameters.AddWithValue("@FromDate", "");
            cmd.Parameters.AddWithValue("@ToDate", "");
            cmd.Parameters.AddWithValue("@StatusID", "");
            cmd.Parameters.AddWithValue("@ID","" );
            cmd.Parameters.AddWithValue("@ID2", "");
            cmd.Parameters.AddWithValue("@Search", RecordID);
            cmd.Parameters.AddWithValue("@PROJECTID", "");
            cmd.Parameters.AddWithValue("@RecordID", "");
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(ds);

            return ds;
        }

        public class JobCardRow
        {

            public string col_4 { get; set; }
            public string col_1 { get; set; }
            public string col_19 { get; set; }
            public string col_2 { get; set; }
            public string moc { get; set; }
            public string opt { get; set; }
            public string type { get; set; }
            public string col_3 { get; set; }
            public string col_20 { get; set; }
            public string grade { get; set; }
            public int qty { get; set; }
            public string qrno { get; set; }
            public string prddesp { get; set; }

        }

        public class JCHeaderRow
        {
            public string JobNo { get; set; }
            public string Party { get; set; }
            public string PoNo { get; set; }
            public string DrawingNo { get; set; }
            public string DeliveryDate { get; set; }
            public string PaymentReceived { get; set; }
            public string Status { get; set; }
            public string DrawingApprovalDate { get; set; }
            public string Vendor { get; set; }
            public string PoDate { get; set; }
            public string Date { get; set; }
            public string Locationname { get; set; }
            
        }
    }
}

