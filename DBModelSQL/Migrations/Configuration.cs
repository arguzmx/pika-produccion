namespace DBModelSQL.Migrations
{
    using ControlDefiniciones.Constantes;
    using ControlDefiniciones.enums;
    using DBModelSQL.DataModel;
    using DBModelSQL.DataModel.kpi;
    using DBModelSQL.DataModel.WF;
    using DBModelSQL.DataModel.WF.Plugin;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<DBModelSQL.DataModel.ARGUZCTLEntities>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }


        private List<ConfiguracionPlugin> ConfiguracionComumPlugin(string PluginId)
        {
            List<ConfiguracionPlugin> l = new List<ConfiguracionPlugin>();

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = PluginId,
                Propiedad = "plugin-maxparallel",
                Descripcion = "Número de tareas para realizar en paralelo",
                Instrucciones = "Indique el número de tareas que pueden ejecutarse de modo simultáneao",
                ValorDefault = "1"
            });

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = PluginId,
                Propiedad = "plugin-pollinterval",
                Descripcion = "Intervalo de búsqueda de tareas pendientes",
                Instrucciones = "Especifice el número de minutos que el agente debe esperar para verificar por nuevas tareas",
                ValorDefault = "10"
            });


            l.Add(new ConfiguracionPlugin()
            {
                PluginId = PluginId,
                Propiedad = "plugin-stall",
                Descripcion = "Intervalo de falla de tarea",
                Instrucciones = "Especifice el número de minutos para que la ejecución de una tarea pueda ser cosniderada como fallida",
                ValorDefault = "2"
            });


            l.Add(new ConfiguracionPlugin()
            {
                PluginId = PluginId,
                Propiedad = "plugin-topn",
                Descripcion = "Número de elementos a recuperar",
                Instrucciones = "Especifice el número de tareas a recuperar en cada intervalo de búsqueda",
                ValorDefault = "10"
            });

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = PluginId,
                Propiedad = "plugin-reintentos",
                Descripcion = "Número de reintentos al fallo",
                Instrucciones = "Especifice el número de reintentos ante una falla de procesamiento",
                ValorDefault = "10"
            });

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = PluginId,
                Propiedad = "plugin-minutosreintento",
                Descripcion = "Minutos para reintentar al fallo",
                Instrucciones = "Especifique el número de minutos que deben trasncurrir antes de un reintento",
                ValorDefault = "10"
            });

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = PluginId,
                Propiedad = "plugin-maxlongitudcola",
                Descripcion = "Límite de elementos en proceso",
                Instrucciones = "Especifique el número máximo de elementos que un agente puede tener en ejecución o para reintentar",
                ValorDefault = "50"
            });
            return l;
        }

        private List<ConfiguracionPlugin> ConfiguracionPluginCopiadorCrudo()
        {
            List<ConfiguracionPlugin> l = new List<ConfiguracionPlugin>();

            l.AddRange(ConfiguracionComumPlugin("pikacopiadefoldercaja"));

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = "pikacopiadefoldercaja",
                Propiedad = "rutas.stopfolders",
                Descripcion = "Nombre de los folders de parada",
                Instrucciones = "El proceso de busqueda se detiene cuando se encuentra algún folder con el nombre definido en esta propiedad. Especifique los nombres de los folders separados por comas por ejemplo 001,002"
            });


            l.Add(new ConfiguracionPlugin()
            {
                PluginId = "pikacopiadefoldercaja",
                Propiedad = "rutas.red",
                Descripcion = "Rutas de localización de cajas",
                Instrucciones = @"Espeficia las rutas de red en las cuáles buscará el plugin. Especifique las rutas utilizando el siguiente formato\r\n 
\tid|computadora|usuario|contraseña|ruta puede ser UNC, separe con comas cada ruta por ejemplo\r\n\r\n
\t01|LAPTOP001|admin|1234|\\compartida\disco1\,02|SERVER|sysadmin|Pa$$w0rd|\\SERVE\SDD\ARCHIVOS"
            });

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = "pikacopiadefoldercaja",
                Propiedad = "rutas.salida",
                Descripcion = "Ruta de copia",
                Instrucciones = @"Especifique una ruta única utilizando el siguiente formato\r\n 
\tid | computadora | usuario | contraseña | ruta puede ser UNC, por ejemplo\r\n\r\n
\t01 | LAPTOP001 | admin | 1234 |\\compartida\disco1\"
            });

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = "pikacopiadefoldercaja",
                Propiedad = "rutas.extensiones",
                Descripcion = "Extensiones de copia",
                Instrucciones = "Enumere separadas por comas las extensiones a copiar por ejemplo *.JPG,*.TIF"
            });

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = "pikacopiadefoldercaja",
                Propiedad = "rutas.tipoeliminar",
                Descripcion = "Eliminación de originales",
                Instrucciones = "Determina que ocurrirá con el directorio encontrado despues de la copia. Las opciones son  NoEliminar = 0, EliminarLogico = 1, EliminarFisico = 2, introduzca el número en este campo",
                ValorDefault = "1"
            });

            l.Add(new ConfiguracionPlugin()
            {
                PluginId = "pikacopiadefoldercaja",
                Propiedad = "rutas.renombradoeliminacion",
                Descripcion = "Prefijo eliminación lógica",
                Instrucciones = "Especifica el nombre a utilizar para marcar los folders como copiados si se sleccionó la opcón de eliminación lógica . Introduzca un nombre no mayor a 10 caracteres, solo soporta letras y números",
                ValorDefault = "ELIMINADA_"
            });

            return l;
        }

        private void AdicionaModulosSistema(DBModelSQL.DataModel.ARGUZCTLEntities context)
        {
            context.ModuloSistema.AddOrUpdate(p => p.IdModuloSistema,
                new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdmin, Descripcion = "Ofrece la opciones de administración del sistema", NombreModulo = "Administracion", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "*", Accion = "*", Icono = "fa fa-wrench", Indice = 50, Activo = true, VisibleMenu=true },
new ModuloSistema() { IdModuloSistema = "ADMIN-DOCUMENTOS-LOTE", Descripcion = "Permite definir la lista de documentos que integran un lote", NombreModulo = "Documentos Lote", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "DocumentoTipoLotes", Accion = "index", Icono = "fa fa-folder", Indice = 6, Activo = false, IdModuloSistemaPadre = "ADMIN" , VisibleMenu = true},
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminEmpleados, Descripcion = "Gestiona los empleados que participan en el sistema", NombreModulo = "Empleados", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "Empleados", Accion = "index", Icono = "fa fa-user", Indice = 4, Activo = true, IdModuloSistemaPadre = "ADMIN", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminTipoLotes, Descripcion = "Administra los tipos de lote y flujos de trabajo del sistema", NombreModulo = "Tipo Lotes", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "TipoLotes", Accion = "index", Icono = "fa fa-folder", Indice = 5, Activo = true, IdModuloSistemaPadre = "ADMIN", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminProyetcos, Descripcion = "Administra los proyectos de la organización", NombreModulo = "Proyectos", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "proyectos", Accion = "index", Icono = "icon-speedometer", Indice = 1, Activo = true, IdModuloSistemaPadre = "ADMIN", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminRoles, Descripcion = "Gestiona los roles para los empleados de la organización", NombreModulo = "Roles", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "roles", Accion = "index", Icono = "fa fa-group", Indice = 2, Activo = true, IdModuloSistemaPadre = "ADMIN", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = "OPERACION", Descripcion = "Administra las opciones relacionadas con la operación de los proyectos", NombreModulo = "Operacion", DeSistema = true, GeneraMenu = true, Area = "Operacion", Controlador = "*", Accion = "*", Icono = "fa fa-tasks", Indice = 0, Activo = true, VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = "OPERACION-ACTIVIDAD", Descripcion = "Muestra las actividades marcadas en ejecución para los flujos de trabajo del proyecto", NombreModulo = "Actividad actual", DeSistema = true, GeneraMenu = true, Area = "Operacion", Controlador = "Workload", Accion = "index", Icono = "fa fa-clock-o", Indice = 1, Activo = false, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = "OPERACION-Bookmarks", Descripcion = "INACTIVO", NombreModulo = "Captura bookmarks", DeSistema = true, GeneraMenu = true, Area = "Tasks", Controlador = "bookmarks", Accion = "ListaExpedientes", Icono = "fa fa-folder", Indice = 6, Activo = false, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = "OPERACION-HISTDEFECTOS", Descripcion = "Permite el acceso al segumineto de los defectos de producción del proyecto", NombreModulo = "Defectos producción", DeSistema = true, GeneraMenu = true, Area = "Operacion", Controlador = "HistorialDefectos", Accion = "index", Icono = "fa fa-bug", Indice = 10, Activo = false, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdOperacionLotes, Descripcion = "Accede a la gestíón de lotes de trabajo del proyecto", NombreModulo = "Lotes", DeSistema = true, GeneraMenu = true, Area = "Operacion", Controlador = "lotes", Accion = "index", Icono = "fa fa-inbox", Indice = 3, Activo = true, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = "OPERACION-Metadatos", Descripcion = "Administra los netadatos disponibles para las tareas del proyecto", NombreModulo = "Metadatos", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "Metadatoss", Accion = "DataUpload", Icono = "fa fa-tags", Indice = 7, Activo = false, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = "OPERACION-ORDENSERVICIO", Descripcion = "Permite el acceso a las órdenes de trabajo del sistema", NombreModulo = "Orden de Servicio", DeSistema = true, GeneraMenu = true, Area = "Operacion", Controlador = "ordenservicio", Accion = "index", Icono = "fa fa-folder", Indice = 8, Activo = false, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = "OPERACION-PROCESAMIENTO", Descripcion = "INACTIVO", NombreModulo = "Configuración Workflow", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "workflow", Accion = "index", Icono = "fa fa-folder", Indice = 3, Activo = false, IdModuloSistemaPadre = "ADMIN", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdOperacionTareas, Descripcion = "Permite visualizar y realizar la coordinación de las tareas de los empleados y flujos de trabajo", NombreModulo = "Gestión de tareas", DeSistema = true, GeneraMenu = true, Area = "Operacion", Controlador = "ControlPanel", Accion = "index", Icono = "fa fa-cogs", Indice = 0, Activo = true, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdOpracionQA, Descripcion="Permite el acceso para realizar el muestro de calidad en los lotes de trabajo de los proyectos", NombreModulo = "Control de calidad", DeSistema = true, GeneraMenu = true, Area = "Operacion", Controlador = "MuestreoQA", Accion = "Index", Icono = "fa fa-adjust", Indice = 5, Activo = true, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = "OPERCION-ORDENSERVICIO-PRE", Descripcion="INACTIVO", NombreModulo = "Cajas Orden Servicio", DeSistema = true, GeneraMenu = true, Area = "Operacion", Controlador = "ordenservicio", Accion = "precarga", Icono = "fa fa-folder", Indice = 2, Activo = false, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminInventario, Descripcion="Gestiona el invetario de la organización y su inclusión en los proyectos", NombreModulo = "Inventario", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "inventory", Accion = "Index", Icono = "fa fa-cubes", Indice = 10, Activo = true, IdModuloSistemaPadre = "ADMIN", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminHorarios, Descripcion="Administra los horarios de trabajo de la organización", NombreModulo = "Horarios", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "Horarios", Accion = "Index", Icono = "fa fa-clock-o", Indice = 20, Activo = true, IdModuloSistemaPadre = "ADMIN", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdDashboard, Descripcion="Permite visualizar reportes y gráficos de operación y producción de los proyectos", NombreModulo = "Dashboard", DeSistema = true, GeneraMenu = true, Area = "Home", Controlador = "Dashboard", Accion = "Index", Icono = "fa fa-dashboard", Indice = 0, Activo = true, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminACL, Descripcion = "Administra los permisos de acceso de los roles", NombreModulo = "Permisos", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "Admin", Accion = "Acl", Icono = "fa fa-lock", Indice = 20, Activo = true, IdModuloSistemaPadre = "ADMIN", VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminProyetcosCostos, Descripcion = "Permite la administración de los costos del proyecto", NombreModulo = "Costos del proyecto", DeSistema = true, GeneraMenu = false, Area = "-", Controlador = "-", Accion = "-", Icono = "-", Indice = 101, Activo = true, IdModuloSistemaPadre = ListaModulos.IdAdminProyetcos, VisibleMenu = false },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminProyetcosCostosDash, Descripcion = "Permite la visualización del resumen de costos del proyecto", NombreModulo = "Resumen de costos del proyecto", DeSistema = true, GeneraMenu = false, Area = "-", Controlador = "-", Accion = "-", Icono = "-", Indice = 102, Activo = true, IdModuloSistemaPadre = ListaModulos.IdAdminProyetcos, VisibleMenu = false },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminProyetcosEmpleados, Descripcion = "Permite la gestión de empleados del proyecto", NombreModulo = "Empelados del proyecto", DeSistema = true, GeneraMenu = false, Area = "-", Controlador = "-", Accion = "-", Icono = "-", Indice = 103, Activo = true, IdModuloSistemaPadre = ListaModulos.IdAdminProyetcos, VisibleMenu = false },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminProyetcosInventario, Descripcion = "Permite la gestión del inventario del proyecto", NombreModulo = "Inventario del proyecto", DeSistema = true, GeneraMenu = false, Area = "-", Controlador = "-", Accion = "-", Icono = "-", Indice = 104, Activo = true, IdModuloSistemaPadre = ListaModulos.IdAdminProyetcos, VisibleMenu = false },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminProyetcosNomina, Descripcion = "Permite la gestión de los costos de nómina del proyecto", NombreModulo = "Costos de nómina del proyecto", DeSistema = true, GeneraMenu = false, Area = "-", Controlador = "-", Accion = "-", Icono = "-", Indice = 105, Activo = true, IdModuloSistemaPadre = ListaModulos.IdAdminProyetcos, VisibleMenu = false },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminProyetcosProduccion, Descripcion = "Permite la configuración de producción del proyecto", NombreModulo = "Producción del proyecto", DeSistema = true, GeneraMenu = false, Area = "-", Controlador = "-", Accion = "-", Icono = "-", Indice = 106, Activo = true, IdModuloSistemaPadre = ListaModulos.IdAdminProyetcos, VisibleMenu = false },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminProyetcosSitiosHorarios, Descripcion = "Permite la gestión de sitios y horarios del proyecto", NombreModulo = "Sitios y horarios del proyecto", DeSistema = true, GeneraMenu = false, Area = "-", Controlador = "-", Accion = "-", Icono = "-", Indice = 107, Activo = true, IdModuloSistemaPadre = ListaModulos.IdAdminProyetcos, VisibleMenu = false },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdAdminSysConfig, Descripcion = "Gestiona las opciones de configuración del proyecto", NombreModulo = "Configuración sistema", DeSistema = true, GeneraMenu = true, Area = "Sys", Controlador = "SysConfig", Accion = "Index", Icono = "fa fa-wrench", Indice = 108, Activo = true, IdModuloSistemaPadre = ListaModulos.IdAdmin, VisibleMenu = true },
new ModuloSistema() { IdModuloSistema = ListaModulos.IdOperacionAsistencia, Descripcion = "Gestiona el registro de asistencia de los empleados", NombreModulo = "Asistencia", DeSistema = true, GeneraMenu = true, Area = "Proyectos", Controlador = "asistencia", Accion = "Index", Icono = "fa fa-calendar", Indice = 108, Activo = true, IdModuloSistemaPadre = "OPERACION", VisibleMenu = true }
                );
        }

        private void AdicionaTiposKPIs(DBModelSQL.DataModel.ARGUZCTLEntities context)
        {
            context.KPITypes.AddOrUpdate(k => k.Id,
               new IndicatorType()
               {
                   Id = "costos",
                   Name = "Costos"
               },
               new IndicatorType()
               {
                   Id = "op",
                   Name = "Operación"
               },
               new IndicatorType()
               {
                   Id = "inven",
                   Name = "Inventario"
               }
                );

        }

        private void AdicionaChartType(DBModelSQL.DataModel.ARGUZCTLEntities context) {
            context.ChartTypes.AddOrUpdate(x => x.Id, 
                new ChartType() { Id = ChartType.BARS_STACKED, Name = "Barras sobrepuestas" },
                new ChartType() { Id = ChartType.BARS_CATEGORIES, Name = "Barras agrupadas" },
                new ChartType() { Id = ChartType.LINES, Name = "Líneas" },
                new ChartType() { Id = ChartType.KNOBS, Name = "Cirulares" },
                new ChartType() { Id = ChartType.LABELS, Name = "Etiquetas" },
                new ChartType() { Id = ChartType.PIE, Name = "Pay" },
                new ChartType() { Id = ChartType.TABLE, Name = "Tabla" },
                new ChartType() { Id = ChartType.PIVOT, Name = "Tabla Pivote" },
                new ChartType() { Id = ChartType.DOUGHNUT, Name = "Dona" }
                );
        }


        private void AdicionaIndicatorParametes(DBModelSQL.DataModel.ARGUZCTLEntities context)
        {
            context.IndicatorParams.AddOrUpdate(k => new { k.IndicatorId, k.ParamName}, 
                new IndicatorParam() { IndicatorId = "actividadempleadoperiodo", ParamName = "IdProyecto", DefaultValue ="-" },
                new IndicatorParam() { IndicatorId = "actividadempleadoperiodo", ParamName = "FechaInicio", DefaultValue = " DATEADD(day,-365, GETDATE()) " },
                new IndicatorParam() { IndicatorId = "actividadempleadoperiodo", ParamName = "FechaFin", DefaultValue = "GETDATE()" }
                );
        }


        private void AdicionaIndicatorColumns(DBModelSQL.DataModel.ARGUZCTLEntities context)
        {
            context.IndicatorColumnDefs.AddOrUpdate(k => new { k.IndicatorId, k.ColumnName },
                 new IndicatorColumnDef() { ColumnName = "Fecha", Format = "d/m/Y", IndicatorId = "resumenactividad", IsDate = true, IsVisible = true, IsSearchable = true, IsDefaultSort =true , SortDirection="desc" },
                 new IndicatorColumnDef() { ColumnName = "Id", IndicatorId = "resumenactividad", IsKey = true, IsVisible = false }
              );

            context.IndicatorColumnDefs.AddOrUpdate(k => new { k.IndicatorId, k.ColumnName },
                new IndicatorColumnDef() { ColumnName = "Empleado", IndicatorId = "actividadempleadoperiodo", IsXDimension = true, DimensionIndex = 1, IsVisible=true, IsSearchable=true },
                new IndicatorColumnDef() { ColumnName = "Fecha", IndicatorId = "actividadempleadoperiodo", IsXDimension = true, DimensionIndex = 2, IsDate = true, Format = "d/m/Y", IsVisible = true, IsSearchable = true , SortType = "date" },
                new IndicatorColumnDef() { ColumnName = "Actividades", IndicatorId = "actividadempleadoperiodo", IsAggregate = true, AggregateOp = "sum", AggregateIndex = 1, IsVisible = true, IsSearchable = false }
             );
        }


        private List<Indicator> GetIndicadoresInventario() {
            return new List<Indicator>()
            {
                new Indicator()
                 {
                     Id = "resumeninventariocajas",
                     Name = "Resumen del inventario de cajas del proyecto",
                     Description = "Muestra el número de cajas cotenidas en el proyecto actual",
                     Area = "",
                     Controller = "",
                     Method = "",
                     IndicatorTypeId = "inven",
                     JSONDataURl = "kpi/Inventario/resumeninventariocajas",
                     RequireJSONData = true,
                     UILibrary = "floatjs",
                       RequireUIConfig = true,
                     UIConfigURL = "kpi/Inventario/resumeninventariocajasconfig",
                     ViewURL = "",
                     ChartTypeId = ChartType.DOUGHNUT
                 },
                 new Indicator()
                 {
                     Id = "resumeninventarioexpedientes",
                     Name = "Resumen del inventario de expedientes del proyecto",
                     Description = "Muestra el número de expedientes cotenidos en el proyecto actual",
                     Area = "",
                     Controller = "",
                     Method = "",
                     IndicatorTypeId = "inven",
                     JSONDataURl = "kpi/Inventario/resumeninventarioexpedientes",
                     RequireJSONData = true,
                     UILibrary = "floatjs",
                     RequireUIConfig = true,
                     UIConfigURL = "kpi/Inventario/resumeninventarioexpedientesconfig",
                     ViewURL = "",
                     ChartTypeId = ChartType.DOUGHNUT
                 }
            };

        }

        private void AdicionaKPIs(DBModelSQL.DataModel.ARGUZCTLEntities context)
        {

            List<Indicator> li = new List<Indicator>()
            {
                 new Indicator()
                {
                    Id = "actividadempleadoperiodo",
                    Name = "Actividad de empleados por periodo",
                    Description = "Muestra la cantidad de actividades de los empleados en un periodo",
                    Area = "",
                    Controller = "",
                    Method = "",
                    IndicatorTypeId = "op",
                    JSONDataURl = "",
                    RequireJSONData = true,
                    UILibrary = "jqgrid",
                    RequireUIConfig = true,
                    UIConfigURL = "",
                    ViewURL = "",
                    ChartTypeId = ChartType.PIVOT,
                    SQLQuery = @"select ep.Nombre + ' ' + ep.Apellidos as Empleado, p.Etapa, 
                        convert(varchar(10), FechaFinalizacion, 103) as Fecha, count(FechaFinalizacion) as Actividades
                        from HistorialProceso hp
                        inner join Empleado ep on hp.IdEmpleado = ep.IdEmpleado
                        inner join EtapaProceso p on hp.IdEtapaProceso = p.IdEtapaProceso
                        where hp.FechaFinalizacion is not null and hp.IdProyecto='{IdProyecto}'
                        and hp.FechaFinalizacion between {FechaInicio} and {FechaFin}
                        group by ep.Nombre + ' ' + ep.Apellidos , convert(varchar(10), FechaFinalizacion, 103) , p.Etapa
                        "

                },
                 new Indicator()
                 {
                     Id = "resumenactividad",
                     Name = "Resumen de actividad",
                     Description = "Muestra el resumen del actvidades unitarias del proyecto en forma de tabla",
                     Area = "",
                     Controller = "",
                     Method = "",
                     IndicatorTypeId = "op",
                     JSONDataURl = "",
                     RequireJSONData = true,
                     UILibrary = "jqgrid",
                     RequireUIConfig = true,
                     UIConfigURL = "",
                     ViewURL = "",
                     ChartTypeId = ChartType.TABLE,
                     SQLQuery = @"
                            select hp.IdHistorialProceso as Id, cast( hp.FechaInicio as  datetime) as Fecha, e.Nombre + ' ' + e.Apellidos as Empleado, Ep.Etapa, count(hp.IdEtapaProceso) as Total, c.CodigoInterno as Caja
                            from HistorialProceso hp  
                            inner join Empleado e on hp.IdEmpleado = e.IdEmpleado
                            inner join EtapaProceso ep on hp.IdEtapaProceso=ep.IdEtapaProceso
                            inner join Caja c on hp.IdObjetoAsociado = c.IdCaja 
							where hp.IdProyecto='{IdProyecto}'
                            group by hp.IdHistorialProceso, cast( hp.FechaInicio as  datetime), e.Nombre + ' ' + e.Apellidos, Etapa, c.CodigoInterno 
                            "

                 },
                 new Indicator()
                 {
                     Id = "operacionesunitarias",
                     Name = "Operaciones unitarias",
                     Description = "Muestra el número de operaciones unitarias en un intervalo de fecha",
                     Area = "",
                     Controller = "",
                     Method = "",
                     IndicatorTypeId = "op",
                     JSONDataURl = "kpi/operacion/OperacionesUnitarias",
                     RequireJSONData = true,
                     UILibrary = "floatjs",
                     RequireUIConfig = true,
                     UIConfigURL = "kpi/operacion/OperacionesUnitariasConfig",
                     ViewURL = "",
                     ChartTypeId = ChartType.LINES
                 },
                new Indicator()
                {
                    Id = "costopry",
                    Name = "Costos del proyecto",
                    Description = "Muestra los costos del proyectos agrupados por moneda en indicadores de tipo texto",
                    Area = "kpi",
                    Controller = "Cost",
                    Method = "KPICurrencyResume",
                    IndicatorTypeId = "costos",
                    ViewURL = "~/Areas/kpi/Views/cost/KPICurrencyResume.cshtml",
                    JSONDataURl= "kpi/Cost/KPICurrencyResume",
                    ChartTypeId = ChartType.LABELS,
                    RequireJSONData = true

                },
                new Indicator()
                {
                    Id = "metaavance",
                    Name = "Avances por meta",
                    Description = "Muestra el avance por meta de producción del proyecto",
                    Area = "kpi",
                    Controller = "metas",
                    Method = "TargetTracking",
                    IndicatorTypeId = "op",
                    UILibrary="knob",
                    ViewURL = "~/Areas/kpi/Views/metas/TargetTracking.cshtml",
                    ChartTypeId = ChartType.KNOBS,
                    JSONDataURl = "kpi/metas/TargetTrackingGlobalData",
                    RequireJSONData = true
                },
                 new Indicator()
                 {
                     Id = "metaavanceetapa",
                     Name = "Avances por etapa",
                     Description = "Muestra el avance por etapa del proceso",
                     Area = "kpi",
                     Controller = "metas",
                     Method = "TargetTrackingStepGlobal",
                     IndicatorTypeId = "op",
                     JSONDataURl = "kpi/metas/TargetTrackingStepGlobalData",
                     RequireJSONData = true,
                     UILibrary = "floatjs", RequireUIConfig = true ,
                     UIConfigURL = "kpi/metas/TargetTrackingStepGlobalConfig",
                     ViewURL = "~/Areas/kpi/Views/metas/TargetStepTracking.cshtml",
                     ChartTypeId = ChartType.BARS_STACKED
                 }
            };

            li.AddRange(GetIndicadoresInventario());

            foreach (var item in li) {
                context.KPIs.AddOrUpdate(k => k.Id, item);
            }
            

        }

        private void AdicionaConversionMoneda(DBModelSQL.DataModel.ARGUZCTLEntities context) {

            if (context.ConversionesMoneda.Where(x => x.Destino == "MXP" && x.Origen == "USD").SingleOrDefault() == null) {
                context.ConversionesMoneda.Add(new DataModel.Costos.ConversionMoneda()
                {
                    Origen = "USD",
                    Destino = "MXP",
                    Unitario = 20
                });
            }
        }


        private void AdicionaPropiedadesSistema(DBModelSQL.DataModel.ARGUZCTLEntities context)
        {
            List<ConfiguracionSistema> l = new List<ConfiguracionSistema>();

            l.Add(new ConfiguracionSistema()
            {
                Clave = ConstantesConfiguracion.BARCODEFONTSIZE,
                Descripcion = "Tamaño de la tipografía utilizada al generar el código de barras del empleado",
                Etiqueta = "Tamaño tipografía código de barras",
                Valor = "40"
            });

            l.Add(new ConfiguracionSistema()
            {
                Clave = ConstantesConfiguracion.BASEPAGESIZE,
                Descripcion = "Número de registros a devolver por default en una tabla",
                Etiqueta = "Tamaño página de tabla",
                Valor = "25"
            });

            l.Add(new ConfiguracionSistema()
            {
                Clave = ConstantesConfiguracion.PAGESIZE,
                Descripcion = "Número de registros totales a devolver en una consulta",
                Etiqueta = "Tamaño total página",
                Valor = "1000"
            });

            //l.Add(new ConfiguracionSistema()
            //{
            //    Clave = ConstantesConfiguracion.MOSTRARELEMENTOPROCESO,
            //    Descripcion = "El valor 1 muestra el nombre del elemento a procesar en las tareas de selección manual y los oculta en caso contrario",
            //    Etiqueta = "Mostrar nombre de elemento en procesos",
            //    Valor = "1"
            //});

            //l.Add(new ConfiguracionSistema()
            //{
            //    Clave = ConstantesConfiguracion.MOSTRAREMPLEADOPROCESO,
            //    Descripcion = "El valor 1 muestra el nombre del empleado en los procesos de selección manual y los oculta en caso contrario",
            //    Etiqueta = "Mostrar nombre de empleado en procesos",
            //    Valor = "1"
            //});

            //l.Add(new ConfiguracionSistema()
            //{
            //    Clave = ConstantesConfiguracion.REVISION_PERSONALIZADA,
            //    Descripcion = "Query de base de datos para la revisión personalizada",
            //    Etiqueta = "Query revisón personalizada",
            //    Valor = "          select distinct top 15 * from (           select   distinct c.IdCaja, c.CodigoExterno, ea.IdEtapaProceso from Caja c           inner join Lote l on c.IdLote = l.IdLote            inner join EstadoActualObjeto ea on c.IdCaja = ea.IdObjetoAsociado           where c.IdLote &gt;= 150            and ea.IdEtapaProceso in ('DIGITALIZACION_CAJA_ACUERDO06','ARMADO_ACUERDO06' )            ) as data            left join EstadoActualObjeto eao on data.IdCaja =eao.IdObjetoAsociado and eao.IdEtapaProceso ='QA_DIGITALIZADO_ACUERDO06'            where eao.IdEtapaProceso is null            order by data.IdCaja asc          "
            //});

            l.Add(new ConfiguracionSistema()
            {
                Clave = ConstantesConfiguracion.TIEMPOSALIDA,
                Descripcion = "Especifica el límite para el tiempo de salida del empleado en el checador",
                Etiqueta = "Tiempo de salida checador",
                Valor = "10"
            });

            l.Add(new ConfiguracionSistema()
            {
                Clave = ConstantesConfiguracion.TOLERANCIA,
                Descripcion = "Especifica la toleranci en minutos para el ingreso del empleado en el checador",
                Etiqueta = "Tolerancia entrada checador",
                Valor = "10"
            });

            l.Add(new ConfiguracionSistema()
            {
                Clave = ConstantesConfiguracion.EMPLEADOAGENTE,
                Descripcion = "Especifica la cuenta a utilizar para lode proceso de agente",
                Etiqueta = "Cuenta del agente de sistema",
                Valor = "admin"
            });

            l.Add(new ConfiguracionSistema()
            {
                Clave = ConstantesConfiguracion.DEBUGSERVICE,
                Descripcion = "Cuando tiene el valor 1 almacena la bitácora de depuración del sistema en la ruta especificada",
                Etiqueta = "Habilitar bitácora de depuración",
                Valor = "1"
            });

            l.Add(new ConfiguracionSistema()
            {
                Clave = ConstantesConfiguracion.DEBUGLOG,
                Descripcion = "Establece la ruta completa del archivo de la bitácora de depuración, * indica el directorio de la aplicación",
                Etiqueta = "Ruta de bitácora",
                Valor = "*"
            });

            foreach (var item in l)
            {
                context.ConfiguracionSistema.AddOrUpdate(k => k.Clave, item);
            }

        }


        protected override void Seed(DBModelSQL.DataModel.ARGUZCTLEntities context)
        {
            AdicionaPropiedadesSistema(context);

            AdicionaConversionMoneda(context);

            AdicionaModulosSistema(context);

            AdicionaChartType(context);

            AdicionaTiposKPIs(context);

            AdicionaKPIs(context);
            ////Debe ir despues de AdicionaKPIs
            AdicionaIndicatorColumns(context);
            AdicionaIndicatorParametes(context);


            context.Monedas.AddOrUpdate(p => p.Id,
                new DataModel.Costos.Moneda() { Id = "MXP", Nombre = "Pesos mexicanos" },
                new DataModel.Costos.Moneda() { Id = "USD", Nombre = "American dollars" }
                );

            context.PeriodosPago.AddOrUpdate(p => p.Id,
                new DataModel.Costos.PeriodoPago() { Id = "P0", Nombre = "Sin periodo" },
                new DataModel.Costos.PeriodoPago() { Id = "P7", Nombre = "Semanal" },
                new DataModel.Costos.PeriodoPago() { Id = "P15", Nombre = "Quincenal" },
                new DataModel.Costos.PeriodoPago() { Id = "P30", Nombre = "Mensual" },
                new DataModel.Costos.PeriodoPago() { Id = "P365", Nombre = "Anual" }
                );


            context.WFPlugins.AddOrUpdate(p => p.Id,
                new Plugin() { Id = "pikaaignacionmanual", Name = "Asignación manual", Description = "Permite la asignación manual de una tarea", Version = 1, ActorType = TipoActorEtapaProceso.usuario, DeveloperId = "pika", PublishingDate = DateTime.Now, Status = PluginStatus.Productive, Target = OSTarget.Web | OSTarget.Windows | OSTarget.XAndroid | OSTarget.XIOs | OSTarget.XUWP },
                new Plugin() { Id = "pikaprintexplabesepson", Name = "Impresión BROTHER QL de etiquetas de expediente", Description = "Imprime las eqtiquetas de los expedientes en una impresora EPSON", Version = 1, ActorType = TipoActorEtapaProceso.usuario, DeveloperId = "pika", PublishingDate = DateTime.Now, Status = PluginStatus.Productive, Target = OSTarget.Windows },
                new Plugin() { Id = "pikacapturaexpedientes", Name = "Captura información de contenido de la caja", Description = "Realiza la captura de la información relacionada con el contenido de una caja", Version = 1, ActorType = TipoActorEtapaProceso.usuario, DeveloperId = "pika", PublishingDate = DateTime.Now, Status = PluginStatus.Productive, Target = OSTarget.Web | OSTarget.Windows | OSTarget.XAndroid | OSTarget.XIOs | OSTarget.XUWP },
                new Plugin() { Id = "pikacopiadefoldercaja", Name = "Localización y copia de folder de caja", Description = "Localiza el folder en la rutas compartidas y realiza la copia de su contenido en el folder destino", Version = 1, ActorType = TipoActorEtapaProceso.sistema, DeveloperId = "pika", PublishingDate = DateTime.Now, Status = PluginStatus.Productive, Target = OSTarget.Windows },
                new Plugin() { Id = "pikacajalaserfiche", Name = "Importacion a laserfiche", Description = "Realiza la importación a laserfiche de los expedientes de la caja", Version = 1, ActorType = TipoActorEtapaProceso.sistema, DeveloperId = "pika", PublishingDate = DateTime.Now, Status = PluginStatus.Productive, Target = OSTarget.Windows },
                new Plugin() { Id = "pikacapturadatosexpedientes", Name = "Captura de datos de expedientes", Description = "Utilizando el software de control de calida se realiza la captura de datos de cada expediente deuna caja", Version = 1, ActorType = TipoActorEtapaProceso.usuario, DeveloperId = "pika", PublishingDate = DateTime.Now, Status = PluginStatus.Productive, Target = OSTarget.Windows }
                );

            List<ConfiguracionPlugin> l = ConfiguracionPluginCopiadorCrudo();
            context.ConfiguracionesPlugin.AddOrUpdate(p => new { p.PluginId, p.Propiedad }, l.ToArray());

            context.TiposObjetoSistema.AddOrUpdate(p => p.Id,
                new TipoObjetoSistema() { Id = 1, Nombre = "Lote" },
                new TipoObjetoSistema() { Id = 2, Nombre = "Caja" },
                new TipoObjetoSistema() { Id = 3, Nombre = "Expediente" },
                new TipoObjetoSistema() { Id = 4, Nombre = "Documento" }
             );

            context.TiposProcesoEtapa.AddOrUpdate(p => p.Id,
                new TipoProcesoEtapa() { Id = "EV_INICIAL", Nombre = "Evento de inicio" },
                new TipoProcesoEtapa() { Id = "EV_FIN", Nombre = "Evento finalización" },
                new TipoProcesoEtapa() { Id = "EV_INTERMEDIO", Nombre = "Evento finalización" },
                new TipoProcesoEtapa() { Id = "ACTIVIDAD", Nombre = "Actividad" },
                new TipoProcesoEtapa() { Id = "SUBPROCESO", Nombre = "Subproceso" },
                new TipoProcesoEtapa() { Id = "GATEW_EXCLUYENTE", Nombre = "Pasarela exclusiva" },
                new TipoProcesoEtapa() { Id = "GATEW_INCLUYENTE", Nombre = "Pasarela unclusiva" },
                new TipoProcesoEtapa() { Id = "GATEW_PARALELO", Nombre = "Pasarela paralela" }
             );

        }
    }
}
