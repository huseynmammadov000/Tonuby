using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TonubyExcellApp.Migrations
{
    /// <inheritdoc />
    public partial class mig_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "PersonalCompanyCategoryPayable",
                table: "PersonalCompanyCategories",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PersonalCompanyCategoryReceiveable",
                table: "PersonalCompanyCategories",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TotalPayable",
                table: "Companies",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TotalPayableReceivable",
                table: "Companies",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TotalReceivable",
                table: "Companies",
                type: "float",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CustomerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CustomerCompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PersonalCompanyCategoryId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Receivable = table.Column<double>(type: "float", nullable: true),
                    Payable = table.Column<double>(type: "float", nullable: true),
                    isPaid = table.Column<bool>(type: "bit", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Transactions_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Transactions_PersonalCompanyCategories_PersonalCompanyCategoryId",
                        column: x => x.PersonalCompanyCategoryId,
                        principalTable: "PersonalCompanyCategories",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CompanyId",
                table: "Transactions",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CustomerId",
                table: "Transactions",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_PersonalCompanyCategoryId",
                table: "Transactions",
                column: "PersonalCompanyCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropColumn(
                name: "PersonalCompanyCategoryPayable",
                table: "PersonalCompanyCategories");

            migrationBuilder.DropColumn(
                name: "PersonalCompanyCategoryReceiveable",
                table: "PersonalCompanyCategories");

            migrationBuilder.DropColumn(
                name: "TotalPayable",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "TotalPayableReceivable",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "TotalReceivable",
                table: "Companies");
        }
    }
}
