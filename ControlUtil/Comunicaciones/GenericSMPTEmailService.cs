using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace ControlUtil.Comunicaciones
{


    public class GenericSMPTServerConfig
    {
        public string Server { get; set; }
        public int Port { get; set; }

        public string User { get; set; }

        public string Password { get; set; }
         
        public bool EnableSSL { get; set; }
    }

    public class GenericSMPTEmailService : IEmailService
    {
        private GenericSMPTServerConfig config;

        public GenericSMPTEmailService(GenericSMPTServerConfig config) {
            this.config = config;
        }

        public EmailServiceResponse SendEmail(string From, string Subject, string Body, List<string> To, List<string> Attachements)
        {

            EmailServiceResponse r = new EmailServiceResponse();

            try
            {

                string mailServer = config.Server;

                var smtp = new SmtpClient
                {
                    Host = config.Server,
                    Port = config.Port,
                    EnableSsl = config.EnableSSL,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Credentials = new NetworkCredential(config.User, config.Password)
                };


                MailMessage message = new MailMessage();
                message.Subject = Subject;
                message.Body = Body;
                message.From = new MailAddress(From);
                foreach (string s in To) {
                    message.To.Add(s);
                }


                foreach (string s in Attachements) {
                    Attachment data = new Attachment(s, MediaTypeNames.Application.Octet);
                    message.Attachments.Add(data);
                }

                smtp.Send(message);

            }
            catch (Exception ex)
            {
                r.Status = EmailServiceResponse.ResponseStatus.sent_error;
                r.Error = ex.ToString();
            }

            return r;

        }
    }
}
