using System;
using System.Data;
using System.Text.RegularExpressions;
using clib;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace QRBarcode
{
    public class TokenAndSalt
    {
        private Clib _clib;

        private string GetConnectionString()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // Ensure this works in your hosting context
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            IConfiguration config = builder.Build();

            return config.GetConnectionString("serverConnection");
        }

        public string TokenAndSaltdata(string companyid)
        {
            string result;
            try
            {
                string query = $@"
                    SELECT R.SECURITY_CODE, C.SALTVALUE
                    FROM REGISTRATION R
                    JOIN COMPANY C ON C.COMPANYID = R.COMPANYID
                    WHERE C.COMPANYID = {companyid}";

                string connectionString = GetConnectionString();
                _clib = new Clib(connectionString);
                DataSet ds = _clib.Select(query);

                if (ds?.Tables[0].Rows.Count > 0)
                {
                    result = Convert.ToString(ds.Tables[0].Rows[0][0]);
                }
                else
                {
                    result = "0";
                }
            }
            catch (Exception)
            {
                result = "E";
            }
            finally
            {
                _clib?.ConnectionClose();
            }

            return result;
        }
    }
}
