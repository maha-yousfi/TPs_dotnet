using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ASPCoreFirstApp.Migrations.Catalog
{
    /// <inheritdoc />
    public partial class CatalogV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Movies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Movies",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Genres",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            // Écrit à la main : SQL Server ne peut pas convertir une colonne int IDENTITY en
            // uniqueidentifier (l'AlterColumn généré échoue). Les colonnes sont recréées, et les
            // anciennes lignes, dont les clés n'ont plus de sens, sont supprimées.
            migrationBuilder.Sql("DELETE FROM Movies; DELETE FROM Genres;");
            migrationBuilder.DropIndex(name: "IX_Movies_GenreId", table: "Movies");
            migrationBuilder.DropColumn(name: "GenreId", table: "Movies");
            migrationBuilder.DropPrimaryKey(name: "PK_Genres", table: "Genres");
            migrationBuilder.DropColumn(name: "Id", table: "Genres");

            migrationBuilder.AddColumn<Guid>(name: "Id", table: "Genres", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddPrimaryKey(name: "PK_Genres", table: "Genres", column: "Id");
            migrationBuilder.AddColumn<Guid>(name: "GenreId", table: "Movies", type: "uniqueidentifier", nullable: false);
            migrationBuilder.CreateIndex(name: "IX_Movies_GenreId", table: "Movies", column: "GenreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Movies");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Genres",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.Sql("DELETE FROM Movies; DELETE FROM Genres;");
            migrationBuilder.DropIndex(name: "IX_Movies_GenreId", table: "Movies");
            migrationBuilder.DropColumn(name: "GenreId", table: "Movies");
            migrationBuilder.DropPrimaryKey(name: "PK_Genres", table: "Genres");
            migrationBuilder.DropColumn(name: "Id", table: "Genres");

            migrationBuilder.AddColumn<int>(name: "Id", table: "Genres", type: "int", nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");
            migrationBuilder.AddPrimaryKey(name: "PK_Genres", table: "Genres", column: "Id");
            migrationBuilder.AddColumn<int>(name: "GenreId", table: "Movies", type: "int", nullable: false);
            migrationBuilder.CreateIndex(name: "IX_Movies_GenreId", table: "Movies", column: "GenreId");

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Action" },
                    { 2, "Drame" },
                    { 3, "Comédie" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
