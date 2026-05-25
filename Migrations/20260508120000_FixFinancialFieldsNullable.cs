using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RABillProject.Migrations
{
    /// <summary>
    /// Ensures GstRate, TdsRate, OtherDeduction, Hold columns on WorkOrders are nullable.
    /// If the previous migration (20260508000000_AddWorkOrderFinancialFields) already ran
    /// and created them as NOT NULL, this migration drops and re-adds them as nullable.
    /// If they don't exist yet, the AddColumn calls create them correctly.
    /// </summary>
    public partial class FixFinancialFieldsNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop columns if they already exist (from a bad prior migration run),
            // then re-add them as nullable. Using raw SQL so it's safe even if they
            // don't exist (the IF EXISTS guard prevents errors either way).

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.columns 
                           WHERE object_id = OBJECT_ID('WorkOrders') AND name = 'TdsRate')
                BEGIN
                    ALTER TABLE WorkOrders DROP COLUMN TdsRate;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.columns 
                           WHERE object_id = OBJECT_ID('WorkOrders') AND name = 'GstRate')
                BEGIN
                    ALTER TABLE WorkOrders DROP COLUMN GstRate;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.columns 
                           WHERE object_id = OBJECT_ID('WorkOrders') AND name = 'OtherDeduction')
                BEGIN
                    ALTER TABLE WorkOrders DROP COLUMN OtherDeduction;
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.columns 
                           WHERE object_id = OBJECT_ID('WorkOrders') AND name = 'Hold')
                BEGIN
                    ALTER TABLE WorkOrders DROP COLUMN Hold;
                END
            ");

            // Re-add all four as properly nullable columns
            migrationBuilder.AddColumn<decimal>(
                name: "GstRate",
                table: "WorkOrders",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TdsRate",
                table: "WorkOrders",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherDeduction",
                table: "WorkOrders",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Hold",
                table: "WorkOrders",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "GstRate",        table: "WorkOrders");
            migrationBuilder.DropColumn(name: "TdsRate",        table: "WorkOrders");
            migrationBuilder.DropColumn(name: "OtherDeduction", table: "WorkOrders");
            migrationBuilder.DropColumn(name: "Hold",           table: "WorkOrders");
        }
    }
}
