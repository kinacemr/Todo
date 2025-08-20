using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class RelationSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppUserTodo");
        }
    }
}
