IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Sedes] (
    [IdSede] int NOT NULL IDENTITY,
    [Nombre] varchar(100) NULL,
    [Ciudad] varchar(100) NULL,
    [Tipo] varchar(50) NULL,
    [CapacidadTotal] int NULL,
    [Descripcion] varchar(max) NULL,
    CONSTRAINT [PK__Sedes__A7780DFFEA4E0CE8] PRIMARY KEY ([IdSede])
);

CREATE TABLE [Temporadas] (
    [IdTemporada] int NOT NULL IDENTITY,
    [Nombre] varchar(50) NULL,
    [FechaInicio] date NULL,
    [FechaFin] date NULL,
    CONSTRAINT [PK__Temporad__80F418210F4C9404] PRIMARY KEY ([IdTemporada])
);

CREATE TABLE [Alojamientos] (
    [IdAlojamiento] int NOT NULL IDENTITY,
    [IdSede] int NULL,
    [Nombre] varchar(100) NULL,
    [Tipo] varchar(50) NULL,
    [CapacidadMaxima] int NULL,
    [CantidadHabitaciones] int NULL,
    [TieneBano] bit NULL,
    [TieneCocina] bit NULL,
    [TieneTV] bit NULL,
    [TieneNevera] bit NULL,
    [Descripcion] varchar(max) NULL,
    CONSTRAINT [PK__Alojamie__EF77F57299991525] PRIMARY KEY ([IdAlojamiento]),
    CONSTRAINT [FK__Alojamien__IdSed__4BAC3F29] FOREIGN KEY ([IdSede]) REFERENCES [Sedes] ([IdSede])
);

CREATE TABLE [Disponibilidad] (
    [IdDisponibilidad] int NOT NULL IDENTITY,
    [IdAlojamiento] int NULL,
    [Fecha] date NULL,
    [Disponible] bit NULL,
    CONSTRAINT [PK__Disponib__AE82DB17DCE056CA] PRIMARY KEY ([IdDisponibilidad]),
    CONSTRAINT [FK__Disponibi__IdAlo__628FA481] FOREIGN KEY ([IdAlojamiento]) REFERENCES [Alojamientos] ([IdAlojamiento])
);

CREATE TABLE [Habitaciones] (
    [IdHabitacion] int NOT NULL IDENTITY,
    [IdAlojamiento] int NULL,
    [Nombre] varchar(100) NULL,
    [CantidadCamasSencillas] int NULL,
    [CantidadCamasDobles] int NULL,
    [CantidadCamarotes] int NULL,
    [CantidadSofaCama] int NULL,
    CONSTRAINT [PK__Habitaci__8BBBF90163A976F7] PRIMARY KEY ([IdHabitacion]),
    CONSTRAINT [FK__Habitacio__IdAlo__4E88ABD4] FOREIGN KEY ([IdAlojamiento]) REFERENCES [Alojamientos] ([IdAlojamiento])
);

CREATE TABLE [Reservas] (
    [IdReserva] int NOT NULL IDENTITY,
    [IdSede] int NULL,
    [IdAlojamiento] int NULL,
    [FechaInicio] date NULL,
    [FechaFin] date NULL,
    [CantidadPersonas] int NULL,
    [CantidadHabitaciones] int NULL,
    [ValorTotal] decimal(18,2) NULL,
    [Estado] varchar(50) NULL,
    [FechaReserva] datetime NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__Reservas__0E49C69D79036756] PRIMARY KEY ([IdReserva]),
    CONSTRAINT [FK__Reservas__IdAloj__59FA5E80] FOREIGN KEY ([IdAlojamiento]) REFERENCES [Alojamientos] ([IdAlojamiento]),
    CONSTRAINT [FK__Reservas__IdSede__59063A47] FOREIGN KEY ([IdSede]) REFERENCES [Sedes] ([IdSede])
);

CREATE TABLE [Tarifas] (
    [IdTarifa] int NOT NULL IDENTITY,
    [IdSede] int NULL,
    [IdAlojamiento] int NULL,
    [IdTemporada] int NULL,
    [TipoTarifa] varchar(50) NULL,
    [PersonasMin] int NULL,
    [PersonasMax] int NULL,
    [Valor] decimal(18,2) NULL,
    CONSTRAINT [PK__Tarifas__78F1A91D68443459] PRIMARY KEY ([IdTarifa]),
    CONSTRAINT [FK__Tarifas__IdAloja__5441852A] FOREIGN KEY ([IdAlojamiento]) REFERENCES [Alojamientos] ([IdAlojamiento]),
    CONSTRAINT [FK__Tarifas__IdSede__534D60F1] FOREIGN KEY ([IdSede]) REFERENCES [Sedes] ([IdSede]),
    CONSTRAINT [FK__Tarifas__IdTempo__5535A963] FOREIGN KEY ([IdTemporada]) REFERENCES [Temporadas] ([IdTemporada])
);

CREATE TABLE [DetalleReserva] (
    [IdDetalleReserva] int NOT NULL IDENTITY,
    [IdReserva] int NULL,
    [Concepto] varchar(100) NULL,
    [Cantidad] int NULL,
    [ValorUnitario] decimal(18,2) NULL,
    [Subtotal] decimal(18,2) NULL,
    CONSTRAINT [PK__DetalleR__388ACBC72B008DA1] PRIMARY KEY ([IdDetalleReserva]),
    CONSTRAINT [FK__DetalleRe__IdRes__5CD6CB2B] FOREIGN KEY ([IdReserva]) REFERENCES [Reservas] ([IdReserva])
);

CREATE TABLE [Pagos] (
    [IdPago] int NOT NULL IDENTITY,
    [IdReserva] int NULL,
    [ValorPagado] decimal(18,2) NULL,
    [MetodoPago] varchar(50) NULL,
    [FechaPago] datetime NULL,
    [EstadoPago] varchar(50) NULL,
    [ReferenciaPago] varchar(200) NULL,
    CONSTRAINT [PK__Pagos__FC851A3A16655B07] PRIMARY KEY ([IdPago]),
    CONSTRAINT [FK__Pagos__IdReserva__5FB337D6] FOREIGN KEY ([IdReserva]) REFERENCES [Reservas] ([IdReserva])
);

CREATE INDEX [IX_Alojamientos_IdSede] ON [Alojamientos] ([IdSede]);

CREATE INDEX [IX_DetalleReserva_IdReserva] ON [DetalleReserva] ([IdReserva]);

CREATE INDEX [IX_Disponibilidad_IdAlojamiento] ON [Disponibilidad] ([IdAlojamiento]);

CREATE INDEX [IX_Habitaciones_IdAlojamiento] ON [Habitaciones] ([IdAlojamiento]);

CREATE INDEX [IX_Pagos_IdReserva] ON [Pagos] ([IdReserva]);

CREATE INDEX [IX_Reservas_IdAlojamiento] ON [Reservas] ([IdAlojamiento]);

CREATE INDEX [IX_Reservas_IdSede] ON [Reservas] ([IdSede]);

CREATE INDEX [IX_Tarifas_IdAlojamiento] ON [Tarifas] ([IdAlojamiento]);

CREATE INDEX [IX_Tarifas_IdSede] ON [Tarifas] ([IdSede]);

CREATE INDEX [IX_Tarifas_IdTemporada] ON [Tarifas] ([IdTemporada]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260519160838_Inicial', N'9.0.16');

COMMIT;
GO

