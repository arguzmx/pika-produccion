using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlUtil.Comunicaciones
{

    public class EmailServiceResponse {
        public enum ResponseStatus {
            sent_ok=0, sent_error =10
        }

        public EmailServiceResponse() {
            Status = ResponseStatus.sent_ok;
            Error = "";
        }

        public ResponseStatus Status { get; set; }

        public string Error { get; set; }
    }


    public interface IEmailService
    {
        EmailServiceResponse SendEmail(string From, string Subject, string Body, List<string> To, List<string> Attachements); 

    }

}
