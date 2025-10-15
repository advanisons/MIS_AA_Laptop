using System.Collections.Generic;

namespace reportengine.Model
{
    public class mDashboardChart
    {
        public mDashboardChart()
        {
            this.data = new List<List<object>>();
        }
        public string name { get; set; }
        public List<List<object>> data { get; set; }

    }


}
