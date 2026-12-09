-- CHECK FOR CORRECT DATABASE
IF (DB_NAME() = 'master')
    BEGIN; 
        THROW 55555, 'Incorrect Database', 1;
    END; 

GO

-- CREATE OR ALTER THE PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[p_portal_asn_item_delete]

    @id INT
    , @O_ErrorNumber INT                        OUTPUT 
    , @O_ErrorSeverity INT                      OUTPUT
    , @O_ErrorState INT                         OUTPUT 
    , @O_ErrorLine INT                          OUTPUT
    , @O_ErrorMessage NVARCHAR(2048)            OUTPUT

AS 
    BEGIN;
        DECLARE
            @ErrorNumber INT
            , @ErrorState TINYINT               = 1
            , @ErrorMessage NVARCHAR(1024) 
        ;

        BEGIN TRY;
            IF (NOT EXISTS (SELECT id FROM dbo.asn_items WHERE id = @id))
                BEGIN
                    SET @ErrorNumber = 51555;
                    SET @ErrorMessage = CONCAT('Failed to delete Item. Item does not exist. Item Id: ', @id);

                    THROW @ErrorNumber, @ErrorMessage, @ErrorState;
               END
            
            BEGIN TRANSACTION;
                
                DELETE FROM dbo.asn_items
                WHERE
                    id = @id
                ;
                
            COMMIT TRANSACTION;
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
