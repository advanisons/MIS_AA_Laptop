using System;
using clib;
using System.Data;

namespace fileupload
{
	public class FileUploadCommanClass
	{
        public string GenerateServerRegView(DataSet ds, string tokan)
        {
            Helper.Dal _dal = new Helper.Dal();
            //clib.Clib _clib = new Clib(_dal.GetConnectionString(tokan));
            string _Status = "1"; // Default status
            DataTable _dt = new DataTable();
            try
            {              
                
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    clib.Clib _clib = new Clib(_dal.GetConnectionString(tokan));
                    string _update = "Update USR_INFO set USER_IMG = '" + Convert.ToString(ds.Tables[0].Rows[i]["USER_IMG"]) + "'" +
                        " where USERID=" + Convert.ToInt32(ds.Tables[0].Rows[i]["REGID"]) + "";
                    _clib.ExecuteSQL(_update);
                }
            }
            catch (Exception ex)
            {
                _Status = $"0: {ex.Message}";
            }
            finally
            {
                _dal.Dispose();
                //_clib.DisposeResources();
            }

            return _Status;
        }

        public string GenerateRandomCode()
        {
            string qrcode = "";
            const string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            qrcode =
             new string(Enumerable.Repeat(characters, 3)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            return qrcode;
        }
    }

}

