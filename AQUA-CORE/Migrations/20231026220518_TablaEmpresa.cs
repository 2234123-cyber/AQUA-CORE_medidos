using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AQUA_CORE.Migrations
{
    /// <inheritdoc />
    public partial class TablaEmpresa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb3");

            migrationBuilder.CreateTable(
                name: "accesos",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    username = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8_general_ci"),
                    opcionmenu = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    acceso = table.Column<ulong>(type: "bit(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "acusecancelacionf",
                columns: table => new
                {
                    IDAcuse = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDFactura = table.Column<int>(type: "int", nullable: false),
                    Acuse = table.Column<string>(type: "varchar(5000)", maxLength: 5000, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDAcuse);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "acusecancelacionp",
                columns: table => new
                {
                    IDAcuse = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDFactura = table.Column<int>(type: "int", nullable: false),
                    Acuse = table.Column<string>(type: "varchar(5000)", maxLength: 5000, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDAcuse);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "articulo",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8_unicode_ci"),
                    id_tipoiva = table.Column<int>(type: "int", nullable: true),
                    id_rubro = table.Column<int>(type: "int", nullable: true),
                    id_unidad = table.Column<int>(type: "int", nullable: true),
                    id_claveservicio = table.Column<int>(type: "int", nullable: true),
                    precio = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    id_familia = table.Column<int>(type: "int", nullable: true),
                    articulodelsistema = table.Column<ulong>(type: "bit(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "bancousuario",
                columns: table => new
                {
                    IDBancoUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDUsuario = table.Column<int>(type: "int", nullable: false),
                    IDBanco = table.Column<int>(type: "int", nullable: false),
                    CuentaBanco = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8_unicode_ci"),
                    IDMoneda = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDBancoUsuario);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_banco",
                columns: table => new
                {
                    IDBanco = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveBanco = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false, collation: "utf8_unicode_ci"),
                    Nombre = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false, collation: "utf8_general_ci"),
                    RazonSocial = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8_general_ci"),
                    RFC = table.Column<string>(type: "varchar(13)", maxLength: 13, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDBanco);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_brigada",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false, collation: "utf8_general_ci"),
                    TELEFONO = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_calles",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_CALLE = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_unicode_ci"),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_general_ci"),
                    n_usuarios = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_clasificacion",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_claveprodstcc",
                columns: table => new
                {
                    IDClaveSTCC = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(6)", maxLength: 6, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDClaveSTCC);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_claveproductoservicio",
                columns: table => new
                {
                    IDProdServ = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveProdServ = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDProdServ);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_clavetipocarga",
                columns: table => new
                {
                    IDTipoCarga = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoCarga);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_claveunidad",
                columns: table => new
                {
                    IDClaveUnidad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveUnidad = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDClaveUnidad);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_claveunidadpeso",
                columns: table => new
                {
                    IDPeso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveUnidad = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nombre = table.Column<string>(type: "varchar(600)", maxLength: 600, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(700)", maxLength: 700, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nota = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    Simbolo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Bandera = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDPeso);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_codigotransporteaereo",
                columns: table => new
                {
                    IDTransAereo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nacionalidad = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Aerolinea = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Designador = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTransAereo);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_colonia",
                columns: table => new
                {
                    IDColonia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    C_Colonia = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8_general_ci"),
                    C_CodigoPostal = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8_general_ci"),
                    NomAsentamiento = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDColonia);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_configautotransporte",
                columns: table => new
                {
                    IDConfAutoT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveNom = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NoEjes = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NoLlantas = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Fecha_In = table.Column<DateOnly>(type: "date", nullable: true),
                    Fecha_Fin = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDConfAutoT);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_configmaritima",
                columns: table => new
                {
                    IDCMaritima = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDCMaritima);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_contenedor",
                columns: table => new
                {
                    IDContenedor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    C_Colonia = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    C_CodigoPostal = table.Column<int>(type: "int", nullable: false),
                    NomAsentamiento = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDContenedor);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_contenedormaritimo",
                columns: table => new
                {
                    IDCMaritimo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveContenedor = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDCMaritimo);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_cvetransporte",
                columns: table => new
                {
                    IDCve = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    Version = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Revision = table.Column<int>(type: "int", nullable: false),
                    Fpublicacion = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDCve);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_derechosdepaso",
                columns: table => new
                {
                    IDDerecho = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClavePaso = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DerechoPaso = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Entre = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Hasta = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    OtorgaRecibe = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Concesionario = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIvigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFvigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDDerecho);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_diametros",
                columns: table => new
                {
                    IDDiam = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Id_Diametro = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_general_ci"),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDDiam);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_estaciones",
                columns: table => new
                {
                    IDEstacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Clave_ID = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nacionalidad = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Designador = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Linea = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDEstacion);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_estadopredio",
                columns: table => new
                {
                    idEstado_Predio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.idEstado_Predio);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_estados",
                columns: table => new
                {
                    IDEstado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Estado = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8_unicode_ci"),
                    IDPais = table.Column<int>(type: "int", nullable: false),
                    c_estado = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDEstado);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_formapago",
                columns: table => new
                {
                    IDFormaPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveFormaPago = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDFormaPago);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_fuente",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_giro",
                columns: table => new
                {
                    IDCodGir = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    codgir = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false, collation: "utf8_unicode_ci"),
                    N_Usuarios = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                    pro_anual = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDCodGir);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_grupo",
                columns: table => new
                {
                    IDGrupo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaveGrupo = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDGrupo);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_impuesto",
                columns: table => new
                {
                    IDImpuesto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveImpuesto = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "char(5)", fixedLength: true, maxLength: 5, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Retencion = table.Column<ulong>(type: "bit(1)", nullable: false),
                    Traslado = table.Column<ulong>(type: "bit(1)", nullable: false),
                    Tipo = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDImpuesto);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_lecturistas",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false, collation: "utf8_general_ci"),
                    TELEFONO = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_localidad",
                columns: table => new
                {
                    IDLocalidad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    C_Localidad = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true, collation: "utf8_general_ci"),
                    C_Estado = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_general_ci"),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDLocalidad);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_marcasmedidor",
                columns: table => new
                {
                    idMarcaMedidor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_marca = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_unicode_ci"),
                    descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_unicode_ci"),
                    Digitos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.idMarcaMedidor);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_materialpeligroso",
                columns: table => new
                {
                    IDMatP = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveMatP = table.Column<string>(type: "varchar(70)", maxLength: 70, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Clasediv = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PeligSec = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    GrupoEmb_Env = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DispEsp = table.Column<string>(type: "varchar(70)", maxLength: 70, nullable: true, collation: "utf8_unicode_ci"),
                    CantLim = table.Column<string>(type: "varchar(70)", maxLength: 70, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CantExp = table.Column<string>(type: "varchar(70)", maxLength: 70, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Embalaje = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RIG = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Cisternas = table.Column<string>(type: "varchar(70)", maxLength: 70, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Contenedores = table.Column<string>(type: "varchar(70)", maxLength: 70, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Fecha_In = table.Column<DateOnly>(type: "date", nullable: true),
                    Fecha_Fin = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDMatP);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_meses",
                columns: table => new
                {
                    IDMes = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<string>(type: "varchar(70)", maxLength: 70, nullable: false, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDMes);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_metodopago",
                columns: table => new
                {
                    IDMetodoPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveMetodoPago = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDMetodoPago);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_moneda",
                columns: table => new
                {
                    IDMoneda = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveMoneda = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NoDecimales = table.Column<int>(type: "int", nullable: false),
                    Variacion = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDMoneda);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_municipio",
                columns: table => new
                {
                    IDMunicipio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    C_Municipio = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false, collation: "utf8_unicode_ci"),
                    C_Estado = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDMunicipio);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_numautorizacionnaviero",
                columns: table => new
                {
                    IDANaviero = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NumAutorizado = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_unicode_ci"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDANaviero);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_origenrecurso",
                columns: table => new
                {
                    INT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    c_OrigenRecurso = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.INT);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_paises",
                columns: table => new
                {
                    IDPais = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Codigo = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: false, collation: "utf8_unicode_ci"),
                    Pais = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDPais);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_periocidadpago",
                columns: table => new
                {
                    IDPeriocidadPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClavePeriocidad = table.Column<string>(type: "char(2)", fixedLength: true, maxLength: 2, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDPeriocidadPago);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_regimenfiscal",
                columns: table => new
                {
                    IDRegimenFiscal = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveRegimenFiscal = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_general_ci"),
                    AplicaFisica = table.Column<string>(type: "char(2)", fixedLength: true, maxLength: 2, nullable: false, collation: "utf8_general_ci"),
                    AplicaMoral = table.Column<string>(type: "char(2)", fixedLength: true, maxLength: 2, nullable: false, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDRegimenFiscal);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_riesgopuesto",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    c_RiesgoPuesto = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_subtiporem",
                columns: table => new
                {
                    IDTRemolque = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveTipoRemolque = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RemoSemi = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIvigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFvigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTRemolque);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipo_usuario",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipocadenapago",
                columns: table => new
                {
                    IDTipoCadenaPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "char(2)", fixedLength: true, maxLength: 2, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoCadenaPago);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipocarro",
                columns: table => new
                {
                    IDTipoCarro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8_unicode_ci"),
                    TipoCarro = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_unicode_ci"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoCarro);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipocomprobante",
                columns: table => new
                {
                    IDTipoComprobante = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveTipoComprobante = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ValorMaximo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoComprobante);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipocontrato",
                columns: table => new
                {
                    IDTipoContrato = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveTipoContrato = table.Column<int>(type: "int", nullable: true),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoContrato);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipodeservicio",
                columns: table => new
                {
                    IDTServicio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTServicio);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipoembalaje",
                columns: table => new
                {
                    IDTEmbalaje = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveDeAsignacion = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIvigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFvigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTEmbalaje);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipoestacion",
                columns: table => new
                {
                    IDTEstacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveEstacion = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DescripcionEstacion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaveTransporte = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FIvigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFvigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTEstacion);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipoetiqueta",
                columns: table => new
                {
                    IDTipoEtiqueta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Descripcion = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoEtiqueta);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipoiva",
                columns: table => new
                {
                    IDTipoIVA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Tasa = table.Column<decimal>(type: "decimal(10,6)", precision: 10, scale: 6, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoIVA);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipojornada",
                columns: table => new
                {
                    IDTipoJornada = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveTipoComprobante = table.Column<string>(type: "char(2)", fixedLength: true, maxLength: 2, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoJornada);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tiponomina",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    c_TipoNomina = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipopercepcion",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    c_TipoPercepcion = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tipopermiso",
                columns: table => new
                {
                    IDTipoPermiso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Clave = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true, collation: "utf8_unicode_ci"),
                    ClaveT = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8_unicode_ci"),
                    FIVigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    FFVigencia = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoPermiso);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tiporegimen",
                columns: table => new
                {
                    IDTipoRegimen = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveTipoComprobante = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoRegimen);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_tiporelacion",
                columns: table => new
                {
                    IDTipoRelacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveTipoRelacion = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDTipoRelacion);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_ub_medidor",
                columns: table => new
                {
                    id_ubmedidor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descripcion = table.Column<string>(type: "varchar(35)", maxLength: 35, nullable: false, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id_ubmedidor);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "c_usocfdi",
                columns: table => new
                {
                    IDUsoCFDI = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ClaveCFDI = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDUsoCFDI);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "caracteristica",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDPresentacion = table.Column<int>(type: "int", nullable: false),
                    Presentacion = table.Column<string>(type: "text", nullable: true, collation: "utf8_unicode_ci"),
                    Articulo_IDArticulo = table.Column<int>(type: "int", nullable: true),
                    obsoleto = table.Column<ulong>(type: "bit(1)", nullable: true),
                    StockMax = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    StockMin = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "cierremes",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Mes = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_general_ci"),
                    An_per = table.Column<int>(type: "int", nullable: true),
                    TotaldeUsuariosenelpadron = table.Column<int>(type: "int", nullable: true),
                    Usuariosquepagaron = table.Column<int>(type: "int", nullable: true),
                    Agua_actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Agua_anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Alcanta_actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Alcanta_anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Saneamiento_actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Saneamiento_anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Recargos_actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Recargos_anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Virtuales_Actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Virtuales_Anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Iva_actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Iva_anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Multas = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Derechos_Drenaje = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Gastos_ejecucion = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    No_ordenes = table.Column<int>(type: "int", nullable: true),
                    Ordenes_Canceladas = table.Column<int>(type: "int", nullable: true),
                    Ordenes_Ejecutadas = table.Column<int>(type: "int", nullable: true),
                    Ordenes_Destiempo = table.Column<int>(type: "int", nullable: true),
                    Contratos_Elaborados = table.Column<int>(type: "int", nullable: true),
                    Factibilidaes = table.Column<int>(type: "int", nullable: true),
                    Factibilidaes_contratadas = table.Column<int>(type: "int", nullable: true),
                    No_Cortes = table.Column<int>(type: "int", nullable: true),
                    No_deReconexiones = table.Column<int>(type: "int", nullable: true),
                    No_Recibos = table.Column<int>(type: "int", nullable: true),
                    Recibos_cancelados = table.Column<int>(type: "int", nullable: true),
                    No_facturas = table.Column<int>(type: "int", nullable: true),
                    Facturas_Canceladas = table.Column<int>(type: "int", nullable: true),
                    Lecturas_Tomadas = table.Column<int>(type: "int", nullable: true),
                    Lecturas_Consituacion = table.Column<int>(type: "int", nullable: true),
                    Lecturas_delSistema = table.Column<int>(type: "int", nullable: true),
                    Cartera_Vencida = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    No_Pagos_enLinea = table.Column<int>(type: "int", nullable: true),
                    Pagos_enLinea = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Cambios_de_Nombre = table.Column<int>(type: "int", nullable: true),
                    Cambios_Medidor = table.Column<int>(type: "int", nullable: true),
                    Cambios_tarifa = table.Column<int>(type: "int", nullable: true),
                    Cambios_Lectura = table.Column<int>(type: "int", nullable: true),
                    Consumo_mayores_a100 = table.Column<int>(type: "int", nullable: true),
                    Consumo_mayores_a1000 = table.Column<int>(type: "int", nullable: true),
                    Tomas_Domesticas_fijas = table.Column<int>(type: "int", nullable: true),
                    Tomas_No_Domesticas_fijas = table.Column<int>(type: "int", nullable: true),
                    Tomas_Domesticas_medidas = table.Column<int>(type: "int", nullable: true),
                    Tomas_No_Domesticas_nomedidas = table.Column<int>(type: "int", nullable: true),
                    Consumo_Domestico_0_50 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Domestico_50_100 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Domestico_100 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Comercial_0_50 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Comercial_50_100 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Comercial_100 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Industrial_0_50 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Industrial_50_100 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Industrial_100 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Publico_0_50 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Publico_50_100 = table.Column<int>(type: "int", nullable: true),
                    Consumo_Publico_100 = table.Column<int>(type: "int", nullable: true),
                    Monto_Domestico_0_50 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Domestico_50_100 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Domestico_100 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Comercial_0_50 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Comercial_50_100 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Comercial_100 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Industrial_0_50 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Industrial_50_100 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Industrial_100 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Publico_0_50 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Publico_50_100 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Monto_Publico_100 = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "configuraciones",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    Nombre_Organismo = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true, collation: "utf8_general_ci"),
                    Calle = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true, collation: "utf8_general_ci"),
                    Colonia = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8_general_ci"),
                    Municipio = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8_general_ci"),
                    Estado = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    Director = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    Recibe_el_corte = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    Firma_el_contrato = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    RegimenFiscal = table.Column<int>(type: "int", nullable: true),
                    CP = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: true, collation: "utf8_general_ci"),
                    RFC = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true, collation: "utf8_general_ci"),
                    Usuario_Multi = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    Pass_Multi = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    Catalogo_de_calles = table.Column<ulong>(type: "bit(1)", nullable: true)
                },
                constraints: table =>
                {
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "datosfiscales",
                columns: table => new
                {
                    iddatosfiscales = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDUsuario = table.Column<int>(type: "int", nullable: false),
                    cuenta = table.Column<int>(type: "int", nullable: false),
                    RFC = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false, collation: "utf8_general_ci"),
                    NOMBRE = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false, collation: "utf8_general_ci"),
                    ClaveRegimenFiscal = table.Column<int>(type: "int", nullable: false),
                    ClaveFormaPago = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_unicode_ci"),
                    CP = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_general_ci"),
                    maildeenvio = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_general_ci"),
                    ClaveTipoUsuario = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: false, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.iddatosfiscales);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "estadosusuario",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "text", nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "modulos",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    menu = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    idpermiso = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "operaciones",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    idmenu = table.Column<int>(type: "int", nullable: true),
                    menu = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    idpermiso = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "ordenestrabajo",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NoOrden = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true, collation: "utf8_general_ci"),
                    Direccion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8_general_ci"),
                    Cuenta = table.Column<int>(type: "int", nullable: true),
                    Colonia = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true, collation: "utf8_general_ci"),
                    Comunidad = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true, collation: "utf8_general_ci"),
                    Municipio = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true, collation: "utf8_general_ci"),
                    id_brigada = table.Column<int>(type: "int", nullable: true),
                    Tarea = table.Column<string>(type: "text", nullable: true, collation: "utf8_unicode_ci"),
                    idProblema = table.Column<int>(type: "int", nullable: true),
                    id_fuente = table.Column<int>(type: "int", nullable: true),
                    id_ubmedidor = table.Column<int>(type: "int", nullable: true),
                    id_materialcalle = table.Column<int>(type: "int", nullable: true),
                    id_materialbanqueta = table.Column<int>(type: "int", nullable: true),
                    id_materialtoma = table.Column<int>(type: "int", nullable: true),
                    id_departamento = table.Column<int>(type: "int", nullable: true),
                    id_marcamedidor = table.Column<int>(type: "int", nullable: true),
                    ultFechapago = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_general_ci"),
                    MontodeudaActual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Resultado = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true, collation: "utf8_general_ci"),
                    Observacion = table.Column<string>(type: "text", nullable: true, collation: "utf8_unicode_ci"),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: true),
                    FechaEjecucion = table.Column<DateOnly>(type: "date", nullable: true),
                    Esfactibilidad = table.Column<ulong>(type: "bit(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "permisosadetalle",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Permiso = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_general_ci"),
                    idPermiso = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "recibodesglozado",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Serie = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_general_ci"),
                    Recibo = table.Column<int>(type: "int", nullable: true),
                    fecha = table.Column<DateTime>(type: "datetime", nullable: true),
                    id_concepto = table.Column<int>(type: "int", nullable: true),
                    Cantidad = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Concepto = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true, collation: "utf8_general_ci"),
                    preciounitario = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    descuentopesos = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    descuentoporcentaje = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    importe = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8_general_ci"),
                    totalcondescuento = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    llevaiva = table.Column<ulong>(type: "bit(1)", nullable: true),
                    consumom3 = table.Column<int>(type: "int", nullable: true),
                    m3cobrados = table.Column<int>(type: "int", nullable: true),
                    mes_periodo = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true, collation: "utf8_general_ci"),
                    an_per = table.Column<int>(type: "int", nullable: true),
                    actual = table.Column<ulong>(type: "bit(1)", nullable: true),
                    anterior = table.Column<ulong>(type: "bit(1)", nullable: true),
                    id_reciboesclavo = table.Column<int>(type: "int", nullable: true),
                    id_cuota = table.Column<int>(type: "int", nullable: true),
                    id_clasificacion = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "reciboesclavo",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Serie = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_general_ci"),
                    Recibo = table.Column<int>(type: "int", nullable: true),
                    fecha = table.Column<DateTime>(type: "datetime", nullable: true),
                    id_cocepto = table.Column<int>(type: "int", nullable: true),
                    cantidad = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    concepto = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true, collation: "utf8_general_ci"),
                    preciounitario = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    descuentopesos = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    descuentoporcentaje = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    importe = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8_general_ci"),
                    totalcondescuento = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    llevaiva = table.Column<ulong>(type: "bit(1)", nullable: true),
                    id_cargo = table.Column<int>(type: "int", nullable: true),
                    id_recibomaestro = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "reciboestadistica",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: true),
                    id_recibomaestro = table.Column<int>(type: "int", nullable: true),
                    Serie = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    recibo = table.Column<int>(type: "int", nullable: false),
                    id_comunidad = table.Column<int>(type: "int", nullable: true),
                    id_colonia = table.Column<int>(type: "int", nullable: true),
                    id_cuota = table.Column<int>(type: "int", nullable: true),
                    id_tipousuario = table.Column<int>(type: "int", nullable: true),
                    id_clasificacion = table.Column<int>(type: "int", nullable: true),
                    agua_actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    agua_anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    alcantarillado_Actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    alcantarillado_anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    saneamiento_actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    saneamiento_anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    recargo_actual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    recargo_anteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    ivaactual = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    ivaanteriores = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    esfijo = table.Column<ulong>(type: "bit(1)", nullable: true),
                    esmedido = table.Column<ulong>(type: "bit(1)", nullable: true),
                    esfactibilidad = table.Column<ulong>(type: "bit(1)", nullable: true),
                    esfueradepadron = table.Column<ulong>(type: "bit(1)", nullable: true),
                    virtuales = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    pagoanticipado = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    montomulta = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    montoderechodrenaje = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    montogastosdeejecucion = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "recibomaestro",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Serie = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    recibo = table.Column<int>(type: "int", nullable: false),
                    fecha = table.Column<DateTime>(type: "datetime", nullable: true),
                    nombre = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8_general_ci"),
                    subtotal = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    iva = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    total = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    descuento_pesos = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    descuento_porcentaje = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    id_tipodescuento = table.Column<int>(type: "int", nullable: true),
                    id_caja = table.Column<int>(type: "int", nullable: true),
                    id_forma_pago = table.Column<int>(type: "int", nullable: true),
                    esusuario = table.Column<ulong>(type: "bit(1)", nullable: true),
                    observacion = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true, collation: "utf8_general_ci"),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8_general_ci"),
                    cuenta = table.Column<int>(type: "int", nullable: true),
                    fechaini = table.Column<DateOnly>(type: "date", nullable: true),
                    fechafinal = table.Column<DateOnly>(type: "date", nullable: true),
                    id_factura = table.Column<int>(type: "int", nullable: true),
                    seriefactura = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_general_ci"),
                    factura = table.Column<int>(type: "int", nullable: true),
                    usuariosistema = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_general_ci"),
                    basegravable = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    RolID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RolName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.RolID);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "rolesvspermisos",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDRol = table.Column<int>(type: "int", nullable: true),
                    IDPermiso = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true, collation: "utf8_general_ci"),
                    Permiso = table.Column<ulong>(type: "bit(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "submenuoperaciones",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    idsubmenu = table.Column<int>(type: "int", nullable: true),
                    menu = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    idpermiso = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8_unicode_ci"),
                    Password = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8_unicode_ci"),
                    EmailID = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8_general_ci"),
                    Estado = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8_general_ci"),
                    Oficina = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<ulong>(type: "bit(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.UserID);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "userrole",
                columns: table => new
                {
                    UserRolesID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.UserRolesID);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    IDUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cuenta = table.Column<int>(type: "int", nullable: false),
                    NOMBRE = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true, collation: "utf8_general_ci"),
                    c_Pais = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    c_estado = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    IDMunicipio = table.Column<int>(type: "int", nullable: false),
                    IDLocalidad = table.Column<int>(type: "int", nullable: false),
                    cp = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: true, collation: "utf8_general_ci"),
                    id_colonia = table.Column<int>(type: "int", nullable: false),
                    IDVia = table.Column<int>(type: "int", nullable: false),
                    id_calle = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_general_ci"),
                    numext = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8_general_ci"),
                    numint = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8_general_ci"),
                    referencias = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    telefono = table.Column<string>(type: "varchar(25)", maxLength: 25, nullable: true, collation: "utf8_general_ci"),
                    TELEFONO2 = table.Column<string>(type: "varchar(25)", maxLength: 25, nullable: true, collation: "utf8_general_ci"),
                    email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    password = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8_general_ci"),
                    pregsect = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    ressect = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true, collation: "utf8_general_ci"),
                    IDUser = table.Column<int>(type: "int", nullable: false),
                    ClaveTipoUsuario = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: false, collation: "utf8_general_ci"),
                    numlec = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDUsuario);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "usuarioaudiencia",
                columns: table => new
                {
                    IDUsuFac = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDUsuario = table.Column<int>(type: "int", nullable: false),
                    c_Pais = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    c_estado = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    IDMunicipio = table.Column<int>(type: "int", nullable: false),
                    IDLocalidad = table.Column<int>(type: "int", nullable: false),
                    cp = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: true, collation: "utf8_general_ci"),
                    id_colonia = table.Column<int>(type: "int", nullable: false),
                    IDVia = table.Column<int>(type: "int", nullable: false),
                    id_calle = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_general_ci"),
                    numext = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8_general_ci"),
                    numint = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true, collation: "utf8_general_ci"),
                    telefono = table.Column<string>(type: "varchar(25)", maxLength: 25, nullable: true, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDUsuFac);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "usuariocontrato",
                columns: table => new
                {
                    Clave = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDUsuario = table.Column<int>(type: "int", nullable: false),
                    CUENTA = table.Column<int>(type: "int", nullable: false),
                    cuentaAnterior = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8_general_ci"),
                    estado = table.Column<int>(type: "int", nullable: false),
                    IDCodGir = table.Column<int>(type: "int", nullable: true),
                    estadopredio = table.Column<int>(type: "int", nullable: false),
                    solicitadopor = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true, collation: "utf8_general_ci"),
                    parentesco = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_general_ci"),
                    seiden = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_general_ci"),
                    Caracter = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false, collation: "utf8_general_ci"),
                    fechaalta = table.Column<DateOnly>(type: "date", nullable: true),
                    fechainst = table.Column<DateOnly>(type: "date", nullable: true),
                    ID_TIPO_USUARIO = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_general_ci"),
                    tarifa = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: true, collation: "utf8_general_ci"),
                    id_Forma_servicio = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_general_ci"),
                    sector = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    Region = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    ruta = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    manzana = table.Column<int>(type: "int", nullable: false),
                    lote = table.Column<int>(type: "int", nullable: false),
                    Ubicacion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8_general_ci"),
                    capcisterna = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    captinaco = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    capalberca = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    alcantarillado = table.Column<sbyte>(type: "tinyint", nullable: false),
                    Saneamiento = table.Column<sbyte>(type: "tinyint", nullable: false),
                    Mostrar = table.Column<sbyte>(type: "tinyint", nullable: false),
                    cargoContrato = table.Column<sbyte>(type: "tinyint", nullable: false),
                    GestCob = table.Column<sbyte>(type: "tinyint", nullable: false),
                    RegGis = table.Column<sbyte>(type: "tinyint", nullable: false),
                    cto_agua = table.Column<int>(type: "int", nullable: true),
                    cto_drenaje = table.Column<int>(type: "int", nullable: true),
                    fechacontratorden = table.Column<DateOnly>(type: "date", nullable: true),
                    gasto_cob = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: true),
                    pro_anual = table.Column<int>(type: "int", nullable: true),
                    idCuotaValvulista = table.Column<int>(type: "int", nullable: false),
                    noPersonasCasa = table.Column<int>(type: "int", nullable: false),
                    IDUser = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.Clave);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "usuariomedidor",
                columns: table => new
                {
                    IDUsuMed = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDUsuario = table.Column<int>(type: "int", nullable: true),
                    CUENTA = table.Column<int>(type: "int", nullable: true),
                    NumLec = table.Column<decimal>(type: "decimal(18)", precision: 18, nullable: false),
                    nodemedidor = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8_general_ci"),
                    idmarca = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_general_ci"),
                    modelomedidor = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    annofabricacion = table.Column<int>(type: "int", nullable: false),
                    id_Diametro = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_general_ci"),
                    EstadoMedidor = table.Column<int>(type: "int", nullable: false),
                    diametrotoma = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    ubmedidor = table.Column<int>(type: "int", nullable: true),
                    Altoconsumidor = table.Column<sbyte>(type: "tinyint", nullable: false),
                    CamMed = table.Column<sbyte>(type: "tinyint", nullable: false),
                    IDUser = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDUsuMed);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "usuariomedidorcambio",
                columns: table => new
                {
                    IDUsuMed = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDUsuario = table.Column<int>(type: "int", nullable: true),
                    CUENTA = table.Column<int>(type: "int", nullable: true),
                    NumLec = table.Column<decimal>(type: "decimal(18)", precision: 18, nullable: false),
                    nodemedidorAnterior = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8_general_ci"),
                    idmarcaAnterior = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_general_ci"),
                    modelomedidorAnterior = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    annofabricacionAnterior = table.Column<int>(type: "int", nullable: false),
                    id_DiametroAnterior = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_general_ci"),
                    EstadoMedidorAnterior = table.Column<int>(type: "int", nullable: false),
                    UltimaLectura = table.Column<decimal>(type: "decimal(18)", precision: 18, nullable: false),
                    idmarca = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, collation: "utf8_general_ci"),
                    modelomedidor = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    annofabricacion = table.Column<int>(type: "int", nullable: false),
                    id_Diametro = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false, collation: "utf8_general_ci"),
                    EstadoMedidor = table.Column<int>(type: "int", nullable: false),
                    diametrotoma = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, collation: "utf8_general_ci"),
                    fecha_Cambio = table.Column<DateOnly>(type: "date", nullable: false),
                    Motivo_Cambio = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false, collation: "utf8_general_ci"),
                    LecturaInicial = table.Column<decimal>(type: "decimal(18)", precision: 18, nullable: false),
                    NoOrden = table.Column<int>(type: "int", nullable: false),
                    IDUser = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDUsuMed);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "usuariomovcuenta",
                columns: table => new
                {
                    IDUsuMed = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDUsuario = table.Column<int>(type: "int", nullable: true),
                    CUENTA = table.Column<int>(type: "int", nullable: true),
                    TipoMov = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, collation: "utf8_general_ci"),
                    fecha_mov = table.Column<DateOnly>(type: "date", nullable: false),
                    motivo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8_general_ci"),
                    IDUser = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDUsuMed);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "usuariopredio",
                columns: table => new
                {
                    IDUsuMed = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IDUsuario = table.Column<int>(type: "int", nullable: true),
                    CUENTA = table.Column<int>(type: "int", nullable: true),
                    clave_predial = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8_general_ci"),
                    Cedula_Catastral = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true, collation: "utf8_general_ci"),
                    escritura = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false, collation: "utf8_general_ci"),
                    escrituraNo = table.Column<int>(type: "int", nullable: false),
                    PredioaNombreDe = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false, collation: "utf8_general_ci"),
                    id_EstadoPredio = table.Column<int>(type: "int", nullable: false),
                    IDUser = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDUsuMed);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "via",
                columns: table => new
                {
                    IDVia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    C_Vial = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: false, collation: "utf8_general_ci"),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IDVia);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "usuariossistema",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RolID = table.Column<int>(type: "int", nullable: false),
                    EstadoUsuarioID = table.Column<int>(type: "int", nullable: false),
                    NombreUsuario = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8_general_ci")
                        .Annotation("MySql:CharSet", "utf8mb3"),
                    UsuarioSistema = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordU = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: true, collation: "utf8_general_ci")
                        .Annotation("MySql:CharSet", "utf8mb3"),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.UserID);
                    table.ForeignKey(
                        name: "usuariossistema_ibfk_1",
                        column: x => x.RolID,
                        principalTable: "roles",
                        principalColumn: "RolID");
                    table.ForeignKey(
                        name: "usuariossistema_ibfk_2",
                        column: x => x.EstadoUsuarioID,
                        principalTable: "estadosusuario",
                        principalColumn: "ID");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateIndex(
                name: "EstadoUsuarioID",
                table: "usuariossistema",
                column: "EstadoUsuarioID");

            migrationBuilder.CreateIndex(
                name: "RolID",
                table: "usuariossistema",
                column: "RolID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "accesos");

            migrationBuilder.DropTable(
                name: "acusecancelacionf");

            migrationBuilder.DropTable(
                name: "acusecancelacionp");

            migrationBuilder.DropTable(
                name: "articulo");

            migrationBuilder.DropTable(
                name: "bancousuario");

            migrationBuilder.DropTable(
                name: "c_banco");

            migrationBuilder.DropTable(
                name: "c_brigada");

            migrationBuilder.DropTable(
                name: "c_calles");

            migrationBuilder.DropTable(
                name: "c_clasificacion");

            migrationBuilder.DropTable(
                name: "c_claveprodstcc");

            migrationBuilder.DropTable(
                name: "c_claveproductoservicio");

            migrationBuilder.DropTable(
                name: "c_clavetipocarga");

            migrationBuilder.DropTable(
                name: "c_claveunidad");

            migrationBuilder.DropTable(
                name: "c_claveunidadpeso");

            migrationBuilder.DropTable(
                name: "c_codigotransporteaereo");

            migrationBuilder.DropTable(
                name: "c_colonia");

            migrationBuilder.DropTable(
                name: "c_configautotransporte");

            migrationBuilder.DropTable(
                name: "c_configmaritima");

            migrationBuilder.DropTable(
                name: "c_contenedor");

            migrationBuilder.DropTable(
                name: "c_contenedormaritimo");

            migrationBuilder.DropTable(
                name: "c_cvetransporte");

            migrationBuilder.DropTable(
                name: "c_derechosdepaso");

            migrationBuilder.DropTable(
                name: "c_diametros");

            migrationBuilder.DropTable(
                name: "c_estaciones");

            migrationBuilder.DropTable(
                name: "c_estadopredio");

            migrationBuilder.DropTable(
                name: "c_estados");

            migrationBuilder.DropTable(
                name: "c_formapago");

            migrationBuilder.DropTable(
                name: "c_fuente");

            migrationBuilder.DropTable(
                name: "c_giro");

            migrationBuilder.DropTable(
                name: "c_grupo");

            migrationBuilder.DropTable(
                name: "c_impuesto");

            migrationBuilder.DropTable(
                name: "c_lecturistas");

            migrationBuilder.DropTable(
                name: "c_localidad");

            migrationBuilder.DropTable(
                name: "c_marcasmedidor");

            migrationBuilder.DropTable(
                name: "c_materialpeligroso");

            migrationBuilder.DropTable(
                name: "c_meses");

            migrationBuilder.DropTable(
                name: "c_metodopago");

            migrationBuilder.DropTable(
                name: "c_moneda");

            migrationBuilder.DropTable(
                name: "c_municipio");

            migrationBuilder.DropTable(
                name: "c_numautorizacionnaviero");

            migrationBuilder.DropTable(
                name: "c_origenrecurso");

            migrationBuilder.DropTable(
                name: "c_paises");

            migrationBuilder.DropTable(
                name: "c_periocidadpago");

            migrationBuilder.DropTable(
                name: "c_regimenfiscal");

            migrationBuilder.DropTable(
                name: "c_riesgopuesto");

            migrationBuilder.DropTable(
                name: "c_subtiporem");

            migrationBuilder.DropTable(
                name: "c_tipo_usuario");

            migrationBuilder.DropTable(
                name: "c_tipocadenapago");

            migrationBuilder.DropTable(
                name: "c_tipocarro");

            migrationBuilder.DropTable(
                name: "c_tipocomprobante");

            migrationBuilder.DropTable(
                name: "c_tipocontrato");

            migrationBuilder.DropTable(
                name: "c_tipodeservicio");

            migrationBuilder.DropTable(
                name: "c_tipoembalaje");

            migrationBuilder.DropTable(
                name: "c_tipoestacion");

            migrationBuilder.DropTable(
                name: "c_tipoetiqueta");

            migrationBuilder.DropTable(
                name: "c_tipoiva");

            migrationBuilder.DropTable(
                name: "c_tipojornada");

            migrationBuilder.DropTable(
                name: "c_tiponomina");

            migrationBuilder.DropTable(
                name: "c_tipopercepcion");

            migrationBuilder.DropTable(
                name: "c_tipopermiso");

            migrationBuilder.DropTable(
                name: "c_tiporegimen");

            migrationBuilder.DropTable(
                name: "c_tiporelacion");

            migrationBuilder.DropTable(
                name: "c_ub_medidor");

            migrationBuilder.DropTable(
                name: "c_usocfdi");

            migrationBuilder.DropTable(
                name: "caracteristica");

            migrationBuilder.DropTable(
                name: "cierremes");

            migrationBuilder.DropTable(
                name: "configuraciones");

            migrationBuilder.DropTable(
                name: "datosfiscales");

            migrationBuilder.DropTable(
                name: "modulos");

            migrationBuilder.DropTable(
                name: "operaciones");

            migrationBuilder.DropTable(
                name: "ordenestrabajo");

            migrationBuilder.DropTable(
                name: "permisosadetalle");

            migrationBuilder.DropTable(
                name: "recibodesglozado");

            migrationBuilder.DropTable(
                name: "reciboesclavo");

            migrationBuilder.DropTable(
                name: "reciboestadistica");

            migrationBuilder.DropTable(
                name: "recibomaestro");

            migrationBuilder.DropTable(
                name: "rolesvspermisos");

            migrationBuilder.DropTable(
                name: "submenuoperaciones");

            migrationBuilder.DropTable(
                name: "user");

            migrationBuilder.DropTable(
                name: "userrole");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "usuarioaudiencia");

            migrationBuilder.DropTable(
                name: "usuariocontrato");

            migrationBuilder.DropTable(
                name: "usuariomedidor");

            migrationBuilder.DropTable(
                name: "usuariomedidorcambio");

            migrationBuilder.DropTable(
                name: "usuariomovcuenta");

            migrationBuilder.DropTable(
                name: "usuariopredio");

            migrationBuilder.DropTable(
                name: "usuariossistema");

            migrationBuilder.DropTable(
                name: "via");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "estadosusuario");
        }
    }
}
