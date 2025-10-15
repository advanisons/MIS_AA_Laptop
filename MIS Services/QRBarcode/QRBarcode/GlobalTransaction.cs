using System;
using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;
using clib;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

namespace QRBarcode
{
	public class GlobalTransaction
	{
        public DataSet GlobalTransactions(string token, string querytype, string fromdate, string todate,  string rectypeid, string location, string recordid, string reportname)
        {
            var dsdata = new DataSet();

            try
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                IConfiguration config = builder.Build();

                using var conn = new SqlConnection(config.GetConnectionString(token));
                using var cmd = new SqlCommand("GlobalRecord_Get", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@QueryType", querytype);
                cmd.Parameters.AddWithValue("@Fromdate", fromdate);
                cmd.Parameters.AddWithValue("@Todate", todate);
                cmd.Parameters.AddWithValue("@RECORDTYPEID", rectypeid);
                cmd.Parameters.AddWithValue("@LOCAITONID", location);
                cmd.Parameters.AddWithValue("@RECORDID", recordid);
                cmd.Parameters.AddWithValue("@REPORTNAME", reportname);
                using var adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dsdata);
                conn.Close();
            }
            catch (Exception)
            {
                dsdata = null;
            }

            return dsdata;
        }
           

           
        }



    
}

