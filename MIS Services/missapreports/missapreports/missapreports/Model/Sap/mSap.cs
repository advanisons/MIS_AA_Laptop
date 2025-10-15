using System.Text.Json.Serialization;

namespace missapreports.Model.Sap
{
    public class mSap
    {
    }

    public class mBrandPlant
    {
        public string reftype { get; set; }
        public List<mBrandPlantDtl> BrandPlantDtl { get; set; }
    }

    public class mBrandPlantDtl
    {
        public string refcode { get; set; }
        public string plantname { get; set; }

        public string mvgr1 { get; set; }
    }
    
}
