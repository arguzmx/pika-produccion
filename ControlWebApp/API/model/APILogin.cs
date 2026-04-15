using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.API.model
{
    public class APILogin
    {
        public string user { get; set; }
        public string password { get; set; }
        public string deviceid { get; set; }
        public bool keep { get; set; }
    }
}