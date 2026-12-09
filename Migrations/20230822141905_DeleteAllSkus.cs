using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class DeleteAllSkus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_delete_asn_items]
                    @asnId INT
                AS
                BEGIN
                    DELETE FROM asn_items WHERE asn_fkey = @asnId;
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE PROCEDURE [dbo].[p_portal_delete_asn_items]");
        }
    }
}
