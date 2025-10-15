namespace rptech.Model
{
    public class mOrderLoading
    {
       
    }
    public class OrderLoadingDto
    {
        public string Tokan { get; set; }
        public string UserId { get; set; }
        public string Data { get; set; }
    }

    public class mOrder
    {
        public int Id { get; set; }
        public int OId { get; set; }
        public int Line_Item { get; set; }
        public string Material { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public int Plant { get; set; }
        public string Sloc { get; set; }
        public string isactive { get; set; }
        public string Userid { get; set; }
        public string CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateDate { get; set; }
        public string Status { get; set; }
        public string AttachmentStatus { get; set; }
    }

    public class mOrderIL
    {
        public int Id { get; set; }
        public string OId { get; set; }  // Changed from int to string based on SQL type
        public string Brand_Name { get; set; }
        public DateTime Contract_Date { get; set; }
        public string Purch_Organization { get; set; }
        public string Purchasing_Group { get; set; }
        public string Ship_Mode { get; set; }
        public string Destination { get; set; }
        public string Material { get; set; }
        public int Qty { get; set; }
        public int RQty { get; set; }  // New field
        public decimal Price { get; set; }
        public DateTime Required_Dili_Date { get; set; }  // New field
        public string Quotation { get; set; }  // New field
        public string Partner_name { get; set; }  // New field
        public string Partner_Address { get; set; }  // New field
        public string End_Cust_Name { get; set; }  // New field
        public string End_Cust_Address { get; set; }  // New field
        public string Plant { get; set; }  // Changed from int to string based on SQL type
        public string Storage_Location { get; set; }  // Changed from Sloc
        public string Vendor_Name { get; set; }
        public string Vendor_Supp_Location { get; set; }
        public string Rashi_Pat_Code { get; set; }
        public string Vendor_Part_Code { get; set; }
        public string Valuation_Type { get; set; }
        public string Rashi_Branch_bill_to { get; set; }
        public string Rashi_Branch_Ship_to { get; set; }
        public string Contract_ID { get; set; }
        public string Payment_Terms { get; set; }
        public string T2_Patner_Name { get; set; }
        public string END_Customer_Name { get; set; }
        public string END_Cus_Add { get; set; }
        public string END_Cust_City { get; set; }
        public int PIN_Code { get; set; }
        public int GSTN_No { get; set; }
        public DateTime RDD { get; set; }
        public string TypeIL { get; set; }  // New field
        public string UserID { get; set; }
        public bool IsActive { get; set; }  // Changed from string to bool
        public string UserAttachment { get; set; }
        public string UserRemark { get; set; }  // New field
        public DateTime CreateDate { get; set; }  // Changed from string to DateTime
        public string UpdateBy { get; set; }
        public DateTime UpdateDate { get; set; }  // Changed from string to DateTime
        public string Status { get; set; }  // Calculated field
        public string AttachmentStatus { get; set; }  // Calculated field
        public string UpdateByBH { get; set; }
        public string BHStatus { get; set; }
        public string BHRemark { get; set; }
        public DateTime UpdateDateBH { get; set; }  // New field
        public string AdminAttachment { get; set; }  // New field
        public string AdminRemark { get; set; }
        public string AdminStatus { get; set; }
        public string ResponsiveUSER { get; set; }
    }

    public class mEamilMatrix
    {
        public int Id { get; set; }
        public string Priority { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public string Project { get; set; }
    }
    public class MEmployeeRecordC4C
    {
        public string EmployeeID { get; set; }
        public string FormattedName { get; set; }
        public string City { get; set; }
        public string Mobile { get; set; }
        public string JobName { get; set; }
        public string Email { get; set; }
        public string UserLockedIndicator { get; set; }
        public string BusinessPartnerID { get; set; }
    }

    public class mEmployeeterritoryRecordC4C
    {
        public string Name { get; set; }
        public string ParentID { get; set; }
        public string EmployeeResponsible { get; set; }
        public string HierarchyLevelCode { get; set; }
        public string HierarchyLevelCodeText { get; set; }
        public string Id { get; set; }
        public string EntityLastChangedOn { get; set; }
        public string ETag { get; set; }
    }
}
