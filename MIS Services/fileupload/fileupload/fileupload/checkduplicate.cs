using System;
using System.Data;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using clib;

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


        public DataSet GetDuplicateRecord(string _FindField, string _Field, string _Table, string _SearchRecord, string Connection)
        {
            DataSet _returnds = new DataSet();
            Regex r = new Regex(@"\s+");
            _clib = new Clib(Connection);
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
            _clib.ConnectionClose();
        }

        


    }
}
