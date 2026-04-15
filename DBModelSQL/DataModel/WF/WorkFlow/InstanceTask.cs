using System;
using System.Collections.Generic;
using System.Text;

namespace DBModelSQL.DataModel.WF.WorkFlow
{
    public class InstanceTask
    {

        /// <summary>
        /// Indetificador único de la instancias
        /// </summary>
        public string InstanceId { get; set; }

        /// <summary>
        /// Fecha de apertura de la tarea
        /// </summary>
        public DateTime OpenDate { get; set; }

        /// <summary>
        /// Estado atual de la tarea
        /// </summary>
        public TaskStatus Status { get; set; }

        
        /// <summary>
        /// Identificador únido del tipo d tarea asociadad
        /// </summary>
        public string WorkFlowTaskId { get; set; }




        /// <summary>
        /// Tarea representada por el identificador
        /// </summary>
        /// 
        public virtual WorkFlowTask WorkFlowTask { get; set; }

    }
}
