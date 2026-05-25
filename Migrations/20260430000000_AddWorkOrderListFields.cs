using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RABillProject.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkOrderListFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add BillNo column (default empty string, not null)
            migrationBuilder.AddColumn<string>(
                name: "BillNo",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            // Add BillPeriod column (default empty string, not null)
            migrationBuilder.AddColumn<string>(
                name: "BillPeriod",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            // Add Date column (nullable datetime2)
            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            // Add Status column (default "Open", not null)
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Open");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "BillNo",     table: "WorkOrders");
            migrationBuilder.DropColumn(name: "BillPeriod", table: "WorkOrders");
            migrationBuilder.DropColumn(name: "Date",       table: "WorkOrders");
            migrationBuilder.DropColumn(name: "Status",     table: "WorkOrders");
        }
    }
}
