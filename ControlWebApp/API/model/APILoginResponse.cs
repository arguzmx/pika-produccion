using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.API.model
{
    public class APILoginResponse
    {
        public bool Valid { get; set; }
        public string Token { get; set; }
        public string UserName { get; set; }

        public string UserId { get; set; }

        public string Message { get; set; }


    }
}