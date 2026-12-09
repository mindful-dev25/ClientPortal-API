using Microsoft.EntityFrameworkCore.Migrations;

namespace ClientPortal_API.Migrations
{
    public class UnHoldOrderStoredProcedure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[p_portal_unhold_order]
				@orderId int,
				@creator varchar(50)
			AS
			BEGIN
				If EXISTS (Select order_id from owd_order where order_id = @orderId AND  order_status = 'backorder (active)')
				BEGIN
					Select 'false' as success, 'Cannot Unhold this Order Is Active. Order Id: ' + convert(varchar(30), @orderId) AS message
					FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES
				END
				ELSE
				BEGIN
					UPDATE owd_order set is_future_ship = 0, is_backorder=1, backorder_order_num = '' where order_id = @orderId
	
					IF(@@ROWCOUNT > 0)
					BEGIN
						INSERT order_events(order_fkey, event_type, message, event_stamp,creator)
						values (@orderId, 3, 'Order hold removed by ' + @creator, getdate(), @creator)

						Select 'true' as success, 'Order hold removed for Order Id: ' + convert(varchar(30), @orderId) AS message
						FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES
					END
				END
			END;
            GO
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