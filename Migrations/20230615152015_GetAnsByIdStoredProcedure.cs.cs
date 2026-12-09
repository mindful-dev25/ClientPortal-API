using Microsoft.EntityFrameworkCore.Migrations;

namespace ClientPortal_API.Migrations
{
    public class GetAsnByIdStoredProcedure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[p_portal_get_asn_by_id_json]
					@asnId int
				AS
				BEGIN
	
					SELECT
										a.client_fkey AS ClientFKey,
										a.id AS 'ASNId',
										a.client_ref as 'ASNReference'
									INTO #TMPAsn
									FROM 
										OWD.dbo.asn a
									join OWD.dbo.asn_items
									left outer join OWD.dbo.vw_orili_shippedbydate on
										invId = inventory_fkey on
										asn_fkey = a.id
					
									WHERE 
										a.id = @asnId
					
					SELECT
										a.id AS 'ASNId',
										asn_items.inventory_num AS 'SKU',
										asn_items.title AS Title,
										inventory_fkey AS 'InventoryId',
										asn_items.expected AS Expected,
										ISNULL(received, 0) AS 'Received', 	
										a.carrier AS Carrier,
										expect_date AS ExpectDate,
										facility_code AS FacilityCode,
										a.status AS Status
									INTO #TMPAsnItems
									FROM 
										OWD.dbo.asn a
									join OWD.dbo.asn_items
									left outer join OWD.dbo.vw_orili_shippedbydate on
										invId = inventory_fkey on
										asn_fkey = a.id
					
									WHERE 
										a.id = @asnId

					DECLARE @JSON varchar(max) = (Select ClientFKey, asn.ASNId, asn.ASNReference, SKU, Title, InventoryId, Status, FacilityCode, ExpectDate, Expected, Received, Carrier  from #TMPAsn asn JOIN #TMPAsnItems items ON asn.ASNId = items.ASNId
						GROUP BY
					ClientFKey, asn.ASNId, asn.ASNReference, SKU, Title, InventoryId, Status, FacilityCode, ExpectDate, Expected, Received, Carrier

					FOR JSON AUTO, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES)

					SELECT @JSON

					DROP TABLE #TMPAsn
					DROP TABLE #TMPAsnItems
				END
			GO
			"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_get_asn_by_id_json];");
        }
    }
}