using Microsoft.EntityFrameworkCore.Migrations;

namespace ClientPortal_API.Migrations
{
    public class GetAsnGridSearchStoredProcedure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[p_portal_grid_asn_list_json_search]
            @clientId INT
            , @page_number int = 1
            , @page_size int = 10
            , @status int = NULL -- 0, 1, 3, 4
            , @client_reference varchar(50) = NULL
            , @client_po varchar(50) = NULL
            , @internal_reference varchar(50) = NULL
            , @shipper_name varchar(50) = NULL
            , @expected_date DATE = NULL
            , @sku varchar(50) = NULL
            , @item_title varchar(50) = NULL
            , @notes varchar(50) = NULL
            , @sort_by varchar(50) = 'id'
            , @sort_direction varchar(10) = 'asc'
            , @facility_code varchar(120) = NULL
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
                    @total_rows = COUNT(a.id)
                FROM dbo.asn a
                    JOIN asn_status as2
                        ON a.status = as2.status_id
                    WHERE
                        a.client_fkey = @clientId
			            AND ((as2.status_id = CASE WHEN @status IS NULL THEN 0 ELSE @status END)
			            OR (as2.status_id = CASE WHEN @status IS NULL THEN 2 ELSE @status END))
                        AND ((@client_reference IS NULL) OR (client_ref LIKE '%' + @client_reference + '%'))
                        AND ((@client_po IS NULL) OR (client_po LIKE '%' + @client_po + '%'))
                        AND ((@internal_reference IS NULL) OR ( CAST(a.id AS varchar(2)) LIKE '%' + @internal_reference + '%'))
                        AND ((@shipper_name IS NULL) OR (shipper_name LIKE '%' + @shipper_name+ '%'))
                        AND ((@expected_date IS NULL) OR (expect_date = @expected_date))
                        AND ((@sku IS NULL) OR EXISTS (SELECT 1 FROM asn_items WHERE asn_fkey = a.id AND inventory_num LIKE '%' + @sku + '%'))
                        AND ((@item_title IS NULL) OR EXISTS (SELECT 1 FROM asn_items WHERE asn_fkey = a.id AND title LIKE '%' + @item_title + '%'))
                        AND (@notes IS NULL OR a.notes LIKE '%' + @notes + '%')
			            AND ((@facility_code IS NULL) OR (ISNULL(a.facility_code, 'DC1') = @facility_code))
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
                                [internalReference] = a.id,
                                [shipperName] = shipper_name,
                                [expectedDate] = CAST(expect_date AS DATE),
                                [stockRelease] = CASE WHEN is_autorelease = 1 THEN 'Auto' ELSE 'Manual' END,
                                [lastReceivedDate] = (SELECT TOP 1 CAST(end_timestamp AS DATE) as end_timestamp FROM receive WHERE asn_fkey = a.id ORDER BY end_timestamp DESC),
                                [pendingReceiveCount] = (SELECT COUNT(receive.id) FROM receive WHERE asn_fkey = a.id AND is_posted = 0),        
                                [skuCount] = (SELECT COUNT(DISTINCT(inventory_fkey)) FROM asn_items WHERE asn_fkey = a.id),
                                [clientId] = a.client_fkey,
					            facility_code
                                FROM dbo.asn a
                                    JOIN asn_status as2
                                        ON a.status = as2.status_id
                                WHERE
                                    a.client_fkey = @clientId
						            AND ((as2.status_id = CASE WHEN @status IS NULL THEN 0 ELSE @status END)
						            OR (as2.status_id = CASE WHEN @status IS NULL THEN 2 ELSE @status END))
                                    AND ((as2.status_id = CASE WHEN @status IS NULL THEN 0 ELSE @status END)
						            OR (as2.status_id = CASE WHEN @status IS NULL THEN 2 ELSE @status END))
                                    AND ((@client_reference IS NULL) OR (client_ref LIKE '%' + @client_reference + '%'))
                                    AND ((@client_po IS NULL) OR (client_po LIKE '%' + @client_po + '%'))
                                    AND ((@internal_reference IS NULL) OR ( CAST(a.id AS varchar(2)) LIKE '%' + @internal_reference + '%'))
                                    AND ((@shipper_name IS NULL) OR (shipper_name LIKE '%' + @shipper_name+ '%'))
                                    AND ((@expected_date IS NULL) OR (expect_date = @expected_date))
                                    AND ((@sku IS NULL) OR EXISTS (SELECT 1 FROM asn_items WHERE asn_fkey = a.id AND inventory_num LIKE '%' + @sku + '%'))
						            AND ((@item_title IS NULL) OR EXISTS (SELECT 1 FROM asn_items WHERE asn_fkey = a.id AND title LIKE '%' + @item_title + '%'))
                                    AND (@notes IS NULL OR a.notes LIKE '%' + @notes + '%')
						            AND ((@facility_code IS NULL) OR (ISNULL(a.facility_code, 'DC1') = @facility_code))
                                GROUP BY facility_code , a.id, a.client_ref, a.client_po, a.shipper_name, as2.name, a.expect_date, a.is_autorelease, a.client_fkey
                                ORDER BY
                                    CASE WHEN @sort_by = 'id' AND @sort_direction = 'ASC' THEN a.id END ASC,
                                    CASE WHEN @sort_by = 'id' AND @sort_direction = 'DESC' THEN a.id END DESC,
                                    CASE WHEN @sort_by = 'status' AND @sort_direction = 'ASC' THEN as2.name END ASC,
                                    CASE WHEN @sort_by = 'status' AND @sort_direction = 'DESC' THEN as2.name END DESC,
                                    CASE WHEN @sort_by = 'clientReference' AND @sort_direction = 'ASC' THEN client_ref END ASC,
                                    CASE WHEN @sort_by = 'clientReference' AND @sort_direction = 'DESC' THEN client_ref END DESC,
                                    CASE WHEN @sort_by = 'clientPurchaseOrder' AND @sort_direction = 'ASC' THEN client_po END ASC,
                                    CASE WHEN @sort_by = 'clientPurchaseOrder' AND @sort_direction = 'DESC' THEN client_po END DESC,
                                    CASE WHEN @sort_by = 'internalReference' AND @sort_direction = 'ASC' THEN a.id END ASC,
                                    CASE WHEN @sort_by = 'internalReference' AND @sort_direction = 'DESC' THEN a.id END DESC,
                                    CASE WHEN @sort_by = 'shipperName' AND @sort_direction = 'ASC' THEN shipper_name END ASC,
                                    CASE WHEN @sort_by = 'shipperName' AND @sort_direction = 'DESC' THEN shipper_name END DESC,
                                    CASE WHEN @sort_by = 'expectedDate' AND @sort_direction = 'ASC' THEN expect_date END ASC,
                                    CASE WHEN @sort_by = 'expectedDate' AND @sort_direction = 'DESC' THEN expect_date END DESC,
                                    CASE WHEN @sort_by = 'stockRelease' AND @sort_direction = 'ASC' THEN is_autorelease END ASC,
                                    CASE WHEN @sort_by = 'stockRelease' AND @sort_direction = 'DESC' THEN is_autorelease END DESC,
                                    CASE WHEN @sort_by = 'lastReceivedDate' AND @sort_direction = 'ASC' THEN (SELECT TOP 1 CAST(end_timestamp AS DATE) as end_timestamp FROM receive WHERE asn_fkey = a.id ORDER BY end_timestamp DESC) END ASC,
                                    CASE WHEN @sort_by = 'lastReceivedDate' AND @sort_direction = 'DESC' THEN (SELECT TOP 1 CAST(end_timestamp AS DATE) as end_timestamp FROM receive WHERE asn_fkey = a.id ORDER BY end_timestamp DESC) END DESC,
                                    CASE WHEN @sort_by = 'pendingReceiveCount' AND @sort_direction = 'ASC' THEN  (SELECT COUNT(receive.id) FROM receive WHERE asn_fkey = a.id AND is_posted = 0) END ASC,
                                    CASE WHEN @sort_by = 'pendingReceiveCount' AND @sort_direction = 'DESC' THEN  (SELECT COUNT(receive.id) FROM receive WHERE asn_fkey = a.id AND is_posted = 0) END DESC,
                                    CASE WHEN @sort_by = 'skuCount' AND @sort_direction = 'ASC' THEN (SELECT COUNT(DISTINCT(inventory_fkey)) FROM asn_items WHERE asn_fkey = a.id) END ASC,
                                    CASE WHEN @sort_by = 'skuCount' AND @sort_direction = 'DESC' THEN (SELECT COUNT(DISTINCT(inventory_fkey)) FROM asn_items WHERE asn_fkey = a.id) END DESC
                                OFFSET @fetch_offset_rows ROWS
                                FETCH NEXT @page_size ROWS ONLY
                                For JSON PATH, INCLUDE_NULL_VALUES
                            )
                    ,[currentPage] = @page_number
                    ,[pageSize] = @page_size
                    ,[nextPage] = @next_page
                    ,[totalRows] = @total_rows
                    ,[totalPages] = @total_pages
                    ,[isLastPage] = Case
                        When (@next_page > @page_number) Then Cast (0 As bit)
                        Else Cast (1 As bit)
                End
                FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES
            END;
            GO
			"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_grid_asn_list_json_search];");
        }
    }
}