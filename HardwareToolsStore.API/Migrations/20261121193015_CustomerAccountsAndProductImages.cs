using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HardwareToolsStore.API.Migrations
{
    /// <inheritdoc />
    public partial class CustomerAccountsAndProductImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Products",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Customers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[] { 4, "Measuring & Layout" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "16 oz forged steel claw hammer with anti-vibration grip", "/images/products/claw-hammer.svg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "12-piece set: slotted, Phillips and Torx with magnetic tips", "/images/products/screwdriver-set.svg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "18V brushless drill/driver with 2 batteries and charger", "/images/products/cordless-drill.svg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "1400W circular saw, 190 mm blade, 0-45° bevel", "/images/products/circular-saw.svg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Anti-scratch, anti-fog polycarbonate safety glasses", "/images/products/safety-glasses.svg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Reinforced leather work gloves, size L", "/images/products/work-gloves.svg" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Name", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 7, 1, "250 mm chrome-vanadium adjustable wrench, 30 mm jaw", "/images/products/adjustable-wrench.svg", "Adjustable Wrench", 16.50m, 35 },
                    { 8, 1, "200 mm combination pliers with insulated handles", "/images/products/combination-pliers.svg", "Combination Pliers", 11.90m, 45 },
                    { 9, 1, "500 mm universal hand saw with hardened teeth", "/images/products/hand-saw.svg", "Hand Saw", 18.00m, 25 },
                    { 10, 1, "Retractable utility knife with 10 spare blades", "/images/products/utility-knife.svg", "Utility Knife", 7.90m, 80 },
                    { 11, 1, "9-piece metric ball-end hex key set (1.5-10 mm)", "/images/products/hex-key-set.svg", "Hex Key Set", 9.50m, 55 },
                    { 12, 1, "40-piece 1/4\" and 1/2\" socket set with ratchets in a case", "/images/products/socket-set.svg", "Socket Set", 49.90m, 18 },
                    { 13, 2, "850W 125 mm angle grinder with side handle and guard", "/images/products/angle-grinder.svg", "Angle Grinder", 59.90m, 14 },
                    { 14, 2, "650W variable-speed jigsaw with pendulum action", "/images/products/jigsaw.svg", "Jigsaw", 69.00m, 12 },
                    { 15, 2, "300W random orbital sander, 125 mm pad, dust bag", "/images/products/orbital-sander.svg", "Orbital Sander", 54.50m, 16 },
                    { 16, 2, "18V impact driver, 180 Nm, 1/4\" hex chuck", "/images/products/impact-driver.svg", "Impact Driver", 99.00m, 9 },
                    { 17, 2, "2000W heat gun with 2 temperature settings and nozzles", "/images/products/heat-gun.svg", "Heat Gun", 34.90m, 20 },
                    { 18, 3, "EN 397 safety helmet with adjustable ratchet headband", "/images/products/hard-hat.svg", "Hard Hat", 15.90m, 40 },
                    { 19, 3, "Foldable ear defenders, SNR 30 dB", "/images/products/ear-defenders.svg", "Ear Defenders", 13.50m, 50 },
                    { 20, 3, "Pack of 10 FFP2 masks with exhalation valve", "/images/products/dust-mask.svg", "FFP2 Dust Masks", 14.00m, 70 },
                    { 21, 3, "High-visibility safety vest with reflective strips", "/images/products/hi-vis-vest.svg", "Hi-Vis Vest", 5.90m, 90 },
                    { 22, 4, "5 m steel tape measure with belt clip and lock", "/images/products/tape-measure.svg", "Tape Measure", 8.75m, 60 },
                    { 23, 4, "600 mm aluminium spirit level with 3 vials", "/images/products/spirit-level.svg", "Spirit Level", 17.90m, 30 },
                    { 24, 4, "40 m laser distance meter with area/volume modes", "/images/products/laser-distance-meter.svg", "Laser Distance Meter", 44.90m, 15 },
                    { 25, 4, "300 mm stainless steel try square", "/images/products/carpenters-square.svg", "Carpenter's Square", 10.50m, 35 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Customers");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "16 oz steel claw hammer");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "12-piece precision set");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "18V drill with 2 batteries");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "1400W circular saw");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Anti-scratch safety glasses");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "Reinforced leather gloves");
        }
    }
}
