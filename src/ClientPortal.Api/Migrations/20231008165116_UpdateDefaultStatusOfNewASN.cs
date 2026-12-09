using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDefaultStatusOfNewASN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_create_asn]
                    @createdBy VARCHAR(255),
                    @clientFKey INT,
                    @clientRef VARCHAR(255) = NULL,
                    @clientPo VARCHAR(255) = NULL,
                    @shipperName VARCHAR(255) = NULL,
                    @expectDate DATETIME = NULL,
                    @notes VARCHAR(MAX) = NULL,
                    @carrier VARCHAR(255) = NULL,
                    @cartonCount INT = NULL,
                    @palletCount INT = NULL,
                    @isAutorelease INT = NULL,
                    @status INT = NULL,
                    @receiveCount INT = NULL,
                    @hasBlind INT = NULL,
                    @facilityCode VARCHAR(255) = NULL,
                    @groupName VARCHAR(255) = NULL,
                    @hasOwdLabels INT = NULL
                AS
                BEGIN
                    INSERT INTO OWD.dbo.asn (
                        created_by,
                        client_fkey,
                        client_ref, 
                        client_po, 
                        shipper_name, 
                        expect_date, 
                        notes, 
                        carrier, 
                        carton_count, 
                        pallet_count, 
                        is_autorelease, 
                        status, 
                        receive_count, 
                        has_blind, 
                        facility_code, 
                        group_name,
                        has_owd_labels
                    )
                    VALUES (
                        @createdBy,
                        @clientFKey,
                        ISNULL(@clientRef, ''),
                        ISNULL(@clientPo, ''),
                        ISNULL(@shipperName, ''),
                        ISNULL(@expectDate, GETDATE()),
                        ISNULL(@notes, ''),
                        ISNULL(@carrier, 'Unknown'),
                        ISNULL(@cartonCount, 0),
                        ISNULL(@palletCount, 0),
                        ISNULL(@isAutorelease, 0),
                        ISNULL(@status, 0),
                        ISNULL(@receiveCount, 0),
                        ISNULL(@hasBlind, 0),
                        ISNULL(@facilityCode, 'DC1'),
                        @groupName,
                        ISNULL(@hasOwdLabels, 0)
                    );
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_create_asn];");
        }
    }
}
