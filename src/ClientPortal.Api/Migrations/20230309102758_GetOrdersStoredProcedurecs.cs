using Microsoft.EntityFrameworkCore.Migrations;

namespace ClientPortal_API.Migrations
{
    public class GetOrdersStoredProcedure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE [dbo].[p_portal_grid_order_list_json]
                    @clientId INT,
                    @page_number INT = 1,
                    @page_size INT = 10,
                    @sort_by VARCHAR(50) = 'id',
                    @sort_direction VARCHAR(10) = 'asc'
                AS
                BEGIN;
                    SET NOCOUNT ON;

                    DECLARE
                        @fetch_offset_rows INT,
                        @total_rows INT,
                        @total_pages INT,
                        @next_page INT;

                    SET @fetch_offset_rows = ((@page_number - 1) * @page_size);

                    -- Get count of all records that match the given criteria 
                    SELECT
                        @total_rows = COUNT(owd_order.order_id)
                    FROM dbo.owd_order
                    WHERE 
                        (owd_order.client_fkey = @clientId AND owd_order.is_void = 0);

                    -- Compute total pages
                    SET @total_pages = CEILING(CAST(@total_rows AS numeric(10,2)) / CAST(@page_size AS numeric(10,2)));

                    -- Determine what the next page number is
                    IF ((@total_rows - (@page_size * @page_number)) > 0)
                    BEGIN;
                        SET @next_page = (@page_number + 1);
                    END;
                    ELSE 
                    BEGIN;
                        SET @next_page = @page_number;
                    END;

                    SELECT [items] = (
                        SELECT 
                            [orderId] = order_id,
                            [customerName] = CASE 
                                WHEN (ISNULL(bill_company_name,'.') = '.' OR ISNULL(bill_company_name,'') = '') 
                                    THEN (bill_first_name + ' ' + bill_last_name) 
                                    ELSE bill_company_name 
                            END,
                            [orderReferenceNumber] = order_refnum,
                            [orderStatus] = CASE 
                                WHEN is_backorder = 1 and o.is_void = 0 
                                    THEN ('BO (Level' + CONVERT(VARCHAR, backorder_level + 1) + ')') 
                                    ELSE order_status 
                            END,
                            [receivedDate] = ISNULL(CONVERT(VARCHAR, post_date, 107), '<B>Held</B>'),
                            [shipDate] = ISNULL(CONVERT(VARCHAR, o.shipped_on, 107), '<B>Not Shipped</B>'),
                            [orderTotal] = order_total,
                            [notes] = whse_notes,
                            [comments] = ISNULL(e.message, ''),
                            [clientId] = o.client_fkey 
                            [businessOrConsumer] = CASE 
		                        WHEN o.business_order = 0 THEN 'Consumer'
		                        ELSE 'Business'
	                        END
                        FROM 
                            owd_order o (NOLOCK) 
                        JOIN 
                            owd_order_ship_info os (NOLOCK) ON o.order_id = os.order_fkey 
                        OUTER APPLY (
                            SELECT TOP 1 message 
                            FROM order_events oe WITH (NOLOCK) 
                            WHERE oe.order_fkey = o.order_id AND oe.event_type = 1 
                            ORDER BY event_stamp DESC
                        ) e
                        WHERE 
                            client_fkey = @clientId
                            AND o.is_void = 0
                        ORDER BY 
                            actual_order_date DESC
                        OFFSET @fetch_offset_rows ROWS
                        FETCH NEXT @page_size ROWS ONLY
                        FOR JSON PATH, INCLUDE_NULL_VALUES
                    )
                    ,[currentPage] = @page_number
                    ,[pageSize] = @page_size
                    ,[nextPage] = @next_page
                    ,[totalRows] = @total_rows
                    ,[totalPages] = @total_pages
                    ,[isLastPage] = CASE
                        WHEN (@next_page > @page_number) THEN CAST (0 AS BIT)
                        ELSE CAST (1 AS BIT)
                    END
                    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES;

                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_grid_order_list_json];");
        }
    }
}