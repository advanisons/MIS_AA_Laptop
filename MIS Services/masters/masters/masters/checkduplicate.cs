using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using clib;
using dataclass;

namespace checkduplicate
{
    public class CheckDuplicate : IDisposable
    {
        clib.Clib _clib;

        // Constructor
        public CheckDuplicate(string connectionString)
        {
            _clib = new Clib(connectionString);
        }

        // Destructor
        ~CheckDuplicate()
        {
            Dispose();
        }

        public string CheckDuplicateRecord(string field, string table, string searchRecord)
        {
            string status;
            Regex regex = new Regex(@"\s+");
            try
            {
                DataSet ds = new DataSet();
                string formattedRecord = regex.Replace(searchRecord.Trim(), @" ").ToUpper();
                string _Query = " set transaction isolation level read uncommitted; Select " + field + " from " + table + " where " + field + "='" + formattedRecord + "'";
                ds = _clib.Select(_Query);
                if(ds!=null)
                {
                    if(ds.Tables[0].Rows.Count>0)
                    {
                        status = "F";
                    }
                    else
                    {
                        status = "NF";
                    }
                }
                else
                {
                    status = "NF";
                }
                
            }
            catch (Exception)
            {
                status = "E";
            }
            finally
            {
                _clib.ConnectionClose();
            }

            return status;
        }

        public string CheckCount(string field, string table, string searchRecord)
        {
            string result;
            Regex regex = new Regex(@"\s+");
            try
            {
                DataSet ds = new DataSet();
                string formattedRecord = regex.Replace(searchRecord.Trim(), @" ").ToUpper();
                string _Query = " set transaction isolation level read uncommitted; Select " + field + " from " + table + " where " + field + "='" + formattedRecord + "'";
                ds = _clib.Select(_Query);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        result = Convert.ToString(ds.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                        result = "0";
                    }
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
                _clib.ConnectionClose();
            }
           
            return result;
        }


        public DataSet GetDuplicateRecord(string _FindField, string _Field, string _Table, string _SearchRecord)
        {
            DataSet _returnds = new DataSet();
            Regex r = new Regex(@"\s+");
            //_clib = new Clib(Connection);
            try
            {
                DataSet ds = new DataSet();
                string _SearchNewREc = _SearchRecord.Trim();
                _SearchRecord = r.Replace(_SearchNewREc, @" ").ToUpper();
                string _Query = "Select " + _FindField + "," + _Field + " from " + _Table + " where " + _Field + "='" + _SearchRecord + "'";
                ds = _clib.Select(_Query);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        _returnds = ds;
                    }
                    else
                    {
                        _returnds = null;
                    }
                }
                else
                {
                    _returnds = null;
                }
            }
            catch (Exception)
            {
                _returnds = null;
                //throw;
            }
            finally
            {
                _clib.ConnectionClose();
            }

            return _returnds;
        }


        // Dispose method for releasing resources
        public void Dispose()
        {
            GC.SuppressFinalize(this);
            //_clib.ConnectionClose();
        }




        public DataSet GetRecordType(string _querytype, string search, string _connection)
        {
            DataSet _returnds;
            try
            {
                DataClass oDbUtil = new DataClass();
                oDbUtil.AddParameters("@QueryType ", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _querytype);
                oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, search);
                DataSet ds = new DataSet();
                ds = oDbUtil.Execute_StoreProc_DataSet("RecordType_Get", _connection);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        _returnds = ds;
                    }
                    else
                    {
                        _returnds = null;
                    }
                }
                else
                {
                    _returnds = null;
                }
            }
            catch (Exception ex)
            {
                _returnds = null;
            }
            return _returnds;
        }



        #region InserLog

        public void InsertLog(string logtypeid, string logsubtype, string uniqueid, string fromregid, string toregid, string logdescription, string AppConn)
        {
            SqlConnection objConnection = null;
            objConnection = GetConnection(AppConn);
            SqlCommand cmd = new SqlCommand("LOG_SAVE", objConnection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("LOGTYPE_ID", logtypeid);
            cmd.Parameters.AddWithValue("LOG_SUBTYPE", logsubtype);
            cmd.Parameters.AddWithValue("UNIQUE_ID", uniqueid);
            cmd.Parameters.AddWithValue("FROM_REG_ID", fromregid);
            cmd.Parameters.AddWithValue("TO_REG_ID", toregid);
            cmd.Parameters.AddWithValue("LOG_DESCRIPTION", logdescription);

            int k = cmd.ExecuteNonQuery();
        }
        #endregion

        private SqlConnection GetConnection(string _Connection)
        {
            try
            {
                SqlConnection conObjConnect = new SqlConnection(_Connection);
                conObjConnect.Open();
                return conObjConnect;
            }
            catch
            {
                throw;
            }


        }



    }
}
