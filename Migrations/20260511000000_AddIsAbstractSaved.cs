using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RABillProject.Migrations
{
    /// <inheritdoc />
    public partial class AddIsAbstractSaved : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Raw SQL is safer for SQLite — AddColumn throws if column already exists
            migrationBuilder.Sql(
                "ALTER TABLE WorkOrders ADD COLUMN IsAbstractSaved INTEGER NOT NULL DEFAULT 0;",
                suppressTransaction: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // SQLite older versions don't support DROP COLUMN — intentionally left as no-op
        }
    }
}
