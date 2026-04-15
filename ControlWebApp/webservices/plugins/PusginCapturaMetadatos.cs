using Angle.Models.agente;
using ControlUtil.log;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Angle.webservices.plugins
{
    public class PluginCapturaMetadatos
    {
        public const int MAX_CAPTURAS_PARELELAS = 2;

        public const int MIN_CAPTURAS_VERIFICAICON = 2;

        private ARGUZCTLEntities db;

        private StringDictionary _DuplasCorrectas;

        public StringDictionary DuplasCorrectas
        {
            get
            {
                return this._DuplasCorrectas;
            }
            set
            {
                this._DuplasCorrectas = value;
            }
        }

        public int IdCaptura
        {
            get;
            set;
        }

        public PluginCapturaMetadatos()
        {
            this.db = new ARGUZCTLEntities();
        }

        public PluginCapturaMetadatos.EstadoCaptura ActualizarCaptura(int Id, int IdCaja, List<DuplaKiosko> Valores)
        {
            PluginCapturaMetadatos.EstadoCaptura estadoCaptura;
            FileLog.Log(string.Format(">{0}", Id));
            try
            {
                VerificacionCaptura verificacionCaptura = null;
                verificacionCaptura = this.db.VerificacionCaptura.Find(new object[] { Id });
                List<string> strs = this.CamposMetadatos(verificacionCaptura.IdObjetoAsociado, verificacionCaptura.MetadatosId);
                List<VerificacionCapturaItem> list = (
                    from x in this.db.VerificacionCapturaItems
                    where x.VerificacionCapturaId == Id
                    select x).ToList<VerificacionCapturaItem>();
                List<VerificacionCapturaItem> verificacionCapturaItems = new List<VerificacionCapturaItem>();
                foreach (VerificacionCapturaItem verificacionCapturaItem in list)
                {
                    if (strs.IndexOf(verificacionCapturaItem.IdCampo) < 0)
                    {
                        verificacionCapturaItems.Add(verificacionCapturaItem);
                    }
                }
                bool flag = false;
                foreach (string str in strs)
                {
                    if ((
                        from x in list
                        where x.IdCampo == str
                        select x).Count<VerificacionCapturaItem>() == 0)
                    {
                        VerificacionCapturaItem verificacionCapturaItem1 = new VerificacionCapturaItem()
                        {
                            IdCampo = str,
                            Updated = false,
                            VerificacionCapturaId = verificacionCaptura.Id
                        };
                        this.db.VerificacionCapturaItems.Add(verificacionCapturaItem1);
                        this.db.SaveChanges();
                        flag = true;
                    }
                }
                if (flag)
                {
                    list = (
                        from x in this.db.VerificacionCapturaItems
                        where x.VerificacionCapturaId == Id
                        select x).ToList<VerificacionCapturaItem>();
                }
                PluginCapturaMetadatos.EstadoCaptura estadoCaptura1 = PluginCapturaMetadatos.EstadoCaptura.EnEjecucion;
                if (verificacionCaptura == null)
                {
                    estadoCaptura1 = PluginCapturaMetadatos.EstadoCaptura.Inexistente;
                }
                else
                {
                    int num = 0;
                    foreach (VerificacionCapturaItem verificacionCapturaItem2 in list)
                    {
                        DuplaKiosko duplaKiosko = (
                            from x in Valores
                            where x.Id == verificacionCapturaItem2.IdCampo
                            select x).SingleOrDefault<DuplaKiosko>();
                        if (duplaKiosko != null)
                        {
                            verificacionCapturaItem2.Value = duplaKiosko.Name.Split(new char[] { '|' })[0];
                            verificacionCapturaItem2.Props = duplaKiosko.Name.Split(new char[] { '|' })[1];
                            num++;
                        }
                    }
                    this.db.SaveChanges();
                    estadoCaptura1 = (num != list.Count ? PluginCapturaMetadatos.EstadoCaptura.Incompleta : PluginCapturaMetadatos.EstadoCaptura.Finalizada);
                }
                estadoCaptura = estadoCaptura1;
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log("-----------------------");
                FileLog.Log(exception.ToString());
                throw exception;
            }
            return estadoCaptura;
        }

        public PluginCapturaMetadatos.EstadoCaptura ActualizCapturaFinalizada(int Id, string MetadatosId)
        {
            string str = "";
            List<VerificacionCapturaItem> list = (
                from x in this.db.VerificacionCapturaItems
                where x.VerificacionCapturaId == Id
                select x).ToList<VerificacionCapturaItem>();
            foreach (VerificacionCapturaItem verificacionCapturaItem in list)
            {
                str = string.Concat(new string[] { str, "update Expediente set CodigoExterno='", verificacionCapturaItem.Value, "', CodigoInterno='", verificacionCapturaItem.Value, "' where IdExpediente=", verificacionCapturaItem.IdCampo, ";" });
                this.db.Database.ExecuteSqlCommand(str, new object[] { new SqlParameter("", "") });
            }
            return PluginCapturaMetadatos.EstadoCaptura.Finalizada;
        }

        public PluginCapturaMetadatos.EstadoCaptura AnalizaCapturaFinalizada(int IdObjeto, string MetadatosId)
        {
            PluginCapturaMetadatos.EstadoCaptura estadoCaptura;
            FileLog.Log("Analizando");
            this._DuplasCorrectas = null;
            List<DuplaKiosko> duplaKioskos = new List<DuplaKiosko>();
            List<VerificacionCaptura> list = (
                from x in this.db.VerificacionCaptura
                where x.IdObjetoAsociado == IdObjeto && x.MetadatosId == MetadatosId
                select x).ToList<VerificacionCaptura>();
            FileLog.Log(string.Format("Total verificaciones {0}", list.Count));
            List<string> strs = this.CamposMetadatos(IdObjeto, MetadatosId);
            if (strs.Count<string>() != 0)
            {
                FileLog.Log(string.Format("Total campos {0}", strs.Count));
                bool flag = false;
                for (int i = 0; i < list.Count; i++)
                {
                    FileLog.Log(string.Format("{0} +1={1} < {2}", i, i + 1, list.Count));
                    if (i + 1 < list.Count)
                    {
                        FileLog.Log(string.Format("ok j={0} j<{1}", i + 1, list.Count));
                        int num = i + 1;
                        while (num < list.Count)
                        {
                            FileLog.Log(string.Format("{0} VS {1}", list[i].Id, list[num].Id));
                            this._DuplasCorrectas = new StringDictionary();
                            flag = true;
                            List<VerificacionCapturaItem> verificacionCapturaItems = (
                                from x in list[i].Items
                                orderby x.IdCampo
                                select x).ToList<VerificacionCapturaItem>();
                            List<VerificacionCapturaItem> list1 = (
                                from x in list[num].Items
                                orderby x.IdCampo
                                select x).ToList<VerificacionCapturaItem>();
                            foreach (string str in strs)
                            {
                                VerificacionCapturaItem verificacionCapturaItem = (
                                    from x in verificacionCapturaItems
                                    where x.IdCampo == str
                                    select x).SingleOrDefault<VerificacionCapturaItem>();
                                VerificacionCapturaItem verificacionCapturaItem1 = (
                                    from x in list1
                                    where x.IdCampo == str
                                    select x).SingleOrDefault<VerificacionCapturaItem>();
                                if (verificacionCapturaItem == null)
                                {
                                    flag = false;
                                    break;
                                }
                                else if (verificacionCapturaItem1 == null)
                                {
                                    flag = false;
                                    break;
                                }
                                else
                                {
                                    string str1 = (verificacionCapturaItem.Value == verificacionCapturaItem1.Value ? "=" : "X");
                                    FileLog.Log(string.Concat(new string[] { verificacionCapturaItem.Value, " = ", verificacionCapturaItem1.Value, " ", str1 }));
                                    if (verificacionCapturaItem1.Value.TrimStart(new char[0]).TrimEnd(new char[0]).ToUpper() != verificacionCapturaItem.Value.TrimStart(new char[0]).TrimEnd(new char[0]).ToUpper())
                                    {
                                        flag = false;
                                    }
                                }
                            }
                            if (!flag)
                            {
                                num++;
                            }
                            else
                            {
                                this._DuplasCorrectas = new StringDictionary();
                                foreach (VerificacionCapturaItem verificacionCapturaItem2 in verificacionCapturaItems)
                                {
                                    this._DuplasCorrectas.Add(verificacionCapturaItem2.IdCampo, verificacionCapturaItem2.Value);
                                    DuplaKiosko duplaKiosko = new DuplaKiosko()
                                    {
                                        Id = verificacionCapturaItem2.IdCampo,
                                        Name = verificacionCapturaItem2.Value.TrimStart(new char[0]).TrimEnd(new char[0])
                                    };
                                    duplaKioskos.Add(duplaKiosko);
                                }
                                break;
                            }
                        }
                        FileLog.Log(string.Format(" === {0}", flag));
                        if (flag)
                        {
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    estadoCaptura = PluginCapturaMetadatos.EstadoCaptura.EnEjecucion;
                }
                else
                {
                    string str2 = "";
                    foreach (DuplaKiosko duplaKiosko1 in duplaKioskos)
                    {
                        str2 = string.Concat(new string[] { str2, "update Expediente set CodigoExterno='", duplaKiosko1.Name, "', CodigoInterno='", duplaKiosko1.Name, "' where IdExpediente=", duplaKiosko1.Id, ";" });
                    }
                    if (str2 != "")
                    {
                        this.db.Database.ExecuteSqlCommand(str2, new object[] { new SqlParameter("", "") });
                    }
                    estadoCaptura = PluginCapturaMetadatos.EstadoCaptura.Finalizada;
                }
            }
            else
            {
                estadoCaptura = PluginCapturaMetadatos.EstadoCaptura.SinCampos;
            }
            return estadoCaptura;
        }

        public List<string> CamposMetadatos(int IdObjeto, string IdMetadatos)
        {
            List<string> list = (
                from x in this.db.Expediente
                where x.IdCaja == IdObjeto
                orderby x.Indice
                select x.IdExpediente.ToString()).ToList<string>();
            return list;
        }

        public PluginCapturaMetadatos.EstadoCaptura CrearCaptura(int IdObjeto, int IdProceso, string MetadatosId)
        {
            PluginCapturaMetadatos.EstadoCaptura estadoCaptura;
            FileLog.Log(string.Format("Crea Capruta {0}", IdProceso));
            if (this.CamposMetadatos(IdObjeto, MetadatosId).Count != 0)
            {
                VerificacionCaptura verificacionCaptura = new VerificacionCaptura()
                {
                    IdHistorialProceso = IdProceso,
                    IdObjetoAsociado = IdObjeto,
                    Indice = 0,
                    MetadatosId = MetadatosId
                };
                this.db.VerificacionCaptura.Add(verificacionCaptura);
                this.db.SaveChanges();
                this.IdCaptura = verificacionCaptura.Id;
                estadoCaptura = PluginCapturaMetadatos.EstadoCaptura.EnEjecucion;
            }
            else
            {
                estadoCaptura = PluginCapturaMetadatos.EstadoCaptura.SinCampos;
            }
            return estadoCaptura;
        }

        public PluginCapturaMetadatos.DisponibilidadCaptura GetEstadoCaptura(int IdObjeto, string MetadatosId)
        {
            return PluginCapturaMetadatos.DisponibilidadCaptura.EnEjecucionDisponible;
        }

        public List<DuplaKiosko> ObtieneCapturas(int IdObjeto)
        {
            List<DuplaKiosko> duplaKioskos = new List<DuplaKiosko>();
            int num = 1;
            List<VerificacionCaptura> list = (
                from x in this.db.VerificacionCaptura
                where x.IdObjetoAsociado == IdObjeto
                orderby x.Id descending
                select x).ToList<VerificacionCaptura>();
            foreach (VerificacionCaptura verificacionCaptura in list)
            {
                if (verificacionCaptura.Items.Count > 0)
                {
                    duplaKioskos.AddRange((
                        from x in verificacionCaptura.Items.ToList<VerificacionCapturaItem>()
                        select new DuplaKiosko()
                        {
                            Id = x.IdCampo,
                            Name = string.Concat(x.Value, "|", x.Props)
                        }).ToList<DuplaKiosko>());
                    num++;
                }
                if (num > 2)
                {
                    break;
                }
            }
            return duplaKioskos;
        }

        public enum DisponibilidadCaptura
        {
            SinCaptura = 0,
            EnEjecucionNoDisponible = 5,
            EnEjecucionDisponible = 6,
            Finalizada = 10
        }

        public enum EstadoCaptura
        {
            SinCaptura = 0,
            SinCampos = 1,
            EnEjecucion = 5,
            Finalizada = 10,
            Incompleta = 11,
            Inexistente = 12
        }
    }
}