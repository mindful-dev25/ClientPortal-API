using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreFiltersToAsnList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
				CREATE OR ALTER PROCEDURE [dbo].[p_portal_grid_asn_list_json] @clientId INT
					,@page_number INT = 1
					,@page_size INT = 10
					,@sort_by VARCHAR(50) = 'id'
					,@sort_direction VARCHAR(10) = 'asc'
					,@status INT = NULL
					,@client_reference VARCHAR(50) = NULL
					,@client_po VARCHAR(50) = NULL
					,@internal_reference VARCHAR(50) = NULL
					,@shipper_name VARCHAR(50) = NULL
					,@expect_date DATE = NULL
					,@sku VARCHAR(50) = NULL
					,@item_title VARCHAR(50) = NULL
					,@notes VARCHAR(50) = NULL
					,@facility_code VARCHAR(50) = NULL
				AS
				BEGIN
					SET NOCOUNT ON;

					DECLARE @fetch_offset_rows INT
						,@total_rows INT
						,@total_pages INT
						,@next_page INT;

					SET @fetch_offset_rows = ((@page_number - 1) * @page_size);

					--Get count of all records that match the given criteria 
					SELECT @total_rows = Count(asn.id)
					FROM dbo.asn
					WHERE (asn.client_fkey = @clientId)
						AND (@status = NULL OR @status = asn.status)
						AND (@client_reference = NULL OR @client_reference = asn.client_ref)
						AND (@client_po = NULL OR @client_po = asn.client_po)
						AND (@internal_reference = NULL OR @internal_reference = asn.id)
						AND (@shipper_name = NULL OR @shipper_name = asn.shipper_name)
						AND (@expect_date = NULL OR CAST(@expect_date AS DATE) = CAST(asn.expect_date AS DATE))
						AND (@notes = NULL OR asn.notes LIKE '%' + @notes + '%')
						AND (@facility_code = NULL OR @facility_code = asn.facility_code);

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
								,[internalReference] = id
								,[shipperName] = shipper_name
								,[expectedDate] = CAST(expect_date AS DATE)
								,[stockRelease] = CASE 
									WHEN is_autorelease = 1
										THEN 'Auto'
									ELSE 'Manual'
									END
								,[lastReceivedDate] = (
									SELECT TOP 1 CAST(end_timestamp AS DATE)
									FROM receive
									WHERE asn_fkey = a.id
									ORDER BY end_timestamp DESC
									)
								,[pendingReceiveCount] = (
									SELECT COUNT(id)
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
							FROM asn a
							JOIN asn_status as2 ON a.STATUS = as2.status_id
							WHERE client_fkey = @clientId
							ORDER BY id OFFSET @fetch_offset_rows ROWS FETCH NEXT @page_size ROWS ONLY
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
			migrationBuilder.Sql("DROP PROCEDURE [dbo].[p_portal_grid_asn_list_json]");
        }
    }
}
