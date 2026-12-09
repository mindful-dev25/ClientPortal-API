using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class CreateNewAsn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_create_asn]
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
                        @clientRef,
                        @clientPo,
                        @shipperName,
                        @expectDate,
                        @notes,
                        @carrier,
                        @cartonCount,
                        @palletCount,
                        @isAutorelease,
                        @status,
                        @receiveCount,
                        @hasBlind,
                        @facilityCode,
                        @groupName,
                        @hasOwdLabels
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
