using System.Text.Json.Serialization;

namespace missapreports.Model.Sap
{
    public class mPlantBrand
    {
        public string mandt { get; set; }

        [JsonPropertyName("TODAY_SALES")]
        public double todaysales { get; set; }
        public string curdate { get; set; }
        [JsonPropertyName("YESTERDAY_SALES")]
        public double yesterdaysales { get; set; }
        public string previousdate { get; set; }

        [JsonPropertyName("MONTHLY_SALES")]
        public double monthlysales { get; set; }

        [JsonPropertyName("YEARLY_SALES")]
        public double yearlysales { get; set; }

        [JsonPropertyName("BRAND_CODE")]
        public string brandcode { get; set; }

        [JsonPropertyName("MAIL_ID")]
        public string mailid { get; set; }

        [JsonPropertyName("SALES_OFFICE")]
        public string salesoffice { get; set; }

        public string branchname { get; set; }

        public string vkorg { get; set; }

        public string ekgrp { get; set; }

        [JsonPropertyName("MVGR1")]
        public string mvgr1 { get; set; }

        [JsonPropertyName("BEZEI")]
        public string bezei { get; set; }

        public string type { get; set; }

        public string zcheck { get; set; }

        public string zuser { get; set; }

        public string zdate { get; set; }

        public string time { get; set; }

    }
}
