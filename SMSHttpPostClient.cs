using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace esms_client
{
    /// <summary>
    /// Client for sending OTP and transactional SMS messages via the eSMS HTTP POST gateway.
    /// Credentials and endpoint configuration are loaded from Web.config appSettings.
    /// </summary>
    public class SMSHttpPostClient
    {
        private readonly ClsCS _cls = new ClsCS();

        private static string EndpointUrl =>
            ConfigurationManager.AppSettings["SmsGateway:EndpointUrl"]
            ?? "https://msdgweb.mgov.gov.in/esms/sendsmsrequest";

        private static string Username => ConfigurationManager.AppSettings["SmsGateway:Username"];
        private static string Password => ConfigurationManager.AppSettings["SmsGateway:Password"];
        private static string SenderId => ConfigurationManager.AppSettings["SmsGateway:SenderId"];
        private static string SecureKey => ConfigurationManager.AppSettings["SmsGateway:SecureKey"];

        /// <summary>
        /// Sends an OTP SMS message to a single mobile number.
        /// </summary>
        public bool sendOTPMSG(string mobileNo, string message)
        {
            return SendSmsInternal(mobileNo, message, "otpmsg", "sendOTPMSG()");
        }

        /// <summary>
        /// Sends a single transactional SMS message.
        /// </summary>
        public bool sendSingleSMS(string mobileNo, string message)
        {
            return SendSmsInternal(mobileNo, message, "singlemsg", "sendSingleSMS()");
        }

        private bool SendSmsInternal(string mobileNo, string message, string serviceType, string callerName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Username) ||
                    string.IsNullOrWhiteSpace(Password) ||
                    string.IsNullOrWhiteSpace(SenderId) ||
                    string.IsNullOrWhiteSpace(SecureKey))
                {
                    _cls.SetError("SMS gateway credentials are not configured in appSettings.", "SMSHttpPostClient.cs:" + callerName);
                    return false;
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                var request = (HttpWebRequest)WebRequest.Create(EndpointUrl);
                request.ProtocolVersion = HttpVersion.Version10;
                request.KeepAlive = false;
                request.ServicePoint.ConnectionLimit = 1;
                request.UserAgent = "VacancyManagementSystem/1.0";
                request.Method = "POST";

                string encryptedPassword = encryptedPasswod(Password);
                string key = hashGenerator(Username.Trim(), SenderId.Trim(), (message ?? string.Empty).Trim(), SecureKey.Trim());

                string query = "username=" + HttpUtility.UrlEncode(Username.Trim()) +
                               "&password=" + HttpUtility.UrlEncode(encryptedPassword) +
                               "&smsservicetype=" + HttpUtility.UrlEncode(serviceType) +
                               "&content=" + HttpUtility.UrlEncode((message ?? string.Empty).Trim()) +
                               "&mobileno=" + HttpUtility.UrlEncode(mobileNo ?? string.Empty) +
                               "&senderid=" + HttpUtility.UrlEncode(SenderId.Trim()) +
                               "&key=" + HttpUtility.UrlEncode(key.Trim());

                byte[] byteArray = Encoding.ASCII.GetBytes(query);
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = byteArray.Length;

                using (Stream dataStream = request.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                }

                using (WebResponse response = request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                {
                    if (responseStream == null)
                    {
                        return false;
                    }

                    using (var reader = new StreamReader(responseStream))
                    {
                        string responseFromServer = reader.ReadToEnd();
                        return !string.IsNullOrEmpty(responseFromServer)
                               && responseFromServer.Length >= 3
                               && responseFromServer.Substring(0, 3) == "402";
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception type and message without logging credentials, mobile numbers, or OTP content.
                _cls.SetError(ex.GetType().Name + ": " + ex.Message, "SMSHttpPostClient.cs:" + callerName);
                return false;
            }
        }

        /// <summary>
        /// Computes SHA-1 hex digest of the gateway password as required by the eSMS API.
        /// </summary>
        protected string encryptedPasswod(string password)
        {
            byte[] encPwd = Encoding.UTF8.GetBytes(password);
            using (HashAlgorithm sha1 = HashAlgorithm.Create("SHA1"))
            {
                byte[] hash = sha1.ComputeHash(encPwd);
                var sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// Computes SHA-512 hex digest of (Username + sender_id + message + secure_key) as required by the eSMS API.
        /// </summary>
        protected string hashGenerator(string Username, string sender_id, string message, string secure_key)
        {
            var sb = new StringBuilder();
            sb.Append(Username).Append(sender_id).Append(message).Append(secure_key);
            byte[] genkey = Encoding.UTF8.GetBytes(sb.ToString());
            using (HashAlgorithm sha512 = HashAlgorithm.Create("SHA512"))
            {
                byte[] secKey = sha512.ComputeHash(genkey);
                var sb1 = new StringBuilder(secKey.Length * 2);
                for (int i = 0; i < secKey.Length; i++)
                {
                    sb1.Append(secKey[i].ToString("x2"));
                }
                return sb1.ToString();
            }
        }
    }
}
