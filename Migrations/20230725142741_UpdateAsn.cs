using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAsn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_update_asn_by_id]
                    @asnId INT,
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
                    UPDATE OWD.dbo.asn
                    SET client_ref = ISNULL(@clientRef, client_ref),
                        client_po = ISNULL(@clientPo, client_po),
                        shipper_name = ISNULL(@shipperName, shipper_name),
                        expect_date = ISNULL(@expectDate, expect_date),
                        notes = ISNULL(@notes, notes),
                        carrier = ISNULL(@carrier, carrier),
                        carton_count = ISNULL(@cartonCount, carton_count),
                        pallet_count = ISNULL(@palletCount, pallet_count),
                        is_autorelease = ISNULL(@isAutorelease, is_autorelease),
                        status = ISNULL(@status, status),
                        receive_count = ISNULL(@receiveCount, receive_count),
                        has_blind = ISNULL(@hasBlind, has_blind),
                        facility_code = ISNULL(@facilityCode, facility_code),
                        group_name = ISNULL(@groupName, group_name),
                        has_owd_labels = ISNULL(@hasOwdLabels, has_owd_labels)
                    WHERE id = @asnId
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_update_asn_by_id];");
        }
    }
}
