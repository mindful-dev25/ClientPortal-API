using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientPortal_API.Migrations
{
    /// <inheritdoc />
    public partial class GetOrderByIdStoredProcedureUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            CREATE OR ALTER Procedure [dbo].[p_portal_get_order_by_id_json]
            @orderId int
            AS
                BEGIN;
                    SELECT
                        o.client_fkey                                          AS [clientId],
                        company_name                                           AS [clientName],
                        order_status                                           AS [status],
                        0                                                      AS [isInternal],
                        o.order_id                                             AS [orderId],
                        ISNULL(o.order_refnum, o.order_num)                    AS [clientReference],
                        o.order_num                                            AS [owdReference],
                        ISNULL(o.order_type, '')                               AS [orderType],
                        ISNULL(o.po_num, '')                                   AS [poNumber],
                        ISNULL(o.salesperson, '')                              AS [source],
                        ISNULL(o.order_sub_total, 0)                           AS [subtotal],
                        ISNULL(o.discount, 0)                                  AS [orderDiscount],
                        ISNULL(o.tax_amount, 0)                                AS [salesTax],
                        ISNULL(o.ship_handling_fee, 0)                         AS [shipHandlingFee],
                        ISNULL(o.order_total, 0)                               AS [orderTotal],
                        ISNULL(o.is_gift, 0)                                   AS [isGiftOrder],
                        ISNULL(o.coupon, '')                                   AS [owdCoupon],
                        ISNULL(o.backorder_level, 0)                           AS [backorderLevel],
                        ISNULL(o.is_void, 0)                                   AS [isVoid],
                        ISNULL(o.is_shipping, 0)                               AS [isShipping],
                        ISNULL(o.no_customs_account, 0)                        AS [dutyAndTaxes],
                        [billing] = JSON_QUERY(
                            (
                                SELECT
                                    ISNULL(o.bill_first_name, '')                          AS [billingFirstName],
                                    ISNULL(o.bill_last_name, '')                           AS [billingLastName],
                                    ISNULL(o.bill_company_name, '')                        AS [billingCompany],
                                    ISNULL(o.bill_address_one, '')                         AS [billingAddress1],
                                    ISNULL(o.bill_address_two, '')                         AS [billingAddress2],
                                    ISNULL(o.bill_city, '')                                AS [billingCity],
                                    ISNULL(ref_st_bill.code,ISNULL(o.bill_state, ''))      AS [billingState],
                                    ISNULL(o.bill_zip, '')                                 AS [billingZip],
                                    ISNULL(o.bill_country, '')                             AS [billingCountry],
                                    ISNULL(o.bill_phone_num, '')                           AS [billingPhone],
                                    ISNULL(o.bill_email_address, '')                       AS [billingEmail],
                                    ISNULL(o.bill_fax_num, '')                             AS [billingFax]
                                FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES
                            )
                        ),
                        [shipping] = JSON_QUERY(
                            (
                                SELECT
                                    ISNULL(s.ship_first_name, '')                       AS [shippingFirstName],
                                    ISNULL(s.ship_last_name, '')                        AS [shippingLastName],
                                    ISNULL(s.ship_address_one, '')                      AS [shippingAddress1],
                                    ISNULL(s.ship_address_two, '')                      AS [shippingAddress2],
                                    ISNULL(s.ship_city, '')                             AS [shippingCity],
                                    ISNULL(ref_st_ship.code,ISNULL(s.ship_state, ''))   AS [shippingState],
                                    ISNULL(s.ship_zip, '')                              AS [shippingZip],
                                    ISNULL(s.ship_country, '')                          AS [shippingCountry],
                                    ISNULL(s.ship_phone_num, '')                        AS [shippingPhone],
                                    ISNULL(s.ship_fax_num, '')                          AS [shippingFax],
                                    ISNULL(s.ship_email_address, '')                    AS [shippingEmail],
                                    s.carr_service                                      AS [shipMethod],
						            s.ship_company_name									AS [shippingCompanyName]
                                FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES
                            )
                        ),
                        osm.method_name                                        AS [actualShipMethod],
                        ISNULL(s.carr_freight_terms, 'Prepaid')                AS [shipPaymentType],
                        ISNULL(s.third_party_refnum, '')                       AS [shipAccount],
                        ISNULL(s.declared_value, 0)                            AS [insuranceAmount],
                        ISNULL(s.call_tag, 0)                                  AS [isCalltag],
                        ISNULL(s.ss_cod, 0)                                    AS [isCod],
                        ISNULL(s.ss_saturday, 0)                               AS [requestSaturdayDelivery],
                        ISNULL(s.avs_overide, 0)                               AS [avsOveride],
                        ISNULL(s.ss_proof_delivery, 0)                         AS [requestSignatureConfirmation],
                        ISNULL(si2.aes_itn, '')                                AS [aesItn],
                        [lineItems] = JSON_QUERY(
                            (
                                SELECT
                                    line_item_id     AS [lineItemId],
                                    0                AS [isInternal],
                                    inventory_id     AS [inventoryId],
                                    inventory_num    AS [sku],
                                    description      AS [lineDescription],
                                    quantity_request AS [qtyRequested],
                                    quantity_actual  AS [qtyShipped],
                                    quantity_back    AS [quantityBackordered],
                                    qty_on_hand      AS [qtyOnHand],
                                    price            AS [unitPrice],
                                    line_item_disc   AS [lineDiscount],
                                    total_price      AS [extendedPrice],
                                    item_color       AS [color],
                                    item_size        AS [size],
                                    CASE
                                        WHEN inventory_num LIKE 'KIT-%'
                                        OR  inventory_num LIKE 'KITITEM%'
                                        OR  ISNULL(is_parent,0) =1
                                        THEN 1
                                        ELSE 0
                                    END AS [isKitItem]
                                FROM
                                    OWD.dbo.owd_line_item
                                LEFT JOIN
                                    OWD.dbo.owd_inventory_oh ON inventory_fkey = inventory_id
                                WHERE
                                    order_fkey = @orderId
                                FOR JSON PATH, INCLUDE_NULL_VALUES
                            )
                        ),
                        [packageShipment] = JSON_QUERY(
                            (
                                SELECT 
                                    ISNULL(p.ship_time, '') AS [shippedDate],
                                    ISNULL(osm.carrier_name, '') AS [carrier],
                                    ISNULL(t.tracking_no, '') AS [trackingNo],
                                    ISNULL(p.weight_lbs, 0) AS [weight],
                                    ISNULL(p.dim_weight_lbs, 0) AS [dimWeight],
                                    ISNULL(t.total_billed, 0) AS [rate],
						            ISNULL(si.ss_declared_value, 0) AS [declaredValue],
						            ISNULL(si.avs_overide, 0) AS [bypassAVS],
						            ISNULL(si2.aes_itn, 0) AS [aesItn],
						            ISNULL(si.ss_saturday, 0) AS [requestSaturdayDelivery],
						            ISNULL(t.is_signature, 0) AS [requestSignatureConfirmation]
                                FROM 
                                    OWD.dbo.package_order po 
                                INNER JOIN
                                    OWD.dbo.package p ON p.package_order_fkey = po.id
                                JOIN
                                    OWD.dbo.owd_order_ship_info si
                                ON
                                    si.order_fkey = po.owd_order_fkey
					            LEFT JOIN
                                    OWD.dbo.order_ship_info2 si2
                                ON
                                    si2.order_fkey = po.owd_order_fkey
                                LEFT JOIN 
                                    OWD.dbo.owd_order_track t (NOLOCK) 
                                ON 
                                    t.order_fkey = po.owd_order_fkey
                                LEFT JOIN  
                                    OWD.dbo.owd_ship_methods osm WITH (NOLOCK) 
                                ON 
                                    t.service_code = osm.method_code
                                WHERE 
                                    po.owd_order_fkey = @orderId
                                FOR JSON PATH, INCLUDE_NULL_VALUES
                            )
                        ),
                        ISNULL(s.comments, '')                                 AS [comments],
                        ISNULL(s.whse_notes, '')                               AS [notes],
                        o.created_date										   AS [created],
                        o.post_date                                            AS [released],
                        o.shipped_on                                           AS [shipped],
                        o.ship_packs                                           AS [packages],
                        o.shipped_cost                                         AS [predictedShipCost],
                        o.shipped_weight                                       AS [weightLbs],
                        o.tracking_nums                                        AS [trackingNumber],
                        o.shipped_lines                                        AS [shippedLines],
                        o.shipped_units                                        AS [shippedUnits],
                        ISNULL(o.paid_amount,0.00)                             AS [checkDeposited],
                        paid_date                                              AS [checkDate],
                        OWD.dbo.udf_getOrderAllSkuList(o.order_id)             AS [orderSkus],
                        OWD.dbo.udf_getOrderShippedSkuList(o.order_id)         AS [shippedSkus],
                        ISNULL(facility_code,'DC1')                            AS [shipLocationCode],
			            ISNULL(facility_code,'DC1')							   AS [facilityCode],
                        ISNULL(group_name,'')                                  AS [groupName],
                        ISNULL(sla,'')                                         AS [sla],
                        t.created_date                                         AS [shippedTime],
                        [orderEvents] = JSON_QUERY(
                            (
                                SELECT 
                                    event_id    AS  [eventId],
                                    event_type  AS  [eventType],
                                    message     AS  [eventMessage],
                                    event_stamp AS  [eventStamp],
                                    creator     AS  [creator]
                                FROM 
                                    OWD.dbo.order_events as oe
                                WHERE
                                    oe.order_fkey = @orderId
                                ORDER BY eventStamp DESC
                                FOR JSON PATH, INCLUDE_NULL_VALUES
                            )
                        ),
                        CASE
                            WHEN hold.id IS NULL
                            THEN 0
                            ELSE 1
                        END AS [hadDcHold],
                        pick_status AS [pickStatus]
                    FROM OWD.dbo.owd_order o (NOLOCK)
                    LEFT OUTER JOIN OWD.dbo.ref_statecodes ref_st_bill ON ref_st_bill.name=o.bill_state
                    INNER JOIN OWD.dbo.owd_client (NOLOCK) ON client_id=client_fkey AND OWD.dbo.owd_client.is_active=1
                    INNER JOIN OWD.dbo.owd_order_ship_info s (NOLOCK)
                    LEFT OUTER JOIN OWD.dbo.ref_statecodes ref_st_ship ON ref_st_ship.name=s.ship_state ON o.order_id = s.order_fkey
                    LEFT OUTER JOIN OWD.dbo.owd_order_track t ON o.order_id = t.order_fkey AND t.line_index = 1 AND t.is_void = 0
                    LEFT OUTER JOIN OWD.dbo.owd_order_ship_holds hold ON o.order_id = hold.order_fkey
                    LEFT OUTER JOIN  OWD.dbo.owd_ship_methods osm WITH (NOLOCK) ON t.service_code = osm.method_code
                    LEFT OUTER JOIN  OWD.dbo.intravexebills itb WITH (NOLOCK) ON itb.order_fkey = o.order_id
                    LEFT OUTER JOIN OWD.dbo.order_ship_info2 si2 ON si2.order_fkey = o.order_id
                    WHERE
                        o.order_id = @orderId
                    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES;
                END;
            GO
"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[p_portal_get_order_by_id_json];");
        }
    }
}
