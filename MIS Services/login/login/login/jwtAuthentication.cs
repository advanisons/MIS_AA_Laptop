using System;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace login
{
	public class jwtAuthentication
	{
        
        public string GenerateJwtToken(string licencekey, string securitycode,string _key,string issuer)
        {
            
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[] {
                new Claim(ClaimTypes.Name, licencekey),
                new Claim(ClaimTypes.Authentication, securitycode)
            };
            var token = new JwtSecurityToken(
              issuer,
               issuer,
                claims,
                expires: DateTime.Now.AddHours(6),
                signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        //public List<Claim> DecodeJwtToken(string token, string secretKey)
        //{
        //    var claimsList = new List<Claim>();

        //    try
        //    {
        //        var tokenHandler = new JwtSecurityTokenHandler();
        //        var key = Encoding.UTF8.GetBytes(secretKey);

        //        var validationParameters = new TokenValidationParameters
        //        {
        //            ValidateIssuer = false,  // Adjust as per your token configuration
        //            ValidateAudience = false, // Adjust as per your token configuration
        //            ValidateLifetime = true,
        //            ValidateIssuerSigningKey = true,
        //            IssuerSigningKey = new SymmetricSecurityKey(key)
        //        };

        //        var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

        //        // Extract claims and add them to the list
        //        claimsList.AddRange(principal.Claims);

        //        Console.WriteLine("Token is valid.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Token validation failed: {ex.Message}");
        //    }

        //    return claimsList;
        //}
    }
}

