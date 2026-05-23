using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaReservas.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "AspNetRoles",
            //    columns: table => new
            //    {
            //        Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
            //        NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
            //        ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "AspNetUsers",
            //    columns: table => new
            //    {
            //        Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            //        Apellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            //        UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
            //        NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
            //        Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
            //        NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
            //        EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
            //        PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
            //        TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
            //        LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
            //        LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
            //        AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            //    });

            migrationBuilder.CreateTable(
                name: "FechasEspeciales",
                columns: table => new
                {
                    IdFechaEspecial = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    TipoFechaEspecial = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FechasEspeciales", x => x.IdFechaEspecial);
                });

            migrationBuilder.CreateTable(
                name: "Temporadas",
                columns: table => new
                {
                    IdTemporada = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "date", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "date", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Temporadas", x => x.IdTemporada);
                });

            migrationBuilder.CreateTable(
                name: "TiposAlojamiento",
                columns: table => new
                {
                    IdTipoAlojamiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreTipoAlojamiento = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposAlojamiento", x => x.IdTipoAlojamiento);
                });

            migrationBuilder.CreateTable(
                name: "TiposSede",
                columns: table => new
                {
                    IdTipoSede = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreTipoSede = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSede", x => x.IdTipoSede);
                });

            //migrationBuilder.CreateTable(
            //    name: "AspNetRoleClaims",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
            //            column: x => x.RoleId,
            //            principalTable: "AspNetRoles",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "AspNetUserClaims",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_AspNetUserClaims_AspNetUsers_UserId",
            //            column: x => x.UserId,
            //            principalTable: "AspNetUsers",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "AspNetUserLogins",
            //    columns: table => new
            //    {
            //        LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
            //        table.ForeignKey(
            //            name: "FK_AspNetUserLogins_AspNetUsers_UserId",
            //            column: x => x.UserId,
            //            principalTable: "AspNetUsers",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "AspNetUserRoles",
            //    columns: table => new
            //    {
            //        UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
            //        table.ForeignKey(
            //            name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
            //            column: x => x.RoleId,
            //            principalTable: "AspNetRoles",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //        table.ForeignKey(
            //            name: "FK_AspNetUserRoles_AspNetUsers_UserId",
            //            column: x => x.UserId,
            //            principalTable: "AspNetUsers",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "AspNetUserTokens",
            //    columns: table => new
            //    {
            //        UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
            //        Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
            //        table.ForeignKey(
            //            name: "FK_AspNetUserTokens_AspNetUsers_UserId",
            //            column: x => x.UserId,
            //            principalTable: "AspNetUsers",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    IdReserva = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    FechaReserva = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    FechaInicio = table.Column<DateTime>(type: "date", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "date", nullable: false),
                    CantidadPersonas = table.Column<int>(type: "int", nullable: false),
                    EstadoReserva = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ValorCalculado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorPagado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.IdReserva);
                    table.CheckConstraint("CK_Reservas_CantidadPersonas", "[CantidadPersonas] > 0");
                    table.CheckConstraint("CK_Reservas_Fechas", "[FechaFin] > [FechaInicio]");
                    table.CheckConstraint("CK_Reservas_ValorCalculado", "[ValorCalculado] >= 0");
                    table.CheckConstraint("CK_Reservas_ValorPagado", "[ValorPagado] >= 0");
                    table.ForeignKey(
                        name: "FK_Reservas_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sedes",
                columns: table => new
                {
                    IdSede = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ciudad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IdTipoSede = table.Column<int>(type: "int", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sedes", x => x.IdSede);
                    table.ForeignKey(
                        name: "FK_Sedes_TiposSede_IdTipoSede",
                        column: x => x.IdTipoSede,
                        principalTable: "TiposSede",
                        principalColumn: "IdTipoSede",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    IdPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdReserva = table.Column<int>(type: "int", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    ValorPagado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MetodoPago = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EstadoPago = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReferenciaPago = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.IdPago);
                    table.CheckConstraint("CK_Pagos_ValorPagado", "[ValorPagado] >= 0");
                    table.ForeignKey(
                        name: "FK_Pagos_Reservas_IdReserva",
                        column: x => x.IdReserva,
                        principalTable: "Reservas",
                        principalColumn: "IdReserva",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Alojamientos",
                columns: table => new
                {
                    IdAlojamiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdSede = table.Column<int>(type: "int", nullable: false),
                    IdTipoAlojamiento = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CapacidadMinima = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CapacidadMaxima = table.Column<int>(type: "int", nullable: false),
                    CantidadHabitaciones = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    TieneBano = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TieneCocina = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TieneTV = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TieneNevera = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TieneTerraza = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TieneParqueadero = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EsNuevo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alojamientos", x => x.IdAlojamiento);
                    table.CheckConstraint("CK_Alojamientos_CantidadHabitaciones", "[CantidadHabitaciones] >= 1");
                    table.CheckConstraint("CK_Alojamientos_CapacidadMaxima", "[CapacidadMaxima] >= [CapacidadMinima]");
                    table.CheckConstraint("CK_Alojamientos_CapacidadMinima", "[CapacidadMinima] >= 1");
                    table.ForeignKey(
                        name: "FK_Alojamientos_Sedes_IdSede",
                        column: x => x.IdSede,
                        principalTable: "Sedes",
                        principalColumn: "IdSede",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Alojamientos_TiposAlojamiento_IdTipoAlojamiento",
                        column: x => x.IdTipoAlojamiento,
                        principalTable: "TiposAlojamiento",
                        principalColumn: "IdTipoAlojamiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BloqueosAlojamiento",
                columns: table => new
                {
                    IdBloqueo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdAlojamiento = table.Column<int>(type: "int", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "date", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "date", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloqueosAlojamiento", x => x.IdBloqueo);
                    table.CheckConstraint("CK_BloqueosAlojamiento_Fechas", "[FechaFin] > [FechaInicio]");
                    table.ForeignKey(
                        name: "FK_BloqueosAlojamiento_Alojamientos_IdAlojamiento",
                        column: x => x.IdAlojamiento,
                        principalTable: "Alojamientos",
                        principalColumn: "IdAlojamiento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HabitacionesAlojamiento",
                columns: table => new
                {
                    IdHabitacionAlojamiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdAlojamiento = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CantidadCamasSencillas = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CantidadCamasDobles = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CantidadCamarotes = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CantidadSofaCama = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CantidadCamasAuxiliares = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TieneBanoPrivado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HabitacionesAlojamiento", x => x.IdHabitacionAlojamiento);
                    table.CheckConstraint("CK_HabitacionesAlojamiento_Camarotes", "[CantidadCamarotes] >= 0");
                    table.CheckConstraint("CK_HabitacionesAlojamiento_CamasAuxiliares", "[CantidadCamasAuxiliares] >= 0");
                    table.CheckConstraint("CK_HabitacionesAlojamiento_CamasDobles", "[CantidadCamasDobles] >= 0");
                    table.CheckConstraint("CK_HabitacionesAlojamiento_CamasSencillas", "[CantidadCamasSencillas] >= 0");
                    table.CheckConstraint("CK_HabitacionesAlojamiento_SofaCama", "[CantidadSofaCama] >= 0");
                    table.ForeignKey(
                        name: "FK_HabitacionesAlojamiento_Alojamientos_IdAlojamiento",
                        column: x => x.IdAlojamiento,
                        principalTable: "Alojamientos",
                        principalColumn: "IdAlojamiento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReservaDetalle",
                columns: table => new
                {
                    IdReservaDetalle = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdReserva = table.Column<int>(type: "int", nullable: false),
                    IdAlojamiento = table.Column<int>(type: "int", nullable: false),
                    CantidadNoches = table.Column<int>(type: "int", nullable: false),
                    ValorNoche = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorSubtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservaDetalle", x => x.IdReservaDetalle);
                    table.CheckConstraint("CK_ReservaDetalle_CantidadNoches", "[CantidadNoches] > 0");
                    table.CheckConstraint("CK_ReservaDetalle_ValorNoche", "[ValorNoche] >= 0");
                    table.CheckConstraint("CK_ReservaDetalle_ValorSubtotal", "[ValorSubtotal] >= 0");
                    table.ForeignKey(
                        name: "FK_ReservaDetalle_Alojamientos_IdAlojamiento",
                        column: x => x.IdAlojamiento,
                        principalTable: "Alojamientos",
                        principalColumn: "IdAlojamiento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservaDetalle_Reservas_IdReserva",
                        column: x => x.IdReserva,
                        principalTable: "Reservas",
                        principalColumn: "IdReserva",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tarifas",
                columns: table => new
                {
                    IdTarifa = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdTemporada = table.Column<int>(type: "int", nullable: true),
                    IdSede = table.Column<int>(type: "int", nullable: true),
                    IdAlojamiento = table.Column<int>(type: "int", nullable: true),
                    IdTipoAlojamiento = table.Column<int>(type: "int", nullable: true),
                    TipoCobro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PersonasMin = table.Column<int>(type: "int", nullable: true),
                    PersonasMax = table.Column<int>(type: "int", nullable: true),
                    CantidadHabitacionesMin = table.Column<int>(type: "int", nullable: true),
                    CantidadHabitacionesMax = table.Column<int>(type: "int", nullable: true),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AplicaLunes = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AplicaMartes = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AplicaMiercoles = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AplicaJueves = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AplicaViernes = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AplicaSabado = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AplicaDomingo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ExcluyeFestivos = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ExcluyeSemanaEscolar = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Concepto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Prioridad = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    Activa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarifas", x => x.IdTarifa);
                    table.CheckConstraint("CK_Tarifas_Valor", "[Valor] >= 0");
                    table.ForeignKey(
                        name: "FK_Tarifas_Alojamientos_IdAlojamiento",
                        column: x => x.IdAlojamiento,
                        principalTable: "Alojamientos",
                        principalColumn: "IdAlojamiento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tarifas_Sedes_IdSede",
                        column: x => x.IdSede,
                        principalTable: "Sedes",
                        principalColumn: "IdSede",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tarifas_Temporadas_IdTemporada",
                        column: x => x.IdTemporada,
                        principalTable: "Temporadas",
                        principalColumn: "IdTemporada",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tarifas_TiposAlojamiento_IdTipoAlojamiento",
                        column: x => x.IdTipoAlojamiento,
                        principalTable: "TiposAlojamiento",
                        principalColumn: "IdTipoAlojamiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alojamientos_IdSede_Activo",
                table: "Alojamientos",
                columns: new[] { "IdSede", "Activo" });

            migrationBuilder.CreateIndex(
                name: "IX_Alojamientos_IdSede_Nombre",
                table: "Alojamientos",
                columns: new[] { "IdSede", "Nombre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Alojamientos_IdTipoAlojamiento",
                table: "Alojamientos",
                column: "IdTipoAlojamiento");

            //migrationBuilder.CreateIndex(
            //    name: "IX_AspNetRoleClaims_RoleId",
            //    table: "AspNetRoleClaims",
            //    column: "RoleId");

            //migrationBuilder.CreateIndex(
            //    name: "RoleNameIndex",
            //    table: "AspNetRoles",
            //    column: "NormalizedName",
            //    unique: true,
            //    filter: "[NormalizedName] IS NOT NULL");

            //migrationBuilder.CreateIndex(
            //    name: "IX_AspNetUserClaims_UserId",
            //    table: "AspNetUserClaims",
            //    column: "UserId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_AspNetUserLogins_UserId",
            //    table: "AspNetUserLogins",
            //    column: "UserId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_AspNetUserRoles_RoleId",
            //    table: "AspNetUserRoles",
            //    column: "RoleId");

            //migrationBuilder.CreateIndex(
            //    name: "EmailIndex",
            //    table: "AspNetUsers",
            //    column: "NormalizedEmail");

            //migrationBuilder.CreateIndex(
            //    name: "UserNameIndex",
            //    table: "AspNetUsers",
            //    column: "NormalizedUserName",
            //    unique: true,
            //    filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BloqueosAlojamiento_IdAlojamiento_FechaInicio_FechaFin",
                table: "BloqueosAlojamiento",
                columns: new[] { "IdAlojamiento", "FechaInicio", "FechaFin" });

            migrationBuilder.CreateIndex(
                name: "IX_FechasEspeciales_Fecha_TipoFechaEspecial",
                table: "FechasEspeciales",
                columns: new[] { "Fecha", "TipoFechaEspecial" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HabitacionesAlojamiento_IdAlojamiento_Nombre",
                table: "HabitacionesAlojamiento",
                columns: new[] { "IdAlojamiento", "Nombre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_IdReserva",
                table: "Pagos",
                column: "IdReserva");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaDetalle_IdAlojamiento_IdReserva",
                table: "ReservaDetalle",
                columns: new[] { "IdAlojamiento", "IdReserva" });

            migrationBuilder.CreateIndex(
                name: "IX_ReservaDetalle_IdReserva",
                table: "ReservaDetalle",
                column: "IdReserva");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_EstadoReserva_FechaInicio_FechaFin",
                table: "Reservas",
                columns: new[] { "EstadoReserva", "FechaInicio", "FechaFin" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_UsuarioId",
                table: "Reservas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Sedes_IdTipoSede",
                table: "Sedes",
                column: "IdTipoSede");

            migrationBuilder.CreateIndex(
                name: "IX_Sedes_Nombre",
                table: "Sedes",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tarifas_Activa_TipoCobro_IdTemporada_IdSede_IdAlojamiento_IdTipoAlojamiento_Prioridad",
                table: "Tarifas",
                columns: new[] { "Activa", "TipoCobro", "IdTemporada", "IdSede", "IdAlojamiento", "IdTipoAlojamiento", "Prioridad" });

            migrationBuilder.CreateIndex(
                name: "IX_Tarifas_IdAlojamiento",
                table: "Tarifas",
                column: "IdAlojamiento");

            migrationBuilder.CreateIndex(
                name: "IX_Tarifas_IdSede",
                table: "Tarifas",
                column: "IdSede");

            migrationBuilder.CreateIndex(
                name: "IX_Tarifas_IdTemporada",
                table: "Tarifas",
                column: "IdTemporada");

            migrationBuilder.CreateIndex(
                name: "IX_Tarifas_IdTipoAlojamiento",
                table: "Tarifas",
                column: "IdTipoAlojamiento");

            migrationBuilder.CreateIndex(
                name: "IX_Temporadas_FechaInicio_FechaFin",
                table: "Temporadas",
                columns: new[] { "FechaInicio", "FechaFin" });

            migrationBuilder.CreateIndex(
                name: "IX_TiposAlojamiento_NombreTipoAlojamiento",
                table: "TiposAlojamiento",
                column: "NombreTipoAlojamiento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiposSede_NombreTipoSede",
                table: "TiposSede",
                column: "NombreTipoSede",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "AspNetRoleClaims");

            //migrationBuilder.DropTable(
            //    name: "AspNetUserClaims");

            //migrationBuilder.DropTable(
            //    name: "AspNetUserLogins");

            //migrationBuilder.DropTable(
            //    name: "AspNetUserRoles");

            //migrationBuilder.DropTable(
            //    name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "BloqueosAlojamiento");

            migrationBuilder.DropTable(
                name: "FechasEspeciales");

            migrationBuilder.DropTable(
                name: "HabitacionesAlojamiento");

            migrationBuilder.DropTable(
                name: "Pagos");

            migrationBuilder.DropTable(
                name: "ReservaDetalle");

            migrationBuilder.DropTable(
                name: "Tarifas");

            //migrationBuilder.DropTable(
            //    name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Reservas");

            migrationBuilder.DropTable(
                name: "Alojamientos");

            migrationBuilder.DropTable(
                name: "Temporadas");

            //migrationBuilder.DropTable(
            //    name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Sedes");

            migrationBuilder.DropTable(
                name: "TiposAlojamiento");

            migrationBuilder.DropTable(
                name: "TiposSede");
        }
    }
}
