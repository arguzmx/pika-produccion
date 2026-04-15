CREATE TABLE [dbo].[DecisionEtapa] (
    [DecisionEtapaId]    [dbo].[tIdNumerico] IDENTITY (1, 1) NOT NULL,
    [IdEtapaProceso]     VARCHAR (50)        NOT NULL,
    [Texto]              [dbo].[tTextoLargo] NOT NULL,
    [TipoDecision]       [dbo].[tEnum]       NOT NULL,
    [IdEtapaProcesoLink] VARCHAR (50)        NOT NULL,
    CONSTRAINT [PK_DecisionEtapa] PRIMARY KEY CLUSTERED ([DecisionEtapaId] ASC),
    CONSTRAINT [EtapaProceso_Link] FOREIGN KEY ([IdEtapaProcesoLink]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso]),
    CONSTRAINT [EtapaProceso_Padre] FOREIGN KEY ([IdEtapaProceso]) REFERENCES [dbo].[EtapaProceso] ([IdEtapaProceso])
);

