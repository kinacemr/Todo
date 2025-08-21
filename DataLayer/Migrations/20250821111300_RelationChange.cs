using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class RelationChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppUserTodo");

            migrationBuilder.AddColumn<string>(
                name: "appUserId",
                table: "Todos",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Todos_appUserId",
                table: "Todos",
                column: "appUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Todos_AspNetUsers_appUserId",
                table: "Todos",
                column: "appUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Todos_AspNetUsers_appUserId",
                table: "Todos");

            migrationBuilder.DropIndex(
                name: "IX_Todos_appUserId",
                table: "Todos");

            migrationBuilder.DropColumn(
                name: "appUserId",
                table: "Todos");

            migrationBuilder.CreateTable(
                name: "AppUserTodo",
                columns: table => new
                {
                    appUsersId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    todosId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUserTodo", x => new { x.appUsersId, x.todosId });
                    table.ForeignKey(
                        name: "FK_AppUserTodo_AspNetUsers_appUsersId",
                        column: x => x.appUsersId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppUserTodo_Todos_todosId",
                        column: x => x.todosId,
                        principalTable: "Todos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppUserTodo_todosId",
                table: "AppUserTodo",
                column: "todosId");
        }
    }
}
