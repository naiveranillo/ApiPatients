using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatientsApi.Migrations
{
    /// <inheritdoc />
    public partial class AddGetPatientsAfterDateSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE GetPatientsAfterDate
                    @FromDate DATETIME
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT 
                        PatientId,
                        DocumentType,
                        DocumentNumber,
                        FirstName,
                        LastName,
                        BirthDate,
                        PhoneNumber,
                        Email,
                        CreatedAt,
                        RowVersion
                    FROM Patients
                    WHERE CreatedAt > @FromDate;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetPatientsAfterDate;");
        }
    }
}
