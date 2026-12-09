-- CHECK FOR CORRECT DATABASE
IF (DB_NAME() = 'master')
    BEGIN; 
        THROW 55555, 'Incorrect Database', 1;
    END; 

GO

-- CREATE OR ALTER THE PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[p_portal_order_update]
        @orderId INT,
        @carrier VARCHAR(255)                  = NULL,
        @shipPaymentType VARCHAR(255)          = NULL,
        @declaredValue INT                     = 0,
        @aesItn VARCHAR(255)                   = NULL,
        @dutyAndTaxes INT                      = NULL,
        @requestSaturdayDelivery INT           = 0,
        @requestSignatureConfirmation INT      = 0,
        @avsOveride INT                        = 0,
        @shipAccount VARCHAR(255)              = NULL,
        @billingFirstName VARCHAR(255)         = NULL,
        @billingLastName VARCHAR(255)          = NULL,
        @billingCompany VARCHAR(255)           = NULL,
        @billingAddress1 VARCHAR(255)          = NULL,
        @billingAddress2 VARCHAR(255)          = NULL,
        @billingCity VARCHAR(255)              = NULL,
        @billingState VARCHAR(255)             = NULL,
        @billingZip VARCHAR(255)               = NULL,
        @billingCountry VARCHAR(255)           = NULL,
        @billingPhone VARCHAR(255)             = NULL,
        @billingEmail VARCHAR(255)             = NULL,
        @shippingFirstName VARCHAR(255)        = NULL,
        @shippingLastName VARCHAR(255)         = NULL,
        @shippingCompanyName VARCHAR(255)      = NULL,
        @shippingAddress1 VARCHAR(255)         = NULL,
        @shippingAddress2 VARCHAR(255)         = NULL,
        @shippingCity VARCHAR(255)             = NULL,
        @shippingState VARCHAR(255)            = NULL,
        @shippingZip VARCHAR(255)              = NULL,
        @shippingCountry VARCHAR(255)          = NULL,
        @shippingPhone VARCHAR(255)            = NULL,
        @shippingEmail VARCHAR(255)            = NULL,
        @return_json_object BIT                = 0,
        @O_NewId UNIQUEIDENTIFIER              OUTPUT,
        @O_ErrorNumber INT                     OUTPUT,
        @O_ErrorSeverity INT                   OUTPUT,
        @O_ErrorState INT                      OUTPUT,
        @O_ErrorLine INT                       OUTPUT,
        @O_ErrorMessage NVARCHAR(2048)         OUTPUT                   
    AS
    BEGIN
        SET NOCOUNT ON;

        DECLARE
            @NewId INT
            , @ErrorNumber INT
            , @ErrorState TINYINT           = 1
            , @ErrorMessage NVARCHAR(1024)
        ;

        BEGIN TRY;
            IF (NOT EXISTS(SELECT order_id FROM dbo.owd_order WHERE order_id = @orderId))
                BEGIN;
                    SET @ErrorNumber = 51555;
                    SET @ErrorMessage = CONCAT('Update failed. Order does not exist. Order Id: ', @orderId);

                    THROW @ErrorNumber, @ErrorMessage, @ErrorState;
                END;
            ELSE
                BEGIN;
                    BEGIN TRANSACTION;
                        -- Update fields in order_ship_info2
                        UPDATE OWD.dbo.order_ship_info2
                        SET aes_itn = ISNULL(@aesItn, aes_itn)
                        WHERE order_fkey = @orderId;
                        -- Update fields in owd_order
                        UPDATE OWD.dbo.owd_order
                        SET no_customs_account = ISNULL(@dutyAndTaxes, no_customs_account),
                            bill_first_name = ISNULL(@billingFirstName, bill_first_name),
                            bill_last_name = ISNULL(@billingLastName, bill_last_name),
                            bill_company_name = ISNULL(@billingCompany, bill_company_name),
                            bill_address_one = ISNULL(@billingAddress1, bill_address_one),
                            bill_address_two = ISNULL(@billingAddress2, bill_address_two),
                            bill_city = ISNULL(@billingCity, bill_city),
                            bill_state = ISNULL(@billingState, bill_state),
                            bill_zip = ISNULL(@billingZip, bill_zip),
                            bill_country = ISNULL(@billingCountry, bill_country),
                            bill_phone_num = ISNULL(@billingPhone, bill_phone_num),
                            bill_email_address = ISNULL(@billingEmail, bill_email_address)
                        WHERE order_id = @orderId;
                        -- Update fields in owd_order_ship_info
                        UPDATE OWD.dbo.owd_order_ship_info
                        SET carr_service = ISNULL(@carrier, carr_service),
                            carr_freight_terms = ISNULL(@shipPaymentType, carr_freight_terms),
                            declared_value = ISNULL(@declaredValue, declared_value),
                            ss_saturday = ISNULL(@requestSaturdayDelivery, ss_saturday),
                            ss_proof_delivery = ISNULL(@requestSignatureConfirmation, ss_proof_delivery),
                            avs_overide = ISNULL(@avsOveride, avs_overide),
                            third_party_refnum = ISNULL(@shipAccount, third_party_refnum),
                            ship_first_name = ISNULL(@shippingFirstName, ship_first_name),
                            ship_last_name = ISNULL(@shippingLastName, ship_last_name),
                            ship_company_name = ISNULL(@shippingCompanyName, ship_company_name),
                            ship_address_one = ISNULL(@shippingAddress1, ship_address_one),
                            ship_address_two = ISNULL(@shippingAddress2, ship_address_two),
                            ship_city = ISNULL(@shippingCity, ship_city),
                            ship_state = ISNULL(@shippingState, ship_state),
                            ship_zip = ISNULL(@shippingZip, ship_zip),
                            ship_country = ISNULL(@shippingCountry, ship_country),
                            ship_phone_num = ISNULL(@shippingPhone, ship_phone_num),
                            ship_email_address = ISNULL(@shippingEmail, ship_email_address)
                        WHERE order_fkey = @orderId;
                    COMMIT TRANSACTION;
                
                END;
                
                IF (@return_json_object = 1)
                    BEGIN;
                        -- Return updated record in JSON
                        Execute dbo.p_portal_get_order_by_id_json
                                @orderId
                    END;
        END TRY
        
        BEGIN CATCH
            IF (@@TRANCOUNT > 0)
                BEGIN;
                    ROLLBACK TRANSACTION;
                END;

            -- SET OUTPUT PARAMETERS
            SET @O_ErrorNumber    = ERROR_NUMBER();
            SET @O_ErrorSeverity  = ERROR_SEVERITY();
            SET @O_ErrorState     = ERROR_STATE();
            SET @O_ErrorLine      = ERROR_LINE();
            SET @O_ErrorMessage   = ERROR_MESSAGE();
        END CATCH;
    END
GO
