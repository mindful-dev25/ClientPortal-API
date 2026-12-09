-- CHECK FOR CORRECT DATABASE
IF (DB_NAME() = 'master')
    BEGIN; 
        THROW 55555, 'Incorrect Database', 1;
    END; 

GO

-- CREATE OR ALTER THE PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[p_portal_create_asn_item] 
    @asnId INT
    , @sku NVARCHAR(255)
    , @title NVARCHAR(255)
    , @unit INT
    , @description NVARCHAR(4000)     = NULL
    , @notes NVARCHAR(4000)           = NULL
    , @O_ErrorNumber INT              OUTPUT
    , @O_ErrorSeverity INT            OUTPUT
    , @O_ErrorState INT               OUTPUT
    , @O_ErrorLine INT                OUTPUT
    , @O_ErrorMessage NVARCHAR(2048)  OUTPUT

AS 
    BEGIN;
        SET NOCOUNT ON;
        
        DECLARE 
            @inventoryId INT                = NULL
            , @ErrorNumber INT
            , @ErrorState TINYINT           = 1
            , @ErrorMessage NVARCHAR(1024)
        ;    

        BEGIN TRY;
            IF (@sku IS NOT NULL)
                BEGIN;
                    -- CHECK IF SKU EXISTS IN INVENTORY
                    SELECT @inventoryId = inventory_id
                    FROM owd_inventory
                    WHERE inventory_num = @sku;

                    IF (@inventoryId IS NULL)
                        BEGIN;
                            SET @ErrorNumber = 51555;
                            SET @ErrorMessage = CONCAT('Adding SKU failed. The SKU does not exist in our inventory. SKU: ', @sku);
                            THROW @ErrorNumber, @ErrorMessage, @ErrorState;
                        END;
                    ELSE
                        BEGIN;
                            BEGIN TRANSACTION;
                                INSERT INTO asn_items (
                                    asn_fkey
                                    ,inventory_num
                                    ,title
                                    ,expected
                                    ,description
                                    ,inventory_fkey
                                    ,received
                                    ,note
                                )
                                VALUES (
                                    @asnId
                                    ,@sku
                                    ,@title
                                    ,@unit
                                    ,@description
                                    ,@inventoryId
                                    ,0
                                    ,@notes
                                );   
                            COMMIT TRANSACTION;
                        END;
                END;
            ELSE
                BEGIN;
                    SET @ErrorNumber = 51555;
                    SET @ErrorMessage = 'Adding SKU failed. SKU is a required field';
                    THROW @ErrorNumber, @ErrorMessage, @ErrorState;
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
                @O_ErrorMessage
                ,@O_ErrorNumber
                ,@O_ErrorSeverity
                ,@O_ErrorLine
            ;
        END CATCH;
    END;