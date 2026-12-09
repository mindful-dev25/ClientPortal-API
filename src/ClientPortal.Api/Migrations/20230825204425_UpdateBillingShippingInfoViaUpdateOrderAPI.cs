using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBillingShippingInfoViaUpdateOrderAPI : Migration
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
                    @avsOveride INT = 0,
                    @shipAccount VARCHAR(255) = NULL,
                    @billingFirstName VARCHAR(255) = NULL,
                    @billingLastName VARCHAR(255) = NULL,
                    @billingCompany VARCHAR(255) = NULL,
                    @billingAddress1 VARCHAR(255) = NULL,
                    @billingAddress2 VARCHAR(255) = NULL,
                    @billingCity VARCHAR(255) = NULL,
                    @billingState VARCHAR(255) = NULL,
                    @billingZip VARCHAR(255) = NULL,
                    @billingCountry VARCHAR(255) = NULL,
                    @billingPhone VARCHAR(255) = NULL,
                    @billingEmail VARCHAR(255) = NULL,
                    @shippingFirstName VARCHAR(255) = NULL,
                    @shippingLastName VARCHAR(255) = NULL,
                    @shippingCompanyName VARCHAR(255) = NULL,
                    @shippingAddress1 VARCHAR(255) = NULL,
                    @shippingAddress2 VARCHAR(255) = NULL,
                    @shippingCity VARCHAR(255) = NULL,
                    @shippingState VARCHAR(255) = NULL,
                    @shippingZip VARCHAR(255) = NULL,
                    @shippingCountry VARCHAR(255) = NULL,
                    @shippingPhone VARCHAR(255) = NULL,
                    @shippingEmail VARCHAR(255) = NULL                    
                AS
                BEGIN
                    -- Update fields in order_ship_info2
                    UPDATE OWD.dbo.order_ship_info2
                    SET aes_itn = ISNULL(@aesItn, aes_itn)
                    WHERE order_fkey = @orderId;
                    -- Update fields in owd_order
                    UPDATE OWD.dbo.owd_order
                    SET no_customs_account = @dutyAndTaxes,
                        bill_first_name = @billingFirstName,
                        bill_last_name = @billingLastName,
                        bill_company_name = @billingCompany,
                        bill_address_one = @billingAddress1,
                        bill_address_two = @billingAddress2,
                        bill_city = @billingCity,
                        bill_state = @billingState,
                        bill_zip = @billingZip,
                        bill_country = @billingCountry,
                        bill_phone_num = @billingPhone,
                        bill_email_address = @billingEmail
                    WHERE order_id = @orderId;
                    -- Update fields in owd_order_ship_info
                    UPDATE OWD.dbo.owd_order_ship_info
                    SET carr_service = ISNULL(@carrier, carr_service),
                        carr_freight_terms = ISNULL(@shipPaymentType, carr_freight_terms),
                        declared_value = @declaredValue,
                        ss_saturday = @requestSaturdayDelivery,
                        ss_proof_delivery = @requestSignatureConfirmation,
                        avs_overide = @avsOveride,
                        third_party_refnum = @shipAccount,
                        ship_first_name = @shippingFirstName,
                        ship_last_name = @shippingLastName,
                        ship_company_name = @shippingCompanyName,
                        ship_address_one = @shippingAddress1,
                        ship_address_two = @shippingAddress2,
                        ship_city = @shippingCity,
                        ship_state = @shippingState,
                        ship_zip = @shippingZip,
                        ship_country = @shippingCountry,
                        ship_phone_num = @shippingPhone,
                        ship_email_address = @shippingEmail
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
