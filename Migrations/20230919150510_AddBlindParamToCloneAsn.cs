using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class AddBlindParamToCloneAsn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
				CREATE OR ALTER PROCEDURE [dbo].[p_portal_clone_asn] @asnId INT,
					@isBlind BIT = 0
				AS
				BEGIN
					DECLARE @NewAsnId INT;

					INSERT INTO OWD.dbo.asn (
						client_ref
						,client_po
						,client_fkey
						,shipper_name
						,expect_date
						,notes
						,carrier
						,carton_count
						,pallet_count
						,is_autorelease
						,STATUS
						,created_date
						,created_by
						,last_receive_date
						,receive_count
						,has_blind
						,facility_code
						,group_name
						,has_owd_labels
						,is_active
						)
					SELECT client_ref
						,client_po
						,client_fkey
						,shipper_name
						,expect_date
						,notes
						,carrier
						,carton_count
						,pallet_count
						,is_autorelease
						,STATUS
						,GETDATE()
						,created_by
						,last_receive_date
						,receive_count
						,has_blind
						,facility_code
						,group_name
						,has_owd_labels
						,is_active
					FROM OWD.dbo.asn
					WHERE id = @asnId;

					SET @NewAsnId = SCOPE_IDENTITY();

					IF @isBlind = 0 AND @NewAsnId IS NOT NULL
					BEGIN
						INSERT INTO OWD.dbo.asn_items (
							inventory_fkey
							,inventory_num
							,title
							,description
							,expected
							,note
							,asn_fkey
							,is_blind
							,received
							)
						SELECT inventory_fkey
							,inventory_num
							,title
							,description
							,expected
							,note
							,@NewAsnId
							,is_blind
							,received
						FROM OWD.dbo.asn_items
						WHERE asn_fkey = @asnId;

						INSERT INTO OWD.dbo.receive (
							start_timestamp
							,end_timestamp
							,receive_by
							,is_asn_found
							,is_pack_slip_found
							,carton_count
							,pallet_count
							,created_on
							,created_by
							,is_posted
							,post_date
							,asn_fkey
							,billed_minutes
							,notes
							,sku_count
							,unit_count
							,client_fkey
							,is_pack_slip_match
							,count_method
							,facility_code
							,sla_date
							,nonconform_reason
							)
						SELECT start_timestamp
							,end_timestamp
							,receive_by
							,is_asn_found
							,is_pack_slip_found
							,carton_count
							,pallet_count
							,created_on
							,created_by
							,is_posted
							,post_date
							,@NewAsnId
							,billed_minutes
							,notes
							,sku_count
							,unit_count
							,client_fkey
							,is_pack_slip_match
							,count_method
							,facility_code
							,sla_date
							,nonconform_reason
						FROM OWD.dbo.receive
						WHERE asn_fkey = @asnId;
					END

					SELECT @NewAsnId AS NewASNId;
				END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.Sql("DROP PROCEDURE [dbo].[p_portal_clone_asn]");
        }
    }
}
