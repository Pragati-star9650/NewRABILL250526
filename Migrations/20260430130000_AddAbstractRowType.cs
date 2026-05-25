using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RABillProject.Migrations
{
    public partial class AddAbstractRowType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RowType",
                table: "WorkOrderAbstractRows",
                type: "nvarchar(20)",
                nullable: false,
                defaultValue: "detail");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "WorkOrderAbstractRows",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "RowType",    table: "WorkOrderAbstractRows");
            migrationBuilder.DropColumn(name: "SortOrder",  table: "WorkOrderAbstractRows");
        }
    }
}
