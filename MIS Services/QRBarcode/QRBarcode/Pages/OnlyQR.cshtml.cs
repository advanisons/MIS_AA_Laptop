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
    public class OnlyQRModel : PageModel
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

        public OnlyQRModel(IConfiguration configuration)
        {
            _configuration = configuration;

        }
        [BindProperty(SupportsGet = true)]
        public string registrationid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyid { get; set; }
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

        public string fullproductname { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col1 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col2 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col3 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col4 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col5 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col6 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col7 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col8 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col9 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col10 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col11 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col12 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col13 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col14 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col15 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col16 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col17 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col18 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col19 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string col20 { get; set; }
        [BindProperty(SupportsGet = true)]

        public string jobledgeridd { get; set; }
        [BindProperty(SupportsGet = true)]

        public string locationidd { get; set; }
        [BindProperty(SupportsGet = true)]

        public string acyear { get; set; }
        [BindProperty(SupportsGet = true)]

        public string datee { get; set; }
        [BindProperty(SupportsGet = true)]

        public string productid { get; set; }
        [BindProperty(SupportsGet = true)]

        public string rectypeid { get; set; }
        [BindProperty(SupportsGet = true)]

        public string recordid { get; set; }
        [BindProperty(SupportsGet = true)]

        public string receivedqty { get; set; }
        [BindProperty(SupportsGet = true)]

        public string issueqty { get; set; }
        [BindProperty(SupportsGet = true)]

        public string receivedqtyvalue { get; set; }
        [BindProperty(SupportsGet = true)]

        public string issueqtyvalue { get; set; }
        [BindProperty(SupportsGet = true)]

        public string accid { get; set; }
        [BindProperty(SupportsGet = true)]

        public string refno { get; set; }
        [BindProperty(SupportsGet = true)]

        public string userid { get; set; }
        [BindProperty(SupportsGet = true)]

        public string updatedt { get; set; }
        [BindProperty(SupportsGet = true)]

        public string companyidd { get; set; }
        [BindProperty(SupportsGet = true)]

        public string agrecordid { get; set; }
        [BindProperty(SupportsGet = true)]

        public string stockuom { get; set; }
        [BindProperty(SupportsGet = true)]

        public string jobtypeid { get; set; }
        [BindProperty(SupportsGet = true)]

        public string qrnoo { get; set; }
        [BindProperty(SupportsGet = true)]

        public string qrseries { get; set; }
        [BindProperty(SupportsGet = true)]

        public string type { get; set; }
        [BindProperty(SupportsGet = true)]

        public string opt { get; set; }
        [BindProperty(SupportsGet = true)]

        public string grade { get; set; }
        [BindProperty(SupportsGet = true)]

        public string moc { get; set; }
        [BindProperty(SupportsGet = true)]

        public string deleteflag { get; set; }
        [BindProperty(SupportsGet = true)]

        public string tc_no { get; set; }
        [BindProperty(SupportsGet = true)]

        public string tc_grp_no { get; set; }
        [BindProperty(SupportsGet = true)]

        public string tcno { get; set; }
        [BindProperty(SupportsGet = true)]

        public string tcgrpno { get; set; }
        [BindProperty(SupportsGet = true)]

        public string printtypee { get; set; }
        [BindProperty(SupportsGet = true)]

        public string isboxcreated { get; set; }
        [BindProperty(SupportsGet = true)]

        public string tccreateddt { get; set; }
        [BindProperty(SupportsGet = true)]

        public string isstickerprint { get; set; }
        [BindProperty(SupportsGet = true)]

        public string tcgenerated { get; set; }
        [BindProperty(SupportsGet = true)]

        public string jfid { get; set; }
        [BindProperty(SupportsGet = true)]

        public string username { get; set; }
        [BindProperty(SupportsGet = true)]

        public string downto { get; set; }
        [BindProperty(SupportsGet = true)]

        public string rev { get; set; }
        [BindProperty(SupportsGet = true)]

        public string newqr { get; set; }

        [BindProperty(SupportsGet = true)]

        public string typee { get; set; }



        [BindProperty(SupportsGet = true)]

        public string record_id { get; set; }

        [BindProperty(SupportsGet = true)]

        public string product { get; set; }

        [BindProperty(SupportsGet = true)]

        public string prdcode { get; set; }

        [BindProperty(SupportsGet = true)]

        public string totalqty { get; set; }

        [BindProperty(SupportsGet = true)]
        public string hsncode { get; set; }

        [BindProperty(SupportsGet = true)]
        public string taxlegderid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string taxname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string taxrate { get; set; }

        [BindProperty(SupportsGet = true)]
        public string isinventoryitem { get; set; }

        [BindProperty(SupportsGet = true)]
        public string measure { get; set; }

        [BindProperty(SupportsGet = true)]
        public string conversion_factor { get; set; }

        [BindProperty(SupportsGet = true)]
        //public string jobtypeid { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string moc { get; set; }

        //[BindProperty(SupportsGet = true)]
        public string brandid { get; set; }

        [BindProperty(SupportsGet = true)]
        //public string type { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string opt { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string grade { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string newqr { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string accid { get; set; }

        //[BindProperty(SupportsGet = true)]
        public string accname { get; set; }

        [BindProperty(SupportsGet = true)]
        //public string tcno { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string tcgrpno { get; set; }

        //[BindProperty(SupportsGet = true)]
        public string invno { get; set; }

        [BindProperty(SupportsGet = true)]
        public string podate { get; set; }

        [BindProperty(SupportsGet = true)]
        public string pono { get; set; }

        [BindProperty(SupportsGet = true)]
        public string jobno { get; set; }

        [BindProperty(SupportsGet = true)]
        public string efficiency2 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string efficiency1 { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string username { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string downto { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string rev { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string qrseries { get; set; }


        public List<PicklistRow> PicklistRows { get; set; } = new();

        public List<JobCardPrintRow> JobCardPrintRows { get; set; } = new();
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
            string[] resetHelperdataArray = resethelper.Split("VaSWxOs");
            string[] signaturedataArray = signature.Split("MqI5li0");
            if (resetHelperdataArray.Length < 2)
            {
                Console.WriteLine("?? Invalid resetHelperdata format. Redirecting to Index.");
                Response.Redirect("/Error");
            }
            companyid = resetHelperdataArray[0];
            registrationid = resetHelperdataArray[1];
            tdata = signaturedataArray[0];
            qty = signaturedataArray[1];
            date = signaturedataArray[2];
            id = (signaturedataArray[3]);
            locationid = (signaturedataArray[4]);
            printtype = signaturedataArray[5];
            header = signaturedataArray[6];
            tabid = signaturedataArray[7];
            jobledgerid = signaturedataArray[8];

            from = signaturedataArray[9];
            to = signaturedataArray[10];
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
                id = "7",
                isactive = "",
                search = "",

            };
            var jsonDataa = JsonConvert.SerializeObject(requestDataa);

            var contentt = new StringContent(jsonDataa, Encoding.UTF8, "application/json");

            DataTable dtt = FetchDataFromBarCode();

            switch (tabid)
            {

                case "0":
                    var requestData = new
                    {
                        tokan = tokandata,
                        querytype = "aCtQrlm6",
                        locationid = "",
                        fromdt = "",
                        todt = "",
                        search = qty,
                        recordid = tdata,
                        jobetypeid = "",

                    };
                    var jsonData = JsonConvert.SerializeObject(requestData);

                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                    var dss = FetchDataFromPrint();

                    //if (type.Contains("FLANGE TYPE"))
                    //{
                    //    typee = type.Replace("FLANGE TYPE", "F").Trim();
                    //}
                    //else
                    //{
                    //    typee = type.Replace("BOX TYPE", "B").Trim();
                    //}
                    if (dss.Tables[0].Rows.Count == 0)
                    {
                        Response.Redirect("/Error");
                        return;
                    }



                    foreach (DataRow row in dss.Tables[0].Rows)
                    {
                        string[] _tempdata = Convert.ToString(row["DOWNTO"]).Split(" ");
                        string _tdata2 = "";
                        for (int x = 0; x < _tempdata.Length; x++)
                        {
                            if (x == 0)
                            {
                                _tdata2 = Regex.Replace(_tempdata[x], "[^0-9.]", "");
                            }
                            else
                            {
                                _tdata2 = _tdata2 + " " + Regex.Replace(_tempdata[x], "[^0-9.]", "");
                            }
                        }
                        _tdata2 = Regex.Replace(_tdata2, @"\s+", " ").Trim();

                        JobCardPrintRows.Add(new JobCardPrintRow
                        {
                            jfid = Convert.ToString(row["JFID"]),
                            record_id = Convert.ToString(row["RECORD_ID"]),
                            productid = Convert.ToString(row["PRODUCTID"]),
                            fullproductname = Convert.ToString(row["FULLPRODUCTNAME"]),
                            col1 = Convert.ToString(row["COL_1"]),
                            col2 = Convert.ToString(row["COL_2"]),
                            col3 = Convert.ToString(row["COL_3"]),
                            col4 = Convert.ToString(row["COL_4"]),
                            col5 = Convert.ToString(row["COL_5"]),
                            col6 = Convert.ToString(row["COL_6"]),
                            col7 = Convert.ToString(row["COL_7"]),
                            col8 = Convert.ToString(row["COL_8"]),
                            col9 = Convert.ToString(row["COL_9"]),
                            col10 = Convert.ToString(row["COL_10"]),
                            col11 = Convert.ToString(row["COL_11"]),
                            col12 = Convert.ToString(row["COL_12"]),
                            col13 = Convert.ToString(row["COL_13"]),
                            col14 = Convert.ToString(row["COL_14"]),
                            col15 = Convert.ToString(row["COL_15"]),
                            product = Convert.ToString(row["PRODUCT"]),
                            col16 = Convert.ToString(row["COL_16"]),
                            prdcode = Convert.ToString(row["PRDCODE"]),
                            col17 = Convert.ToString(row["COL_17"]),
                            col18 = Convert.ToString(row["COL_18"]),
                            col19 = Convert.ToString(row["COL_19"]),
                            col20 = Convert.ToString(row["COL_20"]),
                            qty = Convert.ToString(row["QTY"]),
                            totalqty = Convert.ToString(row["TOTALQTY"]),
                            hsncode = Convert.ToString(row["HSNCODE"]),
                            taxlegderid = Convert.ToString(row["TAXLEGDERID"]),
                            taxname = Convert.ToString(row["TAXNAME"]),
                            taxrate = Convert.ToString(row["TAXRATE"]),
                            isinventoryitem = Convert.ToString(row["ISINVENTORYITEM"]),
                            measure = Convert.ToString(row["MEASURE"]),
                            conversion_factor = Convert.ToString(row["CONVERSION_FACTOR"]),
                            jobtypeid = Convert.ToString(row["JOBTYPEID"]),
                            moc = Convert.ToString(row["MOC"]),
                            brandid = Convert.ToString(row["BRANDID"]),
                            type = Convert.ToString(row["TYPE"]),
                            opt = Convert.ToString(row["OPT"]),
                            grade = Convert.ToString(row["GRADE"]),
                            newqr = Convert.ToString(row["NEW_QR"]),
                            accid = Convert.ToString(row["ACC_ID"]),
                            accname = Convert.ToString(row["ACC_NAME"]),
                            tcno = Convert.ToString(row["TC_NO"]),
                            tcgrpno = Convert.ToString(row["TC_GRP_NO"]),
                            invno = Convert.ToString(row["INVOICE_NO"]),
                            podate = Convert.ToString(row["REF_DT"]),
                            pono = Convert.ToString(row["REF_NO"]),
                            jobno = Convert.ToString(row["JOB_NO"]),
                            refno = Convert.ToString(row["REFNO"]),
                            qrno = Convert.ToString(row["QR_NO"]),
                            username = Convert.ToString(row["USERNAME"]),
                            downto = _tdata2,
                            rev = Convert.ToString(row["REV_NO"]),
                            qrseries = Convert.ToString(row["QR_SERIES"])

                        });
                    }

                    break;
                case "1":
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

                    var dat = FetchDataFromReprint();

                    //if (type.Contains("FLANGE TYPE"))
                    //{
                    //    typee = type.Replace("FLANGE TYPE", "F").Trim();
                    //}
                    //else
                    //{
                    //    typee = type.Replace("BOX TYPE", "B").Trim();
                    //}
                    if (dat.Tables[0].Rows.Count == 0)
                    {
                        Response.Redirect("/Error");
                        return;
                    }
                    PicklistRows = dat.Tables[0].AsEnumerable().Select(row => new PicklistRow
                    {

                        fullproductname = row["FULLPRODUCTNAME"].ToString(),
                        col1 = row["COL_1"].ToString(),
                        col2 = row["COL_2"].ToString(),
                        col3 = row["COL_3"].ToString(),
                        col4 = row["COL_4"].ToString(),
                        col5 = row["COL_5"].ToString(),
                        col6 = row["COL_6"].ToString(),
                        col7 = row["COL_7"].ToString(),
                        col8 = row["COL_8"].ToString(),
                        col9 = row["COL_9"].ToString(),
                        col10 = row["COL_10"].ToString(),
                        col11 = row["COL_11"].ToString(),
                        col12 = row["COL_12"].ToString(),
                        col13 = row["COL_13"].ToString(),
                        col14 = row["COL_14"].ToString(),
                        col15 = row["COL_15"].ToString(),
                        col16 = row["COL_16"].ToString(),
                        col17 = row["COL_17"].ToString(),
                        col18 = row["COL_18"].ToString(),
                        col19 = row["COL_19"].ToString(),
                        col20 = row["COL_20"].ToString(),
                        jobledgeridd = row["JOBLEDGERID"].ToString(),
                        locationidd = row["LOCATIONID"].ToString(),
                        acyear = row["ACYEAR"].ToString(),
                        date = row["DT"].ToString(),
                        productid = row["PRODUCTID"].ToString(),
                        rectypeid = row["REC_TYPEID"].ToString(),
                        recordid = row["RECORD_ID"].ToString(),
                        receivedqty = row["RECEIVEDQTY"].ToString(),
                        issueqty = row["ISSUEQTY"].ToString(),
                        receivedqtyvalue = row["RECEIVEDQTYVALUE"].ToString(),
                        issueqtyvalue = row["ISSUEQTYVALUE"].ToString(),
                        accid = row["ACC_ID"].ToString(),
                        refno = row["REFNO"].ToString(),
                        userid = row["USERID"].ToString(),
                        updatedt = row["UPDATEDT"].ToString(),
                        companyidd = row["COMPANYID"].ToString(),
                        agrecordid = row["AGRECORD_ID"].ToString(),
                        stockuom = row["STOCK_UOM"].ToString(),
                        jobtypeid = row["JOBTYPEID"].ToString(),
                        qrnoo = row["QR_NO"].ToString(),
                        qrseries = row["QR_SERIES"].ToString(),
                        type = row["TYPE"].ToString(),
                        opt = row["OPT"].ToString(),
                        grade = row["GRADE"].ToString(),
                        moc = row["MOC"].ToString(),
                        deleteflag = row["DELETEFLAG"].ToString(),
                        tc_no = row["TC_NO"].ToString(),
                        tc_grp_no = row["TC_GRP_NO"].ToString(),
                        tcno = row["TCNO"].ToString(),
                        tcgrpno = row["TCGRPNO"].ToString(),
                        printtypee = row["PRINT_TYPE"].ToString(),
                        isboxcreated = row["ISBOX_CREATED"].ToString(),
                        tccreateddt = row["TC_CREATEDDT"].ToString(),
                        isstickerprint = row["IS_STICKERPRINT"].ToString(),
                        tcgenerated = row["TC_GENERATED"].ToString(),
                        jfid = row["JFID"].ToString(),
                        username = row["USERNAME"].ToString(),
                        downto = row["DOWNTO"].ToString(),
                        rev = row["REV_NO"].ToString(),
                        newqr = row["NEW_QR"].ToString()


                    }).ToList();
                    break;


            }
            if (dtt.Rows.Count == 0)
            {
                Response.Redirect("/Error");
                return;
            }







        }

        private DataSet FetchDataFromReprint()
        {
            var ds = new DataSet();
            var connStr = _configuration.GetConnectionString(tokandata);

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("FA_Stickers_Get", conn)) // Replace with your stored procedure name
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QueryType", "Z9Jz27h5");
                cmd.Parameters.AddWithValue("@LocaionID", locationid);
                cmd.Parameters.AddWithValue("@FromDate", "");
                cmd.Parameters.AddWithValue("@ToDate", "");
                cmd.Parameters.AddWithValue("@Search", prefix);
                cmd.Parameters.AddWithValue("@Recordid", QrNos);
                cmd.Parameters.AddWithValue("@Jobtypeid", tdata);


                using var adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds);

                return ds;
            }
        }


        public class PicklistRow
        {
            public string fullproductname { get; set; }
            public string col1 { get; set; }
            public string col2 { get; set; }
            public string col3 { get; set; }
            public string col4 { get; set; }
            public string col5 { get; set; }
            public string col6 { get; set; }
            public string col7 { get; set; }
            public string col8 { get; set; }
            public string col9 { get; set; }
            public string col10 { get; set; }
            public string col11 { get; set; }
            public string col12 { get; set; }
            public string col13 { get; set; }
            public string col14 { get; set; }
            public string col15 { get; set; }
            public string col16 { get; set; }
            public string col17 { get; set; }
            public string col18 { get; set; }
            public string col19 { get; set; }
            public string col20 { get; set; }
            public string jobledgeridd { get; set; }
            public string locationidd { get; set; }
            public string acyear { get; set; }
            public string date { get; set; }
            public string productid { get; set; }
            public string rectypeid { get; set; }
            public string recordid { get; set; }
            public string receivedqty { get; set; }
            public string issueqty { get; set; }
            public string receivedqtyvalue { get; set; }
            public string issueqtyvalue { get; set; }
            public string accid { get; set; }
            public string refno { get; set; }
            public string userid { get; set; }
            public string updatedt { get; set; }
            public string companyidd { get; set; }
            public string agrecordid { get; set; }
            public string stockuom { get; set; }
            public string jobtypeid { get; set; }
            public string qrnoo { get; set; }
            public string qrseries { get; set; }
            public string type { get; set; }
            public string opt { get; set; }
            public string grade { get; set; }
            public string moc { get; set; }
            public string deleteflag { get; set; }
            public string tc_no { get; set; }
            public string tc_grp_no { get; set; }
            public string tcno { get; set; }
            public string tcgrpno { get; set; }
            public string printtypee { get; set; }
            public string isboxcreated { get; set; }
            public string tccreateddt { get; set; }
            public string isstickerprint { get; set; }
            public string tcgenerated { get; set; }
            public string jfid { get; set; }
            public string username { get; set; }
            public string downto { get; set; }
            public string rev { get; set; }
            public string newqr { get; set; }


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
                cmdd.Parameters.AddWithValue("@Id", "7");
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



        private DataSet FetchDataFromPrint()
        {
            var dss = new DataSet();
            string connectionString = _configuration.GetConnectionString(tokandata);

            using (SqlConnection conan = new SqlConnection(connectionString))
            using (SqlCommand cmmd = new SqlCommand("FA_Stickers_Get", conan)) // Replace with your stored procedure name
            {
                cmmd.CommandType = CommandType.StoredProcedure;
                cmmd.Parameters.AddWithValue("@QueryType", "aCtQrlm6");
                cmmd.Parameters.AddWithValue("@LocaionID", "");
                cmmd.Parameters.AddWithValue("@FromDate", "");
                cmmd.Parameters.AddWithValue("@ToDate", "");
                cmmd.Parameters.AddWithValue("@Search", qty);
                cmmd.Parameters.AddWithValue("@Recordid", tdata);
                cmmd.Parameters.AddWithValue("@Jobtypeid", "");

                using var adapter = new SqlDataAdapter(cmmd);
                adapter.Fill(dss);


                return dss;
            }
        }

        public class JobCardPrintRow
        {
            public string jfid { get; set; }
            public string record_id { get; set; }
            public string productid { get; set; }
            public string fullproductname { get; set; }
            public string col1 { get; set; }
            public string col2 { get; set; }
            public string col3 { get; set; }
            public string col4 { get; set; }
            public string col5 { get; set; }
            public string col6 { get; set; }
            public string col7 { get; set; }
            public string col8 { get; set; }
            public string col9 { get; set; }
            public string col10 { get; set; }
            public string col11 { get; set; }
            public string col12 { get; set; }
            public string col13 { get; set; }
            public string col14 { get; set; }
            public string col15 { get; set; }
            public string col16 { get; set; }
            public string prdcode { get; set; }
            public string col17 { get; set; }
            public string col18 { get; set; }
            public string col19 { get; set; }
            public string col20 { get; set; }
            public string qty { get; set; }
            public string totalqty { get; set; }
            public string hsncode { get; set; }
            public string taxlegderid { get; set; }
            public string taxname { get; set; }
            public string taxrate { get; set; }
            public string isinventoryitem { get; set; }
            public string measure { get; set; }
            public string conversion_factor { get; set; }
            public string jobtypeid { get; set; }
            public string moc { get; set; }
            public string brandid { get; set; }
            public string type { get; set; }
            public string opt { get; set; }
            public string grade { get; set; }
            public string newqr { get; set; }
            public string accid { get; set; }
            public string accname { get; set; }
            public string tcno { get; set; }
            public string tcgrpno { get; set; }
            public string invno { get; set; }
            public string podate { get; set; }
            public string pono { get; set; }
            public string jobno { get; set; }
            public string refno { get; set; }
            public string qrno { get; set; }
            public string username { get; set; }
            public string downto { get; set; }
            public string rev { get; set; }
            public string qrseries { get; set; }
            public string product { get; set; }
        }

    }
}