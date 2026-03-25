using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopEasy.Migrations
{
    /// <inheritdoc />
    public partial class addProcGetPendingOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var getPendingOrder = @"CREATE PROCEDURE GetPendingOrders
                                    AS
                                    BEGIN
                                          SELECT * FROM shop.Orders WHERE Status = 'Pending'
                                    END";
            migrationBuilder.Sql(getPendingOrder);  
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE GetPendingOrders");
        }
    }
}
