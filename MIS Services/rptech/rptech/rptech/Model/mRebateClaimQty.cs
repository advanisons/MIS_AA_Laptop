namespace rptech.Model
{
    public class mRebateClaimQtySum
    {
        public string shipcode { get; set; }
        public string shipname { get; set; }
        public string matnr { get; set; }
        public string qty { get; set; }
        public string claimvalue { get; set; }
        public string rebvalue { get; set; }

    }
    public class mRebateClaimQtyDtl
    {
        public string shipcode { get; set; }
        public string shipname { get; set; }
        public string matnr { get; set; }
        public string qty { get; set; }
        public string claimvalue { get; set; }
        public string rebvalue { get; set; }
        public string invoiceno { get; set; }

    }
}
