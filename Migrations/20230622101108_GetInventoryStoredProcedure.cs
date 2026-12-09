
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public class GetInventoryStoredProcedure1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[p_portal_grid_inventory_list_json_search]
			@clientId INT
			, @page_number int                      = 1
			, @page_size int                        = 10
			, @sort_by varchar(50)                  = 'id' 
			, @sort_direction varchar(10)           = 'asc'
			, @sku varchar(50)                      = NULL
			, @title varchar(50)                    = NULL
			, @supplier_name varchar(50)            = NULL
			, @inventory_id int                     = NULL
			, @active bit                           = NULL
			, @case_quantity int                    = NULL
			, @backOrdered bit                      = NULL
			, @hasCaseQty bit                       = NULL

			AS
				BEGIN;
					SET NOCOUNT ON;

					DECLARE
						@fetch_offset_rows int 
						, @total_rows int 
						, @total_pages int 
						, @next_page int 
					;

					SET @fetch_offset_rows = ((@page_number - 1) * @page_size);

					--Get count of all records that match the given criteria 
				SELECT
					@total_rows = Count(i.inventory_id)
				FROM dbo.owd_inventory i
				JOIN dbo.owd_inventory_oh oio on 
				i.inventory_id = oio.inventory_fkey
				WHERE 
					(i.client_fkey = @clientId)
					AND (@sku IS NULL or inventory_num LIKE '%' + @sku + '%')
					AND (@title is NULL or description LIKE '%' + @title + '%')
					AND (@supplier_name is NULL or supplier LIKE '%' + @supplier_name + '%')
					AND (@inventory_id is NULL or inventory_id = @inventory_id)
					AND (@active is NULL or is_active = @active)
					AND ((CASE WHEN oio.qty_on_hand = 0 THEN 1 ELSE 0 END) = (CASE WHEN @backOrdered IS NULL THEN (CASE WHEN oio.qty_on_hand = 0 THEN 1 ELSE 0 END) ELSE @backOrdered END))
					AND ((CASE WHEN case_qty > 0 THEN 1 ELSE 0 END) = (CASE WHEN @case_quantity IS NULL THEN (CASE WHEN case_qty > 0 THEN 1 ELSE 0 END) ELSE @case_quantity END))
				;

				-- Compute total pages
				SET @total_pages = CEILING(CAST(@total_rows AS numeric(10,2))/CAST(@page_size AS numeric(10,2)));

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
									[id] = inventory_id,
									[sku] = inventory_num, 
									[title] = description,
									[available] = oio.qty_on_hand, 
									[backOrdered] = oio.qty_committed,
									[price] = oi.price,
									[supplier] = oi.supplier  
								FROM owd_inventory oi (NOLOCK) 
								JOIN owd_inventory_oh oio 
									ON oi.inventory_id = oio.inventory_fkey 
								WHERE client_fkey = @clientId
									AND (@sku IS NULL or inventory_num LIKE '%' + @sku + '%')
									AND (@title is NULL or description LIKE '%' + @title + '%')
									AND (@supplier_name is NULL or supplier LIKE '%' + @supplier_name + '%')
									AND (@inventory_id is NULL or inventory_id = @inventory_id)
									AND (@active is NULL or is_active = @active)
									AND ((CASE WHEN oio.qty_on_hand = 0 THEN 1 ELSE 0 END) = (CASE WHEN @backOrdered IS NULL THEN (CASE WHEN oio.qty_on_hand = 0 THEN 1 ELSE 0 END) ELSE @backOrdered END))
									AND ((CASE WHEN case_qty > 0 THEN 1 ELSE 0 END) = (CASE WHEN @case_quantity IS NULL THEN (CASE WHEN case_qty > 0 THEN 1 ELSE 0 END) ELSE @case_quantity END))
								ORDER BY
									CASE WHEN @sort_by = 'id' AND @sort_direction = 'ASC' THEN oi.inventory_id END ASC,
									CASE WHEN @sort_by = 'id' AND @sort_direction = 'DESC' THEN oi.inventory_id END DESC,
									CASE WHEN @sort_by = 'sku' AND @sort_direction = 'ASC' THEN oi.inventory_num END ASC,
									CASE WHEN @sort_by = 'sku' AND @sort_direction = 'DESC' THEN oi.inventory_num END DESC,
									CASE WHEN @sort_by = 'title' AND @sort_direction = 'ASC' THEN oi.description END ASC,
									CASE WHEN @sort_by = 'title' AND @sort_direction = 'DESC' THEN oi.description END DESC,
									CASE WHEN @sort_by = 'available' AND @sort_direction = 'ASC' THEN oio.qty_on_hand END ASC,
									CASE WHEN @sort_by = 'available' AND @sort_direction = 'DESC' THEN oio.qty_on_hand END DESC,
									CASE WHEN @sort_by = 'backOrdered' AND @sort_direction = 'ASC' THEN oio.qty_committed END ASC,
									CASE WHEN @sort_by = 'backOrdered' AND @sort_direction = 'DESC' THEN oio.qty_committed END DESC,
									CASE WHEN @sort_by = 'price' AND @sort_direction = 'ASC' THEN oi.price END ASC,
									CASE WHEN @sort_by = 'price' AND @sort_direction = 'DESC' THEN oi.price END DESC,
									CASE WHEN @sort_by = 'supplier' AND @sort_direction = 'ASC' THEN oi.supplier END ASC,
									CASE WHEN @sort_by = 'supplier' AND @sort_direction = 'DESC' THEN oi.supplier END DESC
								OFFSET @fetch_offset_rows ROWS
								FETCH NEXT @page_size ROWS ONLY
								For JSON PATH, INCLUDE_NULL_VALUES
							)
					,[currentPage] = @page_number
					,[pageSize]    = @page_size
					,[nextPage]    = @next_page
					,[totalRows]   = @total_rows
					,[totalPages]  = @total_pages
					,[isLastPage]  = CASE
										WHEN (@next_page > @page_number) THEN Cast (0 As bit)
										ELSE Cast (1 As bit)
									 END
					FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES
			END;
			GO
"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_grid_inventory_list_json_search];");
        }
    }
}
