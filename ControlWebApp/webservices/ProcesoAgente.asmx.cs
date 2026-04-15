using Angle.Models.agente;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Login;
using ControlViewModel.Lotes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Web.Services;

namespace Angle.webservices
{



    [ToolboxItem(false)]
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class ProcesoAgente : WebService
    {
        public ProcesoAgente()
        {
        }

        [WebMethod]
        public bool ActualizaIndiceExpediente(long IdExpediente, int Indice, string Codigo, string Path, int filecount, string Token)
        {
            bool flag;
            FileLog.Log(string.Format("Server Actualizando\t{0}\t{1}\t{2}\t{3}\t{4}", new object[] { IdExpediente, Indice, Codigo, Path, filecount }));
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                FileLog.Log("NO TOKEN");
                throw new Exception("Invalid session");
            }
            FileLog.Log("TOKEN OK");
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Expediente path = (
                from o in aRGUZCTLEntity.Expediente
                where (long)o.IdExpediente == IdExpediente
                select o).SingleOrDefault<Expediente>();
            if (path == null)
            {
                flag = false;
            }
            else
            {
                FileLog.Log("EXP OK");
                path.RevisadoQA = true;
                path.Ruta = Path;
                path.CodigoExterno = Codigo;
                path.CodigoInterno = Codigo;
                path.ConteoArchivos = new int?(filecount);
                path.Indice = Indice;
                aRGUZCTLEntity.SaveChanges();
                flag = true;
            }
            return flag;
        }

        [WebMethod]
        public bool ActualizaIndiceExpedienteBulk(List<ActualizacionExpediente> expedientes, int IdCaja, string Token)
        {
            FileLog.Log(string.Format("Server Actualizando\t{0} expedientes", expedientes.Count));
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                FileLog.Log("NO TOKEN");
                throw new Exception("Invalid session");
            }
            FileLog.Log("TOKEN OK");
            string str = string.Format("update Expediente set Estado=0, IdImportacion=0, RevisadoQA=0 where idcaja ={0}", IdCaja);
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            aRGUZCTLEntity.Database.ExecuteSqlCommand(str, new object[] { new SqlParameter("", "") });
            foreach (ActualizacionExpediente expediente in expedientes)
            {
                Expediente path = (
                    from o in aRGUZCTLEntity.Expediente
                    where (long)o.IdExpediente == expediente.IdExpediente
                    select o).SingleOrDefault<Expediente>();
                if (path != null)
                {
                    FileLog.Log(string.Concat("EXP OK ", path.CodigoInterno));
                    path.RevisadoQA = true;
                    path.Ruta = expediente.Path;
                    path.CodigoExterno = expediente.Codigo;
                    path.CodigoInterno = expediente.Codigo;
                    path.ConteoArchivos = new int?(expediente.filecount);
                    path.Indice = expediente.Indice;
                    aRGUZCTLEntity.SaveChanges();
                }
            }
            return true;
        }

        [WebMethod]
        public bool AsignarCaja(int IdCaja, string IdEtapaProceso, string Token)
        {
            bool flag = false;
            FileLog.Log("Asignando->");
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            SessionAgente sessionById = SesionesAgente.GetSessionById(Token);
            if (sessionById == null)
            {
                throw new Exception("Invalid session");
            }
            Caja caja = (
                from o in aRGUZCTLEntity.Caja
                where o.IdCaja == IdCaja
                select o).First<Caja>();
            Empleado empleado = (
                from o in aRGUZCTLEntity.Empleado
                where o.IdEmpleado == sessionById.IdUsuario
                select o).First<Empleado>();
            EstadoAsignacion estadoAsignacion = EjecutorEtapas.AsignarCaja(IdCaja, caja.CodigoInterno, empleado.IdUnico, IdEtapaProceso, true);
            EstadoAsignacion estadoAsignacion1 = estadoAsignacion;
            if (estadoAsignacion1 == EstadoAsignacion.asignada)
            {
                flag = true;
            }
            else if (estadoAsignacion1 == EstadoAsignacion.en_uso)
            {
                flag = false;
            }
            return flag;
        }

        [WebMethod]
        public ExpedienteAgente CreaExpediente(long IdCaja, string CodigoExpediente, string Token)
        {
            ExpedienteAgente expedienteAgente;
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid session");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Caja caja = (
                from o in aRGUZCTLEntity.Caja
                where (long)o.IdCaja == IdCaja
                select o).SingleOrDefault<Caja>();
            List<Expediente> list = (
                from o in aRGUZCTLEntity.Expediente
                where o.IdCaja == caja.IdCaja
                select o).ToList<Expediente>();
            if (caja == null)
            {
                expedienteAgente = null;
            }
            else
            {
                int num = 1;
                if (list.Count > 0)
                {
                    num = list.ToList<Expediente>().Max<Expediente>((Expediente x) => x.Indice) + 1;
                }
                Expediente expediente = new Expediente()
                {
                    IdCaja = caja.IdCaja,
                    IdProyecto = caja.IdProyecto,
                    IdSitioLaboral = caja.IdSitioLaboral,
                    CodigoInterno = CodigoExpediente,
                    CodigoExterno = CodigoExpediente,
                    Estado = 0,
                    Indice = num
                };
                aRGUZCTLEntity.Expediente.Add(expediente);
                aRGUZCTLEntity.SaveChanges();
                expedienteAgente = new ExpedienteAgente(expediente);
            }
            return expedienteAgente;
        }

        [WebMethod]
        public bool EliminaIndiceExpediente(long IdExpediente, string Token)
        {
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid session");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Expediente expediente = (
                from o in aRGUZCTLEntity.Expediente
                where (long)o.IdExpediente == IdExpediente
                select o).SingleOrDefault<Expediente>();
            if (expediente != null)
            {
                aRGUZCTLEntity.Expediente.Remove(expediente);
                aRGUZCTLEntity.SaveChanges();
            }
            return false;
        }

        [WebMethod]
        public bool EstableceRutaCaja(string Token, int IdCaja, string ruta)
        {
            SessionAgente sessionById = SesionesAgente.GetSessionById(Token);
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            if (sessionById == null)
            {
                throw new Exception("Invalid session");
            }
            Caja caja = (
                from x in aRGUZCTLEntity.Caja
                where x.IdCaja == IdCaja
                select x).SingleOrDefault<Caja>();
            caja.Ruta = ruta;
            aRGUZCTLEntity.SaveChanges();
            return true;
        }

        [WebMethod]
        public bool EstablecEstadoCaja(string Token, int IdCaja, short estado)
        {
            SessionAgente sessionById = SesionesAgente.GetSessionById(Token);
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            if (sessionById == null)
            {
                throw new Exception("Invalid session");
            }
            Caja caja = (
                from x in aRGUZCTLEntity.Caja
                where x.IdCaja == IdCaja
                select x).SingleOrDefault<Caja>();
            caja.EstadoCaja = estado;
            aRGUZCTLEntity.SaveChanges();
            return true;
        }

        [WebMethod]
        public List<string> EtapasCliente(string IdProyecto, string Token)
        {
            List<string> strs = new List<string>();
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid session");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            string str = string.Concat("select idetapaproceso  from EtapaProceso where eliminada=0 and idtipolote in (\r\n                                    select distinct idtipolote  from lote where idproyecto='", IdProyecto, "'\r\n                                    ) and tipoejecucion=2");
            FileLog.Log(str);
            strs = aRGUZCTLEntity.Database.SqlQuery<string>(str, new object[] { new SqlParameter("", "") }).ToList<string>();
            return strs;
        }

        [WebMethod]
        public List<Dupla> EtapasProceso(string IdProyecto, string Token)
        {
            List<Dupla> duplas = new List<Dupla>();
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid session");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            string str = string.Concat("select *  from EtapaProceso where Eliiminada=0 and idtipolote in (\r\n                                    select distinct idtipolote  from lote where idproyecto='", IdProyecto, "'\r\n                                    ) and tipoejecucion=2");
            FileLog.Log(str);
            foreach (EtapaProceso list in aRGUZCTLEntity.Database.SqlQuery<EtapaProceso>(str, new object[] { new SqlParameter("", "") }).ToList<EtapaProceso>())
            {
                duplas.Add(new Dupla()
                {
                    Key = list.IdEtapaProceso,
                    Value = list.Etapa
                });
            }
            return duplas;
        }

        [WebMethod]
        public bool FinalizarCaja(long IdCaja, string IdEtapaProceso, string Token)
        {
            bool flag = false;
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            SessionAgente sessionById = SesionesAgente.GetSessionById(Token);
            if (sessionById == null)
            {
                throw new Exception("Invalid session");
            }
            Caja caja = (
                from o in aRGUZCTLEntity.Caja
                where (long)o.IdCaja == IdCaja
                select o).First<Caja>();
            Empleado empleado = (
                from o in aRGUZCTLEntity.Empleado
                where o.IdEmpleado == sessionById.IdUsuario
                select o).First<Empleado>();
            flag = (EjecutorEtapas.FinalizarCaja(IdCaja, caja.CodigoExterno, empleado.IdUnico, "", IdEtapaProceso, false) == EstadoFinalizacion.finalizado ? true : false);
            return flag;
        }

        [WebMethod]
        public string Login(string idempleado, string contrasena)
        {
            string str = "";
            string str1 = "";
            try
            {
                FileLog.Log("Login");
                ModeloLogin modeloLogin = new ModeloLogin();
                FileLog.Log(string.Concat(idempleado, " ", contrasena));
                str1 = modeloLogin.BuscaEmpleado(idempleado, contrasena);
                FileLog.Log(str1);
                if (str1 != "")
                {
                    str = Guid.NewGuid().ToString();
                    SesionesAgente.AddSession(str1, str);
                }
            }
            catch (Exception exception)
            {
                FileLog.Log(exception.ToString());
            }
            return str;
        }

        [WebMethod]
        public CajaAgente ObtieneCajaPorCodigo(string IdProyecto, string Codigo, string Token)
        {
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                FileLog.Log("Sesion NO ok");
                throw new Exception("Invalid session");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Caja caja = (
                from x in aRGUZCTLEntity.Caja
                where x.CodigoInterno == Codigo && x.IdProyecto == IdProyecto
                select x).Take<Caja>(1).SingleOrDefault<Caja>();
            if (caja == null)
            {
                throw new Exception("Caja inexistente");
            }
            CajaAgente cajaAgente = new CajaAgente(caja)
            {
                EnEjecucion = true
            };
            foreach (Expediente list in (
                from x in aRGUZCTLEntity.Expediente
                where x.IdCaja == caja.IdCaja
                select x).ToList<Expediente>())
            {
                cajaAgente.Expedientes.Add(new ExpedienteAgente(list));
            }
            return cajaAgente;
        }

        [WebMethod]
        public List<CajaAgente> ObtieneCajasEnprocesoUsuario(string Token, string Etapa, string Proyecto)
        {
            List<CajaAgente> cajaAgentes = new List<CajaAgente>();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            SessionAgente sessionById = SesionesAgente.GetSessionById(Token);
            if (sessionById == null)
            {
                FileLog.Log("Sesion NO ok");
                throw new Exception("Invalid session");
            }
            FileLog.Log("Sesion ok");
            foreach (Caja caja in EjecutorEtapas.CajasEnProcesoEmpleado(Etapa, Proyecto, sessionById.IdUsuario))
            {
                CajaAgente cajaAgente = new CajaAgente(caja)
                {
                    EnEjecucion = true
                };
                foreach (Expediente list in (
                    from x in aRGUZCTLEntity.Expediente
                    where x.IdCaja == caja.IdCaja
                    select x).ToList<Expediente>())
                {
                    cajaAgente.Expedientes.Add(new ExpedienteAgente(list));
                }
                cajaAgentes.Add(cajaAgente);
            }
            return cajaAgentes;
        }

        [WebMethod]
        public List<CajaAgente> ObtieneCajasLote(long IdLote, string Token, string[] Etapas, int[] Estados)
        {
            List<CajaAgente> cajaAgentes = new List<CajaAgente>();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid session");
            }
            Lote lote = (
                from o in aRGUZCTLEntity.Lote
                where (long)o.IdLote == IdLote
                select o).First<Lote>();
            string str = "";
            string str1 = "";
            string[] etapas = Etapas;
            for (int i = 0; i < (int)etapas.Length; i++)
            {
                string str2 = etapas[i];
                str = string.Concat(str, "'", str2, "',");
            }
            str = str.TrimEnd(new char[] { ',' });
            int[] estados = Estados;
            for (int j = 0; j < (int)estados.Length; j++)
            {
                int num = estados[j];
                str1 = string.Concat(str1, string.Format("{0},", num));
            }
            str1 = str1.TrimEnd(new char[] { ',' });
            if ((str.Length <= 0 ? false : str1.Length > 0))
            {
                foreach (Caja caja in EjecutorEtapas.CajasFactibles(Etapas[0], lote.IdProyecto, lote.IdTipoLote, IdLote))
                {
                    CajaAgente cajaAgente = new CajaAgente(caja);
                    foreach (Expediente list in (
                        from x in aRGUZCTLEntity.Expediente
                        where x.IdCaja == caja.IdCaja
                        select x).ToList<Expediente>())
                    {
                        cajaAgente.Expedientes.Add(new ExpedienteAgente(list));
                    }
                    cajaAgentes.Add(cajaAgente);
                }
            }
            return cajaAgentes;
        }

        [WebMethod]
        public List<CajaAgente> ObtieneCajasPersonalizadas(string Token)
        {
            List<CajaAgente> cajaAgentes = new List<CajaAgente>();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid session");
            }
            string item = ConfigurationManager.AppSettings["revision_personalizada"];
            foreach (Caja list in aRGUZCTLEntity.Database.SqlQuery<Caja>(item, new object[] { new SqlParameter("", "") }).ToList<Caja>())
            {
                CajaAgente cajaAgente = new CajaAgente(list);
                foreach (Expediente expediente in (
                    from x in aRGUZCTLEntity.Expediente
                    where x.IdCaja == list.IdCaja
                    select x).ToList<Expediente>())
                {
                    cajaAgente.Expedientes.Add(new ExpedienteAgente(expediente));
                }
                cajaAgentes.Add(cajaAgente);
            }
            return cajaAgentes;
        }

        [WebMethod]
        public string ObtieneFormatoRutaLote(long lote)
        {
            string item = "";
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Lote lote1 = aRGUZCTLEntity.Lote.Find(new object[] { lote });
            Proyecto proyecto = (
                from x in aRGUZCTLEntity.Proyecto
                where x.IdProyecto == lote1.IdProyecto
                select x).First<Proyecto>();
            foreach (string list in ConfigurationManager.AppSettings["ruta.formato"].Split(new char[] { ',' }).ToList<string>())
            {
                List<string> strs = list.Split(new char[] { '|' }).ToList<string>();
                if (strs[0].ToUpper() == proyecto.IdProyecto.ToUpper())
                {
                    item = strs[1];
                    break;
                }
            }
            return item;
        }

        [WebMethod]
        public List<Dupla> ObtieneLotes(string IdProyecto, string Token)
        {
            List<Dupla> duplas = new List<Dupla>();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid session");
            }
            duplas = (
                from o in aRGUZCTLEntity.Lote
                where o.IdProyecto == IdProyecto
                select new Dupla()
                {
                    Key = o.IdLote.ToString(),
                    Value = o.Nombre
                }).ToList<Dupla>();
            return duplas;
        }

        [WebMethod]
        public List<Dupla> ObtieneProyectos(string Token)
        {
            FileLog.Log("PROTEYSOS +++");
            List<Dupla> duplas = new List<Dupla>();
            SessionAgente sessionById = SesionesAgente.GetSessionById(Token);
            if (sessionById == null)
            {
                FileLog.Log("Session NO valida");
                throw new Exception("Invalid session");
            }
            FileLog.Log(string.Concat("Session valida: ", sessionById.IdUsuario));
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            List<string> list = (
                from o in aRGUZCTLEntity.RolEmpleado
                where o.IdEmpleado == sessionById.IdUsuario
                select o.IdProyecto).ToList<string>();
            foreach (string str in list)
            {
                FileLog.Log(string.Concat("+ = ", str));
            }
            int count = list.Count;
            FileLog.Log(string.Concat("proyectosUsuario ", count.ToString()));
            List<Dupla> list1 = (
                from o in aRGUZCTLEntity.Proyecto
                select new Dupla()
                {
                    Key = o.IdProyecto,
                    Value = o.Nombre
                }).ToList<Dupla>();
            foreach (Dupla dupla in list1)
            {
                if (sessionById.IdUsuario.ToUpper() != "ADMIN")
                {
                    FileLog.Log(string.Concat("Proeycto = ", dupla.Key));
                    if (list.IndexOf(dupla.Key) >= 0)
                    {
                        duplas.Add(dupla);
                    }
                }
                else
                {
                    duplas.Add(dupla);
                }
            }
            return duplas;
        }

        [WebMethod]
        public List<string> ObtieneRutasLote(long lote)
        {
            List<string> strs = new List<string>();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Lote lote1 = aRGUZCTLEntity.Lote.Find(new object[] { lote });
            Proyecto proyecto = (
                from x in aRGUZCTLEntity.Proyecto
                where x.IdProyecto == lote1.IdProyecto
                select x).First<Proyecto>();
            foreach (string list in ConfigurationManager.AppSettings["ruta.rutas"].Split(new char[] { ',' }).ToList<string>())
            {
                List<string> list1 = list.Split(new char[] { '|' }).ToList<string>();
                if (list1[0].ToUpper() == proyecto.IdProyecto.ToUpper())
                {
                    strs = list1[1].Split(new char[] { '@' }).ToList<string>();
                    break;
                }
            }
            return strs;
        }

        [WebMethod]
        public bool validaSesion(string Token)
        {
            bool flag;
            flag = (SesionesAgente.GetSessionById(Token) == null ? false : true);
            return flag;
        }
    }




public class Dupla{
        public string Key { get; set; }
        public string Value { get; set; }
    }

}
