using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceAdviceManagement.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class EnforceRelationshipsAndConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "DealershipId",
                table: "Users",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DealershipId",
                table: "Users",
                column: "DealershipId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceReports_ReportedById",
                table: "ServiceReports",
                column: "ReportedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceReports_ServiceAdviceId",
                table: "ServiceReports",
                column: "ServiceAdviceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAdvices_AnalystId",
                table: "ServiceAdvices",
                column: "AnalystId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAdvices_AssignedTechnicianId",
                table: "ServiceAdvices",
                column: "AssignedTechnicianId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAdvices_ClosedById",
                table: "ServiceAdvices",
                column: "ClosedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAdvices_DealershipId_Status",
                table: "ServiceAdvices",
                columns: new[] { "DealershipId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAdvices_EngineId",
                table: "ServiceAdvices",
                column: "EngineId");

            migrationBuilder.CreateIndex(
                name: "IX_Engines_DealershipId",
                table: "Engines",
                column: "DealershipId");

            migrationBuilder.CreateIndex(
                name: "IX_Engines_SerialNumber",
                table: "Engines",
                column: "SerialNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdviceEvents_ActorId",
                table: "AdviceEvents",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_AdviceEvents_ServiceAdviceId",
                table: "AdviceEvents",
                column: "ServiceAdviceId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdviceEvents_ServiceAdvices_ServiceAdviceId",
                table: "AdviceEvents",
                column: "ServiceAdviceId",
                principalTable: "ServiceAdvices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AdviceEvents_Users_ActorId",
                table: "AdviceEvents",
                column: "ActorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Engines_Dealerships_DealershipId",
                table: "Engines",
                column: "DealershipId",
                principalTable: "Dealerships",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceAdvices_Dealerships_DealershipId",
                table: "ServiceAdvices",
                column: "DealershipId",
                principalTable: "Dealerships",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceAdvices_Engines_EngineId",
                table: "ServiceAdvices",
                column: "EngineId",
                principalTable: "Engines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceAdvices_Users_AnalystId",
                table: "ServiceAdvices",
                column: "AnalystId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceAdvices_Users_AssignedTechnicianId",
                table: "ServiceAdvices",
                column: "AssignedTechnicianId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceAdvices_Users_ClosedById",
                table: "ServiceAdvices",
                column: "ClosedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceReports_ServiceAdvices_ServiceAdviceId",
                table: "ServiceReports",
                column: "ServiceAdviceId",
                principalTable: "ServiceAdvices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceReports_Users_ReportedById",
                table: "ServiceReports",
                column: "ReportedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Dealerships_DealershipId",
                table: "Users",
                column: "DealershipId",
                principalTable: "Dealerships",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdviceEvents_ServiceAdvices_ServiceAdviceId",
                table: "AdviceEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_AdviceEvents_Users_ActorId",
                table: "AdviceEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_Engines_Dealerships_DealershipId",
                table: "Engines");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceAdvices_Dealerships_DealershipId",
                table: "ServiceAdvices");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceAdvices_Engines_EngineId",
                table: "ServiceAdvices");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceAdvices_Users_AnalystId",
                table: "ServiceAdvices");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceAdvices_Users_AssignedTechnicianId",
                table: "ServiceAdvices");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceAdvices_Users_ClosedById",
                table: "ServiceAdvices");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceReports_ServiceAdvices_ServiceAdviceId",
                table: "ServiceReports");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceReports_Users_ReportedById",
                table: "ServiceReports");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Dealerships_DealershipId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_DealershipId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_UserName",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_ServiceReports_ReportedById",
                table: "ServiceReports");

            migrationBuilder.DropIndex(
                name: "IX_ServiceReports_ServiceAdviceId",
                table: "ServiceReports");

            migrationBuilder.DropIndex(
                name: "IX_ServiceAdvices_AnalystId",
                table: "ServiceAdvices");

            migrationBuilder.DropIndex(
                name: "IX_ServiceAdvices_AssignedTechnicianId",
                table: "ServiceAdvices");

            migrationBuilder.DropIndex(
                name: "IX_ServiceAdvices_ClosedById",
                table: "ServiceAdvices");

            migrationBuilder.DropIndex(
                name: "IX_ServiceAdvices_DealershipId_Status",
                table: "ServiceAdvices");

            migrationBuilder.DropIndex(
                name: "IX_ServiceAdvices_EngineId",
                table: "ServiceAdvices");

            migrationBuilder.DropIndex(
                name: "IX_Engines_DealershipId",
                table: "Engines");

            migrationBuilder.DropIndex(
                name: "IX_Engines_SerialNumber",
                table: "Engines");

            migrationBuilder.DropIndex(
                name: "IX_AdviceEvents_ActorId",
                table: "AdviceEvents");

            migrationBuilder.DropIndex(
                name: "IX_AdviceEvents_ServiceAdviceId",
                table: "AdviceEvents");

            migrationBuilder.AlterColumn<Guid>(
                name: "DealershipId",
                table: "Users",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
