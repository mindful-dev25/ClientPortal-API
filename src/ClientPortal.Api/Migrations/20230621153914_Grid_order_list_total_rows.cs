using Microsoft.EntityFrameworkCore.Migrations;

namespace ClientPortal_API.Migrations
{
    public class Grid_order_list_total_rows : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[p_portal_grid_order_list_total_rows]
			@clientId INT
			, @page_number int                      = 1
			, @page_size int                        = 10
			, @order_reference varchar(50)		    = NULL				
			, @is_held bit					        = NULL	
			, @is_shipped bit						= NULL
			, @is_void bit							= NULL
			, @customer_name varchar(100)			= NULL
			, @sku varchar(50)						= NULL
			, @po_number varchar(50)				= NULL
			, @group_name varchar(50)				= NULL
			, @internal_reference varchar(50)		= NULL
			, @tracking_number varchar(50)			= NULL
			, @created_start_date datetime			= NULL
			, @created_end_date datetime			= NULL
			, @shipped_start_date datetime			= NULL
			, @shipped_end_date datetime			= NULL
			, @sort_by varchar(50)                  = 'id' 
			, @sort_direction varchar(10)           = 'asc'
			, @is_back_order bit					= NULL
			, @facility varchar(10)					= NULL   

			AS
				BEGIN;
					--Get count of all records that match the given criteria 
					SELECT
						Count(o.order_id) as total_rows
					FROM owd_order o (NOLOCK) 
					JOIN owd_order_ship_info os (NOLOCK) ON o.order_id = os.order_fkey
					WHERE client_fkey = @clientId
					AND ((@order_reference IS NULL) OR (o.order_refnum = @order_reference))
					AND ((@is_held IS NULL) OR (@is_held = 1 AND o.post_date IS NOT NULL))
					AND ((@is_shipped IS NULL) OR (@is_shipped = 0 AND o.order_status != 'Shipped') OR (@is_shipped = 1 AND o.order_status = 'Shipped'))
					AND ((@is_void IS NULL) OR (o.is_void = @is_void))
					AND ((@customer_name IS NULL) OR (o.bill_last_name = @customer_name) OR (o.bill_first_name = @customer_name) OR (os.ship_last_name = @customer_name) OR (os.ship_first_name = @customer_name))
					AND ((@sku IS NULL) OR EXISTS(SELECT 1 FROM owd_line_item WHERE owd_line_item.order_fkey = o.order_id AND owd_line_item.inventory_num = @sku))
					AND ((@po_number IS NULL) OR (o.po_num = @po_number))
					AND ((@group_name IS NULL) OR (o.group_name = @group_name))
					AND ((@internal_reference IS NULL) OR (o.order_num = @internal_reference))
					AND ((@tracking_number IS NULL) OR EXISTS(SELECT 1 FROM owd_order_track WHERE owd_order_track.order_fkey = o.order_id AND owd_order_track.tracking_no = @tracking_number))
					AND ((@created_start_date IS NULL AND o.actual_order_date >= DATEADD(month, -1, GETDATE())) OR (o.actual_order_date >= @created_start_date))
					AND ((@created_end_date IS NULL AND o.actual_order_date <= GETDATE()) OR (o.actual_order_date <= @created_end_date))
					AND ((@shipped_start_date IS NULL) OR (o.shipped_on >= @shipped_start_date))
					AND ((@shipped_end_date IS NULL) OR (o.shipped_on <= @shipped_end_date))
					AND ((CASE WHEN order_status like 'Backorder%' THEN 1 ELSE 0 END) = (CASE WHEN @is_back_order IS NOT NULL THEN @is_back_order ELSE (CASE WHEN order_status like 'Backorder%' THEN 1 ELSE 0 END) END))
					AND ((@facility IS NULL) OR (ISNULL(o.facility_code, 'DC1') = @facility))
					;
			END;
			GO
			"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_grid_order_list_total_rows];");
        }
    }
}