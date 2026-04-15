using System;
using System.Collections.Generic;
using System.Text;

namespace DBModelSQL.DataModel.WF.WorkFlow
{
    public interface IWorkflowProvider
    {

        /// <summary>
        /// llamada de Acceso al sistema
        /// </summary>
        /// <param name="user"></param>
        /// <param name="pass"></param>
        LoginStatus Login(string user, string pass);


        /// <summary>
        /// Obtiene la lista de actividades disponobles para ser ejecutadas por el programa cliente
        /// </summary>
        /// <param name="ClientId">Identificador único del cliente</param>
        /// <param name="Token">Token de seguridad obtenido en el login</param>
        /// <returns></returns>
        IEnumerable<WorkFlowTask> GetClientTasks(string ClientId, string Token);




    }
}
