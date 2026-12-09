using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class FixGetInventoryList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_grid_inventory_list_json_search]
                    @clientId INT,
                    @page_number int = 1,
                    @page_size int = 10,
                    @sort_by varchar(50) = 'id',
                    @sort_direction varchar(10) = 'asc',
                    @inactive BIT = 0,
                    @back_ordered BIT = NULL,
                    @has_case_qty BIT = NULL,
                    @count INT = NULL,
                    @countOperator VARCHAR(2) = NULL
                AS
                BEGIN;
                    SET NOCOUNT ON;

                    DECLARE @fetch_offset_rows int,
                            @total_rows int,
                            @total_pages int,
                            @next_page int;

                    SET @fetch_offset_rows = ((@page_number - 1) * @page_size);

                    -- Get count of all records that match the given criteria 
                    SELECT @total_rows = Count(oi.inventory_id)
                    FROM dbo.owd_inventory as oi
                        JOIN owd_inventory_oh oio
                            ON oi.inventory_id = oio.inventory_fkey
                    WHERE oi.client_fkey = @clientId
                          AND oi.is_active = CASE
                                                 WHEN @inactive = 1 THEN
                                                     0
                                                 ELSE
                                                     1
                                             END
                          AND (
                                  @count IS NULL
                                  OR (
                                         (
                                             @countOperator = 'eq'
                                             AND oio.qty_on_hand = @count
                                         )
                                         OR (
                                                @countOperator = 'lt'
                                                AND oio.qty_on_hand < @count
                                            )
                                         OR (
                                                @countOperator = 'gt'
                                                AND oio.qty_on_hand > @count
                                            )
                                     )
                              )
                          AND (
                                  @back_ordered IS NULL
                                  OR oio.qty_committed > 0
                              )
                          AND (
                                  @has_case_qty IS NULL
                                  OR oi.case_qty > 0
                              );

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
                               SELECT [id] = inventory_id,
                                      [sku] = inventory_num,
                                      [title] = description,
                                      [available] = oio.qty_on_hand,
                                      [backOrdered] = oio.qty_committed,
                                      [price] = oi.price,
                                      [supplier] = oi.supplier
                               FROM owd_inventory oi (NOLOCK)
                                   JOIN owd_inventory_oh oio
                                       ON oi.inventory_id = oio.inventory_fkey
                               WHERE oi.client_fkey = @clientId
                                     AND oi.is_active = CASE
                                                            WHEN @inactive = 1 THEN
                                                                0
                                                            ELSE
                                                                1
                                                        END
                                     AND (
                                             @count IS NULL
                                             OR (
                                                    (
                                                        @countOperator = 'eq'
                                                        AND oio.qty_on_hand = @count
                                                    )
                                                    OR (
                                                           @countOperator = 'lt'
                                                           AND oio.qty_on_hand < @count
                                                       )
                                                    OR (
                                                           @countOperator = 'gt'
                                                           AND oio.qty_on_hand > @count
                                                       )
                                                )
                                         )
                                     AND (
                                             @back_ordered IS NULL
                                             OR oio.qty_committed > 0
                                         )
                                     AND (
                                             @has_case_qty IS NULL
                                             OR oi.case_qty > 0
                                         )
                               ORDER BY CASE
                                            WHEN @sort_by = 'id'
                                                 AND @sort_direction = 'ASC' THEN
                                                oi.inventory_id
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'id'
                                                 AND @sort_direction = 'DESC' THEN
                                                oi.inventory_id
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'sku'
                                                 AND @sort_direction = 'ASC' THEN
                                                oi.inventory_num
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'sku'
                                                 AND @sort_direction = 'DESC' THEN
                                                oi.inventory_num
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'title'
                                                 AND @sort_direction = 'ASC' THEN
                                                oi.description
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'title'
                                                 AND @sort_direction = 'DESC' THEN
                                                oi.description
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'available'
                                                 AND @sort_direction = 'ASC' THEN
                                                oio.qty_on_hand
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'available'
                                                 AND @sort_direction = 'DESC' THEN
                                                oio.qty_on_hand
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'backOrdered'
                                                 AND @sort_direction = 'ASC' THEN
                                                oio.qty_committed
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'backOrdered'
                                                 AND @sort_direction = 'DESC' THEN
                                                oio.qty_committed
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'price'
                                                 AND @sort_direction = 'ASC' THEN
                                                oi.price
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'price'
                                                 AND @sort_direction = 'DESC' THEN
                                                oi.price
                                        END DESC,
                                        CASE
                                            WHEN @sort_by = 'supplier'
                                                 AND @sort_direction = 'ASC' THEN
                                                oi.supplier
                                        END ASC,
                                        CASE
                                            WHEN @sort_by = 'supplier'
                                                 AND @sort_direction = 'DESC' THEN
                                                oi.supplier
                                        END DESC OFFSET @fetch_offset_rows ROWS FETCH NEXT @page_size ROWS ONLY
                               For JSON PATH, INCLUDE_NULL_VALUES
                           ),
                           [currentPage] = @page_number,
                           [pageSize] = @page_size,
                           [nextPage] = @next_page,
                           [totalRows] = @total_rows,
                           [totalPages] = @total_pages,
                           [isLastPage] = CASE
                                              WHEN (@next_page > @page_number) THEN
                                                  Cast(0 As bit)
                                              ELSE
                                                  Cast(1 As bit)
                                          END
                    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_grid_inventory_list_json_search];");
        }
    }
}
