using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class AddIdDescriptionToAsnDetailItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
				CREATE OR ALTER PROCEDURE [dbo].[p_portal_get_asn_by_id_json] @asnId INT
				AS
				BEGIN
					SELECT a.client_fkey AS ClientFKey
						,a.id AS ASNId
						,a.client_ref AS ASNReference
						,as2.name AS ASNStatus
						,a.shipper_name AS ShipperName
						,a.expect_date AS ExpectedDate
						,a.has_blind AS HasBlind
						,a.is_autorelease AS IsAutorelease
						,a.carton_count AS CartonCount
						,a.pallet_count AS PalletCount
						,a.client_ref AS ClientRef
						,a.client_po AS ClientPo
						,a.created_date AS CreatedDate
						,CAST(a.notes AS NVARCHAR(MAX)) AS Notes
						,f.loc_code + ' - ' + f.metro_area AS Facility
						,a.carrier AS Carrier
						,a.created_by AS CreatedBy
						,a.has_owd_labels AS HasOwdLabels
						,(
							SELECT ai.inventory_num AS SKU
								,ai.id AS id 
								,ai.description AS Description
								,ai.title AS Title
								,ai.inventory_fkey AS InventoryId
								,ai.expected AS Expected
								,ISNULL(ai.received, 0) AS Received
							FROM OWD.dbo.asn_items ai
							WHERE ai.asn_fkey = @asnId
							FOR JSON PATH
							) AS items
						,(
							SELECT FORMAT(r.start_timestamp, 'MM/dd/yyyy - HH:mm:ss') AS ReceiveDate
								,DATEDIFF(MINUTE, r.start_timestamp, r.end_timestamp) AS ReceiveMin
								,r.receive_by AS ReceiveBy
								,r.carton_count AS ReceiveCartons
								,r.notes AS ReceiveNotes
							FROM OWD.dbo.receive r
							WHERE r.asn_fkey = @asnId
							FOR JSON PATH
							) AS receives
					FROM OWD.dbo.asn a
					LEFT OUTER JOIN OWD.dbo.asn_status as2 ON as2.status_id = a.STATUS
					LEFT OUTER JOIN OWD.dbo.owd_facilities f ON f.loc_code = a.facility_code
					WHERE a.id = @asnId
					FOR JSON PATH
						,WITHOUT_ARRAY_WRAPPER
						,INCLUDE_NULL_VALUES
				END                
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.Sql("DROP PROCEDURE [dbo].[p_portal_get_asn_by_id_json] @asnId INT");
        }
    }
}
