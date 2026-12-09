using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class DeactivateInventoryByIdStoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER Procedure [dbo].[p_portal_deactivate_inventory_by_id]
                @inventoryId int
                AS
                    BEGIN
                        UPDATE dbo.owd_inventory
                        SET is_active = 0
                        WHERE inventory_id = @inventoryId
                    END
                GO
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_deactivate_inventory_by_id];");
        }
    }
}
