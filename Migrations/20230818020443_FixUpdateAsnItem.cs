using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class FixUpdateAsnItem : Migration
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
					SET inventory_num = CASE 
							WHEN @sku IS NOT NULL
								THEN @sku
							ELSE inventory_num
							END
						,title = CASE 
							WHEN @title IS NOT NULL
								THEN @title
							ELSE title
							END
						,description = CASE 
							WHEN @description IS NOT NULL
								THEN @description
							ELSE description
							END
						,expected = CASE 
							WHEN @expected IS NOT NULL
								THEN @expected
							ELSE expected
							END
						,received = CASE 
							WHEN @received IS NOT NULL
								THEN @received
							ELSE received
							END
					WHERE id = @id;
				END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_update_asn_item]");
        }
    }
}
