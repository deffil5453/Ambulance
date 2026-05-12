using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ambulance.Migrations
{
    /// <inheritdoc />
    public partial class adddb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Diseases",
                columns: table => new
                {
                    InternationalClassificationCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    OfficialName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DiseaseCategory = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diseases", x => x.InternationalClassificationCode);
                });

            migrationBuilder.CreateTable(
                name: "Municipalities",
                columns: table => new
                {
                    IdentificationNumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Municipalities", x => x.IdentificationNumber);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    IdentificationNumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.IdentificationNumber);
                });

            migrationBuilder.CreateTable(
                name: "MedicalFacilities",
                columns: table => new
                {
                    IdentificationNumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FacilityType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MunicipalityIdentificationNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalFacilities", x => x.IdentificationNumber);
                    table.ForeignKey(
                        name: "FK_MedicalFacilities_Municipalities_MunicipalityIdentificationNumber",
                        column: x => x.MunicipalityIdentificationNumber,
                        principalTable: "Municipalities",
                        principalColumn: "IdentificationNumber",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    IdentificationNumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    HealthInsurancePolicyNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MunicipalityIdentificationNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.IdentificationNumber);
                    table.ForeignKey(
                        name: "FK_Patients_Municipalities_MunicipalityIdentificationNumber",
                        column: x => x.MunicipalityIdentificationNumber,
                        principalTable: "Municipalities",
                        principalColumn: "IdentificationNumber",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    IdentificationNumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Login = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RoleIdentificationNumber = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.IdentificationNumber);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleIdentificationNumber",
                        column: x => x.RoleIdentificationNumber,
                        principalTable: "Roles",
                        principalColumn: "IdentificationNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    IdentificationNumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MedicalFacilityIdentificationNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.IdentificationNumber);
                    table.ForeignKey(
                        name: "FK_Doctors_MedicalFacilities_MedicalFacilityIdentificationNumber",
                        column: x => x.MedicalFacilityIdentificationNumber,
                        principalTable: "MedicalFacilities",
                        principalColumn: "IdentificationNumber",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Visits",
                columns: table => new
                {
                    IdentificationNumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PatientIdentificationNumber = table.Column<int>(type: "int", nullable: false),
                    DoctorIdentificationNumber = table.Column<int>(type: "int", nullable: false),
                    MedicalFacilityIdentificationNumber = table.Column<int>(type: "int", nullable: false),
                    VisitType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PatientComplaints = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visits", x => x.IdentificationNumber);
                    table.ForeignKey(
                        name: "FK_Visits_Doctors_DoctorIdentificationNumber",
                        column: x => x.DoctorIdentificationNumber,
                        principalTable: "Doctors",
                        principalColumn: "IdentificationNumber",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visits_MedicalFacilities_MedicalFacilityIdentificationNumber",
                        column: x => x.MedicalFacilityIdentificationNumber,
                        principalTable: "MedicalFacilities",
                        principalColumn: "IdentificationNumber",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visits_Patients_PatientIdentificationNumber",
                        column: x => x.PatientIdentificationNumber,
                        principalTable: "Patients",
                        principalColumn: "IdentificationNumber",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiagnosisRecords",
                columns: table => new
                {
                    IdentificationNumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisitIdentificationNumber = table.Column<int>(type: "int", nullable: false),
                    DiseaseInternationalClassificationCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DiagnosisType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsFirstTimeDetected = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiagnosisRecords", x => x.IdentificationNumber);
                    table.ForeignKey(
                        name: "FK_DiagnosisRecords_Diseases_DiseaseInternationalClassificationCode",
                        column: x => x.DiseaseInternationalClassificationCode,
                        principalTable: "Diseases",
                        principalColumn: "InternationalClassificationCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiagnosisRecords_Visits_VisitIdentificationNumber",
                        column: x => x.VisitIdentificationNumber,
                        principalTable: "Visits",
                        principalColumn: "IdentificationNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Diseases",
                columns: new[] { "InternationalClassificationCode", "DiseaseCategory", "OfficialName" },
                values: new object[,]
                {
                    { "E11.9", "Болезни эндокринной системы", "Сахарный диабет второго типа без осложнений" },
                    { "I10", "Болезни системы кровообращения", "Эссенциальная артериальная гипертензия" },
                    { "J06.9", "Болезни органов дыхания", "Острая инфекция верхних дыхательных путей неуточнённая" }
                });

            migrationBuilder.InsertData(
                table: "Municipalities",
                columns: new[] { "IdentificationNumber", "Name" },
                values: new object[] { 1, "Центральный район" });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "IdentificationNumber", "RoleName" },
                values: new object[,]
                {
                    { 1, "Администратор" },
                    { 2, "Пользователь" }
                });

            migrationBuilder.InsertData(
                table: "MedicalFacilities",
                columns: new[] { "IdentificationNumber", "FacilityType", "FullName", "MunicipalityIdentificationNumber" },
                values: new object[,]
                {
                    { 1, "Стационар", "Центральная районная больница", 1 },
                    { 2, "Поликлиника", "Районная поликлиника", 1 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "IdentificationNumber", "CreatedAt", "IsActive", "Login", "Password", "RoleIdentificationNumber" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), true, "admin", "admin123", 1 },
                    { 2, new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), true, "doctor1", "123456", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosisRecords_DiseaseInternationalClassificationCode",
                table: "DiagnosisRecords",
                column: "DiseaseInternationalClassificationCode");

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosisRecords_VisitIdentificationNumber",
                table: "DiagnosisRecords",
                column: "VisitIdentificationNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_MedicalFacilityIdentificationNumber",
                table: "Doctors",
                column: "MedicalFacilityIdentificationNumber");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalFacilities_MunicipalityIdentificationNumber",
                table: "MedicalFacilities",
                column: "MunicipalityIdentificationNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_MunicipalityIdentificationNumber",
                table: "Patients",
                column: "MunicipalityIdentificationNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleIdentificationNumber",
                table: "Users",
                column: "RoleIdentificationNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Visits_DoctorIdentificationNumber",
                table: "Visits",
                column: "DoctorIdentificationNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Visits_MedicalFacilityIdentificationNumber",
                table: "Visits",
                column: "MedicalFacilityIdentificationNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Visits_PatientIdentificationNumber",
                table: "Visits",
                column: "PatientIdentificationNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiagnosisRecords");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Diseases");

            migrationBuilder.DropTable(
                name: "Visits");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "MedicalFacilities");

            migrationBuilder.DropTable(
                name: "Municipalities");
        }
    }
}
