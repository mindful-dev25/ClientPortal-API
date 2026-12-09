SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CREATE OR ALTER THE PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[p_portal_asn_create_update]
    
    @id INT                              = NULL
    , @clientId INT                      = NULL 
	, @clientRef VARCHAR(255)            = NULL
	, @clientPo VARCHAR(255)             = NULL
	, @shipperName VARCHAR(255)          = NULL
	, @expectedDate DATETIME               = NULL    
	, @notes VARCHAR(MAX)                = NULL
	, @carrier VARCHAR(255)              = NULL
	, @cartonCount INT                   = NULL
	, @palletCount INT                   = NULL
	, @isAutorelease INT                 = NULL
	, @status INT                        = NULL
	, @receiveCount INT                  = NULL
	, @hasBlind INT                      = NULL
	, @facilityCode VARCHAR(255)         = NULL
	, @groupName VARCHAR(255)            = NULL
	, @hasOwdLabels INT                  = NULL
    , @createdBy VARCHAR(255)            = NULL
    , @return_json_object BIT            = 0
    , @O_NewId UNIQUEIDENTIFIER          OUTPUT
    , @O_ErrorNumber INT                 OUTPUT
    , @O_ErrorSeverity INT               OUTPUT
    , @O_ErrorState INT                  OUTPUT
    , @O_ErrorLine INT                   OUTPUT
    , @O_ErrorMessage NVARCHAR(2048)     OUTPUT

AS
    BEGIN
        SET NOCOUNT ON;

            DECLARE 
            @NewId INT
            , @ErrorNumber INT
            , @ErrorState TINYINT              = 1
            , @ErrorMessage NVARCHAR(1024)
        ;

    BEGIN TRY;
        IF (@id IS NOT NULL)
            BEGIN;
                IF (NOT EXISTS(SELECT id FROM dbo.asn WHERE id = @id))
                    BEGIN;
                        SET @ErrorNumber = 51555;
                        SET @ErrorMessage = CONCAT('Update failed. ASN does not exist. ASN Id: ', @id);

                        THROW @ErrorNumber, @ErrorMessage, @ErrorState;
                    END;
                ELSE
                    BEGIN;
                        BEGIN TRANSACTION;

                        UPDATE dbo.asn SET
                            client_ref          = ISNULL(@clientRef, client_ref)
                            ,client_po          = ISNULL(@clientPo, client_po)
                            ,shipper_name       = ISNULL(@shipperName, shipper_name)
                            ,expect_date        = ISNULL(@expectedDate, expect_date)
                            ,notes              = ISNULL(@notes, notes)
                            ,carrier            = ISNULL(@carrier, carrier)
                            ,carton_count       = ISNULL(@cartonCount, carton_count)
                            ,pallet_count       = ISNULL(@palletCount, pallet_count)
                            ,is_autorelease     = ISNULL(@isAutorelease, is_autorelease)
                            ,status             = ISNULL(@status, status)
                            ,receive_count      = ISNULL(@receiveCount, receive_count)
                            ,has_blind          = ISNULL(@hasBlind, has_blind)
                            ,facility_code      = ISNULL(@facilityCode, facility_code)
                            ,group_name         = ISNULL(@groupName, group_name)
                            ,has_owd_labels     = ISNULL(@hasOwdLabels, has_owd_labels)
                        WHERE
                            id = @id
                        ;

                        COMMIT TRANSACTION;
                    END;
            END;
        ELSE
            BEGIN;
            
                BEGIN TRANSACTION;
                -- CREATE A NEW RECORD
                INSERT INTO dbo.asn (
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
                    @clientId,
                    ISNULL(@clientRef, ''),
                    ISNULL(@clientPo, ''),
                    ISNULL(@shipperName, ''),
                    ISNULL(@expectedDate, GETDATE()),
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

                COMMIT TRANSACTION;
                
                -- SET OUTPUT PARAMETER VALUE IF SUCCESSFUL
                SELECT @NewId = SCOPE_IDENTITY();
            END;

        IF (@return_json_object = 1)
            BEGIN;
                SET @id = ISNULL(@id, @NewId);
                -- Return new record in JSON
                Execute dbo.p_portal_get_asn_by_id_json
                    @asnId = @id
                ;
                
            END;
        END TRY
        BEGIN CATCH;
            IF (@@TRANCOUNT > 0)
            BEGIN;
                ROLLBACK TRANSACTION;
            END;

            SET @O_ErrorMessage   = ERROR_MESSAGE()
            SET @O_ErrorNumber    = ERROR_NUMBER()
            SET @O_ErrorState     = ERROR_STATE()
            SET @O_ErrorSeverity  = ERROR_SEVERITY()
            SET @O_ErrorLine      = ERROR_LINE()
            
            SELECT 
                @O_ErrorMessage,
                @O_ErrorNumber,
                @O_ErrorSeverity,
                @O_ErrorLine
            ;
        END CATCH;
    END;
GO
