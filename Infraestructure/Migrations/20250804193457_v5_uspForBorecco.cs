using Microsoft.EntityFrameworkCore.Migrations;
using System.IO;
using System.Reflection;

#nullable disable

namespace Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class v5_uspForBorecco : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            string sql = ReadEmbeddedResource("Infraestructure.DataFiles.StoredProcedures.v5.sql");
            migrationBuilder.Sql(sql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS usp_GetBooksForBorecco");
        }

        private string ReadEmbeddedResource(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream? stream = assembly.GetManifestResourceStream(resourceName);
            using StreamReader reader = new(stream ?? throw new InvalidOperationException($"Resource '{resourceName}' not found."));
            return reader.ReadToEnd();
        }
    }
}
