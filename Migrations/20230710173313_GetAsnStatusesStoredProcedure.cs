using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class GetAsnStatusesStoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_get_asn_statuses_json]
                AS
                BEGIN
                    SELECT
                        status_id as [Id],
                        name as [Name]
                    FROM asn_status
                    FOR JSON PATH, INCLUDE_NULL_VALUES;
                END
                GO
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_get_asn_statuses_json];");
        }
    }
}
