CREATE TABLE [dbo].[MuestreoEtapa] (
    [MuestreoEtapaID]          [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdEtapaProceso]           VARCHAR (50)        NOT NULL,
    [Porcentaje]               DECIMAL (18)        NOT NULL,
    [TipoMuestreo]             VARCHAR (40)        NOT NULL,
    [ProcentajeLimiteDefectos] DECIMAL (18)        NOT NULL,
    [IdEtapaProcesoAprobado]   VARCHAR (50)        NULL,
    [IdEtapaProcesoDeclinado]  VARCHAR (50)        NULL,
    CONSTRAINT [PK_MuestreoEtapa] PRIMARY KEY CLUSTERED ([MuestreoEtapaID] ASC),
    CONSTRAINT [EtapaProceso_EtapaAprobado] FOREIGN KEY ([IdEtapaProcesoAprobado]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [EtapaProceso_EtapaDeclinado] FOREIGN KEY ([IdEtapaProcesoDeclinado]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [EtapaProceso_EtapaPadre] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso])
);


GO
CREATE NONCLUSTERED INDEX [IDX_MuestreoEtapa_Etapa]
    ON [dbo].[MuestreoEtapa]([MuestreoEtapaID] ASC);

