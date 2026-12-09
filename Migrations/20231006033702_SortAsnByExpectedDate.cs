using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class SortAsnByExpectedDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
				CREATE OR ALTER PROCEDURE [dbo].[p_portal_grid_asn_list_json_search] @clientId INT
					,@page_number INT = 1
					,@page_size INT = 10
					,@status INT = NULL -- 0, 1, 3, 4
					,@client_reference VARCHAR(50) = NULL
					,@client_po VARCHAR(50) = NULL
					,@internal_reference INT = NULL
					,@shipper_name VARCHAR(50) = NULL
					,@expected_date DATE = NULL
					,@sku VARCHAR(50) = NULL
					,@item_title VARCHAR(50) = NULL
					,@notes VARCHAR(50) = NULL
					,@sort_by VARCHAR(50) = 'expectedDate'
					,@sort_direction VARCHAR(10) = 'desc'
					,@facility_code VARCHAR(120) = NULL
				AS
				BEGIN
					SET NOCOUNT ON;

					DECLARE @fetch_offset_rows INT
						,@total_rows INT
						,@total_pages INT
						,@next_page INT;

					SET @fetch_offset_rows = ((@page_number - 1) * @page_size);

					CREATE TABLE #SkuFiltered (asn_fkey INT);

					IF (
							@sku IS NOT NULL
							OR @item_title IS NOT NULL
							)
						INSERT INTO #SkuFiltered (asn_fkey)
						SELECT DISTINCT asn_fkey
						FROM asn_items
						WHERE (
								@sku IS NULL
								OR inventory_num LIKE '%' + @sku + '%'
								)
							AND (
								@item_title IS NULL
								OR title LIKE '%' + @item_title + '%'
								);

					--Get count of all records that match the given criteria
					SELECT @total_rows = COUNT(a.id)
					FROM dbo.asn a
					LEFT JOIN asn_status as2 ON a.STATUS = as2.status_id
					LEFT JOIN #SkuFiltered ON a.id = #SkuFiltered.asn_fkey
					WHERE a.client_fkey = @clientId
						AND (
							@status IS NULL
							OR as2.status_id = @status
							)
						AND (
							(@client_reference IS NULL)
							OR (client_ref LIKE '%' + @client_reference + '%')
							)
						AND (
							(@client_po IS NULL)
							OR (client_po LIKE '%' + @client_po + '%')
							)
						AND (
							(@internal_reference IS NULL)
							OR (a.id = @internal_reference)
							)
						AND (
							(@shipper_name IS NULL)
							OR (shipper_name LIKE '%' + @shipper_name + '%')
							)
						AND (
							(@expected_date IS NULL)
							OR (expect_date = @expected_date)
							)
						AND (
							(
								@sku IS NULL
								AND @item_title IS NULL
								)
							OR #SkuFiltered.asn_fkey IS NOT NULL
							)
						AND (
							@notes IS NULL
							OR a.notes LIKE '%' + @notes + '%'
							)
						AND (
							(@facility_code IS NULL)
							OR a.facility_code = @facility_code
							);

					-- Compute total pages
					SET @total_pages = CEILING(CAST(@total_rows AS NUMERIC(10, 2)) / CAST(@page_size AS NUMERIC(10, 2)));

					-- Determine what the next page number is
					IF ((@total_rows - (@page_size * @page_number)) > 0)
						SET @next_page = (@page_number + 1);
					ELSE
						SET @next_page = @page_number;

					SELECT [items] = (
							SELECT [id] = a.id
								,[status] = as2.name
								,[clientReference] = client_ref
								,[clientPurchaseOrder] = client_po
								,[internalReference] = a.id
								,[shipperName] = shipper_name
								,[expectedDate] = CAST(expect_date AS DATE)
								,[stockRelease] = CASE 
									WHEN is_autorelease = 1
										THEN 'Auto'
									ELSE 'Manual'
									END
								,[lastReceivedDate] = (
									SELECT TOP 1 CAST(end_timestamp AS DATE) AS end_timestamp
									FROM receive
									WHERE asn_fkey = a.id
									ORDER BY end_timestamp DESC
									)
								,[pendingReceiveCount] = (
									SELECT COUNT(receive.id)
									FROM receive
									WHERE asn_fkey = a.id
										AND is_posted = 0
									)
								,[skuCount] = (
									SELECT COUNT(DISTINCT (inventory_fkey))
									FROM asn_items
									WHERE asn_fkey = a.id
									)
								,[clientId] = a.client_fkey
								,facility_code
							FROM dbo.asn a
							LEFT JOIN asn_status as2 ON a.STATUS = as2.status_id
							LEFT JOIN #SkuFiltered ON a.id = #SkuFiltered.asn_fkey
							WHERE a.client_fkey = @clientId
								AND (
									@status IS NULL
									OR as2.status_id = @status
									)
								AND (
									(@client_reference IS NULL)
									OR (client_ref LIKE '%' + @client_reference + '%')
									)
								AND (
									(@client_po IS NULL)
									OR (client_po LIKE '%' + @client_po + '%')
									)
								AND (
									(@internal_reference IS NULL)
									OR (a.id = @internal_reference)
									)
								AND (
									(@shipper_name IS NULL)
									OR (shipper_name LIKE '%' + @shipper_name + '%')
									)
								AND (
									(@expected_date IS NULL)
									OR (expect_date = @expected_date)
									)
								AND (
									(
										@sku IS NULL
										AND @item_title IS NULL
										)
									OR #SkuFiltered.asn_fkey IS NOT NULL
									)
								AND (
									@notes IS NULL
									OR a.notes LIKE '%' + @notes + '%'
									)
								AND (
									(@facility_code IS NULL)
									OR a.facility_code = @facility_code
									)
							GROUP BY facility_code
								,a.id
								,a.client_ref
								,a.client_po
								,a.shipper_name
								,as2.name
								,a.expect_date
								,a.is_autorelease
								,a.client_fkey
							ORDER BY CASE 
									WHEN @sort_by = 'id'
										AND @sort_direction = 'ASC'
										THEN a.id
									END ASC
								,CASE 
									WHEN @sort_by = 'id'
										AND @sort_direction = 'DESC'
										THEN a.id
									END DESC
								,CASE 
									WHEN @sort_by = 'status'
										AND @sort_direction = 'ASC'
										THEN as2.name
									END ASC
								,CASE 
									WHEN @sort_by = 'status'
										AND @sort_direction = 'DESC'
										THEN as2.name
									END DESC
								,CASE 
									WHEN @sort_by = 'clientReference'
										AND @sort_direction = 'ASC'
										THEN client_ref
									END ASC
								,CASE 
									WHEN @sort_by = 'clientReference'
										AND @sort_direction = 'DESC'
										THEN client_ref
									END DESC
								,CASE 
									WHEN @sort_by = 'clientPurchaseOrder'
										AND @sort_direction = 'ASC'
										THEN client_po
									END ASC
								,CASE 
									WHEN @sort_by = 'clientPurchaseOrder'
										AND @sort_direction = 'DESC'
										THEN client_po
									END DESC
								,CASE 
									WHEN @sort_by = 'internalReference'
										AND @sort_direction = 'ASC'
										THEN a.id
									END ASC
								,CASE 
									WHEN @sort_by = 'internalReference'
										AND @sort_direction = 'DESC'
										THEN a.id
									END DESC
								,CASE 
									WHEN @sort_by = 'shipperName'
										AND @sort_direction = 'ASC'
										THEN shipper_name
									END ASC
								,CASE 
									WHEN @sort_by = 'shipperName'
										AND @sort_direction = 'DESC'
										THEN shipper_name
									END DESC
								,CASE 
									WHEN @sort_by = 'expectedDate'
										AND @sort_direction = 'ASC'
										THEN expect_date
									END ASC
								,CASE 
									WHEN @sort_by = 'expectedDate'
										AND @sort_direction = 'DESC'
										THEN expect_date
									END DESC
								,CASE 
									WHEN @sort_by = 'stockRelease'
										AND @sort_direction = 'ASC'
										THEN is_autorelease
									END ASC
								,CASE 
									WHEN @sort_by = 'stockRelease'
										AND @sort_direction = 'DESC'
										THEN is_autorelease
									END DESC
								,CASE 
									WHEN @sort_by = 'lastReceivedDate'
										AND @sort_direction = 'ASC'
										THEN (
												SELECT TOP 1 CAST(end_timestamp AS DATE) AS end_timestamp
												FROM receive
												WHERE asn_fkey = a.id
												ORDER BY end_timestamp DESC
												)
									END ASC
								,CASE 
									WHEN @sort_by = 'lastReceivedDate'
										AND @sort_direction = 'DESC'
										THEN (
												SELECT TOP 1 CAST(end_timestamp AS DATE) AS end_timestamp
												FROM receive
												WHERE asn_fkey = a.id
												ORDER BY end_timestamp DESC
												)
									END DESC
								,CASE 
									WHEN @sort_by = 'pendingReceiveCount'
										AND @sort_direction = 'ASC'
										THEN (
												SELECT COUNT(receive.id)
												FROM receive
												WHERE asn_fkey = a.id
													AND is_posted = 0
												)
									END ASC
								,CASE 
									WHEN @sort_by = 'pendingReceiveCount'
										AND @sort_direction = 'DESC'
										THEN (
												SELECT COUNT(receive.id)
												FROM receive
												WHERE asn_fkey = a.id
													AND is_posted = 0
												)
									END DESC
								,CASE 
									WHEN @sort_by = 'skuCount'
										AND @sort_direction = 'ASC'
										THEN (
												SELECT COUNT(DISTINCT (inventory_fkey))
												FROM asn_items
												WHERE asn_fkey = a.id
												)
									END ASC
								,CASE 
									WHEN @sort_by = 'skuCount'
										AND @sort_direction = 'DESC'
										THEN (
												SELECT COUNT(DISTINCT (inventory_fkey))
												FROM asn_items
												WHERE asn_fkey = a.id
												)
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

					DROP TABLE #SkuFiltered;
				END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
