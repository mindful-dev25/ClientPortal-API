using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAddAsnItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
				CREATE OR ALTER PROCEDURE [dbo].[p_portal_create_asn_item] 
					@asnId INT,
					@sku NVARCHAR(4000),
					@title NVARCHAR(4000),
					@unit INT,
					@description NVARCHAR(4000),
					@O_NewId UNIQUEIDENTIFIER OUTPUT,
					@O_ErrorNumber INT OUTPUT,
					@O_ErrorSeverity INT OUTPUT,
					@O_ErrorState INT OUTPUT,
					@O_ErrorLine INT OUTPUT,
					@O_ErrorMessage NVARCHAR(2048) OUTPUT
				AS
				BEGIN
					SET NOCOUNT ON;

					DECLARE @NewId UNIQUEIDENTIFIER,
							@inventoryId INT,
							@ErrorNumber INT,
							@ErrorState TINYINT = 1,
							@ErrorMessage NVARCHAR(1024),
							@CurrentDateTime DATETIMEOFFSET = SYSDATETIMEOFFSET();

					BEGIN TRY
						SELECT @inventoryId = inventory_id
						FROM owd_inventory
						WHERE inventory_num = @sku;

						IF (@inventoryId IS NULL)
						BEGIN
							SET @ErrorNumber = 51555;
							SET @ErrorMessage = 'Adding SKU failed. The SKU does not exist in our inventory.';

							THROW @ErrorNumber, @ErrorMessage, @ErrorState;
						END;

						INSERT INTO asn_items (
							asn_fkey,
							inventory_num,
							title,
							expected,
							description,
							inventory_fkey,
							received,
							note
						)
						VALUES (
							@asnId,
							@sku,
							@title,
							@unit,
							@description,
							@inventoryId,
							0,
							''
						);

						SET @O_NewId = @NewId;
						SET @O_ErrorNumber = 0;
						SET @O_ErrorSeverity = 0;
						SET @O_ErrorState = 0;
						SET @O_ErrorLine = 0;
						SET @O_ErrorMessage = '';
					END TRY
					BEGIN CATCH
						SET @O_ErrorNumber = ERROR_NUMBER();
						SET @O_ErrorSeverity = ERROR_SEVERITY();
						SET @O_ErrorState = ERROR_STATE();
						SET @O_ErrorLine = ERROR_LINE();
						SET @O_ErrorMessage = ERROR_MESSAGE();
					END CATCH;
				END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
