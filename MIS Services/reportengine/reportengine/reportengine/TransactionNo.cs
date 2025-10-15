using System;
using System.Data;
using System.Data.SqlClient;
using clib;

namespace reportengine
{
	public class TransactionNo : IDisposable
    {
        clib.Clib _clib;
        public TransactionNo(string connectionString)
		{
            _clib = new Clib(connectionString);
        }

        // Destructor
        ~TransactionNo()
        {
            Dispose();
        }

        // Dispose method for releasing resources
        public void Dispose()
        {
            GC.SuppressFinalize(this);
            _clib.ConnectionClose();
        }

        public string TransactionNumber(Int32 _LocationID,  Int32 _TrnTypeID, Int32 _ACYEAR, Int64 _TranhID)
        {
            string _Tno = "", _LocPrefix = "", ShortName = "", Suffix = "";
            try
            {
               
                DataSet ds, ds1, ds2;
               
                //No Change-------
                int NewNumber;
                String LocPrefix = "Select PREFIX From Location Where Locationid = " + Convert.ToInt32(_LocationID);
                ds = _clib.Select(LocPrefix);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    _LocPrefix = Convert.ToString(ds.Tables[0].Rows[0]["PREFIX"]);
                }
                //-------
                // New Code for Rectype to get shoprtname and renopatterm by rec typeid


                //-- new code to get 

                String LstTrnno = "Select MAX(LASTNO),ACYEAR From LAST_TRN_NO Where RECORDTYPEID =" +
                    Convert.ToInt32(_TrnTypeID) + " And Locationid = " + Convert.ToInt32(_LocationID) + " And ACYEAR =" + _ACYEAR;

                // No Require----
                String LstNoDetail = "Select SHORTNAME,SUFFIX FROM LAST_TRN_NO Where RECORDTYPEID =" +
                    Convert.ToInt32(_TrnTypeID) + " And Locationid = " + Convert.ToInt32(_LocationID) + " And ACYEAR =" + _ACYEAR;
             
                ds1 = new DataSet();
                ds1 = _clib.Select(LstNoDetail);
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    ShortName = ds1.Tables[0].Rows[0]["SHORTNAME"].ToString();
                    Suffix = ds1.Tables[0].Rows[0]["SUFFIX"].ToString();
                }
                //-------------





             
                ds2 = new DataSet();
                ds2 = _clib.Select(LstTrnno);


                if(ds2!=null)
                {
                    if (ds2.Tables[0].Rows.Count>0)
                    {
                        NewNumber = Convert.ToInt32(ds2.Tables[0].Rows[0][0].ToString());
                        NewNumber = NewNumber + 1;
                    }
                    else
                    {
                        NewNumber = 1;
                    }
                }
                else
                {
                    NewNumber = 1;
                }

                if (ds2.Tables[0].Rows[0][0].ToString() == null || ds2 == null || Convert.ToInt32(ds2.Tables[0].Rows[0][0].ToString()) == 0)
                    NewNumber = 1;
                else
                {
                    NewNumber = Convert.ToInt32(ds2.Tables[0].Rows[0][0].ToString());
                    NewNumber = NewNumber + 1;
                }






                String Trn_No = _LocPrefix + "-" + Suffix + "/" + ShortName + "-" + Convert.ToString(NewNumber);
                //String Trn_No = _LocPrefix + "/" + ShortName + "/" + Convert.ToString(NewNumber) + "/" + Suffix;

             
                
                
                
                
                
                String UpdateTrn_No = " Update RECORD Set REC_NO = " + "'" + Trn_No + "' Where RECORD_ID = " + _TranhID;
                _clib.ExecuteSQL(UpdateTrn_No);

              
                if (Convert.ToString(_TrnTypeID) == "11")
                {
                    String Updateledger = " Update LEDGER Set REFERENCENO = " + "'" + Trn_No + "' Where RECORD_ID = " + _TranhID;
                    _clib.ExecuteSQL(Updateledger);
                  
                    String UpdateledgerRef = " Update LEDGER_REF Set BILLNO = " + "'" + Trn_No + "' Where BILLNO = '" + _TranhID + "'";
                    _clib.ExecuteSQL(UpdateledgerRef);

                }
                String ULstTrnno = " Update LAST_TRN_NO Set LASTNO = " + Convert.ToInt32(NewNumber) +
                 " Where RECORDTYPEID =" + Convert.ToInt32(_TrnTypeID) + " And Locationid = " + Convert.ToInt32(_LocationID) + " And ACYEAR =" + _ACYEAR;
                _clib.ExecuteSQL(ULstTrnno);
              
                _Tno = Trn_No;
            }
            catch (Exception)
            {
                //MessageBox.Show(ex.Message);
                _Tno = "";
                //throw;
            }
            finally
            {
                _clib.ConnectionClose();
            }
            return _Tno;
        }
    }
}

