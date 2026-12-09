using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class FixAsnItemCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
				CREATE OR ALTER PROCEDURE [dbo].[p_portal_create_asn_item] @asnId INT
					,@sku VARCHAR(255)
					,@title VARCHAR(255)
				AS
				BEGIN
					INSERT INTO asn_items (
						asn_fkey
						,inventory_num
						,title
						,inventory_fkey
						,description
						,expected
						,received
						,note
						)
					VALUES (
						@asnId
						,@sku
						,@title
						,54587
						,''
						,0
						,0
						,''
						);
				END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.Sql("DROP PROCEDURE [dbo].[p_portal_create_asn_item];");
        }
    }
}
