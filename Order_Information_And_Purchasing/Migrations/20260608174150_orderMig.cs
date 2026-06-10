using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Order_Information_And_Purchasing.Migrations
{
    /// <inheritdoc />
    public partial class orderMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true, computedColumnSql: "[FirstName]+ ' ' + [LastName]"),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    MemberShip = table.Column<int>(type: "int", nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProductPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProductStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OrderStatus = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetailProduct",
                columns: table => new
                {
                    OrderDetailsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetailProduct", x => new { x.OrderDetailsId, x.ProductsId });
                    table.ForeignKey(
                        name: "FK_OrderDetailProduct_OrderDetails_OrderDetailsId",
                        column: x => x.OrderDetailsId,
                        principalTable: "OrderDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetailProduct_Products_ProductsId",
                        column: x => x.ProductsId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "BirthDate", "City", "Country", "CreatedAt", "EmailAddress", "FirstName", "Gender", "LastName", "MemberShip", "PhoneNumber", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("19630a66-db52-415f-9671-95d7e6f71221"), "Düzce, Gölyaka, no:22", new DateTime(2004, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Düzce", "Türkiye", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "elif.demir@mail.com", "Elif", 1, "Demir", 1, "5361148254", null },
                    { new Guid("2680892c-7a7d-46d7-978d-05423d7e8e9d"), "Tokat, Zile, no:1", new DateTime(1984, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tokat", "Türkiye", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "mehmet.kaya@mail.com", "Mehmet", 0, "Kaya", 1, "5356681436", null },
                    { new Guid("5d53fbbc-a03f-4d2a-a19a-a4d7be6fabba"), "İstanbul, Fatih, no:78", new DateTime(1997, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "İstanbul", "Türkiye", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmet.yilmaz@mail.com", "Ahmet", 0, "Yılmaz", 1, "5387114526", null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "CreatedAt", "ProductName", "ProductPrice", "ProductStatus", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("2f53ca1d-141d-4daf-90d3-902955d75679"), "Aksesuar", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Çanta", 17000m, 1, null },
                    { new Guid("56b01ba6-f5d1-4700-8266-3ef6eaeba05b"), "Aksesuar", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bileklik", 3000m, 1, null },
                    { new Guid("5d5e4190-4077-4697-8f6b-a9a9b1fc83ea"), "Giyim", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gömlek", 750m, 1, null },
                    { new Guid("89e66676-8226-4db9-9383-a062bc814b8e"), "Giyim", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ayakkabı", 5500m, 1, null },
                    { new Guid("a5a402f4-2de4-491c-bac8-de44796f59e6"), "Giyim", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tişört", 1100m, 1, null },
                    { new Guid("d322db7e-094d-4a89-969c-5155488c6667"), "Aksesuar", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gözlük", 7000m, 1, null },
                    { new Guid("df42e65f-3f1d-48a9-8b7c-99a37e7fa9ef"), "Kozmetik", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Parfüm", 4580m, 1, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_EmailAddress",
                table: "Customers",
                column: "EmailAddress",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetailProduct_ProductsId",
                table: "OrderDetailProduct",
                column: "ProductsId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetailProduct");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
