using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.Helpers
{
    public class PermissionException: Exception
    {
        public PermissionException() {

        }

        public PermissionException(string Mesg):base(Mesg) {

        }
    }
}