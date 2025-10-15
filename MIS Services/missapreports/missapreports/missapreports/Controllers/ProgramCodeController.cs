using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using hp.Service;
using Microsoft.AspNetCore.Mvc;
using static System.Net.WebRequestMethods;

namespace hp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProgramCodeController : Controller
    {

        [HttpGet("HPprogramcode")]
        public async Task<string> HPprogramcode()
        {

            // You can call OAuthService here too
            var authService = new RPTechOAuthService();
            var token = await authService.RPTechGetTokenAsync();
            string _accesstoken = token.Access_Token;


            using var httpClient = new HttpClient();

            // API endpoint
            var requestUrl = "https://partner.api.hp.com/partner-data/compensation/v1/program?partnerid=70619667&quarter=Q2-25&page=1&pageSize=500";

            // Create request
            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);

            // Add headers
            request.Headers.Add("x-api-key", "457466a11d144a76830fec87e7eb6780");
            request.Headers.Add("token", _accesstoken);
            request.Headers.Add("Cookie", "HPIUID=qmgMH0e2S5aqkNrwh9s91z; HPIUID=8MgVPSn2gickbA1Has8Hw1");

            // Send request
            var response = await httpClient.SendAsync(request);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Request failed: {response.StatusCode} - {response.ReasonPhrase}");
                Console.WriteLine($"Response body: {responseContent}");
                throw new Exception($"HP API error: {responseContent}");
            }

            return responseContent; // or deserialize into a model if needed
        }

    }




}

