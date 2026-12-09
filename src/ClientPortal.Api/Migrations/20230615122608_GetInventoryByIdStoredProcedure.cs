using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public class GetInventoryByIdStoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER Procedure [dbo].[p_portal_get_inventory_by_id_json]
			@inventoryId int
			AS
				BEGIN;
				  SELECT
						inventory_id                                AS 'InventoryID',
						client_fkey                                 AS 'ClientID',
						company_name                                AS 'ClientName',
						0                                           AS 'isInternal',
						inventory_num                               AS 'SKU',
						mfr_part_num                                AS 'Supplier',
						description                                 AS 'Title',
						keyword                                     AS 'Keywords',
						ISNULL(price, 0.00)							AS 'RetailPrice',
						notes                                       AS 'Notes',
						OWD.dbo.owd_inventory.is_active             AS 'IsActive',
						ISNULL(qty_reorder, 0)                      AS 'AlertStockLevel',
						OWD.dbo.owd_inventory.created_date          AS 'Created',
						OWD.dbo.owd_inventory.modified_date         AS 'LastModified',
						item_color                                  AS 'Color',
						item_size                                   AS 'Size',
						ISNULL(supp_cost, 0.00)						AS 'SupplierCost',
						harm_code                                   AS 'SupplierSKU' ,
						ISNULL(weight_lbs, 0.00)                    AS 'Pounds',
						customs_desc                                AS 'CustomsDesc',
						ISNULL(customs_value, 0.00)					AS 'CustomsValue',
						upc_code                                    AS 'UPSBarcode',
						isbn_code                                   AS 'ISBNBarcode',
						ISNULL(qty_on_hand,0)                       AS 'QtyAvailable',
						group_name                                  AS 'GroupCode',
						OWD.dbo.owd_inventory.default_facility_code AS 'DefaultFacilityCode',
						ISNULL(case_qty, 0)                         AS 'CaseQty',
						is_bulky_pick                               AS 'BulkyPick',
						is_bulky_pack                               AS 'BulkyPack',
						is_owd_dimensions                           AS 'OWDDimensions',
						ISNULL(i_length, 0.00)                      AS 'Length',
						ISNULL(i_width, 0.00)                       AS 'Width',
						ISNULL(i_height, 0.00)                      AS 'Height',
						ISNULL(cubic_feet, 0.00)                    AS 'CubicFeet',
						ISNULL(documents_only, 0)					AS 'containsDocumentOnly',
						description,
						ISNULL(qty_reorder, 0)						AS 'reorderAt',
						catalog_url									AS 'packURL',
						upc_code									AS 'UPC',
						harm_code                                   AS 'HSCode',
						'<a href=''http://warehouse.owd.com/clients/''' + convert(varchar(20), client_id) + '/inventory/' + convert(varchar(20), inventory_id) + '/additionalIds' AS 'AdditionalIDs',
						[AvailableStockLevels] = JSON_QUERY(
							(SELECT of2.loc_code + ' ' + of2.metro_area as 'Facility', qty AS 'UnitsAvailable' FROM owd_inventory oi
							 JOIN owd_inventory_facility oif ON oi.inventory_id = oif.inventory_fkey JOIN owd_facilities of2
							 ON of2.id = oif.facility_fkey WHERE oi.inventory_id = @inventoryId
							 FOR JSON PATH, INCLUDE_NULL_VALUES
						)),
						ISNULL(is_auto_inventory, 0)				AS 'IsAutoInventory',
						ISNULL(no_scan, 0)							AS 'ScanRequired',
						ISNULL(is_insert, 0)						AS 'IsInsert',
						ISNULL(lot_tracking, 0)						AS 'TrackLots',
						ISNULL(ship_system_weight, 0)				AS 'ShipSystemWeight',
						[PackingInstructions] = JSON_QUERY((SELECT si.instructions AS 'PackingInstructions'
						FROM owd_inventory oi JOIN special_instructions si ON oi.inventory_id = si.external_id
						AND si.activity_type = 'INVENTORY-PACK' WHERE si.instructions != '' AND inventory_id=@inventoryId
						FOR JSON PATH, INCLUDE_NULL_VALUES
						)),
						ISNULL(image_url, '')						AS 'ImageURL',
						[KitComponents] = JSON_QUERY(
							(select inventory_num AS 'ComponentSKU', req_inventory_quant AS 'Qty' from owd_inventory i
							join owd_inventory_required_skus  (NOLOCK) on inventory_fkey=i.inventory_id
							where i.inventory_id=@inventoryId
								FOR JSON PATH, INCLUDE_NULL_VALUES
						))
					FROM
						OWD.dbo.owd_inventory
					INNER JOIN
						OWD.dbo.owd_inventory_oh
					ON
						inventory_id=inventory_fkey
					INNER JOIN
						OWD.dbo.owd_client
					ON
						client_fkey=client_id
					AND OWD.dbo.owd_client.is_active=1
					LEFT JOIN special_instructions pack (NOLOCK) on 
					inventory_id = pack.external_id AND pack.activity_type='INVENTORY-PACK'
					WHERE
						inventory_id = @inventoryId
					FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES;
				END;
				GO
"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_get_inventory_by_id_json];");
        }
    }
}
