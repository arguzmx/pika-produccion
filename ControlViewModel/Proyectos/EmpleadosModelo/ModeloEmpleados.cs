using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.EmpleadosModelo
{
    public class ModeloEmpleados
    {
        private ARGUZCTLEntities db;
        public ModeloEmpleados()
        {
            db = new ARGUZCTLEntities();
        }

        #region Props
        private List<Empleado> _ListaEmpleados;

        public List<Empleado> ListaEmpleados
        {
            get { return _ListaEmpleados; }
            set { _ListaEmpleados = value; }
        }


        #endregion

        public List<Empleado> ObtieneEmpleados(bool todos, string IdProyecto) {
            _ListaEmpleados = new List<Empleado>();

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string query = $@"select *  from Empleado e 
                                inner join RolEmpleado re on e.IdEmpleado = re.IdEmpleado
                                inner join Proyecto p on re.IdProyecto = p.IdProyecto 
                                where p.IdProyecto='{IdProyecto}'";

                query = $@"select *  from Empleado e where 1=1 ";
                if (!todos)
                {
                    query = query + $" and e.estado={(short)EstadoUsuario.activo}";

                }
                query = query + "order by e.nombre, e.Apellidos";
                _ListaEmpleados = db.Database.SqlQuery<Empleado>(query, new System.Data.SqlClient.SqlParameter("", "")).ToList();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtieneEmpleados: " + ex.ToString());
            }

            return _ListaEmpleados;
        }

        public Empleado BuscaEmpleadoId(string Id)
        {

            Empleado r = null;
            try
            {
                r = db.Empleado.Find(Id);
            }
            catch (Exception ex)
            {

                FileLog.Log("Error BuscaEmpleado: " + ex.ToString());
            }
            return r;
        }

        public List<Empleado> BuscaEmpleado(string filtro) {
            _ListaEmpleados = new List<Empleado>();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string query = "";
                string conditions = "";

                if (filtro.Contains(' '))
                {
                    var filtros = filtro.Split(' ');
                    for (int i = 0; i < filtros.Length; i++)
                    {
                        conditions += " Nombre like '%" + filtros[i] + "%' or Apellidos like '%" + filtros[i] + "%' or";
                    }
                    conditions = conditions.TrimEnd('r').TrimEnd('o') + " order by Apellidos";
                }
                else
                {
                    conditions = " Nombre like '%" + filtro + "%' or Apellidos like '%" + filtro + "%' order by Apellidos";
                }
                _ListaEmpleados = db.Database.SqlQuery<Empleado>("SELECT * FROM Empleado WHERE DeSistema = 0 and " + conditions).ToList();

            }
            catch (Exception ex)
            {

                ControlUtil.log.FileLog.Log("Error BuscaEmpleado: " + ex.ToString());
            }
            return _ListaEmpleados;
        }



        #region crud empleados

        public Empleado AddEmpleado(Empleado e, string ConfContrasena)
        {
            try
            {
                Empleado tmp = GetEmpleadoByIdUnico(e.IdUnico);
                if (tmp == null)
                {
                    if (e.Contrasena != ConfContrasena)
                        throw new Exception("La contraseña y su confirmación deben coincidir. ");

                    tmp = new Empleado()
                    {
                        FechaNamiento = DateTime.Now,
                        IdEmpleado = Guid.NewGuid().ToString(),
                        IdUnico = e.IdUnico,
                        Nombre = e.Nombre,
                        Apellidos = e.Apellidos,
                        Email = string.IsNullOrEmpty(e.Email) ? e.IdUnico : e.Email,
                        DeSistema = e.DeSistema,
                        Contrasena = ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(e.Contrasena),
                        AdministradorSistema = e.AdministradorSistema,
                        Estado = e.Estado
                    };

                    db.Empleado.Add(tmp);
                    db.SaveChanges();
                }
                else
                    throw new Exception("El RFC ya se encuentra registrado. ");

                return tmp;
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                throw;
            }
          
        }

        public Empleado UpdateEmpleado(Empleado e, string id, bool opcionales) {
            Empleado tmp = db.Empleado.Find(id);
            if (tmp == null)
                throw new Exception("Empleado inexistente");

            if (!opcionales)
            {
                if (tmp.DeSistema)
                {
                    tmp.Nombre = e.Nombre;
                    tmp.Apellidos = e.Apellidos;
                    tmp.Estado = e.Estado;
                    tmp.AdministradorSistema = e.AdministradorSistema;
                }
                else
                {
                    if (db.Empleado.Where(x=>x.IdUnico.ToLower() == e.IdUnico.ToLower() 
                        && x.IdEmpleado != e.IdEmpleado).Count() > 0)
                        throw new Exception("El RFC del empleado ya existe");

                    tmp.IdUnico = e.IdUnico;
                    tmp.Nombre = e.Nombre;
                    tmp.Apellidos = e.Apellidos;
                    tmp.DeSistema = e.DeSistema;
                    tmp.AdministradorSistema = e.AdministradorSistema;
                    tmp.Estado = e.Estado;
                }
            }
            else
            {
                tmp.Genero = e.Genero;
                tmp.FechaNamiento = e.FechaNamiento != null ? tmp.FechaNamiento : DateTime.Now;
                tmp.Nss = e.Nss;
                tmp.Curp = e.Curp;
                tmp.LugarNacimiento = e.LugarNacimiento;
                tmp.EstadoCivil = e.EstadoCivil;
                tmp.Calle = e.Calle;
                tmp.Numero = e.Numero;
                tmp.Colonia = e.Colonia;
                tmp.CP = e.CP;
                tmp.Municipio = e.Municipio;
                tmp.EstadoDireccion = e.EstadoDireccion;
            }

            db.SaveChanges();
            return EmpleadoSinReferencias(tmp);

        }

        public bool DeleteEmps(string[] ids)
        {
            foreach (string id in ids)
            {
                Empleado e = db.Empleado.Find(id);
                if (e != null)
                {
                    //db.Empleado.Remove(e);
                    e.Estado = (short)EstadoUsuario.inactivo;
                    db.SaveChanges();
                }
            }

            return true;
        }


        public bool ReactivarEmpleados(string[] Ids) {
            foreach (string Id in Ids) {
                Empleado e = db.Empleado.Find(Id);
                if (e != null)
                {
                    //db.Empleado.Remove(e);
                    e.Estado = (short)EstadoUsuario.activo;
                    db.SaveChanges();
                }

            }
            return true;
        }

        public Empleado GetEmpleadoById(string id)
        {
            Empleado e = null;
            e = db.Empleado.Find(id);
            if (e == null)
            {
                throw new Exception("El empleado no existe");
            }
            //Creamos uan acopia para evitar referencias circulares 
            return EmpleadoSinReferencias(e);
        }

        public Empleado GetEmpleadoByIdUnico(string IdUnico)
        {
            Empleado e = db.Empleado.Where(x => x.IdUnico == IdUnico).Take(1).SingleOrDefault();
            if (e != null)
            {
                return EmpleadoSinReferencias(e);
            }
            else {
                return null;
            }
            
        }

        private Empleado EmpleadoSinReferencias(Empleado e)
        {
            Empleado cnew = new Empleado()
            {
                IdEmpleado = e.IdEmpleado,
                IdUnico = e.IdUnico,
                Nombre = e.Nombre,
                Apellidos = e.Apellidos,
                Email = e.Email,
                DeSistema = e.DeSistema,
                Contrasena = ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(e.Contrasena),
                AdministradorSistema = e.AdministradorSistema,
                Estado = e.Estado,

                Genero = e.Genero,
                FechaNamiento = e.FechaNamiento,
                Nss = e.Nss,
                Curp = e.Curp,
                LugarNacimiento = e.LugarNacimiento,
                EstadoCivil = e.EstadoCivil,
                Calle = e.Calle,
                Numero = e.Numero,
                Colonia = e.Colonia,
                CP = e.CP,
                Municipio = e.Municipio,
                EstadoDireccion = e.EstadoDireccion,

                Foto = e.Foto
            };

            return cnew;
        }

        public PaginaResultados<EmpleadoTableRow> GetPaginaResultados(string buscar, StringDictionary Params,
            int page, int pagesize, string SortColumn, string SortDirection)
        {

            string genero = "";
            string tipoAsignacion = "";
            short estado = 1;


            if (Params != null)
            {
                if (Params.ContainsKey("Genero"))
                {
                    genero = Params["Genero"];
                }

                if (Params.ContainsKey("TipoAsignacion"))
                {
                    tipoAsignacion = Params["TipoAsignacion"];
                }

                if (Params.ContainsKey("Estado"))
                {
                    string e = Params["Estado"];
                    switch (e)
                    {
                        case "true": estado = 1; break;
                        case "false": estado = 0; break;
                        default:
                            estado = 1;
                            break;
                    }
                }
            }



            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre, Apellidos";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<EmpleadoTableRow> p = new PaginaResultados<EmpleadoTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"select IdEmpleado,IdUnico,Nombre,Apellidos,DeSistema,Email,AdministradorSistema,Estado,
                                CASE Genero 
                                    WHEN 2 THEN 'Femenino'
                                    WHEN 1 THEN 'Masculino'
                                    ELSE 'Otro(sin especificar)' END as GeneroString,
                                FechaNamiento,Nss,Curp,LugarNacimiento, 
                                CASE EstadoCivil
                                    WHEN 1 THEN 'Soltero(a)'
                                    WHEN 2 THEN 'Comprometido(a)'
                                    WHEN 3 THEN 'Casado(a)'
                                    WHEN 4 THEN 'Divorciado(a)'
                                    WHEN 5 THEN 'Viudo(a)' END as EstadoCivil,
                                Calle, Numero,Colonia, CP, Municipio,EstadoDireccion ";

            if (!string.IsNullOrEmpty(tipoAsignacion))
            {
                /* 1 cualquiera, 
                 * 2 asignados a proyecto,
                 * 3 sin asignar a proyecto */
                switch (tipoAsignacion)
                {
                    case "1": bdQuery += $@" from Empleado";
                        break;
                    case "2": bdQuery += $@" from empleado where idempleado in 
                                        (select distinct e.IdEmpleado from empleado e 
                                        right join RolEmpleado re on e.IdEmpleado = re.IdEmpleado)";
                        break;
                    case "3":
                        bdQuery += " from empleado where IdEmpleado not in " +
                                  "(select distinct e.IdEmpleado from empleado e " +
                                  "right join RolEmpleado re on e.IdEmpleado = re.IdEmpleado)";
                        break;

                    default:
                        bdQuery += $@" from Empleado";
                        break;
                }
            }
            
            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdUnico) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";

            if (!string.IsNullOrEmpty(buscar))
            {
                w += $" and (Nombre + Apellidos + IdUnico + Email like '%{buscar}%')";
            }

            if (!string.IsNullOrEmpty(genero))
            {
                if (genero != "0")
                {
                    genero = genero == "2" ? "Femenino" : genero == "1" ? "Masculino" : "Otrx";
                    w += $" and (GeneroString = '{genero}')";
                }
            }

            w += $" and (Estado = {estado})";

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";
            
            try
            {
                p.Resultados = db.Database.SqlQuery<EmpleadoTableRow>(sqlPage, new SqlParameter("", "")).ToList();
                p.TamanoPagina = pagesize;
                p.PaginaActual = page;
                p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                throw ex;
            }
            return p;
        }


        #endregion

        #region foto empleado

        public bool SavePictureEmpleado(string id, string pic)
        {
            Empleado e = db.Empleado.Find(id);
            if (e != null)
                if (!string.IsNullOrWhiteSpace(pic))
                {
                    e.Foto = pic;
                    db.SaveChanges();
                    return true;
                }
                else
                    throw new Exception("La imagen está vacía");
            else
                throw new Exception("El empleado no existe");

        }

        public string GetFotoEmpleado(string id)
        {
            Empleado e = GetEmpleadoById(id);
            return !string.IsNullOrEmpty(e.Foto) ? e.Foto : "";
        }

        #endregion

        #region cambiar contraseña empleado

        public bool ChangePassword(string id, string newPass, string confPass)
        {
            Empleado e = db.Empleado.Find(id);
            if (e != null)
            {
                if (newPass == confPass)
                {
                    e.Contrasena = ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(newPass);
                    db.SaveChanges();
                    return true;
                }
                throw new Exception("La contraseña y su confirmación deben coincidir");
            }
                throw new Exception("El empleado no existe");


        }

        #endregion
    }
}
