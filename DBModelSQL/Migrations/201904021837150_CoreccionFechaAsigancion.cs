namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CoreccionFechaAsigancion : DbMigration
    {
        // - - - - - -  - - - - - -  - - - - - -  - - - - - -  - - - - - -  - - - - - -  - - - - - - 
        //Esta corrección se tiene que hacer directamente en la vista [VistaEstadoActualCaja]

/*        ALTER view[dbo].[VistaEstadoActualCaja] as
select
c.Idcaja, c.CodigoInterno, c.IdLote,
e.IdEtapaProceso, e.EstadoProceso, p.Etapa,
c.ConteoExpedientes, e.IdEmpleado , o.Nombre + ' ' + o.Apellidos as NombreEmpleado, e.FechaAsignacionEstado as FechaAsignacion
  from Lote l
inner join  Caja c on l.IdLote = c.IdLote
inner join EstadoActualObjeto e on c.IdCaja = e.IdObjetoAsociado
inner join EtapaProceso p on e.IdEtapaProceso = p.IdEtapaProceso
left join Empleado o on e.IdEmpleado = o.IdEmpleado
where e.TipoObjetoAplicable = 0


GO
*/

        // - - - - - -  - - - - - -  - - - - - -  - - - - - -  - - - - - -  - - - - - -  - - - - - - 

        public override void Up()
        {

           // AddColumn("dbo.VistaEstadoActualCaja", "FechaAsignacion", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            //DropColumn("dbo.VistaEstadoActualCaja", "FechaAsignacion");
        }
    }
}
