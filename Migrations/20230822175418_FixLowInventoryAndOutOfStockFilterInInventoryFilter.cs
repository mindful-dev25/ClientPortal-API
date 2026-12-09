using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class FixLowInventoryAndOutOfStockFilterInInventoryFilter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
				CREATE OR ALTER PROCEDURE [dbo].[p_portal_grid_inventory_list_json_search] @clientId INT
					,@page_number INT = 1
					,@page_size INT = 10
					,@sort_by VARCHAR(50) = 'id'
					,@sort_direction VARCHAR(10) = 'asc'
					,@sku VARCHAR(50) = NULL
					,@title VARCHAR(50) = NULL
					,@supplier_name VARCHAR(50) = NULL
					,@inventory_id INT = NULL
					,@inactive BIT = 0
					,@back_ordered BIT = NULL
					,@has_case_qty BIT = NULL
					,@count INT = NULL
					,@count_operator VARCHAR(2) = NULL
					,@low_inventory BIT = NULL
					,@out_of_stock BIT = NULL
					,@damaged BIT = NULL
				AS
				BEGIN
					SET NOCOUNT ON;

					DECLARE @fetch_offset_rows INT
						,@total_rows INT
						,@total_pages INT
						,@next_page INT;

					SET @fetch_offset_rows = ((@page_number - 1) * @page_size);

					-- Get count of all records that match the given criteria 
					SELECT @total_rows = Count(oi.inventory_id)
					FROM dbo.owd_inventory AS oi
					JOIN owd_inventory_oh oio ON oi.inventory_id = oio.inventory_fkey
					WHERE oi.client_fkey = @clientId
						AND oi.is_active = CASE 
							WHEN @inactive = 1
								THEN 0
							ELSE 1
							END
						AND (
							@supplier_name IS NULL
							OR oi.supplier LIKE '%' + @supplier_name + '%'
							)
						AND (
							@sku IS NULL
							OR oi.inventory_num = @sku
							)
						AND (
							@inventory_id IS NULL
							OR oi.inventory_id = @inventory_id
							)
						AND (
							@title IS NULL
							OR oi.description LIKE '%' + @title + '%'
							)
						AND (
							@count IS NULL
							OR @count_operator IS NULL
							OR (
								(
									@count_operator = 'eq'
									AND oio.qty_on_hand = @count
									)
								OR (
									@count_operator = 'lt'
									AND oio.qty_on_hand < @count
									)
								OR (
									@count_operator = 'gt'
									AND oio.qty_on_hand > @count
									)
								)
							)
						AND (
							@back_ordered IS NULL
							OR (
								@back_ordered = 1
								AND oio.qty_committed > 0
								)
							)
						AND (
							@has_case_qty IS NULL
							OR (
								@has_case_qty = 1
								AND oi.case_qty > 0
								)
							)
						AND (
							@out_of_stock IS NULL
							OR (
                                    (
                                        @out_of_stock = 1
                                        AND oio.qty_on_hand = 0
                                    )
                                    OR (
                                        @out_of_stock = 0
                                        AND oio.qty_on_hand > 0
                                    )
								)
							)
						AND (
							@low_inventory IS NULL
							OR (
                                    (
                                        @low_inventory = 1
                                        AND oio.qty_on_hand <= oi.qty_reorder
                                    )
                                    OR (
                                        @low_inventory = 0
                                        AND oio.qty_on_hand > oi.qty_reorder
                                    )
								)
							);

					-- Compute total pages
					SET @total_pages = CEILING(CAST(@total_rows AS NUMERIC(10, 2)) / CAST(@page_size AS NUMERIC(10, 2)));

					-- Determine what the next page number is
					IF ((@total_rows - (@page_size * @page_number)) > 0)
						SET @next_page = (@page_number + 1);
					ELSE
						SET @next_page = @page_number;

					SELECT [items] = (
							SELECT [id] = inventory_id
								,[sku] = inventory_num
								,[title] = description
								,[available] = oio.qty_on_hand
								,[backOrdered] = oio.qty_committed
								,[price] = oi.price
								,[supplier] = oi.supplier
							FROM owd_inventory oi(NOLOCK)
							JOIN owd_inventory_oh oio ON oi.inventory_id = oio.inventory_fkey
							WHERE oi.client_fkey = @clientId
								AND oi.is_active = CASE 
									WHEN @inactive = 1
										THEN 0
									ELSE 1
									END
								AND (
									@supplier_name IS NULL
									OR oi.supplier LIKE '%' + @supplier_name + '%'
									)
								AND (
									@sku IS NULL
									OR oi.inventory_num = @sku
									)
								AND (
									@title IS NULL
									OR oi.description LIKE '%' + @title + '%'
									)
								AND (
									@inventory_id IS NULL
									OR oi.inventory_id = @inventory_id
									)
								AND (
									@count IS NULL
									OR @count_operator IS NULL
									OR (
										(
											@count_operator = 'eq'
											AND oio.qty_on_hand = @count
											)
										OR (
											@count_operator = 'lt'
											AND oio.qty_on_hand < @count
											)
										OR (
											@count_operator = 'gt'
											AND oio.qty_on_hand > @count
											)
										)
									)
								AND (
									@back_ordered IS NULL
									OR (
										@back_ordered = 1
										AND oio.qty_committed > 0
										)
									)
								AND (
									@has_case_qty IS NULL
									OR (
										@has_case_qty = 1
										AND oi.case_qty > 0
										)
									)
								AND (
									@out_of_stock IS NULL
									OR (
                                            (
                                                @out_of_stock = 1
                                                AND oio.qty_on_hand = 0
                                            )
                                            OR (
                                                @out_of_stock = 0
                                                AND oio.qty_on_hand > 0
                                            )
										)
									)
								AND (
									@low_inventory IS NULL
									OR (
                                            (
                                                @low_inventory = 1
                                                AND oio.qty_on_hand <= oi.qty_reorder
                                            )
                                            OR (
                                                @low_inventory = 0
                                                AND oio.qty_on_hand > oi.qty_reorder
                                            )
										)
									)
							ORDER BY CASE 
									WHEN @sort_by = 'id'
										AND @sort_direction = 'ASC'
										THEN oi.inventory_id
									END ASC
								,CASE 
									WHEN @sort_by = 'id'
										AND @sort_direction = 'DESC'
										THEN oi.inventory_id
									END DESC
								,CASE 
									WHEN @sort_by = 'sku'
										AND @sort_direction = 'ASC'
										THEN oi.inventory_num
									END ASC
								,CASE 
									WHEN @sort_by = 'sku'
										AND @sort_direction = 'DESC'
										THEN oi.inventory_num
									END DESC
								,CASE 
									WHEN @sort_by = 'title'
										AND @sort_direction = 'ASC'
										THEN oi.description
									END ASC
								,CASE 
									WHEN @sort_by = 'title'
										AND @sort_direction = 'DESC'
										THEN oi.description
									END DESC
								,CASE 
									WHEN @sort_by = 'available'
										AND @sort_direction = 'ASC'
										THEN oio.qty_on_hand
									END ASC
								,CASE 
									WHEN @sort_by = 'available'
										AND @sort_direction = 'DESC'
										THEN oio.qty_on_hand
									END DESC
								,CASE 
									WHEN @sort_by = 'backOrdered'
										AND @sort_direction = 'ASC'
										THEN oio.qty_committed
									END ASC
								,CASE 
									WHEN @sort_by = 'backOrdered'
										AND @sort_direction = 'DESC'
										THEN oio.qty_committed
									END DESC
								,CASE 
									WHEN @sort_by = 'price'
										AND @sort_direction = 'ASC'
										THEN oi.price
									END ASC
								,CASE 
									WHEN @sort_by = 'price'
										AND @sort_direction = 'DESC'
										THEN oi.price
									END DESC
								,CASE 
									WHEN @sort_by = 'supplier'
										AND @sort_direction = 'ASC'
										THEN oi.supplier
									END ASC
								,CASE 
									WHEN @sort_by = 'supplier'
										AND @sort_direction = 'DESC'
										THEN oi.supplier
									END DESC OFFSET @fetch_offset_rows ROWS FETCH NEXT @page_size ROWS ONLY
							FOR JSON PATH
								,INCLUDE_NULL_VALUES
							)
						,[currentPage] = @page_number
						,[pageSize] = @page_size
						,[nextPage] = @next_page
						,[totalRows] = @total_rows
						,[totalPages] = @total_pages
						,[isLastPage] = CASE 
							WHEN (@next_page > @page_number)
								THEN Cast(0 AS BIT)
							ELSE Cast(1 AS BIT)
							END
					FOR JSON PATH
						,WITHOUT_ARRAY_WRAPPER
						,INCLUDE_NULL_VALUES
				END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE [dbo].[p_portal_grid_inventory_list_json_search]");
        }
    }
}
