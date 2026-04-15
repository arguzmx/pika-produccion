using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.Lotes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion.Lotes
{
    public class ExpedientesVM
    {
        private ARGUZCTLEntities db;

        public ExpedientesVM()
        {
            db = new ARGUZCTLEntities();
        }

        #region Crud expedientes
        public string AddExpedientesLista(int Idlote, string IdEtapaProceso, string listado, string IdEmpleado)
        {

            Dictionary<string, object> resultado = ValidaListado(listado);
            List<string> cajas = resultado["cajas"] as List<string>;
            List<AltaLoteExpediente> altas = resultado["altas"] as List<AltaLoteExpediente>;
            string errores = resultado["errores"] as string;
            string lineasError = resultado["lineasError"] as string;


            if (string.IsNullOrEmpty(errores))
            {
                Lote tmplote = (from o in db.Lote where o.IdLote == Idlote select o).First();
                List<DocumentoTipoLote> docs = (from o in db.DocumentoTipoLote where o.IdTipoLote == tmplote.IdTipoLote orderby o.Indice select o).ToList();

                foreach (string caja in cajas)
                {
                    Caja tempc = (from o in db.Caja where o.IdLote == Idlote && o.CodigoInterno == caja select o).SingleOrDefault();

                    if (tempc == null)
                    {

                        int consecutivo = 1;
                        try
                        {
                            consecutivo = (from o in db.Caja where o.IdLote == Idlote select o.Indice).Max() + 1;

                        }
                        catch (Exception ex)
                        {
                        }

                        tempc = new Caja();
                        tempc.IdProyecto = tmplote.IdProyecto;
                        tempc.IdSitioLaboral = tmplote.IdSitioLaboral;
                        tempc.IdLote = tmplote.IdLote;
                        tempc.IdEtapaProceso = IdEtapaProceso;
                        tempc.CodigoInterno = caja;
                        tempc.CodigoExterno = caja;
                        tempc.Indice = consecutivo;
                        tempc.ProcesoFinalizado = true;
                        tempc.Ruta = "";
                        tempc.RutaFisica = "";

                        db.Caja.Add(tempc);
                        db.SaveChanges();

                        HistorialProceso hp = new HistorialProceso()
                        {
                            IdProyecto = tmplote.IdProyecto,
                            IdSitioLaboral = tmplote.IdSitioLaboral,
                            IdEmpleado = IdEmpleado,
                            IdEtapaProceso = IdEtapaProceso,
                            FechaRegistro = DateTime.Now,
                            FechaInicio = DateTime.Now,
                            FechaFinalizacion = DateTime.Now,
                            TipoObjetoAplicable = (int)TipoObjetoEtapa.caja,
                            IdEmpleadosAdicionales = "",
                            IdObjetoAsociado = tempc.IdCaja,
                            EstadoProceso = (short)EstadoProcesamiento.cerrado
                        };

                        db.HistorialProceso.Add(hp);
                        db.SaveChanges();

                        EstadoActualObjeto estado = new EstadoActualObjeto()
                        {
                            IdEtapaProceso = IdEtapaProceso,
                            IdObjetoAsociado = tempc.IdCaja,
                            FechaAsignacionEstado = DateTime.Now,
                            TipoObjetoAplicable = ((short)TipoObjetoEtapa.caja),
                            EstadoProceso = (short)EstadoProcesamiento.cerrado
                        };
                        db.EstadoActualObjeto.Add(estado);
                        db.SaveChanges();

                    }

                    foreach (AltaLoteExpediente alta in altas)
                    {
                        if (alta.IdCaja == caja)
                        {
                            Expediente tmpexp = (from o in db.Expediente where o.IdCaja == tempc.IdCaja && o.CodigoInterno == alta.IdExpediente && o.Indice == alta.ConsecutivoExpediente select o).SingleOrDefault();
                            if (tmpexp == null)
                            {
                                tmpexp = new Expediente();
                                tmpexp.IdProyecto = tmplote.IdProyecto;
                                tmpexp.IdSitioLaboral = tmplote.IdSitioLaboral;
                                tmpexp.IdCaja = tempc.IdCaja;
                                tmpexp.CodigoInterno = alta.IdExpediente;
                                tmpexp.CodigoExterno = alta.IdExpediente;
                                tmpexp.Indice = alta.ConsecutivoExpediente;
                                tmpexp.IdEtapaProceso = IdEtapaProceso;
                                db.Expediente.Add(tmpexp);
                                db.SaveChanges();
                            }
                            else
                            {
                                lineasError += "Expediente duplicado " + alta.IdExpediente + "(" + alta.ConsecutivoExpediente.ToString() + ") en la caja  " + caja + " )";


                            }
                        }

                    }
                }

                if (lineasError == "")
                {
                    List<Caja> cs = (from o in db.Caja where o.IdLote == Idlote select o).ToList();
                    foreach (Caja c in cs)
                    {
                        string sqls = "update Caja set ConteoExpedientes=(select count(idexpediente) from Expediente where IdCaja =" + c.IdCaja.ToString() + " ) where IdCaja=" + c.IdCaja.ToString();
                        db.Database.ExecuteSqlCommand(sqls);
                    }
                }
            }


            return lineasError;
        }

        private Dictionary<string, object> ValidaListado(string listado)
        {
            Dictionary<string, object> resultado = new Dictionary<string, object>();
            string lineasError = "";
            string errores = "";
            List<AltaLoteExpediente> altas = new List<AltaLoteExpediente>();
            List<string> cajas = new List<string>();
            List<string> lineas = listado.Split('\n').ToList();
            bool entradaOK = true;

            for (int i = 0; i < lineas.Count; i++)
            {
                if (lineas[i].Split('\t').Count() == 3)
                {
                    entradaOK = true;
                    string idcaja = lineas[i].Split('\t').ToList()[0].TrimEnd().TrimStart();
                    string consecutivo = lineas[i].Split('\t').ToList()[1].TrimEnd().TrimStart();
                    string idexpediente = lineas[i].Split('\t').ToList()[2].TrimEnd().TrimStart();
                    string errstr = "";

                    if (idcaja == "" || consecutivo == "" || idexpediente == "")
                    {
                        errstr = errstr + "Elementos vacíos,";
                        entradaOK = false;
                    }
                    else
                    {
                        int iconsecutivo;
                        if (!int.TryParse(consecutivo, out iconsecutivo))
                        {
                            errstr = errstr + "Consecutivo no numérico,";
                            entradaOK = false;
                        }
                    }

                    if (entradaOK)
                    {
                        if (cajas.IndexOf(idcaja) < 0) cajas.Add(idcaja);

                        altas.Add(new AltaLoteExpediente() { IdCaja = idcaja, ConsecutivoExpediente = int.Parse(consecutivo), IdExpediente = idexpediente });
                    }
                    else
                    {
                        lineasError += (i + 1).ToString() + ",";
                        errores += "Error línea " + (i + 1).ToString() + " (" + errstr.TrimEnd(',') + ")\n";

                    }
                }
                else
                {
                    if (lineas[i].TrimEnd().TrimStart() != "")
                    {
                        lineasError += (i + 1).ToString() + ",";
                    }
                }
            }
            resultado.Add("altas", altas);
            resultado.Add("cajas", cajas);
            resultado.Add("errores", errores);
            resultado.Add("lineasError", lineasError);


            return resultado;
        }

        public string AddExpedientesCaja(int idcaja, string idetapaproceso, int start, int end, bool dups)
        {
            string errores = "";

            if ((end <= 0) || (start <= 0)) throw new Exception("El inicio y fin deben ser enteros mayores a cero");

            Caja c = db.Caja.Find(idcaja);
            if (c != null)
            {
                Lote l = db.Lote.Where(x => x.IdLote == c.IdLote).Take(1).SingleOrDefault();
                List<Expediente> expedientes = db.Expediente.Where(x => x.IdCaja == c.IdCaja).ToList();
                List<Expediente> toadd = new List<Expediente>();
                int max = 1;
                string duplicados = "";
                if (expedientes.Count > 0)
                {
                    max = expedientes.Max(x => x.Indice) + 1;
                }

                if (end < start)
                {
                    int temp = end;
                    end = start;
                    start = temp;
                }

                for (int i = start; i <= end; i++)
                {
                    string exp = c.CodigoInterno + "-" + i.ToString().PadLeft(6, '0');
                    Expediente e = new Expediente()
                    {
                        CodigoExterno = exp,
                        CodigoInterno = exp,
                        IdProyecto = c.IdProyecto,
                        IdSitioLaboral = c.IdSitioLaboral,
                        IdCaja = c.IdCaja,
                        IdEtapaProceso = idetapaproceso,
                        Indice = max,
                        Estado = 0,
                        Contenido = "",
                        Error = "",
                        Ruta = "",
                        IdImportacion = "",
                        ConteoArchivos = 0,
                        RevisadoQA = false,
                    };

                    if (!dups && (expedientes.Where(x => x.CodigoInterno == e.CodigoInterno).Count() > 0))
                    {
                        duplicados += e.CodigoInterno + ",";
                    }
                    else
                    {
                        toadd.Add(e);
                        max++;
                    }
                }
                if (duplicados != "")
                {
                    errores = "Los expedientes: " + duplicados.TrimEnd(',') + " ya existen";
                }

                db.Expediente.AddRange(toadd);
                db.SaveChanges();
                return errores;
            }
            else
            {
                throw new Exception("Caja inexistente");
            }
        }

        public Expediente UpdateExpediente(Expediente expediente, int id)
        {
            Expediente tmp = db.Expediente.Find(id);
            if (tmp == null)
                throw new Exception("Expediente inexistente");

            if (db.Expediente.Where(x => x.CodigoInterno == expediente.CodigoInterno &&
                x.IdCaja == expediente.IdCaja && x.IdExpediente != expediente.IdExpediente).Count() > 0)
                throw new Exception("Ya existe esta expediente en la caja");

            tmp.CodigoInterno = expediente.CodigoInterno;
            tmp.CodigoExterno = expediente.CodigoInterno;
            //tmp.ConteoArchivos = expediente.ConteoArchivos;

            db.SaveChanges();

            return ExpedienteSinReferencias(tmp);

        }

        public bool DeleteExpedientes(int[] ids)
        {
            foreach (int id in ids)
            {
                Expediente e = db.Expediente.Find(id);
                if (e != null)
                {
                    db.Expediente.Remove(e);
                    db.SaveChanges();
                }
            }

            return true;
        }

        public Expediente GetExpedienteById(int id)
        {
            Expediente e = null;
            e = db.Expediente.Find(id);
            if (e == null)
            {
                throw new Exception("El expediente no existe");
            }
            //Creamos uan acopia para evitar referencias circulares 
            return ExpedienteSinReferencias(e);
        }

        private Expediente ExpedienteSinReferencias(Expediente c)
        {
            Expediente cNew = new Expediente()
            {
                IdExpediente = c.IdExpediente,
                CodigoInterno = c.CodigoInterno,
                ConteoArchivos = c.ConteoArchivos
            };

            return cNew;
        }

        public PaginaResultados<ExpedienteTableRow> GetPaginaResultados(int IdCaja,
            int page, int pagesize, string SortColumn, string SortDirection, StringDictionary Params)
        {
            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "CodigoInterno";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            string FiltroExpedientes = "";
            if (Params != null)
            {
                if (Params.ContainsKey("FiltroExpedientes"))
                {
                    FiltroExpedientes = Params["FiltroExpedientes"];
                }
            }


                PaginaResultados<ExpedienteTableRow> p = new PaginaResultados<ExpedienteTableRow>(SortColumn, SortDirection);


            string bdQuery = $"select IdExpediente,Indice,Ruta,IdImportacion, CodigoInterno,ConteoArchivos from Expediente where IdCaja={IdCaja} ";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdExpediente) from ({bdQuery}) as data ";

            string w = $" where (1=1)";

            if (FiltroExpedientes != "") {
                w += $" and (CodigoInterno like '%{FiltroExpedientes}%')";
            }

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";

            //FileLog.Log(sqlPage);

            if (FiltroExpedientes != "")
            {
                p.Resultados = db.Database.SqlQuery<ExpedienteTableRow>(sqlPage, new SqlParameter("", "")).ToList()
                    .Select(x=>new ExpedienteTableRow() { CodigoInterno = x.CodigoInterno, ConteoArchivos =x.ConteoArchivos ,
                     Filtered = true, IdExpediente =x.IdExpediente, IdImportacion = x.IdImportacion, Indice = x.Indice , Ruta = x.Ruta})
                    .ToList();
            }
            else {
                p.Resultados = db.Database.SqlQuery<ExpedienteTableRow>(sqlPage, new SqlParameter("", "")).ToList();
            }
            
            p.TamanoPagina = pagesize;
            p.PaginaActual = page;
            p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            return p;
        }


        #endregion
    }
}
