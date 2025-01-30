using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CarRentalManagement.Server.Data.Migrations
{
    public partial class SeededDefaultCarData_1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cac43a6e-f7bb-4448-baaf-1add431ccbbf",
                column: "ConcurrencyStamp",
                value: "74960bbb-faff-42ab-8473-57aa164fc10d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cbc43a8e-f7bb-4445-baaf-1add431ffbbf",
                column: "ConcurrencyStamp",
                value: "30ec94f4-15b4-40e0-9747-b92f22352a32");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8e445865-a24d-4543-a6c6-9443d048cdb9",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8c7c5837-e38d-42e5-b83c-3330251d3862", "AQAAAAEAACcQAAAAEIxR8eLayElsk4fDF/psPXKdoMv5ihMrsOyipsdyjWvo3fgACUuupJoiVxIU6SPa2Q==", "ccc0aa13-a598-4c8d-8401-7f326223fdfd" });

            migrationBuilder.UpdateData(
                table: "Colours",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 1, 29, 20, 33, 7, 620, DateTimeKind.Local).AddTicks(3368), new DateTime(2025, 1, 29, 20, 33, 7, 622, DateTimeKind.Local).AddTicks(1413) });

            migrationBuilder.UpdateData(
                table: "Colours",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 1, 29, 20, 33, 7, 622, DateTimeKind.Local).AddTicks(2217), new DateTime(2025, 1, 29, 20, 33, 7, 622, DateTimeKind.Local).AddTicks(2227) });

            migrationBuilder.UpdateData(
                table: "Makes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(1153), new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(1166) });

            migrationBuilder.UpdateData(
                table: "Makes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(1439), new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(1447) });

            migrationBuilder.UpdateData(
                table: "Models",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(4169), new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(4179) });

            migrationBuilder.UpdateData(
                table: "Models",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(4463), new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(4470) });

            migrationBuilder.UpdateData(
                table: "Models",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(4473), new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(4475) });

            migrationBuilder.UpdateData(
                table: "Models",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(4477), new DateTime(2025, 1, 29, 20, 33, 7, 623, DateTimeKind.Local).AddTicks(4479) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cac43a6e-f7bb-4448-baaf-1add431ccbbf",
                column: "ConcurrencyStamp",
                value: "39985315-1711-41e8-8dcd-c53bddec0b4e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cbc43a8e-f7bb-4445-baaf-1add431ffbbf",
                column: "ConcurrencyStamp",
                value: "82723de6-3ad6-4ae2-b2c0-503d099082bc");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8e445865-a24d-4543-a6c6-9443d048cdb9",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3663306e-3d27-4179-9a81-d2f754889ec6", "AQAAAAEAACcQAAAAEHhH32OR4lP38iTwoMuGLTHAmWDiy7fyfrxfYPREnvMgTCghKWifLbvCTbXt2Hs4Ug==", "ff0b4eb1-44df-41ba-8ca8-ce1cafe3fdf4" });

            migrationBuilder.UpdateData(
                table: "Colours",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2021, 2, 17, 11, 11, 8, 266, DateTimeKind.Local).AddTicks(1420), new DateTime(2021, 2, 17, 11, 11, 8, 266, DateTimeKind.Local).AddTicks(9340) });

            migrationBuilder.UpdateData(
                table: "Colours",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2021, 2, 17, 11, 11, 8, 267, DateTimeKind.Local).AddTicks(685), new DateTime(2021, 2, 17, 11, 11, 8, 267, DateTimeKind.Local).AddTicks(690) });

            migrationBuilder.UpdateData(
                table: "Makes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(3528), new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(3538) });

            migrationBuilder.UpdateData(
                table: "Makes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(3993), new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(3997) });

            migrationBuilder.UpdateData(
                table: "Models",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(7346), new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(7352) });

            migrationBuilder.UpdateData(
                table: "Models",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(7795), new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(7799) });

            migrationBuilder.UpdateData(
                table: "Models",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(7800), new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(7801) });

            migrationBuilder.UpdateData(
                table: "Models",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(7803), new DateTime(2021, 2, 17, 11, 11, 8, 268, DateTimeKind.Local).AddTicks(7803) });
        }
    }
}
