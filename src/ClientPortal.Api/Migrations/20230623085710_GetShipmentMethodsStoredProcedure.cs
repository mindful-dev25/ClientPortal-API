using Microsoft.EntityFrameworkCore.Migrations;

namespace ClientPortal_API.Migrations
{
    public class GetShipmentMethodsStoredProcedure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[p_portal_get_ship_methods_json]
            AS
            BEGIN
	            SELECT 
		            list_value AS [ListValue],
		            reference_num AS [ReferenceNum]
	            from owd_lists 
	            where list_name = 'Service' and is_inactive = 0 
	            order by list_value asc
                FOR JSON PATH, INCLUDE_NULL_VALUES;
            END
            GO
			"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_get_ship_methods_json];");
        }
    }
}