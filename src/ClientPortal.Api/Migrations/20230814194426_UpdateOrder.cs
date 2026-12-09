using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_update_order_by_id]
                    @orderId INT,
                    @carrier VARCHAR(255) = NULL,
                    @shipPaymentType VARCHAR(255) = NULL,
                    @declaredValue INT = 0,
                    @aesItn VARCHAR(255) = NULL,
                    @dutyAndTaxes INT = NULL,
                    @requestSaturdayDelivery INT = 0,
                    @requestSignatureConfirmation INT = 0,
                    @avsOveride INT = 0
                AS
                BEGIN
                    -- Update fields in order_ship_info2
                    UPDATE OWD.dbo.order_ship_info2
                    SET aes_itn = ISNULL(@aesItn, aes_itn)
                    WHERE order_fkey = @orderId;
                    -- Update fields in owd_order
                    UPDATE OWD.dbo.owd_order
                    SET no_customs_account = @dutyAndTaxes
                    WHERE order_id = @orderId;
                    -- Update fields in owd_order_ship_info
                    UPDATE OWD.dbo.owd_order_ship_info
                    SET carr_service = ISNULL(@carrier, carr_service),
                        carr_freight_terms = ISNULL(@shipPaymentType, carr_freight_terms),
                        declared_value = @declaredValue,
                        ss_saturday = @requestSaturdayDelivery,
                        ss_proof_delivery = @requestSignatureConfirmation,
                        avs_overide = @avsOveride
                    WHERE order_fkey = @orderId;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_update_order_by_id];");
        }
    }
}
