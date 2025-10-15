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


        #region CheckLastNo
        public DataSet CheckLastNo(string QueryType, string Locationid, string Trntypeid, string Acyear, string AppConn)
        {
            DataSet _RetDs, dsSYS, ds2;
            DataClass oDbUtil = null;
            try
            {
                 oDbUtil = new DataClass();
                DataSet ds = new DataSet();
                oDbUtil.AddParameters("@Querytype", DBUtilDBType.Varchar, DBUtilDirection.In, 10, QueryType);
                oDbUtil.AddParameters("@Locationid", DBUtilDBType.Varchar, DBUtilDirection.In, 10, Locationid);
                oDbUtil.AddParameters("@RectypeId", DBUtilDBType.Varchar, DBUtilDirection.In, 10, Trntypeid);
                oDbUtil.AddParameters("@Accyear", DBUtilDBType.Varchar, DBUtilDirection.In, 10, Acyear);
                ds = oDbUtil.Execute_StoreProc_DataSet("GetLastTrno", AppConn);
                if (ds != null)
                {
                    _RetDs = ds;
                }
                else
                {
                    _RetDs = null;
                }
            }
            catch (Exception ex)
            {
                _RetDs = null;
            }
            finally
            {
                oDbUtil = null;
            }
            return _RetDs;
        }
        #endregion

        public DataSet pGetTOBLedger()
        {

            DataSet dsSYS, _RetDs ;
            try
            {

              
                //String _tobdleger = "SELECT DELIVERY_NO,ITEM_CODE,PickQty,USED_QTY,BIN_LOCATION FROM TOBDLEDGER WHERE PickQty = 0";

                String _tobdleger = "SELECT A.OBDNO,A.EANNO,A.PickQty,A.USED_QTY,A.BIN_LOCATION,B.PACK_QTY,A.MATERIAL,B.RACKNO FROM" +
                    " (SELECT OBDNO, EANNO, PickQty, USED_QTY, BIN_LOCATION, PACK_QTY,MATERIAL,RACKNO FROM TOBDLEDGER WHERE PickQty = 0) AS A" +
                    " JOIN(SELECT OBDNO, EANNO, PickQty, USED_QTY, BIN_LOCATION, PACK_QTY,MATERIAL,RACKNO FROM TOBDLEDGER WHERE PickQty != 0) AS B" +
                    " ON A.OBDNO = B.OBDNO AND A.EANNO = B.EANNO";
                 dsSYS = new DataSet();
                dsSYS = _clib.Select(_tobdleger);
                if (dsSYS != null)
                {
                    _RetDs = dsSYS;
                }
                else
                {
                    _RetDs = null;
                }
            }
            catch (Exception ex)
            {
                _RetDs = null;
                //throw;
            }
            return _RetDs;
        }

    }
}
