//using System.ComponentModel.DataAnnotations;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Configuration;
//using clib;
//using System;

//namespace QRBarcode.Pages
//{
//    public class IndexModel : PageModel
//    {
//        private clib.Clib _clib;
//        private readonly ILogger<IndexModel> _logger;
//        private readonly IConfiguration _configuration;

//        public IndexModel(ILogger<IndexModel> logger, IConfiguration configuration)
//        {
//            _logger = logger;
//            _configuration = configuration;
//        }

//        public string StatusMessage { get; set; }

//        [BindProperty(SupportsGet = true)]
//        public string resethelper { get; set; }

//        [BindProperty(SupportsGet = true)]
//        public string qb { get; set; }

//        [BindProperty(SupportsGet = true)]
//        public string signature { get; set; }

//        public void OnGet()
//        {
//            _logger.LogInformation($"Received Query Parameters - ResetHelper: {resethelper}, Module: {qb}, Signature: {signature}");

//            if (string.IsNullOrEmpty(resethelper) || string.IsNullOrEmpty(qb) || string.IsNullOrEmpty(signature))
//            {
//                _logger.LogWarning("🔴 Missing query parameters. Redirecting to Error page.");
//                // Return the redirect to the error page here
//                Response.Redirect("/Error");
//            }
//            else
//            {

//                HttpContext.Session.SetString("resethelper", resethelper);
//                HttpContext.Session.SetString("qb", qb);
//                HttpContext.Session.SetString("signature", signature);

//                var storedQb = HttpContext.Session.GetString("qb"); // ✅ works acr


//                //_logger.LogInformation("All query parameters are present.");
//                //TempData["resethelper"] = resethelper;
//                //TempData["qb"] = qb;
//                //TempData["signature"] = signature;

//                Response.Redirect(qb);
//                /* switch (qb)
//                 {
//                     case "lrlabel":
//                         Response.Redirect("/LRLabel");
//                         break;
//                     case "barcodecreation":
//                         Response.Redirect("/boxcreation");
//                         break;
//                     case "craqc":
//                         Response.Redirect("/CraQC");
//                         break;

//                 }*/





//            }
//        }


//        public IActionResult OnPost()
//        {
//            if (ModelState.IsValid)
//            {
//                // Handle the password update here
//                // Example: Update the password in your database or authentication system
//                StatusMessage = "Password updated successfully!";
//                return Page(); // Return the current page
//            }

//            // If model is invalid, stay on the page and show validation errors
//            StatusMessage = "❌ Failed to update password. Please check your input.";
//            return Page();
//        }
//    }
//}


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System;

namespace QRBarcode.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IConfiguration _configuration;

        public IndexModel(ILogger<IndexModel> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public string StatusMessage { get; set; }

        [BindProperty(SupportsGet = true)]
        public string resethelper { get; set; }

        [BindProperty(SupportsGet = true)]
        public string qb { get; set; }

        [BindProperty(SupportsGet = true)]
        public string signature { get; set; }

        public void OnGet()
        {
            // Log incoming query params
            _logger.LogInformation($"Received Query Parameters - ResetHelper: {resethelper}, Module: {qb}, Signature: {signature}");

            // ✅ If missing, try to restore from Session
            if (string.IsNullOrEmpty(resethelper) ||
                string.IsNullOrEmpty(qb) ||
                string.IsNullOrEmpty(signature))
            {
                resethelper = HttpContext.Session.GetString("resethelper");
                qb = HttpContext.Session.GetString("qb");
                signature = HttpContext.Session.GetString("signature");

                _logger.LogInformation($"Restored from Session - ResetHelper: {resethelper}, Module: {qb}, Signature: {signature}");
            }
            else
            {
                // ✅ If query params are present, save them into Session
                HttpContext.Session.SetString("resethelper", resethelper);
                HttpContext.Session.SetString("qb", qb);
                HttpContext.Session.SetString("signature", signature);
             }

            // ✅ If still missing after session restore → redirect to error
            if (string.IsNullOrEmpty(resethelper) ||
                string.IsNullOrEmpty(qb) ||
                string.IsNullOrEmpty(signature))
            {
                _logger.LogWarning("🔴 No valid parameters found (query + session). Redirecting to Error page.");
                Response.Redirect("/Error");
                return;
            }

            _logger.LogInformation("✅ Parameters available. Redirecting...");
            Response.Redirect(qb);
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                // Example action (adjust to your need)
                StatusMessage = "Password updated successfully!";
                return Page();
            }

            StatusMessage = "❌ Failed to update password. Please check your input.";
            return Page();
        }
    }
}
