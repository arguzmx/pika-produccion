using System;
using System.Collections.Generic;
using System.Text;

namespace DBModelSQL.DataModel.WF.WorkFlow
{

    public enum LoginStatus{
        none=0, LoginOK=1, UserPassInvalid=2
    }


    public enum TaskStatus {
        Stopped=0, Running=1, AutoPaused=5, ManualPaused=6,  Error=10
    }

}
