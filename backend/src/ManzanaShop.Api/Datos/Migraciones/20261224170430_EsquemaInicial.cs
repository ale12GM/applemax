using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ManzanaShop.Api.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class EsquemaInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "modelos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modelos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tienda",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    nombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    whatsapp = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    logo_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    mostrar_whatsapp = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    mostrar_en_bs = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    tipo_cambio_bs = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    tema_predeterminado = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, defaultValue: "sistema"),
                    color_header_claro = table.Column<string>(type: "char(7)", maxLength: 7, nullable: false),
                    color_fondo_claro = table.Column<string>(type: "char(7)", maxLength: 7, nullable: false),
                    color_tarjeta_claro = table.Column<string>(type: "char(7)", maxLength: 7, nullable: false),
                    color_acento_claro = table.Column<string>(type: "char(7)", maxLength: 7, nullable: false),
                    color_header_oscuro = table.Column<string>(type: "char(7)", maxLength: 7, nullable: false),
                    color_fondo_oscuro = table.Column<string>(type: "char(7)", maxLength: 7, nullable: false),
                    color_tarjeta_oscuro = table.Column<string>(type: "char(7)", maxLength: 7, nullable: false),
                    color_acento_oscuro = table.Column<string>(type: "char(7)", maxLength: 7, nullable: false),
                    actualizado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tienda", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    usuario = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    hash_contrasena = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    debe_cambiar_contrasena = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    actualizado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "equipos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    modelo_id = table.Column<int>(type: "integer", nullable: false),
                    capacidad_gb = table.Column<int>(type: "integer", nullable: false),
                    color = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    precio_usd = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    condicion = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    bateria = table.Column<short>(type: "smallint", nullable: false),
                    piezas_cambiadas = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    estado = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false, defaultValue: "disponible"),
                    imei = table.Column<string>(type: "char(15)", maxLength: 15, nullable: true),
                    creado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_equipos", x => x.id);
                    table.ForeignKey(
                        name: "FK_equipos_modelos_modelo_id",
                        column: x => x.modelo_id,
                        principalTable: "modelos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fotos_equipo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false),
                    ancho = table.Column<int>(type: "integer", nullable: false),
                    alto = table.Column<int>(type: "integer", nullable: false),
                    creado_en = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fotos_equipo", x => x.id);
                    table.ForeignKey(
                        name: "FK_fotos_equipo_equipos_equipo_id",
                        column: x => x.equipo_id,
                        principalTable: "equipos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "modelos",
                columns: new[] { "id", "activo", "nombre", "orden" },
                values: new object[,]
                {
                    { 1, true, "iPhone 17 Pro Max", 1 },
                    { 2, true, "iPhone 17 Pro", 2 },
                    { 3, true, "iPhone Air", 3 },
                    { 4, true, "iPhone 17", 4 },
                    { 5, true, "iPhone 16 Pro Max", 5 },
                    { 6, true, "iPhone 16 Pro", 6 },
                    { 7, true, "iPhone 16 Plus", 7 },
                    { 8, true, "iPhone 16", 8 },
                    { 9, true, "iPhone 16e", 9 },
                    { 10, true, "iPhone 15 Pro Max", 10 },
                    { 11, true, "iPhone 15 Pro", 11 },
                    { 12, true, "iPhone 15 Plus", 12 },
                    { 13, true, "iPhone 15", 13 },
                    { 14, true, "iPhone 14 Pro Max", 14 },
                    { 15, true, "iPhone 14 Pro", 15 },
                    { 16, true, "iPhone 14 Plus", 16 },
                    { 17, true, "iPhone 14", 17 },
                    { 18, true, "iPhone SE (3.ª generación)", 18 },
                    { 19, true, "iPhone 13 Pro Max", 19 },
                    { 20, true, "iPhone 13 Pro", 20 },
                    { 21, true, "iPhone 13", 21 },
                    { 22, true, "iPhone 13 mini", 22 },
                    { 23, true, "iPhone 12 Pro Max", 23 },
                    { 24, true, "iPhone 12 Pro", 24 },
                    { 25, true, "iPhone 12", 25 },
                    { 26, true, "iPhone 12 mini", 26 },
                    { 27, true, "iPhone SE (2.ª generación)", 27 },
                    { 28, true, "iPhone 11 Pro Max", 28 },
                    { 29, true, "iPhone 11 Pro", 29 },
                    { 30, true, "iPhone 11", 30 }
                });

            migrationBuilder.InsertData(
                table: "tienda",
                columns: new[] { "id", "actualizado_en", "color_acento_claro", "color_acento_oscuro", "color_fondo_claro", "color_fondo_oscuro", "color_header_claro", "color_header_oscuro", "color_tarjeta_claro", "color_tarjeta_oscuro", "descripcion", "logo_public_id", "mostrar_whatsapp", "nombre", "tipo_cambio_bs", "whatsapp" },
                values: new object[] { 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "#111111", "#F5F5F7", "#F9F9F9", "#0B0B0C", "#1A1A1A", "#1A1A1A", "#FFFFFF", "#1C1C1E", "iPhone nuevos y usados con el estado real de cada equipo.", null, true, "Manzana Shop", null, "59100000000" });

            migrationBuilder.InsertData(
                table: "usuarios",
                columns: new[] { "id", "actualizado_en", "debe_cambiar_contrasena", "hash_contrasena", "usuario" },
                values: new object[] { 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, "PENDIENTE_CONFIGURAR", "admin" });

            migrationBuilder.CreateIndex(
                name: "ix_equipos_estado",
                table: "equipos",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "ix_equipos_modelo_id",
                table: "equipos",
                column: "modelo_id");

            migrationBuilder.CreateIndex(
                name: "ix_fotos_equipo_equipo_id_orden",
                table: "fotos_equipo",
                columns: new[] { "equipo_id", "orden" });

            migrationBuilder.CreateIndex(
                name: "ix_modelos_nombre",
                table: "modelos",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_usuario",
                table: "usuarios",
                column: "usuario",
                unique: true);

            // Ajustar secuencias identidad tras insertar IDs explícitos en la semilla.
            migrationBuilder.Sql(
                "SELECT setval(pg_get_serial_sequence('modelos', 'id'), COALESCE((SELECT MAX(id) FROM modelos), 1), true);");
            migrationBuilder.Sql(
                "SELECT setval(pg_get_serial_sequence('usuarios', 'id'), COALESCE((SELECT MAX(id) FROM usuarios), 1), true);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fotos_equipo");

            migrationBuilder.DropTable(
                name: "tienda");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "equipos");

            migrationBuilder.DropTable(
                name: "modelos");
        }
    }
}
