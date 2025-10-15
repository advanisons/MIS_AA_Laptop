using System;
//using hp.Model.AuthToken;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using missapreports.Model.AuthToken;

namespace hp.Service
{
	public class RPTechOAuthService
	{


        string _tokenUrl = "https://login.external.hp.com/as/token.oauth2";
        string _clientId = "90d9eb8c-31f0-44c1-afb7-b5aa4f3ccc71";
        string _clientSecret = "6y3a3KweHqYOpYKjOQbohZBikZrU8q7JtZi8V1PgYsH1cZZ6HI";

      
        public async Task<mHpOAuthTokenResponse> RPTechGetTokenAsync()
        {
            using var httpClient = new HttpClient();

            var clientId = _clientId;       // your HP client_id
            var clientSecret = _clientSecret; // your HP client_secret

            //Encode credentials for Basic Auth
            var basicAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));

            //Use the endpoint *without* query string
            var requestUrl = "https://login.external.hp.com/as/token.oauth2";

            // Prepare form body (Postman uses this)
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials")
            });

            //Set required headers only
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", basicAuth);
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));

            //POST
            var response = await httpClient.PostAsync(requestUrl, content);

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"{response.StatusCode} - {response.ReasonPhrase}");
                Console.WriteLine($"Body: {json}");
                throw new Exception($"HP OAuth failed: {json}");
            }

            return JsonSerializer.Deserialize<mHpOAuthTokenResponse>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

    }
}

