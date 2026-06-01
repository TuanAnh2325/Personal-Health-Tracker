using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonalHealthTracker.Migrations
{
    /// <inheritdoc />
    public partial class AddGoalsAndMedicalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MedicalConditions",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MedicationsSchedule",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TargetCalories",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "TargetSleepHours",
                table: "AspNetUsers",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "TargetSteps",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TargetWaterIntakeMl",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "TargetWeightKg",
                table: "AspNetUsers",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MedicalConditions",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "MedicationsSchedule",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TargetCalories",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TargetSleepHours",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TargetSteps",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TargetWaterIntakeMl",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TargetWeightKg",
                table: "AspNetUsers");
        }
    }
}
