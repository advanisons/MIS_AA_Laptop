using clib;
using dataclass;
using globalservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Net.Mail;
using System.Net;
using System.Text.Json.Nodes;
using rptech.Model;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using rptech.Param;
using System.Xml.Linq;

namespace rptech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderLoadingController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}

        [HttpPost]
        [Route("InsOrderLoading")]
        public async Task<IActionResult> InsertOrderLoading([FromForm] OrderLoadingDto dto, [FromForm] IFormFile image)
        {
                string SuccessFlag = "F";
                string _Locationid = "";
                string _Acyear = "";
                string _Recordid = "";
                DateTime _invdt;
                string fileNameEventFfile = "";
                DateTime df;
                DateTime dt;
                string _NewTrnno = "";
                string folderNameEventFImg = "";
                string CompletIMGid = "";
                string COMPLAINFid = "";
                string COMPLAINHid = "";
                String _Return = "";
                string _AssetUserEmail = "";
                string Color = "";
                DataTable insertedRows = new DataTable();
                string json = "";
                string uniqueFileName = string.Empty;
                var formCollection = await Request.ReadFormAsync();
                string _tokan = Convert.ToString(formCollection["tokan"]);
                Helper.Dal _dal = new Helper.Dal();
                clib.Clib _clib = new Clib(_dal.GetConnectionString(_tokan));
                _clib = new Clib(_dal.GetConnectionString(_tokan));
                 globalservices.CommanClass _cc = new CommanClass();

                try
                {
                   
                    string _Source = Convert.ToString(formCollection["Source"]);
                    string _CompanyCode = Convert.ToString(formCollection["CompanyCode"]);

                    //string _attachment = uniqueFileName;
                    string _jason = Convert.ToString(formCollection["Data"]);
                    //string _userid = Convert.ToString(formCollection["userid"]);
                   
                    //string _remark = Convert.ToString(formCollection["Remark"]);

                    JArray jsonArray = JArray.Parse(_jason);
                    foreach (JObject item in jsonArray)
                    {
                        if (item["CONTRACT_DATE"] != null)
                        {
                            if (DateTime.TryParseExact(item["CONTRACT_DATE"].ToString(), "dd-MM-yyyy",
                                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateValue))
                            {
                                item["CONTRACT_DATE"] = dateValue.ToString("yyyy-MM-dd");
                            }
                        }
                        if (item["REQUIRED_DILI_DATE"] != null)
                        {
                            if (DateTime.TryParseExact(item["REQUIRED_DILI_DATE"].ToString(), "dd-MM-yyyy",
                                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateValue))
                            {
                                item["REQUIRED_DILI_DATE"] = dateValue.ToString("yyyy-MM-dd");
                            }
                        }
                        // Repeat for other date columns
                    }

                    JsonNode jasonNode = JsonNode.Parse(_jason);
                    //DataTable datatable = JsonConvert.DeserializeObject<DataTable>(_jason);
                    DataTable datatable = jsonArray.ToObject<DataTable>();
                    string connectionString = _dal.GetConnectionString(_tokan);

                    _clib = new Clib(connectionString);
                    _clib.Connect();
                    _clib.Begin();

                    // Step 3: Execute a stored procedure and get a new record ID if available
                    DataSet dsRecordId = _clib.ExecuteProcedures("SeqVal", "OrderLoading_SEQ");
                    bool condition = dsRecordId.Tables[0].Rows.Count > 0;

                    if (!condition)
                    {
                        _clib.RollBack();
                        //Console.WriteLine("Transaction rolled back due to failed condition.");
                        //break;
                    }

                    string purgroup = datatable.Rows[0]["Purchasing_Group"].ToString().Trim();
                    DataClass oDbUtilS = new DataClass();
                    oDbUtilS.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "9");
                    oDbUtilS.AddParameters("@CompanyCode", DBUtilDBType.Varchar, DBUtilDirection.In, 60, _CompanyCode);
                    oDbUtilS.AddParameters("@PurGroup", DBUtilDBType.Varchar, DBUtilDirection.In, 60, purgroup);

                    DataSet dss = new DataSet();
                    dss = oDbUtilS.Execute_StoreProc_DataSet("OrderLoding", _dal.GetConnectionString(_tokan));
                    if (dss != null && dss.Tables.Count > 0 && dss.Tables[0].Rows.Count > 0)
                    {
                        // ✅ DataSet is NOT empty — has data
                        // Handle your logic here
                        string ShipToLocation = dss.Tables[0].Rows[0]["SHIP_TO_LOCATION"].ToString().Trim();
                        //datatable.AsEnumerable().ToList().ForEach(r => r["Rashi_Branch_Ship_to"] = ShipToLocation);
                        //datatable.AsEnumerable().ToList().ForEach(r => r["RASHI_BRANCH_SHIP_TO"] = ShipToLocation);

                    }
                    else
                    {
                        // ❌ DataSet is empty
                        // Handle "no data" logic here
                    }

                    if (image != null && image.Length > 0)
                    {
                        string fileExt = Path.GetExtension(image.FileName);
                        uniqueFileName = $"{dto.UserId}_{_Source}_{DateTime.Now.Ticks}{fileExt}";
                        var filePath = Path.Combine("Resources", "Images\\UploadsOrderLoading\\");
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory().Replace("rptech", "rptechhome"), filePath);
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        var fullPath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var stream = new FileStream(fullPath, FileMode.OpenOrCreate))
                        {
                            await image.CopyToAsync(stream);
                        }
                    }
                    else
                    {
                        //_Return = "Image not found in request.";
                        //return BadRequest("Image not found in request.");
                    }

                    string _attachment = uniqueFileName;
                    //string _jason = Convert.ToString(formCollection["Data"]);
                    string _userid = Convert.ToString(formCollection["userid"]);
                    string _remark = Convert.ToString(formCollection["Remark"]);

                    // If the condition is met, proceed with the main transaction
                    _Recordid = Convert.ToString(dsRecordId.Tables[0].Rows[0][0]);

                    datatable.Columns.Remove("id");
                    if (_Source == "import")
                    {
                        datatable.Columns.Add("VENDOR_NAME", typeof(string));
                        datatable.Columns.Add("VENDOR_SUPP_LOCATION", typeof(string));
                        datatable.Columns.Add("RASHI_PAT_CODE", typeof(string));
                        datatable.Columns.Add("VENDOR_PART_CODE", typeof(string));
                        datatable.Columns.Add("VALUATION_TYPE", typeof(string));
                        datatable.Columns.Add("RASHI_BRANCH_BILL_TO", typeof(string));
                        datatable.Columns.Add("RASHI_BRANCH_SHIP_TO", typeof(string));
                        datatable.Columns.Add("CONTRACT_ID", typeof(string));
                        datatable.Columns.Add("PAYMENT_TERMS", typeof(string));
                        datatable.Columns.Add("T2_PATNER_NAME", typeof(string));
                        datatable.Columns.Add("END_CUSTOMER_NAME", typeof(string));
                        datatable.Columns.Add("END_CUS_ADD", typeof(string));
                        datatable.Columns.Add("END_CUST_CITY", typeof(string));
                        datatable.Columns.Add("PIN_CODE", typeof(int));
                        datatable.Columns.Add("GSTN_NO", typeof(int));
                        datatable.Columns.Add("RDD", typeof(DateOnly));
                    }
                    else if (_Source == "local")
                    {
                        datatable.Columns.Add("BRAND_NAME", typeof(string));
                        datatable.Columns.Add("CONTRACT_DATE", typeof(DateOnly));
                        datatable.Columns.Add("PURCH_ORGANIZATION", typeof(string));
                        datatable.Columns.Add("SHIP_MODE", typeof(string));
                        datatable.Columns.Add("DESTINATION", typeof(string));
                        datatable.Columns.Add("MATERIAL", typeof(string));
                        datatable.Columns.Add("REQUIRED_DILI_DATE", typeof(DateOnly));
                        datatable.Columns.Add("QUOTATION", typeof(string));
                        datatable.Columns.Add("PARTNER_NAME", typeof(string));
                        datatable.Columns.Add("PARTNER_ADDRESS", typeof(string));
                        datatable.Columns.Add("END_CUST_NAME", typeof(string));
                        datatable.Columns.Add("END_CUST_ADDRESS", typeof(string));
                        datatable.Columns.Add("PLANT", typeof(string));
                        datatable.Columns.Add("STORAGE_LOCATION", typeof(string));
                    }

                    DataColumn userIdColumn = new DataColumn("USERID", typeof(string));
                    userIdColumn.DefaultValue = _userid;
                    datatable.Columns.Add(userIdColumn);

                    DataColumn isActiveColumn = new DataColumn("ISACTIVE", typeof(bool));
                    isActiveColumn.DefaultValue = true;
                    datatable.Columns.Add(isActiveColumn);

                    DataColumn attachmentColumn = new DataColumn("USERATTACHMENT", typeof(string));
                    attachmentColumn.DefaultValue = uniqueFileName;
                    datatable.Columns.Add(attachmentColumn);

                    DataColumn remarkColumn = new DataColumn("USERREMARK", typeof(string));
                    remarkColumn.DefaultValue = _remark;
                    datatable.Columns.Add(remarkColumn);

                    DataColumn oIdColumn = new DataColumn("ORDER_ID", typeof(string));
                    oIdColumn.DefaultValue = _Recordid;
                    datatable.Columns.Add(oIdColumn);

                    DataColumn typeILColumn = new DataColumn("TYPEIL", typeof(string));
                    typeILColumn.DefaultValue = _Source;
                    datatable.Columns.Add(typeILColumn);

                    DataColumn companyCodeColumn = new DataColumn("COMPANYCODE", typeof(string));
                    companyCodeColumn.DefaultValue = _CompanyCode;
                    datatable.Columns.Add(companyCodeColumn);

                //------------------------------------------------------------
                Console.WriteLine($"DataTable columns: {datatable.Columns.Count}");

                // Compare column names
                var sqlColumns = new List<string> { "ORDER_ID", "BRAND_NAME", "CONTRACT_DATE", "PURCH_ORGANIZATION", "PURCHASING_GROUP", "SHIP_MODE",
                "DESTINATION", "MATERIAL", "QTY", "PRICE", "REQUIRED_DILI_DATE", "QUOTATION", "PARTNER_NAME",
                "PARTNER_ADDRESS", "END_CUST_NAME", "END_CUST_ADDRESS", "PLANT", "STORAGE_LOCATION",
                "VENDOR_NAME", "VENDOR_SUPP_LOCATION", "RASHI_PAT_CODE", "VENDOR_PART_CODE", "VALUATION_TYPE",
                "RASHI_BRANCH_BILL_TO", "RASHI_BRANCH_SHIP_TO", "CONTRACT_ID", "PAYMENT_TERMS", "T2_PATNER_NAME",
                "END_CUSTOMER_NAME", "END_CUS_ADD", "END_CUST_CITY", "PIN_CODE", "GSTN_NO", "RDD",
                "TYPEIL", "USERID", "ISACTIVE", "USERATTACHMENT", "USERREMARK"};
                var missing = sqlColumns.Except(datatable.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
                if (missing.Any())
                {
                    throw new Exception($"Missing columns: {string.Join(", ", missing)}");
                }

                // 2. Process date columns
                ProcessDateColumns(datatable);

                // 3. Use SqlBulkCopy
                using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                        {
                            bulkCopy.DestinationTableName = "dbo.IMPORTLOCAL_ORDERUPLOAD";

                            // Map columns (important if names don't match exactly)
                            foreach (DataColumn column in datatable.Columns)
                            {
                                bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                            }

                            try
                            {
                                bulkCopy.WriteToServer(datatable);
                                Console.WriteLine("Bulk insert completed successfully");

                                SuccessFlag = "T";

                                DataClass oDbUtil = new DataClass();
                                oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "4");
                                oDbUtil.AddParameters("@Priority", DBUtilDBType.Integer, DBUtilDirection.In, 30, 1);

                                DataSet ds = new DataSet();
                                ds = oDbUtil.Execute_StoreProc_DataSet("OrderLoding", _dal.GetConnectionString(_tokan));

                                if (ds.Tables[0].Rows.Count == 0)
                                {
                                    SuccessFlag = "F";
                                    //_Return = "s~200~o-c-1~Email Priority not Set";
                                    _Return = _cc.Message("s", "Email Priority not Set");
                                }

                                if (SuccessFlag != "F")
                                {
                                    List<string> attachments;
                                    List<string> remarks;
                                    if (_Source == "import")
                                    {
                                    //datatable.Columns.Remove("Vendor_Name");
                                    //datatable.Columns.Remove("Vendor_Supp_Location");
                                    //datatable.Columns.Remove("Rashi_Pat_Code");
                                    //datatable.Columns.Remove("Vendor_Part_Code");
                                    //datatable.Columns.Remove("Valuation_Type");
                                    //datatable.Columns.Remove("Rashi_Branch_bill_to");
                                    //datatable.Columns.Remove("Rashi_Branch_Ship_to");
                                    //datatable.Columns.Remove("Contract_ID");
                                    //datatable.Columns.Remove("Payment_Terms");
                                    //datatable.Columns.Remove("T2_Patner_Name");
                                    //datatable.Columns.Remove("END_Customer_Name");
                                    //datatable.Columns.Remove("END_Cus_Add");
                                    //datatable.Columns.Remove("END_Cust_City");
                                    //datatable.Columns.Remove("PIN_Code");
                                    //datatable.Columns.Remove("GSTN_No");
                                    //datatable.Columns.Remove("RDD");
                                    datatable.Columns.Remove("VENDOR_NAME");
                                    datatable.Columns.Remove("VENDOR_SUPP_LOCATION");
                                    datatable.Columns.Remove("RASHI_PAT_CODE");
                                    datatable.Columns.Remove("VENDOR_PART_CODE");
                                    datatable.Columns.Remove("VALUATION_TYPE");
                                    datatable.Columns.Remove("RASHI_BRANCH_BILL_TO");
                                    datatable.Columns.Remove("RASHI_BRANCH_SHIP_TO");
                                    datatable.Columns.Remove("CONTRACT_ID");
                                    datatable.Columns.Remove("PAYMENT_TERMS");
                                    datatable.Columns.Remove("T2_PATNER_NAME");
                                    datatable.Columns.Remove("END_CUSTOMER_NAME");
                                    datatable.Columns.Remove("END_CUS_ADD");
                                    datatable.Columns.Remove("END_CUST_CITY");
                                    datatable.Columns.Remove("PIN_CODE");
                                    datatable.Columns.Remove("GSTN_NO");
                                    datatable.Columns.Remove("RDD");
                                }
                                    else if (_Source == "local")
                                    {
                                    //datatable.Columns.Remove("Brand_Name");
                                    //datatable.Columns.Remove("Contract_Date");
                                    //datatable.Columns.Remove("Purch_Organization");
                                    //datatable.Columns.Remove("Ship_Mode");
                                    //datatable.Columns.Remove("Destination");
                                    //datatable.Columns.Remove("Material");
                                    //datatable.Columns.Remove("Required_Dili_Date");
                                    //datatable.Columns.Remove("Quotation");
                                    //datatable.Columns.Remove("Partner_name");
                                    //datatable.Columns.Remove("Partner_Address");
                                    //datatable.Columns.Remove("End_Cust_Name");
                                    //datatable.Columns.Remove("End_Cust_Address");
                                    //datatable.Columns.Remove("Plant");
                                    //datatable.Columns.Remove("Storage_Location");
                                    datatable.Columns.Remove("BRAND_NAME");
                                    datatable.Columns.Remove("CONTRACT_DATE");
                                    datatable.Columns.Remove("PURCH_ORGANIZATION");
                                    datatable.Columns.Remove("SHIP_MODE");
                                    datatable.Columns.Remove("DESTINATION");
                                    datatable.Columns.Remove("MATERIAL");
                                    datatable.Columns.Remove("REQUIRED_DILI_DATE");
                                    datatable.Columns.Remove("QUOTATION");
                                    datatable.Columns.Remove("PARTNER_NAME");
                                    datatable.Columns.Remove("PARTNER_ADDRESS");
                                    datatable.Columns.Remove("END_CUST_NAME");
                                    datatable.Columns.Remove("END_CUST_ADDRESS");
                                    datatable.Columns.Remove("PLANT");
                                    datatable.Columns.Remove("STORAGE_LOCATION");
                                }
                                    string emailBody = ConvertDataTableToHtml(datatable, out attachments, _remark);
                                    var filePath = Path.Combine("Resources", "Images\\UploadsOrderLoading\\");
                                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory().Replace("rptech", "rptechhome"), filePath);
                                    //string path = "D:\\spapi\\spapi\\Uploads\\" + attachments[0];
                                    string path = string.Empty;
                                    if (attachments.Count == 0)
                                    {
                                        path = "";
                                    }
                                    else
                                    {
                                        path = uploadsFolder + attachments[0];
                                    }
                                    using (MailMessage mm11 = new MailMessage())
                                    {
                                        mm11.From = new MailAddress("admin@rptechindia.com");

                                        foreach (DataRow row in ds.Tables[0].Rows)
                                        {
                                            //mm11.To.Add("santosh.kalantre@rptechindia.com");
                                            string ToEmail = row["Email"].ToString();
                                            mm11.To.Add(ToEmail);
                                        }

                                        mm11.Subject = _Source+" Order Loading Uploaded";
                                        mm11.Body = emailBody;

                                        if (!string.IsNullOrWhiteSpace(path))
                                        {
                                            Attachment attachment = new Attachment(path);
                                            mm11.Attachments.Add(attachment);
                                        }

                                        //mm11.Attachments.Add(attachment);

                                        mm11.IsBodyHtml = true;
                                        //SmtpClient smtp = new SmtpClient("192.168.11.2");
                                        SmtpClient smtp = new SmtpClient("192.168.10.2");
                                        smtp.UseDefaultCredentials = false;
                                        NetworkCredential nc = new NetworkCredential();
                                        nc.UserName = "admin";
                                        nc.Password = "nortfg2109";
                                        smtp.Credentials = nc;
                                        smtp.Send(mm11);
                                        //_Return = "s~200~o-c-1~Data saved successfully";
                                        _Return = _cc.Message("s", "Data saved successfully");
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Bulk insert failed: {ex.Message}");
                                //_Return = "ex~700~o-c-1~Data not saved";
                                _Return = _cc.Message("ex", "Data not saved");
                            }
                        }
                    }

                    // Helper method to process date columns
                    void ProcessDateColumns(DataTable table)
                    {
                        string[] dateColumns = { "CONTRACT_DATE", "REQUIRED_DILI_DATE" };

                        foreach (string colName in dateColumns)
                        {
                            if (table.Columns.Contains(colName))
                            {
                                // Add new properly typed column
                                table.Columns.Add(colName + "_New", typeof(DateTime));

                                foreach (DataRow row in table.Rows)
                                {
                                    if (!row.IsNull(colName))
                                    {
                                        string dateString = row[colName].ToString();

                                        // Try multiple date formats
                                        if (DateTime.TryParseExact(dateString, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateValue) ||
                                            DateTime.TryParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue) ||
                                            DateTime.TryParse(dateString, out dateValue))
                                        {
                                            row[colName + "_New"] = dateValue;
                                        }
                                        else
                                        {
                                            row[colName + "_New"] = DBNull.Value;
                                        }
                                    }
                                }
                                table.Columns.Remove(colName);
                                table.Columns[colName + "_New"].ColumnName = colName;
                            }
                        }
                    }
                    _cc = new CommanClass();

                }
                catch (Exception ex)
                {
                    SuccessFlag = "F";
                    //_Return = "ex~700~o-c-1~" + ex.Message;
                    _Return = _cc.Message("ex", "Data not saved");
                }
                if (SuccessFlag == "T")
                {
                    var response = new
                    {
                        Success = true,
                        Responsedata = _Return,
                    };
                    return Ok(response);
                }
                else
                {
                    var response = new
                    {
                        Success = false,
                        Responsedata = _Return,
                    };
                    return Ok(response);
                }
           
        }
        public static string ConvertDataTableToHtml(DataTable dt, out List<string> attachmentPaths, string remark)
        {
            StringBuilder sb = new StringBuilder();

            // Initialize outputs
            attachmentPaths = new List<string>();
            sb.Append("<html><body>");
            sb.Append("<h3>Order Details</h3>");
            sb.Append("<table border='1' style='border-collapse: collapse; width: 100%;'>");

            // Header row (exclude specific columns)
            sb.Append("<tr>");
            foreach (DataColumn column in dt.Columns)
            {
                if (column.ColumnName != "ISACTIVE" &&
                    column.ColumnName != "USERATTACHMENT" &&
                    column.ColumnName != "USERREMARK")
                {
                    sb.AppendFormat("<th>{0}</th>", column.ColumnName);
                }
            }
            sb.Append("</tr>");

            // Data rows
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn column in dt.Columns)
                {
                    if (column.ColumnName != "ISACTIVE" &&
                        column.ColumnName != "USERATTACHMENT" &&
                        column.ColumnName != "USERREMARK")
                    {
                        sb.AppendFormat("<td>{0}</td>", row[column]);
                    }
                }

                // Collect attachment and remark separately
                if (dt.Columns.Contains("USERATTACHMENT") && row["USERATTACHMENT"] != DBNull.Value && row["USERATTACHMENT"].ToString() != "")
                {
                    attachmentPaths.Add(row["USERATTACHMENT"].ToString());
                }
                sb.Append("</tr>");
            }
            sb.Append("</table>");

            // Add Note section with UserRemark(s)
            if (remark.Trim().Length > 0)
            {
                sb.Append("<br/><h4>Note:</h4><ul>");
                sb.AppendFormat("<li>{0}</li>", remark);
                sb.Append("</ul>");
            }
            sb.Append("</body></html>");
            return sb.ToString();
        }

        [HttpPost("OrderlodingDetails")]
        public IActionResult OrderLoding(Param.pOrderloding _us)
        {
            string SuccessFlag = "F";
            string SFlag = "T";
            string _Return = "";
            string _Status = "T";
            string _dcheckmenutemp = "";
            string _Recordid = "";
            Helper.Dal _dal = new Helper.Dal();
            globalservices.CommanClass _cc = new CommanClass();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_us.tokan));
            clib.Clib _clib1 = new Clib(_dal.GetConnectionString(_us.tokan));
            string json1 = "";
            //AppLog _cc;

            List<mOrder> objmdoc = new List<mOrder>();
            List<mOrderIL> objmdocIL = new List<mOrderIL>();
            List<mEamilMatrix> objEmatrix = new List<mEamilMatrix>();
            //List<mAutoReminderSearch> objmserch = new List<mAutoReminderSearch>();
            try
            {

                switch (_us.querytype)
                {
                    case "1":
                        // Step 1: Deserialize JSON into a list of `mOrder` objects and sort by `Id` in descending order
                        string json = _us.FileDesc;
                        List<mOrder> orders = JsonConvert.DeserializeObject<List<mOrder>>(json);
                        //DataTable dataTable = ConvertToDataTable(orders);
                        (DataTable dataTable, string emailBody) = ConvertToDataTable(orders);
                        DataView dataView = dataTable.DefaultView;
                        dataView.Sort = "Id DESC";
                        DataTable sortedTable = dataView.ToTable();

                        // Step 2: Initialize the database connection and transaction management
                        string connString = _dal.GetConnectionString(_us.tokan);
                        _clib1 = new Clib(connString);
                        _clib1.Connect();
                        _clib1.Begin();

                        // Step 3: Execute a stored procedure and get a new record ID if available
                        DataSet dsRecordId = _clib1.ExecuteProcedures("SeqVal", "OrderLoding_SEQ");
                        bool condition = dsRecordId.Tables[0].Rows.Count > 0;

                        if (!condition)
                        {
                            _clib1.RollBack();
                            Console.WriteLine("Transaction rolled back due to failed condition.");
                            break;
                        }

                        // If the condition is met, proceed with the main transaction
                        _Recordid = Convert.ToString(dsRecordId.Tables[0].Rows[0][0]);

                        // Step 4: Process each row in `sortedTable`, checking for duplicates and inserting if unique
                        _clib = new Clib(connString);
                        _clib.Connect();
                        _clib.Begin();
                        //mOrder obj;
                        List<mOrder> Torders = new List<mOrder>();

                        foreach (DataRow row in sortedTable.Rows)
                        {
                            mOrder obj = new mOrder
                            {
                                Id = Convert.ToInt32(row["Id"]),
                                Line_Item = Convert.ToInt32(row["Line_Item"]),
                                Material = row["Material"].ToString(),
                                Qty = Convert.ToInt32(row["Qty"]),
                                Price = Convert.ToDecimal(row["Price"]),
                                Plant = Convert.ToInt32(row["Plant"]),
                                Sloc = row["Sloc"].ToString()
                            };

                            Torders.Add(obj);

                            string Filed = "CONVERT(NVARCHAR, Line_Item)+CONVERT(NVARCHAR, Material)+CONVERT(NVARCHAR, Qty)+CONVERT(NVARCHAR, Price)+CONVERT(NVARCHAR, Plant)+CONVERT(NVARCHAR, Sloc)+CONVERT(NVARCHAR, isactive)";
                            string serchrecord = $"{obj.Line_Item}{obj.Material}{obj.Qty}{obj.Price}{obj.Plant}{obj.Sloc}1";

                            // string _checkdupNewsCategory = _cc.CheckDuplicateRecord(Filed, "OrderLoding_Import", serchrecord, connString);
                            string _checkdupNewsCategory = "NF";
                            if (_checkdupNewsCategory == "NF")
                            {
                                _dcheckmenutemp = "NF";
                                string insertQuery = $"INSERT INTO OrderLoding_Import (OId, Line_Item, Material, Qty, Price, Plant, Sloc, UserID, isactive) VALUES ({Convert.ToInt32(_Recordid)}, '{obj.Line_Item}', '{obj.Material}', '{obj.Qty}', '{obj.Price}', '{obj.Plant}', '{obj.Sloc}', '{_us.userid}', 1)";

                                if (!_clib.ExecuteTSQL(insertQuery))
                                {
                                    SuccessFlag = "F";
                                    _Status = "F";
                                    //_Return = "e~500~o-c-1~Error In Record Saving";
                                    _Return = _cc.Message("e", "Error In Record Saving");
                                    break;
                                }
                            }
                            else
                            {
                                _dcheckmenutemp = "F";
                                _Status = "F";
                            }
                        }

                        // Step 5: Finalize the transaction based on duplicate check results
                        if (_Status == "T")
                        {
                            _clib.Commit();
                            _clib1.Commit();
                            //string emailBody = GenerateHtmlTable(Torders);
                            using (MailMessage mm11 = new MailMessage())
                            {
                                mm11.From = new MailAddress("admin@rptechindia.com");
                                mm11.To.Add("santosh.kalantre@rptechindia.com");
                                mm11.Subject = "Order Loading";
                                mm11.Body = emailBody;
                                mm11.IsBodyHtml = true;
                                //SmtpClient smtp = new SmtpClient("192.168.11.2");
                                SmtpClient smtp = new SmtpClient("192.168.10.2");
                                smtp.UseDefaultCredentials = false;
                                NetworkCredential nc = new NetworkCredential();
                                nc.UserName = "admin";
                                nc.Password = "nortfg2109";
                                smtp.Credentials = nc;
                                smtp.Send(mm11);
                            }
                            //_Return = "s~200~o-c-1~Data saved successfully";
                            _Return = _cc.Message("s", "Data saved successfully");
                        }
                        else
                        {
                            _clib.RollBack();
                            _clib1.RollBack();
                            //_Return = "s~200~o-c-1~Duplicate Data Found";
                            _Return = _cc.Message("s", "Duplicate Data Found");
                        }
                        break;

                    case "2":
                        DataClass oDbUtil = new DataClass();

                        oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _us.querytype);
                        oDbUtil.AddParameters("@UserID", DBUtilDBType.Varchar, DBUtilDirection.In, 30, _us.userid);

                        DataSet ds = new DataSet();
                        ds = oDbUtil.Execute_StoreProc_DataSet("OrderLoding", _dal.GetConnectionString(_us.tokan));

                        if (ds != null)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    objmdoc.Add(new Model.mOrder()
                                    {
                                        Id = Convert.ToInt32(ds.Tables[0].Rows[i]["ID"]),
                                        OId = Convert.ToInt32(ds.Tables[0].Rows[i]["OId"]),
                                        Line_Item = Convert.ToInt32(ds.Tables[0].Rows[i]["Line_Item"]),
                                        Material = Convert.ToString(ds.Tables[0].Rows[i]["Material"]),
                                        Qty = Convert.ToInt32(ds.Tables[0].Rows[i]["Qty"]),
                                        Price = Convert.ToDecimal(ds.Tables[0].Rows[i]["Price"]),
                                        Plant = Convert.ToInt32(ds.Tables[0].Rows[i]["Plant"]),
                                        Sloc = Convert.ToString(ds.Tables[0].Rows[i]["Sloc"]),
                                        Userid = Convert.ToString(ds.Tables[0].Rows[i]["UserID"]),
                                        //Sloc = Convert.ToString(ds.Tables[0].Rows[i]["Sloc"]),
                                        CreateDate = Convert.ToString(ds.Tables[0].Rows[i]["CreateDate"]),
                                        UpdateBy = Convert.ToString(ds.Tables[0].Rows[i]["UpdateBy"]),
                                        UpdateDate = Convert.ToString(ds.Tables[0].Rows[i]["UpdateDate"]),
                                        isactive = Convert.ToString(ds.Tables[0].Rows[i]["IsActive"]),
                                        Status = Convert.ToString(ds.Tables[0].Rows[i]["Status"]),
                                        AttachmentStatus = Convert.ToString(ds.Tables[0].Rows[i]["AttachmentStatus"]),
                                    });
                                }
                                SuccessFlag = "T";
                            }
                        }
                        break;

                    case "3":

                        DataClass oDbUtilP = new DataClass();
                        oDbUtilP.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "5");
                        oDbUtilP.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 30, _us.search);

                        DataSet dsP = new DataSet();
                        dsP = oDbUtilP.Execute_StoreProc_DataSet("OrderLoding", _dal.GetConnectionString(_us.tokan));
                        if (dsP != null)
                        {
                            if (dsP.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < dsP.Tables[0].Rows.Count; i++)
                                {
                                    objEmatrix.Add(new Model.mEamilMatrix()
                                    {
                                        Id = Convert.ToInt32(dsP.Tables[0].Rows[i]["EMAILMATRIXID"]),
                                        Priority = Convert.ToString(dsP.Tables[0].Rows[i]["PRIORITY"]),
                                        Name = Convert.ToString(dsP.Tables[0].Rows[i]["NAME"]),
                                        Email = Convert.ToString(dsP.Tables[0].Rows[i]["EMAIL"]),
                                        Project = Convert.ToString(dsP.Tables[0].Rows[i]["PROJECT"]),
                                        Status = Convert.ToString(dsP.Tables[0].Rows[i]["STATUS"]),
                                    });
                                }
                                //SuccessFlag = "T";
                            }
                        }

                        DataClass oDbUtilnew = new DataClass();

                        oDbUtilnew.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _us.Subquerytype);
                        oDbUtilnew.AddParameters("@UserID", DBUtilDBType.Varchar, DBUtilDirection.In, 30, _us.userid);
                        oDbUtilnew.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 30, _us.Source);
                        DataSet ds1 = new DataSet();
                        ds1 = oDbUtilnew.Execute_StoreProc_DataSet("OrderLoding", _dal.GetConnectionString(_us.tokan));

                        if (ds1 != null)
                        {
                            if (ds1.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                                {
                                    if (_us.Source == "import")
                                    {
                                        DataRow row = ds1.Tables[0].Rows[i];
                                        objmdocIL.Add(new Model.mOrderIL()
                                        {
                                            Id = row["ILORDER_ID"] != DBNull.Value ? Convert.ToInt32(row["ILORDER_ID"]) : 0,
                                            OId = row["ORDER_ID"] != DBNull.Value ? Convert.ToString(row["ORDER_ID"]) : string.Empty,
                                            Brand_Name = row["BRAND_NAME"] != DBNull.Value ? Convert.ToString(row["BRAND_NAME"]) : string.Empty,
                                            Contract_Date = row["CONTRACT_DATE"] != DBNull.Value ? Convert.ToDateTime(row["CONTRACT_DATE"]) : DateTime.MinValue,
                                            Purch_Organization = row["PURCH_ORGANIZATION"] != DBNull.Value ? Convert.ToString(row["PURCH_ORGANIZATION"]) : string.Empty,
                                            Purchasing_Group = row["PURCHASING_GROUP"] != DBNull.Value ? Convert.ToString(row["PURCHASING_GROUP"]) : string.Empty,
                                            Ship_Mode = row["SHIP_MODE"] != DBNull.Value ? Convert.ToString(row["SHIP_MODE"]) : string.Empty,
                                            Destination = row["DESTINATION"] != DBNull.Value ? Convert.ToString(row["DESTINATION"]) : string.Empty,
                                            Material = row["MATERIAL"] != DBNull.Value ? Convert.ToString(row["MATERIAL"]) : string.Empty,
                                            Qty = row["QTY"] != DBNull.Value ? Convert.ToInt32(row["QTY"]) : 0,
                                            RQty = row["RQTY"] != DBNull.Value ? Convert.ToInt32(row["RQTY"]) : 0,
                                            Price = row["PRICE"] != DBNull.Value ? Convert.ToDecimal(row["PRICE"]) : 0m,
                                            Required_Dili_Date = row["REQUIRED_DILI_DATE"] != DBNull.Value ? Convert.ToDateTime(row["REQUIRED_DILI_DATE"]) : DateTime.MinValue,
                                            Quotation = row["QUOTATION"] != DBNull.Value ? Convert.ToString(row["QUOTATION"]) : string.Empty,
                                            Partner_name = row["PARTNER_NAME"] != DBNull.Value ? Convert.ToString(row["PARTNER_NAME"]) : string.Empty,
                                            Partner_Address = row["PARTNER_ADDRESS"] != DBNull.Value ? Convert.ToString(row["PARTNER_ADDRESS"]) : string.Empty,
                                            End_Cust_Name = row["END_CUST_NAME"] != DBNull.Value ? Convert.ToString(row["END_CUST_NAME"]) : string.Empty,
                                            End_Cust_Address = row["END_CUST_ADDRESS"] != DBNull.Value ? Convert.ToString(row["END_CUST_ADDRESS"]) : string.Empty,
                                            Plant = row["PLANT"] != DBNull.Value ? Convert.ToString(row["PLANT"]) : string.Empty,
                                            Storage_Location = row["STORAGE_LOCATION"] != DBNull.Value ? Convert.ToString(row["STORAGE_LOCATION"]) : string.Empty,
                                            TypeIL = row["TYPEIL"] != DBNull.Value ? Convert.ToString(row["TYPEIL"]) : string.Empty,
                                            UserID = row["USERID"] != DBNull.Value ? Convert.ToString(row["USERID"]) : string.Empty,
                                            IsActive = row["ISACTIVE"] != DBNull.Value ? Convert.ToBoolean(row["ISACTIVE"]) : false,
                                            UserRemark = row["USERREMARK"] != DBNull.Value ? Convert.ToString(row["USERREMARK"]) : string.Empty,
                                            CreateDate = row["CREATEDATE"] != DBNull.Value ? Convert.ToDateTime(row["CREATEDATE"]) : DateTime.MinValue,
                                            UpdateBy = row["UPDATEBY"] != DBNull.Value ? Convert.ToString(row["UPDATEBY"]) : string.Empty,
                                            UpdateDate = row["UPDATEDATE"] != DBNull.Value ? Convert.ToDateTime(row["UPDATEDATE"]) : DateTime.MinValue,
                                            Status = row["STATUS"] != DBNull.Value ? Convert.ToString(row["STATUS"]) : string.Empty,
                                            AttachmentStatus = row["ATTACHMENTSTATUS"] != DBNull.Value ? Convert.ToString(row["ATTACHMENTSTATUS"]) : string.Empty,
                                            BHStatus = row["BHSTATUS"] != DBNull.Value ? Convert.ToString(row["BHSTATUS"]) : string.Empty,
                                            AdminStatus = row["ADMINSTATUS"] != DBNull.Value ? Convert.ToString(row["ADMINSTATUS"]) : string.Empty,
                                            ResponsiveUSER = row["USERNAME"] != DBNull.Value ? Convert.ToString(row["USERNAME"]) : string.Empty

                                        });
                                    }
                                    else if (_us.Source == "local")
                                    {
                                        DataRow row = ds1.Tables[0].Rows[i];
                                        objmdocIL.Add(new Model.mOrderIL()
                                        {
                                            Id = row["ILORDER_ID"] != DBNull.Value ? Convert.ToInt32(row["ILORDER_ID"]) : 0,
                                            OId = row["ORDER_ID"] != DBNull.Value ? Convert.ToString(row["ORDER_ID"]) : string.Empty,
                                            Qty = row["QTY"] != DBNull.Value ? Convert.ToInt32(row["QTY"]) : 0,
                                            RQty = row["RQTY"] != DBNull.Value ? Convert.ToInt32(row["RQTY"]) : 0,
                                            Price = row["PRICE"] != DBNull.Value ? Convert.ToDecimal(row["PRICE"]) : 0m,
                                            Vendor_Name = row["VENDOR_NAME"] != DBNull.Value ? Convert.ToString(row["VENDOR_NAME"]) : string.Empty,
                                            Vendor_Supp_Location = row["VENDOR_SUPP_LOCATION"] != DBNull.Value ? Convert.ToString(row["VENDOR_SUPP_LOCATION"]) : string.Empty,
                                            Rashi_Pat_Code = row["RASHI_PAT_CODE"] != DBNull.Value ? Convert.ToString(row["RASHI_PAT_CODE"]) : string.Empty,
                                            Vendor_Part_Code = row["VENDOR_PART_CODE"] != DBNull.Value ? Convert.ToString(row["VENDOR_PART_CODE"]) : string.Empty,
                                            Valuation_Type = row["VALUATION_TYPE"] != DBNull.Value ? Convert.ToString(row["VALUATION_TYPE"]) : string.Empty,
                                            Rashi_Branch_bill_to = row["RASHI_BRANCH_BILL_TO"] != DBNull.Value ? Convert.ToString(row["RASHI_BRANCH_BILL_TO"]) : string.Empty,
                                            Rashi_Branch_Ship_to = row["RASHI_BRANCH_SHIP_TO"] != DBNull.Value ? Convert.ToString(row["RASHI_BRANCH_SHIP_TO"]) : string.Empty,
                                            Contract_ID = row["CONTRACT_ID"] != DBNull.Value ? Convert.ToString(row["CONTRACT_ID"]) : string.Empty,
                                            Payment_Terms = row["PAYMENT_TERMS"] != DBNull.Value ? Convert.ToString(row["PAYMENT_TERMS"]) : string.Empty,
                                            T2_Patner_Name = row["T2_PATNER_NAME"] != DBNull.Value ? Convert.ToString(row["T2_PATNER_NAME"]) : string.Empty,
                                            END_Customer_Name = row["END_CUSTOMER_NAME"] != DBNull.Value ? Convert.ToString(row["END_CUSTOMER_NAME"]) : string.Empty,
                                            END_Cus_Add = row["END_CUS_ADD"] != DBNull.Value ? Convert.ToString(row["END_CUS_ADD"]) : string.Empty,
                                            END_Cust_City = row["END_CUST_CITY"] != DBNull.Value ? Convert.ToString(row["END_CUST_CITY"]) : string.Empty,
                                            PIN_Code = row["PIN_CODE"] != DBNull.Value ? Convert.ToInt32(row["PIN_CODE"]) : 0,
                                            GSTN_No = row["GSTN_NO"] != DBNull.Value ? Convert.ToInt32(row["GSTN_NO"]) : 0,
                                            RDD = row["RDD"] != DBNull.Value ? Convert.ToDateTime(row["RDD"]) : DateTime.MinValue,
                                            TypeIL = row["TYPEIL"] != DBNull.Value ? Convert.ToString(row["TYPEIL"]) : string.Empty,
                                            UserID = row["USERID"] != DBNull.Value ? Convert.ToString(row["USERID"]) : string.Empty,
                                            IsActive = row["ISACTIVE"] != DBNull.Value ? Convert.ToBoolean(row["ISACTIVE"]) : false,
                                            UserRemark = row["USERREMARK"] != DBNull.Value ? Convert.ToString(row["USERREMARK"]) : string.Empty,
                                            CreateDate = row["CREATEDATE"] != DBNull.Value ? Convert.ToDateTime(row["CREATEDATE"]) : DateTime.MinValue,
                                            UpdateBy = row["UPDATEBY"] != DBNull.Value ? Convert.ToString(row["UPDATEBY"]) : string.Empty,
                                            UpdateDate = row["UPDATEDATE"] != DBNull.Value ? Convert.ToDateTime(row["UPDATEDATE"]) : DateTime.MinValue,
                                            Status = row["STATUS"] != DBNull.Value ? Convert.ToString(row["STATUS"]) : string.Empty,
                                            AttachmentStatus = row["ATTACHMENTSTATUS"] != DBNull.Value ? Convert.ToString(row["ATTACHMENTSTATUS"]) : string.Empty,
                                            BHStatus = row["BHSTATUS"] != DBNull.Value ? Convert.ToString(row["BHSTATUS"]) : string.Empty,
                                            AdminStatus = row["ADMINSTATUS"] != DBNull.Value ? Convert.ToString(row["ADMINSTATUS"]) : string.Empty,
                                            ResponsiveUSER = row["USERNAME"] != DBNull.Value ? Convert.ToString(row["USERNAME"]) : string.Empty

                                        });
                                    }
                                }
                                SuccessFlag = "T";
                            }
                            else
                            {
                                SuccessFlag = "F";
                                //_Return = "i~200~o-c-1~No Record Found";
                                _Return = _cc.Message("e", "Record Not Found");
                            }
                        }
                        break;
                    default:
                        //_Return = "e~400~o-c-1~Invalid Query Type";
                        _Return = _cc.Message("e", "Invalid Query Type");
                        break;
                }
            }
            catch (Exception ex)
            {
                _clib.RollBack();
                SuccessFlag = "F";
                //_Return = "ex~700~o-c-1~" + ex.Message;
                _Return = _cc.Message("e", ex.Message);
            }

            finally
            {
                // Optionally close connection here if not handled inside the `Clib` class
                if (_us.querytype == "1")
                {
                    _clib.ConnectionClose();
                    _clib1.ConnectionClose();
                }
            }

            var response = (Object)null;
            if (SuccessFlag == "T")
            {
                switch (_us.querytype)
                {
                    case "1":
                        response = new
                        {
                            Success = true,
                            Responsedata = objmdoc,
                        };
                        break;
                    case "2":
                        response = new
                        {
                            Success = true,
                            Responsedata = objmdoc,
                        };
                        break;
                    case "3":
                        response = new
                        {
                            Success = true,
                            Responsedata = objmdocIL,
                            ResponsedataEmail = objEmatrix,
                        };
                        break;
                    //case "4":
                    //    response = new
                    //    {
                    //        Success = true,
                    //        Responsedata = objmserch,
                    //    };
                    //    break;
                }
                return Ok(response);
            }

            else
            {
                response = new
                {
                    Success = false,
                    Responsedata = _Return,
                };
                return Ok(response);
            }
        }

        public static (DataTable, string) ConvertToDataTable(List<mOrder> orders)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<html><body>");
            sb.Append("<h3>Order Details</h3>");
            sb.Append("<table border='1' style='border-collapse: collapse; width: 100%;'>");
            sb.Append("<tr><th>Id</th><th>Line Item</th><th>Material</th><th>Qty</th><th>Price</th><th>Plant</th><th>Sloc</th></tr>");

            DataTable table = new DataTable();

            // Define the columns
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Line_Item", typeof(int));
            table.Columns.Add("Material", typeof(string));
            table.Columns.Add("Qty", typeof(int));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("Plant", typeof(int));
            table.Columns.Add("Sloc", typeof(string));

            // Add the rows
            foreach (var order in orders)
            {
                table.Rows.Add(order.Id, order.Line_Item, order.Material, order.Qty, order.Price, order.Plant, order.Sloc);

                sb.Append("<tr>");
                sb.Append($"<td>{order.Id}</td>");
                sb.Append($"<td>{order.Line_Item}</td>");
                sb.Append($"<td>{order.Material}</td>");
                sb.Append($"<td>{order.Qty}</td>");
                sb.Append($"<td>{order.Price:C}</td>");
                sb.Append($"<td>{order.Plant}</td>");
                sb.Append($"<td>{order.Sloc}</td>");
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            sb.Append("</body></html>");

            return (table, sb.ToString());
        }

        [HttpPost]
        [Route("SaveAdminOrderLoadingBH")]
        public async Task<IActionResult> SaveOrderDataBH([FromForm] int OId, [FromForm] string UserId, [FromForm] string Remark, [FromForm] string status, [FromForm] string Tokan)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string Message = "";
            string UPD = string.Empty;
            string _Status = "T";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(Tokan));
            globalservices.CommanClass _cc = new CommanClass();
            try
            {
                //string connString = _configuration.GetConnectionString(Tokan);
                string connString = _dal.GetConnectionString(Tokan);
                _clib = new Clib(connString);
                _clib.Connect();
                _clib.Begin();

                var formCollection = await Request.ReadFormAsync();

                string jsonString = Convert.ToString(formCollection["Data"]);
                string PriorityStatus = Convert.ToString(formCollection["Priority"]);
                if (!string.IsNullOrEmpty(jsonString))
                {
                    var jsonArray = JArray.Parse(jsonString);
                    List<string> skippedOids = new();

                    foreach (var order in jsonArray.Children())
                    {
                        var orderId = order.Value<int>("OId");
                        var isSelected = order.Value<bool>("selected");
                        var remarkD = order.Value<string>("remark");
                        var rows = order["rows"] as JArray;
                        if (!isSelected)
                            continue;
                        var formFile = formCollection.Files.FirstOrDefault(f => f.Name == $"file_{orderId}");
                        string newFileName = null;
                        string ReamrkAd = string.IsNullOrWhiteSpace(remarkD) ? null : remarkD;
                        if (PriorityStatus != "1" && string.IsNullOrWhiteSpace(remarkD))
                        {
                            skippedOids.Add(orderId.ToString());
                            SuccessFlag = "F";
                            //_Return = "ex~700~o-c-1~Skipping OId {orderId}: Missing file and remark (Priority ≠ 1)";
                            _Return = _cc.Message("ex", "Skipping OId {orderId}: Missing file and remark (Priority ≠ 1)");
                            continue;
                        }

                        var Astatus = order.Value<string>("AdminStatus") ?? "N/A";
                        var typeIL = order.Value<string>("TypeIL")?.ToLower(); // ensure null-safe
                                                                               // Now safely build HTML using typeIL
                        StringBuilder htmlBody = new StringBuilder();
                        htmlBody.Append("<h3>Selected Order Loading Records</h3>");
                        htmlBody.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse: collapse; font-family: Arial;'>");
                        htmlBody.Append("<thead><tr>");
                        htmlBody.Append("<th>OId</th>");

                        if (typeIL == "import")
                        {
                            htmlBody.Append("<th>Material</th>");
                            htmlBody.Append("<th>Qty</th>");
                            htmlBody.Append("<th>Price</th>");
                            htmlBody.Append("<th>Brand Name</th>");
                            htmlBody.Append("<th>Plant</th>");
                            htmlBody.Append("<th>Purch_Organization</th>");
                            htmlBody.Append("<th>Purchasing_Group</th>");
                            htmlBody.Append("<th>Ship_Mode</th>");
                            htmlBody.Append("<th>Destination</th>");
                        }
                        else if (typeIL == "local")
                        {
                            htmlBody.Append("<th>Vendor Name</th>");
                            htmlBody.Append("<th>Vendor Location</th>");
                            htmlBody.Append("<th>Rashi Pat Code</th>");
                            htmlBody.Append("<th>Valuation Type</th>");
                            htmlBody.Append("<th>Contract ID</th>");
                            htmlBody.Append("<th>Payment Terms</th>");
                            htmlBody.Append("<th>RDD</th>");
                        }

                        htmlBody.Append("<th>Status</th>");
                        htmlBody.Append("</tr></thead><tbody>");

                        foreach (var row in order["rows"])
                        {
                            string updateDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            var oId = row.Value<int>("OId");
                            var Id = row.Value<int>("Id");
                            var remarkQty = row.Value<int?>("remarkQty") ?? 0;
                            var updateBy = UserId;

                            if (typeIL == "import")
                            {
                                var material = row.Value<string>("Material");
                                var qty = row.Value<int>("Qty");
                                var BHRemark = row.Value<string>("BHRemark");
                                var price = row.Value<decimal>("Price");
                                var BrandName = row.Value<decimal>("Brand_Name");
                                var Plant = row.Value<decimal>("Plant");
                                var PurchOrganization = row.Value<string>("Purch_Organization");
                                var PurchasingGroup = row.Value<string>("Purchasing_Group");
                                var ShipMode = row.Value<string>("Ship_Mode");
                                var Destination = row.Value<string>("Destination");

                                htmlBody.Append("<tr>");
                                htmlBody.Append($"<td>{orderId}</td>");
                                htmlBody.Append($"<td>{material}</td>");
                                htmlBody.Append($"<td>{qty}</td>");
                                htmlBody.Append($"<td>{price}</td>");
                                htmlBody.Append($"<td>{BrandName}</td>");
                                htmlBody.Append($"<td>{Plant}</td>");
                                htmlBody.Append($"<td>{PurchOrganization}</td>");
                                htmlBody.Append($"<td>{PurchasingGroup}</td>");
                                htmlBody.Append($"<td>{ShipMode}</td>");
                                htmlBody.Append($"<td>{Destination}</td>");
                                htmlBody.Append($"<td>{status}</td>");
                                htmlBody.Append("</tr>");

                                UPD = $"UPDATE IMPORTLOCAL_ORDERUPLOAD set RQty={remarkQty},UpdateByBH='{updateBy}',BHStatus='{status}',BHRemark='{Remark}',UpdateDateBH='{updateDate}'" +
                                    $"where OId={oId} AND Id={Id} AND Brand_Name = {BrandName} AND Material = '{material}'AND Purch_Organization = '{PurchOrganization}'AND Purchasing_Group = '{PurchasingGroup}'AND Ship_Mode = '{ShipMode}'AND Destination = '{Destination}' AND Qty = {qty}";
                            }
                            else if (typeIL == "local")
                            {
                                var vendorName = row.Value<string>("Vendor_Name");
                                var vendorLocation = row.Value<string>("Vendor_Supp_Location");
                                var rashiPatCode = row.Value<string>("Rashi_Pat_Code");
                                var valuationType = row.Value<string>("Valuation_Type");
                                var contractId = row.Value<string>("Contract_ID");
                                var paymentTerms = row.Value<string>("Payment_Terms");
                                var rdd = row.Value<string>("RDD");

                                htmlBody.Append("<tr>");
                                htmlBody.Append($"<td>{oId}</td>");
                                htmlBody.Append($"<td>{vendorName}</td>");
                                htmlBody.Append($"<td>{vendorLocation}</td>");
                                htmlBody.Append($"<td>{rashiPatCode}</td>");
                                htmlBody.Append($"<td>{valuationType}</td>");
                                htmlBody.Append($"<td>{contractId}</td>");
                                htmlBody.Append($"<td>{paymentTerms}</td>");
                                htmlBody.Append($"<td>{rdd}</td>");
                                htmlBody.Append($"<td>{status}</td>");
                                htmlBody.Append("</tr>");

                                UPD = $"UPDATE IMPORTLOCAL_ORDERUPLOAD SET " +
                                     $"RQTY = {remarkQty}, UPDATEBYBH = '{updateBy}', BHSTATUS = '{status}', BHREMARK = '{Remark}', UPDATEDATEBH = '{updateDate}' " +
                                     $"WHERE ORDER_ID = {oId} AND ILORDER_ID = {Id} AND VENDOR_NAME = '{vendorName}' " +
                                     $"AND RASHI_PAT_CODE = '{rashiPatCode}' AND CONTRACT_ID = '{contractId}' " +
                                     $"AND PAYMENT_TERMS = '{paymentTerms}' AND RDD = '{rdd}'";
                            }

                            if (!_clib.ExecuteTSQL(UPD))
                            {
                                SuccessFlag = "F";
                                _Status = "F";
                                //_Return = "e~500~o-c-1~Error In Record Saving";
                                _Return = _cc.Message("e", "Error In Record Saving");
                                break;
                            }
                        }
                        if (_Status == "T")
                        {
                            SuccessFlag = "T";
                            _clib.Commit();
                            htmlBody.Append("</tbody></table>");
                            Message = "s~200~o-c-1~File " + status + " successfully";
                            sendmail(htmlBody.ToString());
                        }
                        else
                        {
                            _clib.RollBack();
                            SuccessFlag = "F";
                            //_Return = "s~200~o-c-1~Data not saved";
                            _Return = _cc.Message("i", "Data not saved");
                        }
                    }
                }
                // Process Remark, OId, UserId as needed...
            }
            catch (Exception ex)
            {

                SuccessFlag = "F";
                //_Return = "ex~700~o-c-1~" + ex.Message;
                _Return = _cc.Message("ex", ex.Message);
            }
            if (SuccessFlag == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = Message,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _Return,
                };
                return Ok(response);
            }

            return Ok(new { Success = true, Message = "Data saved" });
        }

        private void sendmail(string emailBody)
        {
            using (MailMessage mm11 = new MailMessage())
            {
                mm11.From = new MailAddress("admin@rptechindia.com");
                mm11.To.Add("santosh.kalantre@rptechindia.com");
                mm11.Subject = "Order Loading Status";
                mm11.Body = emailBody;
                mm11.IsBodyHtml = true;
                //SmtpClient smtp = new SmtpClient("192.168.11.2");
                SmtpClient smtp = new SmtpClient("192.168.10.2");
                smtp.UseDefaultCredentials = false;
                NetworkCredential nc = new NetworkCredential();
                nc.UserName = "admin";
                nc.Password = "nortfg2109";
                smtp.Credentials = nc;
                try
                {
                    smtp.Send(mm11);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Email failed: " + ex.Message);
                }
            }
        }

        [HttpPost]
        [Route("Orderloding")]
        public async Task<IActionResult> Orderloding()
        {
            string _returnMessage = "";
            bool successFlag = false;
            string _flag = "F";
            string fileName = "";
            string SuccessFlag = "F";
            string _Return = "";
            var formCollection = await Request.ReadFormAsync();
            var file = formCollection.Files.First();
            string orderId = formCollection["orderId"];
            string QueryType = formCollection["QueryType"];
            string Token = formCollection["token"];
            string Userid = formCollection["Userid"];
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(Token));
            string connString = _dal.GetConnectionString(Token);
            globalservices.CommanClass _cc = new CommanClass();
            try
            {
                
                if (file != null)
                {
                    string _ImgName = Convert.ToString(formCollection["orderId"]);
                    //var filePath = Path.Combine("Resources\\Images", file.FileName);
                    var filePath = Path.Combine("Resources", "Images\\OrderLoding\\");

                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory().Replace("rptech", "rptechhome"), filePath);

                    //var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);
                    fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    FileInfo fi = new FileInfo(fileName);
                    string extn = fi.Extension;
                    string Imgname = fi.Name.Split('.')[0];

                    if (!Directory.Exists(pathToSave))
                    {
                        Directory.CreateDirectory(pathToSave);
                    }

                    //fileName = _assetid + extn;
                    fileName = orderId + extn;
                    var fullPath = Path.Combine(pathToSave, fileName);
                    string _UserImgName = Convert.ToString(formCollection["orderId"]);
                    using (var stream = new FileStream(fullPath, FileMode.OpenOrCreate))
                    {
                        await file.CopyToAsync(stream);
                    }

                    DataClass oDbUtil = new DataClass();

                    oDbUtil.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, QueryType);
                    oDbUtil.AddParameters("@UserID", DBUtilDBType.Varchar, DBUtilDirection.In, 30, Userid);
                    oDbUtil.AddParameters("@OId", DBUtilDBType.Varchar, DBUtilDirection.In, 30, orderId);
                    oDbUtil.AddParameters("@attachment", DBUtilDBType.Varchar, DBUtilDirection.In, 30, fileName);
                    DataSet ds = new DataSet();
                    ds = oDbUtil.Execute_StoreProc_DataSet("OrderLoding", _dal.GetConnectionString(Token));
                    //bool wasUpdated = oDbUtil.Execute_StoreProc_DataSet("OrderLoding", _configuration.GetConnectionString(Token));

                    SuccessFlag = "T";
                    //_Return = "s~200~o-c-1~File uploaded successfully";
                    _Return = _cc.Message("s", "File uploaded successfully");
                }
                else
                {
                    //_Return = "s~200~o-c-1~No file uploaded";
                    _Return = _cc.Message("i", "File not uploaded");
                }

            }
            catch (Exception ex)
            {
                //return StatusCode(500, $"Internal server error: {ex}");
                SuccessFlag = "F";
                //_Return = "ex~700~o-c-1~" + ex.Message;
                _Return = _cc.Message("ex", ex.Message);
            }
            var response = (Object)null;
            if (SuccessFlag == "T")
            {
                response = new
                {
                    Success = true,
                    Responsedata = _Return,
                };
                return Ok(response);
            }
            else
            {
                response = new
                {
                    Success = false,
                    Responsedata = _Return,
                };
                return Ok(response);
            }
        }

        [HttpPost("OrderlodingDetailsBH")]
        public async Task<IActionResult> OrderLodingbh(pOrderloding _us)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string _Status = "T";
            globalservices.CommanClass _cc = new CommanClass();
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(_us.tokan));
            //_cc = new CommanClass();
            List<mOrderIL> objmdocIL = new List<mOrderIL>();
            List<mEamilMatrix> objEmatrix = new List<mEamilMatrix>();
            try
            {
                DataClass oDbUtilP = new DataClass();
                oDbUtilP.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, "5");
                oDbUtilP.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 30, _us.search);

                DataSet dsP = new DataSet();
                dsP = oDbUtilP.Execute_StoreProc_DataSet("OrderLoding", _dal.GetConnectionString(_us.tokan));
                if (dsP != null)
                {
                    if (dsP.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsP.Tables[0].Rows.Count; i++)
                        {
                            objEmatrix.Add(new mEamilMatrix()
                            {
                                Id = Convert.ToInt32(dsP.Tables[0].Rows[i]["EMAILMATRIXID"]),
                                Priority = Convert.ToString(dsP.Tables[0].Rows[i]["PRIORITY"]),
                                Name = Convert.ToString(dsP.Tables[0].Rows[i]["NAME"]),
                                Email = Convert.ToString(dsP.Tables[0].Rows[i]["EMAIL"]),
                                Project = Convert.ToString(dsP.Tables[0].Rows[i]["PROJECT"]),
                                Status = Convert.ToString(dsP.Tables[0].Rows[i]["STATUS"]),
                            });
                        }
                    }
                }
                // Call the C4C API
                var employeeRecords = await GetChampionsAndBDMs("20001561", "Rashi@2511");
                var employeeterritoryRecords = await GetC4CTerritoryBDMs("20001561", "Rashi@2511");

                //var employee = employeeRecords.FirstOrDefault(e => e.Email.Equals(_us.search, StringComparison.OrdinalIgnoreCase));
                var employee = employeeRecords.FirstOrDefault(e => e.Email.Equals("santoshd@rptechindia.com", StringComparison.OrdinalIgnoreCase));

                if (employee != null)
                {
                    // Access properties with IntelliSense support
                    var id = employee.EmployeeID;
                    var name = employee.FormattedName;
                    var email = employee.Email;
                    var employeeid = employee.EmployeeID;

                    var TerritoryDetails = employeeRecords.FirstOrDefault(e => e.EmployeeID.Equals(employeeid, StringComparison.OrdinalIgnoreCase));
                    SuccessFlag = "T";
                }
                else
                {
                    SuccessFlag = "F";
                }

                if (SuccessFlag == "T")
                {
                    //var employeeWithTerritories = employeeRecords.Where(e => e.Email.Equals(_us.search, StringComparison.OrdinalIgnoreCase))
                    var employeeWithTerritories = employeeRecords.Where(e => e.Email.Equals("santoshd@rptechindia.com", StringComparison.OrdinalIgnoreCase))
                            .Select(e => new
                            {
                                Employee = e,
                                Territories = employeeterritoryRecords.Where(t => t.EmployeeResponsible != null &&
    t.EmployeeResponsible.Equals(e.EmployeeID, StringComparison.OrdinalIgnoreCase)).Select(t => new
    {
        NamePrefix = t.Name.Substring(0, Math.Min(4, t.Name.Length)),
        OriginalTerritory = t
    }).ToList()
                            }).FirstOrDefault();

                    if (employeeWithTerritories != null)
                    {
                        string territoryPrefixes = employeeWithTerritories != null && employeeWithTerritories.Territories.Any()
        ? "'" + string.Join(",", employeeWithTerritories.Territories.Select(t => t.NamePrefix)) + "'" : "'No territories found'";

                        string territoryPrefixes1 = string.Join(",", employeeWithTerritories.Territories.Select(t => $"{t.NamePrefix}"));


                        DataClass oDbUtilnew = new DataClass();

                        oDbUtilnew.AddParameters("@QueryType", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _us.Subquerytype);
                        oDbUtilnew.AddParameters("@UserID", DBUtilDBType.Varchar, DBUtilDirection.In, 30, _us.userid);
                        oDbUtilnew.AddParameters("@Search", DBUtilDBType.Varchar, DBUtilDirection.In, 30, _us.Source);
                        oDbUtilnew.AddParameters("@Id", DBUtilDBType.Varchar, DBUtilDirection.In, 500, territoryPrefixes1);
                        DataSet ds1 = new DataSet();
                        ds1 = oDbUtilnew.Execute_StoreProc_DataSet("OrderLoding", _dal.GetConnectionString(_us.tokan));

                        if (ds1 != null)
                        {
                            if (ds1.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                                {
                                    if (_us.Source == "import")
                                    {
                                        DataRow row = ds1.Tables[0].Rows[i];
                                        objmdocIL.Add(new mOrderIL()
                                        {
                                            Id = row["ID"] != DBNull.Value ? Convert.ToInt32(row["ILORDER_ID"]) : 0,
                                            OId = row["OId"] != DBNull.Value ? Convert.ToString(row["ORDER_ID"]) : string.Empty,
                                            Brand_Name = row["BRAND_NAME"] != DBNull.Value ? Convert.ToString(row["BRAND_NAME"]) : string.Empty,
                                            Contract_Date = row["CONTRACT_DATE"] != DBNull.Value ? Convert.ToDateTime(row["CONTRACT_DATE"]) : DateTime.MinValue,
                                            Purch_Organization = row["PURCH_ORGANIZATION"] != DBNull.Value ? Convert.ToString(row["PURCH_ORGANIZATION"]) : string.Empty,
                                            Purchasing_Group = row["PURCHASING_GROUP"] != DBNull.Value ? Convert.ToString(row["PURCHASING_GROUP"]) : string.Empty,
                                            Ship_Mode = row["SHIP_MODE"] != DBNull.Value ? Convert.ToString(row["SHIP_MODE"]) : string.Empty,
                                            Destination = row["DESTINATION"] != DBNull.Value ? Convert.ToString(row["DESTINATION"]) : string.Empty,
                                            Material = row["MATERIAL"] != DBNull.Value ? Convert.ToString(row["MATERIAL"]) : string.Empty,
                                            Qty = row["QTY"] != DBNull.Value ? Convert.ToInt32(row["QTY"]) : 0,
                                            RQty = row["RQTY"] != DBNull.Value ? Convert.ToInt32(row["RQTY"]) : 0,
                                            Price = row["PRICE"] != DBNull.Value ? Convert.ToDecimal(row["PRICE"]) : 0m,
                                            Required_Dili_Date = row["REQUIRED_DILI_DATE"] != DBNull.Value ? Convert.ToDateTime(row["REQUIRED_DILI_DATE"]) : DateTime.MinValue,
                                            Quotation = row["QUOTATION"] != DBNull.Value ? Convert.ToString(row["QUOTATION"]) : string.Empty,
                                            Partner_name = row["PARTNER_NAME"] != DBNull.Value ? Convert.ToString(row["PARTNER_NAME"]) : string.Empty,
                                            Partner_Address = row["PARTNER_ADDRESS"] != DBNull.Value ? Convert.ToString(row["PARTNER_ADDRESS"]) : string.Empty,
                                            End_Cust_Name = row["END_CUST_NAME"] != DBNull.Value ? Convert.ToString(row["END_CUST_NAME"]) : string.Empty,
                                            End_Cust_Address = row["END_CUST_ADDRESS"] != DBNull.Value ? Convert.ToString(row["END_CUST_ADDRESS"]) : string.Empty,
                                            Plant = row["PLANT"] != DBNull.Value ? Convert.ToString(row["PLANT"]) : string.Empty,
                                            Storage_Location = row["STORAGE_LOCATION"] != DBNull.Value ? Convert.ToString(row["STORAGE_LOCATION"]) : string.Empty,
                                            TypeIL = row["TYPEIL"] != DBNull.Value ? Convert.ToString(row["TYPEIL"]) : string.Empty,
                                            UserID = row["USERID"] != DBNull.Value ? Convert.ToString(row["USERID"]) : string.Empty,
                                            IsActive = row["ISACTIVE"] != DBNull.Value ? Convert.ToBoolean(row["ISACTIVE"]) : false,
                                            UserRemark = row["USERREMARK"] != DBNull.Value ? Convert.ToString(row["USERREMARK"]) : string.Empty,
                                            CreateDate = row["CREATEDATE"] != DBNull.Value ? Convert.ToDateTime(row["CREATEDATE"]) : DateTime.MinValue,
                                            UpdateBy = row["UPDATEBY"] != DBNull.Value ? Convert.ToString(row["UPDATEBY"]) : string.Empty,
                                            UpdateDate = row["UPDATEDATE"] != DBNull.Value ? Convert.ToDateTime(row["UPDATEDATE"]) : DateTime.MinValue,
                                            Status = row["STATUS"] != DBNull.Value ? Convert.ToString(row["STATUS"]) : string.Empty,
                                            AttachmentStatus = row["ATTACHMENTSTATUS"] != DBNull.Value ? Convert.ToString(row["ATTACHMENTSTATUS"]) : string.Empty,
                                            BHStatus = row["BHSTATUS"] != DBNull.Value ? Convert.ToString(row["BHSTATUS"]) : string.Empty,
                                            AdminStatus = row["ADMINSTATUS"] != DBNull.Value ? Convert.ToString(row["ADMINSTATUS"]) : string.Empty
                                        });
                                    }
                                    else if (_us.Source == "local")
                                    {
                                        DataRow row = ds1.Tables[0].Rows[i];
                                        objmdocIL.Add(new mOrderIL()
                                        {
                                            Id = row["ILORDER_ID"] != DBNull.Value ? Convert.ToInt32(row["ILORDER_ID"]) : 0,
                                            OId = row["ORDER_ID"] != DBNull.Value ? Convert.ToString(row["ORDER_ID"]) : string.Empty,
                                            Qty = row["QTY"] != DBNull.Value ? Convert.ToInt32(row["QTY"]) : 0,
                                            RQty = row["RQTY"] != DBNull.Value ? Convert.ToInt32(row["RQTY"]) : 0,
                                            Price = row["PRICE"] != DBNull.Value ? Convert.ToDecimal(row["PRICE"]) : 0m,
                                            Vendor_Name = row["VENDOR_NAME"] != DBNull.Value ? Convert.ToString(row["VENDOR_NAME"]) : string.Empty,
                                            Vendor_Supp_Location = row["VENDOR_SUPP_LOCATION"] != DBNull.Value ? Convert.ToString(row["VENDOR_SUPP_LOCATION"]) : string.Empty,
                                            Rashi_Pat_Code = row["RASHI_PAT_CODE"] != DBNull.Value ? Convert.ToString(row["RASHI_PAT_CODE"]) : string.Empty,
                                            Vendor_Part_Code = row["VENDOR_PART_CODE"] != DBNull.Value ? Convert.ToString(row["VENDOR_PART_CODE"]) : string.Empty,
                                            Valuation_Type = row["VALUATION_TYPE"] != DBNull.Value ? Convert.ToString(row["VALUATION_TYPE"]) : string.Empty,
                                            Rashi_Branch_bill_to = row["RASHI_BRANCH_BILL_TO"] != DBNull.Value ? Convert.ToString(row["RASHI_BRANCH_BILL_TO"]) : string.Empty,
                                            Rashi_Branch_Ship_to = row["RASHI_BRANCH_SHIP_TO"] != DBNull.Value ? Convert.ToString(row["RASHI_BRANCH_SHIP_TO"]) : string.Empty,
                                            Contract_ID = row["CONTRACT_ID"] != DBNull.Value ? Convert.ToString(row["CONTRACT_ID"]) : string.Empty,
                                            Payment_Terms = row["PAYMENT_TERMS"] != DBNull.Value ? Convert.ToString(row["PAYMENT_TERMS"]) : string.Empty,
                                            T2_Patner_Name = row["T2_PATNER_NAME"] != DBNull.Value ? Convert.ToString(row["T2_PATNER_NAME"]) : string.Empty,
                                            END_Customer_Name = row["END_CUSTOMER_NAME"] != DBNull.Value ? Convert.ToString(row["END_CUSTOMER_NAME"]) : string.Empty,
                                            END_Cus_Add = row["END_CUS_ADD"] != DBNull.Value ? Convert.ToString(row["END_CUS_ADD"]) : string.Empty,
                                            END_Cust_City = row["END_CUST_CITY"] != DBNull.Value ? Convert.ToString(row["END_CUST_CITY"]) : string.Empty,
                                            PIN_Code = row["PIN_CODE"] != DBNull.Value ? Convert.ToInt32(row["PIN_CODE"]) : 0,
                                            GSTN_No = row["GSTN_NO"] != DBNull.Value ? Convert.ToInt32(row["GSTN_NO"]) : 0,
                                            RDD = row["RDD"] != DBNull.Value ? Convert.ToDateTime(row["RDD"]) : DateTime.MinValue,
                                            TypeIL = row["TYPEIL"] != DBNull.Value ? Convert.ToString(row["TYPEIL"]) : string.Empty,
                                            UserID = row["USERID"] != DBNull.Value ? Convert.ToString(row["USERID"]) : string.Empty,
                                            IsActive = row["ISACTIVE"] != DBNull.Value ? Convert.ToBoolean(row["ISACTIVE"]) : false,
                                            UserRemark = row["USERREMARK"] != DBNull.Value ? Convert.ToString(row["USERREMARK"]) : string.Empty,
                                            CreateDate = row["CREATEDATE"] != DBNull.Value ? Convert.ToDateTime(row["CREATEDATE"]) : DateTime.MinValue,
                                            UpdateBy = row["UPDATEBY"] != DBNull.Value ? Convert.ToString(row["UPDATEBY"]) : string.Empty,
                                            UpdateDate = row["UPDATEDATE"] != DBNull.Value ? Convert.ToDateTime(row["UPDATEDATE"]) : DateTime.MinValue,
                                            Status = row["STATUS"] != DBNull.Value ? Convert.ToString(row["STATUS"]) : string.Empty,
                                            AttachmentStatus = row["ATTACHMENTSTATUS"] != DBNull.Value ? Convert.ToString(row["ATTACHMENTSTATUS"]) : string.Empty,
                                            BHStatus = row["BHSTATUS"] != DBNull.Value ? Convert.ToString(row["BHSTATUS"]) : string.Empty,
                                            AdminStatus = row["ADMINSTATUS"] != DBNull.Value ? Convert.ToString(row["ADMINSTATUS"]) : string.Empty
                                        });
                                    }
                                }
                                SuccessFlag = "T";
                            }
                            else
                            {
                                SuccessFlag = "F";
                                //_Return = "i~200~o-c-1~No Record Found";
                                _Return = _cc.Message("i", "Record Not Found");
                            }
                        }
                    }
                    else
                    {
                        SuccessFlag = "F";
                        //_Return = "i~200~o-c-1~Branch Head No Record Found";
                        _Return = _cc.Message("i", "Branch Head No Record Found");
                    }
                }
                else
                {
                    SuccessFlag = "F";
                    //_Return = "i~200~o-c-1~You Are no a Branch Head";
                    _Return = _cc.Message("i", "You Are no a Branch Head");
                }


            }
            catch (Exception ex)
            {
                //CLIB.RollBack();
                SuccessFlag = "F";
                //_Return = "ex~700~o-c-1~" + ex.Message;
                _Return = _cc.Message("ex", ex.Message);
            }

            finally
            {
                // Optionally close connection here if not handled inside the `Clib` class
                if (_us.querytype == "1")
                {
                    //CLIB.ConnectionClose();
                    //CLIB1.ConnectionClose();
                }
            }

            var response = (Object)null;
            if (SuccessFlag == "T")
            {
                response = new
                {
                    Success = true,
                    Responsedata = objmdocIL,
                    ResponsedataEmail = objEmatrix,
                };
                return Ok(response);
            }
            else
            {
                response = new
                {
                    Success = false,
                    Responsedata = _Return,
                };
                return Ok(response);
            }
        }

        public static async Task<List<MEmployeeRecordC4C>> GetChampionsAndBDMs(string username, string password)
        {
            try
            {
                // Validate credentials
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    throw new ArgumentException("Username and password cannot be empty");
                }

                var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));
                var employeeUrl = "https://my362233.crm.ondemand.com/sap/c4c/odata/v1/c4codataapi/EmployeeBasicDataCollection/?$filter=(JobName eq 'Branch Head') and UserLockedIndicator eq false";

                using (var client = new HttpClient())
                {
                    // Configure timeout (recommended)
                    client.Timeout = TimeSpan.FromSeconds(30);

                    var employeeRequest = new HttpRequestMessage(HttpMethod.Get, employeeUrl);
                    employeeRequest.Headers.Add("Authorization", $"Basic {credentials}");
                    employeeRequest.Headers.Add("Accept", "application/xml");
                    employeeRequest.Headers.Add("Cookie", "sap-usercontext=sap-client=205");

                    var employeeResponse = await client.SendAsync(employeeRequest);

                    if (employeeResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        throw new UnauthorizedAccessException("Invalid C4C API credentials");
                    }

                    employeeResponse.EnsureSuccessStatusCode();

                    var employeeContent = await employeeResponse.Content.ReadAsStringAsync();
                    return ParseEmployeeData(employeeContent);
                }
            }
            catch (Exception ex)
            {
                // Log error here (consider using ILogger)
                throw new ApplicationException("Failed to retrieve employee data from C4C", ex);
            }
        }

        private static List<MEmployeeRecordC4C> ParseEmployeeData(string xmlContent)
        {
            try
            {
                var xmlEmployeeResponse = XDocument.Parse(xmlContent);
                XNamespace atomNs = "http://www.w3.org/2005/Atom";
                XNamespace dNs = "http://schemas.microsoft.com/ado/2007/08/dataservices";

                return xmlEmployeeResponse.Descendants(atomNs + "entry")
                    .Select(r => new MEmployeeRecordC4C
                    {
                        EmployeeID = r.Descendants(dNs + "EmployeeID").FirstOrDefault()?.Value,
                        FormattedName = r.Descendants(dNs + "FormattedName").FirstOrDefault()?.Value,
                        City = r.Descendants(dNs + "City").FirstOrDefault()?.Value,
                        Mobile = r.Descendants(dNs + "Mobile").FirstOrDefault()?.Value,
                        JobName = r.Descendants(dNs + "JobName").FirstOrDefault()?.Value,
                        Email = r.Descendants(dNs + "Email").FirstOrDefault()?.Value,
                        UserLockedIndicator = r.Descendants(dNs + "UserLockedIndicator").FirstOrDefault()?.Value,
                        BusinessPartnerID = r.Descendants(dNs + "BusinessPartnerID").FirstOrDefault()?.Value
                    })
                    .Where(emp => !string.IsNullOrEmpty(emp.Email) &&
                           emp.Email.EndsWith("@rptechindia.com", StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to parse employee data", ex);
            }
        }

        public static async Task<List<mEmployeeterritoryRecordC4C>> GetC4CTerritoryBDMs(string username, string password)
        {
            try
            {
                // Validate credentials
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    throw new ArgumentException("Username and password cannot be empty");
                }

                var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));
                var territory = "https://my362233.crm.ondemand.com/sap/c4c/odata/v1/c4codataapi/SalesTerritoryCollection";

                using (var client = new HttpClient())
                {
                    // Configure timeout (recommended)
                    client.Timeout = TimeSpan.FromSeconds(30);

                    var employeeRequest = new HttpRequestMessage(HttpMethod.Get, territory);
                    employeeRequest.Headers.Add("Authorization", $"Basic {credentials}");
                    employeeRequest.Headers.Add("Accept", "application/xml");
                    employeeRequest.Headers.Add("Cookie", "sap-usercontext=sap-client=205");

                    var employeeResponse = await client.SendAsync(employeeRequest);

                    if (employeeResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        throw new UnauthorizedAccessException("Invalid C4C API credentials");
                    }

                    employeeResponse.EnsureSuccessStatusCode();

                    var employeeContent = await employeeResponse.Content.ReadAsStringAsync();
                    return ParseterritoryData(employeeContent);
                }
            }
            catch (Exception ex)
            {
                // Log error here (consider using ILogger)
                throw new ApplicationException("Failed to retrieve employee data from C4C", ex);
            }
        }

        private static List<mEmployeeterritoryRecordC4C> ParseterritoryData(string xmlContent)
        {
            try
            {
                var xmlEmployeeResponse = XDocument.Parse(xmlContent);
                XNamespace atomNs = "http://www.w3.org/2005/Atom";
                XNamespace dNs = "http://schemas.microsoft.com/ado/2007/08/dataservices";

                return xmlEmployeeResponse.Descendants(atomNs + "entry")
                    .Select(r => new mEmployeeterritoryRecordC4C
                    {
                        Id = r.Descendants(dNs + "Id").FirstOrDefault()?.Value,
                        Name = r.Descendants(dNs + "Name").FirstOrDefault()?.Value,
                        ParentID = r.Descendants(dNs + "ParentID").FirstOrDefault()?.Value,
                        EmployeeResponsible = r.Descendants(dNs + "EmployeeResponsible").FirstOrDefault()?.Value,
                        HierarchyLevelCode = r.Descendants(dNs + "HierarchyLevelCode").FirstOrDefault()?.Value,
                        HierarchyLevelCodeText = r.Descendants(dNs + "HierarchyLevelCodeText").FirstOrDefault()?.Value,
                        EntityLastChangedOn = r.Descendants(dNs + "EntityLastChangedOn").FirstOrDefault()?.Value,
                        ETag = r.Descendants(dNs + "ETag").FirstOrDefault()?.Value
                    })
                    .Where(emp => !string.IsNullOrEmpty(emp.EmployeeResponsible)).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to parse employee data", ex);
            }
        }

        [HttpPost]
        [Route("SaveAdminOrderLoading")]
        public async Task<IActionResult> SaveOrderData([FromForm] IFormFile File, [FromForm] int OId, [FromForm] string UserId, [FromForm] string Remark, [FromForm] string status, [FromForm] string Tokan)
        {
            string SuccessFlag = "F";
            string _Return = "";
            string Message = "";
            string UPD = string.Empty;
            string _Status = "T";
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(Tokan));
            string connString = _dal.GetConnectionString(Tokan);
            globalservices.CommanClass _cc = new CommanClass();

            try
            {
                //string connString = _dal.GetConnectionString(Tokan);
                _clib = new Clib(connString);
                _clib.Connect();
                _clib.Begin();

                var formCollection = await Request.ReadFormAsync();

                string jsonString = Convert.ToString(formCollection["Data"]);
                string PriorityStatus = Convert.ToString(formCollection["Priority"]);
                if (!string.IsNullOrEmpty(jsonString))
                {
                    var jsonArray = JArray.Parse(jsonString);
                    List<string> skippedOids = new();

                    foreach (var order in jsonArray.Children())
                    {
                        var orderId = order.Value<int>("OId");
                        var isSelected = order.Value<bool>("selected");
                        var remarkD = order.Value<string>("remark");
                        var rows = order["rows"] as JArray;
                        if (!isSelected)
                            continue;
                        var formFile = formCollection.Files.FirstOrDefault(f => f.Name == $"file_{orderId}");
                        string newFileName = null;
                        string ReamrkAd = string.IsNullOrWhiteSpace(remarkD) ? null : remarkD;
                        if (PriorityStatus != "1" && (formFile == null || formFile.Length == 0) && string.IsNullOrWhiteSpace(remarkD))
                        {
                            skippedOids.Add(orderId.ToString());
                            SuccessFlag = "F";
                            //_Return = "ex~700~o-c-1~Skipping OId {orderId}: Missing file and remark (Priority ≠ 1)";
                            _Return = _cc.Message("ex", "Skipping OId {orderId}: Missing file and remark (Priority ≠ 1)");
                            continue;
                        }

                        if (formFile != null && formFile.Length > 0)
                        {
                            // ✅ Create unique file name
                            var extension = Path.GetExtension(formFile.FileName);
                            newFileName = $"OId_{orderId}_{DateTime.Now:yyyyMMdd_HHmmss}{extension}";
                            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "adminorderloading");

                            if (!Directory.Exists(uploadFolder))
                            {
                                Directory.CreateDirectory(uploadFolder);
                            }

                            var filePath = Path.Combine(uploadFolder, newFileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await formFile.CopyToAsync(stream);
                            }
                        }

                        var Astatus = order.Value<string>("AdminStatus") ?? "N/A";
                        var typeIL = order.Value<string>("TypeIL")?.ToLower(); // ensure 

                        StringBuilder htmlBody = new StringBuilder();
                        htmlBody.Append("<h3>Selected Order Loading Records</h3>");
                        htmlBody.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse: collapse; font-family: Arial;'>");
                        htmlBody.Append("<thead><tr>");
                        htmlBody.Append("<th>OId</th>");

                        if (typeIL == "import")
                        {
                            htmlBody.Append("<th>Material</th>");
                            htmlBody.Append("<th>Qty</th>");
                            htmlBody.Append("<th>Price</th>");
                            htmlBody.Append("<th>Brand Name</th>");
                            htmlBody.Append("<th>Plant</th>");
                            htmlBody.Append("<th>Purch_Organization</th>");
                            htmlBody.Append("<th>Purchasing_Group</th>");
                            htmlBody.Append("<th>Ship_Mode</th>");
                            htmlBody.Append("<th>Destination</th>");
                        }
                        else if (typeIL == "local")
                        {
                            htmlBody.Append("<th>Vendor Name</th>");
                            htmlBody.Append("<th>Vendor Location</th>");
                            htmlBody.Append("<th>Rashi Pat Code</th>");
                            htmlBody.Append("<th>Valuation Type</th>");
                            htmlBody.Append("<th>Contract ID</th>");
                            htmlBody.Append("<th>Payment Terms</th>");
                            htmlBody.Append("<th>Rashi Branch Ship To</th>");
                            htmlBody.Append("<th>RDD</th>");
                        }

                        htmlBody.Append("<th>Status</th>");
                        htmlBody.Append("</tr></thead><tbody>");

                        foreach (var row in order["rows"])
                        {
                            string updateDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            var oId = row.Value<int>("OId");
                            var Id = row.Value<int>("Id");
                            var remarkQty = row.Value<int?>("remarkQty") ?? 0;
                            var updateBy = UserId;

                            if (typeIL == "import")
                            {
                                var material = row.Value<string>("Material");
                                var qty = row.Value<int>("Qty");
                                var BHRemark = row.Value<string>("BHRemark");
                                var price = row.Value<decimal>("Price");
                                var BrandName = row.Value<string>("Brand_Name");
                                var Plant = row.Value<decimal>("Plant");
                                var PurchOrganization = row.Value<string>("Purch_Organization");
                                var PurchasingGroup = row.Value<string>("Purchasing_Group");
                                var ShipMode = row.Value<string>("Ship_Mode");
                                var Destination = row.Value<string>("Destination");

                                htmlBody.Append("<tr>");
                                htmlBody.Append($"<td>{orderId}</td>");
                                htmlBody.Append($"<td>{material}</td>");
                                htmlBody.Append($"<td>{qty}</td>");
                                htmlBody.Append($"<td>{price}</td>");
                                htmlBody.Append($"<td>{BrandName}</td>");
                                htmlBody.Append($"<td>{Plant}</td>");
                                htmlBody.Append($"<td>{PurchOrganization}</td>");
                                htmlBody.Append($"<td>{PurchasingGroup}</td>");
                                htmlBody.Append($"<td>{ShipMode}</td>");
                                htmlBody.Append($"<td>{Destination}</td>");
                                htmlBody.Append($"<td>{status}</td>");
                                htmlBody.Append("</tr>");

                                UPD = $"UPDATE IMPORTLOCAL_ORDERUPLOAD set UpdateByAdmin='{updateBy}',AdminStatus='{status}',AdminRemark='{Remark}',UpdateDateAdmin='{updateDate}'" +
                                    $"where OId={oId}";
                            }
                            else if (typeIL == "local")
                            {
                                var vendorName = row.Value<string>("Vendor_Name");
                                var vendorLocation = row.Value<string>("Vendor_Supp_Location");
                                var rashiPatCode = row.Value<string>("Rashi_Pat_Code");
                                var valuationType = row.Value<string>("Valuation_Type");
                                var contractId = row.Value<string>("Contract_ID");
                                var paymentTerms = row.Value<string>("Payment_Terms");
                                var rdd = row.Value<string>("RDD");
                                var RashiBranchShipto = row.Value<string>("Rashi_Branch_Ship_to");

                                htmlBody.Append("<tr>");
                                htmlBody.Append($"<td>{oId}</td>");
                                htmlBody.Append($"<td>{vendorName}</td>");
                                htmlBody.Append($"<td>{vendorLocation}</td>");
                                htmlBody.Append($"<td>{rashiPatCode}</td>");
                                htmlBody.Append($"<td>{valuationType}</td>");
                                htmlBody.Append($"<td>{contractId}</td>");
                                htmlBody.Append($"<td>{paymentTerms}</td>");
                                htmlBody.Append($"<td>{RashiBranchShipto}</td>");
                                htmlBody.Append($"<td>{rdd}</td>");
                                htmlBody.Append($"<td>{status}</td>");
                                htmlBody.Append("</tr>");

                                UPD = $"UPDATE IMPORTLOCAL_ORDERUPLOAD set Rashi_Branch_Ship_to='{RashiBranchShipto}', UpdateByAdmin='{updateBy}',AdminStatus='{status}',AdminRemark='{Remark}',UpdateDateAdmin='{updateDate}'" +
                                     $"where OId={oId}";
                            }

                            if (!_clib.ExecuteTSQL(UPD))
                            {
                                SuccessFlag = "F";
                                _Status = "F";
                                //_Return = "e~500~o-c-1~Error In Record Saving";
                                _Return = _cc.Message("e", "Record Not Saving");
                                break;
                            }
                        }
                        if (_Status == "T")
                        {
                            SuccessFlag = "T";
                            _clib.Commit();
                            htmlBody.Append("</tbody></table>");
                            Message = "s~200~o-c-1~File " + status + " successfully";
                            sendmail(htmlBody.ToString());
                        }
                        else
                        {
                            _clib.RollBack();
                            SuccessFlag = "F";
                           // _Return = "s~200~o-c-1~Data not saved";
                            _Return = _cc.Message("e", "Record Not Saving");
                        }

                    }
                    //_Return = "s~200~o-c-1~File " + status + " successfully";
                    _Return = _cc.Message("s", "File " + status + " successfully");
                }

                Message = "Data saved";
                // Process Remark, OId, UserId as needed...
            }
            catch (Exception ex)
            {

                SuccessFlag = "F";
                //_Return = "ex~700~o-c-1~" + ex.Message;
                _Return = _cc.Message("ex", ex.Message);
            }
            if (SuccessFlag == "T")
            {
                var response = new
                {
                    Success = true,
                    Responsedata = _Return,
                };
                return Ok(response);
            }
            else
            {
                var response = new
                {
                    Success = false,
                    Responsedata = _Return,
                };
                return Ok(response);
            }

            return Ok(new { Success = true, Message = "Data saved" });
        }

    }
}
