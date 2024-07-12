using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AQUA_CORE.Migrations
{
    /// <inheritdoc />
    public partial class addRubroTConceptotoConceptos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "UltimaLectura",
                table: "usuariomedidorcambio",
                type: "decimal(18)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,30)",
                oldPrecision: 18);

            migrationBuilder.AlterColumn<decimal>(
                name: "NumLec",
                table: "usuariomedidorcambio",
                type: "decimal(18)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,30)",
                oldPrecision: 18);

            migrationBuilder.AlterColumn<decimal>(
                name: "LecturaInicial",
                table: "usuariomedidorcambio",
                type: "decimal(18)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,30)",
                oldPrecision: 18);

            migrationBuilder.AlterColumn<decimal>(
                name: "NumLec",
                table: "usuariomedidor",
                type: "decimal(18)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,30)",
                oldPrecision: 18);

            migrationBuilder.UpdateData(
                table: "c_tiporelacion",
                keyColumn: "ClaveTipoRelacion",
                keyValue: null,
                column: "ClaveTipoRelacion",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ClaveTipoRelacion",
                table: "c_tiporelacion",
                type: "varchar(3)",
                maxLength: 3,
                nullable: false,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(3)",
                oldMaxLength: 3,
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_tipopermiso",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_tipopermiso",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "c_tipopermiso",
                keyColumn: "Descripcion",
                keyValue: null,
                column: "Descripcion",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "c_tipopermiso",
                type: "varchar(250)",
                maxLength: 250,
                nullable: false,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(250)",
                oldMaxLength: 250,
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.UpdateData(
                table: "c_tipopermiso",
                keyColumn: "ClaveT",
                keyValue: null,
                column: "ClaveT",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ClaveT",
                table: "c_tipopermiso",
                type: "varchar(10)",
                maxLength: 10,
                nullable: false,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldMaxLength: 10,
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.UpdateData(
                table: "c_tipopermiso",
                keyColumn: "Clave",
                keyValue: null,
                column: "Clave",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Clave",
                table: "c_tipopermiso",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20,
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.UpdateData(
                table: "c_tipopercepcion",
                keyColumn: "Descripcion",
                keyValue: null,
                column: "Descripcion",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "c_tipopercepcion",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.UpdateData(
                table: "c_numautorizacionnaviero",
                keyColumn: "NumAutorizado",
                keyValue: null,
                column: "NumAutorizado",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "NumAutorizado",
                table: "c_numautorizacionnaviero",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50,
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_numautorizacionnaviero",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_numautorizacionnaviero",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Fecha_In",
                table: "c_materialpeligroso",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Fecha_Fin",
                table: "c_materialpeligroso",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "c_localidad",
                keyColumn: "C_Localidad",
                keyValue: null,
                column: "C_Localidad",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "C_Localidad",
                table: "c_localidad",
                type: "varchar(15)",
                maxLength: 15,
                nullable: false,
                collation: "utf8_general_ci",
                oldClrType: typeof(string),
                oldType: "varchar(15)",
                oldMaxLength: 15,
                oldNullable: true,
                oldCollation: "utf8_general_ci");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_estaciones",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_estaciones",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Fpublicacion",
                table: "c_cvetransporte",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_cvetransporte",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_cvetransporte",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_contenedormaritimo",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_contenedormaritimo",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_contenedor",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_contenedor",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_configmaritima",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_configmaritima",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "c_configautotransporte",
                keyColumn: "NoLlantas",
                keyValue: null,
                column: "NoLlantas",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "NoLlantas",
                table: "c_configautotransporte",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                collation: "utf8mb4_0900_ai_ci",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldCollation: "utf8mb4_0900_ai_ci")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "c_configautotransporte",
                keyColumn: "NoEjes",
                keyValue: null,
                column: "NoEjes",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "NoEjes",
                table: "c_configautotransporte",
                type: "varchar(10)",
                maxLength: 10,
                nullable: false,
                collation: "utf8mb4_0900_ai_ci",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldCollation: "utf8mb4_0900_ai_ci")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Fecha_In",
                table: "c_configautotransporte",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Fecha_Fin",
                table: "c_configautotransporte",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "c_configautotransporte",
                keyColumn: "Descripcion",
                keyValue: null,
                column: "Descripcion",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "c_configautotransporte",
                type: "varchar(250)",
                maxLength: 250,
                nullable: false,
                collation: "utf8mb4_0900_ai_ci",
                oldClrType: typeof(string),
                oldType: "varchar(250)",
                oldMaxLength: 250,
                oldNullable: true,
                oldCollation: "utf8mb4_0900_ai_ci")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "c_configautotransporte",
                keyColumn: "ClaveNom",
                keyValue: null,
                column: "ClaveNom",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ClaveNom",
                table: "c_configautotransporte",
                type: "varchar(15)",
                maxLength: 15,
                nullable: false,
                collation: "utf8mb4_0900_ai_ci",
                oldClrType: typeof(string),
                oldType: "varchar(15)",
                oldMaxLength: 15,
                oldNullable: true,
                oldCollation: "utf8mb4_0900_ai_ci")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_codigotransporteaereo",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_codigotransporteaereo",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_claveunidadpeso",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_claveunidadpeso",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_clavetipocarga",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_clavetipocarga",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FIVigencia",
                table: "c_claveprodstcc",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FFVigencia",
                table: "c_claveprodstcc",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "Algoritmos",
                columns: table => new
                {
                    clave = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Descripcion = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Accion = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    NodeMeses = table.Column<int>(type: "int", nullable: false),
                    CambiarEstado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Algoritmos", x => x.clave);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "CRubros",
                columns: table => new
                {
                    id_Rubros = table.Column<string>(type: "varchar(255)", nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Sistema = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CRubros", x => x.id_Rubros);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "CTipoConcepto",
                columns: table => new
                {
                    idc_tipoconcepto = table.Column<string>(type: "varchar(255)", nullable: false, collation: "utf8_unicode_ci"),
                    descripicion = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CTipoConcepto", x => x.idc_tipoconcepto);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "Empresa",
                columns: table => new
                {
                    Cod_Empresa = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Nom_Admin_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Domicilio_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Colonia_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Poblacion_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Provincia_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Cod_Postal_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Email_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    RFC_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Siglas_Empresa = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Logo_Empresa = table.Column<byte[]>(type: "longblob", nullable: true),
                    Folio_OrdTrabajo = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresa", x => x.Cod_Empresa);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateTable(
                name: "CConceptos",
                columns: table => new
                {
                    Id_Concepto = table.Column<string>(type: "varchar(255)", nullable: false, collation: "utf8_unicode_ci"),
                    Descripcion = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Monto_Inicial = table.Column<double>(type: "double", nullable: false),
                    RubroId = table.Column<string>(type: "varchar(255)", nullable: false, collation: "utf8_unicode_ci"),
                    Sistema = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    idc_tipoconcepto = table.Column<string>(type: "varchar(255)", nullable: false, collation: "utf8_unicode_ci"),
                    AplicaIVA = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    cta_cont = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    vsm = table.Column<double>(type: "double", nullable: false),
                    obsoleto = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    unidadsat = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    clavesat = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_unicode_ci"),
                    porcentaje = table.Column<double>(type: "double", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CConceptos", x => x.Id_Concepto);
                    table.ForeignKey(
                        name: "FK_CConceptos_CRubros_RubroId",
                        column: x => x.RubroId,
                        principalTable: "CRubros",
                        principalColumn: "id_Rubros",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CConceptos_CTipoConcepto_idc_tipoconcepto",
                        column: x => x.idc_tipoconcepto,
                        principalTable: "CTipoConcepto",
                        principalColumn: "idc_tipoconcepto",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.CreateIndex(
                name: "IX_CConceptos_idc_tipoconcepto",
                table: "CConceptos",
                column: "idc_tipoconcepto");

            migrationBuilder.CreateIndex(
                name: "IX_CConceptos_RubroId",
                table: "CConceptos",
                column: "RubroId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Algoritmos");

            migrationBuilder.DropTable(
                name: "CConceptos");

            migrationBuilder.DropTable(
                name: "Empresa");

            migrationBuilder.DropTable(
                name: "CRubros");

            migrationBuilder.DropTable(
                name: "CTipoConcepto");

            migrationBuilder.AlterColumn<decimal>(
                name: "UltimaLectura",
                table: "usuariomedidorcambio",
                type: "decimal(18,30)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18)",
                oldPrecision: 18);

            migrationBuilder.AlterColumn<decimal>(
                name: "NumLec",
                table: "usuariomedidorcambio",
                type: "decimal(18,30)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18)",
                oldPrecision: 18);

            migrationBuilder.AlterColumn<decimal>(
                name: "LecturaInicial",
                table: "usuariomedidorcambio",
                type: "decimal(18,30)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18)",
                oldPrecision: 18);

            migrationBuilder.AlterColumn<decimal>(
                name: "NumLec",
                table: "usuariomedidor",
                type: "decimal(18,30)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18)",
                oldPrecision: 18);

            migrationBuilder.AlterColumn<string>(
                name: "ClaveTipoRelacion",
                table: "c_tiporelacion",
                type: "varchar(3)",
                maxLength: 3,
                nullable: true,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(3)",
                oldMaxLength: 3)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_tipopermiso",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_tipopermiso",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "c_tipopermiso",
                type: "varchar(250)",
                maxLength: 250,
                nullable: true,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(250)",
                oldMaxLength: 250)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.AlterColumn<string>(
                name: "ClaveT",
                table: "c_tipopermiso",
                type: "varchar(10)",
                maxLength: 10,
                nullable: true,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldMaxLength: 10)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.AlterColumn<string>(
                name: "Clave",
                table: "c_tipopermiso",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "c_tipopercepcion",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.AlterColumn<string>(
                name: "NumAutorizado",
                table: "c_numautorizacionnaviero",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true,
                collation: "utf8_unicode_ci",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50)
                .OldAnnotation("Relational:Collation", "utf8_unicode_ci");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_numautorizacionnaviero",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_numautorizacionnaviero",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Fecha_In",
                table: "c_materialpeligroso",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Fecha_Fin",
                table: "c_materialpeligroso",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "C_Localidad",
                table: "c_localidad",
                type: "varchar(15)",
                maxLength: 15,
                nullable: true,
                collation: "utf8_general_ci",
                oldClrType: typeof(string),
                oldType: "varchar(15)",
                oldMaxLength: 15,
                oldCollation: "utf8_general_ci");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_estaciones",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_estaciones",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Fpublicacion",
                table: "c_cvetransporte",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_cvetransporte",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_cvetransporte",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_contenedormaritimo",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_contenedormaritimo",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_contenedor",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_contenedor",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_configmaritima",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_configmaritima",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoLlantas",
                table: "c_configautotransporte",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true,
                collation: "utf8mb4_0900_ai_ci",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldCollation: "utf8mb4_0900_ai_ci")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "NoEjes",
                table: "c_configautotransporte",
                type: "varchar(10)",
                maxLength: 10,
                nullable: true,
                collation: "utf8mb4_0900_ai_ci",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldMaxLength: 10,
                oldCollation: "utf8mb4_0900_ai_ci")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Fecha_In",
                table: "c_configautotransporte",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Fecha_Fin",
                table: "c_configautotransporte",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "c_configautotransporte",
                type: "varchar(250)",
                maxLength: 250,
                nullable: true,
                collation: "utf8mb4_0900_ai_ci",
                oldClrType: typeof(string),
                oldType: "varchar(250)",
                oldMaxLength: 250,
                oldCollation: "utf8mb4_0900_ai_ci")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "ClaveNom",
                table: "c_configautotransporte",
                type: "varchar(15)",
                maxLength: 15,
                nullable: true,
                collation: "utf8mb4_0900_ai_ci",
                oldClrType: typeof(string),
                oldType: "varchar(15)",
                oldMaxLength: 15,
                oldCollation: "utf8mb4_0900_ai_ci")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_codigotransporteaereo",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_codigotransporteaereo",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_claveunidadpeso",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_claveunidadpeso",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_clavetipocarga",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_clavetipocarga",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FIVigencia",
                table: "c_claveprodstcc",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FFVigencia",
                table: "c_claveprodstcc",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");
        }
    }
}
