using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BuscaAi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryRequestPins : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"FlightPlans\" ALTER COLUMN \"Status\" TYPE character varying(20) USING CASE \"Status\" WHEN 0 THEN 'PendingApproval' WHEN 1 THEN 'Approved' WHEN 2 THEN 'Rejected' ELSE 'PendingApproval' END");

            migrationBuilder.Sql("ALTER TABLE \"DroneOffers\" ALTER COLUMN \"Status\" TYPE character varying(20) USING CASE \"Status\" WHEN 0 THEN 'Pending' WHEN 1 THEN 'Accepted' WHEN 2 THEN 'Rejected' WHEN 3 THEN 'Expired' ELSE 'Pending' END");

            migrationBuilder.AlterColumn<decimal>(
                name: "ProposedPrice",
                table: "DroneOffers",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.Sql("ALTER TABLE \"DriverOffers\" ALTER COLUMN \"Status\" TYPE character varying(20) USING CASE \"Status\" WHEN 0 THEN 'Pending' WHEN 1 THEN 'Accepted' WHEN 2 THEN 'Rejected' WHEN 3 THEN 'Expired' ELSE 'Pending' END");

            migrationBuilder.AlterColumn<decimal>(
                name: "ProposedPrice",
                table: "DriverOffers",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AddColumn<string>(
                name: "DeliveryPinHash",
                table: "DeliveryRequests",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PickupPinHash",
                table: "DeliveryRequests",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryPinHash",
                table: "DeliveryRequests");

            migrationBuilder.DropColumn(
                name: "PickupPinHash",
                table: "DeliveryRequests");

            migrationBuilder.Sql("ALTER TABLE \"FlightPlans\" ALTER COLUMN \"Status\" TYPE integer USING CASE \"Status\" WHEN 'PendingApproval' THEN 0 WHEN 'Approved' THEN 1 WHEN 'Rejected' THEN 2 ELSE 0 END");

            migrationBuilder.Sql("ALTER TABLE \"DroneOffers\" ALTER COLUMN \"Status\" TYPE integer USING CASE \"Status\" WHEN 'Pending' THEN 0 WHEN 'Accepted' THEN 1 WHEN 'Rejected' THEN 2 WHEN 'Expired' THEN 3 ELSE 0 END");

            migrationBuilder.AlterColumn<decimal>(
                name: "ProposedPrice",
                table: "DroneOffers",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.Sql("ALTER TABLE \"DriverOffers\" ALTER COLUMN \"Status\" TYPE integer USING CASE \"Status\" WHEN 'Pending' THEN 0 WHEN 'Accepted' THEN 1 WHEN 'Rejected' THEN 2 WHEN 'Expired' THEN 3 ELSE 0 END");

            migrationBuilder.AlterColumn<decimal>(
                name: "ProposedPrice",
                table: "DriverOffers",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2);
        }
    }
}
