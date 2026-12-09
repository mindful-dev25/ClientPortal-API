using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class GetFacilitiesStoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_get_facilities_json]
                AS
                BEGIN
                    SELECT
                        loc_code as [Code],
                        loc_code + ' - ' + metro_area as [Display]
                    FROM owd_facilities
                    WHERE is_active = 1
                    ORDER BY Code ASC
                    FOR JSON PATH, INCLUDE_NULL_VALUES;
                END
                GO
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_get_facilities_json];");
        }
    }
}
