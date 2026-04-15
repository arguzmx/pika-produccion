using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBModelSQL.DataModel;
using System.Data.SqlClient;
using ControlDefiniciones.PantillaMetadatos;
using System.Collections.Specialized;
using System.Collections;

namespace ControlViewModel.PlantillaMetadatos
{
    public static class gestorTablasMetadatosMSSQL
    {
        public static string NombreColumnaDesdeId(long IdCampoPlantillaMetadatos)
        {

            return "COL" + IdCampoPlantillaMetadatos.ToString();

        }
        public static string NombreTablaDesdeId(long IdPlantillaMetadatos)
        {
            return "ZMETADATO" + IdPlantillaMetadatos.ToString();
        }

        public static bool creaTabla(long IdPlantillaMetadatos)
        {
            bool resultado = true;
            try
            {

                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string sqls;

                string nombreTabla = NombreTablaDesdeId(IdPlantillaMetadatos);

                sqls = "CREATE TABLE [" + nombreTabla + "] ( [IdIndiceMetadatos] int IDENTITY(1,1) NOT NULL, [IdPlantillaMetadatos] BIGINT NOT NULL, CONSTRAINT [PK_IndiceMetadatos" + IdPlantillaMetadatos.ToString() + "] PRIMARY KEY ([IdIndiceMetadatos]),"
                    //+ " TipoOrigen int not null default(0),"
                    + " TipoOrigen varchar(max) not null default('0'),"
                    + " IdProyecto varchar(50) not null,"
                    + " IdTipoLote varchar(50) null,"
                    + " IdLote int not null default(0),"
                    + " FechaCreacion Datetime not null default (getdate()));";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                sqls = "CREATE NONCLUSTERED INDEX [IDX_IndiceMetadatos_Plantilla" + IdPlantillaMetadatos.ToString() + "] ON [" + nombreTabla + "] ([IdPlantillaMetadatos])";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                sqls = "CREATE NONCLUSTERED INDEX [IDX_IndiceMetadatos_Proyecto" + IdPlantillaMetadatos.ToString() + "] ON [" + nombreTabla + "] ([IdProyecto])";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                sqls = "CREATE NONCLUSTERED INDEX [IDX_IndiceMetadatos_TipoLote" + IdPlantillaMetadatos.ToString() + "] ON [" + nombreTabla + "] ([IdTipoLote])";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                sqls = "CREATE NONCLUSTERED INDEX [IDX_IndiceMetadatos_Lote" + IdPlantillaMetadatos.ToString() + "] ON [" + nombreTabla + "] ([IdLote])";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("ErrorCrearTablaDinámica: " + ex.ToString());
                resultado = false;
            }

            return resultado;
        }


        public static bool eliminaTabla(long IdPlantillaMetadatos)
        {
            bool resultado = true;
            try
            {

                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string sqls;

                string nombreTabla = NombreTablaDesdeId(IdPlantillaMetadatos);

                sqls = "drop TABLE [" + nombreTabla + "]";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            }
            catch (Exception ex)
            {

                resultado = false;
            }

            return resultado;

        }


        public static bool creaCampo(long IdPlantillaMetadatos, long IdCampoPlantillaMetadatos, TipoDatoCampo Tipo, int longitud)
        {
            bool respuesta = true;
            string nombreTabla = NombreTablaDesdeId(IdPlantillaMetadatos);
            string nombreColumna = NombreColumnaDesdeId(IdCampoPlantillaMetadatos);
            string tipoColumna = obtenerTipoVariableSQL(Tipo, longitud);

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string sqls = "alter TABLE [" + nombreTabla + "] add [" + nombreColumna + "] " + tipoColumna;
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
                db.Dispose();
            }
            catch (Exception ex)
            {

                respuesta = false;
            }
            return respuesta;
        }

        private static string obtenerTipoVariableSQL(TipoDatoCampo tipo, int longitud)
        {
            string variable = "";
            switch (tipo)
            {
                case TipoDatoCampo.folio:
                    variable = "nvarchar(250)";
                    break;

                case TipoDatoCampo.texto_limitado:
                    variable = "nvarchar(" + longitud + ")";
                    break;
                case TipoDatoCampo.booleano:
                    variable = "bit";
                    break;
                case TipoDatoCampo.entero:
                    variable = "int";
                    break;
                case TipoDatoCampo.fecha:
                    variable = "date";
                    break;
                case TipoDatoCampo.fechahora:
                    variable = "datetime";
                    break;
                case TipoDatoCampo.flotante:
                    variable = "float";
                    break;
                case TipoDatoCampo.hora:
                    variable = "time";
                    break;
                case TipoDatoCampo.lista:
                    variable = "varchar(max)";
                    break;
                case TipoDatoCampo.texto:
                    variable = "varchar(max)";
                    break;
                case TipoDatoCampo.edad:
                    variable = "date";
                    break;
                case TipoDatoCampo.ninguno:
                    variable = "";
                    break;
            }
            return variable;
        }

        public static bool eliminaCampo(long IdPlantillaMetadatos, long IdCampoPlantillaMetadatos)
        {
            bool respuesta = true;

            string nombreTabla = NombreTablaDesdeId(IdPlantillaMetadatos);
            string nombreColumna = NombreColumnaDesdeId(IdCampoPlantillaMetadatos);

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string sqls = "alter TABLE [" + nombreTabla + "] drop column [" + nombreColumna + "] ";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
                db.Dispose();
            }
            catch (Exception)
            {
                respuesta = false;
            }
            return respuesta;
        }

        public static bool insertaDatos(int IdPlantillaMetadatos, StringDictionary datos, string IdProyecto, string IdTipoLote, int IdLote = 0)
        {
            //Esta rutina asume que los campos ya fueron validados 
            //1. Valida si los datos existen para el IdContacto, 
            //2 si no esxieten los inserta
            //3. Si existen los actualiza
            bool respuesta = false;
            string contenido;
            long valueIdConacto;
            bool ExisteIdContacto;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();

                string nombreTabla = NombreTablaDesdeId(IdPlantillaMetadatos);

                string sql = "INSERT INTO " + nombreTabla;
                ControlUtil.log.FileLog.Log(">>BC" );
                contenido = generaContenidoInsertaDatos(datos, IdPlantillaMetadatos, IdProyecto, IdTipoLote, IdLote);
                ControlUtil.log.FileLog.Log(">>" + sql + contenido);

                db.Database.ExecuteSqlCommand(sql + contenido, new SqlParameter("", ""));

                //string SQLs = "SELECT IdContacto FROM " + nombreTabla + " WHERE IdContacto = " + IdContacto;

                //valueIdConacto = db.Database.SqlQuery<long>(SQLs, new SqlParameter("", "")).FirstOrDefault();
                //ExisteIdContacto = valueIdConacto > 0 ? true : false;

                //SQLs = ExisteIdContacto == true ? "UPDATE " + nombreTabla : "INSERT INTO " + nombreTabla;
                //contenido = generaContenidoInsertaDatos(ExisteIdContacto, datos, IdAgencia, IdContacto, IdPlantillaMetadatos);

                //SQLs += ExisteIdContacto == true ? contenido + " WHERE IdContacto = " + IdContacto : contenido;

                //ControlUtil.log.FileLog.Log(">>" + SQLs);

                //db.Database.ExecuteSqlCommand(SQLs, new SqlParameter("", ""));
                db.Dispose();
                respuesta = true;
            }
            catch (Exception ex)
            {
                respuesta = false;
                ControlUtil.log.FileLog.Log("Error insertaDatos: " + ex.ToString());
            }
            return respuesta;

        }
        public static bool insertaDatos(int IdPlantillaMetadatos, StringDictionary datos, string IdProyecto, string IdTipoLote, string tipoOrigen = "",int IdLote = 0)
        {
            //Esta rutina asume que los campos ya fueron validados 
            //1. Valida si los datos existen para el IdContacto, 
            //2 si no esxieten los inserta
            //3. Si existen los actualiza
            bool respuesta = false;
            string contenido;
            long valueIdConacto;
            bool ExisteIdContacto;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();

                string nombreTabla = NombreTablaDesdeId(IdPlantillaMetadatos);

                string sql = "INSERT INTO " + nombreTabla;
                if (!string.IsNullOrEmpty(tipoOrigen))
                {
                    ControlUtil.log.FileLog.Log(">>BC");

                    contenido = generaContenidoInsertaDatos(datos, IdPlantillaMetadatos, IdProyecto, IdTipoLote, tipoOrigen, IdLote);

                    ControlUtil.log.FileLog.Log(">>" + sql + contenido);
                    db.Database.ExecuteSqlCommand(sql + contenido, new SqlParameter("", ""));
                    db.Dispose();
                    respuesta = true;
                }
                else
                {
                    respuesta = false;
                }
                

                //string SQLs = "SELECT IdContacto FROM " + nombreTabla + " WHERE IdContacto = " + IdContacto;

                //valueIdConacto = db.Database.SqlQuery<long>(SQLs, new SqlParameter("", "")).FirstOrDefault();
                //ExisteIdContacto = valueIdConacto > 0 ? true : false;

                //SQLs = ExisteIdContacto == true ? "UPDATE " + nombreTabla : "INSERT INTO " + nombreTabla;
                //contenido = generaContenidoInsertaDatos(ExisteIdContacto, datos, IdAgencia, IdContacto, IdPlantillaMetadatos);

                //SQLs += ExisteIdContacto == true ? contenido + " WHERE IdContacto = " + IdContacto : contenido;

                //ControlUtil.log.FileLog.Log(">>" + SQLs);

                //db.Database.ExecuteSqlCommand(SQLs, new SqlParameter("", ""));
             
            }
            catch (Exception ex)
            {
                respuesta = false;
                ControlUtil.log.FileLog.Log("Error insertaDatos: " + ex.ToString());
            }
            return respuesta;

        }

        private static string generaContenidoInsertaDatos(StringDictionary datos, long IdPlantillaMetadatos, string IdProyecto, string IdTipoLote, int IdLote = 0)
        {
            int tipoOrigen = 0;//Por implementar
            string contenido = "";
            string keys = "";
            string campos = "";
            DictionaryEntry[] myArr = new DictionaryEntry[datos.Count];
            datos.CopyTo(myArr, 0);

            var todayFormatted = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            keys = "IdPlantillaMetadatos, TipoOrigen, IdProyecto, IdTipoLote, IdLote, FechaCreacion,";
            campos = IdPlantillaMetadatos + "," + tipoOrigen + ",'" + IdProyecto + "','" + IdTipoLote + "'," + IdLote + ",'" + todayFormatted + "',";

            for (int i = 0; i < myArr.Length; i++)
            {
                keys += myArr[i].Key + ",";
                campos += " " + myArr[i].Value + ",";
            }
            keys = keys.TrimEnd(',');
            campos = campos.TrimEnd(',');

            contenido = " (" + keys + ") values(" + campos + ")";

            return contenido;
        }
        private static string generaContenidoInsertaDatos(StringDictionary datos, long IdPlantillaMetadatos, string IdProyecto, string IdTipoLote, string tipoOrigen = "", int IdLote = 0)
        {
            if (string.IsNullOrEmpty(tipoOrigen)) tipoOrigen = "0";
            string contenido = "";
            string keys = "";
            string campos = "";
            DictionaryEntry[] myArr = new DictionaryEntry[datos.Count];
            datos.CopyTo(myArr, 0);

            var todayFormatted = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            keys = "IdPlantillaMetadatos, TipoOrigen, IdProyecto, IdTipoLote, IdLote, FechaCreacion,";
            campos = IdPlantillaMetadatos + "," + tipoOrigen + ",'" + IdProyecto + "','" + IdTipoLote + "'," + IdLote + ",'" + todayFormatted + "',";

            for (int i = 0; i < myArr.Length; i++)
            {
                keys += myArr[i].Key + ",";
                campos += " " + myArr[i].Value + ",";
            }
            keys = keys.TrimEnd(',');
            campos = campos.TrimEnd(',');

            contenido = " (" + keys + ") values(" + campos + ")";

            return contenido;
        }

    }
}
