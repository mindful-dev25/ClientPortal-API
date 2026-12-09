using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class GetOrdersListUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_grid_order_list_json]
                    @clientId INT,
                    @page_number int = 1,
                    @page_size int = 10,
                    @order_reference varchar(50) = NULL,
                    @is_held bit = NULL,
                    @is_shipped bit = NULL,
                    @is_void bit = NULL,
                    @customer_name varchar(100) = NULL,
                    @customer_email varchar(100) = NULL,
                    @customer_state varchar(100) = NULL,
                    @company_name varchar(100) = NULL,
                    @sku varchar(50) = NULL,
                    @po_number varchar(50) = NULL,
                    @group_name varchar(50) = NULL,
                    @internal_reference varchar(50) = NULL,
                    @tracking_number varchar(50) = NULL,
                    @created_start_date datetime = NULL,
                    @created_end_date datetime = NULL,
                    @shipped_start_date datetime = NULL,
                    @shipped_end_date datetime = NULL,
                    @sort_by varchar(50) = 'orderId',
                    @sort_direction varchar(10) = 'desc',
                    @is_back_order bit = NULL,
                    @facility varchar(10) = NULL
                AS
                BEGIN;
                    SET NOCOUNT ON;

                    DECLARE @fetch_offset_rows int,
                            @total_rows int,
                            @total_pages int,
                            @next_page int;

                    SET @fetch_offset_rows = ((@page_number - 1) * @page_size);

                    --Get count of all records that match the given criteria
                    SELECT
                        @total_rows = Count(o.order_id)
                    FROM owd_order o (NOLOCK) 
					JOIN owd_order_ship_info os (NOLOCK) ON o.order_id = os.order_fkey
                    WHERE client_fkey = @clientId
                    AND ((@order_reference IS NULL) OR (o.order_refnum = @order_reference))
					AND ((@is_held IS NULL) OR (@is_held = 0 AND o.order_status != 'On Hold') OR (@is_held = 1 AND o.order_status = 'On Hold'))
					AND ((@is_shipped IS NULL) OR (@is_shipped = 0 AND o.order_status != 'Shipped') OR (@is_shipped = 1 AND o.order_status = 'Shipped'))
					AND ((@is_void IS NULL) OR (o.is_void = @is_void))
					AND ((@customer_name IS NULL) OR (o.bill_last_name = @customer_name) OR (o.bill_first_name = @customer_name) OR (os.ship_last_name = @customer_name) OR (os.ship_first_name = @customer_name))
					AND ((@sku IS NULL) OR EXISTS(SELECT 1 FROM owd_line_item WHERE owd_line_item.order_fkey = o.order_id AND owd_line_item.inventory_num = @sku))
					AND ((@po_number IS NULL) OR (o.po_num = @po_number))
					AND ((@group_name IS NULL) OR (o.group_name = @group_name))
					AND ((@internal_reference IS NULL) OR (o.order_num = @internal_reference))
					AND ((@tracking_number IS NULL) OR EXISTS(SELECT 1 FROM owd_order_track WHERE owd_order_track.order_fkey = o.order_id AND owd_order_track.tracking_no = @tracking_number))
					AND ((@created_start_date IS NULL AND o.actual_order_date >= DATEADD(month, -1, GETDATE())) OR (o.actual_order_date >= @created_start_date))
					AND ((@created_end_date IS NULL AND o.actual_order_date <= GETDATE()) OR (o.actual_order_date <= @created_end_date))
					AND ((@shipped_start_date IS NULL) OR (o.shipped_on >= @shipped_start_date))
					AND ((@shipped_end_date IS NULL) OR (o.shipped_on <= @shipped_end_date))
					AND ((CASE WHEN order_status like 'Backorder%' THEN 1 ELSE 0 END) = (CASE WHEN @is_back_order IS NOT NULL THEN @is_back_order ELSE (CASE WHEN order_status like 'Backorder%' THEN 1 ELSE 0 END) END))
					AND ((@facility IS NULL) OR (ISNULL(o.facility_code, 'DC1') = @facility)) 
                    AND ((@customer_email IS NULL) OR (o.bill_email_address = @customer_email)) 
                    AND ((@customer_state IS NULL) OR (o.bill_state = @customer_state)) 
                    AND ((@company_name IS NULL) OR (o.bill_company_name = @company_name))
					;

                    -- Compute total pages
                    SET @total_pages = CEILING(CAST(@total_rows AS numeric(10, 2)) / CAST(@page_size AS numeric(10, 2)));

                    -- Determine what the next page number is
                    IF ((@total_rows - (@page_size * @page_number)) > 0)
                    BEGIN;
                        SET @next_page = (@page_number + 1);
                   END;
                    ELSE
                    BEGIN;
                        SET @next_page = @page_number;
                    END;

                    SELECT [items] =
                           (
                               SELECT [orderId] = order_id,
                                      [customerName] = CASE
                                                           WHEN
                                                           (
                                                               ISNULL(bill_company_name, '.') = '.'
                                                               OR ISNULL(bill_company_name, '') = ''
                                                           ) THEN
                                      (bill_first_name + ' ' + bill_last_name)
                                                           ELSE
                                                               bill_company_name
                                                       END,
                                      [orderReferenceNumber] = order_refnum,
                                      [orderStatus] = CASE
                                                          WHEN is_backorder = 1
                                                               and o.is_void = 0 THEN
                                      ('BO (Level' + CONVERT(varchar, backorder_level + 1) + ')')
                                                          ELSE
                                                              order_status
                                                      END,
                                      [receivedDate] = CAST(post_date AS Date),
                                      [shipDate] = CAST(o.shipped_on AS DATE),
                                      [orderTotal] = order_total,
                                      [notes] = whse_notes,
                                      [comments] = CAST(ISNULL(e.message, '') AS NVARCHAR(4000)),
                                      [clientId] = o.client_fkey,
                                      [businessOrConsumer] = CASE
                                                                 WHEN o.business_order = 0 THEN
                                                                     'Consumer'
                                                                 ELSE
                                                                     'Business'
                                                             END
                               FROM owd_order o (NOLOCK)
                                   JOIN owd_order_ship_info os (NOLOCK)
                                       ON o.order_id = os.order_fkey
                                   OUTER APPLY
                               (
                                   SELECT TOP 1
                                       message
                                   FROM order_events oe WITH (NOLOCK)
                                   WHERE oe.order_fkey = o.order_id
                                         AND oe.event_type = 1
                                   ORDER BY event_stamp DESC
                               ) e
                               WHERE client_fkey = @clientId
                                     AND (
                                             (@order_reference IS NULL)
                                             OR (o.order_refnum = @order_reference)
                                         )
                                     AND (
                                             (@is_held IS NULL)
                                             OR (
                                                    @is_held = 0
                                                    AND o.order_status != 'On Hold'
                                                )
                                             OR (
                                                    @is_held = 1
                                                    AND o.order_status = 'On Hold'
                                                )
                                         )
                                     AND (
                                             (@is_shipped IS NULL)
                                             OR (
                                                    @is_shipped = 0
                                                    AND o.order_status != 'Shipped'
                                                )
                                             OR (
                                                    @is_shipped = 1
                                                    AND o.order_status = 'Shipped'
                                                )
                                         )
                                     AND (
                                             (@is_void IS NULL)
                                             OR (o.is_void = @is_void)
                                         )
                                     AND (
                                             (@customer_name IS NULL)
                                             OR (o.bill_last_name = @customer_name)
                                             OR (o.bill_first_name = @customer_name)
                                             OR (os.ship_last_name = @customer_name)
                                             OR (os.ship_first_name = @customer_name)
                                         )
                                     AND (
                                             (@sku IS NULL)
                                             OR EXISTS
                               (
                                   SELECT 1
                                   FROM owd_line_item
                                   WHERE owd_line_item.order_fkey = o.order_id
                                         AND owd_line_item.inventory_num = @sku
                               )
                                         )
                                     AND (
                                             (@po_number IS NULL)
                                             OR (o.po_num = @po_number)
                                         )
                                     AND (
                                             (@group_name IS NULL)
                                             OR (o.group_name = @group_name)
                                         )
                                     AND (
                                             (@internal_reference IS NULL)
                                             OR (o.order_num = @internal_reference)
                                         )
                                     AND (
                                             (@tracking_number IS NULL)
                                             OR EXISTS
                               (
                                   SELECT 1
                                   FROM owd_order_track
                                   WHERE owd_order_track.order_fkey = o.order_id
                                         AND owd_order_track.tracking_no = @tracking_number
                               )
                                         )
                                     AND (
                                             (
                                                 @created_start_date IS NULL
                                                 AND o.actual_order_date >= DATEADD(month, -1, GETDATE())
                                             )
                                             OR (o.actual_order_date >= @created_start_date)
                                         )
                                     AND (
                                             (
                                                 @created_end_date IS NULL
                                                 AND o.actual_order_date <= GETDATE()
                                             )
                                             OR (o.actual_order_date <= @created_end_date)
                                         )
                                     AND (
                                            (@shipped_start_date IS NULL)
                                             OR (o.shipped_on >= @shipped_start_date)
                                         )
                                     AND (
                                             (@shipped_end_date IS NULL)
                                             OR (o.shipped_on <= @shipped_end_date)
                                         )
                                     AND ((CASE
                                               WHEN order_status like 'Backorder%' THEN
                                                   1
                                               ELSE
                                                   0
                                           END
                                          ) = (CASE
                                                   WHEN @is_back_order IS NOT NULL THEN
                                                       @is_back_order
                                                   ELSE
                                   (CASE
                                        WHEN order_status like 'Backorder%' THEN
                                            1
                                        ELSE
                                            0
                                    END
                                   )
                                               END
                                              )
                                         )
                                     AND (
                                             (@facility IS NULL)
                                             OR (ISNULL(o.facility_code, 'DC1') = @facility)
                                         )
                                    AND ((@customer_email IS NULL) OR (o.bill_email_address = @customer_email)) 
                                    AND ((@customer_state IS NULL) OR (o.bill_state = @customer_state)) 
                                    AND ((@company_name IS NULL) OR (o.bill_company_name = @company_name))
                               ORDER BY CASE
                                            WHEN @sort_by = 'orderId'
                                                 AND @sort_direction = 'ASC' THEN
                                                order_id
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'orderId'
                                                 AND @sort_direction = 'DESC' THEN
                                                order_id
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'customerName'
                                                 AND @sort_direction = 'ASC' THEN
                                                CASE
                                                    WHEN
                                                    (
                                                        ISNULL(bill_company_name, '.') = '.'
                                                        OR ISNULL(bill_company_name, '') = ''
                                                    ) THEN
                                        (bill_first_name + ' ' + bill_last_name)
                                                    ELSE
                                                        bill_company_name
                                                END
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'customerName'
                                                 AND @sort_direction = 'DESC' THEN
                                                CASE
                                                    WHEN
                                                    (
                                                        ISNULL(bill_company_name, '.') = '.'
                                                        OR ISNULL(bill_company_name, '') = ''
                                                    ) THEN
                                        (bill_first_name + ' ' + bill_last_name)
                                                    ELSE
                                                        bill_company_name
                                                END
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'orderReferenceNumber'
                                                 AND @sort_direction = 'ASC' THEN
                                                order_refnum
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'orderReferenceNumber'
                                                 AND @sort_direction = 'DESC' THEN
                                                order_refnum
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'orderStatus'
                                                 AND @sort_direction = 'ASC' THEN
                                                CASE
                                                    WHEN is_backorder = 1
                                                         and o.is_void = 0 THEN
                                        ('BO (Level' + CONVERT(varchar, backorder_level + 1) + ')')
                                                    ELSE
                                                        order_status
                                                END
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'orderStatus'
                                                 AND @sort_direction = 'DESC' THEN
                                                CASE
                                                    WHEN is_backorder = 1
                                                         and o.is_void = 0 THEN
                                        ('BO (Level' + CONVERT(varchar, backorder_level + 1) + ')')
                                                    ELSE
                                                        order_status
                                                END
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'receivedDate'
                                                 AND @sort_direction = 'ASC' THEN
                                                CAST(post_date AS Date)
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'receivedDate'
                                                 AND @sort_direction = 'DESC' THEN
                                                CAST(post_date AS Date)
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'shipDate'
                                                 AND @sort_direction = 'ASC' THEN
                                                CAST(o.shipped_on AS DATE)
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'shipDate'
                                                 AND @sort_direction = 'DESC' THEN
                                                CAST(o.shipped_on AS DATE)
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'orderTotal'
                                                 AND @sort_direction = 'ASC' THEN
                                                order_total
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'orderTotal'
                                                 AND @sort_direction = 'DESC' THEN
                                                order_total
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'notes'
                                                 AND @sort_direction = 'ASC' THEN
                                                whse_notes
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'notes'
                                                 AND @sort_direction = 'DESC' THEN
                                                whse_notes
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'comments'
                                                 AND @sort_direction = 'ASC' THEN
                                                [comments]
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'comments'
                                                 AND @sort_direction = 'DESC' THEN
                                                [comments]
                                        END DESC OFFSET @fetch_offset_rows ROWS FETCH NEXT @page_size ROWS ONLY
                               For JSON PATH, INCLUDE_NULL_VALUES
                           ),
                           [currentPage] = @page_number,
                           [pageSize] = @page_size,
                           [nextPage] = @next_page,
                           [totalRows] = @total_rows,
                           [totalPages] = @total_pages,
                           [isLastPage] = Case
                                              When (@next_page > @page_number) Then
                                                  Cast(0 As bit)
                                              Else
                                                  Cast(1 As bit)
                                          End
                    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES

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
