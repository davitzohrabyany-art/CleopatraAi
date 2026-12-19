using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CleopatraAi.Migrations;

/// <inheritdoc />
public partial class _20261219174140_CreateHotelBookings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "HotelBookings",
            columns: table => new
            {
                BookingId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Hotel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsCanceled = table.Column<bool>(type: "bit", nullable: false),
                LeadTime = table.Column<int>(type: "int", nullable: false),
                ArrivalYear = table.Column<int>(type: "int", nullable: false),
                ArrivalMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ArrivalDay = table.Column<int>(type: "int", nullable: false),
                WeekendNights = table.Column<int>(type: "int", nullable: false),
                WeekNights = table.Column<int>(type: "int", nullable: false),
                Adults = table.Column<int>(type: "int", nullable: false),
                Children = table.Column<int>(type: "int", nullable: true),
                Babies = table.Column<int>(type: "int", nullable: false),
                Meal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ReservedRoomType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ADR = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                ReservationStatus = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HotelBookings", x => x.BookingId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "HotelBookings");
    }
}
