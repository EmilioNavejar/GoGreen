using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixSeed3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "https://media.istockphoto.com/id/989446904/es/foto/casa-franc%C3%A9s-croque-madame-sandwich.webp?a=1&b=1&s=612x612&w=0&k=20&c=Rs3ku4fiq31qJjXTwR7fxC37m-ky9yVyNYykna3q1sI=");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1633372363856-f2fe2669a26e?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImageUrl",
                value: "https://media.istockphoto.com/id/1411951184/es/foto/desayuno-cl%C3%A1sico-brit%C3%A1nico-con-tortilla-salchichas-tocino-ensalada-y-s%C3%A1ndwiches.webp?a=1&b=1&s=612x612&w=0&k=20&c=6wyZ2JvSxbr9hmU5ZDubYRhKf3N7dzeDVj3aWkwntE0=");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1687630433648-294f1c78b070?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                column: "ImageUrl",
                value: "https://plus.unsplash.com/premium_photo-1722002815586-5eb05f11449c?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                column: "ImageUrl",
                value: "https://media.istockphoto.com/id/1188984849/es/foto/huevos-revueltos-con-chaya.webp?a=1&b=1&s=612x612&w=0&k=20&c=eKfOwf2Zd1nbJutFjmFfEeCUnR1cRR-PPEMoL9wPnCM=");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1562918005-50afb98e5d32?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17,
                column: "ImageUrl",
                value: "https://plus.unsplash.com/premium_photo-1700179396194-a7b88a692a3a?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19,
                column: "ImageUrl",
                value: "https://plus.unsplash.com/premium_photo-1748060691589-354299ff17ac?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20,
                column: "ImageUrl",
                value: "https://cdn.avena.io/avena-recipes-v2/2019/10/1571782674187.jpeg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1607532941433-304659e8198a?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24,
                column: "ImageUrl",
                value: "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25,
                column: "ImageUrl",
                value: "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26,
                column: "ImageUrl",
                value: "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27,
                column: "ImageUrl",
                value: "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28,
                column: "ImageUrl",
                value: "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29,
                column: "ImageUrl",
                value: "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30,
                column: "ImageUrl",
                value: "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36,
                column: "ImageUrl",
                value: "https://media.istockphoto.com/id/821034724/es/foto/fr%C3%ADo-refrescante-helado-de-leche-con-chocolate-caliente.webp?a=1&b=1&s=612x612&w=0&k=20&c=AngTxcmqHt7SGkhVJ1aYaKmgvtvDIQbYcTJUmTrKXmo=");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1638688569176-5b6db19f9d2a?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39,
                column: "ImageUrl",
                value: "https://images.rappi.com.mx/products/gp_pastry_otra_pan_dulce.jpg?d=300x300&e=webp&q=10");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1597384462874-56b0bdeca197?w=500");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1603048297172-c92544798d5e?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1640103758156-fcf6ff8c5123?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1510693061439-012b0e7740f1?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1494597564530-871f2b93ac55?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1543339308-43e59d6b73a6?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                column: "ImageUrl",
                value: "https://plus.unsplash.com/premium_photo-1692728813377-002de1cceb94?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1484723091791-009ce0356719?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1628840042765-356cda07504e?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1533089860892-a7c6f0a88666?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1615486171430-801550c604dc?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1595981267035-7b04d84b50ad?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1622483767028-3f66f32aef97?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1604152135912-04a022e23696?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1506802913710-1ce489a2637f?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1597403491447-3ab08f8e445f?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1610970881699-44a5587ce578?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1553787762-b5f52896d980?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1560965314-5f40195e2671?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1509440159596-0249088772ff?w=500");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1623869033333-e18e860dc6ab?w=500");

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock" },
                values: new object[] { 11, 2, "2 Huevos, espinaca, queso panela y frijoles.", "https://images.unsplash.com/photo-1482049016688-2d3e1b311543?w=500", true, "Huevos Light", 106.00m, 0 });
        }
    }
}
