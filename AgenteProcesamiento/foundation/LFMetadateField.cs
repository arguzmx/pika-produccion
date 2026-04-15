using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento.foundation
{
    public class LFMetadateField
    {
        private string _PropName;

        public string PropName
        {
            get { return _PropName; }
            set { _PropName = value; }
        }


        private string _PropValue;

        public string PropValue
        {
            get { return _PropValue; }
            set { _PropValue = value; }
        }


        private int _Index;

        public int Index
        {
            get { return _Index; }
            set { _Index = value; }
        }


    }
}
