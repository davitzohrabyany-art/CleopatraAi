using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CleopatraAi.Migrations;

/// <inheritdoc />
public partial class _20261230140841_AddingConversation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ConversationStates",
            columns: table => new
            {
                ConversationId = table.Column<Guid>(type: "uuid", nullable: false),
                Hotel = table.Column<string>(type: "text", nullable: true),
                GuestCount = table.Column<int>(type: "integer", nullable: true),
                CheckIn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CheckOut = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                RoomType = table.Column<string>(type: "text", nullable: true),
                Budget = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                Currency = table.Column<string>(type: "text", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConversationStates", x => x.ConversationId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ConversationStates");
    }
}
