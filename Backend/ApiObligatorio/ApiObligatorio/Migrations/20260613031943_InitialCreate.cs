using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace ApiObligatorio.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animales_Razas_RazaId",
                table: "Animales");

            migrationBuilder.DropForeignKey(
                name: "FK_Razas_Especies_EspecieId",
                table: "Razas");

            migrationBuilder.DropColumn(
                name: "FechaIngreso",
                table: "Animales");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Razas",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Especies",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "NumeroCaravana",
                table: "Animales",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Animales",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AddColumn<int>(
                name: "SexoAnimalId",
                table: "Animales",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Predios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false),
                    Descripcion = table.Column<string>(type: "longtext", nullable: true),
                    Ubicacion = table.Column<string>(type: "longtext", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Predios", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ResultadosReproduccion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false),
                    Descripcion = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultadosReproduccion", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false),
                    Descripcion = table.Column<string>(type: "longtext", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SexosAnimal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SexosAnimal", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TiposIngresoAnimal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false),
                    Descripcion = table.Column<string>(type: "longtext", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposIngresoAnimal", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TiposReproduccion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false),
                    Descripcion = table.Column<string>(type: "longtext", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposReproduccion", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TiposSalidaAnimal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false),
                    Descripcion = table.Column<string>(type: "longtext", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposSalidaAnimal", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false),
                    Apellido = table.Column<string>(type: "longtext", nullable: false),
                    Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    FechaAlta = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_RolId",
                        column: x => x.RolId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Celos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    FechaDeteccion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    DetectadoPorId = table.Column<int>(type: "int", nullable: false),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    Observacion = table.Column<string>(type: "longtext", nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Celos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Celos_Animales_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Celos_Usuarios_DetectadoPorId",
                        column: x => x.DetectadoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Celos_Usuarios_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "IngresosAnimal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    TipoIngresoAnimalId = table.Column<int>(type: "int", nullable: false),
                    FechaIngreso = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Origen = table.Column<string>(type: "longtext", nullable: true),
                    Observacion = table.Column<string>(type: "longtext", nullable: true),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngresosAnimal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IngresosAnimal_Animales_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngresosAnimal_TiposIngresoAnimal_TipoIngresoAnimalId",
                        column: x => x.TipoIngresoAnimalId,
                        principalTable: "TiposIngresoAnimal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngresosAnimal_Usuarios_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MovimientosPredio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    PredioId = table.Column<int>(type: "int", nullable: false),
                    FechaDesde = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    FechaHasta = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Observacion = table.Column<string>(type: "longtext", nullable: true),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosPredio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovimientosPredio_Animales_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosPredio_Predios_PredioId",
                        column: x => x.PredioId,
                        principalTable: "Predios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosPredio_Usuarios_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MuestrasSemen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Codigo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    DonanteAnimalId = table.Column<int>(type: "int", nullable: true),
                    NombreDonanteExterno = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    Proveedor = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    RazaId = table.Column<int>(type: "int", nullable: true),
                    CantidadDisponible = table.Column<int>(type: "int", nullable: false),
                    Observacion = table.Column<string>(type: "longtext", nullable: true),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuestrasSemen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MuestrasSemen_Animales_DonanteAnimalId",
                        column: x => x.DonanteAnimalId,
                        principalTable: "Animales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MuestrasSemen_Razas_RazaId",
                        column: x => x.RazaId,
                        principalTable: "Razas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MuestrasSemen_Usuarios_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProduccionesLeche",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CantidadDeLitros = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Observacion = table.Column<string>(type: "longtext", nullable: true),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProduccionesLeche", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProduccionesLeche_Animales_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProduccionesLeche_Usuarios_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SalidasAnimal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    TipoSalidaAnimalId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Motivo = table.Column<string>(type: "longtext", nullable: true),
                    Observacion = table.Column<string>(type: "longtext", nullable: true),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalidasAnimal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalidasAnimal_Animales_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalidasAnimal_TiposSalidaAnimal_TipoSalidaAnimalId",
                        column: x => x.TipoSalidaAnimalId,
                        principalTable: "TiposSalidaAnimal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalidasAnimal_Usuarios_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ServiciosReproductivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    HembraId = table.Column<int>(type: "int", nullable: false),
                    MachoId = table.Column<int>(type: "int", nullable: true),
                    MuestraSemenId = table.Column<int>(type: "int", nullable: true),
                    TipoReproduccionId = table.Column<int>(type: "int", nullable: false),
                    CeloId = table.Column<int>(type: "int", nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ResponsableId = table.Column<int>(type: "int", nullable: false),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    ResultadoReproduccionId = table.Column<int>(type: "int", nullable: false),
                    FechaConfirmacion = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    PartoCerrado = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Observacion = table.Column<string>(type: "longtext", nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiciosReproductivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiciosReproductivos_Animales_HembraId",
                        column: x => x.HembraId,
                        principalTable: "Animales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiciosReproductivos_Animales_MachoId",
                        column: x => x.MachoId,
                        principalTable: "Animales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiciosReproductivos_Celos_CeloId",
                        column: x => x.CeloId,
                        principalTable: "Celos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiciosReproductivos_MuestrasSemen_MuestraSemenId",
                        column: x => x.MuestraSemenId,
                        principalTable: "MuestrasSemen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiciosReproductivos_ResultadosReproduccion_ResultadoRepro~",
                        column: x => x.ResultadoReproduccionId,
                        principalTable: "ResultadosReproduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiciosReproductivos_TiposReproduccion_TipoReproduccionId",
                        column: x => x.TipoReproduccionId,
                        principalTable: "TiposReproduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiciosReproductivos_Usuarios_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiciosReproductivos_Usuarios_ResponsableId",
                        column: x => x.ResponsableId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProduccionesCarne",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    SalidaAnimalId = table.Column<int>(type: "int", nullable: false),
                    PesoVivoKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    KilosCarneObtenidos = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Observacion = table.Column<string>(type: "longtext", nullable: true),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProduccionesCarne", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProduccionesCarne_SalidasAnimal_SalidaAnimalId",
                        column: x => x.SalidaAnimalId,
                        principalTable: "SalidasAnimal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProduccionesCarne_Usuarios_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Nacimientos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CriaId = table.Column<int>(type: "int", nullable: false),
                    ServicioReproductivoId = table.Column<int>(type: "int", nullable: true),
                    AsistidoPorId = table.Column<int>(type: "int", nullable: true),
                    Observacion = table.Column<string>(type: "longtext", nullable: true),
                    RegistradoPorId = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nacimientos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Nacimientos_Animales_CriaId",
                        column: x => x.CriaId,
                        principalTable: "Animales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Nacimientos_ServiciosReproductivos_ServicioReproductivoId",
                        column: x => x.ServicioReproductivoId,
                        principalTable: "ServiciosReproductivos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Nacimientos_Usuarios_AsistidoPorId",
                        column: x => x.AsistidoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Nacimientos_Usuarios_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Animales_Activo",
                table: "Animales",
                column: "Activo");

            migrationBuilder.CreateIndex(
                name: "IX_Animales_NumeroCaravana",
                table: "Animales",
                column: "NumeroCaravana");

            migrationBuilder.CreateIndex(
                name: "IX_Animales_SexoAnimalId",
                table: "Animales",
                column: "SexoAnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_Celos_AnimalId",
                table: "Celos",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_Celos_DetectadoPorId",
                table: "Celos",
                column: "DetectadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Celos_RegistradoPorId",
                table: "Celos",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosAnimal_AnimalId",
                table: "IngresosAnimal",
                column: "AnimalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IngresosAnimal_RegistradoPorId",
                table: "IngresosAnimal",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosAnimal_TipoIngresoAnimalId",
                table: "IngresosAnimal",
                column: "TipoIngresoAnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosPredio_AnimalId",
                table: "MovimientosPredio",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosPredio_FechaHasta",
                table: "MovimientosPredio",
                column: "FechaHasta");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosPredio_PredioId",
                table: "MovimientosPredio",
                column: "PredioId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosPredio_RegistradoPorId",
                table: "MovimientosPredio",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_MuestrasSemen_DonanteAnimalId",
                table: "MuestrasSemen",
                column: "DonanteAnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_MuestrasSemen_RazaId",
                table: "MuestrasSemen",
                column: "RazaId");

            migrationBuilder.CreateIndex(
                name: "IX_MuestrasSemen_RegistradoPorId",
                table: "MuestrasSemen",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Nacimientos_AsistidoPorId",
                table: "Nacimientos",
                column: "AsistidoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Nacimientos_CriaId",
                table: "Nacimientos",
                column: "CriaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Nacimientos_RegistradoPorId",
                table: "Nacimientos",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Nacimientos_ServicioReproductivoId",
                table: "Nacimientos",
                column: "ServicioReproductivoId");

            migrationBuilder.CreateIndex(
                name: "IX_ProduccionesCarne_RegistradoPorId",
                table: "ProduccionesCarne",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_ProduccionesCarne_SalidaAnimalId",
                table: "ProduccionesCarne",
                column: "SalidaAnimalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProduccionesLeche_AnimalId",
                table: "ProduccionesLeche",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_ProduccionesLeche_Fecha",
                table: "ProduccionesLeche",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_ProduccionesLeche_RegistradoPorId",
                table: "ProduccionesLeche",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_SalidasAnimal_AnimalId",
                table: "SalidasAnimal",
                column: "AnimalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalidasAnimal_RegistradoPorId",
                table: "SalidasAnimal",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_SalidasAnimal_TipoSalidaAnimalId",
                table: "SalidasAnimal",
                column: "TipoSalidaAnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosReproductivos_CeloId",
                table: "ServiciosReproductivos",
                column: "CeloId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosReproductivos_HembraId",
                table: "ServiciosReproductivos",
                column: "HembraId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosReproductivos_MachoId",
                table: "ServiciosReproductivos",
                column: "MachoId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosReproductivos_MuestraSemenId",
                table: "ServiciosReproductivos",
                column: "MuestraSemenId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosReproductivos_RegistradoPorId",
                table: "ServiciosReproductivos",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosReproductivos_ResponsableId",
                table: "ServiciosReproductivos",
                column: "ResponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosReproductivos_ResultadoReproduccionId",
                table: "ServiciosReproductivos",
                column: "ResultadoReproduccionId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosReproductivos_TipoReproduccionId",
                table: "ServiciosReproductivos",
                column: "TipoReproduccionId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_RolId",
                table: "Usuarios",
                column: "RolId");

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_Razas_RazaId",
                table: "Animales",
                column: "RazaId",
                principalTable: "Razas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_SexosAnimal_SexoAnimalId",
                table: "Animales",
                column: "SexoAnimalId",
                principalTable: "SexosAnimal",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Razas_Especies_EspecieId",
                table: "Razas",
                column: "EspecieId",
                principalTable: "Especies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animales_Razas_RazaId",
                table: "Animales");

            migrationBuilder.DropForeignKey(
                name: "FK_Animales_SexosAnimal_SexoAnimalId",
                table: "Animales");

            migrationBuilder.DropForeignKey(
                name: "FK_Razas_Especies_EspecieId",
                table: "Razas");

            migrationBuilder.DropTable(
                name: "IngresosAnimal");

            migrationBuilder.DropTable(
                name: "MovimientosPredio");

            migrationBuilder.DropTable(
                name: "Nacimientos");

            migrationBuilder.DropTable(
                name: "ProduccionesCarne");

            migrationBuilder.DropTable(
                name: "ProduccionesLeche");

            migrationBuilder.DropTable(
                name: "SexosAnimal");

            migrationBuilder.DropTable(
                name: "TiposIngresoAnimal");

            migrationBuilder.DropTable(
                name: "Predios");

            migrationBuilder.DropTable(
                name: "ServiciosReproductivos");

            migrationBuilder.DropTable(
                name: "SalidasAnimal");

            migrationBuilder.DropTable(
                name: "Celos");

            migrationBuilder.DropTable(
                name: "MuestrasSemen");

            migrationBuilder.DropTable(
                name: "ResultadosReproduccion");

            migrationBuilder.DropTable(
                name: "TiposReproduccion");

            migrationBuilder.DropTable(
                name: "TiposSalidaAnimal");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Animales_Activo",
                table: "Animales");

            migrationBuilder.DropIndex(
                name: "IX_Animales_NumeroCaravana",
                table: "Animales");

            migrationBuilder.DropIndex(
                name: "IX_Animales_SexoAnimalId",
                table: "Animales");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Razas");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Especies");

            migrationBuilder.DropColumn(
                name: "SexoAnimalId",
                table: "Animales");

            migrationBuilder.AlterColumn<int>(
                name: "NumeroCaravana",
                table: "Animales",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Animales",
                type: "longtext",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaIngreso",
                table: "Animales",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_Razas_RazaId",
                table: "Animales",
                column: "RazaId",
                principalTable: "Razas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Razas_Especies_EspecieId",
                table: "Razas",
                column: "EspecieId",
                principalTable: "Especies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
