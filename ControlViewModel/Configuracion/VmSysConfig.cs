using ControlDefiniciones.Constantes;
using ControlUtil.log;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Configuracion
{
    public class VmSysConfig
    {
        ARGUZCTLEntities db = new ARGUZCTLEntities();

        private bool NumIntValid(string val, int min, int max, bool CheckLimits) {

            if (int.TryParse(val, out int i))
            {
                if (CheckLimits) {
                    if (i < min || i > max)
                    {
                        return false;
                    }
                }

                return true;
            }
            return false;

        }

  
        public List<KeyValuePair<string, string>> UpdateConfig(List< KeyValuePair<string, string>> config, string DefaultLogFile) {

            List<KeyValuePair<string, string>> tmp = new List<KeyValuePair<string, string>>();

            List<ConfiguracionSistema> cs = db.ConfiguracionSistema.ToList();
            
            foreach (var item in config) {

                if (!string.IsNullOrEmpty(item.Key)) {
                bool isok = false;
                string err = "";
                switch (item.Key) {

                    case ConstantesConfiguracion.BARCODEFONTSIZE:
                        err = "El valor debe estar entre 10 y 200";
                        if (NumIntValid(item.Value, 10, 200, true))
                        {
                            cs.Where(x => x.Clave == item.Key).First().Valor = item.Value;
                            isok = true;
                        }
                       break;


                    case ConstantesConfiguracion.BASEPAGESIZE:
                        err = "El valor debe estar entre 5 y 10000";
                        if (NumIntValid(item.Value, 5, 10000, true))
                        {
                            cs.Where(x => x.Clave == item.Key).First().Valor = item.Value;
                            isok = true;
                        }
                        break;

                    case ConstantesConfiguracion.DEBUGLOG:

                            if (item.Value == "*")
                            {
                                cs.Where(x => x.Clave == item.Key).First().Valor = DefaultLogFile;
                                isok = true;
                            }
                            else
                            {
                                FileInfo fi = new FileInfo(item.Value);
                                err = $"El directorio {item.Value} no puede localizarse";
                                if (Directory.Exists(fi.Directory.FullName))
                                {
                                    cs.Where(x => x.Clave == item.Key).First().Valor = item.Value;
                                    isok = true;
                                }
                            }
                            break;

                    case ConstantesConfiguracion.DEBUGSERVICE:
                        if (item.Value == "1")
                        {
                            cs.Where(x => x.Clave == item.Key).First().Valor = "1";
                        }
                        else
                        {
                            cs.Where(x => x.Clave == item.Key).First().Valor = "0";
                        }
                        isok = true;
                        break;


                    case ConstantesConfiguracion.EMPLEADOAGENTE:
                        err = "El identificador del empleado no existe";
                        if (db.Empleado.Where(x=>x.IdUnico==item.Value || x.IdEmpleado==item.Value ).Count()>0)
                        {
                            cs.Where(x => x.Clave == item.Key).First().Valor = db.Empleado.Where(x => x.IdUnico == item.Value || x.IdEmpleado == item.Value).First().IdEmpleado;
                            isok = true;
                        }
                        break;


                    case ConstantesConfiguracion.PAGESIZE:
                        err = "El valor debe estar entre 5 y 10000";
                        if (NumIntValid(item.Value, 5, 10000, true))
                        {
                            cs.Where(x => x.Clave == item.Key).First().Valor = item.Value;
                            isok = true;
                        }
                        break;

                    case ConstantesConfiguracion.TIEMPOSALIDA:
                        err = "El valor debe estar entre 0 y 30";
                        if (NumIntValid(item.Value, 0, 30, true))
                        {
                            cs.Where(x => x.Clave == item.Key).First().Valor = item.Value;
                            isok = true;
                        }
                        break;

                    case ConstantesConfiguracion.TOLERANCIA:
                        err = "El valor debe estar entre 0 y 30";
                        if (NumIntValid(item.Value, 0, 30, true))
                        {
                            cs.Where(x => x.Clave == item.Key).First().Valor = item.Value;
                            isok = true;
                        }
                        break;
                }

                if (!isok) {
                    tmp.Add(new KeyValuePair<string, string>(item.Key, err));
                }
                }
            }

            db.SaveChanges();

            return tmp;
        }
    }
}
