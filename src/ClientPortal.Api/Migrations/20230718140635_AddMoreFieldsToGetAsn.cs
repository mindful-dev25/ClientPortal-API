using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Migrations;
using static ClientPortal_API.Schemas.v1.AsnSchema;
using static ClientPortal_API.Schemas.v1.Widget;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Text.RegularExpressions;
using System.Threading;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreFieldsToGetAsn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE [dbo].[p_portal_get_asn_by_id_json] @asnId int
				AS
				BEGIN
					SELECT a.client_fkey AS ClientFKey
						,a.id AS 'ASNId'
						,a.client_ref AS 'ASNReference'
						,as2.name AS 'ASNStatus'
						,a.shipper_name AS 'ShipperName'
						,a.expect_date AS 'ExpectedDate'
						,a.has_blind AS 'HasBlind'
						,a.is_autorelease AS 'IsAutorelease'
						,a.carton_count AS 'CartonCount'
						,a.pallet_count AS 'PalletCount'
						,a.client_ref AS 'ClientRef'
						,a.client_po AS 'ClientPo'
						,a.created_date AS 'CreatedDate'
						,CAST(a.notes AS NVARCHAR(MAX)) AS 'Notes'
						,f.loc_code + ' - ' + f.metro_area AS 'Facility'
						,a.carrier AS 'Carrier'
					INTO #TMPAsn
					FROM OWD.dbo.asn a
					JOIN OWD.dbo.asn_items
					LEFT OUTER JOIN OWD.dbo.vw_orili_shippedbydate ON invId = inventory_fkey ON asn_fkey = a.id
					LEFT OUTER JOIN OWD.dbo.asn_status as2 ON as2.status_id = a.STATUS
					LEFT OUTER JOIN OWD.dbo.owd_facilities f ON f.loc_code = a.facility_code 
					WHERE a.id = @asnId

					SELECT a.id AS 'ASNId'
						,asn_items.inventory_num AS 'SKU'
						,asn_items.title AS Title
						,inventory_fkey AS 'InventoryId'
						,asn_items.expected AS Expected
						,ISNULL(received, 0) AS 'Received'
					INTO #TMPAsnItems
					FROM OWD.dbo.asn a
					JOIN OWD.dbo.asn_items
					LEFT OUTER JOIN OWD.dbo.vw_orili_shippedbydate ON invId = inventory_fkey ON asn_fkey = a.id WHERE a.id = @asnId

					DECLARE @JSON VARCHAR(max) = (
							SELECT ClientFKey
								,asn.ASNId
								,ASNReference
								,ASNStatus
								,ShipperName
								,ExpectedDate
								,HasBlind
								,IsAutorelease
								,CartonCount
								,PalletCount
								,ClientRef
								,ClientPo
								,CreatedDate
								,Notes
								,Facility
								,Carrier
								,SKU
								,Title
								,InventoryId
								,Expected
								,Received
							FROM #TMPAsn asn
							JOIN #TMPAsnItems items ON asn.ASNId = items.ASNId
							FOR JSON AUTO
								,WITHOUT_ARRAY_WRAPPER
								,INCLUDE_NULL_VALUES
							)

					SELECT @JSON

					DROP TABLE #TMPAsn

					DROP TABLE #TMPAsnItems
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW [dbo].[p_portal_get_asn_by_id_json];");
        }
    }
}
