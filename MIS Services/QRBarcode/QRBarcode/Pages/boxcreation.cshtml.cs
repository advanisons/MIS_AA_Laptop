using clib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Data;
using System.Text;

namespace QRBarcode.Pages
{
    public class boxcreationModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private clib.Clib _clib;
   
        string svalue = "";
        string tokandata;

        public string resethelper { get; set; }
        public string qb { get; set; }
        public string signature { get; set; }

        public boxcreationModel(IConfiguration configuration)
        {
            _configuration = configuration;

        }
        [BindProperty(SupportsGet = true)]
        public string registrationdetailid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string querytypeid { get; set; }
        [BindProperty(SupportsGet = true)]
        public string crano { get; set; }
        [BindProperty(SupportsGet = true)]
        public string material { get; set; }

        [BindProperty(SupportsGet = true)]
        public int boxno { get; set; }

        [BindProperty(SupportsGet = true)]
        public string recordid { get; set; }

        [BindProperty(SupportsGet = true)]
        public string barcodedata { get; set; }
        [BindProperty(SupportsGet = true)]
        public int count { get; set; }

        [BindProperty(SupportsGet = true)]
        public string wbcnp { get; set; }





        public void OnGet()
        {
            //resethelper = TempData["resethelper"] as string;
            //qb = TempData["qb"] as string;
            //signature = TempData["signature"] as string;
            resethelper = HttpContext.Session.GetString("resethelper");
            qb = HttpContext.Session.GetString("qb");
            signature = HttpContext.Session.GetString("signature");


            // Split the resetHelperdata
            string[] resetHelperdataArray = resethelper.Split("yC0dE9xZz");
            string[] signaturedataArray = signature.Split("iqkk56");
            if (resetHelperdataArray.Length < 2)
            {
                Console.WriteLine("?? Invalid resetHelperdata format. Redirecting to Index.");
                Response.Redirect("/Error");
            }

            registrationdetailid = resetHelperdataArray[1];

            querytypeid = signaturedataArray[0];
            crano = signaturedataArray[1];
            material = signaturedataArray[2];
            boxno = int.Parse(signaturedataArray[3]);
            recordid = signaturedataArray[4];




            _clib = new Clib(_configuration.GetConnectionString("serverConnection"));


            string query = "SELECT R.USER_EMAILID, R.REGISTRATION_ID,R.SECURITY_CODE, C.SALTVALUE " +
                          "FROM REGISTRATION R " +
                          "JOIN COMPANY C ON C.COMPANYID = R.COMPANYID " +
                          "WHERE R.REGISTRATION_ID =" + registrationdetailid;

            DataSet ds = _clib.Select(query);
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                Console.WriteLine("?? No data found for registration ID. Redirecting to Index.");
                Response.Redirect("/Error");
            }

            svalue = Convert.ToString(ds.Tables[0].Rows[0]["SALTVALUE"]);
            tokandata = Convert.ToString(ds.Tables[0].Rows[0]["SECURITY_CODE"]);






        }



    }
}
