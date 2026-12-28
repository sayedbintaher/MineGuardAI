using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MineGuardAI.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddCAseInsensitiveCategoryNameIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX 
                    ux_equipment_categories_name_ci
                ON public.equipment_categories
                (
                    lower(btrim(name))
                );
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS
                    public.ux_equipment_categories_name_ci;
            """);
        }
    }
}
