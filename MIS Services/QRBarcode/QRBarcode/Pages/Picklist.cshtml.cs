/*using clib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace QRBarcode.Pages
{
    public class PicklistModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private Clib _clib;
        private string tokenData;
        private string saltValue;

        public PicklistModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Parameters
        [BindProperty(SupportsGet = true)] public string registrationdetailid { get; set; }
        [BindProperty(SupportsGet = true)] public string querytypeid { get; set; }
        [BindProperty(SupportsGet = true)] public string fromdate { get; set; }
        [BindProperty(SupportsGet = true)] public string todate { get; set; }
        [BindProperty(SupportsGet = true)] public int locationid { get; set; }
        [BindProperty(SupportsGet = true)] public string recordid { get; set; }

        // Picklist Data
        public List<PicklistRow> PicklistRows { get; set; } = new List<PicklistRow>();
        public int TotalQty => PicklistRows.Sum(x => x.UsedQty);

        public string resethelper { get; set; }
        public string qb { get; set; }
        public string signature { get; set; }

        public void OnGet()
        {
            resethelper = TempData["resethelper"] as string;
            qb = TempData["qb"] as string;
            signature = TempData["signature"] as string;

            ParseResetHelper();
            GetTokenAndSalt();

            DataTable dt = FetchDataFromProcedure();
            if (dt.Rows.Count == 0)
            {
                Response.Redirect("/Error");
                return;
            }
            PicklistRows = dt.AsEnumerable().Select(row => new PicklistRow
            {
                DeliveryNo = row["DELIVERY_NO"].ToString(),
                BinLocation = row["BIN_LOCATION"].ToString(),
                ItemCode = row["ITEM_CODE"].ToString(),
                UsedQty = Convert.ToInt32(row["PACKQTY"]),
                style = row["STYLEDESCRIPTION"].ToString(),
                gender = row["GENDER"].ToString(),
                size = row["SIZE"].ToString(),
                season = row["MAINSEASON"].ToString(),
                color = row["COLOR"].ToString()
            }).ToList();
        }

        private void ParseResetHelper()
        {
            var resetArray = resethelper?.Split("X1E93ujkq");
            var signatureArray = signature?.Split("L935Wm");

            if (resetArray?.Length < 2 || signatureArray?.Length < 5)
            {
                Response.Redirect("/Error");
                return;
            }

            registrationdetailid = resetArray[1];
            querytypeid = signatureArray[0];
            fromdate = signatureArray[1];
            todate = signatureArray[2];
            locationid = int.Parse(signatureArray[3]);
            recordid = signatureArray[4];
        }

        private void GetTokenAndSalt()
        {
            _clib = new Clib(_configuration.GetConnectionString("serverConnection"));
            string query = $"SELECT R.SECURITY_CODE, C.SALTVALUE FROM REGISTRATION R JOIN COMPANY C ON C.COMPANYID = R.COMPANYID WHERE R.REGISTRATION_ID = {registrationdetailid}";

            var ds = _clib.Select(query);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                Response.Redirect("/Error");
                return;
            }

            tokenData = ds.Tables[0].Rows[0]["SECURITY_CODE"].ToString();
            saltValue = ds.Tables[0].Rows[0]["SALTVALUE"].ToString();
        }

        private DataTable FetchDataFromProcedure()
        {
            DataTable dt = new DataTable();
            string connStr = _configuration.GetConnectionString(tokenData);

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("WMS_Picklist_Get", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QueryType", querytypeid);
                cmd.Parameters.AddWithValue("@LocaionID", locationid);
                cmd.Parameters.AddWithValue("@FromDate", fromdate);
                cmd.Parameters.AddWithValue("@ToDate", todate);
                cmd.Parameters.AddWithValue("@StausID", "");
                cmd.Parameters.AddWithValue("@ID", recordid);
                cmd.Parameters.AddWithValue("@SEARCH", "");
                cmd.Parameters.AddWithValue("@BinLocation", "");

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public class PicklistRow
        {
            public string BinLocation { get; set; }
            public string DeliveryNo { get; set; }
            public string ItemCode { get; set; }
            public int UsedQty { get; set; }
            public string style { get; set; }
            public string gender { get; set; }
            public string size { get; set; }
            public string season { get; set; }
            public string color { get; set; }
        }
    }
}



*/



using clib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using System.Data.SqlClient;

namespace QRBarcode.Pages
{
    public class PicklistModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private Clib _clib;
        private string _tokenData;
        private string _saltValue;

        public PicklistModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Parameters (bound from query string)
        [BindProperty(SupportsGet = true)] public string RegistrationDetailId { get; set; }
        [BindProperty(SupportsGet = true)] public string QueryTypeId { get; set; }
        [BindProperty(SupportsGet = true)] public string FromDate { get; set; }
        [BindProperty(SupportsGet = true)] public string ToDate { get; set; }
        [BindProperty(SupportsGet = true)] public int LocationId { get; set; }
        [BindProperty(SupportsGet = true)] public string RecordId { get; set; }

        // View Data
        public List<PicklistRow> PicklistRows { get; set; } = new();
        public List<PicklistHeaderRow> PicklistHeaderRows { get; set; } = new();
        public int TotalQty => PicklistRows.Sum(x => x.UsedQty);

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
            PicklistRows = ds.Tables[0].AsEnumerable().Select(row => new PicklistRow
            {
                DeliveryNo = row["DELIVERY_NO"].ToString(),
                BinLocation = row["BIN_LOCATION"].ToString(),
                ItemCode = row["ITEM_CODE"].ToString(),
                UsedQty = Convert.ToInt32(row["USED_QTY"]),
                Description = row["DESCRIPTION"].ToString(),
                Material = row["MATERIAL"].ToString()
                /*Style = row["STYLEDESCRIPTION"].ToString(),
                Gender = row["GENDER"].ToString(),
                Size = row["SIZE"].ToString(),
                Season = row["MAINSEASON"].ToString(),
                Color = row["COLOR"].ToString()*/
            }).ToList();

            // Header rows
            PicklistHeaderRows = ds.Tables[1].AsEnumerable().Select(row => new PicklistHeaderRow
            {
                ObdNo = row["OBDNO"].ToString(),
                Party = row["PARTY"].ToString(),
                Date = row["DT"].ToString(),
                LocationParty = row["LOCATION_PARTY"].ToString(),
                RecNo = row["REC_NO"].ToString()
            }).ToList();
        }

        private bool TryParseResetData()
        {
            var resetParts = ResetHelper?.Split("X1E93ujkq");
            var signatureParts = Signature?.Split("L935Wm");

            if (resetParts?.Length < 2 || signatureParts?.Length < 5)
                return false;

            RegistrationDetailId = resetParts[1];
            QueryTypeId = signatureParts[0];
            FromDate = signatureParts[1];
            ToDate = signatureParts[2];
            LocationId = int.Parse(signatureParts[3]);
            RecordId = signatureParts[4];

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
            using var cmd = new SqlCommand("WMS_Picklist_Get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@QueryType", QueryTypeId);
            cmd.Parameters.AddWithValue("@LocaionID", LocationId);
            cmd.Parameters.AddWithValue("@FromDate", FromDate);
            cmd.Parameters.AddWithValue("@ToDate", ToDate);
            cmd.Parameters.AddWithValue("@StausID", "");
            cmd.Parameters.AddWithValue("@ID", RecordId);
            cmd.Parameters.AddWithValue("@SEARCH", "");
            cmd.Parameters.AddWithValue("@BinLocation", "");

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(ds);

            return ds;
        }

        public class PicklistRow
        {
           
            public string BinLocation { get; set; }
            public string DeliveryNo { get; set; }
            public string ItemCode { get; set; }
            public int UsedQty { get; set; }
            public string Description { get; set; }
           public string Material { get; set; }
           
            /*  public string Style { get; set; }
              public string Gender { get; set; }
              public string Size { get; set; }
              public string Season { get; set; }
              public string Color { get; set; }*/
        }

        public class PicklistHeaderRow
        {
            public string ObdNo { get; set; }
            public string Party { get; set; }
            public string Date { get; set; }
            public string LocationParty { get; set; }
            public string RecNo { get; set; }
        }
    }
}
