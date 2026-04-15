using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento.laserfiche
{

    public class LFConnectionData
    {
        private string _ServerName;

        public string ServerName
        {
            get { return _ServerName; }
            set { _ServerName = value; }
        }


        private string _Database;

        public string Database
        {
            get { return _Database; }
            set { _Database = value; }
        }

        private string _User;

        public string User
        {
            get { return _User; }
            set { _User = value; }
        }

        private string _Password;

        public string Password
        {
            get { return _Password; }
            set { _Password = value; }
        }


    }


}
