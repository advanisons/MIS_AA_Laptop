using clib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;
using System.Text;
using System.Drawing;
using System.IO;
using Microsoft.AspNetCore.SignalR;
using System.Numerics;

namespace QRBarcode.Pages
{
    public class DamperStickerModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private clib.Clib _clib;

        string svalue = "";
        string tokandata;
        string prefix = "";
        string QrNos = "";
        int toNumber = 0;
        int fromNumber = 0;
        public string resethelper { get; set; }
        public string qb { get; set; }
        public string signature { get; set; }

        public DamperStickerModel(IConfiguration configuration)
        {
            _configuration = configuration;

        }
        [BindProperty(SupportsGet = true)]
        public string registrationid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyid { get; set; }
        [BindProperty(SupportsGet = true)]
        public string querytypeid { get; set; }
        [BindProperty(SupportsGet = true)]

        public string acyear { get; set; }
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

        [BindProperty(SupportsGet = true)]
        public string tid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string tname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string labelcount { get; set; }

        [BindProperty(SupportsGet = true)]
        public string font_family { get; set; }

        [BindProperty(SupportsGet = true)]
        public string font_size1 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string font_weight1 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string font_size2 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string font_weight2 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string font_size3 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string font_weight3 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string line_height1 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string line_height2 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string line_height3 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string text_wrap { get; set; }

        [BindProperty(SupportsGet = true)]
        public string padding_top { get; set; }

        [BindProperty(SupportsGet = true)]
        public string padding_bottom { get; set; }

        [BindProperty(SupportsGet = true)]
        public string padding_left { get; set; }

        [BindProperty(SupportsGet = true)]
        public string padding_right { get; set; }

        [BindProperty(SupportsGet = true)]
        public string margin_left { get; set; }

        [BindProperty(SupportsGet = true)]
        public string margin_right { get; set; }

        [BindProperty(SupportsGet = true)]
        public string margin_top { get; set; }

        [BindProperty(SupportsGet = true)]
        public string margin_bottom { get; set; }

        [BindProperty(SupportsGet = true)]
        public string label_width_value { get; set; }

        [BindProperty(SupportsGet = true)]
        public string label_height_value { get; set; }

        [BindProperty(SupportsGet = true)]
        public string page_height_value { get; set; }

        [BindProperty(SupportsGet = true)]
        public string page_width_value { get; set; }

        [BindProperty(SupportsGet = true)]
        public string showicon { get; set; }

        [BindProperty(SupportsGet = true)]
        public string isactive { get; set; }

        [BindProperty(SupportsGet = true)]
        public string pdiid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string accid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string pono { get; set; }

        [BindProperty(SupportsGet = true)]
        public string partno { get; set; }

        [BindProperty(SupportsGet = true)]
        public string refdt { get; set; }

        [BindProperty(SupportsGet = true)]
        public string size { get; set; }

        [BindProperty(SupportsGet = true)]
        public string srno { get; set; }

        [BindProperty(SupportsGet = true)]
        public string revno { get; set; }

        [BindProperty(SupportsGet = true)]
        public string invoiceno { get; set; }

        [BindProperty(SupportsGet = true)]
        public string inspectedby { get; set; }

        [BindProperty(SupportsGet = true)]
        public string approvedby { get; set; }

        [BindProperty(SupportsGet = true)]
        public string pdipath { get; set; }

        [BindProperty(SupportsGet = true)]
        public string accname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string pditype { get; set; }

        [BindProperty(SupportsGet = true)]
        public string recordname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string tcpath { get; set; }

        [BindProperty(SupportsGet = true)]
        public string tcpath1 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string tcpath2 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string tcpath3 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string tcpath4 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string tcpath5 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string tcpath6 { get; set; }
        public List<PDIlistRow> PDIlistRows { get; set; } = new();

  
        public void OnGet()
        {
            //resethelper = TempData["resethelper"] as string;
            //qb = TempData["qb"] as string;
            //signature = TempData["signature"] as string;

            resethelper = HttpContext.Session.GetString("resethelper");
            qb = HttpContext.Session.GetString("qb");
            signature = HttpContext.Session.GetString("signature");

            List<int> QrSeries = new List<int>();
            // Split the resetHelperdata
            string[] resetHelperdataArray = resethelper.Split("oI4OVdL");
            string[] signaturedataArray = signature.Split("RwGy6Dm");
            if (resetHelperdataArray.Length < 2)
            {
                Console.WriteLine("?? Invalid resetHelperdata format. Redirecting to Index.");
                Response.Redirect("/Error");
            }
            companyid = resetHelperdataArray[0];
            registrationid = resetHelperdataArray[1];
            querytypeid = signaturedataArray[0];
            

            from = signaturedataArray[1];
            to = signaturedataArray[2];
            acyear = signaturedataArray[3];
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
                // You can now safely use prefix, fromNumber, toNumber
            }
            else
            {
                from = "-";
                to = "-";
            }

            //from = (signaturedataArray[9]);
            //to =(signaturedataArray[10]);
            //string _from = from;
            //string _to = to;

            //string[] fromParts = _from.Split('-');
            // prefix = fromParts[0];
            //int fromNumber = int.Parse(fromParts[1]);

            //string[] toParts = _to.Split('-');
            //int toNumber = int.Parse(toParts[1]);





            _clib = new Clib(_configuration.GetConnectionString("serverConnection"));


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
                querytype = "1",
                id = "6",
                isactive = "",
                search = "",

            };
            var jsonDataa = JsonConvert.SerializeObject(requestDataa);

            var contentt = new StringContent(jsonDataa, Encoding.UTF8, "application/json");

            DataTable dtt = FetchDataFromBarCode();

         
            
            if (dtt.Rows.Count == 0)
            {
                Response.Redirect("/Error");
                return;
            }

            
                var requestDatta = new
                {
                    tokan = tokandata,
                    querytype = "",
                    locationid = locationid,
                    fromdt = "",
                    todt = "",
                    search = prefix,
                    recordid = QrNos,
                    jobetypeid = "",

                };
                var jsonDatta = JsonConvert.SerializeObject(requestDatta);

                var contennt = new StringContent(jsonDatta, Encoding.UTF8, "application/json");

            var dat = FetchDataFromPDI();

               
               




            if (dat.Tables[0].Rows.Count == 0)
            {
                Response.Redirect("/Error");
                return;
            }
            PDIlistRows = dat.Tables[0].AsEnumerable().Select(row => new PDIlistRow
            {

                pdiid = row["PDI_ID"].ToString(),
                accid = row["ACC_ID"].ToString(),
                pono = row["PO_NO"].ToString(),
                partno = row["PART_NO"].ToString(),
                refdt = row["REF_DT"].ToString(),
                size = row["SIZE"].ToString(),
                srno = row["SR_NO"].ToString(),
                revno = row["REV_NO"].ToString(),
                invoiceno = row["INVOICE_NO"].ToString(),
                inspectedby = row["INSPECTED_BY"].ToString(),
                approvedby = row["APPROVED_BY"].ToString(),
                pdipath = row["PDI_PATH"].ToString(),
                accname = row["ACC_NAME"].ToString(),
                pditype = row["PDI_TYPEID"].ToString(),
                recordname = row["RECORD_NAME"].ToString(),
                tcpath = row["TC_PATH"].ToString(),
                tcpath1 = row["TC_PATH1"].ToString(),
                tcpath2 = row["TC_PATH2"].ToString(),
                tcpath3 = row["TC_PATH3"].ToString(),
                tcpath4 = row["TC_PATH4"].ToString(),
                tcpath5 = row["TC_PATH5"].ToString(),
                tcpath6 = row["TC_PATH6"].ToString(),



            }).ToList();
      




        }

      



        private DataTable FetchDataFromBarCode()
        {
            DataTable dtt = new DataTable();
            string connectionString = _configuration.GetConnectionString(tokandata);

            using (SqlConnection connn = new SqlConnection(connectionString))
            using (SqlCommand cmdd = new SqlCommand("Barcodeprint_Get", connn)) // Replace with your stored procedure name
            {

                cmdd.CommandType = CommandType.StoredProcedure;
                cmdd.Parameters.AddWithValue("@QueryType", "1");
                cmdd.Parameters.AddWithValue("@Id", "6");
                cmdd.Parameters.AddWithValue("@Isactive", "");
                cmdd.Parameters.AddWithValue("@search", "");

                using (SqlDataAdapter daa = new SqlDataAdapter(cmdd))
                {
                    daa.Fill(dtt);


                }
            }

            foreach (DataRow rows in dtt.Rows)
            {

                tid = Convert.ToString(rows["BARCODE_TAMPLATE_ID"]);
                tname = Convert.ToString(rows["TAMPLATE_NAME"]);
                labelcount = Convert.ToString(rows["LABEL_COUNT"]);
                font_family = Convert.ToString(rows["FONT_FAMILY"]);
                font_size1 = Convert.ToString(rows["FONT_SIZE_1"]);
                font_weight1 = Convert.ToString(rows["FONT_WEIGHT_1"]);
                font_size2 = Convert.ToString(rows["FONT_SIZE_2"]);
                font_weight2 = Convert.ToString(rows["FONT_WEIGHT_2"]);
                font_size3 = Convert.ToString(rows["FONT_SIZE_3"]);
                font_weight3 = Convert.ToString(rows["FONT_WEIGHT_3"]);
                line_height1 = Convert.ToString(rows["LINE_HEIGHT_1"]);
                line_height2 = Convert.ToString(rows["LINE_HEIGHT_2"]);
                line_height3 = Convert.ToString(rows["LINE_HEIGHT_3"]);
                text_wrap = Convert.ToString(rows["TEXT_WRAP"]);
                padding_top = Convert.ToString(rows["PADDING_TOP"]);
                padding_bottom = Convert.ToString(rows["PADDING_BOTTOM"]);
                padding_left = Convert.ToString(rows["PADDING_LEFT"]);
                padding_right = Convert.ToString(rows["PADDING_RIGHT"]);
                margin_left = Convert.ToString(rows["MARGIN_LEFT"]);
                margin_right = Convert.ToString(rows["MARGIN_RIGHT"]);
                margin_top = Convert.ToString(rows["MARGIN_TOP"]);
                margin_bottom = Convert.ToString(rows["MARGIN_BOTTOM"]);
                label_width_value = Convert.ToString(rows["LABEL_HEIGHT_VALUE"]);
                label_height_value = Convert.ToString(rows["LABEL_WIDTH_VALUE"]);
                page_height_value = Convert.ToString(rows["PAGE_HEIGHT_VALUE"]);
                page_width_value = Convert.ToString(rows["PAGE_WIDTH_VALUE"]);
                showicon = Convert.ToString(rows["SHOW_IMG"]);
                isactive = Convert.ToString(rows["ISACTIVE"]);



            }
            return dtt;

        }



        private DataSet FetchDataFromPDI()
        {
            var dat = new DataSet();
            string connectionString = _configuration.GetConnectionString(tokandata);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("PDI_Data_Get", conn)) // Replace with your stored procedure name
            {


                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QueryType", "7RULf6z3");
                cmd.Parameters.AddWithValue("@LocaionID", "");
                cmd.Parameters.AddWithValue("@Fromdate", "");
                cmd.Parameters.AddWithValue("@Todate", "");
                cmd.Parameters.AddWithValue("@Search", acyear);
                cmd.Parameters.AddWithValue("@Recordid", QrNos);
                cmd.Parameters.AddWithValue("@ID", "");

                using var adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dat);

                return dat;
            }
            }

             public class PDIlistRow
        {
            public string pdiid { get; set; }
            public string accid { get; set; }
            public string pono { get; set; }
            public string partno { get; set; }
            public string refdt { get; set; }
            public string size { get; set; }
            public string srno { get; set; }
            public string revno { get; set; }
            public string invoiceno { get; set; }
            public string inspectedby { get; set; }
            public string approvedby { get; set; }
            public string pdipath { get; set; }
            public string accname { get; set; }
            public string pditype { get; set; }
            public string recordname { get; set; }
            public string tcpath { get; set; }
            public string tcpath1 { get; set; }
            public string tcpath2 { get; set; }
            public string tcpath3 { get; set; }
            public string tcpath4 { get; set; }
            public string tcpath5 { get; set; }
            public string tcpath6 { get; set; }
        }


          

        

    }
}