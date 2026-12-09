-- CHECK FOR CORRECT DATABASE
IF (DB_NAME() = 'master')
    BEGIN; 
        THROW 55555, 'Incorrect Database', 1;
    END; 

GO

-- CREATE OR ALTER THE PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[p_portal_asn_item_create_update]
    @clientId INT                     = NULL
    , @id INT                         = NULL
    , @asnId INT                      = NULL
    , @sku NVARCHAR(255)              = NULL
    , @title NVARCHAR(255)            = NULL
    , @unit INT                       = NULL
    , @description NVARCHAR(4000)     = NULL
    , @return_json_object BIT         = 0
    , @O_ErrorNumber INT              OUTPUT
    , @O_ErrorSeverity INT            OUTPUT
    , @O_ErrorState INT               OUTPUT
    , @O_ErrorLine INT                OUTPUT
    , @O_ErrorMessage NVARCHAR(2048)  OUTPUT

AS 
    BEGIN; 
        SET NOCOUNT ON;
        
        DECLARE
            @NewId INT                      = NULL
            , @inventoryId INT              = NULL
            , @ErrorNumber INT
            , @ErrorState TINYINT           = 1
            , @ErrorMessage NVARCHAR(1024)
        ;    

        BEGIN TRY;
            IF (@id is NOT NULL)
                BEGIN;
                    IF (NOT EXISTS(SELECT id FROM dbo.asn_items WHERE id = @id))
                        BEGIN;
                            SET @ErrorNumber  = 51555;
                            SET @ErrorMessage = CONCAT('Update failed. The item does not exist. Item Id:', @id);

                            THROW @ErrorNumber, @ErrorMessage, @ErrorState;
                        END;
                    ELSE 
                        BEGIN;
                            BEGIN TRANSACTION;
    
                            UPDATE dbo.asn_items SET
                                title               = ISNULL(@title, title)
                                , expected          = ISNULL(@unit, expected)
                                , description       = ISNULL(@description, [description])
                            WHERE 
                                id = @id
                            ;

                            COMMIT TRANSACTION;
                        END;                        
                END;
            ELSE
                BEGIN;
                    IF (@sku IS NULL)
                        BEGIN;
                            SET @ErrorNumber = 51555;
                            SET @ErrorMessage = 'Adding SKU failed. SKU is a required field';
                            THROW @ErrorNumber, @ErrorMessage, @ErrorState;
                        END;
                    ELSE
                        BEGIN;
                            -- CHECK IF SKU EXISTS IN INVENTORY
                            SELECT 
                                @inventoryId = inventory_id
                            FROM 
                                dbo.owd_inventory
                            WHERE 
                                inventory_num = @sku AND
                                client_fkey = @clientId
                            ;
                            
                            IF (@inventoryId IS NULL)
                                BEGIN;
                                    SET @ErrorNumber = 51555;
                                    SET @ErrorMessage = CONCAT('Adding SKU failed. The SKU does not exist in our inventory. SKU: ', @sku);
                                    THROW @ErrorNumber, @ErrorMessage, @ErrorState;
                                END;
                            ELSE
                                BEGIN;
                                    BEGIN TRANSACTION;
                                        INSERT INTO dbo.asn_items (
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
                                    COMMIT TRANSACTION;

                                    -- SET OUTPUT PARAMETER VALUE IF SUCCESSFUL
                                    SELECT @NewId = SCOPE_IDENTITY();
                                END;
                        END;
                END;

        IF (@return_json_object = 1)
            BEGIN;
                SET @id = ISNULL(@id, @NewId);
                -- Return new record in JSON
                SELECT
                    [Id]                     = id,
                    [InventoryId]            = inventory_fkey,
                    [SKU]                    = inventory_num,
                    [Title]                  = title,
                    [Expected]               = expected,
                    [Received]               = received,
                    [Description]            = description,
                    [Notes]                  = note
                FROM 
                    dbo.asn_items
                WHERE 
                    id = @id
                FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES; 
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
