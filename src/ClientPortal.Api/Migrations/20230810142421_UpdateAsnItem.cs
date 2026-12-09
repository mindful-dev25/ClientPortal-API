using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAsnItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_update_asn_item] @id INT
                    ,@sku VARCHAR(255) = NULL
                    ,@title VARCHAR(255) = NULL
                    ,@description VARCHAR(255) = NULL
                    ,@expected INT = NULL
                    ,@received INT = NULL
                AS
                BEGIN
                    UPDATE asn_items
                    SET
                        inventory_num = @sku,
                        title = @title,
                        description = @description,
                        expected = @expected,
                        received = @received
                    WHERE id = @id;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE [dbo].[p_portal_update_asn_item]");
        }
    }
}
