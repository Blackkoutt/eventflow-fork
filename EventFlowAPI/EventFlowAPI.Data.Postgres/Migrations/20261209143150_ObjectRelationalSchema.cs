using EventFlowAPI.Data.Postgres.Migrations.Sql;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventFlowAPI.Data.Postgres.Migrations;

/// <inheritdoc />
public partial class _20261209143150_ObjectRelationalSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(SqlScripts.Schema);
        migrationBuilder.Sql(SqlScripts.AppLayer);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(SqlScripts.Drop);
    }
}
