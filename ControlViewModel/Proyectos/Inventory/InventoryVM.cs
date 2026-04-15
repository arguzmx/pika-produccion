using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.Inventario;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Inventory
{
    public class InventoryVM
    {
        private const  string ICON_CATEGORY= "folder";
        private const string  ICON_TYPE = "tag";

        private ARGUZCTLEntities db;
        public InventoryVM() {
            db = new ARGUZCTLEntities();

        }


        #region Soporte

        public List<Proyecto> GetProyectos() {
            return db.Proyecto.Where(x => x.Status == 0).OrderBy(x => x.Nombre).ToList().Select(x => new Proyecto() {
                 Nombre = x.Nombre , IdProyecto = x.IdProyecto
            }).ToList();
        }

        public List<SitioLaboral> GetSitioProyecto(string Id)
        {
            return db.SitioLaboral.Where(x => x.IdProyecto==Id).OrderBy(x => x.Nombre).ToList().Select(x => new SitioLaboral()
            { Nombre=x.Nombre, IdSitioLaboral=x.IdSitioLaboral
            }).ToList();
        }


        public List<LoteProyecto> GetTipoLoteProyecto()
        {

            return db.LoteProyecto.Include("TipoLote").ToList();


        }

        #endregion

        #region Activos
        public bool UnSetProjectAssets(int[] ids)
        {
            foreach (int id in ids)
            {
                ActivoInventario Activo = db.ActivosInventario.Find(id);
                if (Activo != null)
                {
                    List<InventarioProyecto> inventario = db.InventarioProyectos.Where(x => x.ActivoInventarioId == id).ToList();
                    if (inventario.Count() > 0)
                    {
                        db.InventarioProyectos.RemoveRange(inventario);
                        db.SaveChanges();
                    }
                }
            }
            return true;
        }


        public bool SetProjectAssets(int[] ids, string ProyectoId, bool Reemplazar) {
            foreach (int id in ids)
            {
                ActivoInventario Activo = db.ActivosInventario.Find(id);
                if (Activo != null)
                {
                    List<InventarioProyecto> inventario = db.InventarioProyectos.Where(x => x.ActivoInventarioId == id).ToList();
                    if (inventario.Count() > 0)
                    {
                        if (Reemplazar)
                        {
                            db.InventarioProyectos.RemoveRange(inventario);
                            db.SaveChanges();
                        }
                        else {
                            throw new Exception($"El activo  {Activo.Descripcion} {Activo.NoSerie} esta asociado a un proyecto");
                        }
                        
                    }


                }

                db.InventarioProyectos.Add(new InventarioProyecto() { ActivoInventarioId = id, IdProyecto = ProyectoId }); 

            }

            db.SaveChanges();

            return true;
        }

        public bool DeleteActivoById(int[] ids) {

            foreach (int id in ids) {
                ActivoInventario Activo = db.ActivosInventario.Find(id);
                if (Activo != null)
                {
                    if (db.InventarioProyectos.Where(x => x.ActivoInventarioId == id).Count() > 0)
                    {
                        throw new Exception($"El activo  {Activo.Descripcion} {Activo.NoSerie} esta asociado a un proyecto");
                    }
                    db.ActivosInventario.Remove(Activo);
                }
            }
            
            db.SaveChanges();

            return true;
        }


        public ActivoInventario GetActivoById(int id) {
            ActivoInventario Activo = db.ActivosInventario.Find(id);

            if (Activo == null) {
                throw new Exception("Activo inexistente");
            }
            ActivoInventario b = new ActivoInventario()
            {
                Id = Activo.Id,
                RequiereGarantia = Activo.RequiereGarantia,
                RequiereMantenimiento = Activo.RequiereMantenimiento,
                TipoActivoInventarioId = Activo.TipoActivoInventarioId,
                CategoriaInventarioId = Activo.CategoriaInventarioId,
                CodigoBarras = Activo.CodigoBarras,
                Costeable = Activo.Costeable,
                Descripcion = Activo.Descripcion,
                Desechable = Activo.Desechable,
                Marca = Activo.Marca,
                Modelo = Activo.Modelo,
                NoSerie = Activo.NoSerie
            };
            return b;
        }

        public ActivoInventario UpdateActivoInventario(int id, ActivoInventario Activo)
        {
            ActivoInventario temp = db.ActivosInventario.Find(id);

            if (temp == null)
            {
                throw new Exception("Activo inexistente");
            }


            temp.RequiereGarantia = Activo.RequiereGarantia;
            temp.RequiereMantenimiento = Activo.RequiereMantenimiento;
            temp.CodigoBarras = Activo.CodigoBarras;
            temp.Costeable = Activo.Costeable;
            temp.Descripcion = Activo.Descripcion;
            temp.Desechable = Activo.Desechable;
            temp.Marca = Activo.Marca;
            temp.Modelo = Activo.Modelo;
            temp.NoSerie = Activo.NoSerie;


            db.SaveChanges();

            return Activo;
        }

        public enum TipoAsignacion {
            Todos=0, Asignados=1, SinAsignar=2
        }

        public PaginaResultados<InventoryTableRowUI> GetInventory(string CategoryId, int TypeId, string txtBuscar, 
            string ProyectoId, TipoAsignacion Asignacion,  int page, int pagesize, string SortColumn, string SortDirection) {
            
            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Descripcion";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<InventoryTableRowUI> p = new PaginaResultados<InventoryTableRowUI>(SortColumn, SortDirection);


            string consultabase = @"
                     select a.Id, a.CategoriaInventarioId,  a.TipoActivoInventarioId, a.NoSerie,
                    a.CodigoBarras , a.Descripcion , a.Desechable , a.Costeable , a.RequiereGarantia, a.RequiereMantenimiento,
                    a.Marca, a.Modelo, c.Nombre as Categoria,
                    case when t.Nombre  is null then  '' else t.Nombre end as Tipo,
					case when p.Nombre is null then  '' else p.Nombre end as Proyecto, i.IdProyecto
                      from ActivoInventario a
                    inner join CategoriaInventario c on a.CategoriaInventarioId=c.Id
                    left join TipoActivoInventario t on a.TipoActivoInventarioId=t.Id
					left join InventarioProyecto i on a.Id=i.ActivoInventarioId
					left join Proyecto p on i.IdProyecto = p.IdProyecto
            ";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({consultabase}) as data ";
            string sqlCount = $"select count(id) from ({consultabase}) as data ";

            string w = $" where (1=1) ";

            if (TypeId != 0)
            {
                w += $" and (TipoActivoInventarioId={TypeId})  ";
            }
            else {
                w += $" and (CategoriaInventarioId='{CategoryId}')  ";
            }

            if (!string.IsNullOrEmpty(txtBuscar))
            {
                w = w + $" and ( Descripcion + Marca + Modelo + Tipo + Proyecto + Categoria  like '%{txtBuscar}%') ";
            }

            if (ProyectoId != "")
            {
                w = w + $" and ( IdProyecto='{ProyectoId}') ";
            }

            switch (Asignacion) {
                case TipoAsignacion.Asignados:
                    w = w + $" and ( IdProyecto is not null) ";
                    break;

                case TipoAsignacion.SinAsignar:
                    w = w + $" and ( IdProyecto is null) ";
                    break;
            }

            sql = sql + w;
            sqlCount = sqlCount + w;

            string sqlPage = $@"SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {(page * pagesize) + 1}
                        AND RowNum < { ((page * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";



            p.Resultados = db.Database.SqlQuery< InventoryTableRowUI>(sqlPage, new SqlParameter("", "")).ToList();
            p.TamanoPagina = pagesize;
            p.PaginaActual = page;
            p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            
            
            return p;
        }


        public List<ActivoInventario> AddActivoInventario(ActivoInventario Activo, int Copias) {

            List<ActivoInventario> lista = new List<ActivoInventario>();
            for (int i = 1; i <= Copias;i++) {
                ActivoInventario ac = new ActivoInventario()
                {
                    CategoriaInventarioId = Activo.CategoriaInventarioId,
                    CodigoBarras = Activo.CodigoBarras,
                    Costeable = Activo.Costeable,
                    Descripcion = Activo.Descripcion,
                    Desechable = Activo.Desechable,
                    Marca = Activo.Marca,
                    Modelo = Activo.Modelo,
                    NoSerie = Activo.NoSerie,
                    RequiereGarantia = Activo.RequiereGarantia,
                    RequiereMantenimiento = Activo.RequiereMantenimiento,
                };

                if ((int)Activo.TipoActivoInventarioId !=0) {
                    ac.TipoActivoInventarioId = (int)Activo.TipoActivoInventarioId;
                }

                if (Copias > 1) {
                    if (i != 1) {
                        ac.NoSerie = ac.NoSerie + "-" + i.ToString();
                    }
                }
                lista.Add(ac);
            }
            db.ActivosInventario.AddRange(lista);
            db.SaveChanges();

            return lista;
        }

        public ActivoInventario UpdateActivoInventario(ActivoInventario Activo, int Id)
        {
            ActivoInventario o = db.ActivosInventario.Find(Id);
            if (o == null)
            {
                throw new Exception("El activo no existe");
            }

            o.Marca = Activo.Marca;
            o.Modelo = Activo.Modelo;
            if ((int)Activo.TipoActivoInventarioId != 0)
            {
                o.TipoActivoInventarioId = (int)Activo.TipoActivoInventarioId;
            }
            o.NoSerie = Activo.NoSerie;
            o.CodigoBarras = Activo.CodigoBarras;
            o.Descripcion = Activo.Descripcion;
            o.Desechable = Activo.Desechable;
            o.Costeable = Activo.Costeable;
            o.RequiereGarantia = Activo.RequiereGarantia;
            o.RequiereMantenimiento = Activo.RequiereMantenimiento;

            db.SaveChanges();

            return o;
        }

        public bool DelActivoInventario(int Id)
        {
            ActivoInventario o = db.ActivosInventario.Find(Id);
            if (o == null)
            {
                throw new Exception("El activo no existe");
            }


            List<InventarioProyecto> proyectos = db.InventarioProyectos.Where(x => x.ActivoInventarioId == Id).ToList();
            if(proyectos.Count() > 0) {
                Proyecto p = db.Proyecto.Find(proyectos[0].IdProyecto);
                throw new Exception($"El activo está asociado al proyecto {p.Nombre}");
            }

            db.ActivosInventario.Remove(o);
            db.SaveChanges();
            return true;
        }

        #endregion

        #region Tipos Activo

               

        public TreeNodeUI AddTipoActivo(string Nombre, string CategoriaId)
        {
            if (db.TipoActivoInventario.Where(x => x.Nombre.ToLower() == Nombre.ToLower()
            && x.CategoriaInventarioId==CategoriaId).Count() > 0)
            {
                throw new Exception("El nombre del tipo ya existe");
            }

            TipoActivoInventario c = new TipoActivoInventario() { Nombre = Nombre, CategoriaInventarioId=CategoriaId };
            db.TipoActivoInventario.Add(c);
            db.SaveChanges();

            return new TreeNodeUI() { id = c.Id.ToString(), text = c.Nombre, imageHtml = ICON_TYPE };
        }

        public TreeNodeUI UpdateTipoActivo(string Nombre, int Id)
        {
            TipoActivoInventario c = db.TipoActivoInventario.Find(Id);
            if (c == null)
            {
                throw new Exception("El tipo no existe");
            }

            if (db.TipoActivoInventario.Where(x => x.Nombre.ToLower() == Nombre.ToLower()
            && x.CategoriaInventarioId ==c.CategoriaInventarioId
            && x.Id != Id).Count() > 0)
            {
                throw new Exception("El nombre del tipo ya existe");
            }

            c.Nombre = Nombre;
            db.SaveChanges();

            return new TreeNodeUI() { id = c.Id.ToString(), text = c.Nombre, imageHtml = ICON_TYPE };
        }

        public bool DelTipo(int Id)
        {
            TipoActivoInventario c = db.TipoActivoInventario.Find(Id);
            if (c == null)
            {
                throw new Exception("El tipo no existe");
            }

            if (c.Activos.Count > 0)
            {
                throw new Exception("El tipo tiene activos asociados");
            }

            db.TipoActivoInventario.Remove(c);
            db.SaveChanges();

            return true;
        }

        #endregion


        #region Categorias
        public List<TreeNodeUI> GetTree()
        {
            List<TreeNodeUI> l = new List<TreeNodeUI>();

            foreach (CategoriaInventario c in db.CategoriasInventario.OrderBy(x => x.Nombre).ToList())
            {
                TreeNodeUI n = new TreeNodeUI()
                {
                    id = c.Id,
                    text = c.Nombre,
                    imageHtml = ICON_CATEGORY
                };

                foreach (TipoActivoInventario t in db.TipoActivoInventario.
                    Where(x => x.CategoriaInventarioId == c.Id).
                    OrderBy(x => x.Nombre).ToList())
                {
                    n.children.Add(new TreeNodeUI()
                    {
                        id = t.Id.ToString(),
                        text = t.Nombre,
                        imageHtml = ICON_TYPE
                    });
                }

                l.Add(n);
            }

            return l;
        }


        public TreeNodeUI AddCategoria(string Nombre) {
            if (db.CategoriasInventario.Where(x => x.Nombre.ToLower() == Nombre.ToLower()).Count() > 0) {
                throw new Exception("El nombre de la categoría ya existe");
            }

            CategoriaInventario c = new CategoriaInventario() { Nombre = Nombre };
            db.CategoriasInventario.Add(c);
            db.SaveChanges();

            return new TreeNodeUI() { id = c.Id, text = c.Nombre, imageHtml = ICON_CATEGORY };
       }

        public TreeNodeUI UpdateCategoria(string Nombre, string Id)
        {
            CategoriaInventario c = db.CategoriasInventario.Find(Id);
            if  (c==null)
            {
                throw new Exception("La categoría no existe");
            }

            if (db.CategoriasInventario.Where(x => x.Nombre.ToLower() == Nombre.ToLower()
            && x.Id != Id).Count() > 0)
            {
                throw new Exception("El nombre de la categoría ya existe");
            }

            c.Nombre = Nombre;
            db.SaveChanges();

            return new TreeNodeUI() { id = c.Id, text = c.Nombre, imageHtml = ICON_CATEGORY };
        }

        public bool DelCategoria(string Id)
        {
            CategoriaInventario c = db.CategoriasInventario.Find(Id);
            if (c == null)
            {
                throw new Exception("La categoría no existe");
            }

           
            if (c.Activos.Count>0)
            {
                throw new Exception("La categoría tiene activos asociados");
            }

            db.TipoActivoInventario.RemoveRange(c.Tipos);
            db.CategoriasInventario.Remove(c);
            db.SaveChanges();

            return true;
        }


        #endregion




    }

}
