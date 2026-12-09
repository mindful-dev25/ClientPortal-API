-- CHECK FOR CORRECT DATABASE
IF (DB_NAME() = 'master')
    BEGIN; 
        THROW 55555, 'Incorrect Database', 1;
    END; 

GO

-- CREATE OR ALTER THE PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[p_portal_asn_clone]
    
    @id INT                              
    , @isBlind BIT                       = 0
    , @createdBy VARCHAR(255)            = NULL
    , @return_json_object BIT            = 0
    , @O_NewId INT                       OUTPUT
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
        IF (NOT EXISTS(SELECT id FROM dbo.asn WHERE id = @id))
            BEGIN;
                SET @ErrorNumber = 51555;
                SET @ErrorMessage = CONCAT('Cloning failed. ASN does not exist. ASN Id: ', @id);

                THROW @ErrorNumber, @ErrorMessage, @ErrorState;
            END;
        ELSE
            BEGIN;
                BEGIN TRANSACTION;
                    INSERT INTO OWD.dbo.asn (
                        client_ref
                        ,client_po
                        ,client_fkey
                        ,shipper_name
                        ,expect_date
                        ,notes
                        ,carrier
                        ,carton_count
                        ,pallet_count
                        ,is_autorelease
                        ,STATUS
                        ,created_date
                        ,created_by
                        ,last_receive_date
                        ,receive_count
                        ,has_blind
                        ,facility_code
                        ,group_name
                        ,has_owd_labels
                        ,is_active
                        )
                    SELECT client_ref
                        ,client_po
                        ,client_fkey
                        ,shipper_name
                        ,expect_date
                        ,notes
                        ,carrier
                        ,carton_count
                        ,pallet_count
                        ,is_autorelease
                        ,STATUS
                        ,GETDATE()
                        ,@createdBy
                        ,last_receive_date
                        ,receive_count
                        ,has_blind
                        ,facility_code
                        ,group_name
                        ,has_owd_labels
                        ,1
                    FROM 
                        OWD.dbo.asn
                    WHERE 
                        id = @id;

                    SET @NewId = SCOPE_IDENTITY();

                    IF (@isBlind = 0 AND @NewId IS NOT NULL)
                        INSERT INTO OWD.dbo.asn_items (
                            inventory_fkey
                            ,inventory_num
                            ,title
                            ,description
                            ,expected
                            ,note
                            ,asn_fkey
                            ,is_blind
                            ,received
                            )
                        SELECT inventory_fkey
                            ,inventory_num
                            ,title
                            ,description
                            ,expected
                            ,note
                            ,@NewId
                            ,is_blind
                            ,0
                        FROM OWD.dbo.asn_items
                        WHERE asn_fkey = @id;
                COMMIT TRANSACTION;
            END;
        IF (@return_json_object = 1)
            BEGIN;
                -- Return new record in JSON
                Execute dbo.p_portal_get_asn_by_id_json
                    @asnId = @NewId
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