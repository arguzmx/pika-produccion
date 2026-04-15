using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Comunes
{
    public static class JsonSerializer<T>
    {

        public static string Serialize(T data) {
            return JsonConvert.SerializeObject(data);
        }


        public static T DeSerialize(string data)
        {
            return JsonConvert.DeserializeObject<T>(data); 
        }

    }
}
