using Microsoft.EntityFrameworkCore.Migrations;

namespace ClientPortal_API.Migrations
{
    public class GetAsnsStoredProcedure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE   PROCEDURE [dbo].[p_portal_grid_asn_list_json]

@clientId INT
, @page_number int                      = 1
, @page_size int                        = 10
, @sort_by varchar(50)                  = 'id' 
, @sort_direction varchar(10)           = 'asc'    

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
		@total_rows = Count(asn.id)
	FROM dbo.asn
	WHERE 
		(asn.client_fkey = @clientId)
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
						[id] = a.id,
						[status] = as2.name, 
						[clientReference] = client_ref,
						[clientPurchaseOrder] = client_po,
						[internalReference] = id,
						[shipperName] = shipper_name,
						[expectedDate] = CAST(expect_date AS DATE),
						[stockRelease] = CASE WHEN is_autorelease = 1 THEN 'Auto' ELSE 'Manual' END,
						[lastReceivedDate] = (SELECT TOP 1 CAST(end_timestamp AS DATE) FROM receive WHERE asn_fkey = a.id ORDER BY end_timestamp DESC),
						[pendingReceiveCount] = (SELECT COUNT(id) FROM receive WHERE asn_fkey = a.id AND is_posted = 0),
						[skuCount] = (SELECT COUNT(DISTINCT(inventory_fkey)) FROM asn_items WHERE asn_fkey = a.id),
						[clientId] = a.client_fkey
					FROM asn a
					JOIN asn_status as2
						ON a.status = as2.status_id 
					WHERE client_fkey = @clientId
					ORDER BY id
					OFFSET @fetch_offset_rows ROWS
					FETCH NEXT @page_size ROWS ONLY
					For JSON PATH, INCLUDE_NULL_VALUES
				)
						,[currentPage] = @page_number
		,[pageSize]    = @page_size
		,[nextPage]    = @next_page
		,[totalRows]   = @total_rows
		,[totalPages]  = @total_pages
		,[isLastPage]  = Case
							When (@next_page > @page_number) Then Cast (0 As bit)
							Else Cast (1 As bit)
						 End
		FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES
		
END;
"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_grid_asn_list_json];");
        }
    }
}