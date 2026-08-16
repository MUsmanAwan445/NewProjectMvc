using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyMvcProject.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Designations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkServiceForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RecordedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OfficerIncharge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameTasked = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstimatedCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DetailsAttachedAt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VerifiedByOfficer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoreStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Recommendation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SanctionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TechnicalSanctionDir = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExecutionOfficerIncharge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExecutionOfficerDesignation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecoupmentDirWS = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProfilePicPath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkServiceForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeployedStaffMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffDesignation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkServiceFormViewModelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeployedStaffMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeployedStaffMembers_WorkServiceForms_WorkServiceFormViewModelId",
                        column: x => x.WorkServiceFormViewModelId,
                        principalTable: "WorkServiceForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeployedStaffMembers_WorkServiceFormViewModelId",
                table: "DeployedStaffMembers",
                column: "WorkServiceFormViewModelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeployedStaffMembers");

            migrationBuilder.DropTable(
                name: "Designations");

            migrationBuilder.DropTable(
                name: "WorkServiceForms");
        }
    }
}
