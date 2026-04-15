using AgenteProcesamiento.foundation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento.laserfiche
{
    public interface iLaserOps
    {
        EventoProcesamiento Login(LFConnectionData loginData);
        EventoProcesamiento Logout();

        EventoProcesamiento CreateFolder(string Path, string TemplateName, List<LFMetadateField> Metadata);
        EventoProcesamiento DeleteFolder(string Path);

        EventoProcesamiento CreateDoc(string Name, string Path, string VolName, string TemplateName, List<string> Images, List<LFMetadateField> Metadata);

        bool DocExists(string Name, string Path, int pagecout);
        int DocExistsId(string Name, string Path, int pagecout);
        int DocPagesId(string Name, string Path, int pagecout);
        EventoProcesamiento DeleteDoc(string FullPath);



    }
}
