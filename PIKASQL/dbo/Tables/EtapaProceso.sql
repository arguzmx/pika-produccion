CREATE TABLE [dbo].[EtapaProceso] (
    [IdEtapaProceso]               [dbo].[tGUID]       NOT NULL,
    [IdEtapaProcesoPadre]          VARCHAR (50)        NULL,
    [Etapa]                        [dbo].[tTextoCorto] NOT NULL,
    [Descripcion]                  [dbo].[tTextoLargo] NOT NULL,
    [Indice]                       INT                 NOT NULL,
    [Estado]                       [dbo].[tEnum]       NOT NULL,
    [TipoObjetoAplicable]          [dbo].[tEnum]       NOT NULL,
    [RequiereRuta]                 BIT                 NOT NULL,
    [RequiereValidacionSupervidor] BIT                 NOT NULL,
    [TipoSeleccion]                [dbo].[tEnum]       DEFAULT ((0)) NOT NULL,
    [TipoEjecucion]                [dbo].[tEnum]       DEFAULT ((0)) NOT NULL,
    [EtiquetaReporteo]             VARCHAR (250)       DEFAULT ('') NOT NULL,
    [Paralela]                     BIT                 DEFAULT ((0)) NOT NULL,
    [VotoComplecion]               BIT                 DEFAULT ((0)) NOT NULL,
    [RamaComplecion]               BIT                 DEFAULT ((0)) NOT NULL,
    [TipoEtapa]                    [dbo].[tEnum]       DEFAULT ((0)) NOT NULL,
    [IdTipoLote]                   VARCHAR (50)        DEFAULT ('7787eebc-4069-4719-a709-b26b2df7c990') NOT NULL,
    CONSTRAINT [PK_EtapaProceso] PRIMARY KEY CLUSTERED ([IdEtapaProceso] ASC),
    CONSTRAINT [EtapaProceso_EtapaProceso] FOREIGN KEY ([IdEtapaProcesoPadre]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [TipoLote_EtapaProceso] FOREIGN KEY ([IdTipoLote]) REFERENCES [dbo].[TipoLote] ([IdTipoLote])
);

