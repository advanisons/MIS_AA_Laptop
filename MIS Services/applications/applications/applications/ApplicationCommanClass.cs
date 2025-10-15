using System;
using clib;
using System.Data;

namespace applications
{
	public class ApplicationCommanClass
    {
        public string GenerateServerRegView(DataSet ds, string tokan)
        {
            string _Status = "1"; // Default status
            Helper.Dal _dal = new Helper.Dal();
            clib.Clib _clib = new Clib(_dal.GetConnectionString(tokan));
            DataTable _dt = new DataTable();
            try
            {
                // for (int i = 0; i < ds.Tables.Count; i++)
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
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
                _clib.DisposeResources();
            }

            return _Status;
        }
    }
}

