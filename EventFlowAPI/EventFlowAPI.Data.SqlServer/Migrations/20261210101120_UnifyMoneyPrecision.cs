using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventFlowAPI.Data.SqlServer.Migrations;

/// <inheritdoc />
public partial class _20261210101120_UnifyMoneyPrecision : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "Price",
            table: "Ticket",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(5,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "AddtionalPaymentPercentage",
            table: "SeatType",
            type: "NUMERIC(5,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(4,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalDiscount",
            table: "Reservation",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(7,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalAdditionalPaymentAmount",
            table: "Reservation",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(6,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "PaymentAmount",
            table: "Reservation",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(7,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "PaymentAmount",
            table: "HallRent",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(7,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "RentalPricePerHour",
            table: "Hall",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(5,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "RenewalDiscountPercentage",
            table: "EventPassType",
            type: "NUMERIC(5,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(4,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "Price",
            table: "EventPassType",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(6,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalDiscountPercentage",
            table: "EventPass",
            type: "NUMERIC(5,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(4,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalDiscount",
            table: "EventPass",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(5,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "PaymentAmount",
            table: "EventPass",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(6,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "Price",
            table: "AdditionalServices",
            type: "NUMERIC(8,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(6,2)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "Price",
            table: "Ticket",
            type: "NUMERIC(5,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "AddtionalPaymentPercentage",
            table: "SeatType",
            type: "NUMERIC(4,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(5,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalDiscount",
            table: "Reservation",
            type: "NUMERIC(7,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalAdditionalPaymentAmount",
            table: "Reservation",
            type: "NUMERIC(6,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "PaymentAmount",
            table: "Reservation",
            type: "NUMERIC(7,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "PaymentAmount",
            table: "HallRent",
            type: "NUMERIC(7,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "RentalPricePerHour",
            table: "Hall",
            type: "NUMERIC(5,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "RenewalDiscountPercentage",
            table: "EventPassType",
            type: "NUMERIC(4,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(5,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "Price",
            table: "EventPassType",
            type: "NUMERIC(6,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalDiscountPercentage",
            table: "EventPass",
            type: "NUMERIC(4,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(5,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "TotalDiscount",
            table: "EventPass",
            type: "NUMERIC(5,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "PaymentAmount",
            table: "EventPass",
            type: "NUMERIC(6,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");

        migrationBuilder.AlterColumn<decimal>(
            name: "Price",
            table: "AdditionalServices",
            type: "NUMERIC(6,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "NUMERIC(8,2)");
    }
}
