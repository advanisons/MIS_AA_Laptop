
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;


namespace login
{
    public class LoginCommanClass
    {
        public bool SendMail(string fromEmail, string toEmail, string subject, string body, string smtpServer, string username, string password, int port, bool enableSsl)
        {
            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromEmail);
                    mail.To.Add(toEmail);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = true;

                    using (SmtpClient smtp = new SmtpClient(smtpServer, port))
                    {
                        smtp.Credentials = new NetworkCredential(username, password);
                        smtp.EnableSsl = enableSsl;
                        smtp.Send(mail);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
                return false;
            }
        }

        //public bool SendMail(string _frommail,string _tomail,string _subject,string _body, string _smtpclient,string _username,string _password, string _port,bool _ssl)
        //{
        //    try
        //    {
        //        using (MailMessage mm11 = new MailMessage())
        //        {                   

        //            mm11.From = new MailAddress(_frommail);
        //            mm11.To.Add(_tomail);
        //            mm11.Subject = _subject;
        //            mm11.Body = _body;
        //            mm11.IsBodyHtml = true;
        //            SmtpClient smtp = new SmtpClient(_smtpclient);
        //            smtp.UseDefaultCredentials = false;
        //            NetworkCredential nc = new NetworkCredential();
        //            nc.UserName = _username;
        //            nc.Password = _password;
        //            smtp.Credentials = nc;
        //            smtp.Port = Convert.ToInt16(_port);
        //            smtp.EnableSsl = _ssl;
        //            smtp.Send(mm11);

        //        }
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //        return false;
        //    }
        //}


        //public String OtpApiByCode(string _querytype, string search,string companyid, string _connection)
        //{
        //    String _returnds;
        //    try
        //    {
        //        DataClass oDbUtil = new DataClass();
        //        oDbUtil.AddParameters("@QueryType ", DBUtilDBType.Varchar, DBUtilDirection.In, 20, _querytype);
        //        oDbUtil.AddParameters("@search", DBUtilDBType.Varchar, DBUtilDirection.In, 20, search);
        //        oDbUtil.AddParameters("@CompanyID", DBUtilDBType.Varchar, DBUtilDirection.In, 20, companyid);

        //        DataSet ds = new DataSet();
        //        ds = oDbUtil.Execute_StoreProc_DataSet("GetCompany", _connection);
        //        if (ds != null)
        //        {
        //            if (ds.Tables[0].Rows.Count > 0)
        //            {
        //                _returnds = ds.Tables[0].Rows[0]["OTP_API"].ToString();
        //            }
        //            else
        //            {
        //                _returnds = null;
        //            }
        //        }
        //        else
        //        {
        //            _returnds = null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _returnds = null;
        //    }
        //    return _returnds;
        //}

        public bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

    }
}
