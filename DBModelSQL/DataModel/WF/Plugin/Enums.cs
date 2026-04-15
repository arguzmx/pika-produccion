using System;
using System.Collections.Generic;
using System.Text;

namespace DBModelSQL.DataModel.WF
{

    public enum PluginStatus {
        Development =0 , Testing =1 , Productive=100
    }


    [Flags]
    public enum OSTarget {
        None =0 , Web=1, Windows=2, XAndroid=4, XIOs=8, XUWP=16
    }

    public enum WFClientStatus
    {
        Disabled=0, Requested=1, Accepted=10
    }

}
